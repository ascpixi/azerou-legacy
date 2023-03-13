using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Debugging.Logging
{
    /// <summary>
    /// Represents a single log transport that is responsible for
    /// transferring a log entries to a singular log output target.
    /// </summary>
    public abstract class LogTransport
    {
        /// <summary>
        /// Transports the given log entry to the log output target
        /// represented by this <see cref="LogTransport"/>.
        /// </summary>
        /// <param name="entry">The entry to transport.</param>
        public abstract void Transport(LogEntry entry);
    }
}
