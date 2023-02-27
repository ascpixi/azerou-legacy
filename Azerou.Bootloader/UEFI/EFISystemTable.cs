using Azerou.Bootloader.UEFI.Protocols;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    // https://dox.ipxe.org/structEFI__SYSTEM__TABLE.html
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFISystemTable
    {
        /// <summary>
        /// The table header for the EFI System Table.
        /// </summary>
        public readonly EFITableHeader Header;

        /// <summary>
        /// A pointer to a null terminated string that identifies the vendor that produces the system firmware for the platform.
        /// </summary>
        public readonly char* FirmwareVendor;

        /// <summary>
        /// A firmware vendor specific value that identifies the revision of the system firmware for the platform.
        /// </summary>
        public uint FirmwareRevision;

        /// <summary>
        /// The handle for the active console input device.
        /// </summary>
        public EFIHandle ConsoleInHandle;

        /// <summary>
        /// A pointer to the <see cref="EFISimpleTextInputProtocol"/> interface that is associated with <see cref="ConsoleInHandle"/>.
        /// </summary>
        public EFISimpleTextInputProtocol* ConIn;

        /// <summary>
        /// The handle for the active console output device.
        /// </summary>
        public EFIHandle ConsoleOutHandle;

        /// <summary>
        /// A pointer to the <see cref="EFISimpleTextOutputProtocol"/> interface that is associated with <see cref="ConsoleOutHandle"/>.
        /// </summary>
        public EFISimpleTextOutputProtocol* ConOut;

        /// <summary>
        /// The handle for the active standard error console device.
        /// </summary>
        public EFIHandle StandardErrorHandle;

        /// <summary>
        /// A pointer to the <see cref="EFISimpleTextOutputProtocol"/> interface that is associated with <see cref="StandardErrorHandle"/>.
        /// </summary>
        public EFISimpleTextOutputProtocol* StdErr;

        /// <summary>
        /// A pointer to the EFI Runtime Services Table.
        /// </summary>
        public EFIRuntimeServices* RuntimeServices;

        /// <summary>
        /// A pointer to the EFI Boot Services Table.
        /// </summary>
        public EFIBootServices* BootServices;

        /// <summary>
        /// The number of system configuration tables in the buffer ConfigurationTable.
        /// </summary>
        public nuint NumberOfTableEntries;

        /// <summary>
        /// A pointer to the system configuration tables.
        /// </summary>
        public EFIConfigurationTable* ConfigurationTable;
    }
}
