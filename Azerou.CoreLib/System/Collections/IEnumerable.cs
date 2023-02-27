namespace System.Collections
{
    /// <summary>
    /// Exposes an enumerator, which supports a simple iteration over a non-generic collection.
    /// </summary>
    public interface IEnumerable
    {
        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An <see cref="IEnumerator"/> object that can be used to iterate through the collection.</returns>
        public IEnumerator GetEnumerator();
    }
}
