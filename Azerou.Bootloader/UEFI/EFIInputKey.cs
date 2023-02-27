using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// The keystroke information for the key that was pressed.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly struct EFIInputKey
    {
        public readonly ushort ScanCode;
        public readonly char UnicodeChar;
    }
}
