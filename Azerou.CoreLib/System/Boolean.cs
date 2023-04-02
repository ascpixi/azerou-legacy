namespace System
{
    /// <summary>
    /// Represents a Boolean (<see langword="true"/> or <see langword="false"/>) value.
    /// </summary>
    public struct Boolean : IEquatable<bool>, IComparable<bool>
    {
        /// <summary>
        /// Represents the <see cref="bool"/> value <see langword="true"/> as a string.
        /// </summary>
        public const string TrueString = "true";

        /// <summary>
        /// Represents the <see cref="bool"/> value <see langword="false"/> as a string.
        /// </summary>
        public const string FalseString = "false";

		public override string ToString() => this ? TrueString : FalseString;
        public override int GetHashCode() => (int)this;

        public bool Equals(bool other) => this == other;
        public override bool Equals(object? obj) => obj is bool b && this == b;

        public unsafe int CompareTo(bool other)
        {
            fixed(bool* pThis = &this) {
                byte bOther = *(byte*)&other;
                byte bThis = *(byte*)pThis;
                return bThis - bOther;
            }
        }

        /// <summary>
        /// Tries to convert the specified string representation of a logical value to its <see cref="bool"/> equivalent.
        /// </summary>
        /// <param name="value">A string containing the value to convert.</param>
        /// <param name="result">When this method returns, if the conversion succeeded, contains true if value is equal to TrueString or false if value is equal to FalseString. If the conversion failed, contains false. The conversion fails if value is null or is not equal to the value of either the TrueString or FalseString field.</param>
        /// <returns><see langword="true"/> if value was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string value, out bool result)
        {
            if(value == TrueString) {
                result = true;
                return true;
            }
            else if (value == FalseString) {
                result = false;
                return true;
            }

            result = false;
            return false;
        }

        public unsafe static explicit operator sbyte(bool self) => *(sbyte*)&self;
        public unsafe static explicit operator byte(bool self) => *(byte*)&self;
        public unsafe static explicit operator short(bool self) => *(byte*)&self;
        public unsafe static explicit operator ushort(bool self) => *(byte*)&self;
        public unsafe static explicit operator int(bool self) => *(byte*)&self;
        public unsafe static explicit operator uint(bool self) => *(byte*)&self;
        public unsafe static explicit operator long(bool self) => *(byte*)&self;
        public unsafe static explicit operator ulong(bool self) => *(byte*)&self;
    }
}
