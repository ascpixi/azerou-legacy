using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// Contains a set of GUID/pointer pairs comprised of the ConfigurationTable field in the EFI System Table.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIConfigurationTable
    {
        /// <summary>
        /// The 128-bit GUID value that uniquely identifies the system configuration table.
        /// </summary>
        public EFIGuid VendorGuid;

        /// <summary>
        /// A pointer to the table associated with VendorGuid.
        /// </summary>
        public void* VendorTable;
    }
}
