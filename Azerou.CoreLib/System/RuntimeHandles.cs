using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System
{
    // The following types are present only because the C# compiler assumes these types always exist.

    /// <summary>
    /// Represents a field using an internal metadata token.
    /// </summary>
    internal struct RuntimeFieldHandle
    {
        IntPtr _value;

        /// <summary>
        /// Gets a handle to the field represented by the current instance.
        /// </summary>
        public IntPtr Value => _value;

        /// <summary>
        /// Returns a new <see cref="RuntimeFieldHandle"/> object created from a handle to a RuntimeFieldInfo.
        /// </summary>
        /// <param name="value">An <see cref="IntPtr"/> handle to a RuntimeFieldInfo to create a <see cref="RuntimeFieldHandle"/> object from.</param>
        /// <returns>A new <see cref="RuntimeFieldHandle"/> object that corresponds to the value parameter.</returns>
        public unsafe static RuntimeFieldHandle FromIntPtr(IntPtr value)
        {
            return *(RuntimeFieldHandle*)&value;
        }

        /// <summary>
        /// Returns the internal pointer representation of a <see cref="RuntimeFieldHandle"/> object.
        /// </summary>
        /// <param name="handle">A <see cref="RuntimeFieldHandle"/> object to retrieve an internal pointer representation from.</param>
        /// <returns>An <see cref="IntPtr"/> object that represents a <see cref="RuntimeFieldHandle"/> object.</returns>
        public static IntPtr ToIntPtr(RuntimeFieldHandle handle) => handle.Value;

        public static bool operator ==(RuntimeFieldHandle left, RuntimeFieldHandle right) => left._value == right._value;
        public static bool operator !=(RuntimeFieldHandle left, RuntimeFieldHandle right) => left._value != right._value;

        public override bool Equals(object? obj)
        {
            if(obj is not RuntimeFieldHandle other) {
                return false;
            }

            return obj != null && other == this;
        }

        public override int GetHashCode() => _value.GetHashCode();
    }

    /// <summary>
    /// <see cref="RuntimeMethodHandle"/> is a handle to the internal metadata representation of a method.
    /// </summary>
    internal struct RuntimeMethodHandle
    {
        IntPtr _value;

        /// <summary>
        /// Gets the value of this instance.
        /// </summary>
        public IntPtr Value => _value;

        /// <summary>
        /// Returns a new <see cref="RuntimeMethodHandle"/> object created from a handle to a RuntimeFieldInfo.
        /// </summary>
        /// <param name="value">An <see cref="IntPtr"/> handle to a RuntimeFieldInfo to create a <see cref="RuntimeMethodHandle"/> object from.</param>
        /// <returns>A new <see cref="RuntimeMethodHandle"/> object that corresponds to the value parameter.</returns>
        public unsafe static RuntimeMethodHandle FromIntPtr(IntPtr value)
        {
            return *(RuntimeMethodHandle*)&value;
        }

        /// <summary>
        /// Returns the internal pointer representation of a <see cref="RuntimeMethodHandle"/> object.
        /// </summary>
        /// <param name="handle">A <see cref="RuntimeMethodHandle"/> object to retrieve an internal pointer representation from.</param>
        /// <returns>An <see cref="IntPtr"/> object that represents a <see cref="RuntimeMethodHandle"/> object.</returns>
        public static IntPtr ToIntPtr(RuntimeMethodHandle handle) => handle.Value;

        public static bool operator ==(RuntimeMethodHandle left, RuntimeMethodHandle right) => left._value == right._value;
        public static bool operator !=(RuntimeMethodHandle left, RuntimeMethodHandle right) => left._value != right._value;

        public override bool Equals(object? obj)
        {
            if (obj is not RuntimeMethodHandle other) {
                return false;
            }

            return obj != null && other == this;
        }

        public override int GetHashCode() => _value.GetHashCode();
    }
}
