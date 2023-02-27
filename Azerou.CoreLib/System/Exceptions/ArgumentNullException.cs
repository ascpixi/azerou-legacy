namespace System
{
    /// <summary>
    /// The exception that is thrown when a null reference is passed to a method that does not accept it as a valid argument.
    /// </summary>
    public class ArgumentNullException : ArgumentException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/ArgumentNullException.cs
        public ArgumentNullException() : base("Value cannot be null.") { }

        public ArgumentNullException(string? paramName) : base("The argument '" + paramName + "' cannot be null.", paramName) { }

        public ArgumentNullException(string? paramName, string? message) : base(message, paramName) { }

        public ArgumentNullException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
