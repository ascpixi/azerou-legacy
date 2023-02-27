using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.IO
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIFileIOToken
    {
        public EFIEvent Event;
        public EFIStatus Status;
        public nuint BufferSize;
        public void* Buffer;
    }
}
