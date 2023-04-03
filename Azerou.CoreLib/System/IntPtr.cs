using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Represents a signed integer where the bit-width is the same as a pointer.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime.Base/src/System/Primitives.cs#L322
    public unsafe struct IntPtr
    {
		public void* pointer;

        /// <summary>
        /// A read-only field that represents a signed integer that has been initialized to zero.
        /// </summary>
        [Intrinsic] public static readonly IntPtr Zero;

        [Intrinsic] public IntPtr(void* value) { pointer = value; }
        [Intrinsic] public IntPtr(int value) { pointer = (void*)value; }
        [Intrinsic] public IntPtr(long value) { pointer = (void*)value; }
        public IntPtr(ulong value) { pointer = (void*)value; }
        public IntPtr(uint value) { pointer = (void*)value; }

        /// <summary>
        /// Converts the value of this instance to a 64-bit signed integer.
        /// </summary>
        /// <returns>A 64-bit signed integer equal to the value of this instance.</returns>
        [Intrinsic] public unsafe long ToInt64() => (long)pointer;

        /// <summary>
        /// Converts the value of this instance to a pointer to an unspecified type.
        /// </summary>
        /// <returns>A pointer to <see cref="void"/>; that is, a pointer to memory containing data of an unspecified type.</returns>
        [Intrinsic] public unsafe void* ToPointer() => pointer;

        public bool Equals(IntPtr ptr) => pointer == ptr.pointer;

        public override bool Equals(object? o)
        {
            if (o is not IntPtr other)
                return false;

            return this.pointer == other.pointer;
        }

        public override string ToString() => ((ulong)pointer).ToString();

        public string ToHexString() => ((ulong)pointer).ToHexString();

        public string ToPrefixedHexString() => ((ulong)pointer).ToPrefixedHexString();

        public override int GetHashCode() => unchecked((int)(long)pointer);

        [Intrinsic] public static explicit operator IntPtr(int value) => new(value);
        [Intrinsic] public static explicit operator IntPtr(long value) => new(value);
        [Intrinsic] public static explicit operator IntPtr(void* value) => new(value);
        public static explicit operator IntPtr(uint value) => new(value);
		public static explicit operator IntPtr(ulong value) => new(value);

        [Intrinsic] public static explicit operator void*(IntPtr value) => value.pointer;
        [Intrinsic] public static explicit operator int(IntPtr value) => unchecked((int)value.pointer);
        [Intrinsic] public static explicit operator long(IntPtr value) => unchecked((long)value.pointer);
        public static explicit operator nuint(IntPtr value) => unchecked((nuint)value.pointer);
        
        [Intrinsic] public static unsafe bool operator ==(IntPtr value1, IntPtr value2) => value1.pointer == value2.pointer;
        [Intrinsic] public static bool operator !=(IntPtr value1, IntPtr value2) => value1.pointer != value2.pointer;
        
        [Intrinsic]  public static IntPtr operator +(IntPtr target, int offset) => new((long)target.pointer + offset);
        public static IntPtr operator +(IntPtr a, uint b) => new((byte*)a.pointer + b);
		public static IntPtr operator +(IntPtr a, ulong b) => new((byte*)a.pointer + b);
	}

    /// <summary>
    /// Represents an unsigned integer where the bit-width is the same as a pointer.
    /// </summary>
    public unsafe struct UIntPtr
    {
        public void* pointer;

        /// <summary>
        /// A read-only field that represents a signed integer that has been initialized to zero.
        /// </summary>
        [Intrinsic]
        public static readonly UIntPtr Zero;

        [Intrinsic] public UIntPtr(void* value) { pointer = value; }
        [Intrinsic] public UIntPtr(uint value) { pointer = (void*)value; }
        [Intrinsic] public UIntPtr(ulong value) { pointer = (void*)value; }

        public UIntPtr(int value) { pointer = (void*)value; }
        public UIntPtr(long value) { pointer = (void*)value; }

        public bool Equals(UIntPtr ptr) => pointer == ptr.pointer;

        public override string ToString() => ((ulong)pointer).ToString();

        public string ToHexString() => ((ulong)pointer).ToHexString();

        public string ToPrefixedHexString() => ((ulong)pointer).ToPrefixedHexString();

        /// <summary>
        /// Converts the value of this instance to a 64-bit signed integer.
        /// </summary>
        /// <returns>A 64-bit signed integer equal to the value of this instance.</returns>
        [Intrinsic] public unsafe long ToInt64() => (long)pointer;

        /// <summary>
        /// Converts the value of this instance to a pointer to an unspecified type.
        /// </summary>
        /// <returns>A pointer to <see cref="void"/>; that is, a pointer to memory containing data of an unspecified type.</returns>
        [Intrinsic] public unsafe void* ToPointer() => pointer;

        public override bool Equals(object? o)
        {
            if (o is not UIntPtr other)
                return false;

            return this.pointer == other.pointer;
        }

        public override int GetHashCode() => unchecked((int)(long)pointer);

        [Intrinsic] public static explicit operator UIntPtr(uint value) => new(value);
        [Intrinsic] public static explicit operator UIntPtr(ulong value) => new(value);
        [Intrinsic] public static explicit operator UIntPtr(void* value) => new(value);
        public static explicit operator UIntPtr(int value) => new(value);
        public static explicit operator UIntPtr(long value) => new(value);

        [Intrinsic] public static explicit operator void*(UIntPtr value) => value.pointer;
        [Intrinsic] public static explicit operator ulong(UIntPtr value) => (ulong)value.pointer;
        [Intrinsic] public static explicit operator uint(UIntPtr value) => checked((uint)value.pointer);

        public static explicit operator int(UIntPtr value) => checked((int)((long)value.pointer));
        public static explicit operator long(UIntPtr value) => (long)value.pointer;

        [Intrinsic] public static bool operator ==(UIntPtr value1, UIntPtr value2) => value1.pointer == value2.pointer;

        [Intrinsic] public static bool operator !=(UIntPtr value1, UIntPtr value2) => value1.pointer != value2.pointer;

        public static UIntPtr operator +(UIntPtr a, uint b) => new((byte*)a.pointer + b);
        public static UIntPtr operator +(UIntPtr a, ulong b) => new((byte*)a.pointer + b);
    }
}
