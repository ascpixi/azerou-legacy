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

        // Line control register
        // https://en.wikibooks.org/wiki/Serial_Programming/8250_UART_Programming#Line_Control_Register
        const byte LCRDataSize5 = (5) - 5;
        const byte LCRDataSize6 = (6) - 5;
        const byte LCRDataSize7 = (7) - 5;
        const byte LCRDataSize8 = (8) - 5;
        const byte LCRStopBits1 = (0 << 2);
        const byte LCRStopBits2 = (1 << 2);
        const byte LCRParityNone  = (0b000 << 3);
        const byte LCRParityOdd   = (0b001 << 3);
        const byte LCRParityEven  = (0b011 << 3);
        const byte LCRParityMark  = (0b101 << 3);
        const byte LCRParitySpace = (0b111 << 3);
        const byte LCRSetBreakEnable = (1 << 6);
        const byte LCRDivisorLatchAccessBit = (1 << 7);

        // FIFO control register
        // https://en.wikibooks.org/wiki/Serial_Programming/8250_UART_Programming#FIFO_Control_Register
        const byte FCREnableFIFOs = (1 << 0);
        const byte FCRClearReceiveFIFO = (1 << 1);
        const byte FCRClearTransmitFIFO = (1 << 2);
        const byte FCRClearFIFOs = FCRClearReceiveFIFO | FCRClearTransmitFIFO;
        const byte FCRDMAModeSelect = (1 << 3);
        const byte FCREnable64BitFIFO = (1 << 5);
        const byte FCRInterruptTriggerLevel1B = (0b00 << 6);
        const byte FCRInterruptTriggerLevel4B = (0b01 << 6);
        const byte FCRInterruptTriggerLevel8B = (0b10 << 6);
        const byte FCRInterruptTriggerLevel14B = (0b11 << 6);

        // Modem control register
        // https://en.wikibooks.org/wiki/Serial_Programming/8250_UART_Programming#Modem_Control_Register
        const byte MCRDataTerminalReady = (1 << 0);
        const byte MCRRequestToSend = (1 << 1);
        const byte MCRAuxOutput1 = (1 << 2);
        const byte MCRAuxOutput2 = (1 << 3);
        const byte MCRLoopbackMode = (1 << 4);
        const byte MCRAutoflowControlEnabled = (1 << 5);

        /// <summary>
        /// Initializes the given serial port.
        /// </summary>
        /// <param name="port">The I/O address of the port.</param>
        /// <returns><see langword="true"/> if the operation succeded, <see langword="false"/> otherwise.</returns>
        public static bool InitializeSerial(ushort port)
        {
            ushort data = (ushort)(port + 0);

            ushort interruptEnable = (ushort)(port + 1);
            ushort fifoControl = (ushort)(port + 2);
            ushort lineControlReg = (ushort)(port + 3);
            ushort modemControlReg = (ushort)(port + 4);

            outb(interruptEnable, 0x00);                    // Disable all interrupts
            outb(lineControlReg, LCRDivisorLatchAccessBit); // Enable DLAB (set baud rate divisor)
            outb((ushort)(port + 0), 0x03);    // Set divisor to 3 (lo byte) 38400 baud
            outb((ushort)(port + 1), 0x00);    //                  (hi byte)

            outb(lineControlReg, LCRDataSize8 | LCRParityNone | LCRStopBits1);
            outb(fifoControl, FCREnableFIFOs | FCRClearFIFOs | FCRInterruptTriggerLevel14B);
            outb(modemControlReg, MCRDataTerminalReady | MCRRequestToSend | MCRAuxOutput2);

            // Set in loopback mode, test the serial chip
            outb(modemControlReg, MCRLoopbackMode | MCRAuxOutput2 | MCRAuxOutput1 | MCRRequestToSend);
            outb(data, 0xAE); // Send byte 0xAE and check if serial returns same byte

            // Check if serial is faulty (i.e: not same byte as sent)
            if (inb(data) != 0xAE) {
                return false;
            }

            // If serial is not faulty set it in normal operation mode
            // (not-loopback with IRQs enabled and OUT#1 and OUT#2 bits enabled)
            outb(modemControlReg, MCRAuxOutput2 | MCRAuxOutput1 | MCRRequestToSend | MCRDataTerminalReady);
            return true;
        }
    }
}
