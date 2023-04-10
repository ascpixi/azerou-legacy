using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azerou.Bootloader.UEFI;
using Azerou.Bootloader.UEFI.Protocols;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Helps with debugging the Azerou bootloader.
    /// </summary>
    internal unsafe static class Debug
    {
        // The color of the caller return address
        const EFIConsoleColor CALLER_FG_COLOR = EFIConsoleColor.White;
        const EFIConsoleColor CALLER_BG_COLOR = EFIConsoleColor.Black;

        // The background color of normal log text
        const EFIConsoleColor TEXT_BG_COLOR = EFIConsoleColor.Black;

        static EFISimpleTextOutputProtocol* stdout;
        static EFISimpleTextOutputProtocol* stderr;

        static delegate* managed<string, void> vmSink;
        static delegate* managed<char, void> vmSinkSingle;

        /// <summary>
        /// Whether to forward messages to the VM debug sink.
        /// </summary>
        public static bool UseVMSink { get; set; }

        /// <summary>
        /// Whether to forward messages to the EFI debug sink.
        /// </summary>
        public static bool UseEFISink { get; set; }

        /// <summary>
        /// Initializes debug output support.
        /// </summary>
        /// <param name="systemTable">The EFI system table provided by the firmware.</param>
        /// <param name="hypervisor">The ID of the underlying hypervisor to send debug messages to.</param>
        public static void Initialize(EFISystemTable* systemTable, HypervisorID hypervisor = HypervisorID.UnknownOrNone)
        {
            stdout = systemTable->ConOut;
            stderr = systemTable->StdErr;
            UseEFISink = true;

            if(hypervisor != HypervisorID.UnknownOrNone) {
                switch (hypervisor) {
                    case HypervisorID.VirtualBox:
                    case HypervisorID.KVM:
                    case HypervisorID.QEMU:
                    case HypervisorID.VMWare:
                        vmSink = &COM1Sink;
                        vmSinkSingle = &COM1SinkSingle;
                        UseVMSink = true;
                        Log("Hypervisor debugging is enabled on COM1.");
                        break;
                    case HypervisorID.Bochs:
                        vmSink = &BochsSink;
                        vmSinkSingle = &BochsSinkSingle;
                        UseVMSink = true;
                        Log("Hypervisor debugging is enabled through Bochs I/O port 0xE9.");
                        break;
                }
            }
        }

        static unsafe void NewLine()
        {
            ulong nl = 0xA000D; // \r\n\0\0
            stdout->OutputString((char*)&nl);
        }

        private static void PrintEFILogPrefix(string prefix, ulong caller, EFIConsoleColor bg)
        {
            stdout->SetAttribute(EFIConsoleColor.White, bg);
            stdout->OutputString(prefix);
            stdout->SetAttribute(CALLER_FG_COLOR, CALLER_BG_COLOR);
            stdout->OutputString("0x");
            stdout->OutputString(caller.ToHexString());
            stdout->SetAttribute(EFIConsoleColor.White, bg);
            stdout->OutputString(" ");

            stdout->SetAttribute(EFIConsoleColor.LightGray, TEXT_BG_COLOR);
            stdout->SetCursorPosition((nuint)stdout->Mode->CursorColumn, (nuint)stdout->Mode->CursorRow + 1);
        }

        private static void WriteToSinks(string text)
        {
            if(UseEFISink) {
                stdout->OutputString(text);
            }

            if (UseVMSink) {
                vmSink(text);
            }
        }

        private static void WriteToSinks(char text)
        {
            if(UseEFISink) {
                uint strRaw = 0;
                char* str = (char*)&strRaw;
                str[0] = text;
                stdout->OutputString(str);
            }

            if(UseVMSink) {
                vmSinkSingle(text);
            }
        }

        private static void PrintFormatted(string format, object[] args)
        {
            int argIdx = 0;
            for (int i = 0; i < format.Length; i++) {
                if (format[i] == '%') {
                    i++;
                    if (i < format.Length) {
                        switch (format[i]) {
                            case '%':
                                // literal %
                                WriteToSinks('%');
                                break;
                            case 'x':
                                // hexadecimal output; input is a number
                                // unfortunately, we have to do this, as the runtime has not
                                // yet been initialized and interface dispatch is not supported
                                string? allocated = null;

                                if (args[argIdx] is sbyte i8)
                                    WriteToSinks(allocated = i8.ToHexString());
                                else if (args[argIdx] is byte u8)
                                    WriteToSinks(allocated = u8.ToHexString());
                                else if (args[argIdx] is short i16)
                                    WriteToSinks(allocated = i16.ToHexString());
                                else if (args[argIdx] is ushort u16)
                                    WriteToSinks(allocated = u16.ToHexString());
                                else if (args[argIdx] is int i32)
                                    WriteToSinks(allocated = i32.ToHexString());
                                else if (args[argIdx] is uint u32)
                                    WriteToSinks(allocated = u32.ToHexString());
                                else if (args[argIdx] is long i64)
                                    WriteToSinks(allocated = i64.ToHexString());
                                else if (args[argIdx] is ulong u64)
                                    WriteToSinks(allocated = u64.ToHexString());
                                else if (args[argIdx] is nuint uNative)
                                    WriteToSinks(allocated = ((ulong)uNative).ToHexString());
                                else if (args[argIdx] is nint iNative)
                                    WriteToSinks(allocated = ((long)iNative).ToHexString());

                                allocated?.Dispose();
                                break;
                            case 's':
                                string str = args[argIdx].ToString();
                                WriteToSinks(str);
                                str.Dispose();
                                break;
                            default:
                                WriteToSinks(format[i]);
                                break;
                        }
                        argIdx++;
                    }
                } else {
                    // TODO: This can be optimized using a buffer
                    WriteToSinks(format[i]);
                }
            }
        }

        /// <summary>
        /// Logs the given information message to all debug sinks.
        /// </summary>
        /// <param name="message">The message to log.</param>
        [MethodImpl(MethodImplOptions.NoInlining)] // do not inline this, as we get the return IP
        public static void Log(string message)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | INFO   ", caller, EFIConsoleColor.Cyan);
                stdout->OutputString(message);
                NewLine();
            }

            if (UseVMSink) {
                vmSink("info  >  ");
                vmSink(message);
                vmSink("\r\n");
            }
        }

        /// <summary>
        /// Logs the given formatted message to all debug sinks.
        /// </summary>
        /// <param name="format">The formatted string.</param>
        /// <param name="args">The objects to use as the data.</param>
        [MethodImpl(MethodImplOptions.NoInlining)] // do not inline this, as we get the return IP
        public static void Log(string format, params object[] args)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | INFO   ", caller, EFIConsoleColor.Cyan);
            }

            if (UseVMSink) vmSink("info  >  ");

            PrintFormatted(format, args);

            for (int i = 0; i < args.Length; i++) {
                args[i].Dispose();
            }
            args.Dispose();

            if (UseEFISink) NewLine();
            if (UseVMSink) vmSink("\r\n");
        }

        /// <summary>
        /// Logs the given warning message to all debug sinks.
        /// </summary>
        /// <param name="message">The message to log.</param>
        [MethodImpl(MethodImplOptions.NoInlining)] // do not inline this, as we get the return IP
        public static void LogWarning(string message)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | WARN   ", caller, EFIConsoleColor.DarkYellow);
                stdout->OutputString(message);
                NewLine();
            }

            if (UseVMSink) {
                vmSink("warn  >  ");
                vmSink(message);
                vmSink("\r\n");
            }
        }

        /// <summary>
        /// Logs the given formatted warning message to all debug sinks.
        /// </summary>
        /// <param name="format">The formatted string.</param>
        /// <param name="args">The objects to use as the data.</param>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LogWarning(string format, params object[] args)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | WARN   ", caller, EFIConsoleColor.DarkYellow);
            }

            if (UseVMSink) vmSink("warn  >  ");

            PrintFormatted(format, args);

            for (int i = 0; i < args.Length; i++) {
                args[i].Dispose();
            }
            args.Dispose();

            if (UseEFISink) NewLine();
            if (UseVMSink) vmSink("\r\n");
        }

        /// <summary>
        /// Logs the given error message to all debug sinks.
        /// </summary>
        /// <param name="message">The message to log.</param>
        [MethodImpl(MethodImplOptions.NoInlining)] // do not inline this, as we get the return IP
        public static void LogError(string message)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | ERROR  ", caller, EFIConsoleColor.Red);
                stdout->OutputString(message);
                NewLine();
            }

            if (UseVMSink) {
                vmSink("error >  ");
                vmSink(message);
                vmSink("\r\n");
            }
        }

        /// <summary>
        /// Logs the given formatted error message to all debug sinks.
        /// </summary>
        /// <param name="format">The formatted string.</param>
        /// <param name="args">The objects to use as the data.</param>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LogError(string format, params object[] args)
        {
            ulong anchor;

            if (UseEFISink) {
                ulong caller = *(ulong*)(((byte*)&anchor) + 16);
                PrintEFILogPrefix(" | ERROR  ", caller, EFIConsoleColor.Red);
            }

            if (UseVMSink) vmSink("error >  ");

            PrintFormatted(format, args);

            for (int i = 0; i < args.Length; i++) {
                args[i].Dispose();
            }
            args.Dispose();

            if (UseEFISink) NewLine();
            if (UseVMSink) vmSink("\r\n");
        }

        #region Method Group: Hypervisor Communication
        // Used for most virtualizers
        static void COM1Sink(string message)
        {
            for (int i = 0; i < message.Length; i++) {
                IOPort.Write8(0x3F8, (byte)message[i]);
            }
        }

        static void COM1SinkSingle(char c) => IOPort.Write8(0x3F8, (byte)c);

        static void BochsSink(string message)
        {
            for (int i = 0; i < message.Length; i++) {
                IOPort.Write8(0xE9, (byte)message[i]);
            }
        }

        static void BochsSinkSingle(char c) => IOPort.Write8(0xE9, (byte)c);
        #endregion
    }
}
