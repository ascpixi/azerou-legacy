using System;
using System.Collections.Generic;

namespace System.Collections
{
    /// <summary>
    /// Represents a nongeneric collection of key/value pairs.
    /// </summary>
    public interface IDictionary : ICollection
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="IDictionary"/> object has a fixed size.
        /// </summary>
        public bool IsFixedSize { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="IDictionary"/> object is read-only.
        /// </summary>
        public bool IsReadOnly { get; }

        /// <summary>
        /// Gets or sets the element with the specified key.
        /// </summary>
        /// <param name="key">The key of the element to get or set.</param>
        /// <returns>The element with the specified key, or <see langword="null"/> if the key does not exist.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
        /// <exception cref="NotSupportedException">The property is set and the <see cref="IDictionary"/> object is read-only or the property is set, key does not exist in the collection, and the <see cref="IDictionary"/> has a fixed size.</exception>
        public object? this[object key] { get; set; }

        /// <summary>
        /// Gets an <see cref="ICollection"/> object containing the keys of the <see cref="IDictionary"/> object.
        /// </summary>
        public ICollection Keys { get; }

        /// <summary>
        /// Gets an <see cref="ICollection"/> object containing the values in the <see cref="IDictionary"/> object.
        /// </summary>
        public ICollection Values { get; }

        /// <summary>
        /// Adds an element with the provided key and value to the <see cref="IDictionary"/> object.
        /// </summary>
        /// <param name="key">The <see cref="object"/> to use as the key of the element to add.</param>
        /// <param name="value">The <see cref="object"/> to use as the value of the element to add.</param>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">An element with the same key already exists in the <see cref="IDictionary"/> object.</exception>
        /// <exception cref="NotSupportedException">The <see cref="IDictionary"/> is read-only or has a fixed size.</exception>
        public void Add(object key, object? value);

        /// <summary>
        /// Removes all elements from the <see cref="IDictionary"/> object.
        /// </summary>
        /// <exception cref="NotSupportedException">The <see cref="IDictionary"/> object is read-only.</exception>
        public void Clear();

        /// <summary>
        /// Determines whether the <see cref="IDictionary"/> object contains an element with the specified key.
        /// </summary>
        /// <param name="key">The key to locate in the <see cref="IDictionary"/> object.</param>
        /// <returns><see langword="true"/> if the <see cref="IDictionary"/> contains an element with the key; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
        public bool Contains(object key);

        /// <summary>
        /// Returns an <see cref="IDictionaryEnumerator"/> object for the <see cref="IDictionary"/> object.
        /// </summary>
        /// <returns>An <see cref="IDictionaryEnumerator"/> object for the <see cref="IDictionary"/> object.</returns>
        public new IDictionaryEnumerator GetEnumerator();

        /// <summary>
        /// Removes the element with the specified key from the <see cref="IDictionary"/> object.
        /// </summary>
        /// <param name="key">The key of the element to remove.</param>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
        /// <exception cref="NotSupportedException">The <see cref="IDictionary"/> object is read-only or has a fixed size.</exception>
        public void Remove(object key);
    }
}
