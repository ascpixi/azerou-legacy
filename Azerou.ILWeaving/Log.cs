using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Azerou.ILWeaving
{
    internal static class Log
    {
        static void WriteWithColor(string message, ConsoleColor color)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ForegroundColor = prev;
        }

        static void WriteLineWithColor(string message, ConsoleColor color)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = prev;
        }

        public static void Info(string message)
        {
            WriteWithColor("info: ", ConsoleColor.White);
            WriteLineWithColor(message, ConsoleColor.Gray);
        }

        public static void Warning(string message)
        {
            WriteWithColor("warning: ", ConsoleColor.Yellow);
            WriteLineWithColor(message, ConsoleColor.Gray);
        }

        public static void Error(string message, string source)
        {
            WriteWithColor(source, ConsoleColor.DarkGray);
            WriteWithColor(" error: ", ConsoleColor.Red);
            WriteLineWithColor(message, ConsoleColor.Gray);
        }

        public static void Error(string message)
        {
            WriteWithColor("error: ", ConsoleColor.Red);
            WriteLineWithColor(message, ConsoleColor.Gray);
        }

        public static void Success(string message)
        {
            WriteWithColor("success: ", ConsoleColor.Green);
            WriteLineWithColor(message, ConsoleColor.Gray);
        }

        public static void Exception(Exception ex)
        {
            var lines = ex.ToString().Split('\n');
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.DarkGray;

            foreach (var line in lines) {
                Console.Write("       ");
                Console.WriteLine(line);
            }

            Console.ForegroundColor = prev;
        }
    }
}
