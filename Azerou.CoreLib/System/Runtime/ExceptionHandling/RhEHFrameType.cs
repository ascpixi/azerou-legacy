using System;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/ExceptionHandling.cs#L215
    internal enum RhEHFrameType
    {
        RH_EH_FIRST_FRAME = 1,
        RH_EH_FIRST_RETHROW_FRAME = 2,
    }
}
