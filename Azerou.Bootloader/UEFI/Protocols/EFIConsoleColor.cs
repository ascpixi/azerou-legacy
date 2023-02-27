using System;
using System.Collections.Generic;

namespace Azerou.Bootloader.UEFI.Protocols
{
    // Helper enum to make SetAttribute() calls more readable and clear.
    // Not actually a part of any EFI spec.
    internal enum EFIConsoleColor : byte
    {
        // https://dox.ipxe.org/SimpleTextOut_8h_source.html#l00105
        Black = 0x0,
        Blue = 0x1,
        Green = 0x2,
        Cyan = Blue | Green,
        Red = 0x4,
        Magenta = Blue | Red,
        Brown = Green | Red,
        DarkYellow = Brown, // Officially named "Brown", but looks more like dark yellow.
        LightGray = Blue | Green | Red,
        Bright = 0x8,
        DarkGray = Black | Bright,
        LightBlue = Blue | Bright,
        LightGreen = Green | Bright,
        LightCyan = Cyan | Bright,
        LightRed = Red | Bright,
        LightMagenta = Magenta | Bright,
        Yellow = Brown | Bright,
        White = Blue | Green | Red | Bright,
    }
}
