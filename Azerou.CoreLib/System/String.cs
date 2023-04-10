using Internal.Runtime.CompilerServices;
using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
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
        /// The maximum length, in characters, of a string.
        /// </summary>
        internal const int MaxLength = 0x3FFFFFDF;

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

        public static unsafe implicit operator ReadOnlySpan<char>(string? value)
        {
            if(value == null) {
                return ReadOnlySpan<char>.Empty;
            }

            fixed(char* self = value) {
                return new ReadOnlySpan<char>(self, value.Length);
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
            string s = AllocateString(length);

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

        internal static unsafe string AllocateString(int count)
        {
            var et = EETypePtr.EETypePtrOf<string>();

            object data = RuntimeExports.RhpNewArray(et.Pointer, count);
            string s = Unsafe.As<object, string>(ref data);

            return s;
        }

        public override string ToString() => this;

		public override bool Equals(object? obj)
		{
            if(obj is string utf16)
                return Equals(utf16);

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

        /// <summary>
        /// Copies the contents of this string into the destination span.
        /// </summary>
        /// <param name="destination">The span into which to copy this string's contents.</param>
        /// <returns><see langword="true"/> if the data was copied; <see langword="false"/> if the destination was too short to fit the contents of the string.</returns>
        public unsafe bool TryCopyTo(Span<char> destination)
        {
            if(destination.Length < Length) {
                return false;
            }

            fixed (char* self = this)
            fixed (char* destPtr = destination)
                Platform.CopyMemory(self, destPtr, (ulong)(Length * sizeof(char)));

            return true;
        }

        /// <summary>
        /// Copies the contents of this string into the destination span.
        /// </summary>
        /// <param name="destination">The span into which to copy this string's contents.</param>
        /// <exception cref="ArgumentException">The destination span is shorter than the source string.</exception>
        public void CopyTo(Span<char> destination)
        {
            if (!TryCopyTo(destination))
                throw new ArgumentException($"The given destination span of size {destination.Length} is too small to fit source string of size {Length}.", nameof(destination));
        }

        static unsafe void FillStringChecked(string dest, int destPos, string src)
        {
            Debug.Assert(dest != null);
            Debug.Assert(src != null);
            if (src!.Length > dest!.Length - destPos) {
                throw new IndexOutOfRangeException();
            }

            Platform.CopyMemory(
                dst: Unsafe.AsPointer(ref Unsafe.Add(ref dest._firstChar, destPos)),
                src: Unsafe.AsPointer(ref src._firstChar),
                size: (ulong)(src.Length * sizeof(char))
            );
        }

        #region Method Group: Concat
        // NOTE: These methods are required by the compiler.

        /// <summary>
        /// Concatenates two specified instances of <see cref="String"/>.
        /// </summary>
        /// <param name="str0">The first string to concatenate.</param>
        /// <param name="str1">The second string to concatenate.</param>
        /// <returns>The concatenation of <paramref name="str0"/> and <paramref name="str1"/>.</returns>
        public static string Concat(string? str0, string? str1)
        {
            if (IsNullOrEmpty(str0)) {
                if (IsNullOrEmpty(str1)) {
                    return string.Empty;
                }

                return str1!;
            }

            if (IsNullOrEmpty(str1)) {
                return str0!;
            }

            int str0Length = str0!.Length;

            string result = AllocateString(str0Length + str1!.Length);

            FillStringChecked(result, 0, str0);
            FillStringChecked(result, str0Length, str1);

            return result;
        }

        /// <summary>
        /// Concatenates three specified instances of <see cref="String"/>.
        /// </summary>
        /// <param name="str0">The first string to concatenate.</param>
        /// <param name="str1">The second string to concatenate.</param>
        /// <param name="str2">The third string to concatenate.</param>
        /// <returns>The concatenation of <paramref name="str0"/>, <paramref name="str1"/>, and <paramref name="str2"/>.</returns>
        public static string Concat(string? str0, string? str1, string? str2)
        {
            if (IsNullOrEmpty(str0)) {
                return Concat(str1, str2);
            }

            if (IsNullOrEmpty(str1)) {
                return Concat(str0, str2);
            }

            if (IsNullOrEmpty(str2)) {
                return Concat(str0, str1);
            }

            int totalLength = str0!.Length + str1!.Length + str2!.Length;

            string result = AllocateString(totalLength);
            FillStringChecked(result, 0, str0);
            FillStringChecked(result, str0.Length, str1);
            FillStringChecked(result, str0.Length + str1.Length, str2);

            return result;
        }

        /// <summary>
        /// Concatenates four specified instances of <see cref="String"/>.
        /// </summary>
        /// <param name="str0">The first string to concatenate.</param>
        /// <param name="str1">The second string to concatenate.</param>
        /// <param name="str2">The third string to concatenate.</param>
        /// <param name="str3">The fourth string to concatenate.</param>
        /// <returns>The concatenation of <paramref name="str0"/>, <paramref name="str1"/>, <paramref name="str2"/>, and <paramref name="str3"/>.</returns>
        public static string Concat(string? str0, string? str1, string? str2, string? str3)
        {
            if (IsNullOrEmpty(str0)) {
                return Concat(str1, str2, str3);
            }

            if (IsNullOrEmpty(str1)) {
                return Concat(str0, str2, str3);
            }

            if (IsNullOrEmpty(str2)) {
                return Concat(str0, str1, str3);
            }

            if (IsNullOrEmpty(str3)) {
                return Concat(str0, str1, str2);
            }

            int totalLength = str0!.Length + str1!.Length + str2!.Length + str3!.Length;

            string result = AllocateString(totalLength);
            FillStringChecked(result, 0, str0);
            FillStringChecked(result, str0.Length, str1);
            FillStringChecked(result, str0.Length + str1.Length, str2);
            FillStringChecked(result, str0.Length + str1.Length + str2.Length, str3);

            return result;
        }

        /// <summary>
        /// Concatenates the string representations of the elements in a specified <see cref="Object"/> array.
        /// </summary>
        /// <param name="args">An object array that contains the elements to concatenate.</param>
        /// <returns>The concatenated string representations of the values of the elements in <paramref name="args"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
        /// <exception cref="OutOfMemoryException">Out of memory.</exception>
        public static string Concat(params object?[] args)
        {
            if(args == null) {
                throw new ArgumentNullException(nameof(args));
            }

            if (args.Length <= 1) {
                return args.Length == 0 ?
                    string.Empty :
                    args[0]?.ToString() ?? string.Empty;
            }

            // We need to get an intermediary string array
            // to fill with each of the args' ToString(),
            // and then just concat that in one operation.

            // This way we avoid any intermediary string representations,
            // or buffer resizing if we use StringBuilder (although the
            // latter case is partially alleviated due to StringBuilder's
            // linked-list style implementation)

            var strings = new string[args.Length];

            int totalLength = 0;

            for (int i = 0; i < args.Length; i++) {
                object? value = args[i];

                string toString = value?.ToString() ?? string.Empty; // We need to handle both the cases when value or value.ToString() is null
                strings[i] = toString;

                totalLength += toString.Length;

                if (totalLength < 0) // Check for a positive overflow
                {
                    throw new OutOfMemoryException();
                }
            }

            // If all of the ToStrings are null/empty, just return string.Empty
            if (totalLength == 0) {
                return string.Empty;
            }

            string result = AllocateString(totalLength);
            int position = 0; // How many characters we've copied so far

            for (int i = 0; i < strings.Length; i++) {
                string s = strings[i];

                Debug.Assert(s != null);
                Debug.Assert(position <= totalLength - s!.Length, "We didn't allocate enough space for the result string!");

                FillStringChecked(result, position, s);
                position += s.Length;
            }

            return result;
        }

        /// <summary>
        /// Concatenates the elements of a specified <see cref="String"/> array.
        /// </summary>
        /// <param name="values">An array of string instances.</param>
        /// <returns>The concatenated elements of <paramref name="values"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
        /// <exception cref="OutOfMemoryException">Out of memory.</exception>
        public static string Concat(params string?[] values)
        {
            if(values == null) {
                throw new ArgumentNullException(nameof(values));
            }

            if (values.Length <= 1) {
                return values.Length == 0 ?
                    string.Empty :
                    values[0] ?? string.Empty;
            }

            // It's possible that the input values array could be changed concurrently on another
            // thread, such that we can't trust that each read of values[i] will be equivalent.
            // Worst case, we can make a defensive copy of the array and use that, but we first
            // optimistically try the allocation and copies assuming that the array isn't changing,
            // which represents the 99.999% case, in particular since string.Concat is used for
            // string concatenation by the languages, with the input array being a params array.

            // Sum the lengths of all input strings
            long totalLengthLong = 0;
            for (int i = 0; i < values.Length; i++) {
                string? value = values[i];
                if (value != null) {
                    totalLengthLong += value.Length;
                }
            }

            // If it's too long, fail, or if it's empty, return an empty string.
            if (totalLengthLong > int.MaxValue) {
                throw new OutOfMemoryException();
            }
            int totalLength = (int)totalLengthLong;
            if (totalLength == 0) {
                return string.Empty;
            }

            // Allocate a new string and copy each input string into it
            string result = AllocateString(totalLength);
            int copiedLength = 0;
            for (int i = 0; i < values.Length; i++) {
                string? value = values[i];
                if (!string.IsNullOrEmpty(value)) {
                    int valueLen = value!.Length;
                    if (valueLen > totalLength - copiedLength) {
                        copiedLength = -1;
                        break;
                    }

                    FillStringChecked(result, copiedLength, value);
                    copiedLength += valueLen;
                }
            }

            // If we copied exactly the right amount, return the new string.  Otherwise,
            // something changed concurrently to mutate the input array: fall back to
            // doing the concatenation again, but this time with a defensive copy. This
            // fall back should be extremely rare.
            return copiedLength == totalLength ? result : Concat((string?[])values.Clone());
        }
        #endregion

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
            string s = AllocateString(Length);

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
            string s = AllocateString(Length);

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

            var filtered = AllocateString(c);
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
}
