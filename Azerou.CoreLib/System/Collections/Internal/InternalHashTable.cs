namespace System.Collections.Internal
{
    /// <summary>
    /// Represents a key-to-value mapping using an hash-table. Used internally within the Azerou core library.
    /// </summary>
    /// <typeparam name="TKey">The type of the key objects.</typeparam>
    /// <typeparam name="TValue">The type of the value objects.</typeparam>
    internal class InternalHashTable<TKey, TValue> where TKey : notnull, IEquatable<TKey>
    {
        private class Entry
        {
            public TKey Key;
            public TValue Value;
            public int Hash;
            public Entry Next;

            public Entry(TKey key, TValue value, int hash)
            {
                Key = key;
                Value = value;
                Hash = hash;
            }
        }

        private Entry[] _entries;
        private int _count;
        private int _capacity;
        protected readonly object _syncRoot = new();
        private const int _loadFactor = 3;
        private const int _resizeThreshold = 4;
        private const int _defaultCapacity = 16;

        /// <summary>
        /// Creates a hash-table with the default initial capacity.
        /// </summary>
        public InternalHashTable() : this(_defaultCapacity) { }

        /// <summary>
        /// Creates a hash-table with the specified initial capacity.
        /// </summary>
        /// <param name="capacity">The initial capacity of the dictionary.</param>
        public InternalHashTable(int capacity)
        {
            _entries = new Entry[capacity];
            _capacity = capacity;
        }

        /// <summary>
        /// Adds the given key-to-value mapping to the hash-table.
        /// </summary>
        /// <param name="key">The key of the key-value pair.</param>
        /// <param name="value">The value of the key-value pair.</param>
        public void Add(TKey key, TValue value)
        {
            int hash = key.GetHashCode();

            lock(_syncRoot) {
                if (_count + 1 > _capacity / _resizeThreshold) {
                    Resize();
                }

                int index = hash % _capacity;

                Entry entry = _entries[index];
                while (entry != null) {
                    if (entry.Key.Equals(key)) {
                        entry.Value = value;
                        return;
                    }

                    entry = entry.Next;
                }

                entry = new Entry(key, value, hash);
                entry.Next = _entries[index];
                _entries[index] = entry;
                _count++;
            }
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value"/> parameter. This parameter is passed uninitialized.</param>
        /// <returns><see langword="true"/> if the <see cref="InternalHashTable{TKey, TValue}"/> contains an element with the specified <paramref name="key"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            int hash = key.GetHashCode();

            lock(_syncRoot) {
                int index = hash % _capacity;

                Entry entry = _entries[index];
                while (entry != null) {
                    if (entry.Key.Equals(key)) {
                        value = entry.Value;
                        return true;
                    }

                    entry = entry.Next;
                }
            }

            value = default!;
            return false;
        }

        private void Resize()
        {
            int newCapacity = _capacity * _loadFactor;
            var newEntries = new Entry[newCapacity];

            for (int i = 0; i < _entries.Length; i++) {
                Entry entry = _entries[i];
                while (entry != null) {
                    Entry next = entry.Next;

                    int newIndex = entry.Hash % newCapacity;
                    entry.Next = newEntries[newIndex];
                    newEntries[newIndex] = entry;

                    entry = next;
                }
            }

            _entries = newEntries;
            _capacity = newCapacity;
        }
    }
}