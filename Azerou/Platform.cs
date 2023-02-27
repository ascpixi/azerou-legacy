using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>
/// Project-dependent platform functions.
/// </summary>
internal static unsafe class Platform
{
    // See memory.asm in Azerou.NativeLib.
    [DllImport("*")] private static extern void memcpy(void* src, void* dst, ulong size);
    [DllImport("*")] private static extern void memset(void* dst, byte c, ulong size);
    [DllImport("*")] private static extern void memzero(void* dst, ulong size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ZeroMemory(void* dst, ulong size) => memzero(dst, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ZeroMemory(IntPtr dst, ulong size) => memzero(dst.pointer, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CopyMemory(void* src, void* dst, ulong size) => memcpy(src, dst, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CopyMemory(IntPtr src, IntPtr dst, ulong size) => memcpy(src.pointer, dst.pointer, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FillMemory(void* dst, byte c, ulong size) => memset(dst, c, size);

    public static void* Allocate(ulong size)
    {
        // TODO: implement
        byte* sa = stackalloc byte[(int)size];
        return sa;
    }

    public static void Free(void* mem)
    {
        // TODO: implement
    }

    /// <summary>
    /// Instructs the system to halt the current processor until a designated thread lock interrupt is fired.
    /// </summary>
    public static void WaitUntilThreadLockInterrupt()
    {
        // TODO: implement
    }

    /// <summary>
    /// Triggers a thread lock change interrupt, so that any calls to the <see cref="WaitUntilThreadLockInterrupt"/>
    /// will be promptly terminated.
    /// </summary>
    public static void TriggerThreadLockInterrupt()
    {
        // TODO: implement
    }
}