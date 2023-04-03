using Internal.Runtime.CompilerServices;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
    // CONTRACT with Runtime
    // The String type is one of the primitives understood by the compilers and runtime
    // Data Contract: One int field, m_stringLength, the number of 2-byte wide chars that are valid

    // STRING LAYOUT
    // -------------
    // Strings are null-terminated for easy interop with native, but the value returned by String.Length
    // does NOT include this null character in its count.  As a result, there's some trickiness here in the
    // layout and allocation of strings that needs explanation...
    //
    // String is allocated like any other array, using the RhNewArray API.  It is essentially a very special
    // char[] object.  In order to be an array, the String MethodTable must have an 'array element size' of 2,
    // which is setup by a special case in the binder.  Strings must also have a typical array instance
    // layout, which means that the first field after the m_pEEType field is the 'number of array elements'
    // field.  However, here, it is called m_stringLength because it contains the number of characters in the
    // string (NOT including the terminating null element) and, thus, directly represents both the array
    // length and String.Length.
    //
    // As with all arrays, the GC calculates the size of an object using the following formula:
    //
    //      obj_size = align(base_size + (num_elements * element_size), sizeof(void*))
    //
    // The values 'base_size' and 'element_size' are both stored in the MethodTable for String and 'num_elements'
    // is m_stringLength.
    //
    // Our base_size is the size of the fixed portion of the string defined below.  It, therefore, contains
    // the size of the m_firstChar field in it.  This means that, since our string data actually starts
    // inside the fixed 'base_size' area, and our num_elements is equal to String.Length, we end up with one
    // extra character at the end.  This is how we get our extra null terminator which allows us to pass a
    // pinned string out to native code as a null-terminated string.  This is also why we don't increment the
    // requested string length by one before passing it to RhNewArray.  There is no need to allocate an extra
    // array element, it is already allocated here in the fixed layout of the String.
    //
    // Typically, the base_size of an array type is aligned up to the nearest pointer size multiple (so that
    // array elements start out aligned in case they need alignment themselves), but we don't want to do that
    // with String because we are allocating String.Length components with RhNewArray and the overall object
    // size will then need another alignment, resulting in wasted space.  So the binder specially shrinks the
    // base_size of String, leaving it unaligned in order to allow the use of that otherwise wasted space.
    //
    // One more note on base_size -- on 64-bit, the base_size ends up being 22 bytes, which is less than the
    // min_obj_size of (3 * sizeof(void*)).  This is OK because our array allocator will still align up the
    // overall object size, so a 0-length string will end up with an object size of 24 bytes, which meets the
    // min_obj_size requirement.

    /// <summary>
    /// Represents text as a sequence of UTF-16 code units.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime.Base/src/System/String.cs
    [StructLayout(LayoutKind.Sequential)]
    public sealed class String
#if !GC_IMPLEMENTED
        : IDisposable
