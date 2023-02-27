using System;
using System.Collections.Generic;

namespace System.Runtime.InteropServices
{
    /// <summary>
    /// The exception that is thrown by the marshaler when it encounters a MarshalAsAttribute it does not support.
    /// </summary>
    public class MarshalDirectiveException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Runtime/InteropServices/MarshalDirectiveException.cs
        public MarshalDirectiveException() : base("Marshaling directives are invalid.") { }

        public MarshalDirectiveException(string? message) : base(message) { }

        public MarshalDirectiveException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
