namespace System
{
    /// <summary>
    /// The exception that is thrown when an attempt to load a class fails due to the absence of an entry method.
    /// </summary>
    public class EntryPointNotFoundException : TypeLoadException
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/libraries/System.Private.CoreLib/src/System/EntryPointNotFoundException.cs
        public EntryPointNotFoundException() : base("Entry point was not found.") { }

        public EntryPointNotFoundException(string? message) : base(message) { }

        public EntryPointNotFoundException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