#endif
	{
        // The layout of the string type is a contract with the compiler.
        int _length;
        internal char _firstChar;

        /// <summary>
        /// Represents the empty string.
        /// </summary>
        [Intrinsic]
		public static readonly string Empty = "";

        /// <summary>
        /// Gets the number of characters in the current String object.
        /// </summary>
        public int Length {
			[Intrinsic]
			get { return _length; }
			internal set { _length = value; }
		}

		public unsafe char this[int index] {
			[Intrinsic]
			get {
				return Unsafe.Add(ref _firstChar, index);
			}
		}

#region Constructors
#pragma warning disable 824
        // These constructors are marked as extern, because they will be swapped by
        // RyuJIT to their String.Ctor(...) counterparts. This is hard-coded in, and
        // to change this, the source code of the compiler would need to be changed.
        // This is required, as normally constructors operate on already allocated
        // objects that are "blank slates" - we need to manually allocate strings,
        // as the constructors result in objects of variable sizes.

        /// <summary>
        /// Initializes a new instance of the <see cref="string"/> class to the value indicated by a specified pointer to an array of Unicode characters.
        /// </summary>
        /// <param name="ptr">A pointer to a null-terminated array of Unicode characters.</param>
        public extern unsafe String(char* ptr);
        private static unsafe string Ctor(char* ptr)
        {
            int i = 0;
            while (ptr[i++] != 0x00) { }
            return Ctor(ptr, 0, i - 1);
        }

        public extern String(IntPtr ptr);
        private static unsafe string Ctor(IntPtr ptr)
        {
            return Ctor((char*)ptr);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="string"/> class to the Unicode characters indicated in the specified character array.
        /// </summary>
        /// <param name="buf">An array of Unicode characters.</param>
		public extern String(char[] buf);
        private static unsafe string Ctor(char[] buf)
        {
            fixed (char* pBuf = buf) {
                return Ctor(pBuf, 0, buf.Length);
            }
        }

        /// <summary>
        /// Initializes a new instance of the String class to the value indicated by a specified pointer to an array of Unicode characters, a starting character position within that array, and a length.
        /// </summary>
        /// <param name="ptr">A pointer to an array of Unicode characters.</param>
        /// <param name="startIndex">The starting position within <paramref name="ptr"/>.</param>
        /// <param name="length">The number of characters within <paramref name="ptr"/> to use.</param>
		public extern unsafe String(char* ptr, int startIndex, int length);
        private static unsafe string Ctor(char* ptr, int index, int length)
        {
            char* start = ptr + index;
            string s = CreateBlank(length);

            fixed (char* c = &s._firstChar) {
                Platform.CopyMemory((byte*)c, (byte*)start, (ulong)length * sizeof(char));
                c[length] = '\0';
            }

            return s;
        }

        /// <summary>
        /// Initializes a new instance of the String class to the value indicated by an array of Unicode characters, a starting character position within that array, and a length.
        /// </summary>
        /// <param name="buf">An array of Unicode characters.</param>
        /// <param name="startIndex">The starting position within <paramref name="buf"/>.</param>
        /// <param name="length">The number of characters within <paramref name="buf"/> to use.</param>
		public extern unsafe String(char[] buf, int startIndex, int length);
        private static unsafe string Ctor(char[] buf, int startIndex, int length)
        {
            fixed (char* pBuf = buf) {
                return Ctor(buf, startIndex, length);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="string"/> class to the value indicated by a specified Unicode character repeated a specified number of times.
        /// </summary>
        /// <param name="c">A Unicode character.</param>
        /// <param name="count">The number of times <paramref name="c"/> occurs.</param>
        public extern String(char c, int count);
        private static unsafe string Ctor(char c, int count)
        {
            var et = EETypePtr.EETypePtrOf<string>();

            object data = RuntimeExports.RhpNewArray(et.Pointer, count);
            string s = Unsafe.As<object, string>(ref data);

            fixed (char* sPtr = &s._firstChar) {
                for (int i = 0; i < count; i++) {
                    sPtr[i] = c;
                }
            }

            return s;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="String"/> class to the Unicode characters indicated in the specified read-only span.
        /// </summary>
        /// <param name="value">A read-only span of Unicode characters.</param>
        public extern String(ReadOnlySpan<char> value);
        private static unsafe string Ctor(ReadOnlySpan<char> value)
        {
            fixed(char* ptr = value) {
                return Ctor(ptr, 0, value.Length);
            }
        }

#pragma warning restore 824
#endregion

        // TODO: remove duplicated method body
        internal static unsafe string CreateBlank(int count)
        {
            var et = EETypePtr.EETypePtrOf<string>();

            object data = RuntimeExports.RhpNewArray(et.Pointer, count);
            string s = Unsafe.As<object, string>(ref data);

            return s;
        }

        public override string ToString() => this;

		public override bool Equals(object obj)
		{
            if(obj is string utf16)
                return Equals(utf16);

            if (obj is astring ascii)
                return Equals(ascii);

            return false;
		}

		public bool Equals(string val)
		{
			if (this.Length != val.Length)
				return false;

			for (int i = 0; i < this.Length; i++) {
				if (this[i] != val[i])
					return false;
			}

			return true;
		}

        public bool Equals(ASCIIString val)
        {
            if (this.Length != val.Length)
                return false;

            for (int i = 0; i < this.Length; i++) {
                if (this[i] != (char)val[i])
                    return false;
            }

            return true;
        }

		public static bool operator ==(string a, string b) => a.Equals(b);

		public static bool operator !=(string a, string b) => !a.Equals(b);

		public override int GetHashCode()
		{
            unsafe {
                fixed (char* src = this) {
                    int hash1 = 5381;
                    int hash2 = hash1;

                    int c;
                    char* s = src;
                    while ((c = s[0]) != 0) {
                        hash1 = ((hash1 << 5) + hash1) ^ c;
                        c = s[1];
                        if (c == 0)
                            break;
                        hash2 = ((hash2 << 5) + hash2) ^ c;
                        s += 2;
                    }

                    return hash1 + (hash2 * 1566083941);
                }
            }
        }

        //// TODO: This
        //public static string Format(string format, params object[] args)
        //{
        //	var len = format.Length;

        //	for (int i = 0; i < len; i++) {
        //		args[0].ToString();
        //	}

        //	return format;
        //}

#region Method Group: Trim
        /// <summary>
        /// Removes all leading and trailing white-space characters from the current string.
        /// </summary>
        /// <returns>The string that remains after all white-space characters are removed from the start and end of the current string. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
        public unsafe string Trim()
        {
            int begin = 0, end = 0;
            for (int i = 0; i < Length; i++) {
                if (!char.IsWhitespace(this[i])) {
                    begin = i;
                }
            }

            for (int i = Length - 1; i >= 0; i--) {
                if (!char.IsWhitespace(this[i])) {
                    end = i;
                }
            }

            if(begin == 0 && end == Length - 1) {
                return this; // no need to allocate a new object
            }

            fixed(char* ptr = this) {
                return new string(ptr, begin, end - begin);
            }
        }

        /// <summary>
        /// Removes all the leading white-space characters from the current string.
        /// </summary>
        /// <returns>The string that remains after all white-space characters are removed from the start of the current string. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
        public unsafe string TrimStart()
        {
            int begin = 0;
            for (int i = 0; i < Length; i++) {
                if (!char.IsWhitespace(this[i])) {
                    begin = i;
                }
            }

            if (begin == 0) {
                return this;
            }

            fixed (char* ptr = this) {
                return new string(ptr, begin, Length - begin);
            }
        }

        /// <summary>
        /// Removes all the trailing white-space characters from the current string.
        /// </summary>
        /// <returns>The string that remains after all white-space characters are removed from the end of the current string. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
        public unsafe string TrimEnd()
        {
            int end = 0;
            for (int i = Length - 1; i >= 0; i--) {
                if (!char.IsWhitespace(this[i])) {
                    end = i;
                }
            }

            if(end == Length - 1) {
                return this;
            }

            fixed (char* ptr = this) {
                return new string(ptr, 0, end + 1);
            }
        }
#endregion

#region Method Group: StartsWith/EndsWith
        /// <summary>
        /// Determines whether this string instance starts with the specified character.
        /// </summary>
        /// <param name="value">The character to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> matches the beginning of this string; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(char value)
        {
            if (Length == 0)
                return false;

            return this[0] == value;
        }

        /// <summary>
        /// Determines whether the beginning of this string instance matches the specified string.
        /// </summary>
        /// <param name="value">The string to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> matches the beginning of this string; otherwise, <see langword="false"/>.</returns>
        public bool StartsWith(string value)
        {
            if(Length < value.Length)
                return false;

            for (int i = 0; i < value.Length; i++) {
                if (this[i] != value[i]) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Determines whether the end of this string instance matches the specified character.
        /// </summary>
        /// <param name="value">The character to compare.</param>
        /// <returns><see langword="true"/> if the end of this instance matches the specified character; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(char value)
        {
            if (Length == 0)
                return false;

            return this[Length - 1] == value;
        }

        /// <summary>
        /// Determines whether the end of this string instance matches the specified string.
        /// </summary>
        /// <param name="value">The string to compare.</param>
        /// <returns><see langword="true"/> if the end of this instance matches the specified string; otherwise, <see langword="false"/>.</returns>
        public bool EndsWith(string value)
        {
            if (Length < value.Length)
                return false;

            int j = 0;
            for (int i = Length - value.Length; i < Length; i++) {
                if (this[i] != value[j]) {
                    return false;
                }

                j++;
            }

            return true;
        }
#endregion

        /// <summary>
        /// Determines whether the specified string is <see langword="null"/> or an empty string.
        /// </summary>
        /// <param name="value">The string to test.</param>
        /// <returns><see langword="true"/> if the value parameter is <see langword="null"/> or an empty string (""); otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty(string? value) => value == null || value.Length == 0;

        /// <summary>
        /// Determines whether a specified string is <see langword="null"/>, empty, or consists only of white-space characters.
        /// </summary>
        /// <param name="value">The string to test.</param>
        /// <returns><see langword="true"/> if the <paramref name="value"/> parameter is <see langword="null"/> or <see cref="string.Empty"/>, or if value consists exclusively of white-space characters.</returns>
        public static bool IsNullOrWhiteSpace(string? value)
        {
            if (IsNullOrEmpty(value))
                return true;

            for (int i = 0; i < value!.Length; i++) {
                if (!char.IsWhitespace(value![i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns a copy of this string converted to uppercase.
        /// </summary>
        /// <returns>A string in uppercase.<returns>
        public unsafe string ToUpper()
        {
            string s = CreateBlank(Length);

            fixed (char* sPtr = &s._firstChar) {
                for (int i = 0; i < Length; i++) {
                    sPtr[i] = char.ToUpper(this[i]);
                }
            }

            return s;
        }

        /// <summary>
        /// Returns a copy of this string converted to lowercase.
        /// </summary>
        /// <returns>A string in lowercase.</returns>
        public unsafe string ToLower()
        {
            string s = CreateBlank(Length);

            fixed (char* sPtr = &s._firstChar) {
                for (int i = 0; i < Length; i++) {
                    sPtr[i] = char.ToLower(this[i]);
                }
            }

            return s;
        }

        /// <summary>
        /// Retrieves a substring from this instance. The substring starts at a specified character position and continues to the end of the string.
        /// </summary>
        /// <param name="startIndex">The zero-based starting character position of a substring in this instance.</param>
        /// <returns>A string that is equivalent to the substring that begins at <paramref name="startIndex"/> in this instance, or <see cref="Empty"/> if <paramref name="startIndex"/> is equal to the length of this instance.</returns>
        public unsafe string Substring(int startIndex)
        {
            if (startIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(startIndex), startIndex, "The given start substring index is negative.");

            if (startIndex > Length)
                throw new ArgumentOutOfRangeException(nameof(startIndex), startIndex, "The given start substring index is greater than the length of the string.");

            int characterAmt = Length - startIndex;
            char* charBuffer = stackalloc char[characterAmt];

            fixed(char* self = this)
            {
                Platform.CopyMemory(self, charBuffer, (ulong)characterAmt);
            }

            return new string(charBuffer, 0, characterAmt);
        }

        /// <summary>
        /// Returns a value indicating whether a specified character occurs within this string.
        /// </summary>
        /// <param name="c">The character to seek.</param>
        /// <returns><see langword="true"/> if the <paramref name="value"/> parameter occurs within this string; otherwise, <see langword="false"/>.</returns>
        public bool Contains(char value)
        {
            for (int i = 0; i < Length; i++) {
                if (this[i] == value)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Returns a value indicating whether a specified substring occurs within this string.
        /// </summary>
        /// <param name="value">The string to seek.</param>
        /// <returns><see langword="true"/> if the <paramref name="value"/> parameter occurs within this string, or if value is the empty string (""); otherwise, <see langword="false"/>.</returns>
        public bool Contains(string value)
        {
            if (value.Length == 0)
                return true;

            int searchStrIdx = 0;
            for (int i = 0; i < Length; i++) {
                if(this[i] == value[searchStrIdx]) {
                    searchStrIdx++;
                }

                if(searchStrIdx == value.Length) {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Filters a string by applying a condition to each character in the string and returning a new string that contains only characters that pass the condition.
        /// </summary>
        /// <param name="filter">The condition to apply to each character in the string.</param>
        /// <returns>A new string that contains only characters that pass the condition.</returns>
        public unsafe string Filter(Predicate<char> filter)
        {
            int c = 0;
            for (int i = 0; i < Length; i++) {
                if (filter(this[i])) {
                    c++;
                }
            }

            var filtered = CreateBlank(c);
            int j = 0;

            fixed (char* outstr = &filtered._firstChar) {
                for (int i = 0; i < Length; i++) {
                    if (filter(this[i])) {
                        outstr[j] = this[i];
                        j++;
                    }
                }
            }

            return filtered;
        }
    }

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
            if(IsLower(c)) {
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
