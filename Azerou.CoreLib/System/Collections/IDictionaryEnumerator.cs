using System;
using System.Collections.Generic;

namespace System.Collections
{
    /// <summary>
    /// Enumerates the elements of a nongeneric dictionary.
    /// </summary>
    public interface IDictionaryEnumerator : IEnumerator
    {
        /// <summary>
        /// Gets both the key and the value of the current dictionary entry.
        /// </summary>
        /// <exception cref="InvalidOperationException">The <see cref="IDictionaryEnumerator"/> is positioned before the first entry of the dictionary or after the last entry.</exception>
        public DictionaryEntry Entry { get; }

        /// <summary>
        /// Gets the key of the current dictionary entry.
        /// </summary>
        /// <exception cref="InvalidOperationException">The <see cref="IDictionaryEnumerator"/> is positioned before the first entry of the dictionary or after the last entry.</exception>
        public object Key { get; }

        /// <summary>
        /// Gets the value of the current dictionary entry.
        /// </summary>
        /// <exception cref="InvalidOperationException">The <see cref="IDictionaryEnumerator"/> is positioned before the first entry of the dictionary or after the last entry.</exception>
        public object? Value { get; }
    }
}
