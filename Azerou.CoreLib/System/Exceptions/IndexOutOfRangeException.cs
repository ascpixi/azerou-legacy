namespace System
{
    #region Argument Exceptions
    #endregion

    /// <summary>
    /// The exception that is thrown when an attempt is made to access an element of an array or collection with an index that is outside its bounds.
    /// </summary>
    public class IndexOutOfRangeException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/IndexOutOfRangeException.cs
        public IndexOutOfRangeException() : base("Index was outside the bounds of the array.") { }

        public IndexOutOfRangeException(string? message) : base(message) { }

        public IndexOutOfRangeException(string? message, Exception? innerException) : base(message, innerException) { }

    }
}
