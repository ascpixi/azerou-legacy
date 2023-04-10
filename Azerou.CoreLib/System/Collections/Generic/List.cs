namespace System.Collections.Generic
{
    /// <summary>
    /// Represents a strongly typed list of objects that can be accessed by index.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    public class List<T> : IList<T>, IEnumerable<T>, IEnumerable
    {
        private T[] items;
        private int count;

        public List() : this(0)
        {
        }

        public List(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            items = capacity == 0 ? Array.Empty<T>() : new T[capacity];
        }

        public int Capacity {
            get => items.Length;
            set {
                if (value < count)
                    throw new ArgumentOutOfRangeException(nameof(value));

                if (value != items.Length) {
                    if (value > 0) {
                        T[] newItems = new T[value];
                        if (count > 0)
                            Array.Copy(items, newItems, count);

                        items = newItems;
                    } else {
                        items = Array.Empty<T>();
                    }
                }
            }
        }

        public int Count => count;

        bool ICollection<T>.IsReadOnly => false;

        public T this[int index] {
            get {
                if (index < 0 || index >= count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return items[index];
            }
            set {
                if (index < 0 || index >= count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (count == items.Length)
                EnsureCapacity(count + 1);

            items[count++] = item;
        }

        public void AddRange(IEnumerable<T> collection)
        {
            if (collection is ICollection<T> c) {
                int newCount = count + c.Count;
                if (newCount > items.Length)
                    EnsureCapacity(newCount);

                c.CopyTo(items, count);
                count = newCount;
            } else {
                foreach (T item in collection) {
                    Add(item);
                }
            }
        }

        public void Clear()
        {
            Array.Clear(items, 0, count);
            count = 0;
        }

        public bool Contains(T item)
        {
            return items.IndexOf(item, end: count) >= 0;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Array.Copy(items, 0, array, arrayIndex, count);
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (count == items.Length)
                EnsureCapacity(count + 1);

            if (index < count)
                Array.Copy(items, index, items, index + 1, count - index);

            items[index] = item;
            count++;
        }

        public void InsertRange(int index, IEnumerable<T> collection)
        {
            if (index < 0 || index > count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (collection is ICollection<T> c) {
                int newCount = count + c.Count;
                if (newCount > items.Length)
                    EnsureCapacity(newCount);

                if (index < count)
                    Array.Copy(items, index, items, index + c.Count, count - index);

                c.CopyTo(items, index);
                count = newCount;
            } else {
                foreach (T item in collection) {
                    Insert(index++, item);
                }
            }
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index < 0)
                return false;

            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
                throw new ArgumentOutOfRangeException(nameof(index));
            count--;
            if (index < count)
                Array.Copy(items, index + 1, items, index, count - index);

            items[count] = default!;
        }

        public void RemoveRange(int index, int count)
        {
            if (index < 0 || index + count > this.count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (count > 0) {
                int lastCount = this.count - index - count;
                if (lastCount > 0)
                    Array.Copy(items, index + count, items, index, lastCount);

                Array.Clear(items, this.count - count, count);
                this.count -= count;
            }
        }

        public T[] ToArray()
        {
            T[] array = new T[count];
            Array.Copy(items, 0, array, 0, count);
            return array;
        }

        private void EnsureCapacity(int minCapacity)
        {
            int newCapacity = items.Length == 0 ? 4 : items.Length * 2;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            Capacity = newCapacity;
        }

        public int IndexOf(T item)
        {
            return items.IndexOf(item, end: count);
        }

        public void TrimExcess()
        {
            int threshold = (int)(items.Length * 0.9);
            if (count < threshold)
                Capacity = count;
        }

        // TODO: Implement list enumerators
        IEnumerator<T> IEnumerable<T>.GetEnumerator() => throw new NotImplementedException();
        IEnumerator IEnumerable.GetEnumerator() => throw new NotImplementedException();
    }
}
