using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Common.PE
{
    /// <summary>
    /// Represents an entry in the function table on 64-bit PE files.
    /// Used to describe a function in a module that has exception handling information.
    /// </summary>
    // https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-runtime_function
    [StructLayout(LayoutKind.Explicit)]
    unsafe struct PERuntimeFunction
    {
        /// <summary>
        /// Specifies the address of the first instruction of the function.
        /// </summary>
        [FieldOffset(0)] internal uint BeginAddress;

        /// <summary>
        /// Specifies the address of the first instruction after the function.
        /// </summary>
        [FieldOffset(4)] internal uint EndAddress;

        /// <summary>
        /// Specifies the address of the function's <see cref="UNWIND_INFO"/> structure,
        /// which describes the exception handling behavior of the function.
        /// </summary>
        [FieldOffset(8)] internal uint UnwindInfoAddress;

        /// <summary>
        /// (union with <see cref="UnwindInfoAddress"/>)
        /// </summary>
        [FieldOffset(8)] internal uint UnwindData;
    }
}
