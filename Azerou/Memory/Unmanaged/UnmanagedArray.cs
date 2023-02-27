using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.Unmanaged
{
    /// <summary>
    /// Represents an array on the unmanaged heap.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    internal unsafe ref struct UnmanagedArray<T> where T : unmanaged
    {
        T* array;

        /// <summary>
        /// The length of the array.
        /// </summary>
        public readonly int Length;

        /// <summary>
        /// Allocates a new unmanaged array on the managed heap.
        /// </summary>
        /// <param name="length">The amount of elements to allocate.</param>
        public UnmanagedArray(int length)
        {
            int typeSize;

            unsafe {
                typeSize = sizeof(T);
            }

            array = (T*)Platform.Allocate((ulong)(typeSize * length));
            Length = length;
        }

        public T this[int index]
        {
            get => array[index];
            set => array[index] = value;
        }

        public T this[uint index]
        {
            get => array[index];
            set => array[index] = value;
        }

        public void Dispose()
        {
            Platform.Free(array);
            array = null;
        }
    }
}
