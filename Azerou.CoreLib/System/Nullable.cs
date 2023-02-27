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
    }
}
