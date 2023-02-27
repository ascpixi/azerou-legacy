using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    // https://dox.ipxe.org/structEFI__OPEN__PROTOCOL__INFORMATION__ENTRY.html
    [StructLayout(LayoutKind.Sequential)]
    internal struct EFIOpenProtocolInformationEntry
    {
        public EFIHandle AgentHandle;
        public EFIHandle ControllerHandle;
        public uint Attributes;
        public uint OpenCount;
    }
}
