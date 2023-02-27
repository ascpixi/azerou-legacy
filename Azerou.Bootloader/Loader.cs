using Azerou.Common.UEFI;
using Azerou.Common.UEFI.Protocols;
using System.Runtime;
using System.Runtime.CompilerServices;

namespace Azerou.Bootloader
{
    public static class Loader
    {
        internal const uint EFI_OPEN_PROTOCOL_GET_PROTOCOL = 0x00000002;

        internal unsafe static EFISystemTable* EFISystemTable;

        // TODO: Check if the JIT will actually inline the error reporting methods. Inlining is
        // crucial, as if it won't get inlined, the caller reported in the logs will be those methods, not the callers of those methods.

        // This method will be called by the firmware.
        // https://github.com/tianocore/edk2/blob/master/MdePkg/Include/Library/UefiApplicationEntryPoint.h#L41
        [RuntimeExport("EfiMain")]
        internal static unsafe EFIStatus EfiMain(EFIHandle imageHandle, EFISystemTable* systemTable)
        {
            // The state of the system is as follows:
            //    - runtime is not initialized; exception handling won't work
            //    - static variables have not yet been initialized
            //    - UEFI is currently in boot services mode

            EFISystemTable = systemTable;
            EFIStatus status;

            status = SetupTerminal(); // Basic EFI terminal setup
            if(status != EFIStatus.Success) return status;

            var hypervisor = Virtualization.GetHypervisor();
            Debug.Initialize(systemTable, hypervisor);

            // Console has been initialized, we can safely print info messages.

            System.Diagnostics.Debug.Logger = new BootloaderRuntimeLibraryLogger();

            status = systemTable->BootServices->SetWatchdogTimer(0, 0x10000, 0);
            if(status is not EFIStatus.Success and not EFIStatus.Unsupported) { // unsupported = no watchdog timer to disable
                Debug.LogWarning("Could not disable the UEFI watchdog timer.");
            }

            if(hypervisor != HypervisorID.UnknownOrNone) {
                var hypervisorName = Virtualization.GetNameOfHypervisor(hypervisor);

                if (hypervisorName != null)
                    Debug.Log("Running under a %s virtual machine.", hypervisorName);
            }

            if(!CPU.SupportsCPUID) {
                return ReportError(EFIStatus.Unsupported, "This CPU does not support CPUID - your CPU might be too outdated.");
            }

            // Verify that the CPU has the instruction sets to run the code compiled by NAOT.
            // (no SIMD code should be generated before this point)
            var cpuFeatures = CPU.GetInformation(CPUIDFunction.InfoAndFeatures);
            if(!cpuFeatures.HasFPU) {
                // This path shouldn't really be taken, as all 64-bit CPUs should have an FPU.
                // If we get here, we are either running on an exotic CPU, or something went seriously wrong.
                return ReportError(EFIStatus.Unsupported, "This CPU does not have an on-board FPU, and, as such, is unsupported. %s", cpuFeatures);
            }

            if(!cpuFeatures.SupportsSSE || !cpuFeatures.SupportsSSE2) {
                return ReportError(EFIStatus.Unsupported, "This CPU does not support SSE or SSE2 - your CPU might be too outdated. %s", cpuFeatures);
            }

            CPU.InitializeFPU();
            Debug.Log("The FPU and SIMD extensions have been successfully enabled.");

            // Before proceeding, we need to initialize all EFI GUIDs, as we're gonna be using them to open protocols.
            EFIGuid.InitializeAll();

            status = systemTable->BootServices->OpenProtocol<EFILoadedImageProtocol>(
                imageHandle,
                in EFILoadedImageProtocol.Guid,
                out var loadedImg,
                imageHandle,
                EFIHandle.Zero,
                EFI_OPEN_PROTOCOL_GET_PROTOCOL
            );

            if(status != EFIStatus.Success) {
                ReportProtocolOpenFail(
                    status, "LoadedImageProtocol",
                    ref EFILoadedImageProtocol.Guid, (void**)&loadedImg, imageHandle
                );
            }

            status = systemTable->BootServices->OpenProtocol<EFISimpleFileSystemProtocol>(
                loadedImg->DeviceHandle,
                in EFISimpleFileSystemProtocol.Guid,
                out var fs,
                imageHandle,
                EFIHandle.Zero,
                EFI_OPEN_PROTOCOL_GET_PROTOCOL
            );

            if (status != EFIStatus.Success) {
                ReportProtocolOpenFail(
                    status, "SimpleFileSystemProtocol",
                    ref EFILoadedImageProtocol.Guid, (void**)&loadedImg, imageHandle
                );
            }

            // ...

            var mmap = new MemoryMap();
            if(!mmap.Retrieve()) {
                return ReportError(EFIStatus.LoadError, "Could not retrieve the memory map; the system cannot continue.");
            }

            // Proceed with framebuffer GPU initialization through UEFI GOP
            status = GraphicsOutputData.InitializeThroughGOP(systemTable->BootServices, imageHandle, out var gpuMode);
            if (status != EFIStatus.Success) {
                // An error has occured, but it has been already reported by the method.
                systemTable->BootServices->WaitForEvent(1, &systemTable->ConIn->WaitForKey, out nuint _);
                return status;
            }

            // The final stretch - exit boot services, and call the kernel method. After this, we will transfer
            // execution to the Azerou project, on which we stay for the duration of the runtime.
            Debug.Log("Exiting UEFI boot services.");

            status = systemTable->BootServices->ExitBootServices(imageHandle, mmap.Key);
            if(status != EFIStatus.Success) {
                Debug.LogWarning("Couldn't exit boot services with memory map 0x%x; trying again with a new memory map.", mmap.Key);

                mmap.Free();
                mmap.Retrieve();

                status = systemTable->BootServices->ExitBootServices(imageHandle, mmap.Key);

                if(status != EFIStatus.Success) {
                    if (status == EFIStatus.InvalidParameter) {
                        return ReportError(EFIStatus.InvalidParameter, "ExitBootServices(): the mapKey parameter is invalid: 0x%x", mmap.Key);
                    } else {
                        return ReportUnknownError(status);
                    }
                }
            }

            Debug.UseEFISink = false;
            OutOfResourcesHandler.Dispose();

            return EFIStatus.Success;
        }

