namespace System
{
    #region Member Access Related

    /// <summary>
    /// The exception that is thrown when there is an attempt to dynamically access a class member that does not exist or that is not declared as public. If a member in a class library has been removed or renamed, recompile any assemblies that reference that library.
    /// </summary>
    public class MissingMemberException : MemberAccessException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/MissingMemberException.cs
        public MissingMemberException() : base("Attempted to access a missing member.") { }

        public MissingMemberException(string? message) : base(message) { }

        public MissingMemberException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
