using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// EFI Capsule Header.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct EFICapsuleHeader
    {
        /// <summary>
        /// A GUID that defines the contents of a capsule.
        /// </summary>
        public EFIGuid CapsuleGuid;

        /// <summary>
        /// The size of the capsule header.
        /// </summary>
        public uint HeaderSize;

        /// <summary>
        /// Bit-mapped list describing the capsule attributes.
        /// </summary>
        public uint Flags;

        /// <summary>
        /// Size in bytes of the capsule.
        /// </summary>
        public uint CapsuleImageSize;
    }
}
