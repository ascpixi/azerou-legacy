using System;
using System.Collections.Generic;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/ExceptionHandling.cs#L16
    public enum RhFailFastReason
    {
        Unknown = 0,

        /// <summary>
        /// Runtime internal error
        /// </summary>
        InternalError = 1,

        /// <summary>
        /// Unhandled exception: no handler found before escaping a finally clause or other fail-fast scope.
        /// </summary>
        UnhandledException_ExceptionDispatchNotAllowed = 2,

        /// <summary>
        /// Unhandled exception: no handler found in calling method.
        /// </summary>
        UnhandledException_CallerDidNotHandle = 3,

        /// <summary>
        /// Unable to translate failure into a classlib-specific exception object.
        /// </summary>
        ClassLibDidNotTranslateExceptionID = 4,

        /// <summary>
        /// Unhandled exception.
        /// </summary>
        UnhandledException = 5,

        /// <summary>
        /// Unhandled exception: an unmanaged exception was thrown out of a managed-to-native transition.
        /// </summary>
        UnhandledExceptionFromPInvoke = 6,
    }
}
