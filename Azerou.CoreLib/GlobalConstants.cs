global using static GlobalConstants;

// namespace (global) {

internal static class GlobalConstants
{
    /// <summary>
    /// The size, in bytes, of the native pointer for the current architecture.
    /// </summary>
#if ARCH_AMD64
    public const int NativeSize = 8;
#elif ARCH_IA32
    public const int NativeSize = 4;
#else
#error Unknown architecture.
#endif
}

// }