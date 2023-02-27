namespace System
{
    /// <summary>
    /// The exception that is thrown when there is an attempt to dereference a null object reference.
    /// </summary>
    public class NullReferenceException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/NullReferenceException.cs
        public NullReferenceException() : base("Object reference not set to an instance of an object.") { }

        public NullReferenceException(string? message) : base(message) { }

        public NullReferenceException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
