using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    // https://dox.ipxe.org/structEFI__TABLE__HEADER.html
    [StructLayout(LayoutKind.Sequential)]
    internal struct EFITableHeader
    {
        /// <summary>
        /// A 64-bit signature that identifies the type of table that follows.
        /// </summary>
        public readonly ulong Signature;

        /// <summary>
        /// The revision of the EFI Specification to which this table conforms.
        /// </summary>
        public readonly uint Revision;

        /// <summary>
        /// The size, in bytes, of the entire table including the <see cref="EFITableHeader"/>.
        /// </summary>
        public readonly uint HeaderSize;

        /// <summary>
        /// The 32-bit CRC for the entire table.
        /// </summary>
        public readonly uint Crc32;

        /// <summary>
        /// Reserved field that must be set to 0.
        /// </summary>
        public readonly uint Reserved;
    }
}
