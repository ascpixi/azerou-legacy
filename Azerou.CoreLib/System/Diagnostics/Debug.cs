using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Diagnostics
{
    /// <summary>
    /// Represents a delegate that can handle a fatal core library error.
    /// </summary>
    /// <param name="message">A string that describes the error.</param>
    public delegate void CoreLibraryPanicHandler(string message);

    /// <summary>
    /// Used to debug the core library.
    /// </summary>
    public static class Debug
    {
        /// <summary>
        /// The <see cref="RuntimeLibraryLogger"/> instance to use when logging the
        /// actions performed by the core library. If <see langword="null"/>, no
        /// logging will be performed.
        /// </summary>
        public static RuntimeLibraryLogger? Logger { get; set; }

        /// <summary>
        /// The <see cref="CoreLibraryPanicHandler"/> instance to call when
        /// an unrecoverable error occurs in the core library. If <see langword="null"/>,
        /// the message will simply be logged and the system will be halted.
        /// </summary>
        public static CoreLibraryPanicHandler? PanicHandler { get; set; }

        internal static void Panic(string message)
        {
            if(PanicHandler != null) {
                PanicHandler(message);
            } else {
                LogError("FATAL: " + message);
            }

            // after a core library panic, the system is forced to halt
            while (true) { }
        }


        [Conditional("DEBUG")]
        internal static void Assert(bool condition, [CallerArgumentExpression(nameof(condition))] string failMessage = null!)
        {
            if(!condition) {
                Panic("Assertion failed: " + failMessage);
            }
        }

        internal static void LogDebug(string message) => Logger?.LogDebug(message);

        internal static void LogInfo(string message) => Logger?.LogInfo(message);

        internal static void LogWarning(string message) => Logger?.LogWarning(message);
        
        internal static void LogError(string message) => Logger?.LogError(message);
    }
}
