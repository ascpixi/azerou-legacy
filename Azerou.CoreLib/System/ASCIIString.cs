global using astring = System.ASCIIString;

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System
{
    /// <summary>
    /// Represents text as a sequence of ASCII characters. 
    /// </summary>
    // Useful in Azerou as we are interfacing with a lot of low-level APIs that use
    // ASCII as the preferred encoding.
    [StructLayout(LayoutKind.Sequential)]
    public sealed class ASCIIString : IDisposable
    {
        byte[] characters;

        readonly static byte[] EmptyString = new byte[] { 0x00 };

        /// <summary>
        /// Initializes a new instance of the <see cref="ASCIIString"/> class with an array of ASCII encoded characters.
        /// </summary>
        /// <param name="characters">An array of ASCII encoded characters.</param>
        public unsafe ASCIIString(byte[] characters)
        {
            if(characters.Length != 0) {
                if (characters[characters.Length - 1] == 0x00) {
                    // already null-terminated
                    this.characters = characters.Clone();
                } else {
                    // for interop purposes, null-termination is required
                    this.characters = new byte[characters.Length + 1];

                    fixed(byte* src = characters) {
                        fixed(byte* dst = this.characters) {
                            Platform.CopyMemory(src, dst, (ulong)characters.Length);
                            dst[characters.Length] = 0x00;
                        }
                    }
                }
            } else {
                this.characters = EmptyString;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASCIIString"/> class with an array of Unicode characters.
        /// </summary>
        /// <param name="characters">An array of Unicode characters.</param>
        public ASCIIString(char[] characters)
        {
            if(characters.Length != 0) {
                if (characters[characters.Length - 1] == 0x00) {
                    // already null-terminated
                    this.characters = characters.Transform(x => (byte)x);
                } else {
                    // for interop purposes, null-termination is required
                    this.characters = new byte[characters.Length + 1];

                    for (int i = 0; i < characters.Length; i++) {
                        this.characters[i] = (byte)characters[i];
                    }

                    this.characters[characters.Length] = 0x00;
                }
            } else {
                this.characters = EmptyString;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASCIIString"/> class with a null-terminated string of ASCII encoded characters.
        /// </summary>
        /// <param name="nullTerminatedString">A null-terminated string of ASCII encoded characters.</param>
        public unsafe ASCIIString(byte* nullTerminatedString)
        {
            ulong length = 0;
            byte* countCopy = nullTerminatedString;

            while (*countCopy++ != 0x00) {
                length++;
            }

            this.characters = new byte[length + 1]; // + 1 for null-termination

            fixed(byte* ptr = characters) {
                Platform.CopyMemory(nullTerminatedString, ptr, length);
            }
        }

        /// <summary>
        /// Gets the length of the string, in characters.
        /// </summary>
        public int Length => characters.Length - 1;

        public override bool Equals(object? o)
        {
            if (o is astring ascii)
                return Equals(ascii);

            if (o is string utf16)
                return utf16.Equals(this);

            return false;
        }

        public bool Equals(astring val)
        {
            if (Length != val.Length)
                return false;

            for (int i = 0; i < this.Length; i++) {
                if (this[i] != val[i])
                    return false;
            }

            return true;
        }

        public byte this[int index] => characters[index];

        /// <summary>
        /// Gets the ASCII character, interpreted as an UTF-16 value, at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the character to get.</param>
        /// <returns>The character at the specified index.</returns>
        public char GetUTF16(int index) => (char)characters[index];

        /// <summary>
        /// Gets a pointer to the first byte in the ASCII encoded string. The returned
        /// pointer is guaranteed to be null-terminated.
        /// </summary>
        /// <returns>A pointer to the first byte in the ASCII encoded string.</returns>
        public unsafe byte* GetPointer()
        {
            fixed (byte* ptr = characters)
                return ptr;
        }

        // TODO: This can be optimized. Currently, we're doing an unnecessary copy. If RyuJIT will replace a .ctor
        //       that we define ourselves from scratch, then a `new string(byte* ptr)` constructor can be created.
        public override string ToString() => new(characters.Transform(x => (char)x));

        public override int GetHashCode()
        {
            // TODO: Better hashing for ASCII strings
            int hash = 0;
            int prime = 31;
            int length = characters.Length;

            for (int i = 0; i < length; i++) {
                hash = (hash * prime) + characters[i];
            }

            return hash;
        }
    }
}
