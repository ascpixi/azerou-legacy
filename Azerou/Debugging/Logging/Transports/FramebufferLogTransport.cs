using System;
using System.Collections.Generic;
using System.Text;
using Azerou.Graphics;

namespace Azerou.Debugging.Logging.Transports
{
    /// <summary>
    /// Forwards log entries to the boot framebuffer console.
    /// </summary>
    internal class FramebufferLogTransport : LogTransport
    {
        const int PadChars = 8;

        public override void Transport(LogEntry entry)
        {
            if(!FramebufferConsole.Visible)
                return;

            var color = GetColor(entry);
            int pad = PadChars - entry.Source.Category.Length;
            FramebufferConsole.Write(entry.Source.Category, color);

            if(pad > 0) {
                FramebufferConsole.AdvanceChars(pad);
            }

            FramebufferConsole.AdvanceChars(1);
            FramebufferConsole.Write('|', color);
            FramebufferConsole.AdvanceChars(1);

            string levelPrefix = GetLevelPrefix(entry);
            FramebufferConsole.Write(levelPrefix, color);

            pad = PadChars - levelPrefix.Length;

            if(pad > 0) {
                FramebufferConsole.AdvanceChars(pad);
            }

            FramebufferConsole.AdvanceChars(1);
            FramebufferConsole.Write('|', color);
            FramebufferConsole.AdvanceChars(1);

            FramebufferConsole.WriteLine(entry.Message, color);
        }

        static Color24RGB GetColor(LogEntry entry)
        {
            return entry.Level switch
            {
                LogLevel.Debug => Color24RGB.White,
                LogLevel.Info => Color24RGB.White,
                LogLevel.Warning => Color24RGB.PastelYellow,
                LogLevel.Error => Color24RGB.PastelRed,
                LogLevel.Panic => Color24RGB.PastelRed,
                _ => Color24RGB.White,
            };
        }

        static string GetLevelPrefix(LogEntry entry)
        {
            return entry.Level switch
            {
                LogLevel.Debug => "DEBUG",
                LogLevel.Info => "INFO",
                LogLevel.Warning => "WARNING",
                LogLevel.Error => "ERROR",
                LogLevel.Panic => "PANIC",
                _ => "???"
            };
        }
    }
}
