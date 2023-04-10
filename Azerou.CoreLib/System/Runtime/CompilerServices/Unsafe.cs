using System;
using System.Runtime.CompilerServices;

namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Contains generic, low-level functionality for manipulating managed and unmanaged pointers.
    /// </summary>
    // https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.unsafe?view=net-6.0
    public static unsafe class Unsafe
	{
        /// <summary>
        /// Adds an offset to the given managed pointer.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="source">The managed pointer to add the offset to.</param>
        /// <param name="elementOffset">The offset to add.</param>
        /// <returns>A new managed pointer that reflects the addition of the specified offset to the source pointer.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern ref T Add<T>(ref T source, int elementOffset);

        /// <summary>
        /// Adds an offset to the given managed pointer.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="source">The managed pointer to add the offset to.</param>
        /// <param name="elementOffset">The offset to add.</param>
        /// <returns>A new managed pointer that reflects the addition of the specified offset to the source pointer.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern ref T Add<T>(ref T source, IntPtr elementOffset);

        /// <summary>
        /// Reinterprets the given managed pointer as a new managed pointer to a value of type <typeparamref name="TTo"/>.
        /// </summary>
        /// <typeparam name="TFrom">The type of managed pointer to reinterpret.</typeparam>
        /// <typeparam name="TTo">The desired type of the managed pointer.</typeparam>
        /// <param name="source">The managed pointer to reinterpret.</param>
        /// <returns>A managed pointer to a value of type <typeparamref name="TTo"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern ref TTo As<TFrom, TTo>(ref TFrom source);

        /// <summary>
        /// Casts the given object to the specified type.
        /// </summary>
        /// <remarks>
        /// This API is used to cast an object to the given type, suppressing the runtime's normal type safety checks. It is the caller's responsibility to ensure that the cast is legal. No InvalidCastException will be thrown.
        /// </remarks>
        /// <typeparam name="T">The type which the object will be cast to.</typeparam>
        /// <param name="value">The object to cast.</param>
        /// <returns>The original object, cast to the given type.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern T As<T>(object value) where T : class;

        /// <summary>
        /// Converts a managed pointer into an unmanaged pointer.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="value">The managed pointer to convert.</param>
        /// <returns>An unmanaged pointer corresponding to the original source pointer.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern void* AsPointer<T>(ref T value);

        /// <summary>
        /// Converts an unmanaged pointer into a managed pointer to a value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="pointer">The unmanaged pointer to convert.</param>
        /// <returns>A managed pointer to a value of type <typeparamref name="T"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern ref T AsRef<T>(void* pointer);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T AsRef<T>(IntPtr pointer) => ref AsRef<T>((void*)pointer);

        /// <summary>
        /// Reinterprets the given location as a reference to a value of type <typeparamref name="T"/>.
        /// </summary>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern ref T AsRef<T>(in T source);

        /// <summary>
        /// Returns the size of a value of the given type parameter.
        /// </summary>
        /// <typeparam name="T">The type whose size is to be retrieved.</typeparam>
        /// <returns>The size, in bytes, of a value of type <typeparamref name="T"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static extern int SizeOf<T>();

        /// <summary>
        /// Adds a byte offset to the given managed pointer.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="source">The managed pointer to add the offset to.</param>
        /// <param name="byteOffset">The offset to add.</param>
        /// <returns>A new managed pointer that reflects the addition of the specified byte offset to the source pointer.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset)
        {
            for (; ; )
                ;
        }

        /// <summary>
        /// Adds a byte offset to the given managed pointer.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <param name="source">The managed pointer to add the offset to.</param>
        /// <param name="byteOffset">The offset to add.</param>
        /// <returns>A new managed pointer that reflects the addition of the specified byte offset to the source pointer.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T AddByteOffset<T>(ref T source, nuint byteOffset)
        {
            return ref AddByteOffset(ref source, (IntPtr)(void*)byteOffset);
        }

        /// <summary>
        /// Returns a null managed pointer to a value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
        /// <returns>A null managed pointer to a value of type <typeparamref name="T"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T NullRef<T>()
        {
            return ref AsRef<T>(null);

            // ldc.i4.0
            // conv.u
            // ret
        }

        /// <summary>
        /// Determines if a given managed pointer to a value of type <typeparamref name="T"/> is a null reference.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if source is a <see langword="null"/> reference; otherwise, <see langword="false"/>.
        /// </returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullRef<T>(ref T source)
        {
            return AsPointer(ref source) == null;

            // ldarg.0
            // ldc.i4.0
            // conv.u
            // ceq
            // ret
        }

        /// <summary>
        /// Determines whether the specified references point to the same location.
        /// </summary>
        /// <param name="left">The first managed pointer to compare.</param>
        /// <param name="right">The second managed pointer to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> point to the same location; otherwise, <see langword="false"/>.</returns>
        [Intrinsic, MethodImpl(MethodImplOptions.AggressiveInlining)]
        public extern static bool AreSame<T>(ref T left, ref T right);


    }
}
