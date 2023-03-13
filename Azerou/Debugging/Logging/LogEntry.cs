using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Debugging.Logging
{
    /// <summary>
    /// Represents a single logger entry.
    /// </summary>
    public readonly struct LogEntry
    {
        /// <summary>
        /// The logger that generated this entry.
        /// </summary>
        public readonly Log Source;

        /// <summary>
        /// The content of the log entry.
        /// </summary>
        public readonly string Message;

        /// <summary>
        /// The severity level of the log entry.
        /// </summary>
        public readonly LogLevel Level;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogEntry"/> 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="level"></param>
        /// <param name="message"></param>
        public LogEntry(Log logger, LogLevel level, string message)
        {
            Source = logger;
            Message = message;
            Level = level;
        }
    }
}
