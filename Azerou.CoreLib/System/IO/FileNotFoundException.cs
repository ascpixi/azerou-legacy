using System;
using System.Collections.Generic;

namespace System.IO
{
    /// <summary>
    /// The exception that is thrown when an attempt to access a file that does not exist on disk fails.
    /// </summary>
    public class FileNotFoundException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/IO/FileNotFoundException.cs
        public FileNotFoundException() : base("Unable to find the specified file.") { }

        public FileNotFoundException(string? message) : base(message) { }

        public FileNotFoundException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
