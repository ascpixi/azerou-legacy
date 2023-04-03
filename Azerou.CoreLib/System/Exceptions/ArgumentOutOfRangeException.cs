namespace System
{
    /// <summary>
    /// The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.
    /// </summary>
    public class ArgumentOutOfRangeException : ArgumentException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/ArgumentOutOfRangeException.cs
        private readonly object? _actualValue;

        public ArgumentOutOfRangeException()
            : base("Specified argument was out of the range of valid values.") { }

        public ArgumentOutOfRangeException(string? paramName)
            : base("The argument '" + paramName + "' was out of the range of valid values.", paramName) { }

        public ArgumentOutOfRangeException(string? paramName, string? message) : base(message, paramName) { }

        public ArgumentOutOfRangeException(string? message, Exception? innerException) : base(message, innerException) { }

        public ArgumentOutOfRangeException(string? paramName, object? actualValue)
            : base("The argument '" + paramName + "' (" + actualValue?.ToString() ?? "null" + ") was out of the range of valid values.", paramName)
        {
            _actualValue = actualValue;
        }

        public ArgumentOutOfRangeException(string? paramName, object? actualValue, string? message) : base(message, paramName)
        {
            _actualValue = actualValue;
        }

        /// <summary>
        /// Gets the argument value that causes this exception.
        /// </summary>
        public object? ActualObject => _actualValue;
    }
}
