using System;
using System.Collections.Generic;

namespace Azerou.Common.PE
{
    [Flags]
    internal enum PEDllCharacteristics
    {
        /// <summary>
        /// Image can handle a high entropy 64-bit virtual address space.
        /// </summary>
        HighEntropyVA = 0x0020,

        /// <summary>
        /// DLL can be relocated at load time.
        /// </summary>
        DynamicBase = 0x0040,

        /// <summary>
        /// Code Integrity checks are enforced.
        /// </summary>
        ForceIntegrity = 0x0080,

        /// <summary>
        /// Image is NX compatible.
        /// </summary>
        NXCompatible = 0x0100,

        /// <summary>
        /// Isolation aware, but do not isolate the image.
        /// </summary>
        NoIsolation = 0x0200,

        /// <summary>
        /// Does not use structured exception (SE) handling. No SE handler may be called in this image.
        /// </summary>
        NoSEH = 0x0400,

        /// <summary>
        /// Do not bind the image.
        /// </summary>
        NoBind = 0x0800,

        /// <summary>
        /// Image must execute in an AppContainer.
        /// </summary>
        AppContainer = 0x1000,

        /// <summary>
        /// A WDM driver.
        /// </summary>
        WDMDriver = 0x2000,

        /// <summary>
        /// Image supports Control Flow Guard.
        /// </summary>
        ControlFlowGuard = 0x4000,

        /// <summary>
        /// Terminal Server aware.
        /// </summary>
        TerminalServerAware = 0x8000
    }
}
