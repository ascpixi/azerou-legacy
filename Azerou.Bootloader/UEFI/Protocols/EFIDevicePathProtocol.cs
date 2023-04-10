using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{
    /// <summary>
    /// This protocol can be used on any device handle to obtain generic path/location information concerning the physical device or logical device.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly struct EFIDevicePathProtocol
    {
        public readonly EFIDevicePathType Type;
        public readonly byte SubType;

        /// <summary>
        /// Specific Device Path data. Type and Sub-Type define type of data.Size of data is included in Length.
        /// </summary>
        public readonly ushort Length;
    }

    internal enum EFIDevicePathType : byte
    {
        Hardware = 0x01,
        ACPI,
        Messaging,
        Media,
        BIOSBootSpecification,
        End = 0x7F
    }
}
