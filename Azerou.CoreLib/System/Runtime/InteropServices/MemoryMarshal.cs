using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Provides methods to interoperate with <see cref="Memory{T}"/>,
    /// <see cref="ReadOnlyMemory{T}"/>, <see cref="Span{T}"/>, and
    /// <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    public static class MemoryMarshal
    {
        /// <summary>
        /// Returns a reference to the 0th element of array. If the array is empty, returns a reference to where the 0th element would have been stored. Such a reference may be used for pinning but must never be dereferenced.
        /// </summary>
        /// <typeparam name="T">The type of the array elements.</typeparam>
        /// <param name="array">The array to analyze.</param>
        /// <returns>A reference to the 0th element in <paramref name="array"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T GetArrayDataReference<T>(T[] array) => ref Unsafe.As<byte, T>(ref Unsafe.As<RawArrayData>(array).Data);
    }
}
