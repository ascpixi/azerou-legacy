using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    /// <summary>
    /// An NAOT runtime object. NAOTMethodInfo (simply MethodInfo in the NAOT C++ source code) is placeholder type used to
    /// allocate space for MethodInfo. Maximum size of the actual method should be less or equal to the placeholder size.
    /// It avoids memory allocation during stackwalk.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal unsafe struct NAOTMethodInfo
    {
        internal void* dummyPtrs0;
        internal void* dummyPtrs1;
        internal void* dummyPtrs2;
        internal void* dummyPtrs3;
        internal void* dummyPtrs4;

        internal int dummyInts0;
        internal int dummyInts1;
        internal int dummyInts2;
        internal int dummyInts3;
        internal int dummyInts4;
        internal int dummyInts5;
        internal int dummyInts6;
        internal int dummyInts7;
    }
}
