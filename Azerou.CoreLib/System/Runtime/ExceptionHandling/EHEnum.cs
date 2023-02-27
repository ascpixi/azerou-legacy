using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/ExceptionHandling.cs#L68
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/StackFrameIterator.h#L15
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L837
    [StructLayout(LayoutKind.Explicit, Size = AsmOffsets.SIZEOF__EHEnum)]
    internal struct EHEnum
    {
#if BINARY_FORMAT_PE
        [FieldOffset(0)]
        private IntPtr _dummy; // For alignment
#else
#error Support for binary formats other than PE is not yet implemented.
#endif
    }
}
