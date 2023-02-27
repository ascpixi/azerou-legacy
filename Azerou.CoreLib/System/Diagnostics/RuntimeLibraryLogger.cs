using System;
using System.Collections.Generic;

namespace System.Diagnostics
{
    /// <summary>
    /// Represents a logger that can recieve debug messages from
    /// classes in the <see cref="System"/> namespace.
    /// </summary>
    // Not an interface, since a system logger can be used before CID (Cached Interface Dispatch)
    // is initialized (or even implemented).
    public abstract class RuntimeLibraryLogger
    {
        /// <summary>
        /// Logs a debug message. This method will be called for core library
        /// debugging purposes.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public abstract void LogDebug(string message);

        /// <summary>
        /// Logs an info message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public abstract void LogInfo(string message);

        /// <summary>
        /// Logs a warning message. This method will be called whenever the core
        /// library detects that the state of the kernel might be incorrect, but
        /// is able to continue.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public abstract void LogWarning(string message);

        /// <summary>
        /// Logs an error message. This method will be called whenever the core
        /// library encounters a state in which it cannot continue executing the current
        /// method. After logging a message, the core library is still able to perform clean-up tasks.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public abstract void LogError(string message);
    }
}
