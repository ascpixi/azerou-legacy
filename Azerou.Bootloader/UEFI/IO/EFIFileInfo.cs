using Azerou.Bootloader.UEFI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.IO
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIFileInfo
    {
        /// <summary>
        /// The size of the <see cref="EFIFileInfo"/> structure, including the Null-terminated FileName string.
        /// </summary>
        public ulong Size;

        /// <summary>
        /// The size of the file in bytes.
        /// </summary>
        public ulong FileSize;

        /// <summary>
        /// PhysicalSize The amount of physical space the file consumes on the file system volume.
        /// </summary>
        public ulong PhysicalSize;

        /// <summary>
        /// The time the file was created.
        /// </summary>
        public EFITime CreateTime;

        /// <summary>
        /// The time when the file was last accessed.
        /// </summary>
        public EFITime LastAccessTime;

        /// <summary>
        /// The time when the file's contents were last modified.
        /// </summary>
        public EFITime ModificationTime;

        /// <summary>
        /// The attribute bits for the file.
        /// </summary>
        public ulong Attribute;

        /// <summary>
        /// The Null-terminated name of the file.
        /// </summary>
        public fixed char FileName[128];

        /// <summary>
        /// The GUID of this EFI entity.
        /// </summary>
        public static EFIGuid Guid;
    }
}
