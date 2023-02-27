namespace System
{
    /// <summary>
    /// The exception that is thrown when a program contains invalid Microsoft intermediate language (MSIL) or metadata. Generally this indicates a bug in the compiler that generated the program. This exception is also thrown when internal runtime implementation limits have been exceeded by the program.
    /// </summary>
    public sealed class InvalidProgramException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/InvalidProgramException.cs
        public InvalidProgramException() : base("Common Language Runtime detected an invalid program.") { }

        public InvalidProgramException(string? message) : base(message) { }

        public InvalidProgramException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
