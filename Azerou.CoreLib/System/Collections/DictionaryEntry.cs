using System;
using System.Collections.Generic;

namespace System.Collections
{
    /// <summary>
    /// Defines a dictionary key/value pair that can be set or retrieved.
    /// </summary>
    public struct DictionaryEntry
    {
        /// <summary>
        /// Gets or sets the key in the key/value pair.
        /// </summary>
        public object Key { get; set; }

        /// <summary>
        /// Gets or sets the value in the key/value pair.
        /// </summary>
        public object? Value { get; set; }

        /// <summary>
        /// Initializes an instance of the <see cref="DictionaryEntry"/> type with the specified key and value.
        /// </summary>
        /// <param name="key">The object defined in each key/value pair.</param>
        /// <param name="value">The definition associated with <paramref name="key"/>.</param>
        public DictionaryEntry(object key, object? value)
        {
            Key = key;
            Value = value;
        }

        /// <summary>
        /// Deconstructs the current <see cref="DictionaryEntry"/>.
        /// </summary>
        /// <param name="key">The key of the current <see cref="DictionaryEntry"/>.</param>
        /// <param name="value">The value of the current <see cref="DictionaryEntry"/>.</param>
        public void Deconstruct(out object key, out object? value)
        {
            key = Key;
            value = Value;
        }
    }
}
