using System.Diagnostics;

namespace Azerou.Build
{
    /// <summary>
    /// Manages the console output formatting of a process.
    /// </summary>
    internal abstract class ProcessOutputFormatter
    {
        /// <summary>
        /// Handles the formatting of a single line of a process's output,
        /// and prints the formatted line.
        /// </summary>
        /// <param name="line">The line to format and print.</param>
        public abstract void FormatAndWriteLine(string line);

        /// <summary>
        /// Handles the formatting of a single line of a process's error output,
        /// and prints the formatted line.
        /// </summary>
        /// <param name="line">The line to format and print.</param>
        public abstract void FormatAndWriteLineError(string line);

        internal void HandleStdoutEvent(object? sender, DataReceivedEventArgs ev)
        {
            if(ev.Data != null) {
                FormatAndWriteLine(ev.Data);
            }
        }

        internal void HandleStderrEvent(object? sender, DataReceivedEventArgs ev)
        {
            if (ev.Data != null) {
                FormatAndWriteLineError(ev.Data);
            }
        }
    }
}
