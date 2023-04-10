using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime;
using System.Text;
using System.Runtime.InteropServices;

namespace System.Threading
{
    public static class Interlocked
    {
        // See interlocked.c in Azerou.NativeLib.

        #region CompareExchange
        /// <summary>
        /// Compares two 32-bit signed integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <param name="location1">The destination, whose value is compared with <paramref name="comparand"/> and possibly replaced.</param>
        /// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
        /// <param name="comparand">The value that is compared to the value at <paramref name="location1"/>.</param>
        /// <returns>The original value in <paramref name="location1"/>.</returns>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_CompareExchange32")]
        public static extern int CompareExchange(ref int location1, int value, int comparand);

        /// <summary>
        /// Compares two 32-bit unsigned integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <inheritdoc cref="CompareExchange(ref int, int, int)"/>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_CompareExchange32")]
        public static extern uint CompareExchange(ref uint location1, uint value, uint comparand);

        /// <summary>
        /// Compares two 64-bit signed integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <inheritdoc cref="CompareExchange(ref int, int, int)"/>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_CompareExchange64")]
        public static extern long CompareExchange(ref long location1, long value, long comparand);

        /// <summary>
        /// Compares two 64-bit unsigned integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <inheritdoc cref="CompareExchange(ref int, int, int)"/>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_CompareExchange64")c]
        public static extern ulong CompareExchange(ref ulong location1, ulong value, ulong comparand);

        /// <summary>
        /// Compares two 128-bit unsigned integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <inheritdoc cref="CompareExchange(ref int, int, int)"/>
        [DllImport("*", EntryPoint = "Interlocked_CompareExchange128")]
        public static extern byte CompareExchange(ref ulong location1, ulong valueHigh, ulong valueLow, ref ulong comparand);

        /// <inheritdoc cref="CompareExchange(ref ulong, ulong, ulong, ref ulong)"/>
        [DllImport("*", EntryPoint = "Interlocked_CompareExchange128")]
        public static unsafe extern byte CompareExchange(ulong* location1, ulong valueHigh, ulong valueLow, ulong* comparand);

        /// <summary>
        /// Compares two 128-bit signed integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <inheritdoc cref="CompareExchange(ref int, int, int)"/>
        [DllImport("*", EntryPoint = "Interlocked_CompareExchange128")]
        public static extern byte CompareExchange(ref long location1, long valueHigh, long valueLow, ref long comparand);

        /// <inheritdoc cref="CompareExchange(ref long, long, long, ref long)"/>
        [DllImport("*", EntryPoint = "Interlocked_CompareExchange128")]
        public static unsafe extern byte CompareExchange(long* location1, long valueHigh, long valueLow, long* comparand);

        /// <summary>
        /// Compares two instances of the specified reference type <typeparamref name="T"/> for reference equality and, if they are equal, replaces the first one.
        /// </summary>
        /// <param name="location1">The destination, whose value is compared by reference with <paramref name="comparand"/> and possibly replaced.</param>
        /// <param name="value">The value that replaces the destination value if the comparison by reference results in equality.</param>
        /// <param name="comparand">The object that is compared by reference to the value at <paramref name="location1"/>.</param>
        /// <returns>The original value in <paramref name="location1"/>.</returns>
        /// <exception cref="NullReferenceException">The address of <paramref name="location1"/> is a null pointer.</exception>
        /// <typeparam name="T">The type to be used for <paramref name="location1"/>, <paramref name="value"/>, and <paramref name="comparand"/>. This type must be a reference type.</typeparam>
        [Intrinsic]
        public static T CompareExchange<T>(ref T location1, T value, T comparand) where T : class =>
            Unsafe.As<T>(CompareExchange(ref Unsafe.As<T, object?>(ref location1), value, comparand)!);

        // This swaps two references, and a reference is 64-bit, so the 64-bit compare-exchange method is used
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_CompareExchange64")]
        public static extern object? CompareExchange(ref object? location1, object? value, object? comparand);
        #endregion

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Add32")]
        public static extern uint Add(ref uint location1, uint value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Add64")]
        public static extern ulong Add(ref ulong location1, ulong value);

        #region FetchAdd
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_FetchAdd32")]
        public static extern int FetchAdd(ref int location1, int value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_FetchAdd64")]
        public static extern long FetchAdd(ref long location1, long value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_FetchAdd32")]
        public static extern uint FetchAdd(ref uint location1, uint value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_FetchAdd64")]
        public static extern ulong FetchAdd(ref ulong location1, ulong value);
        #endregion

        #region Exchange
        /// <summary>
        /// Sets a 32-bit unsigned integer to a specified value and returns the original value, as an atomic operation.
        /// </summary>
        /// <param name="location1">The variable to set to the specified value.</param>
        /// <param name="value">The value to which the <paramref name="location1"/> parameter is set.</param>
        /// <returns>The original value of <paramref name="location1"/>.</returns>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Exchange32")]
        public static extern uint Exchange(ref uint location1, uint value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Exchange32")]
        public static extern int Exchange(ref int location1, int value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Exchange64")]
        public static extern ulong Exchange(ref ulong location1, ulong value);

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Exchange64")]
        public static extern long Exchange(ref long location1, long value);
        #endregion

        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_Sub32")]
        public static extern uint Sub(ref uint location1, uint value);

        /// <summary>
        /// Synchronizes memory access as follows: the processor executing the current thread cannot reorder instructions in such a way that memory accesses prior to the call to MemoryBarrier() execute after memory accesses that follow the call to MemoryBarrier().
        /// </summary>
        [Intrinsic, DllImport("*", EntryPoint = "Interlocked_MemoryBarrier")]
        public static extern void MemoryBarrier();
    }
}
