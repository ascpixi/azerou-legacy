namespace System
{
    /// <summary>
    /// The exception that is thrown for invalid casting or explicit conversion.
    /// </summary>
    public class InvalidCastException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/InvalidCastException.cs
        public InvalidCastException() : base("Specified cast is not valid.") { }

        public InvalidCastException(string? message) : base(message) { }

        public InvalidCastException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
