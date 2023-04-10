using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{
    /// <summary>
    /// Abstraction of a very simple input device like a keyboard or serial terminal.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFISimpleTextInputProtocol
    {
        delegate* unmanaged[Stdcall]<EFISimpleTextInputProtocol*, bool, EFIStatus> _Reset;
        delegate* unmanaged[Stdcall]<EFISimpleTextInputProtocol*, EFIInputKey*, EFIStatus> _ReadKeyStroke;

        /// <summary>
        /// Event to use with WaitForEvent() to wait for a key to be available.
        /// </summary>
        public EFIEvent WaitForKey;

        /// <summary>
        /// Reset the input device and optionally run diagnostics.
        /// </summary>
        /// <param name="extendedVerification">Driver may perform diagnostics on reset.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the device was reset; <see cref="EFIStatus.DeviceError"/> if the device is not functioning properly and could not be reset.</returns>
        public EFIStatus Reset(bool extendedVerification)
        {
            fixed (EFISimpleTextInputProtocol* self = &this)
                return _Reset(self, extendedVerification);
        }

        /// <summary>
        /// Reads the next keystroke from the input device.
        /// </summary>
        /// <param name="key">A pointer to a buffer that is filled in with the keystroke information for the key that was pressed.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the keystroke information was returned, <see cref="EFIStatus.NotReady"/> if there was no keystroke data available, and <see cref="EFIStatus.DeviceError"/> if the keystroke information was not returned due to hardware errors.</returns>
        public EFIStatus ReadKeyStroke(out EFIInputKey key)
        {
            fixed (EFISimpleTextInputProtocol* self = &this)
            fixed (EFIInputKey* keyPtr = &key)
                return _ReadKeyStroke(self, keyPtr);
        }
    }
}
