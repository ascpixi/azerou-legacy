namespace System
{
    #region Member Access Related

    /// <summary>
    /// The exception that is thrown when there is an attempt to dynamically access a field that does not exist. If a field in a class library has been removed or renamed, recompile any assemblies that reference that library.
    /// </summary>
    public class MissingFieldException : MissingMemberException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/MissingFieldException.cs
        public MissingFieldException() : base("Attempted to access a non-existing field.") { }

        public MissingFieldException(string? message) : base(message) { }

        public MissingFieldException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
