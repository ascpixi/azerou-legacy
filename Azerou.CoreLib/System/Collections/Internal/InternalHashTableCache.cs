using System;
using System.Collections.Generic;

namespace System.Collections.Internal
{
    /// <summary>
    /// Represents a cache hash-table.
    /// </summary>
    /// <typeparam name="TKey">The type of the key objects.</typeparam>
    /// <typeparam name="TValue">The type of the value objects.</typeparam>
    internal abstract class InternalHashTableCache<TKey, TValue> : InternalHashTable<TKey, TValue>
        where TKey: notnull, IEquatable<TKey>
    {
        /// <summary>
        /// Creates a new value from the given <see cref="TKey"/> instance.
        /// Used when a cache miss is encountered.
        /// </summary>
        /// <param name="from">The key to create the new value from.</param>
        /// <returns>The newly created value.</returns>
        public abstract TValue CreateNewUncachedValue(TKey from);

        /// <summary>
        /// Gets the cached value for the given key, or creates a new value using
        /// the <see cref="CreateNewUncachedValue(TKey)"/> method if there isn't
        /// a cached object associated with the given key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>Either the retrieved cached value, or the return value of the value factory method.</returns>
        public TValue GetOrAdd(TKey key)
        {
            if(TryGetValue(key, out var value)) {
                return value;
            }

            var createdValue = CreateNewUncachedValue(key);
            Add(key, createdValue);
            return createdValue;
        }
    }
}
