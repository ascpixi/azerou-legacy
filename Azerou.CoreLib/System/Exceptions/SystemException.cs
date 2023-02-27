namespace System
{
    /// <summary>
    /// Serves as the base class for system exceptions namespace.
    /// </summary>
    public class SystemException : Exception
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/SystemException.cs
        public SystemException() : base("An unknown SystemException has occured.") { }

        public SystemException(string? message) : base(message) { }

        public SystemException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
