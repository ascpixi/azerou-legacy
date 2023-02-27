using System;
using System.Collections.Generic;

namespace Azerou.Common.PE
{
    internal enum PESubsystem : ushort
    {
        Unknown = 0,
        Native = 1,
        WindowsGUI = 2,
        WindowsCUI = 3,
        OS2CUI = 5,
        POSIXCUI = 7,
        NativeWin9x = 8,
        WindowsCEGUI = 9,
        EFIApplication = 10,
        EFIBootServiceDriver = 11,
        EFIRuntimeDriver = 12,
        EFIROM = 13,
        Xbox = 14,
        WindowsBootApplication = 16
    }
}
