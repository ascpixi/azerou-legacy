using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory
{
    /// <summary>
    /// Manages pre-allocated heap buffers.
    /// </summary>
    public static class HeapBufferPool
    {
        static class PoolOf<T>
        {
            public static List<T[]> Buffers = new();
            public static List<ulong> Taken = new();

            public static void MarkIndexAsTaken(int index)
                => Taken[index / sizeof(ulong)] |= 1ul << (index % sizeof(ulong));

            public static void MarkIndexAsFree(int index)
                => Taken[index / sizeof(ulong)] &= ~(1ul << (index % sizeof(ulong)));
        }

        const int MAX_BUFFER_LENGTH_DELTA = 4; // max difference between the requested length and the actual length for a buffer to be returned
        const int BUFFER_IS_FRESH = 1 << 31; // represents a buffer that is fresh (guaranteed to be all 0s)
        const int BUFFER_IS_DIRTY = 0 << 31; // represents a buffer that might have been used before

        /// <summary>
        /// Returns a buffer that is guaranteed to be equal or higher to the specified <paramref name="length"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the buffer.</typeparam>
        /// <param name="length"></param>
        /// <returns></returns>
        public static BufferHandle<T> Allocate<T>(int length)
        {
            // Try to find an existing buffer that can be larger than
            // legnth by MAX_BUFFER_LENGTH_DELTA.
            for (int i = 0; i < PoolOf<T>.Buffers.Count; i++) {
                var buffer = PoolOf<T>.Buffers[i];

                if (buffer.Length < length)
                    continue;

                int lengthDelta = PoolOf<T>.Buffers[i].Length - length;
                if (lengthDelta < MAX_BUFFER_LENGTH_DELTA) {
                    PoolOf<T>.MarkIndexAsTaken(i);
                    return new BufferHandle<T>(buffer, i, BUFFER_IS_DIRTY);
                }
            }

            // Couldn't find suitable existing buffer, allocate a new one.
            var newBuffer = new T[length];
            PoolOf<T>.Buffers.Add(newBuffer);
            if(PoolOf<T>.Taken.Count < PoolOf<T>.Buffers.Count / sizeof(ulong)) {
                // Allocate next ulong to the bitmap if there's not enough to store
                // taken/free information for this buffer
                PoolOf<T>.Taken.Add(0x00);
            }

            int bufferIndex = PoolOf<T>.Buffers.Count - 1;
            PoolOf<T>.MarkIndexAsTaken(bufferIndex);
            return new BufferHandle<T>(newBuffer, bufferIndex, BUFFER_IS_FRESH);
        }

        /// <summary>
        /// Returns a buffer that is guaranteed to be equal or higher to the specified <paramref name="length"/>
        /// and fills the buffer with default values.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="length"></param>
        /// <returns></returns>
        public static BufferHandle<T> AllocateZero<T>(int length)
        {
            var handle = Allocate<T>(length);
            handle.Buffer.Clear();
            return handle;
        }

        public static BufferHandle<T> AllocateExact<T>(int length)
        {

        }

        public static BufferHandle<T> AllocateZeroExact<T>(int length)
        {

        }

        public static void Free<T>(BufferHandle<T> buffer)
            => PoolOf<T>.MarkIndexAsFree(buffer.InternalIndex & ~(1 << 31));
    }

    public readonly struct BufferHandle<T> : IDisposable
    {
        /// <summary>
        /// The reference to the buffer this handle represents.
        /// </summary>
        public readonly T[] Buffer;

        /// <summary>
        /// The index of the buffer in the internal <see cref="HeapBufferPool{T}"/> buffer collection.
        /// The last bit represents whether the buffer is "fresh"; that is, has been newly allocated,
        /// and no other method has written to said buffer.
        /// </summary>
        internal readonly int InternalIndex;

        internal bool Fresh {
            get => (InternalIndex | 0)
        }

        internal BufferHandle(T[] buffer, int index, int flagBitmask)
        {
            Buffer = buffer;
            InternalIndex = index | flagBitmask;
        }

        public override void Dispose() => HeapBufferPool.Free(this);

        public static implicit operator T[](BufferHandle<T> self) => self.Buffer;
    }
}
