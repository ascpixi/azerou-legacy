using Internal.Runtime;
using Internal.Runtime.CompilerServices;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// https://github.com/dotnet/corert/blob/master/src/System.Private.CoreLib/src/System/EETypePtr.cs
// https://github.com/dotnet/runtime/blob/master/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/EETypePtr.cs

namespace System
{
    /// <summary>
    /// Represents a pointer to an <see cref="EEType"/> instance.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EETypePtr
    {
        internal EEType* Pointer;

        public EETypePtr(IntPtr value)
        {
            Pointer = (EEType*)value;
        }

        public EETypePtr(EEType* value)
        {
            Pointer = value;
        }

        /// <summary>
        /// Whether the <see cref="EEType"/> pointed by this instance
        /// represents a single-dimensional, zero-based array.
        /// </summary>
        public bool IsSzArray => Pointer->IsSzArray;

        public EETypePtr ArrayElementType => new(Pointer->RelatedParameterType);

        internal int ArrayRank => Pointer->ArrayRank;

        public IntPtr RawValue => (IntPtr)Pointer;

        internal unsafe uint BaseSize {
            get {
                return Pointer->BaseSize;
            }
        }

        [Intrinsic]
        internal static EETypePtr EETypePtrOf<T>()
        {
            // Compilers are required to provide a low level implementation of this method.
            // This can be achieved by optimizing away the reflection part of this implementation
            // by optimizing typeof(!!0).TypeHandle into "ldtoken !!0", or by
            // completely replacing the body of this method.
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return (int)Pointer->HashCode;
        }

        internal ref T GetWritableData<T>() where T : unmanaged
        {
            //Debug.Assert(Internal.Runtime.WritableData.GetSize(IntPtr.Size) == sizeof(T));
            return ref Unsafe.AsRef<T>((void*)Pointer->WritableData);
        }
    }
}
