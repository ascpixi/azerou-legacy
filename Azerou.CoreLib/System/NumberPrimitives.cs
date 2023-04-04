#pragma warning disable CA2231 // Implement the equality operators (we cannot do that on primitives)

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
    /// <summary>
    /// Represents an 8-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SByte : IEquatable<sbyte>, IComparable<sbyte>
    {
        public const sbyte MaxValue = (sbyte)0x7F;
        public const sbyte MinValue = unchecked((sbyte)0x80);

        public bool Equals(sbyte other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is sbyte i8 && Equals(i8);
        }

        public int CompareTo(sbyte other) => this - other;

        public override int GetHashCode() => this;
    }

    /// <summary>
    /// Represents an 8-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Byte : IEquatable<byte>, IComparable<byte>
    {
        public const byte MaxValue = (byte)0xFF;
        public const byte MinValue = 0;

        public bool Equals(byte other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is byte u8 && Equals(u8);
        }

        public override int GetHashCode() => this;

        public int CompareTo(byte other) => this - other;
    }

    /// <summary>
    /// Represents a 16-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Int16 : IEquatable<short>, IComparable<short>
    {
        private short _value;

        public const short MaxValue = (short)0x7FFF;
        public const short MinValue = unchecked((short)0x8000);

        public bool Equals(short other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is short i16 && Equals(i16);
        }

        public override int GetHashCode() => this;

        public int CompareTo(short other) => this - other;
    }

    /// <summary>
    /// Represents a 16-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct UInt16 : IEquatable<ushort>, IComparable<ushort>
    {
        private ushort _value;

        public const ushort MaxValue = (ushort)0xffff;
        public const ushort MinValue = 0;

        public bool Equals(ushort other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is ushort u16 && Equals(u16);
        }

        public override int GetHashCode() => this;

        public int CompareTo(ushort other) => this - other;
    }

    /// <summary>
    /// Represents a 32-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Int32 : IEquatable<int>, IComparable<int>
    {
        private int _value;

        public const int MaxValue = 0x7fffffff;
        public const int MinValue = unchecked((int)0x80000000);

        public bool Equals(int other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is int i32 && Equals(i32);
        }

        public override int GetHashCode() => this;

        public int CompareTo(int other)
        {
            if (this < other)
                return -1;
            else if (this > other)
                return 1;
            return 0;
        }
    }

    /// <summary>
    /// Represents a 32-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct UInt32 : IEquatable<uint>, IComparable<uint>
    {
        private uint _value;

        public const uint MaxValue = (uint)0xffffffff;
        public const uint MinValue = 0;

        /// <summary>
        /// Rotates the integer value left by the specified number of bits.
        /// Similar in behavior to the x86 instruction ROL.
        /// </summary>
        /// <param name="offset">The number of bits to rotate by.
        /// Any value outside the range [0..31] is treated as congruent mod 32.</param>
        /// <returns>The rotated value.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint RotateLeft(int offset) => (this << offset) | (this >> (32 - offset));

        /// <summary>
        /// Rotates the integer value right by the specified number of bits.
        /// Similar in behavior to the x86 instruction ROR.
        /// </summary>
        /// <param name="offset">The number of bits to rotate by.
        /// Any value outside the range [0..31] is treated as congruent mod 32.</param>
        /// <returns>The rotated value.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint RotateRight(int offset) => (this >> offset) | (this << (32 - offset));

        public bool Equals(uint other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is uint u32 && Equals(u32);
        }

        public override int GetHashCode() => unchecked((int)this);

        public int CompareTo(uint other)
        {
            if (this < other)
                return -1;
            else if (this > other)
                return 1;
            return 0;
        }
    }

    /// <summary>
    /// Represents a 64-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Int64 : IEquatable<long>, IComparable<long>
    {
        private long _value;

        public const long MaxValue = 0x7fffffffffffffffL;
        public const long MinValue = unchecked((long)0x8000000000000000L);

        public bool Equals(long other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is long i64 && Equals(i64);
        }

        public override int GetHashCode() => unchecked(((int)this) ^ ((int)(this >> 32)));

        public int CompareTo(long other)
        {
            if (this < other)
                return -1;
            else if (this > other)
                return 1;
            return 0;
        }
    }

    /// <summary>
    /// Represents a 64-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct UInt64 : IEquatable<ulong>, IComparable<ulong>
    {
        private ulong _value;

        public const ulong MaxValue = (ulong)0xffffffffffffffffL;
        public const ulong MinValue = 0;

        /// <summary>
        /// Rotates the integer value left by the specified number of bits.
        /// Similar in behavior to the x86 instruction ROL.
        /// </summary>
        /// <param name="value">The value to rotate.</param>
        /// <param name="offset">The number of bits to rotate by.
        /// Any value outside the range [0..63] is treated as congruent mod 64.</param>
        /// <returns>The rotated value.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong RotateLeft(int offset) => (this << offset) | (this >> (64 - offset));

        /// <summary>
        /// Rotates the integer value right by the specified number of bits.
        /// Similar in behavior to the x86 instruction ROR.
        /// </summary>
        /// <param name="offset">The number of bits to rotate by.
        /// Any value outside the range [0..63] is treated as congruent mod 64.</param>
        /// <returns>The rotated value.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong RotateRight(int offset) => (this >> offset) | (this << (64 - offset));

        public bool Equals(ulong other) => this == other;

        public override bool Equals(object? obj)
        {
            return obj is ulong u64 && Equals(u64);
        }

        public override int GetHashCode() => unchecked(((int)this) ^ ((int)(this >> 32)));

        public int CompareTo(ulong other)
        {
            if (this < other)
                return -1;
            else if (this > other)
                return 1;
            return 0;
        }
    }

    /// <summary>
    /// Represents a single-precision floating-point number.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Single : IEquatable<float>, IComparable<float>
    {
        private float _value;

        /// <summary>
        /// Represents not a number (NaN).
        /// </summary>
        public const float NaN = 0.0f / 0.0f;

        /// <summary>
        /// Indicates whether the specified single-precision floating-point value is a Not-a-Number (NaN) value.
        /// </summary>
        /// <param name="f">The single-precision floating-point value to check.</param>
        /// <returns><c>true</c> if the value is a NaN value; otherwise, <c>false</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe static bool IsNaN(float f)
        {
            return (*(int*)(&f) & 0x7FFFFFFF) > 0x7F800000;
        }

        public bool Equals(float other) => this == other;
        public override bool Equals(object? o) => o is float f && f == this;
        public int CompareTo(float other)
        {
            if (_value < other)
                return -1;
            if (_value > other)
                return 1;
            if (_value == other)
                return 0;

            // At least one of the values is NaN.
            if (IsNaN(other))
                return (IsNaN(_value) ? 0 : -1);
            else // f is NaN.
                return 1;
        }

        public override unsafe int GetHashCode()
        {
            float f = _value;
            if (f == 0) {
                // Ensure that 0 and -0 have the same hash code
                return 0;
            }
            int v = *(int*)(&f);
            return v;
        }
    }

    /// <summary>
    /// Represents a double-precision floating-point number.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct Double : IEquatable<double>, IComparable<double>
    {
        private double _value;

        /// <summary>
        /// Represents not a number (NaN).
        /// </summary>
        public const double NaN = 0.0 / 0.0;

        /// <summary>
        /// Indicates whether the specified double-precision floating-point value is a Not-a-Number (NaN) value.
        /// </summary>
        /// <param name="d">The double-precision floating-point value to check.</param>
        /// <returns><c>true</c> if the value is a NaN value; otherwise, <c>false</c>.</returns>
        public static unsafe bool IsNaN(double d)
        {
            return (*(ulong*)(&d) & 0x7FFFFFFFFFFFFFFFL) > 0x7FF0000000000000L;
        }

        public bool Equals(double other) => this == other;
        public override bool Equals(object? o) => o is double f && f == this;
        public int CompareTo(double other)
        {
            if (_value < other)
                return -1;
            if (_value > other)
                return 1;
            if (_value == other)
                return 0;

            // At least one of the values is NaN.
            if (IsNaN(other))
                return (IsNaN(_value) ? 0 : -1);
            else // f is NaN.
                return 1;
        }

        public unsafe override int GetHashCode()
        {
            double d = _value;
            if (d == 0) {
                // Ensure that 0 and -0 have the same hash code
                return 0;
            }
            long value = *(long*)(&d);
            return unchecked((int)value) ^ ((int)(value >> 32));
        }
    }
}
