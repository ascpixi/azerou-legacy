using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// Handle to an event structure.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIEvent
    {
        internal void* Value;
    }
}
