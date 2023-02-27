namespace System
{
    /// <summary>
    /// The exception that is thrown when one of the arguments provided to a method is not valid.
    /// </summary>
    public class ArgumentException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/ArgumentException.cs
        private readonly string? _paramName;

        public ArgumentException() : base("Value does not fall within the expected range.") { }

        public ArgumentException(string? message) : base(message) { }

        public ArgumentException(string? message, Exception? innerException) : base(message, innerException) { }

        public ArgumentException(string? message, string? paramName, Exception? innerException)  : base(message, innerException)
        {
            _paramName = paramName;
        }

        public ArgumentException(string? message, string? paramName) : base(message)
        {
            _paramName = paramName;
        }

        /// <summary>
        /// Gets the name of the parameter that causes this exception.
        /// </summary>
        public virtual string? ParamName => _paramName;
    }
}
