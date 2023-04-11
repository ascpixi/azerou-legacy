using System;
using System.Collections.Generic;
using Azerou.Bootloader.UEFI;
using Azerou.Bootloader.UEFI.Protocols;

namespace Azerou.Bootloader
{
    /// <summary>
    /// A structure used to represent the data required for graphics output.
    /// </summary>
    internal unsafe struct GraphicsOutputData
    {
        public void* FrameBuffer;
        public ulong FrameBufferSize;
        public uint Width, Height;
        public EFIGraphicsPixelFormat PixelFormat;
        public EFIPixelBitmask PixelBitmask;
        public uint PixelsPerScanline;

        /// <summary>
        /// Initializes graphics through the UEFI Graphics Output Protocol (GOP), 
        /// and enters the highest-definition GPU mode, returning the information
        /// about the mode that has been entered.
        /// </summary>
        /// <param name="efiBoot">The pointer to the EFI boot services.</param>
        /// <param name="imageHandle">The handle to the EFI application image.</param>
        /// <param name="graphicsData">The information about the GOP graphics mode that has been entered.</param>
        /// <returns>If the operation succeded, <see cref="EFIStatus.Success"/>. Otherwise, the status that should be returned by the EFI application.</returns>
        public unsafe static EFIStatus InitializeThroughGOP(EFIBootServices* efiBoot, EFIHandle imageHandle, out GraphicsOutputData graphicsData)
        {
            EFIStatus status;

            Debug.Log("Initializing graphics through UEFI GOP...");
            status = efiBoot->LocateHandleBuffer(EFILocateSearchType.ByProtocol, ref EFIGraphicsOutputProtocol.Guid, null, out nuint numHandles, out var gopHandles);

            if (status != EFIStatus.Success) {
                graphicsData = default;

                switch (status) {
                    case EFIStatus.NotFound:
                        Debug.LogError("GOP handle not found. Your UEFI firmware is incompatible and might be out-of-date.");
                        return EFIStatus.Unsupported;
                    case EFIStatus.OutOfResources:
                        Debug.LogError("Ran out of resources while locating the GOP handle.");
                        return EFIStatus.OutOfResources;
                    case EFIStatus.InvalidParameter:
                        Debug.LogError("Couldn't locate the GOP handles, as a null pointer has been encountered. (status = InvalidParameter)");
                        return EFIStatus.InvalidParameter;
                    default:
                        return ErrorReporting.ReportUnknownError(status);
                }
            }

            Debug.Log("GOP handle found @ 0x%x", gopHandles[0].Address);

            status = efiBoot->OpenProtocol<EFIGraphicsOutputProtocol>(
                gopHandles[0],
                in EFIGraphicsOutputProtocol.Guid,
                out var gop,
                imageHandle,
                EFIHandle.Zero,
                Loader.EFI_OPEN_PROTOCOL_GET_PROTOCOL
            );

            if (status != EFIStatus.Success) {
                graphicsData = default;

                switch (status) {
                    case EFIStatus.Unsupported:
                        Debug.LogError("The found handle is not compatible with the GOP protocol. Check your firmware.");
                        return EFIStatus.Unsupported;
                    case EFIStatus.InvalidParameter:
                        fixed (EFIGuid* guidPtr = &EFIGraphicsOutputProtocol.Guid) {
                            ulong guidAddr = (ulong)guidPtr;
                            Debug.LogError(
                                "Invalid parameter encountered in OpenProtocol(..., 0x%x, 0x%x, 0x%x, 0, 2)",
                                guidAddr, (ulong)&gop, imageHandle.Address
                            );
                            return EFIStatus.InvalidParameter;
                        }
                    case EFIStatus.AccessDenied:
                        Debug.LogError("An access denied error was encountered when trying to access the GOP.");
                        return EFIStatus.Unsupported;
                    case EFIStatus.AlreadyStarted:
                        Debug.LogError("Couldn't access the GOP; error = AlreadyStarted. Has the bootloader been executed more than once?");
                        return EFIStatus.AlreadyStarted;
                    default:
                        return ErrorReporting.ReportUnknownError(status);
                }
            }

            // Pick the highest resolution, prioritizing the width.
            uint bestW = 0, bestH = 0, bestModeIdx = uint.MaxValue;
            EFIGraphicsPixelFormat bestModeFormat = default;

            for (uint i = 0; i < gop->Mode->MaxMode; i++) {
                var mode = &gop->Mode[i];

                if (mode->Info->PixelFormat == EFIGraphicsPixelFormat.PixelBltOnly)
                    continue; // no physical framebuffer available

                uint w = mode->Info->HorizontalResolution;
                uint h = mode->Info->VerticalResolution;

                if (bestW < w) {
                    bestW = w;
                    bestH = h;
                    bestModeIdx = i;
                }
                else if (bestW == w) {
                    if (bestH < h) {
                        bestW = w;
                        bestH = h;
                        bestModeIdx = i;
                    }
                    else if (bestH == h) {
                        // prefer RGB over BGR/masked
                        if (bestModeFormat != EFIGraphicsPixelFormat.PixelRGBR8BitPerColor &&
                           mode->Info->PixelFormat == EFIGraphicsPixelFormat.PixelRGBR8BitPerColor
                        ) {
                            bestModeIdx = i;
                        }
                    }
                }
            }

            if (bestModeIdx == uint.MaxValue) {
                // uint.MaxValue is the default value for the mode index, and
                // it would only realistically appear when we have failed to acquire
                // any video mode.
                Debug.LogError("Could not get any GOP video mode; it might be unsupported.");
                graphicsData = default;
                return EFIStatus.Unsupported;
            }

            Debug.Log("Automatically picked resolution. %sx%s. Switching to GOP.", bestW, bestH);
            status = gop->SetMode(bestModeIdx);

            if (status != EFIStatus.Success) {
                graphicsData = default;

                switch (status) {
                    case EFIStatus.DeviceError:
                        Debug.LogError("The device has encountered an internal error while setting the video mode.");
                        return EFIStatus.DeviceError;
                    case EFIStatus.Unsupported:
                        Debug.LogError("SetMode(%s) reported that the device does not support the mode, while it previously reported it in the mode list.", bestModeIdx);
                        return EFIStatus.Unsupported;
                    default:
                        Debug.LogError("An unrecognized error 0x%x has occured. Your firmware might be incompatible or out-of-date.", (ulong)status);
                        return EFIStatus.Unsupported;
                }
            }

            var selectedGopMode = &gop->Mode[bestModeIdx];

            graphicsData = new GraphicsOutputData()
            {
                FrameBuffer = (void*)selectedGopMode->FrameBufferBase,
                FrameBufferSize = selectedGopMode->FrameBufferSize,
                Width = selectedGopMode->Info->HorizontalResolution,
                Height = selectedGopMode->Info->VerticalResolution,
                PixelFormat = selectedGopMode->Info->PixelFormat,
                PixelBitmask = selectedGopMode->Info->PixelInformation,
                PixelsPerScanline = selectedGopMode->Info->PixelsPerScanLine
            };

            status = efiBoot->CloseProtocol(gopHandles[0], in EFIGraphicsOutputProtocol.Guid, imageHandle, EFIHandle.Zero);
            if (status != EFIStatus.Success) {
                switch (status) {
                    case EFIStatus.InvalidParameter:
                        fixed (EFIGuid* guidPtr = &EFIGraphicsOutputProtocol.Guid) {
                            ulong guidAddr = (ulong)guidPtr;

                            Debug.LogError(
                                "Couldn't close the GOP: invalid parameter in CloseProtocol(0x%x, 0x%x, 0x%x, 0x%x, 0)",
                                gopHandles[0].Address, guidAddr, (ulong)&gop, imageHandle.Address
                            );
                        }
                        break;
                    case EFIStatus.NotFound:
                        Debug.LogWarning("Couldn't close the GOP: a NOT_FOUND error has occured.");
                        break;
                    default:
                        Debug.LogWarning("Couldn't close the GOP: unrecognized error 0x%x", (ulong)status);
                        break;
                }
            }

            return EFIStatus.Success;
        }
    }
}
