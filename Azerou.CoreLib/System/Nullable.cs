using System;
using System.Collections.Generic;

namespace System
{
    /// <summary>
    /// Represents a value type that can be assigned <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The underlying value type of the <see cref="Nullable{T}"/> generic type.</typeparam>
    public struct Nullable<T> where T : struct
    {
        private readonly bool _hasValue;
        private T _value;

        /// <summary>
        /// Gets a value indicating whether the current <see cref="Nullable{T}"/> object has a valid value of its underlying type.
        /// </summary>
        public bool HasValue => _hasValue;

        /// <summary>
        /// Gets the value of the current <see cref="Nullable{T}"/> object if it has been assigned a valid underlying value.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the <see cref="HasValue"/> property is <see langword="false"/>.</exception>
        public T Value {
            get {
                if(!_hasValue) {
                    throw new InvalidOperationException("Nullable object must have a value.");
                }

                return _value;
            }
        }
    }
}
