using Azerou.Bootloader.UEFI.IO;
using Azerou.Bootloader.UEFI.Protocols;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIGuid
    {
        public uint Data1;
        public ushort Data2;
        public ushort Data3;
        public fixed byte Data4[8];

        public EFIGuid(uint d1, ushort d2, ushort d3, byte[] d4)
        {
            Data1 = d1;
            Data2 = d2;
            Data3 = d3;

            fixed (byte* dst = Data4)
            fixed (byte* src = d4)
                Platform.CopyMemory(src, dst, 8);

            d4.Dispose();
        }

        public EFIGuid(uint d1, ushort d2, ushort d3, ulong d4)
        {
            Data1 = d1;
            Data2 = d2;
            Data3 = d3;

            fixed (byte* dst = Data4)
                *(ulong*)dst = d4;
        }

        /// <summary>
        /// Initializes all static EFI GUIDs. This method has to be called
        /// before any attempt to access any static instance of a <see cref="EFIGuid"/>.
        /// </summary>
        public static void InitializeAll()
        {
            EFILoadedImageProtocol.Guid = new EFIGuid(0x5B1B31A1, 0x9562, 0x11d2, 0x3B7269C9A0003F8E);
            EFISimpleFileSystemProtocol.Guid = new EFIGuid(0x964e5b22, 0x6459, 0x11d2, 0x3B7269C9A000398E);
            EFIGraphicsOutputProtocol.Guid = new EFIGuid(0x9042a9de, 0x23dc, 0x4a38, 0x615180D0DE7AFB96);

            EFIFileInfo.Guid = new EFIGuid(0x09576e92, 0x6d3f, 0x11d2, 0x3B7269C9A000398E);

            // https://github.com/tianocore/edk2/blob/master/MdePkg/Include/Guid/GlobalVariable.h#L14
            EFIRuntimeServices.GlobalVariableGuid = new EFIGuid(0x8BE4DF61, 0x93CA, 0x11d2, 0x8C2B0398E0000DAA);
        }
    }
}
