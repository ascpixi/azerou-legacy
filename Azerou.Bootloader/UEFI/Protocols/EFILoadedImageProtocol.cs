using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFILoadedImageProtocol
    {
        /// <summary>
        /// Defines the revision of the EFI_LOADED_IMAGE_PROTOCOL structure.
        /// </summary>
        public readonly uint Revision;

        /// <summary>
        /// Parent image's image handle.
        /// </summary>
        public readonly EFIHandle ParentHandle;

        /// <summary>
        /// The image's EFI system table pointer.
        /// </summary>
        public readonly EFISystemTable* SystemTable;

        /// <summary>
        /// The device handle that the EFI Image was loaded from.
        /// </summary>
        public readonly EFIHandle DeviceHandle;

        /// <summary>
        /// A pointer to the file path portion specific to DeviceHandle that the EFI Image was loaded from.
        /// </summary>
        public readonly EFIDevicePathProtocol* FilePath;

        /// <summary>
        /// Reserved. DO NOT USE.
        /// </summary>
        public readonly IntPtr Reserved;

        /// <summary>
        /// The size in bytes of LoadOptions.
        /// </summary>
        public readonly uint LoadOptionsSize;

        /// <summary>
        /// The size in bytes of LoadOptions.
        /// </summary>
        public readonly void* LoadOptions;

        /// <summary>
        /// The base address at which the image was loaded.
        /// </summary>
        public readonly void* ImageBase;

        /// <summary>
        /// The size in bytes of the loaded image.
        /// </summary>
        public readonly ulong ImageSize;

        /// <summary>
        /// The memory type that the code sections were loaded as.
        /// </summary>
        public readonly EFIMemoryType ImageCodeType;

        /// <summary>
        /// The memory type that the data sections were loaded as.
        /// </summary>
        public readonly EFIMemoryType ImageDataType;

        delegate* unmanaged[Stdcall]<EFIHandle, EFIStatus> _Unload;

        /// <summary>
        /// The GUID of this protocol.
        /// </summary>
        internal static EFIGuid Guid;

        /// <summary>
        /// Unloads an image.
        /// </summary>
        /// <param name="imageHandle">Handle that identifies the image to be unloaded.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the image has been unloaded, or <see cref="EFIStatus.InvalidParameter"/> if <paramref name="imageHandle"/> is not a valid image handle.</returns>
        public EFIStatus Unload(EFIHandle imageHandle) => _Unload(imageHandle);
    }
}
