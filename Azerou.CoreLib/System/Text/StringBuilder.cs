using System;
using System.Collections.Generic;

namespace System.Text
{
    /// <summary>
    /// Represents a mutable string of characters.
    /// </summary>
    public sealed class StringBuilder
    {
        sealed class Part
        {
            public Part? Next;
            public char[] Data;

            public unsafe char* DataPointer {
                get {
                    fixed (char* dataPtr = Data)
                        return dataPtr;
                }
            }

            public Part(char[] data)
            {
                Data = data;
            }

            public unsafe Part(string data)
            {
                Data = new char[data.Length];

                fixed (char* src = data)
                fixed (char* dst = Data)
                    Platform.CopyMemory(src, dst, (ulong)data.Length * sizeof(char));
            }
        }

        Part? head;
        Part? tail;
        int totalLength;

        private void AppendPart(Part part)
        {
            if(tail != null) {
                tail.Next = part;
            } else {
                head = part;
            }

            tail = part;
            totalLength += part.Data.Length;
        }

        /// <summary>
        /// Appends the string representation of a specified 8-bit signed integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(sbyte value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 8-bit unsigned integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(byte value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 16-bit signed integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(short value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 32-bit signed integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(int value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 64-bit signed integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(long value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 16-bit unsigned integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(ushort value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 32-bit unsigned integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(uint value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        /// <summary>
        /// Appends the string representation of a specified 64-bit unsigned integer to this instance.
        /// </summary>
        /// <param name="value">The value to append.</param>
        /// <returns>A reference to this instance after the append operation has completed.</returns>
        public StringBuilder Append(ulong value)
        {
            var converted = value.ToString();
            AppendPart(new Part(converted));
#if !GC_IMPLEMENTED
            converted.Dispose();
#endif
            return this;
        }

        public StringBuilder Append(string value)
        {
            AppendPart(new Part(value));
            return this;
        }

        /// <summary>
        /// Converts the value of a <see cref="StringBuilder"/> to a <see cref="string"/>.
        /// </summary>
        /// <returns>A string whose value is the same as this instance.</returns>
        public unsafe override string ToString()
        {
            Part? current = head;
            if(current == null)
                return "";

            var result = string.AllocateString(totalLength);

            fixed(char* str = &result._firstChar) {
                char* strUnfixed = str; // cannot increment a fixed variable; GC shouldn't move this anyways

                do {
                    Platform.CopyMemory(current.DataPointer, strUnfixed, (ulong)current.Data.Length * sizeof(char));
                    strUnfixed += current.Data.Length;
                } while ((current = current.Next) != null);
            }

            return result;
        }
    }
}
