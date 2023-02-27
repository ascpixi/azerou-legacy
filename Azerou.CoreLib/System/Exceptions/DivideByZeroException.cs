namespace System
{
    /// <summary>
    /// The exception that is thrown when there is an attempt to divide an integral or Decimal value by zero.
    /// </summary>
    public class DivideByZeroException : ArithmeticException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/DivideByZeroException.cs
        public DivideByZeroException() : base("Attempted to divide by zero.") { }

        public DivideByZeroException(string? message) : base(message) { }

        public DivideByZeroException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
