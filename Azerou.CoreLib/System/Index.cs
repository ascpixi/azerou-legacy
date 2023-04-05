// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Represent a type can be used to index a collection either from the start or the end.
    /// </summary>
    public readonly struct Index : IEquatable<Index>
    {
        private readonly int _value;

        /// <summary>
        /// Initializes a new <see cref="Index"/> with a specified index position and a
        /// value that indicates if the index is from the beginning or the end of a collection.
        /// </summary>
        /// <param name="value">The index value. It has to be greater then or equal to zero.</param>
        /// <param name="fromEnd"><see langword="true"/> to index from the end of the collection, or <see langword="false"/> to index from the beginning of the collection.</param>
        /// <remarks>
        /// If the <see cref="Index"/> is constructed from the end, an index value of 1
        /// points to the last element, and an index value of 0 points beyond the last element.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Index(int value, bool fromEnd = false)
        {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Non-negative number required. Given: {value}.");
            }

            if (fromEnd)
                _value = ~value;
            else
                _value = value;
        }

        // The following private constructors mainly created for perf reason to avoid the checks
        private Index(int value)
        {
            _value = value;
        }

        /// <summary>
        /// Gets an <see cref="Index"/> that points to the first element of a collection.
        /// </summary>
        public static Index Start => new(0);

        /// <summary>
        /// Gets an <see cref="Index"/> that points beyond the last element.
        /// </summary>
        public static Index End => new(~0);

        /// <summary>
        /// Creates an <see cref="Index"/> from the specified index at the start of a collection.
        /// </summary>
        /// <param name="value">The index position from the start of a collection.</param>
        /// <returns>The index value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Index FromStart(int value)
        {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Non-negative number required. Given: {value}.");
            }

            return new Index(value);
        }

        /// <summary>
        /// Creates an <see cref="Index"/> from the end of a collection at a specified index position.
        /// </summary>
        /// <param name="value">The index value from the end.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Index FromEnd(int value)
        {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Non-negative number required. Given: {value}.");
            }

            return new Index(~value);
        }

        /// <summary>
        /// Gets the index value.
        /// </summary>
        public int Value {
            get {
                if (_value < 0)
                    return ~_value;
                else
                    return _value;
            }
        }

        /// <summary>
        /// Gets a value that indicates whether the index is from the start or the end.
        /// </summary>
        public bool IsFromEnd => _value < 0;

        /// <summary>
        /// Calculates the offset from the start of the collection using the specified collection length.
        /// </summary>
        /// <param name="length">The length of the collection that the Index will be used with. Must be a positive value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetOffset(int length)
        {
            int offset = _value;
            if (IsFromEnd) {
                // offset = length - (~value)
                // offset = length + (~(~value) + 1)
                // offset = length + value + 1

                offset += length + 1;
            }
            return offset;
        }

        public override bool Equals(object? value) => value is Index && _value == ((Index)value)._value;
        public bool Equals(Index other) => _value == other._value;
        public override int GetHashCode() => _value;

        public static implicit operator Index(int value) => FromStart(value);

        public override string ToString()
        {
            if (IsFromEnd)
                return ToStringFromEnd();

            return ((uint)Value).ToString();
        }

        private string ToStringFromEnd()
        {
            Span<char> span = stackalloc char[11]; // 1 for ^ and 10 for longest possible uint value
            bool formatted = ((uint)Value).TryFormat(span.Slice(1), out int charsWritten, default);
            span[0] = '^';
            return new string(span.Slice(0, charsWritten + 1));
        }
    }
}