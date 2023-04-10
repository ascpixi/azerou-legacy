using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIHandle
    {
        internal void* Value;

        internal ulong Address => (ulong)Value;

        public static EFIHandle Zero;
    }
}
