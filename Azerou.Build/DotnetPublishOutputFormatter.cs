using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Azerou.Build
{
    /// <summary>
    /// Formats <c>dotnet publish</c> output.
    /// </summary>
    internal partial class DotnetPublishOutputFormatter : ProcessOutputFormatter
    {
        // The paths to all recognized .NET SDKs
        private string[] SdkPaths { get; init; } = null!;

        [GeneratedRegex(@"^(?'v'[0-9.]+).+\[(?'path'.+)\]", RegexOptions.Multiline)]
        private static partial Regex SdkRegex();

        static DotnetPublishOutputFormatter? globalInstance;

        /// <summary>
        /// Gets or creates the global singleton instance of the
        /// <see cref="DotnetPublishOutputFormatter"/> class.
        /// </summary>
        public static async Task<DotnetPublishOutputFormatter> GetGlobal()
        {
            globalInstance ??= await Create();
            return globalInstance;
        }

        static async Task<DotnetPublishOutputFormatter> Create()
        {
            string[] sdkPaths = null!;

            (var gotSdk, var sdks) = await Platform.TryCallReadProcess("dotnet", "--list-sdks");

            if (gotSdk) {
                sdkPaths = SdkRegex().Matches(sdks)
                    .Where(x => x.Success)
                    .Select(x => (v: x.Groups["v"], path: x.Groups["path"]))
                    .Select(x => Path.Combine(x.path.Value, x.v.Value))
                    .ToArray();
            } else {
                Log.Error("Could not get the available SDKs using 'dotnet --list-sdks'.");
                Log.Error("Please verify the output of that command, and try again.");
                Environment.Exit(1);
            }

            return new DotnetPublishOutputFormatter()
            {
                SdkPaths = sdkPaths
            };
        }

        string ShortenCommonPaths(string line)
        {
            line = line.Replace(Builder.BuildRootDirectory, "..");

            foreach (var sdkPath in SdkPaths) {
                line = line
                    .Replace(Path.Combine(sdkPath, @"Roslyn\Microsoft.CSharp.Core.targets"), "<MSBuild>")
                    .Replace(Path.Combine(sdkPath, "Roslyn"), "<roslyn>")
                    .Replace(sdkPath, "<dotnet>");
            }

            return line;
        }

        void WriteWithPrefix(string prefix, string line, ConsoleColor prefixFg, ConsoleColor prefixBg, ConsoleColor fg)
        {
            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            Console.ForegroundColor = prefixFg;
            Console.BackgroundColor = prefixBg;
            Console.Write(prefix.PadRight(6, ' '));
            Console.BackgroundColor = oldBg;
            Console.Write(' ');

            Console.ForegroundColor = fg;
            Console.WriteLine(ShortenCommonPaths(line));
            Console.ForegroundColor = oldFg;
        }

        public override void FormatAndWriteLine(string line)
        {
            if(line.Contains("error")) {
                FormatAndWriteLineError(line);
            } else {
                if(line.Contains("warning")) {
                    WriteWithPrefix("warn", line,
                        prefixFg: ConsoleColor.Black,
                        prefixBg: ConsoleColor.Yellow,
                        fg: ConsoleColor.Yellow
                    );
                } else {
                    Console.WriteLine(ShortenCommonPaths(line));
                }
            }
        }

        public override void FormatAndWriteLineError(string line)
        {
            WriteWithPrefix("error", line,
                prefixFg: ConsoleColor.Black,
                prefixBg: ConsoleColor.Red,
                fg: ConsoleColor.Red
            );
        }
    }
}
