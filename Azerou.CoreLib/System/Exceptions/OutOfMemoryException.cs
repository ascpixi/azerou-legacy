namespace System
{
    /// <summary>
    /// The exception that is thrown when there is not enough memory to continue the execution of a program.
    /// </summary>
    public class OutOfMemoryException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/OutOfMemoryException.cs
        public OutOfMemoryException() : base("Out of memory.") { }

        public OutOfMemoryException(string? message) : base(message) { }

        public OutOfMemoryException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
