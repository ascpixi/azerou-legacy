namespace System
{
    /// <summary>
    /// The exception that is thrown when an invoked method is not supported, or when there is an attempt to read, seek, or write to a stream that does not support the invoked functionality.
    /// </summary>
    public class NotSupportedException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/NotSupportedException.cs
        public NotSupportedException() : base("Specified method is not supported.") { }

        public NotSupportedException(string? message) : base(message) { }

        public NotSupportedException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
