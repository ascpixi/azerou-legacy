using System.Diagnostics;

namespace Azerou.Build
{
    /// <summary>
    /// Provides platform-specific methods.
    /// </summary>
    internal static class Platform
    {
        public static bool IsWindows => Environment.OSVersion.Platform == PlatformID.Win32NT;

        /// <summary>
        /// Checks whether the given executable is callable by using it's
        /// non-fully qualified file name.
        /// </summary>
        /// <param name="executableName">The executable's file name to test.</param>
        /// <returns><see langword="true"/> if the executable's fully-qualified path is well-known and can it can be called without including it's full path; otherwise, <see langword="false"/>.</returns>
        public static bool IsCallable(string executableName)
        {
            var process = Process.Start(
                new ProcessStartInfo(
                    Environment.OSVersion.Platform == PlatformID.Win32NT ?
                    "where" : "which"
                )
                {
                    ArgumentList = { executableName },
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                }
            );

            process!.WaitForExit();
            return process.ExitCode == 0;
        }

        /// <summary>
        /// Launches the given executable file, forwarding its output to the
        /// calling application's standard output stream.
        /// </summary>
        /// <param name="fileName">The file name of the executable.</param>
        /// <param name="arguments">The arguments to supply to the executable.</param>
        /// <returns>The exit code of the process.</returns>
        public static int StartProcessOutputForwarded(string fileName, string arguments)
        {
            var proc = new Process()
            {
                StartInfo = new ProcessStartInfo(fileName, arguments)
                {
                    UseShellExecute = false,
                }
            };

            proc.Start();
            proc.WaitForExit();
            return proc.ExitCode;
        }

        /// <summary>
        /// Launches the given executable file, redirecting its standard and
        /// error output streams to the given formatter object.
        /// </summary>
        /// <param name="fileName">The file name of the executable.</param>
        /// <param name="arguments">The arguments to supply to the executable.</param>
        /// <param name="formatter">The formatter to use.</param>
        /// <returns>The exit code of the process.</returns>
        public static int StartProcessFormatted(string fileName, string arguments, ProcessOutputFormatter formatter)
        {
            var proc = new Process()
            {
                StartInfo = new ProcessStartInfo(fileName, arguments)
                {
                    UseShellExecute = false,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                }
            };

            proc.OutputDataReceived += formatter.HandleStdoutEvent;
            proc.ErrorDataReceived += formatter.HandleStderrEvent;

            proc.Start();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            proc.WaitForExit();
            return proc.ExitCode;
        }

        /// <summary>
        /// Launches the given executable file and returns its standard output
        /// alongside a value that determines whether the execution of the
        /// process has succeeded.
        /// </summary>
        /// <param name="fileName">The file name of the executable.</param>
        /// <param name="arguments">The arguments to supply to the executable.</param>
        /// <returns>A tuple of a <see cref="bool"/>, determining whether the process has succeded, and a <see cref="string"/>, which contains the contents of the process's standard output stream.</returns>
        public static async Task<(bool, string)> TryCallReadProcess(string fileName, string arguments)
        {
            var proc = Process.Start(
                new ProcessStartInfo(fileName, arguments)
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false
                }
            );

            var output = proc!.StandardOutput.ReadToEnd().Trim();
            await proc.WaitForExitAsync();

            return (proc.ExitCode == 0, output);
        }
    }
}
