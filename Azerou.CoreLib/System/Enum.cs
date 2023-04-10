
using Internal.Runtime;
using Internal.Runtime.CompilerServices;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Provides the base class for enumerations.
    /// </summary>
    public abstract class Enum : ValueType
    {
        /// <summary>
        /// Determines whether one or more bit fields are set in the current instance.
        /// </summary>
        /// <param name="flag">An enumeration value.</param>
        /// <returns><see langword="true"/> if the bit field or bit fields that are set in flag are also set in the current instance; otherwise, <see langword="false"/>.</returns>
        [Intrinsic]
        public bool HasFlag(Enum flag)
        {
            if(TryGetUnboxedValueOfEnumOrInteger(flag, out ulong flagMask)) {
                if(TryGetUnboxedValueOfEnumOrInteger(this, out ulong self)) {
                    return (self | flagMask) != 0;
                }
            }

            return false;
        }

        internal static unsafe bool TryGetUnboxedValueOfEnumOrInteger(object value, out ulong result)
        {
            var eeType = value.ObjEEType;
            // For now, this check is required to flush out pointers.
            if (eeType->IsParameterizedType) {
                result = 0;
                return false;
            }

            EETypeElementType elementType = eeType->ElementType;

            ref byte pValue = ref value.GetRawData();

            switch (elementType) {
                case EETypeElementType.Boolean:
                    result = Unsafe.As<byte, bool>(ref pValue) ? 1UL : 0UL;
                    return true;

                case EETypeElementType.Char:
                    result = (ulong)(long)Unsafe.As<byte, char>(ref pValue);
                    return true;

                case EETypeElementType.SByte:
                    result = (ulong)(long)Unsafe.As<byte, sbyte>(ref pValue);
                    return true;

                case EETypeElementType.Byte:
                    result = (ulong)(long)Unsafe.As<byte, byte>(ref pValue);
                    return true;

                case EETypeElementType.Int16:
                    result = (ulong)(long)Unsafe.As<byte, short>(ref pValue);
                    return true;

                case EETypeElementType.UInt16:
                    result = (ulong)(long)Unsafe.As<byte, ushort>(ref pValue);
                    return true;

                case EETypeElementType.Int32:
                    result = (ulong)(long)Unsafe.As<byte, int>(ref pValue);
                    return true;

                case EETypeElementType.UInt32:
                    result = (ulong)(long)Unsafe.As<byte, uint>(ref pValue);
                    return true;

                case EETypeElementType.Int64:
                    result = (ulong)(long)Unsafe.As<byte, long>(ref pValue);
                    return true;

                case EETypeElementType.UInt64:
                    result = (ulong)(long)Unsafe.As<byte, ulong>(ref pValue);
                    return true;

                default:
                    result = 0;
                    return false;
            }
        }

        public override string ToString()
        {
            if(TryGetUnboxedValueOfEnumOrInteger(this, out ulong val)) {
                return val.ToString();
            }

            // this should never happen!
            return ReportToStringFailAndFallback(this);
        }

        // Reports a ToString failure and returns the fallback string.
        static unsafe string ReportToStringFailAndFallback(Enum o)
        {
            var addr = (ulong)o.GetObjectPointer();
            Debug.LogWarning("Stringification of enum @ " + addr + " failed. Using the fallback string.");
            return "(unknown)";
        }

        public override bool Equals(object? o)
        {
            if (o == null || o.GetType() != GetType())
                return false;
                
            if(!TryGetUnboxedValueOfEnumOrInteger(this, out ulong v1)) {
                unsafe {
                    var addr = (ulong)o.GetObjectPointer();
                    Debug.LogWarning("Comparison of enum @ " + addr.ToPrefixedHexString() + " failed; couldn't get the 1st (this) enums underlying value.");
                    return false;
                }
            }

            if(!TryGetUnboxedValueOfEnumOrInteger(o, out ulong v2)) {
                unsafe {
                    var addr = (ulong)o.GetObjectPointer();
                    Debug.LogWarning("Comparison of enum @ " + addr.ToPrefixedHexString() + " failed; couldn't get the 2nd (o) enums underlying value.");
                    return false;
                }
            }

            return v1 == v2;
        }

        static unsafe void ReportHashCodeFail(Enum o)
        {
            var addr = (ulong)o.GetObjectPointer();
            Debug.LogWarning("Getting the hashcode of enum @ " + addr + " failed.");
        }

        public override int GetHashCode()
        {
            if(!TryGetUnboxedValueOfEnumOrInteger(this, out ulong v)) {
                ReportHashCodeFail(this);
                return base.GetHashCode(); // fallback to the Object.GetHashCode implementation
            }

            return unchecked((int)v);
        }
    }
}