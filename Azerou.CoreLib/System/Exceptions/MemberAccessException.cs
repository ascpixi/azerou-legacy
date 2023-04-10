namespace System
{
    /// <summary>
    /// The exception that is thrown when an attempt to access a class member fails.
    /// </summary>
    public class MemberAccessException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/MemberAccessException.cs
        public MemberAccessException() : base("Cannot access member.") { }

        public MemberAccessException(string? message) : base(message) { }
    }
}
