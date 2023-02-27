namespace System.Collections.Generic
{
    public class Queue<T> : IEnumerable<T>, ICollection
    {
        List<T> list;

        public Queue(int initsize = 256)
        {
            list = new List<T>(initsize);
        }

        public T Tail {
            get {
                if (Count == 0)
                    return default;
                else {
                    return list[list.Count - 1];
                }
            }
        }

        public T Head {
            get {
                if (Count == 0)
                    return default;
                else {
                    return list[0];
                }
            }
        }

        public int Count => list.Count;


        public void Enqueue(T item)
        {
            list.Add(item);
        }

        public T Dequeue()
        {
            if (list.Count == 0)
                return default;

            list.Count--;
            return list[list.Count];
        }

        #region Interface Implementations
        public IEnumerator<T> GetEnumerator() => new ListEnumerator<T>(list);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool IsReadOnly => false;

        public bool IsSynchronized => false;

        public object SyncRoot => this;

        public void CopyTo(Array array, int index)
        {
            if(array.)

            for (int i = index; i < Math.Min(array.Length, Count); i++) {

            }
        }
        #endregion
    }
}
