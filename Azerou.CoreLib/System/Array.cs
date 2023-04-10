using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Internal.Runtime;
using Internal.Runtime.CompilerHelpers;

namespace System
{
    /// <summary>
    /// Provides methods for creating, manipulating, searching, and sorting arrays, thereby serving as the base class for all arrays in the common language runtime.
    /// </summary>
    // In Azerou, the non-generic implementation of Array is kept to a minimum.
    // The referencing of the Array class, in a non-static context, is discouraged, and
    // the generic, Array<T> version, should be used instead.
    public abstract unsafe partial class Array
#if !GC_IMPLEMENTED
        : IDisposable
#endif
    {
        internal int _numComponents;

        /// <summary>
        /// Gets the maximum number of elements that may be contained in an array.
        /// </summary>
        public const int MaxLength = 0x7FFFFFC7;

        /// <summary>
        /// Gets the total number of elements in all the dimensions of the <see cref="Array"/>.
        /// </summary>
        public int Length => checked((int)Unsafe.As<RawArrayData>(this).Length);

        // This ctor exists solely to prevent C# from generating a protected .ctor that violates the surface area.
        private protected Array() { }

#if !GC_IMPLEMENTED
        public override void Dispose()
        {
            if(Length != 0) {
                // Avoid deallocating empty arrays when in a non-GC environment
                base.Dispose();
            }
        }
#endif

        // This is the classlib-provided "get array MethodTable" function that will be invoked whenever the runtime
        // needs to know the base type of an array.
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Test.CoreLib/src/System/Array.cs
        [RuntimeExport("GetSystemArrayEEType")]
        internal static unsafe MethodTable* GetSystemArrayEEType()
        {
            return EETypePtr.EETypePtrOf<Array>().Pointer;
        }

        private static class EmptyArray<T>
        {
            internal static readonly T[] Value = new T[0];
        }

        /// <summary>
        /// Returns an empty array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T[] Empty<T>()
        {
            return EmptyArray<T>.Value;
        }

        /// <summary>
        /// Clears the contents of an array.
        /// </summary>
        /// <param name="array">The array to clear.</param>
        public static void Clear<T>(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            // TODO: This can be optimized, but we first need a sure-fire way to know the size of the array on the heap.
            for (int i = 0; i < array.Length; i++) {
                array[i] = default!;
            }
        }

        /// <summary>
        /// Sets a range of elements in an array to the default value of each element type.
        /// </summary>
        /// <param name="array">The array whose elements need to be cleared.</param>
        /// <param name="index">The starting index of the range of elements to clear.</param>
        /// <param name="length">The number of elements to clear.</param>
        public static void Clear<T>(T[] array, int index, int length)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if (index <= array.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));

            int end = index + length;
            if (end > array.Length)
                throw new IndexOutOfRangeException($"The sum of 'index' and 'length' ({end}) is greater than the size of 'array' ({array.Length}).");

