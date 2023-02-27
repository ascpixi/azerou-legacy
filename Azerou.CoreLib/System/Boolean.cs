namespace System
{
    /// <summary>
    /// Represents a Boolean (<see langword="true"/> or <see langword="false"/>) value.
    /// </summary>
    public struct Boolean : IEquatable<bool>, IComparable<bool>
    {
		public override string ToString() => this ? "true" : "false";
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
