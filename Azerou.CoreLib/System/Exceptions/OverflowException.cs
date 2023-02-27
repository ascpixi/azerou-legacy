namespace System
{
    /// <summary>
    /// The exception that is thrown when an arithmetic, casting, or conversion operation in a checked context results in an overflow.
    /// </summary>
    public class OverflowException : ArithmeticException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/OverflowException.cs
        public OverflowException() : base("Arithmetic operation resulted in an overflow.") { }

        public OverflowException(string? message) : base(message) { }

        public OverflowException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