            for (int i = index; i < end; i++) {
                array[i] = default!;
            }
        }

        #region public static void Copy<T>(...)
        /// <summary>
        /// Copies a range of elements from a sourceArray starting at the first element and pastes them into a destinationArray starting at the first element. The length is specified as a 32-bit integer.
        /// </summary>
        /// <typeparam name="T">The type of elements in the arrays.</typeparam>
        /// <param name="sourceArray">The source array to copy elements from.</param>
        /// <param name="destinationArray">The destination array to paste the elements to.</param>
        /// <param name="length">The number of elements to copy.</param>
        public static void Copy<T>(T[] sourceArray, T[] destinationArray, int length)
        {
            for (int i = 0; i < length; i++) {
                destinationArray[i] = sourceArray[i];
            }
        }

        /// <summary>
        /// Copies a range of elements from a sourceArray starting at the first element and pastes them into a destinationArray starting at the first element. The length is specified as a 64-bit integer.
        /// </summary>
        /// <typeparam name="T">The type of elements in the arrays.</typeparam>
        /// <param name="sourceArray">The source array to copy elements from.</param>
        /// <param name="destinationArray">The destination array to paste the elements to.</param>
        /// <param name="length">The number of elements to copy.</param>
        public static void Copy<T>(T[] sourceArray, T[] destinationArray, long length)
        {
            for (long i = 0; i < length; i++) {
                destinationArray[i] = sourceArray[i];
            }
        }

        /// <summary>
        /// Copies a range of elements from a sourceArray starting at the specified source index and pastes them to a destinationArray starting at the specified destination index. The length and the indexes are specified as 32-bit integers.
        /// </summary>
        /// <typeparam name="T">The type of elements in the arrays.</typeparam>
        /// <param name="sourceArray">The source array to copy elements from.</param>
        /// <param name="sourceIndex">The index in the sourceArray at which copying begins.</param>
        /// <param name="destinationArray">The destination array to paste the elements to.</param>
        /// <param name="destinationIndex">The index in the destinationArray at which pasting begins.</param>
        /// <param name="length">The number of elements to copy.</param>
        public static void Copy<T>(T[] sourceArray, int sourceIndex, T[] destinationArray, int destinationIndex, int length)
        {
            for (int i = 0; i < length; i++) {
                destinationArray[destinationIndex + i] = sourceArray[sourceIndex + i];
            }
        }

        /// <summary>
        /// Copies a range of elements from an Array starting at the specified source index and pastes them to another Array starting at the specified destination index. The length and the indexes are specified as 64-bit integers.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the arrays.</typeparam>
        /// <param name="sourceArray">The array that contains the elements to copy.</param>
        /// <param name="sourceIndex">The index in the sourceArray at which copying begins.</param>
        /// <param name="destinationArray">The array that receives the elements.</param>
        /// <param name="destinationIndex">The index in the destinationArray at which pasting begins.</param>
        /// <param name="length">The number of elements to copy.</param>
        public static void Copy<T>(T[] sourceArray, long sourceIndex, T[] destinationArray, long destinationIndex, long length)
        {
            for (long i = 0; i < length; i++) {
                destinationArray[destinationIndex + i] = sourceArray[sourceIndex + i];
            }
        }
        #endregion

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ref int GetRawMultiDimArrayBounds()
        {
            return ref Unsafe.AddByteOffset(ref _numComponents, (nuint)sizeof(void*));
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Array.NativeAot.cs#L877
        internal static unsafe Array NewMultiDimensionalArray(EETypePtr eeType, int* pLengths, int rank)
        {
            ulong totalLength = 1;
            bool maxArrayDimensionLengthOverflow = false;

            for (int i = 0; i < rank; i++) {
                int length = pLengths[i];
                if (length < 0)
                    throw new OverflowException();
                if (length > MaxLength)
                    maxArrayDimensionLengthOverflow = true;
                totalLength *= (ulong)length;
                if (totalLength > int.MaxValue)
                    throw new OutOfMemoryException(); // "Array dimensions exceeded supported range."
            }

            // Throw this exception only after everything else was validated for backward compatibility.
            if (maxArrayDimensionLengthOverflow)
                throw new OutOfMemoryException(); // "Array dimensions exceeded supported range."

            object v = RuntimeExports.RhpNewArray(eeType.Pointer, (int)totalLength);
            var ret = Unsafe.As<object, Array>(ref v);

            ref int bounds = ref ret.GetRawMultiDimArrayBounds();
            for (int i = 0; i < rank; i++) {
                Unsafe.Add(ref bounds, i) = pLengths[i];
            }

            return ret;
        }
    }

    public class Array<T> : Array {
        /// <summary>
        /// Gets or sets the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element to get or set.</param>
        /// <returns>The element at the specified index.</returns>
        public T this[int index] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get {
                return Unsafe.As<T[]>(this)[index];
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set {
                Unsafe.As<T[]>(this)[index] = value;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T[] Unbox() => Unsafe.As<T[]>(this);
    }

    // We cannot define methods inside Array<T> and make them be recognized when
    // a T[] is used; however, we can use extension methods for this.
    public static class ArrayMethods
    {
        #region Method Group: IndexOf/LastIndexOf
        /// <summary>
        /// Searches for the specified object and returns the index of its first occurrence in the <see cref="Array{T}"/>.
        /// </summary>
        /// <param name="item">The object to locate in the <see cref="Array{T}"/>. The value can be <see langword="null"/> for reference types.</param>
        /// <param name="begin">The index to begin the search from.</param>
        /// <returns>The index of the first occurrence of item within the entire <see cref="Array{T}"/>, if found; otherwise, -1.</returns>
        public static int IndexOf<T>(this T[] self, T item, int begin = 0)
        {
            if (item == null)
                return self.IndexOfNull();

            for (int i = begin; i < self.Length; i++) {
                var c = self[i];
                if (c != null && c.Equals(item)) {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Searches for the specified object and returns the index of its first occurrence in the <see cref="Array{T}"/>.
        /// </summary>
        /// <param name="item">The object to locate in the <see cref="Array{T}"/>. The value can be <see langword="null"/> for reference types.</param>
        /// <param name="begin">The index to begin the search from.</param>
        /// <param name="end">The index to end the search at.</param>
        /// <returns>The index of the first occurrence of item within the entire <see cref="Array{T}"/>, if found; otherwise, -1.</returns>
        public static int IndexOf<T>(this T[] self, T item, int begin = 0, int end = 0)
        {
            if (item == null)
                return self.IndexOfNull();

            if (end > self.Length)
                end = self.Length;

            for (int i = begin; i < end; i++) {
                var c = self[i];
                if (c != null && c.Equals(item)) {
                    return i;
                }
            }

            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int IndexOfNull<T>(this T[] self)
        {
            for (int i = 0; i < self.Length; i++) {
                if (self[i] == null) {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Searches for the specified object and returns the index of its last occurrence in the <see cref="Array{T}"/>.
        /// </summary>
        /// <param name="item">The object to locate in the <see cref="Array{T}"/>. The value can be <see langword="null"/> for reference types.</param>
        /// <returns>The index of the last occurrence of item within the entire <see cref="Array{T}"/>, if found; otherwise, -1.</returns>
        public static int LastIndexOf<T>(this T[] self, T item)
        {
            if (item == null)
                return self.LastIndexOfNull();

            for (int i = self.Length - 1; i >= 0; i--) {
                var c = self[i];
                if (c != null && c.Equals(item)) {
                    return i;
                }
            }

            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int LastIndexOfNull<T>(this T[] self)
        {
            for (int i = self.Length - 1; i >= 0; i--) {
                if (self[i] == null) {
                    return i;
                }
            }

            return -1;
        }
        #endregion

        #region Method Group: Reverse
        /// <summary>
        /// Reverses the order of the elements in the entire <see cref="Array{T}"/>.
        /// </summary>
        public static void ReverseInPlace<T>(T[] self)
        {
            int start = 0;
            int end = self.Length - 1;

            while (start < end) {
                var temp = self[start];
                self[start] = self[end];
                self[end] = temp;

                start++;
                end--;
            }
        }

        /// <summary>
        /// Returns a new <see cref="Array{T}"/> that contains the elements in the original <see cref="Array{T}"/> in reverse order.
        /// </summary>
        /// <returns>A new <see cref="Array{T}"/> with the elements in reverse order.</returns>
        public static T[] Reverse<T>(this T[] self)
        {
            var reversedArray = new T[self.Length];

            for (int i = 0; i < self.Length; i++) {
                reversedArray[i] = self[self.Length - i - 1];
            }

            return reversedArray;
        }
        #endregion

        #region Method Group: Contains
        /// <summary>
        /// Determines whether an element is in the <see cref="Array{T}"/>.
        /// </summary>
        /// <param name="value">The object to locate in the <see cref="Array{T}"/>. The value can be <see langword="null"/> for reference types.</param>
        /// <returns><see langword="true"/> if value is found in the <see cref="Array{T}"/>; otherwise, <see langword="false"/>.</returns>
        public static bool Contains<T>(this T[] self, T value)
        {
            if (value == null)
                return self.ContainsNull();

            for (int i = 0; i < self.Length; i++) {
                var c = self[i];

                if (c != null && c.Equals(value))
                    return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool ContainsNull<T>(this T[] self)
        {
            for (int i = 0; i < self.Length; i++) {
                if (self[i] == null)
                    return true;
            }

            return false;
        }
        #endregion

        #region Method Group: Count/Any
        /// <summary>
        /// Returns the number of elements in the <see cref="Array{T}"/> that satisfy a condition specified by the predicate.
        /// </summary>
        /// <param name="predicate">A function to test each element for a condition.</param>
        /// <returns>The number of elements in the <see cref="Array{T}"/> that satisfy the condition in the predicate.</returns>
        public static int Count<T>(this T[] self, Predicate<T> predicate)
        {
            int c = 0;

            for (int i = 0; i < self.Length; i++) {
                if (predicate(self[i])) {
                    c++;
                }
            }

            return c;
        }

        /// <summary>
        /// Determines whether any element of the <see cref="Array{T}"/> satisfies a condition specified in the predicate.
        /// </summary>
        /// <param name="predicate">A function to test each element for a condition.</param>
        /// <returns><see langword="true"/> if any element in the <see cref="Array{T}"/> satisfies the condition in the predicate; otherwise, <see langword="false"/>.</returns>
        public static bool Any<T>(this T[] self, Predicate<T> predicate)
        {
            for (int i = 0; i < self.Length; i++) {
                if (predicate(self[i])) {
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region Method Group: Sorting
        /// <summary>
        /// Sorts the elements in the <see cref="Array{T}"/>.
        /// </summary>
        /// <returns>A sorted array of elements in the <see cref="Array{T}"/>.</returns>
        public static T[] Sort<T>(this T[] self) where T : IComparable<T>
        {
            var sortedArray = self.Clone();
            sortedArray.QuickSort(0, sortedArray.Length - 1);
            return sortedArray;
        }

        /// <summary>
        /// Sorts the elements in the <see cref="Array{T}"/> in place.
        /// </summary>
        public static void SortInPlace<T>(this T[] self) where T : IComparable<T>
        {
            self.QuickSort(0, self.Length - 1);
        }

        private static void QuickSort<T>(this T[] self, int left, int right) where T : IComparable<T>
        {
            if (left < right) {
                int pivotIndex = self.QSPartition(left, right);
                self.QuickSort(left, pivotIndex - 1);
                self.QuickSort(pivotIndex + 1, right);
            }
        }

        private static int QSPartition<T>(this T[] self, int left, int right) where T : IComparable<T>
        {
            T pivot = self[right];
            int i = left - 1;

            for (int j = left; j < right; j++) {
                if (self[j].CompareTo(pivot) <= 0) {
                    i++;
                    T temp = self[i];
                    self[i] = self[j];
                    self[j] = temp;
                }
            }

            var temp2 = self[i + 1];
            self[i + 1] = self[right];
            self[right] = temp2;

            return i + 1;
        }
        #endregion

        /// <summary>
        /// Transforms the elements in the <see cref="Array{T}"/> by applying a specified transformation function over each element.
        /// </summary>
        /// <typeparam name="TOut">The type of the output elements after transformation.</typeparam>
        /// <param name="transform">The transformation function to apply to each element.</param>
        /// <returns>An array of elements of type <typeparamref name="TOut"/> that are the result of applying the transformation function to each element in the <see cref="Array{T}"/>.</returns>
        public static TOut[] Transform<T, TOut>(this T[] self, ItemTransformer<T, TOut> transform)
        {
            var transformed = new TOut[self.Length];

            for (int i = 0; i < self.Length; i++) {
                transformed[i] = transform(self[i]);
            }

            return transformed;
        }

        /// <summary>
        /// Filters the elements in the <see cref="Array{T}"/> based on a specified condition.
        /// </summary>
        /// <param name="filter">A function to test each element for a condition.</param>
        /// <returns>An array that contains elements from the input <see cref="Array{T}"/> that satisfy the condition in the filter.</returns>
        public static T[] Filter<T>(this T[] self, Predicate<T> filter)
        {
            int c = 0;
            for (int i = 0; i < self.Length; i++) {
                if (filter(self[i])) {
                    c++;
                }
            }

            var filtered = new T[c];
            int j = 0;
            for (int i = 0; i < self.Length; i++) {
                if (filter(self[i])) {
                    filtered[j] = self[i];
                    j++;
                }
            }

            return filtered;
        }

        /// <summary>
        /// Filters the elements in the <see cref="Array{T}"/> based on a specified condition, evaluating the
        /// predicate <see cref="Array.Length"/> times. This method should be used when the predicate is expensive
        /// to calculate.
        /// </summary>
        /// <param name="filter">A function to test each element for a condition.</param>
        /// <returns>An array that contains elements from the input <see cref="Array{T}"/> that satisfy the condition in the filter.</returns>
        public static unsafe T[] FilterCached<T>(this T[] self, Predicate<T> filter)
        {
            if (self.Length > 2048) {
                // stackalloc of bool[] is too dangerous, as we might overflow the stack
                // a hard limit of 2KiB is set for a stackalloc for this function
                // in this case, we use a bitmap using each bit of a byte as a bool
                if (self.Length > 2048 * 8) {
                    // we still can't stackalloc, even with a bitmap; allocate the filter cache on the heap
                    using bool[] cache = new bool[self.Length];
                    int c = 0;

                    for (int i = 0; i < self.Length; i++) {
                        if (filter(self[i])) {
                            c++;
                            cache[i] = true;
                        }
                    }

                    var filtered = new T[c];

                    int j = 0;
                    for (int i = 0; i < self.Length; i++) {
                        if (cache[i]) {
                            filtered[j] = self[i];
                            j++;
                        }
                    }

                    return filtered;
                } else {
                    byte* cacheBitmap = stackalloc byte[self.Length / 8];
                    int c = 0;

                    for (int i = 0; i < self.Length; i++) {
                        int byteIdx = i >> 3; // i / 3
                        int bitIdx = i & 7; // i % 3

                        if (filter(self[i])) {
                            cacheBitmap[byteIdx] |= (byte)(1 << bitIdx);
                            c++;
                        }
                    }

                    var filtered = new T[c];

                    int j = 0;
                    for (int i = 0; i < self.Length; i++) {
                        int byteIdx = i >> 3; // i / 3
                        int bitIdx = i & 7; // i % 3

                        if ((cacheBitmap[byteIdx] & (1 << bitIdx)) != 0) {
                            filtered[j] = self[i];
                            j++;
                        }
                    }

                    return filtered;
                }
            }

            {
                // continue normally
                bool* cache = stackalloc bool[self.Length];
                int c = 0;

                for (int i = 0; i < self.Length; i++) {
                    if (filter(self[i])) {
                        c++;
                        cache[i] = true;
                    }
                }

                var filtered = new T[c];

                int j = 0;
                for (int i = 0; i < self.Length; i++) {
                    if (cache[i]) {
                        filtered[j] = self[i];
                        j++;
                    }
                }

                return filtered;
            }
        }

        /// <summary>
        /// Clears the contents of this array using the default value of the type. 
        /// </summary>
        public static void Clear<T>(this T[] self)
        {
            for (int i = 0; i < self.Length; i++) {
                self[i] = default!;
            }
        }

        /// <summary>
        /// Clears the contents of this array by directly zeroing the memory of the array.
        /// This operation is only safe on structures with fixed layouts, and thus, is constrained
        /// to such types.
        /// </summary>
        public static unsafe void ClearFast<T>(this T[] self) where T : unmanaged
        {
            fixed (T* selfPtr = self) {
                Platform.ZeroMemory(selfPtr, (ulong)(self.Length * sizeof(T)));
            }
        }

        /// <summary>
        /// Creates a shallow copy of the array.
        /// </summary>
        /// <returns>A shallow copy of the array.</returns>
        public static unsafe T[] Clone<T>(this T[] self)
        {
            var clone = new T[self.Length];
            for (int i = 0; i < self.Length; i++) {
                clone[i] = self[i];
            }

            return clone;
        }

        /// <summary>
        /// Returns the first element of a sequence, or a default value if no element is found.
        /// </summary>
        /// <param name="predicate">A function to test each element for a condition.</param>
        /// <returns><see langword="default"/>(<typeparamref name="T"/>) if the array is empty or if no element passes the test specified by <paramref name="predicate"/>; otherwise, the first element in source that passes the test specified by <paramref name="predicate"/>.</returns>
        public static T FirstOrDefault<T>(this T[] self, Predicate<T> predicate)
        {
            for (int i = 0; i < self.Length; i++) {
                if (predicate(self[i])) {
                    return self[i];
                }
            }

            return default!;
        }

        /// <summary>
        /// Returns the first element in a sequence that satisfies a specified condition.
        /// </summary>
        /// <param name="predicate">A function to test each element for a condition.</param>
        /// <returns>The first element in the sequence that passes the test in the specified predicate function.</returns>
        public static T First<T>(this T[] self, Predicate<T> predicate)
        {
            for (int i = 0; i < self.Length; i++) {
                if (predicate(self[i])) {
                    return self[i];
                }
            }

            throw new InvalidOperationException("No elements satisfy the condition in the predicate.");
        }
    }

    /// <summary>
    /// Represents a delegate that transforms an item from its original form to a new, modified form.
    /// </summary>
    /// <typeparam name="TIn">The type of the input item to transform.</typeparam>
    /// <typeparam name="TOut">The type of the output item after transformation.</typeparam>
    /// <param name="item">The input item to transform.</param>
    /// <returns>The output item after transformation.</returns>
    public delegate TOut ItemTransformer<TIn, TOut>(TIn item);

    [StructLayout(LayoutKind.Sequential)]
    internal class RawArrayData
    {
        public uint Length; // Array._numComponents padded to IntPtr
#if ARCH_AMD64
        public uint Padding;
#endif
        public byte Data;
    }
}