using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System
{
    /// <summary>
    /// Represents a character as a UTF-16 code unit.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Char
    {
        private char _value;

        /// <summary>
        /// Represents the largest possible value of a <see cref="char"/>.
        /// </summary>
        public const char MaxValue = (char)0xFFFF;

        /// <summary>
        /// Represents the smallest possible value of a <see cref="char"/>.
        /// </summary>
        public const char MinValue = (char)0x00;

        public override string ToString()
        {
            var r = " ";
            r._firstChar = this;
            return r;
        }

        /// <summary>
        /// Indicates whether the specified Unicode character is categorized as an uppercase letter.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is an uppercase letter; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsUpper(char c) => c is >= 'A' and <= 'Z';

        /// <summary>
        /// Indicates whether the specified Unicode character is categorized as a lowercase letter.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is an lowercase letter; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsLower(char c) => c is >= 'a' and <= 'z';

        /// <summary>
        /// Indicates whether the specified Unicode character is categorized as a decimal digit.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is a decimal digit; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDigit(char c) => c is >= '0' and <= '9';

        /// <summary>
        /// Indicates whether a Unicode character is categorized as a Unicode letter.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is a letter; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsLetter(char c) => c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z');

        /// <summary>
        /// Determines if the specified Unicode character is categorized as an alphanumeric character.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is an alphanumeric character; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsAlphaNumeric(char c) => IsLetter(c) || IsDigit(c);

        /// <summary>
        /// Converts the value of a Unicode character to its uppercase equivalent.
        /// </summary>
        /// <param name="c">The Unicode character to convert.</param>
        /// <returns>The uppercase equivalent of <paramref name="c"/>, or the unchanged value of <paramref name="c"/> if <paramref name="c"/> is already uppercase, has no uppercase equivalent, or is not alphabetic.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static char ToUpper(char c)
        {
            if (IsLower(c)) {
                return (char)(c - ('a' - 'A'));
            }

            return c;
        }

        /// <summary>
        /// Converts the value of a Unicode character to its lowercase equivalent.
        /// </summary>
        /// <param name="c">The Unicode character to convert.</param>
        /// <returns>The lowercase equivalent of <paramref name="c"/>, or the unchanged value of <paramref name="c"/> if <paramref name="c"/> is already lowercase, has no lowercase equivalent, or is not alphabetic.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static char ToLower(char c)
        {
            if (IsUpper(c)) {
                return (char)(c + ('a' - 'A'));
            }

            return c;
        }

        /// <summary>
        /// Determines if the specified Unicode character is categorized as white space.
        /// </summary>
        /// <param name="c">The Unicode character to evaluate.</param>
        /// <returns><see langword="true"/> if <paramref name="c"/> is a white space character; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsWhitespace(char c) => c is ' ' or '\n' or '\r' or '\t';

        public static unsafe explicit operator string(char c) => c.ToString();
    }
}
