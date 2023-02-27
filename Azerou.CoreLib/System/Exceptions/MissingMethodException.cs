namespace System
{
    #region Member Access Related

    /// <summary>
    /// The exception that is thrown when there is an attempt to dynamically access a method that does not exist.
    /// </summary>
    public sealed class MissingMethodException : MissingMemberException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/MissingMethodException.cs
        public MissingMethodException() : base("Attempted to access a missing method.") { }

        public MissingMethodException(string? message) : base(message) { }

        public MissingMethodException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
