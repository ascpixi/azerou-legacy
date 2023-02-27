using Azerou.Bootloader.UEFI.IO;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{

    [StructLayout(LayoutKind.Sequential)]
    internal readonly unsafe struct EFISimpleFileSystemProtocol
    {
        /// <summary>
        /// The version of the EFI_SIMPLE_FILE_SYSTEM_PROTOCOL.
        /// </summary>
        public readonly ulong Revision;

        readonly delegate* unmanaged[Stdcall]<EFISimpleFileSystemProtocol*, EFIFileProtocol**, EFIStatus> _OpenVolume;

        /// <summary>
        /// The GUID of this protocol.
        /// </summary>
        internal static EFIGuid Guid;

        /// <summary>
        /// Open the root directory on a volume.
        /// </summary>
        /// <param name="root">A pointer to the location to return the opened file handle for the root directory.</param>
        /// <returns></returns>
        // TODO: https://dox.ipxe.org/SimpleFileSystem_8h.html#ad406a52d25917a9cb2c800f3bf864ec3 all of that lol
        public unsafe EFIStatus OpenVolume(out EFIFileProtocol* root)
        {
            fixed (EFISimpleFileSystemProtocol* self = &this)
            fixed (EFIFileProtocol** rootPtr = &root)
                return _OpenVolume(self, rootPtr);
        }
    }
}
