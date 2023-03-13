using Azerou.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Debugging
{
    /// <summary>
    /// Represents the kernel console, that is shown to the end-user
    /// when the system is booting.
    /// </summary>
    public static class FramebufferConsole
    {
        public static bool Visible { get; private set; }

        public static void Write(string text, Color24RGB color)
        {

        }

        public static void Write(char c, Color24RGB color)
        {

        }

        public static void AdvanceChars(int count)
        {

        }

        public static void WriteLine(string text, Color24RGB color)
        {

        }

        /// <summary>
        /// Enables and shows the console.
        /// </summary>
        public static void Enable()
        {
            Visible = true;
        }

        /// <summary>
        /// Disables and hides the console.
        /// </summary>
        public static void Disable()
        {
            Visible = false;
        }
    }
}
