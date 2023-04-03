using System.Runtime.ExceptionHandling;
using System.Runtime;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace System
{
    /// <summary>
    /// Represents errors that occur during application execution.
    /// </summary>
    // https://github.com/dotnet/corert/blob/master/src/System.Private.CoreLib/src/System/Exception.CoreRT.cs
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Exception.NativeAot.cs#L13
    public class Exception
    {
        internal string? _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="Exception"/> class.
        /// </summary>
        public Exception()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Exception"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public Exception(string? message)  : this()
        {
            _message = message;
        }

        /// <summary>
        /// Gets a message that describes the current exception.
        /// </summary>
        public virtual string Message => _message ?? "";

        /// <summary>
        /// Creates and returns a string representation of the current exception.
        /// </summary>
        /// <returns>A string representation of the current exception.</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("System.Exception");

            if (_message != null) {
                sb.Append(": ");
                sb.Append(_message);
            }

            return sb.ToString();
        }
    }
}