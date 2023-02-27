using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT.SEH
{
    [Flags]
    enum SEHUnwindInfoFlags : byte
    {
        /// <summary>
        /// The function has an exception handler that should be called when looking for functions that need to examine exceptions.
        /// </summary>
        EHANDLER = 0x1,

        /// <summary>
        /// The function has a termination handler that should be called when unwinding an exception.
        /// </summary>
        UHANDLER = 0x2,

        /// <summary>
        /// This unwind info structure is not the primary one for the procedure. Instead, the chained unwind info entry is the contents of a previous <see cref="RUNTIME_FUNCTION"/> entry.
        /// For information, see <a href="https://learn.microsoft.com/en-us/cpp/build/exception-handling-x64?view=msvc-170#chained-unwind-info-structures">Chained unwind info structures</a>.
        /// If this flag is set, then the UNW_FLAG_EHANDLER and UNW_FLAG_UHANDLER flags must be cleared. Also, the frame register and fixed-stack allocation fields must have the same values as in the primary unwind info.
        /// </summary>
        CHAININFO = 0x4
    }
}
