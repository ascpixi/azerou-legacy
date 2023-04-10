// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Collections.Generic
{
    /// <summary>
    /// The exception that is thrown when the key specified for accessing an element in a collection does not match any key in the collection.
    /// </summary>
    public class KeyNotFoundException : SystemException
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/KeyNotFoundException.cs#L10
        public KeyNotFoundException() : base("The given key was not present in the dictionary.") { }

        public KeyNotFoundException(string? message) : base(message) { }
    }
}