using System.Diagnostics;

namespace Azerou.Build
{
    internal class PackageNameOverrides
    {
        public string? AptGet { get; set; }
        public string? Pacman { get; set; }
        public string? DNF { get; set; }
        public string? Yum { get; set; }
        public string? Zypper { get; set; }
    }

    /// <summary>
    /// Methods related to operating systems running under Linux.
    /// </summary>
    internal static class Linux
    {

        /// <summary>
        /// Installs a package using an available package manager. Does not
        /// check the exit code of the started process.
        /// </summary>
        /// <param name="packageName"></param>
        /// <returns><see langword="true"/> if a suitable package manager has been found and executed; <see langword="false"/> otherwise.</returns>
        /// <exception cref="PlatformNotSupportedException">Thrown on non-Linux platforms.</exception>
        public static bool InstallPackageDistroAgnostic(string packageName, PackageNameOverrides? overrides = null)
        {
            if(Platform.IsWindows) {
                throw new PlatformNotSupportedException($"Cannot install packages on Windows. ({packageName})");
            }

            if(overrides == null) {
                overrides = new();
            }

            if (Platform.IsCallable("apt-get")) {
                var proc = Process.Start("sudo", $"apt-get install {overrides.AptGet ?? packageName}");
                proc.WaitForExit();
            } else if (Platform.IsCallable("yum")) {
                var proc = Process.Start("sudo", $"yum -y install {overrides.Yum ?? packageName}");
                proc.WaitForExit();
            } else if (Platform.IsCallable("dnf")) {
                var proc = Process.Start("sudo", $"dnf -y install {overrides.DNF ?? packageName}");
                proc.WaitForExit();
            } else if(Platform.IsCallable("pacman")) {
                var proc = Process.Start("sudo", $"pacman -S {overrides.Pacman ?? packageName}");
                proc.WaitForExit();
            } else if(Platform.IsCallable("zypper")) {
                var proc = Process.Start("sudo", $"sudo zypper install {overrides.Zypper ?? packageName}");
                proc.WaitForExit();
            } else {
                return false;
            }

            return true;
        }
    }
}
