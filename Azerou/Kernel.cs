using System;
using System.Runtime;
using System.Runtime.InteropServices;
using Azerou.Common.UEFI;
using Azerou.Memory;

namespace Azerou
{
    /// <summary>
    /// The main Azerou kernel class.
    /// </summary>
    public static class Kernel
    {
        // Called from Azerou.Bootloader.Loader.
        [UnmanagedCallersOnly(EntryPoint = "kernel_main")]
        unsafe static void EntryMain(EFISystemTable* systemTable)
        {
            // Initialize the memory manager, as the runtime initializer will
            // need to allocate some memory.
            MemoryManager.Initialize();

            // Initialize the runtime. This will initialize the following:
            //    - exception handling
            //    - static classes
            RuntimeLibraryManager.Initialize();
        }

        static void Main() { }
    }
}

/// <summary>
/// Information about the executable of the current project.
/// </summary>
public static class ExecutableInformation
{
    public const ulong ImageBase = 0xffffff8000000000;
}