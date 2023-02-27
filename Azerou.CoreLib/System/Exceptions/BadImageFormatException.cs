namespace System
{
    /// <summary>
    /// The exception that is thrown when the file image of a dynamic link library (DLL) or an executable program is invalid.
    /// </summary>
    public class BadImageFormatException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/BadImageFormatException.cs
        public BadImageFormatException() : base("Format of the executable or library is invalid.") { }

        public BadImageFormatException(string? message) : base(message) { }

        public BadImageFormatException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
