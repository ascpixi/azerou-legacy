namespace System
{
    /// <summary>
    /// The exception that is thrown when a feature does not run on a particular platform.
    /// </summary>
    public class PlatformNotSupportedException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/PlatformNotSupportedException.cs
        public PlatformNotSupportedException() : base("Operation is not supported on this platform.") { }

        public PlatformNotSupportedException(string? message) : base(message) { }

        public PlatformNotSupportedException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
