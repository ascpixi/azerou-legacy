namespace System
{

    /// <summary>
    /// The exception that is thrown when a requested method or operation is not implemented.
    /// </summary>
    public class NotImplementedException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/NotImplementedException.cs
        public NotImplementedException() : base("The method or operation is not implemented.") { }

        public NotImplementedException(string? message) : base(message) { }

        public NotImplementedException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
