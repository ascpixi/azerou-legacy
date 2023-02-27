using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT
{
    internal enum ClasslibFunctionId : uint
    {
        GetRuntimeException = 0,
        FailFast = 1,
        UnhandledExceptionHandler = 2,
        AppendExceptionStackFrame = 3,
        // unused = 4,
        GetSystemArrayEEType = 5,
        OnFirstChanceException = 6,
        OnUnhandledException = 7,
        IDynamicCastableIsInterfaceImplemented = 8,
        IDynamicCastableGetInterfaceImplementation = 9,
#if DOTNET8_OR_GREATER
        ObjectiveCMarshalTryGetTaggedMemory = 10,
        ObjectiveCMarshalGetIsTrackedReferenceCallback = 11,
        ObjectiveCMarshalGetOnEnteredFinalizerQueueCallback = 12,
#endif
    }
}
