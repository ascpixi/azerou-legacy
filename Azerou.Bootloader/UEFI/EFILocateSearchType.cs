using System;
using System.Collections.Generic;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// Enumeration of EFI Locate Search Types.
    /// </summary>
    internal enum EFILocateSearchType : uint
    {
        /// <summary>
        /// Retrieve all the handles in the handle database.
        /// </summary>
        AllHandles,
        /// <summary>
        /// Retrieve the next handle fron a RegisterProtocolNotify() event.
        /// </summary>
        ByRegisterNotify,
        /// <summary>
        /// Retrieve the set of handles from the handle database that support a
        /// specified protocol.
        /// </summary>
        ByProtocol
    }
}
