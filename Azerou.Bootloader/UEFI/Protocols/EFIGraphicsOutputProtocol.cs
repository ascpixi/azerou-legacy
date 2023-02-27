using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{
    /// <summary>
    /// Provides a basic abstraction to set video modes and copy pixels to and from the graphics controller's frame buffer.
    /// The linear address of the hardware frame buffer is also exposed so software can write directly to the video hardware.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIGraphicsOutputProtocol
    {
        delegate* unmanaged[Stdcall]<EFIGraphicsOutputProtocol*, uint, nuint*, EFIGraphicsOutputModeInformation**, EFIStatus> _QueryMode;
        delegate* unmanaged[Stdcall]<EFIGraphicsOutputProtocol*, uint, EFIStatus> _SetMode;
        delegate* unmanaged[Stdcall]<EFIGraphicsOutputProtocol*, EFIGraphicsOutputBltPixel*, EFIGraphicsOutputBltOperation, nuint, nuint, nuint, nuint, nuint, nuint, nuint, EFIStatus> _Blt;

        /// <summary>
        /// Pointer to EFI_GRAPHICS_OUTPUT_PROTOCOL_MODE data.
        /// </summary>
        public readonly EFIGraphicsOutputProtocolMode* Mode;

        /// <summary>
        /// The GUID of this protocol.
        /// </summary>
        internal static EFIGuid Guid;

        /// <summary>
        /// Returns information for an available graphics mode that the graphics device and the set of active video output devices supports.
        /// </summary>
        /// <param name="modeNumber">The mode number to return information on.</param>
        /// <param name="sizeOfInfo">A pointer to the size, in bytes, of the <paramref name="info"/> buffer.</param>
        /// <param name="info">A pointer to callee allocated buffer that returns information about <paramref name="modeNumber"/>.</param>
        /// <returns><see cref="EFIStatus.Success"/> if valid mode information was returned, <see cref="EFIStatus.DeviceError"/> if a hardware error occurred trying to retrieve the video mode, <see cref="EFIStatus.InvalidParameter"/> if <paramref name="modeNumber"/> is not valid.</returns>
        public unsafe EFIStatus QueryMode(uint modeNumber, out nuint sizeOfInfo, out EFIGraphicsOutputModeInformation* info)
        {
            fixed (EFIGraphicsOutputProtocol* self = &this)
            fixed (nuint* sizeOfInfoPtr = &sizeOfInfo)
            fixed (EFIGraphicsOutputModeInformation** infoPtr = &info)
                return _QueryMode(self, modeNumber, sizeOfInfoPtr, infoPtr);
        }

        /// <summary>
        /// Set the video device into the specified mode and clears the visible portions of the output display to black.
        /// </summary>
        /// <param name="modeNumber">Abstraction that defines the current video mode.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the graphics mode specified by <paramref name="modeNumber"/> was selected, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, <see cref="EFIStatus.Unsupported"/> if <paramref name="modeNumber"/> is not supported by this device.</returns>
        public unsafe EFIStatus SetMode(uint modeNumber)
        {
            fixed (EFIGraphicsOutputProtocol* self = &this)
                return _SetMode(self, modeNumber);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIGraphicsOutputModeInformation
    {
        /// <summary>
        /// The version of this data structure.
        /// </summary>
        public uint Version;

        /// <summary>
        /// The size of video screen in pixels in the X dimension.
        /// </summary>
        public uint HorizontalResolution;

        /// <summary>
        /// The size of video screen in pixels in the Y dimension.
        /// </summary>
        public uint VerticalResolution;

        /// <summary>
        /// Enumeration that defines the physical format of the pixel.
        /// </summary>
        public EFIGraphicsPixelFormat PixelFormat;

        /// <summary>
        /// This bit-mask is only valid if PixelFormat is set to PixelPixelBitMask.
        /// </summary>
        public EFIPixelBitmask PixelInformation;

        /// <summary>
        /// Defines the number of pixel elements per video memory line.
        /// </summary>
        public uint PixelsPerScanLine;
    }

    internal enum EFIGraphicsPixelFormat : uint
    {
        /// <summary>
        /// A pixel is 32-bits and byte zero represents red, byte one represents green,
        /// byte two represents blue, and byte three is reserved. This is the definition
        /// for the physical frame buffer. The byte values for the red, green, and blue
        /// components represent the color intensity. This color intensity value range
        /// from a minimum intensity of 0 to maximum intensity of 255.
        /// </summary>
        PixelRGBR8BitPerColor,
        /// <summary>
        /// A pixel is 32-bits and byte zero represents blue, byte one represents green,
        /// byte two represents red, and byte three is reserved. This is the definition
        /// for the physical frame buffer. The byte values for the red, green, and blue
        /// components represent the color intensity. This color intensity value range
        /// from a minimum intensity of 0 to maximum intensity of 255.
        /// </summary>
        PixelBGRR8BitPerColor,
        /// <summary>
        /// The Pixel definition of the physical frame buffer.
        /// </summary>
        PixelBitMask,
        /// <summary>
        /// This mode does not support a physical frame buffer.
        /// </summary>
        PixelBltOnly,
        /// <summary>
        /// Valid EFI_GRAPHICS_PIXEL_FORMAT enum values are less than this value.
        /// </summary>
        PixelFormatMax
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct EFIPixelBitmask
    {
        public uint RedMask;
        public uint GreenMask;
        public uint BlueMask;
        public uint ReservedMask;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct EFIGraphicsOutputBltPixel
    {
        public byte Blue;
        public byte Green;
        public byte Red;
        public byte Reserved;
    }

    internal enum EFIGraphicsOutputBltOperation : uint
    {
        /// <summary>
        /// Write data from the BltBuffer pixel (0, 0)
        /// directly to every pixel of the video display rectangle
        /// (DestinationX, DestinationY) (DestinationX + Width, DestinationY + Height).
        /// Only one pixel will be used from the BltBuffer. Delta is NOT used.
        /// </summary>
        EfiBltVideoFill,

        /// <summary>
        /// Read data from the video display rectangle
        /// (SourceX, SourceY) (SourceX + Width, SourceY + Height) and place it in
        /// the BltBuffer rectangle (DestinationX, DestinationY )
        /// (DestinationX + Width, DestinationY + Height). If DestinationX or
        /// DestinationY is not zero then Delta must be set to the length in bytes
        /// of a row in the BltBuffer.
        /// </summary>
        EfiBltVideoToBltBuffer,

        /// <summary>
        /// Write data from the BltBuffer rectangle
        /// (SourceX, SourceY) (SourceX + Width, SourceY + Height) directly to the
        /// video display rectangle (DestinationX, DestinationY)
        /// (DestinationX + Width, DestinationY + Height). If SourceX or SourceY is
        /// not zero then Delta must be set to the length in bytes of a row in the
        /// BltBuffer.
        /// </summary>
        EfiBltBufferToVideo,

        /// <summary>
        /// Copy from the video display rectangle (SourceX, SourceY)
        /// (SourceX + Width, SourceY + Height) to the video display rectangle
        /// (DestinationX, DestinationY) (DestinationX + Width, DestinationY + Height).
        /// The BltBuffer and Delta are not used in this mode.
        /// </summary>
        EfiBltVideoToVideo,

        EfiGraphicsOutputBltOperationMax
    }

    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIGraphicsOutputProtocolMode
    {
        /// <summary>
        /// The number of modes supported by QueryMode() and SetMode().
        /// </summary>
        public uint MaxMode;

        /// <summary>
        /// Current mode of the graphics device.
        /// </summary>
        public uint Mode;

        /// <summary>
        /// Pointer to read-only EFI_GRAPHICS_OUTPUT_MODE_INFORMATION data.
        /// </summary>
        public EFIGraphicsOutputModeInformation* Info;

        /// <summary>
        /// Size of the <see cref="Info"/> structure in bytes.
        /// </summary>
        public nuint SizeOfInfo;

        /// <summary>
        /// Base address of graphics linear frame buffer.
        /// </summary>
        public nuint FrameBufferBase;

        /// <summary>
        /// Amount of frame buffer needed to support the active mode as defined by PixelsPerScanLine xVerticalResolution x PixelElementSize.
        /// </summary>
        public nuint FrameBufferSize;
    }
}