        static unsafe EFIStatus SetupTerminal()
        {
            EFISystemTable->ConOut->EnableCursor(false);

            var status = SwitchToHighestTerminalMode();
            if (status != EFIStatus.Success)
                return status; // error already reported by the method

            EFISystemTable->ConOut->SetAttribute(EFIConsoleColor.White, EFIConsoleColor.Black);
            EFISystemTable->ConOut->ClearScreen();
            return status;
        }

        static unsafe EFIStatus SwitchToHighestTerminalMode()
        {
            nuint maxCols = 0, maxRows = 0, bestMode = 0;
            nuint cols, rows;
            EFIStatus status;

            for (uint i = 0; i < EFISystemTable->ConOut->Mode->MaxMode; i++) {
                status = EFISystemTable->ConOut->QueryMode(i, out cols, out rows);

                // sanity check; shouldn't really occur
                if (cols == 0 || rows == 0)
                    continue;

                if(status != EFIStatus.Success) {
                    switch (status) {
                        case EFIStatus.DeviceError:
                            return ReportError(status, "Couldn't query the console mode %s; encountered an internal device error.", i);
                        case EFIStatus.Unsupported:
                            Debug.LogWarning("Mode %s reported by GOP is unsupported. Ignoring.", i);
                            continue; // mode is unsupported; try to continue further
                        default:
                            return ReportUnknownError(status);
                    }
                }

                if(rows > maxRows) {
                    maxRows = rows;
                    maxCols = cols;
                    bestMode = i;
                } else if(rows == maxRows) {
                    if(cols > maxCols) {
                        maxRows = rows;
                        maxCols = cols;
                        bestMode = i;
                    }
                }
            }
        
            if(maxCols == 0 || maxRows == 0) {
                // couldn't set any mode - this isn't crucial to the boot process, but something is
                // definetly up - possibly a weird EFI implementation?
                Debug.LogWarning("Couldn't find any suitable console mode. The bootloader will keep the one we started in.");
                return EFIStatus.Success;
            }

            status = EFISystemTable->ConOut->SetMode(bestMode);
            if(status != EFIStatus.Success) {
                switch (status) {
                    case EFIStatus.DeviceError:
                        return ReportError(status, "Couldn't switch to the console mode %s; encountered an internal device error.", bestMode);
                    case EFIStatus.Unsupported:
                        Debug.LogWarning("Mode %s reported by GOP is unsupported, even though it could be queried and listed.", bestMode);
                        return EFIStatus.Success;
                    default:
                        return ReportUnknownError(status);
                }
            }

            return EFIStatus.Success;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportError(EFIStatus status, string message, params object[] args)
        {
            Debug.LogError(message, args);
            EFISystemTable->BootServices->WaitForEvent(1, &EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportError(EFIStatus status, string message)
        {
            Debug.LogError(message);
            EFISystemTable->BootServices->WaitForEvent(1, &EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        // Displays a warning if the given status is not EFIStatus.Success,
        // with the given source being appended to the end.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe void WarnIfError(EFIStatus status, string source)
        {
            if(status != EFIStatus.Success) {
                Debug.LogWarning("An EFI error has occured with the code of 0x%x %s", (ulong)status, source);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportUnknownError(EFIStatus status, [CallerMemberName] string callerMethodName = "")
        {
            Debug.LogError("%s(): unrecognized EFI error 0x%x", callerMethodName, (ulong)status);
            EFISystemTable->BootServices->WaitForEvent(1, &EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static unsafe EFIStatus ReportProtocolOpenFail(
            EFIStatus status, string protocolName, ref EFIGuid guid,
            void** outInterface, EFIHandle imageHandle
        )
        {
            switch (status) {
                case EFIStatus.InvalidParameter:
                    fixed (EFIGuid* guidPtr = &guid) {
                        ulong guidAddr = (ulong)guidPtr;
                        Debug.LogError(
                            "Cannot open %s; invalid parameter: (..., 0x%x, 0x%x, 0x%x, 0, 2)",
                            protocolName, guidAddr, (ulong)outInterface, imageHandle.Address
                        );

                        return EFIStatus.InvalidParameter;
                    }
                case EFIStatus.AccessDenied:
                    return ReportError(EFIStatus.Unsupported, "An access denied error was encountered when trying to access the EFI %s.", protocolName);
                case EFIStatus.AlreadyStarted:
                    return ReportError(EFIStatus.AlreadyStarted, "Couldn't access the %s; EFI error AlreadyStarted. Has the bootloader been executed more than once?", protocolName);
                default:
                    return ReportUnknownError(status);
            }
        }


    }
}

/// <summary>
/// Information about the executable of the current project.
/// </summary>
public static class ExecutableInformation
{
    public static ulong ImageBase => 0;
}