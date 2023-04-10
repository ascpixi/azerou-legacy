namespace System
{
    /// <summary>
    /// Represents a value type that can be assigned <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The underlying value type of the <see cref="Nullable{T}"/> generic type.</typeparam>
    public partial struct Nullable<T> where T : struct
    {
        private readonly bool hasValue; // Do not rename (binary serialization)
        internal T value; // Do not rename (binary serialization) or make readonly (can be mutated in ToString, etc.)

        /// <summary>
        /// Initializes a new instance of the <see cref="Nullable{T}"/> structure to the specified value.
        /// </summary>
        /// <param name="value">A value type.</param>
        // This constructor is required for Roslyn when using the null-conditional
        // operator. Without it, a InvalidOperationException will be thrown by csc;
        // no information about the constructor will be given.
        // See https://github.com/dotnet/roslyn/issues/67709 for more information.
        public Nullable(T value)
        {
            this.value = value;
            hasValue = true;
        }

        /// <summary>
        /// Gets a value indicating whether the current <see cref="Nullable{T}"/> object has a valid value of its underlying type.
        /// </summary>
        public readonly bool HasValue => hasValue;

        /// <summary>
        /// Gets the value of the current <see cref="Nullable{T}"/> object if it has been assigned a valid underlying value.
        /// </summary>
        public readonly T Value {
            get {
                if (!hasValue) {
                    throw new InvalidOperationException("Nullable object must have a value.");
                }
                return value;
            }
        }

        /// <summary>
        /// Retrieves the value of the current <see cref="Nullable{T}"/> object, or the default value of the underlying type.
        /// </summary>
        /// <returns>The value of the <see cref="Value"/> property if the <see cref="HasValue"/> property is true; otherwise, the default value of the underlying type.</returns>
        public readonly T GetValueOrDefault() => value;

        /// <summary>
        /// Retrieves the value of the current <see cref="Nullable{T}"/> object, or the specified default value.
        /// </summary>
        /// <param name="defaultValue">A value to return if the <see cref="Value"/> property is <see langword="false"/>.</param>
        /// <returns>The value of the <see cref="Value"/> property if the <see cref="HasValue"/> property is <see langword="true"/>; otherwise, the <paramref name="defaultValue"/> parameter.</returns>
        public readonly T GetValueOrDefault(T defaultValue) => hasValue ? value : defaultValue;

        public override bool Equals(object? other)
        {
            if (!hasValue)
                return other == null;

            if (other == null)
                return false;

            return value.Equals(other);
        }

        public override int GetHashCode() => hasValue ? value.GetHashCode() : 0;

        public override string ToString() => hasValue ? value.ToString() : "";

        public static implicit operator Nullable<T>(T value) => new Nullable<T>(value);

        public static explicit operator T(Nullable<T> value) => value!.Value;
    }
}
