using System;
using System.Collections.Generic;

namespace Azerou.Bootloader.UEFI.IO
{
    [Flags]
    public enum EFIFileMode : ulong
    {
        Read = 1,
        Write = 2,
        Create = 0x8000000000000000
    }
}
