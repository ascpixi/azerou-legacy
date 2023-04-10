using Azerou.Bootloader;
using Azerou.Bootloader.UEFI;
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
    [DllImport("*")] private static extern bool memcmp(void* ptr1, void* ptr2, ulong num);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ZeroMemory(void* dst, ulong size) => memzero(dst, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ZeroMemory(IntPtr dst, ulong size) => memzero(dst.pointer, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FillMemory(void* dst, byte c, ulong size) => memset(dst, c, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CopyMemory(void* src, void* dst, ulong size) => memcpy(src, dst, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CopyMemory(IntPtr src, IntPtr dst, ulong size) => memcpy(src.pointer, dst.pointer, size);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool CompareMemory(void* region1, void* region2, ulong size) => memcmp(region1, region2, size);

    public static void* Allocate(ulong size)
    {
        EFIStatus status;
        void* addr = null;

        status = Loader.EFISystemTable->BootServices->AllocatePool(
            EFIMemoryType.EfiLoaderData,
            (nuint)size, ref addr
        );

        if(status != EFIStatus.Success) {
            switch (status) {
                case EFIStatus.OutOfResources:
                    OutOfResourcesHandler.LogOOM();
                    return null;
                case EFIStatus.InvalidParameter:
                    Debug.LogError("Couldn't allocate %s bytes to the buffer @ 0x%x. Returning NULL.", size, (ulong)&addr);
                    return null;
                default:
                    Debug.LogError("An unknown EFI error of 0x%x has been encountered while allocating %s bytes. Returning NULL.", (ulong)status, size);
                    return null;
            }
        }

        return addr;
    }

    public static void Free(void* mem)
    {
        EFIStatus status;
        status = Loader.EFISystemTable->BootServices->FreePool(mem);

        if(status != EFIStatus.Success) {
            if(status == EFIStatus.InvalidParameter) {
                Debug.LogError("An invalid memory address has been attempted to be deallocated: 0x%x", (ulong)mem);
            } else {
                Debug.LogError("An unknown EFI error of 0x%x has been encountered while deallocating address 0x%x.", (ulong)status, (ulong)mem);
            }
        }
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