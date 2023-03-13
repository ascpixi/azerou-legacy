using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Debugging.Logging
{
    /// <summary>
    /// Determines the log severity level of a given log entry or message.
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// Describes a log entry/message that contains information
        /// that is useful for kernel developers for debugging.
        /// </summary>
        Debug,

        /// <summary>
        /// Describes information about system events.
        /// </summary>
        Info,

        /// <summary>
        /// Describes a warning about a potential problem.
        /// </summary>
        Warning,

        /// <summary>
        /// Describes a system error that the kernel can recover from.
        /// </summary>
        Error,

        /// <summary>
        /// Describes an unrecoverable system error.
        /// </summary>
        Panic
    }
}
