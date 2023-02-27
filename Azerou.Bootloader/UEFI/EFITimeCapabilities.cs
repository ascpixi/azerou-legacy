using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// This provides the capabilities of the real time clock device as exposed through the EFI interfaces.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct EFITimeCapabilities
    {
        /// <summary>
        /// Provides the reporting resolution of the real-time clock device in counts per second.
        /// </summary>
        public uint Resolution;

        /// <summary>
        /// Provides the timekeeping accuracy of the real-time clock in an error rate of 1E-6 parts per million.
        /// </summary>
        public uint Accuracy;

        /// <summary>
        /// Indicates that a time set operation clears the device's time below the Resolution reporting level.
        /// </summary>
        public bool SetsToZero;
    }
}
