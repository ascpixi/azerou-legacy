namespace System
{
    /// <summary>
    /// The exception that is thrown for errors in an arithmetic, casting, or conversion operation.
    /// </summary>
    public class ArithmeticException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/ArithmeticException.cs
        public ArithmeticException() : base("An error has occured while calculating an arithmethic expression.") { }

        public ArithmeticException(string? message) : base(message) { }

        public ArithmeticException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
