using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.Protocols
{
    /// <summary>
    /// The SIMPLE_TEXT_OUTPUT protocol is used to control text-based output devices.
    /// It is the minimum required protocol for any handle supplied as the ConsoleOut or StandardError device.
    /// In addition, the minimum supported text mode of such devices is at least 80 x 25 characters.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFISimpleTextOutputProtocol
    {
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, bool, EFIStatus> _Reset;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, char*, EFIStatus> _OutputString;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, char*, EFIStatus> _TestString;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, nuint, nuint*, nuint*, EFIStatus> _QueryMode;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, nuint, EFIStatus> _SetMode;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, nuint, EFIStatus> _SetAttribute;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, EFIStatus> _ClearScreen;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, nuint, nuint, EFIStatus> _SetCursorPosition;
        delegate* unmanaged[Stdcall]<EFISimpleTextOutputProtocol*, bool, EFIStatus> _EnableCursor;

        /// <summary>
        /// Pointer to SIMPLE_TEXT_OUTPUT_MODE data.
        /// </summary>
        public EFISimpleTextOutputMode* Mode;

        /// <summary>
        /// Reset the text output device hardware and optionally run diagnostics.
        /// </summary>
        /// <param name="extendedVerification">Driver may perform more exhaustive verification operation of the device during reset.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the text output device was reset, <see cref="EFIStatus.DeviceError"/> if the text output device is not functioning correctly and could not be reset.</returns>
        public EFIStatus Reset(bool extendedVerification)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _Reset(self, extendedVerification);
        }

        /// <summary>
        /// Write a string to the output device.
        /// </summary>
        /// <param name="str">The NULL-terminated string to be displayed on the output device(s). All output devices must also support the Unicode drawing character codes defined in this file.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the string was output to the device, <see cref="EFIStatus.DeviceError"/> if the device reported an error while attempting to output the text, <see cref="EFIStatus.Unsupported"/> if the output device's mode is not currently in a defined text mode.</returns>
        public unsafe EFIStatus OutputString(char* str)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _OutputString(self, str);
        }

        /// <inheritdoc cref="OutputString(char*)"/>
        public EFIStatus OutputString(string str)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
            fixed (char* cStr = str)
                return _OutputString(self, cStr);
        }

        /// <summary>
        /// Verifies that all characters in a string can be output to the target device.
        /// </summary>
        /// <param name="str">The NULL-terminated string to be examined for the output device(s).</param>
        /// <returns><see cref="EFIStatus.Success"/> if the device(s) are capable of rendering the output string, <see cref="EFIStatus.Unsupported"/> if some of the characters in the string cannot be rendered by one or more of the output devices mapped by the EFI handle.</returns>
        public EFIStatus TestString(char* str)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _TestString(self, str);
        }

        /// <inheritdoc cref="TestString(char*)"/>
        public EFIStatus TestString(string str)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
            fixed (char* cStr = str)
                return _TestString(self, cStr);
        }

        /// <summary>
        /// Returns information for an available text mode that the output device(s) supports.
        /// </summary>
        /// <param name="mode">The mode number to return information on.</param>
        /// <param name="columns">Returns the geometry of the text output device for the requested ModeNumber.</param>
        /// <param name="rows">Returns the geometry of the text output device for the requested ModeNumber.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the requested mode information was returned, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, and <see cref="EFIStatus.Unsupported"/> if the mode number was not valid.</returns>
        public unsafe EFIStatus QueryMode(nuint mode, out nuint columns, out nuint rows)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
            fixed (nuint* pColumns = &columns)
            fixed (nuint* pRows = &rows)
                return _QueryMode(self, mode, pColumns, pRows);
        }

        /// <summary>
        /// Sets the output device(s) to a specified mode.
        /// </summary>
        /// <param name="modeNumber">The mode number to set.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the requested text mode was set, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, and <see cref="EFIStatus.Unsupported"/> if the mode number was not valid.</returns>
        public unsafe EFIStatus SetMode(nuint modeNumber)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _SetMode(self, modeNumber);
        }

        /// <summary>
        /// Sets the background and foreground colors for the OutputString() and ClearScreen() functions.
        /// </summary>
        /// <param name="attribute">The attribute to set. Bits 0..3 are the foreground color, and bits 4..6 are the background color. All other bits are undefined and must be zero.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the attribute was set, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, and <see cref="EFIStatus.Unsupported"/> if the attribute requested is not defined.</returns>
        public unsafe EFIStatus SetAttribute(nuint attribute)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _SetAttribute(self, attribute);
        }

        /// <inheritdoc cref="SetAttribute(nuint)"/>
        /// <param name="fg">Any valid <see cref="EFIConsoleColor"/> value.</param>
        /// <param name="bg">Any of the following values: EFI_BLACK, EFI_BLUE, EFI_GREEN, EFI_CYAN, EFI_RED, EFI_MAGENTA, EFI_BROWN, EFI_LIGHTGRAY.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public EFIStatus SetAttribute(EFIConsoleColor fg, EFIConsoleColor bg)
            => SetAttribute((nuint)((byte)fg | (byte)bg << 4));

        /// <summary>
        /// Clears the output device(s) display to the currently selected background color.
        /// </summary>
        /// <returns><see cref="EFIStatus.Success"/> if the operation completed successfully, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, and <see cref="EFIStatus.Unsupported"/> if the output device is not in a valid text mode.</returns>
        public unsafe EFIStatus ClearScreen()
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _ClearScreen(self);
        }

        /// <summary>
        /// Sets the current coordinates of the cursor position.
        /// </summary>
        /// <param name="column">The position to set the cursor to. Must be greater than or equal to zero and less than the number of columns and rows by QueryMode()</param>
        /// <param name="row">The position to set the cursor to. Must be greater than or equal to zero and less than the number of columns and rows by QueryMode()</param>
        /// <returns><see cref="EFIStatus.Success"/> if the operation completed successfully, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, and <see cref="EFIStatus.Unsupported"/> if the output device is not in a valid text mode, or the cursor position is invalid for the current mode.</returns>
        public unsafe EFIStatus SetCursorPosition(nuint column, nuint row)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _SetCursorPosition(self, column, row);
        }

        /// <summary>
        /// Makes the cursor visible or invisible.
        /// </summary>
        /// <param name="visible">If TRUE, the cursor is set to be visible. If FALSE, the cursor is set to be invisible.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the operation completed successfully, <see cref="EFIStatus.DeviceError"/> if the device had an error and could not complete the request, or the device does not support changing the cursor mode, and <see cref="EFIStatus.Unsupported"/> if the output device is not in a valid text mode.</returns>
        public unsafe EFIStatus EnableCursor(bool visible)
        {
            fixed (EFISimpleTextOutputProtocol* self = &this)
                return _EnableCursor(self, visible);
        }
    }

    // https://dox.ipxe.org/structEFI__SIMPLE__TEXT__OUTPUT__MODE.html
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe readonly struct EFISimpleTextOutputMode
    {
        /// <summary>
        /// The number of modes supported by QueryMode() and SetMode().
        /// </summary>
        public readonly int MaxMode;

        /// <summary>
        /// The text mode of the output device(s)
        /// </summary>
        public readonly int Mode;

        /// <summary>
        /// The current character output attribute.
        /// </summary>
        public readonly int Attribute;

        /// <summary>
        /// The cursor's column.
        /// </summary>
        public readonly int CursorColumn;

        /// <summary>
        /// The cursor's row.
        /// </summary>
        public readonly int CursorRow;

        /// <summary>
        /// The cursor is currently visible or not.
        /// </summary>
        public readonly bool CursorVisible;
    }
}
