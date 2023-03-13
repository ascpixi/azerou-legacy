using Azerou.Debugging.Logging.Transports;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Debugging.Logging
{
    /// <summary>
    /// Represents a kernel logger, that gathers information about
    /// certain system events pertaining to the category of the logger.
    /// </summary>
    public class Log
    {
        /// <summary>
        /// The category of the logger.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// The logging transports that the logger should forward all log entries to.
        /// </summary>
        public List<LogTransport> Transports { get; set; }

        /// <summary>
        /// Initializes a new instance of a logger, and assigns the
        /// category property to the given value, using the
        /// <see cref="MainTransports"/> transport collection.
        /// </summary>
        /// <param name="category">The category (label) of the logs.</param>
        public Log(string category)
        {
            Category = category;
            Transports = MainTransports;
        }

        /// <summary>
        /// Initializes a new instance of a logger, and assigns the
        /// category property to the given value, and instructs the
        /// logger to use the given <see cref="LogTransport"/>s.
        /// </summary>
        /// <param name="category">The category (label) of the logs.</param>
        /// <param name="transports">The logging transport list reference to use.</param>
        public Log(string category, List<LogTransport> transports)
        {
            Category = category;
            Transports = transports;
        }

        /// <summary>
        /// The transports to use for global static loggers.
        /// </summary>
        public static List<LogTransport> MainTransports { get; private set; } = null!;

        /// <summary>
        /// The general kernel logger. Uses the <see cref="MainTransports"/>
        /// transport collection.
        /// </summary>
        public static Log Kernel { get; private set; } = null!;

        /// <summary>
        /// The runtime library logger. Uses the <see cref="MainTransports"/>
        /// transport collection.
        /// </summary>
        public static Log Runtime { get; private set; } = null!;

        /// <summary>
        /// Initializes rich logging support.
        /// </summary>
        public static void Initialize()
        {
            MainTransports = new List<LogTransport>()
            {
                new FramebufferLogTransport()
            };

            Kernel = new Log("kernel");
            Runtime = new Log("clr");
        }
    }
}
