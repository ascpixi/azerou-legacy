namespace System
{
    /// <summary>
    /// The exception that is thrown when a unit of data is read from or written to an address that is not a multiple of the data size. This class cannot be inherited.
    /// </summary>
    public class DataMisalignedException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/DataMisalignedException.cs
        public DataMisalignedException() : base("A datatype misalignment was detected in a load or store instruction.") { }

        public DataMisalignedException(string? message) : base(message) { }

        public DataMisalignedException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
