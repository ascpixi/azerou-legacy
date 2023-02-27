namespace System
{
    /// <summary>
    /// The exception that is thrown when type-loading failures occur.
    /// </summary>
    public class TypeLoadException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/TypeLoadException.cs
        public TypeLoadException() : base("Failure has occurred while loading a type.") { }

        public TypeLoadException(string? message) : base(message) { }

        public TypeLoadException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
