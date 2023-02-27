namespace System
{
    /// <summary>
    /// The exception that is thrown when an attempt is made to store an element of the wrong type within an array.
    /// </summary>
    public class ArrayTypeMismatchException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/ArrayTypeMismatchException.cs
        public ArrayTypeMismatchException() : base("Attempted to access an element as a type incompatible with the array.") { }

        public ArrayTypeMismatchException(string? message) : base(message) { }

        public ArrayTypeMismatchException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
