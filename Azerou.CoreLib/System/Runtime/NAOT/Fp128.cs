using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    /// <summary>
    /// Represents a SIMD floating-point 128-bit register.
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    internal struct Fp128
    {
        internal const int SIZEOF = sizeof(UInt64) + sizeof(Int64); 

        [FieldOffset(0)] internal UInt64 Low;
        [FieldOffset(8)] internal Int64 High;
    }
}
