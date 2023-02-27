using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.Unmanaged
{
    /// <summary>
    /// Represents a reference to a structure on the unmanaged heap.
    /// </summary>
    /// <typeparam name="T">The type of the structure.</typeparam>
    internal unsafe struct UnmanagedReference<T> where T : unmanaged
    {
         T* reference;

        /// <summary>
        /// Allocates a <see langword="default"/> object of type <see cref="T"/> on the unmanaged heap,
        /// and returns an unmanaged reference to said object.
        /// </summary>
        public UnmanagedReference()
        {
            reference = (T*)Platform.Allocate((ulong)sizeof(T));
            Platform.ZeroMemory(reference, (ulong)sizeof(T));
        }

        /// <summary>
        /// Allocates an object of type <see cref="T"/> on the unmanaged heap, sets its bytes to the given
        /// <paramref name="value"/>, and returns an unmanaged reference to said object.
        /// </summary>
        /// <param name="value">An instance of the <typeparamref name="T"/> value type to assign to the newly allocated memory region on the unmanaged heap.</param>
        public UnmanagedReference(T value)
        {
            reference = (T*)Platform.Allocate((ulong)sizeof(T));
            *reference = value;
        }

        /// <summary>
        /// Whether this <see cref="UnmanagedReference{T}"/> is a null reference.
        /// </summary>
        public bool IsNull => reference == null;

        /// <summary>
        /// Whether this <see cref="UnmanagedReference{T}"/> is not a null reference, and refers to
        /// a valid object on the unmanaged heap.
        /// </summary>
        public bool IsNotNull => reference != null;

        /// <summary>
        /// Obtains a pointer to the object that this reference points to.
        /// </summary>
        public T* Dereference() => reference;

        public void Dispose()
        {
            Platform.Free(reference);
            reference = null;
        }
    }
}
