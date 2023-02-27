namespace System
{
    /// <summary>
    /// The exception that is thrown when there are multiple incompatible interface methods overriding another method.
    /// </summary>
    public class AmbiguousImplementationException : Exception
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/libraries/System.Private.CoreLib/src/System/Runtime/AmbiguousImplementationException.cs
        public AmbiguousImplementationException() : base("Ambiguous implementation found.") { }

        public AmbiguousImplementationException(string? message) : base(message) { }

        public AmbiguousImplementationException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
