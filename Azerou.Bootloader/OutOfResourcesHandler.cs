using System;
using System.Collections.Generic;
using Azerou.Bootloader.UEFI.Protocols;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Handles errors in cases of OOM.
    /// </summary>
    internal unsafe class OutOfResourcesHandler
    {
        static string? preallocatedOOMErrorMessage;
        static char* preallocatedOOMErrorMessagePtr;

        /// <summary>
        /// Pre-allocates all resources needed to handle OOM errors.
        /// </summary>
        public static void Initialize()
        {
            preallocatedOOMErrorMessage = "The system is out of memory. (EFI_OUT_OF_RESOURCES)";
            fixed (char* p = preallocatedOOMErrorMessage)
                preallocatedOOMErrorMessagePtr = p;
        }

        /// <summary>
        /// Frees all memory allocated by the handler.
        /// </summary>
        public new static void Dispose()
        {
            preallocatedOOMErrorMessage?.Dispose();
            preallocatedOOMErrorMessagePtr = null;
        }

        /// <summary>
        /// Logs an out-of-memory message to the UEFI standard output device.
        /// </summary>
        public static void LogOOM()
        {
            Loader.EFISystemTable->ConOut->SetAttribute(0u | (0x4u << 4)); // black on red

            if (preallocatedOOMErrorMessagePtr != null) {
                // In the case of an OOM, trying to allocate any kind of memory is too dangerous.
                // This method would normally be called in an extremely unstable environment, meaning we need
                // to precalculate as much as we can.
                Loader.EFISystemTable->ConOut->OutputString(preallocatedOOMErrorMessagePtr);
            } else {
                // This is a last resort. This path shouldn't really be taken.
                ulong buf = 0x0020666F2074754F; // "Out of \0"
                Loader.EFISystemTable->ConOut->OutputString((char*)&buf);
                buf = 0x002E79726F6D656D; // "memory.\0"
                Loader.EFISystemTable->ConOut->OutputString((char*)&buf);
            }

            // Halt using EFI.
            while(true) {
                Loader.EFISystemTable->BootServices->Stall(0xFFFFFFFFu);
            }
        }
    }
}
