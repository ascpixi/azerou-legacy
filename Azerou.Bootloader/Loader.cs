using Azerou.Bootloader.UEFI;
using Azerou.Bootloader.UEFI.IO;
using Azerou.Bootloader.UEFI.Protocols;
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

            Loader.EFISystemTable = systemTable;
            EFIStatus status;

            status = Terminal.SetupTerminal(); // Basic EFI terminal setup
            if(status != EFIStatus.Success) return status;

            // Set up COM1, which is used for kernel debugging.
            IOPort.InitializeSerial(0x3F8);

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

                if (hypervisorName != null) {
                    Debug.Log("Running under a %s virtual machine.", hypervisorName);
                }
            }

            if(!CPU.SupportsCPUID) {
                return ErrorReporting.ReportError(EFIStatus.Unsupported, "This CPU does not support CPUID - your CPU might be too outdated.");
            }

            // Verify that the CPU has the instruction sets to run the code compiled by NAOT.
            // (no SIMD code should be generated before this point)
            var cpuFeatures = CPU.GetInformation(CPUIDFunction.InfoAndFeatures);
            if(!cpuFeatures.HasFPU) {
                // This path shouldn't really be taken, as all 64-bit CPUs should have an FPU.
                // If we get here, we are either running on an exotic CPU, or something went seriously wrong.
                return ErrorReporting.ReportError(EFIStatus.Unsupported, "This CPU does not have an on-board FPU, and, as such, is unsupported. %s", cpuFeatures);
            }

            if(!cpuFeatures.SupportsSSE || !cpuFeatures.SupportsSSE2) {
                return ErrorReporting.ReportError(EFIStatus.Unsupported, "This CPU does not support SSE or SSE2 - your CPU might be too outdated. %s", cpuFeatures);
            }

            CPU.InitializeFPU();
            Debug.Log("The FPU and SIMD extensions have been successfully enabled.");

            // Before proceeding, we need to initialize all EFI GUIDs, as we're gonna be using them to open protocols.
            EFIGuid.InitializeAll();

            // Get information about the currently loaded image.
            status = systemTable->BootServices->OpenProtocol<EFILoadedImageProtocol>(
                imageHandle,
                in EFILoadedImageProtocol.Guid,
                out var loadedImg,
                imageHandle,
                EFIHandle.Zero,
                EFI_OPEN_PROTOCOL_GET_PROTOCOL
            );

            ExecutableInformation.ImageBase = (ulong)loadedImg->ImageBase;
            Debug.Log("Binary image loaded in %x", ExecutableInformation.ImageBase);

            if(status != EFIStatus.Success) {
                ErrorReporting.ReportProtocolOpenFail(
                    status, "LoadedImageProtocol",
                    ref EFILoadedImageProtocol.Guid, (void**)&loadedImg, imageHandle
                );
            }

            status = systemTable->BootServices->OpenProtocol<EFISimpleFileSystemProtocol>(
                loadedImg->DeviceHandle,
                in EFISimpleFileSystemProtocol.Guid,
                out var bootStorageDevice,
                imageHandle,
                EFIHandle.Zero,
                EFI_OPEN_PROTOCOL_GET_PROTOCOL
            );

            if (status != EFIStatus.Success) {
                ErrorReporting.ReportProtocolOpenFail(
                    status, "SimpleFileSystemProtocol",
                    ref EFILoadedImageProtocol.Guid, (void**)&loadedImg, imageHandle
                );
            }

            // ...
            bootStorageDevice->OpenVolume(out var bootRoot);
            bootRoot->Open(out var azerouDirectory, "Azerou", EFIFileMode.Read, EFIFileAttribute.Directory);


            var mmap = new MemoryMap();
            if(!mmap.Retrieve()) {
                return ErrorReporting.ReportError(EFIStatus.LoadError, "Could not retrieve the memory map; the system cannot continue.");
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
                        return ErrorReporting.ReportError(EFIStatus.InvalidParameter, "ExitBootServices(): the mapKey parameter is invalid: 0x%x", mmap.Key);
                    } else {
                        return ErrorReporting.ReportUnknownError(status);
                    }
                }
            }

            Debug.UseEFISink = false;
            OutOfResourcesHandler.Dispose();

            return EFIStatus.Success;
        }
    }
}

/// <summary>
/// Information about the executable of the current project.
/// </summary>
public static class ExecutableInformation
{
    public static ulong ImageBase { get; internal set; }
}