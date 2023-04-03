using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Represents a type using an internal metadata token.
    /// </summary>
    // Equivalent to an EETypePtr, but available and visible outside of the library.
    public struct RuntimeTypeHandle
    {
        internal EETypePtr HandleValue;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="RuntimeTypeHandle"/> class
        /// using the given safe managed method table pointer.
        /// </summary>
        internal RuntimeTypeHandle(EETypePtr ptr)
        {
            HandleValue = ptr;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuntimeTypeHandle"/> class
        /// using the given method table pointer.
        /// </summary>
        internal unsafe RuntimeTypeHandle(EEType* ptr)
        {
            HandleValue = new EETypePtr(ptr);
        }

        /// <summary>
        /// Gets a handle to the type represented by this instance.
        /// </summary>
        public IntPtr Value => HandleValue.RawValue;

        /// <summary>
        /// Gets the <see cref="EEType"/> instance this <see cref="RuntimeTypeHandle"/> represents.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal unsafe EEType* GetEEType() => HandleValue.Pointer;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode() => HandleValue.GetHashCode();

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Test.CoreLib/src/System/RuntimeTypeHandle.cs#L21
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe IntPtr GetValueInternal(RuntimeTypeHandle handle) => handle.HandleValue.RawValue;
    }
}