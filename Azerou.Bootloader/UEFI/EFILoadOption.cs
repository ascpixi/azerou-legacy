using Azerou.Bootloader.UEFI.Protocols;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// This data structure describes format of UEFI boot option variables.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal unsafe struct EFILoadOption
    {
        /// <summary>
        /// The attributes for this load option entry. All unused bits must be zero
        /// and are reserved by the UEFI specification for future growth.
        /// </summary>
        public uint Attributes;

        /// <summary>
        /// Length in bytes of the FilePathList. OptionalData starts at offset
        /// sizeof(UINT32) + sizeof(UINT16) + StrSize(Description) + FilePathListLength
        /// of the EFI_LOAD_OPTION descriptor.
        /// </summary>
        public ushort FilePathListLength;

        /// <summary>
        /// The user readable description for the load option.
        /// This field ends with a Null character.
        /// </summary>
        public char* Description {
            get {
                fixed (ushort* lastFieldPtr = &FilePathListLength) {
                    return (char*)((byte)lastFieldPtr + sizeof(ushort));
                }
            }
        }

        public uint GetDescriptionLength()
        {
            uint i = 0;
            char c = '\0';

            do {
                c = Description[i++];
            } while (c != '\0');

            return i;
        }

        /// <summary>
        /// A packed array of UEFI device paths. The first element of the array is a
        /// device path that describes the device and location of the Image for this
        /// load option. The FilePathList[0] is specific to the device type. Other
        /// device paths may optionally exist in the FilePathList, but their usage is
        /// OSV specific. Each element in the array is variable length, and ends at
        /// the device path end structure. Because the size of <see cref="Description"/> is
        /// arbitrary, this data structure is not guaranteed to be aligned on a
        /// natural boundary. This data structure may have to be copied to an aligned
        /// natural boundary before it is used.
        /// </summary>
        public EFIDevicePathProtocol* GetFilePathList()
            => (EFIDevicePathProtocol*)(Description + GetDescriptionLength());

        /// <summary>
        /// The remaining bytes in the load option descriptor are a binary data buffer
        /// that is passed to the loaded image. If the field is zero bytes long, a
        /// NULL pointer is passed to the loaded image. The number of bytes in
        /// OptionalData can be computed by subtracting the starting offset of
        /// OptionalData from total size in bytes of the EFI_LOAD_OPTION.
        /// </summary>
        public byte* OptionalData {
            get {
                fixed (EFILoadOption* self = &this) {
                    byte* selfBytes = (byte*)self;
                    return selfBytes + (sizeof(uint) + sizeof(ushort) + GetDescriptionLength() + FilePathListLength);
                }
            }
        }
    }
}
