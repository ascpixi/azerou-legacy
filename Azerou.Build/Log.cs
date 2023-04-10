using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azerou.Build
{
    internal static class Log
    {
        static void PrintWithColor(string s, ConsoleColor fg, ConsoleColor bg)
        {
            var oldFg = Console.ForegroundColor;
            Console.ForegroundColor = fg;

            var oldBg = Console.BackgroundColor;
            Console.BackgroundColor = bg;

            Console.Write(s);

            Console.BackgroundColor = oldBg;
            Console.ForegroundColor = oldFg;
        }

        static void PrintWithColor(string s, ConsoleColor fg)
        {
            var oldFg = Console.ForegroundColor;
            Console.ForegroundColor = fg;
            Console.Write(s);
            Console.ForegroundColor = oldFg;
        }

        /// <summary>
        /// Prints the specified information message to the console.
        /// </summary>
        public static void Info(string message)
        {
            PrintWithColor(" | INFO      ", ConsoleColor.Black, ConsoleColor.Gray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(Builder.CurrentTask.PadRight(16), ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Gray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Black);
            PrintWithColor(message, ConsoleColor.White);
            Console.WriteLine();
        }

        /// <summary>
        /// Prompts the user for a confirmation, and returns the user's choice.
        /// </summary>
        /// <returns><see langword="true"/> if the user pressed the Y key; otherwise, <see langword="false"/>.</returns>
        public static bool Prompt(string message)
        {
            PrintWithColor(" | PROMPT    ", ConsoleColor.Black, ConsoleColor.Gray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(Builder.CurrentTask.PadRight(16), ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Gray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Black);
            PrintWithColor(message, ConsoleColor.White);
            bool yes = Console.ReadKey().Key == ConsoleKey.Y;
            Console.WriteLine();
            return yes;
        }

        /// <summary>
        /// Prints the specified success message to the console.
        /// </summary>
        public static void Success(string message)
        {
            PrintWithColor(" | SUCCESS   ", ConsoleColor.Black, ConsoleColor.Green);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(Builder.CurrentTask.PadRight(16), ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Green);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Black);
            PrintWithColor(message, ConsoleColor.Green);
            Console.WriteLine();
        }

        /// <summary>
        /// Prints the specified error message to the console.
        /// </summary>
        public static void Error(string message)
        {
            PrintWithColor(" | ERROR     ", ConsoleColor.White, ConsoleColor.Red);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(Builder.CurrentTask.PadRight(16), ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.DarkGray);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Red);
            PrintWithColor(" ", ConsoleColor.White, ConsoleColor.Black);
            PrintWithColor(message, ConsoleColor.Red);
            Console.WriteLine();
        }

        /// <summary>
        /// Prints a section header to the console.
        /// </summary>
        public static void WriteSectionStart(string sectionName)
        {
            Console.WriteLine();
            int realSectionLength = sectionName.Length + 2;
            int headerCharAmt = (Console.WindowWidth / 2) - (realSectionLength / 2);
            for (int i = 0; i < headerCharAmt; i++) {
                Console.Write('-');
            }

            Console.Write(' ');
            Console.Write(sectionName);
            Console.Write(' ');

            for (int i = 0; i < headerCharAmt; i++) {
                Console.Write('-');
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Writes a horizontal line to the console, spanning the entire
        /// width of the window.
        /// </summary>
        public static void WriteHorizontalLine()
        {
            for (int i = 0; i < Console.WindowWidth; i++) {
                Console.Write('-');
            }

            Console.WriteLine();
        }
    }
}
