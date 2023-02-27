using System;
using System.Collections.Generic;

namespace System.Runtime.ExceptionHandling
{
    // N.B. -- These values are burned into the throw helper assembly code and are also known the the
    //         StackFrameIterator code.
    [Flags]
    internal enum ExKind : byte
    {
        None = 0,
        Throw = 1,
        HardwareFault = 2,
        KindMask = 3,

        RethrowFlag = 4,

        SupersededFlag = 8,

        InstructionFaultFlag = 0x10
    }
}
