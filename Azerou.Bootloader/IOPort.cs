using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Manages I/O ports.
    /// </summary>
    internal static class IOPort
    {
        [DllImport("*")] static extern void outb(ushort port, byte value);
        [DllImport("*")] static extern void outw(ushort port, ushort value);
        [DllImport("*")] static extern byte inb(ushort port);
        [DllImport("*")] static extern ushort inw(ushort port);

        /// <summary>
        /// Writes a byte to the specified I/O port.
        /// </summary>
        /// <param name="port">The target port.</param>
        /// <param name="value">The 8-bit value to write to the port.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write8(ushort port, byte value) => outb(port, value);

        /// <summary>
        /// Writes a word to the specified I/O port.
        /// </summary>
        /// <param name="port">The target port.</param>
        /// <param name="value">The 16-bit value to write to the port.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write16(ushort port, ushort value) => outw(port, value);

        /// <summary>
        /// Reads a byte from the specified I/O port.
        /// </summary>
        /// <param name="port">The target port.</param>
        /// <returns>The read 8-bit value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte Read8(ushort port) => inb(port);

        /// <summary>
        /// Reads a word from the specified I/O port.
        /// </summary>
        /// <param name="port">The read 16-bit value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort Read16(ushort port) => inw(port);
    }
}
