using System;
using System.Collections.Generic;

namespace Azerou.Bootloader.UEFI.IO
{
    [Flags]
    public enum EFIFileAttribute : ulong
    {
        ReadOnly = 1,
        Hidden = 2,
        System = 4,
        Reserved = 8,
        Directory = 16,
        Archive = 32,

        ValidAttr = ReadOnly | Hidden | System | Directory | Archive
    }
}
