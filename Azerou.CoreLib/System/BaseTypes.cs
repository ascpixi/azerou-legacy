using Internal.Runtime;
using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Provides the base class for value types.
    /// </summary>
    public abstract class ValueType
    {
        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public unsafe override int GetHashCode()
        {
            var data = (byte*)GetObjectPointer() + sizeof(MethodTable*);
            var dataSize = GetRawDataSize();

            int hashValue = 0;

            for (int i = 0; i < dataSize; i++) {
                hashValue += data[i];
                hashValue += (hashValue << 10);
                hashValue ^= (hashValue >> 6);
            }

            hashValue += (hashValue << 3);
            hashValue ^= (hashValue >> 11);
            hashValue += (hashValue << 15);

            return hashValue;
        }

        public unsafe override bool Equals(object? o)
        {
            if (o == null || o.ObjEEType != this.ObjEEType) {
                return false;
            }

            if(o is not ValueType other) {
                return false;
            }

            var selfData = (byte*)GetObjectPointer() + sizeof(MethodTable*);
            var otherData = (byte*)other.GetObjectPointer() + sizeof(MethodTable*);
            var size = GetRawDataSize();

            return Platform.CompareMemory(selfData, otherData, size);
        }
    }

    /// <summary>
    /// Specifies a return value type for a method that does not return a value.
    /// </summary>
    public struct Void { }
}
