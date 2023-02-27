using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT.GC
{
    /// <summary>
    /// A wrapper that contains the GcInfo data and version number.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfodecoder.h#L57
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct GCInfoToken
    {
        public void* Info;
        public uint Version;

        public GCInfoToken(void* info)
        {
            Info = info;
            Version = 2;
        }
    }
}
