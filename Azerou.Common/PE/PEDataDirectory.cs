using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Common.PE
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct PEDataDirectory
    {
        public uint VirtualAddress;
        public uint Size;
    }
}
