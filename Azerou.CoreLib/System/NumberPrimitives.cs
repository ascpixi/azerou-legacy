using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
    internal static class NumberStringification
    {
        #region Integer Stringification
        // Adapted from Timo's algorithm (https://stackoverflow.com/questions/4351371/c-performance-challenge-integer-to-stdstring-conversion/4351465#4351465)
        internal static readonly char[] DigitPairs =
        {
            '0','0','0','1','0','2','0','3','0','4','0','5','0','6','0','7','0','8','0','9',
            '1','0','1','1','1','2','1','3','1','4','1','5','1','6','1','7','1','8','1','9',
            '2','0','2','1','2','2','2','3','2','4','2','5','2','6','2','7','2','8','2','9',
            '3','0','3','1','3','2','3','3','3','4','3','5','3','6','3','7','3','8','3','9',
            '4','0','4','1','4','2','4','3','4','4','4','5','4','6','4','7','4','8','4','9',
            '5','0','5','1','5','2','5','3','5','4','5','5','5','6','5','7','5','8','5','9',
            '6','0','6','1','6','2','6','3','6','4','6','5','6','6','6','7','6','8','6','9',
            '7','0','7','1','7','2','7','3','7','4','7','5','7','6','7','7','7','8','7','9',
            '8','0','8','1','8','2','8','3','8','4','8','5','8','6','8','7','8','8','8','9',
            '9','0','9','1','9','2','9','3','9','4','9','5','9','6','9','7','9','8','9','9'
        };

        // The below methods can convert any numbers up to 32 bits in width.
        // The 64-bit integer-to-string conversion is implemented seperatly for performance reasons.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe string ToStringUniversal(uint val, int bufferSize)
        {
            char* buf = stackalloc char[bufferSize];
            char* it = &buf[bufferSize - 2];

            fixed (char* pDigitPairs = DigitPairs) {
                uint div = val / 100;
                while (div != 0) {
                    *(uint*)it = *(uint*)&pDigitPairs[2 * (val - div * 100)];

                    val = div;
                    it -= 2;
                    div = val / 100;
                }

                *(uint*)it = *(uint*)&pDigitPairs[2 * val];

                if (val < 10)
                    it++;
            }

            return new string(it, 0, (int)((long)&buf[bufferSize] - (long)it) / sizeof(char));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe string ToStringUniversal(int val, int bufferSize)
        {
            char* buf = stackalloc char[bufferSize];
            char* it = &buf[bufferSize - 2];

            fixed (char* pDigitPairs = DigitPairs) {
                if (val >= 0) {
                    int div = val / 100;
                    while (div != 0) {
                        *(uint*)it = *(uint*)&pDigitPairs[2 * (val - div * 100)];

                        val = div;
                        it -= 2;
                        div = val / 100;
                    }

                    *(uint*)it = *(uint*)&pDigitPairs[2 * val];
                    if (val < 10)
                        it++;
                } else {
                    int div = val / 100;
                    while (div != 0) {
                        *(uint*)it = *(uint*)&pDigitPairs[-2 * (val - div * 100)];

                        val = div;
                        it -= 2;
                        div = val / 100;
                    }

                    *(uint*)it = *(uint*)&pDigitPairs[-2 * val];
                    if (val <= -10)
                        it--;
                    *it = '-';
                }
            }

            return new string(it, 0, (int)((long)&buf[bufferSize] - (long)it) / sizeof(char));
        }
        #endregion

        #region Hexadecimal Stringification
        internal static unsafe void Int8ToHexString(byte value, char* hex)
        {
            // This is an 8-bit version of the Int16ToHexString implementation - for a more in-depth
            // explanation of the algorithm, refer to its source code.

            uint sto = 0; // stackalloc char[2];
            char* offsets = (char*)&sto;

            offsets[0] = '0';
            offsets[1] = (char)('A' - 0xA);

            short x;

            x = (short)((value & 0xF0) >> 4);
            x -= 2;
            hex[0] += (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);

            x = (short)(value & 0x0F);
            x -= 2;
            hex[1] += (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);
        }

        internal static unsafe void Int16ToHexString(ushort value, char* hex)
        {
            // This implementation is intrinsic to Azerou. It avoids loops, conditionals, and branches.
            // It uses a hybrid approach of a small LUT, composed of two offsets, that specify how
            // much we need to add to a 4-bit value in order to transform it into an ASCII hex character,
            // and bit operations, in order to quickly get the LUT index without using any comparisons or conditionals.

            // Using fixed-size locals is faster than allocating a given amount of chars on the stack
            uint sto = 0; // stackalloc char[2];
            char* offsets = (char*)&sto;

            // Set-up the mini-lookup table, which is faster than a conditional/comparison
            // this LUT specifies the offset for when the value is 0 - 9 and when the character is 10 - 15
            offsets[0] = '0';
            offsets[1] = (char)('A' - 0xA);

            // The LUT index bitmask works as a conditional, and specifies two conditions:
            //      - bit 3 should be 1
            //      - the most significant 8 bits should be 0 (they will be 1 if its either 0
            //        or 1, since we subtract 2 from x before we pass it onto the bitmask)
            // We subtract 2 from x, because normally 0x8 and 0x9 have bit 3 set.
            // After performing the LUT index bitmask, we add 2 back to x to restore its original value.

            short x;

            x = (short)((value & 0xF000) >> 12);
            x -= 2;
            hex[0] = (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);

            x = (short)((value & 0x0F00) >> 8);
            x -= 2;
            hex[1] += (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);

            x = (short)((value & 0x00F0) >> 4);
            x -= 2;
            hex[2] += (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);

            x = (short)(value & 0x000F);
            x -= 2;
            hex[3] += (char)(x + offsets[(x >> 3) & (~x >> 7)] + 2);
        }

        internal static unsafe void Int32PartToHexString(uint num, char* s, bool lowerAlpha)
        {
            // Algorithm adapted from https://johnnylee-sde.github.io/Fast-unsigned-integer-to-hex-string/
            // Originally created by Johnny Lee.
            ulong x = num;

            // use bitwise-ANDs and bit-shifts to isolate each nibble into its own byte
            // also need to position relevant nibble/byte into proper location for little-endian copy
            x = ((x & 0xFFFF) << 32) | ((x & 0xFFFF0000) >> 16);
            x = ((x & 0x0000FF000000FF00) >> 8) | (x & 0x000000FF000000FF) << 16;
            x = ((x & 0x00F000F000F000F0) >> 4) | (x & 0x000F000F000F000F) << 8;

            // Now isolated hex digit in each byte
            // Ex: 0x1234FACE => 0x0E0C0A0F04030201

            // Create bitmask of bytes containing alpha hex digits
            // - add 6 to each digit
            // - if the digit is a high alpha hex digit, then the addition
            //   will overflow to the high nibble of the byte
            // - shift the high nibble down to the low nibble and mask
            //   to create the relevant bitmask
            //
            // Using above example:
            // 0x0E0C0A0F04030201 + 0x0606060606060606 = 0x141210150a090807
            // >> 4 == 0x0141210150a09080 & 0x0101010101010101
            // == 0x0101010100000000
            //
            ulong mask = ((x + 0x0606060606060606) >> 4) & 0x0101010101010101;

            // convert to ASCII numeral characters
            x |= 0x3030303030303030;

            // if there are high hexadecimal characters, need to adjust
            // for uppercase alpha hex digits, need to add 0x07
            //   to move 0x3A-0x3F to 0x41-0x46 (A-F)
            // for lowercase alpha hex digits, need to add 0x27
            //   to move 0x3A-0x3F to 0x61-0x66 (a-f)
            // it's actually more expensive to test if mask non-null
            //   and then run the following stmt
            x += ((lowerAlpha) ? 0x27u : 0x07u) * mask;

            //copy string to output buffer
            byte* writeBuffer = (byte*)&x;
            byte* outputBuffer = (byte*)s;
            outputBuffer[0] = writeBuffer[0];
            outputBuffer[2] = writeBuffer[1];
            outputBuffer[4] = writeBuffer[2];
            outputBuffer[6] = writeBuffer[3];
            outputBuffer[8] = writeBuffer[4];
            outputBuffer[10] = writeBuffer[5];
            outputBuffer[12] = writeBuffer[6];
            outputBuffer[14] = writeBuffer[7];
        }
        #endregion
    }

    /// <summary>
    /// Represents an 8-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct SByte : IEquatable<sbyte>, IComparable<sbyte> {
        public const sbyte MaxValue = (sbyte)0x7F;
        public const sbyte MinValue = unchecked((sbyte)0x80);

        public bool Equals(sbyte other) => this == other;

        public int CompareTo(sbyte other) => this - other;

        private const int StringBufferSize = 4;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);

        public unsafe string ToHexString()
        {
            uint u4 = 0; // stackalloc char[2]
            char* s = (char*)&u4;
            NumberStringification.Int8ToHexString(unchecked((byte)this), s);
            return new string(s, 0, 2);
        }

        public unsafe string ToPrefixedHexString()
        {
            ulong u8 = 0; // stackalloc char[4]
            char* s = (char*)&u8;
            *s++ = '0';
            *s++ = 'x';
            NumberStringification.Int8ToHexString(unchecked((byte)this), s);
            return new string(s - 2, 0, 4);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="sbyte"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out sbyte result)
        {
            result = 0;

            if (s.Length == 0)
                return false;

            int end = 0;
            sbyte sign = 1;

            if (s[0] == '-') {
                sign = -1;
                end = 1;
            }

            byte val = 0;
            int mult = 1;
            for (int i = s.Length - 1; i >= end; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                byte delta = (byte)((s[i] - '0') * mult);
                if (delta > (sbyte.MaxValue - val + end))
                    return false; // overflow detected

                val += delta;
                mult *= 10;
            }

            unchecked {
                result = (sbyte)(val * sign);
            }

            return true;
        }
    }

    /// <summary>
    /// Represents an 8-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Byte : IEquatable<byte>, IComparable<byte>
    {
        public const byte MaxValue = (byte)0xFF;
        public const byte MinValue = 0;

        public bool Equals(byte other) => this == other;

        public int CompareTo(byte other) => this - other;

        private const int StringBufferSize = 3;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);

        public unsafe string ToHexString()
        {
            uint u4 = 0; // stackalloc char[2]
            char* s = (char*)&u4;
            NumberStringification.Int8ToHexString(this, s);
            return new string(s, 0, 2);
        }

        public unsafe string ToPrefixedHexString()
        {
            ulong u8 = 0; // stackalloc char[4]
            char* s = (char*)&u8;
            *s++ = '0';
            *s++ = 'x';
            NumberStringification.Int8ToHexString(this, s);
            return new string(s - 2, 0, 4);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="byte"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out byte result)
        {
            result = 0;

            if (s.Length == 0)
                return false;
            int mult = 1;
            for (int i = s.Length - 1; i >= 0; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                byte delta = (byte)((s[i] - '0') * mult);
                if (delta > (byte.MaxValue - result))
                    return false; // overflow detected

                result += delta;
                mult *= 10;
            }

            return true;
        }
    }

    /// <summary>
    /// Represents a 16-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Int16 : IEquatable<short>, IComparable<short>
    {
        private short _value;

        public const short MaxValue = (short)0x7FFF;
        public const short MinValue = unchecked((short)0x8000);

        public bool Equals(short other) => this == other;

        public int CompareTo(short other) => this - other;

        private const int StringBufferSize = 6;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);

        public unsafe string ToHexString()
        {
            ulong u8 = 0; // stackalloc char[4]
            char* s = (char*)&u8;
            NumberStringification.Int16ToHexString(unchecked((ushort)this), s);
            return new string(s, 0, 4);
        }

        public unsafe string ToPrefixedHexString()
        {
            char* s = stackalloc char[6];
            *s++ = '0';
            *s++ = 'x';
            NumberStringification.Int16ToHexString(unchecked((ushort)this), s);
            return new string(s - 2, 0, 6);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="short"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out short result)
        {
            result = 0;

            if (s.Length == 0)
                return false;

            int end = 0;
            short sign = 1;
            if (s[0] == '-') {
                sign = -1;
                end = 1;
            }

            short val = 0;
            int mult = 1;
            for (int i = s.Length - 1; i >= end; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                ushort delta = (ushort)((s[i] - '0') * mult);
                if (delta > (short.MaxValue - val + end))
                    return false; // overflow detected

                val += unchecked((short)delta);
                mult *= 10;
            }

            unchecked {
                result = (short)(val * sign);
            }

            return true;
        }
    }

    /// <summary>
    /// Represents a 16-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct UInt16 : IEquatable<ushort>, IComparable<ushort>
    {
        private ushort _value;

        public const ushort MaxValue = (ushort)0xffff;
        public const ushort MinValue = 0;

        public bool Equals(ushort other) => this == other;

        public int CompareTo(ushort other) => this - other;

        private const int StringBufferSize = 5;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);

        public unsafe string ToHexString()
        {
            ulong u8 = 0; // stackalloc char[4]
            char* s = (char*)&u8;
            NumberStringification.Int16ToHexString(this, s);
            return new string(s, 0, 4);
        }

        public unsafe string ToPrefixedHexString()
        {
            char* s = stackalloc char[6];
            *s++ = '0';
            *s++ = 'x';
            NumberStringification.Int16ToHexString(this, s);
            return new string(s - 2, 0, 6);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="ushort"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out ushort result)
        {
            result = 0;

            if (s.Length == 0)
                return false;
            int mult = 1;
            for (int i = s.Length - 1; i >= 0; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                ushort delta = (ushort)((s[i] - '0') * mult);
                if (delta > (ushort.MaxValue - result))
                    return false; // overflow detected

                result += delta;
                mult *= 10;
            }

            return true;
        }
    }

    /// <summary>
    /// Represents a 32-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Int32 : IEquatable<int>, IComparable<int>
    {
        private int _value;

        public const int MaxValue = 0x7fffffff;
        public const int MinValue = unchecked((int)0x80000000);

        public bool Equals(int other) => this == other;

        public int CompareTo(int other)
        {
            if (this < other) return -1;
            else if (this > other) return 1;
            return 0;
        }

        private const int StringBufferSize = 11;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);

        public unsafe string ToHexString(bool lowerAlpha = false)
        {
            unchecked {
                return ((uint)this).ToHexString(lowerAlpha);
            }
        }

        public unsafe string ToPrefixedHexString(bool lowerAlpha = false)
        {
            unchecked {
                return ((uint)this).ToPrefixedHexString(lowerAlpha);
            }
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="int"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out int result)
        {
            result = 0;

            if (s.Length == 0)
                return false;

            int end = 0;
            int sign = 1;
            if (s[0] == '-') {
                sign = -1;
                end = 1;
            }

            int val = 0;
            int mult = 1;
            for (int i = s.Length - 1; i >= end; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                ulong delta = (ulong)((s[i] - '0') * mult);
                if (delta > (ulong)(int.MaxValue - val + end))
                    return false; // overflow detected

                val += unchecked((int)delta);
                mult *= 10;
            }

            result = val * sign;
            return true;
        }
    }

    /// <summary>
    /// Represents a 32-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct UInt32 : IEquatable<uint>, IComparable<uint>
    {
        private uint _value;

        public const uint MaxValue = (uint)0xffffffff;
        public const uint MinValue = 0;

        public bool Equals(uint other) => this == other;

        public int CompareTo(uint other)
        {
            if (this < other) return -1;
            else if (this > other) return 1;
            return 0;
        }

        private const int StringBufferSize = 10;
        public override string ToString() => NumberStringification.ToStringUniversal(this, StringBufferSize);
    
        public unsafe string ToHexString(bool lowerAlpha = false)
        {
            char* s = stackalloc char[8];
            NumberStringification.Int32PartToHexString(this, s, lowerAlpha);
            return new string(s, 0, 8);
        }

        public unsafe string ToPrefixedHexString(bool lowerAlpha = false)
        {
            char* s = stackalloc char[10];
            s[0] = '0';
            s[1] = 'x';
            NumberStringification.Int32PartToHexString(this, s + 2, lowerAlpha);
            return new string(s, 0, 10);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="uint"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out uint result)
        {
            result = 0;

            if (s.Length == 0)
                return false;
            int mult = 1;
            for (int i = s.Length - 1; i >= 0; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                uint delta = (uint)((s[i] - '0') * mult);
                if (delta > (uint.MaxValue - result))
                    return false; // overflow detected

                result += delta;
                mult *= 10;
            }

            return true;
        }
    }

    /// <summary>
    /// Represents a 64-bit signed integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Int64 : IEquatable<long>, IComparable<long>
    {
        private long _value;

        public const long MaxValue = 0x7fffffffffffffffL;
        public const long MinValue = unchecked((long)0x8000000000000000L);

        public bool Equals(long other) => this == other;

        public int CompareTo(long other)
        {
            if (this < other) return -1;
            else if (this > other) return 1;
            return 0;
        }

        private const int StringBufferSize = 20;
        public override unsafe string ToString()
        {
            char* buf = stackalloc char[StringBufferSize];
            char* it = &buf[StringBufferSize - 2];

            long val = this;

            fixed (char* pDigitPairs = NumberStringification.DigitPairs) {
                if (val >= 0) {
                    long div = val / 100;
                    while (div != 0) {
                        *(uint*)it = *(uint*)&pDigitPairs[2 * (val - div * 100)];

                        val = div;
                        it -= 2;
                        div = val / 100;
                    }

                    *(uint*)it = *(uint*)&pDigitPairs[2 * val];
                    if (val < 10)
                        it++;
                } else {
                    long div = val / 100;
                    while (div != 0) {
                        *(uint*)it = *(uint*)&pDigitPairs[-2 * (val - div * 100)];

                        val = div;
                        it -= 2;
                        div = val / 100;
                    }

                    *(uint*)it = *(uint*)&pDigitPairs[-2 * val];
                    if (val <= -10)
                        it--;
                    *it = '-';
                }
            }

            return new string(it, 0, (int)((long)&buf[StringBufferSize] - (long)it) / sizeof(char));
        }
    
        public string ToHexString(bool lowerAlpha = false)
        {
            unchecked {
                return ((ulong)this).ToHexString(lowerAlpha);
            }
        }

        public string ToPrefixedHexString(bool lowerAlpha = false)
        {
            unchecked {
                return ((ulong)this).ToPrefixedHexString(lowerAlpha);
            }
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="long"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out long result)
        {
            result = 0;

            if (s.Length == 0)
                return false;

            int end = 0;
            long sign = 1;
            if (s[0] == '-') {
                sign = -1;
                end = 1;
            }

            long val = 0;
            long mult = 1;
            for (int i = s.Length - 1; i >= end; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                ulong delta = unchecked((ulong)((s[i] - '0') * mult));
                if (delta > (ulong)(long.MaxValue - val + end))
                    return false; // overflow detected

                val += (long)delta;
                mult *= 10;
            }

            result = val * sign;
            return true;
        }
    }

    /// <summary>
    /// Represents a 64-bit unsigned integer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct UInt64 : IEquatable<ulong>, IComparable<ulong>
    {
        private ulong _value;

        public const ulong MaxValue = (ulong)0xffffffffffffffffL;
        public const ulong MinValue = 0;

        public bool Equals(ulong other) => this == other;

        public int CompareTo(ulong other)
        {
            if (this < other) return -1;
            else if (this > other) return 1;
            return 0;
        }

        private const int StringBufferSize = 19;
        public override unsafe string ToString()
        {
            char* buf = stackalloc char[StringBufferSize];
            char* it = &buf[StringBufferSize - 2];

            ulong val = this;

            fixed (char* pDigitPairs = NumberStringification.DigitPairs) {
                ulong div = val / 100;
                while (div != 0) {
                    *(uint*)it = *(uint*)&pDigitPairs[2 * (val - div * 100)];

                    val = div;
                    it -= 2;
                    div = val / 100;
                }

                *(uint*)it = *(uint*)&pDigitPairs[2 * val];

                if (val < 10)
                    it++;
            }

            return new string(it, 0, (int)((long)&buf[StringBufferSize] - (long)it) / sizeof(char));
        }

        public unsafe string ToHexString(bool lowerAlpha = false)
        {
            char* s = stackalloc char[16];
            NumberStringification.Int32PartToHexString(unchecked((uint)(this >> 32)), s, lowerAlpha);
            NumberStringification.Int32PartToHexString(unchecked((uint)this), s + 8, lowerAlpha);
            return new string(s, 0, 16);
        }

        public unsafe string ToPrefixedHexString(bool lowerAlpha = false)
        {
            char* s = stackalloc char[18];
            s[0] = '0';
            s[1] = 'x';

            NumberStringification.Int32PartToHexString(unchecked((uint)(this >> 32)), s + 2, lowerAlpha);
            NumberStringification.Int32PartToHexString(unchecked((uint)this), s + 2 + 8, lowerAlpha);
            return new string(s, 0, 18);
        }

        /// <summary>
        /// Tries to convert the string representation of a number to its <see cref="ulong"/> equivalent, and returns a value that indicates whether the conversion succeeded.
        /// </summary>
        /// <param name="s">A string that contains a number to convert.</param>
        /// <param name="result">For valid inputs, the parsed value. Otherwise, the value of this output parameter is undefined.</param>
        /// <returns><see langword="true"/> if <paramref name="s"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string s, out ulong result)
        {
            result = 0;

            if (s.Length == 0)
                return false;
            int mult = 1;
            for (int i = s.Length - 1; i >= 0; i--) {
                if (!char.IsDigit(s[i]))
                    return false;

                ulong delta = (ulong)((s[i] - '0') * mult);
                if (delta > (ulong.MaxValue - result))
                    return false; // overflow detected

                result += delta;
                mult *= 10;
            }

            return true;
        }
    }

    /// <summary>
    /// Represents a single-precision floating-point number.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Single : IEquatable<float>, IComparable<float>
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
    public struct Double : IEquatable<double>, IComparable<double>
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

        public override string ToString()
		{
			if (IsNaN(this))
				return "NaN";

			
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
