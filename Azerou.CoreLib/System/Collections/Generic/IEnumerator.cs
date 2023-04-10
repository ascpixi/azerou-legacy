namespace System.Collections.Generic
{
    /// <summary>
    /// Supports a simple iteration over a generic collection.
    /// </summary>
    /// <typeparam name="T">The type of objects to enumerate. This type parameter is covariant.</typeparam>
    public interface IEnumerator<out T> : IEnumerator
    {
        /// <summary>
        /// Gets the element in the collection at the current position of the enumerator.
        /// </summary>
        public new T Current { get;}
    }

    /// <summary>
    /// Implements a simple <see cref="IEnumerator{T}"/> that can iterate over an
    /// <see cref="IList{T}"/> instance.
    /// </summary>
    internal class ListEnumerator<T> : IEnumerator<T>
    {
        readonly IList<T> list;
        int position = -1;

        public ListEnumerator(IList<T> list)
        {
            this.list = list;
        }

        public T Current => list[position];

        object IEnumerator.Current => list[position]!;

        public bool MoveNext()
        {
            position++;
            return (position < list.Count);
        }

        public void Reset()
        {
            position = -1;
        }
    }
}
