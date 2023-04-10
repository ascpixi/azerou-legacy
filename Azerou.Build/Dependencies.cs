using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Azerou.Build
{
    /// <summary>
    /// Manages build dependencies.
    /// </summary>
    internal static class Dependencies
    {
        const string OVMFZipURL = "https://efi.akeo.ie/OVMF/OVMF-X64.zip";
        const string QEMUInstallerUrl = "https://qemu.weilnetz.de/w64/2023/qemu-w64-setup-20230409.exe";

        /// <summary>
        /// Validates that are dependencies are installed and available.
        /// </summary>
        public static async Task ValidateAll()
        {
            EnsureDotnetExists();
            await EnsureMSBuildExists();
            EnsureXorrisoInstalled();
        }

        public async static Task EnsureOVMFDownloaded()
        {
            var ovmfPath = Path.Combine(Builder.BuildEnvDirectory, "OVMF.fd");
            if (!File.Exists(ovmfPath)) {
                Log.Info($"Downloading OVMF from {OVMFZipURL}...");
                using var httpClient = new HttpClient();
                using var stream = await httpClient.GetStreamAsync(OVMFZipURL);
                using var zip = new ZipArchive(stream);
                zip.Entries.Single(x => x.Name == "OVMF.fd").ExtractToFile(ovmfPath);
                Log.Info($"OVMF downloaded an extracted to {ovmfPath}.");
            } else {
                Log.Info($"Using existing OVMF image at {ovmfPath}.");
            }
        }

        static void AskUserToInstallPackage(string displayName, string execName, string packageName, PackageNameOverrides? overrides = null)
        {
            Log.Info($"{displayName} is missing and needs to be installed.");
            Log.Info("The builder can attempt to install the necessary");
            Log.Info("package using an available package manager.");
            var installPkg = Log.Prompt("Do you want to attempt automatic installation? [Y/N]");
            if (!installPkg) {
                Log.Error("Not attempting automatic installation - please install");
                Log.Error($"{displayName} manually and run the builder again.");
                Environment.Exit(2);
                return;
            }

            if (!Linux.InstallPackageDistroAgnostic(packageName, overrides)) {
                Log.Error("Could not find a suitable package manager for automatic");
                Log.Error($"installation. Please install {displayName} manually.");
                Environment.Exit(2);
                return;
            }

            if (Platform.IsCallable(execName)) {
                Log.Success($"{displayName} installed!");
                return;
            }

            Log.Error($"The package installation failed. Please install the {displayName}");
            Log.Error("package manually and try again.");
            Environment.Exit(2);
        }

        public async static Task EnsureQEMUExists()
        {
            if(!Platform.IsCallable("qemu-system-x86_64")) {
                if(Platform.IsWindows) {
                    Log.Info("QEMU was not found on your system. The builder can download");
                    Log.Info("the installer and run it automatically.");
                    if (Log.Prompt("Do you want to install QEMU now? [Y/N] ")) {
                        Log.Info($"Downloading QEMU from {QEMUInstallerUrl}...");
                        using var httpClient = new HttpClient();
                        using var stream = await httpClient.GetStreamAsync(QEMUInstallerUrl);
                        using var fs = new FileStream(Path.Combine(Path.GetTempPath(), $"AzerouBuilder-qemu-installer-{Guid.NewGuid()}.exe"), FileMode.Create);
                        await stream.CopyToAsync(fs);

                        Log.Info($"Running installer.");
                        var proc = Process.Start(new ProcessStartInfo()
                        {
                            UseShellExecute = true,
                            FileName = fs.Name,
                        });

                        await proc!.WaitForExitAsync();

                        // Reload the PATH environment variable
                        var newPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User);
                        Environment.SetEnvironmentVariable("PATH", newPath, EnvironmentVariableTarget.Process);

                        if(!Platform.IsCallable("qemu-system-x86_64")) {
                            Log.Info("Couldn't find QEMU on the PATH environment variable of the user.");
                            Log.Info("Reloading the variable using the current machine PATH.");
                            Log.Info("NOTE: If this fails, please try running the builder as administrator.");

                            newPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine);
                            Environment.SetEnvironmentVariable("PATH", newPath, EnvironmentVariableTarget.Process);

                            if(!Platform.IsCallable("qemu-system-x86_64")) {
                                Log.Error("Could not find QEMU on the system path.");
                                Log.Error("Please install QEMU manually, making sure qemu-system-x86_64");
                                Log.Error("is callable from any path.");
                                Environment.Exit(1);
                                return;
                            }
                        }

                        Log.Success("QEMU has been successfully installed!");
                    }
                    else {
                        Log.Error("Please install QEMU manually and run the builder again.");
                        Environment.Exit(1);
                        return;
                    }
                } else {
                    AskUserToInstallPackage("qemu", "qemu-system-x86_64", "qemu", new()
                        {
                            DNF = "@virtualization",
                            Yum = "qemu-kvm"
                        }
                    );
                }
            }
        }

        static void EnsureDotnetExists()
        {
            if(!Platform.IsCallable("dotnet")) {
                Log.Error($".NET is not installed. Please install .NET {Builder.DotnetVersion} from https://dotnet.microsoft.com/en-us/download/dotnet/{Builder.DotnetVersion}.");
                Environment.Exit(4);
            }
        }

        async static Task EnsureMSBuildExists()
        {
            if(!Platform.IsCallable("msbuild")) {
                // MSBuild is not on the path...
                if (Platform.IsWindows) {
                    // On Windows, we can use vswhere
                    var vswhere = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft Visual Studio\Installer\vswhere.exe");
                    if (File.Exists(vswhere)) {
                        // vswhere is installed - try getting Visual Studio's MSBuild
                        var proc = Process.Start(
                            new ProcessStartInfo(vswhere, "-latest -property installationPath")
                            {
                                RedirectStandardOutput = true,
                                UseShellExecute = false
                            }
                        );

                        var vsPath = proc!.StandardOutput.ReadToEnd().Trim();
                        await proc.WaitForExitAsync();

                        if(!Directory.Exists(vsPath)) {
                            throw new InvalidDataException($"Received invalid vswhere data (directory does not exist): {vsPath}");
                        }

                        var msbuildPath = Path.Combine(vsPath, @"MSBuild\Current\Bin");
                        
                        if (File.Exists(Path.Combine(msbuildPath, "MSBuild.exe"))) {
                            Log.Info($"MSBuild automatically found through VS in {msbuildPath}");

                            // Add both the Visual Studio and MSBuild path
                            var oldEnvPath = Environment.GetEnvironmentVariable("PATH")!.TrimEnd(';');
                            Environment.SetEnvironmentVariable("PATH", $"{oldEnvPath};{vsPath};{msbuildPath}");
                            return;
                        }
                    }
                }

                // We couldn't find MSBuild automatically.
                Log.Error("Sorry, MSBuild could not be located. Please specify the path to an");
                Log.Error("'msbuild' executable on your PATH environment variable, and try again.");
                Environment.Exit(1);
            }
        }
    
        static void EnsureXorrisoInstalled()
        {
            if(!Platform.IsCallable("xorriso")) {
                if (Platform.IsWindows) {
                    // For Windows, we don't have fancy package managers
                    Log.Error("The 'xorriso' tool appears to be missing from your system.");
                    Log.Error("Please ensure it exists in your PATH environment variable,");
                    Log.Error("or install it from an external source. Example sources include");
                    Log.Error("MinGW (recommended) or Cygwin.");
                    Environment.Exit(1);
                }
                else {
                    AskUserToInstallPackage("xorriso", "xorriso", "xorriso");
                }
            }
        }
    }
}
