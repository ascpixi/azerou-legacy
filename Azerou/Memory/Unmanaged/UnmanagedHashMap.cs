using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.Unmanaged
{
    // TODO: test this
    /// <summary>
    /// Represents a hash map on the unmanaged heap.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    internal unsafe ref struct UnmanagedHashMap<TKey, TValue>
        where TKey : unmanaged, IEquatable<TKey>
        where TValue : unmanaged
    {
        private struct Entry
        {
            public TKey Key;
            public UnmanagedReference<Entry> Next;
            public TValue Value;
            public int Hash;

            public Entry(TKey key, TValue value, int hash)
            {
                Key = key;
                Value = value;
                Hash = hash;
            }
        }

        private UnmanagedArray<UnmanagedReference<Entry>> entries;
        private int count;
        private int capacity;
        private const int LoadFactor = 3;
        private const int ResizeThreshold = 4;
        private const int DefaultCapacity = 16;

        /// <summary>
        /// Creates an unmanaged hash-map with the default initial capacity.
        /// </summary>
        public UnmanagedHashMap() : this(DefaultCapacity) { }

        /// <summary>
        /// Creates a hash-table with the specified initial capacity.
        /// </summary>
        /// <param name="capacity">The initial capacity of the dictionary.</param>
        public UnmanagedHashMap(int capacity)
        {
            entries = new UnmanagedArray<UnmanagedReference<Entry>>(capacity);
            this.capacity = capacity;
        }

        /// <summary>
        /// Adds the given key-to-value mapping to the hash-table.
        /// </summary>
        /// <param name="key">The key of the key-value pair.</param>
        /// <param name="value">The value of the key-value pair.</param>
        public void Add(TKey key, TValue value)
        {
            int hash = key.GetHashCode();

            if (count + 1 > capacity / ResizeThreshold)
            {
                Resize();
            }

            int index = hash % capacity;

            var entryReference = entries[index];
            while (entryReference.IsNotNull)
            {
                var ientry = entryReference.Dereference();

                if (ientry->Key.Equals(key))
                {
                    ientry->Value = value;
                    return;
                }

                entryReference = ientry->Next;
            }

            entryReference = new UnmanagedReference<Entry>();
            var entry = entryReference.Dereference();
            entry->Key = key;
            entry->Value = value;
            entry->Hash = hash;
            entry->Next = entries[index];
            entries[index] = entryReference;
            count++;
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value"/> parameter. This parameter is passed uninitialized.</param>
        /// <returns><see langword="true"/> if the <see cref="UnmanagedHashMap{TKey, TValue}"/> contains an element with the specified <paramref name="key"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            int hash = key.GetHashCode();

            int index = hash % capacity;

            var entryReference = entries[index];
            while (entryReference.IsNotNull)
            {
                var entry = entryReference.Dereference();
                if (entry->Key.Equals(key))
                {
                    value = entry->Value;
                    return true;
                }

                entryReference = entry->Next;
            }

            value = default!;
            return false;
        }

        public bool TryGetKeyValueReference(TKey key, out TKey* first, out TValue* second)
        {
            int hash = key.GetHashCode();

            int index = hash % capacity;

            var entryReference = entries[index];
            while (entryReference.IsNotNull) {
                var entry = entryReference.Dereference();
                if (entry->Key.Equals(key)) {
                    first = &entry->Key;
                    second = &entry->Value;
                    return true;
                }

                entryReference = entry->Next;
            }

            first = null;
            second = null;
            return false;
        }

        public bool TryGetValueReference(TKey key, out TValue* value)
        {
            int hash = key.GetHashCode();

            int index = hash % capacity;

            var entryReference = entries[index];
            while (entryReference.IsNotNull)
            {
                var entry = entryReference.Dereference();
                if (entry->Key.Equals(key))
                {
                    value = &entry->Value;
                    return true;
                }

                entryReference = entry->Next;
            }

            value = null;
            return false;
        }

        private void Resize()
        {
            int newCapacity = capacity * LoadFactor;
            var newEntries = new UnmanagedArray<UnmanagedReference<Entry>>(newCapacity);

            for (int i = 0; i < entries.Length; i++)
            {
                var entryReference = entries[i];
                while (entryReference.IsNotNull)
                {
                    var entry = entryReference.Dereference();
                    var next = entry->Next;

                    int newIndex = entry->Hash % newCapacity;
                    entry->Next = newEntries[newIndex];
                    newEntries[newIndex] = entryReference;

                    entryReference = next;
                }
            }

            entries = newEntries;
            capacity = newCapacity;
        }

        public bool Erase(TKey key)
        {
            int hash = key.GetHashCode();
            int index = hash % capacity;

            var entryReference = entries[index];
            UnmanagedReference<Entry> previousEntryReference = default;

            while (entryReference.IsNotNull) {
                var entry = entryReference.Dereference();
                if (entry->Key.Equals(key)) {
                    if (previousEntryReference.IsNull) {
                        entries[index] = entry->Next;
                    } else {
                        previousEntryReference.Dereference()->Next = entry->Next;
                    }

                    count--;
                    return true;
                }

                previousEntryReference = entryReference;
                entryReference = entry->Next;
            }

            return false;
        }

        public void Dispose()
        {
            for (int i = 0; i < entries.Length; i++)
            {
                var entryReference = entries[i];
                while(entryReference.IsNotNull)
                {
                    var next = entryReference.Dereference()->Next;
                    entryReference.Dispose();
                    entryReference = next;
                }
            }

            entries.Dispose();
        }
    }
}
