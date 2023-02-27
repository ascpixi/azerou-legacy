namespace System
{
    /// <summary>
    /// The exception that is thrown when a method call is invalid for the object's current state.
    /// </summary>
    public sealed class InvalidOperationException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/InvalidOperationException.cs
        public InvalidOperationException() : base("Operation is not valid due to the current state of the object.") { }

        public InvalidOperationException(string? message) : base(message) { }

        public InvalidOperationException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
