using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CommandLine;
using DiscUtils.Fat;
using DiscUtils.Iso9660;

namespace Azerou.Build
{
    /// <summary>
    /// The main builder class. Responsible for implementing the actual
    /// build tasks.
    /// </summary>
    public static class Builder
    {
        public const string DotnetVersion = "7.0";

        public static string CurrentTask { get; set; } = "entry";
        public static string BuildRootDirectory { get; set; } = ".";
        public static string BuildEnvDirectory { get; set; } = "buildenv";

        sealed class StringArguments
        {
            [Option('r', "run", HelpText = "Whether the builder should run the finished output in a virtual machine.")]
            public bool ShouldRunAfterBuild { get; set; }

            [Option('p', "profile", HelpText = "The build profile to use. Either 'Debug' or 'Release'.", Default = "Debug")]
            public required string Profile { get; set; }

            [Option("no-pkg", HelpText = "Omits packaging the project to an ISO file.")]
            public required bool NoPackage { get; set; }
        }

        /// <summary>
        /// Starts building the Azerou project.
        /// </summary>
        public static async Task Start(string[] args)
        {
            await Parser.Default
                .ParseArguments<StringArguments>(args)
                .WithParsedAsync(Start); // StringArguments overload
        }

        // Determines whether the current directory contains all of the
        // necessary project folders to start building the OS.
        static bool CanStartBuildingFromCurrentDirectory()
        {
            return
                Directory.Exists("Azerou") &&
                Directory.Exists("Azerou.Bootloader") &&
                Directory.Exists("Azerou.NativeLib");
        }

        // Attempts to locate the correct project directory by navigating
        // through parent directories.
        static bool VerifyDirectory(int maxUpDepth)
        {
            if(maxUpDepth == 0) {
                return false;
            }

            if(!CanStartBuildingFromCurrentDirectory()) {
                // Try going up the directory tree
                Directory.SetCurrentDirectory("../");
                return VerifyDirectory(maxUpDepth--);
            }

            return true;
        }

        // Starts the build process with the parsed command-line arguments.
        async static Task Start(StringArguments args)
        {
            var startedIn = Directory.GetCurrentDirectory();

            Log.Info("The build process has started.");
            Log.Info($"Building Azerou for {args.Profile}{(args.ShouldRunAfterBuild ? ", running after building" : "")}.");
            Log.Info($"Started in directory: {startedIn}");

            if(!VerifyDirectory(6)) {
                Log.Info("Could not determine a suitable build directory.");
            } else if(startedIn != Directory.GetCurrentDirectory()) {
                Log.Info($"Build root directory found: {Directory.GetCurrentDirectory()}");
            }

            BuildRootDirectory = Directory.GetCurrentDirectory();
            BuildEnvDirectory = Path.Combine(BuildRootDirectory, "buildenv");

            if (!Directory.Exists(BuildEnvDirectory)) {
                var dir = Directory.CreateDirectory(BuildEnvDirectory);
                dir.Attributes |= FileAttributes.Hidden;

                // Don't index buildenv on Windows
                if (Platform.IsWindows) {
                    dir.Attributes |= FileAttributes.NotContentIndexed;
                }

                Log.Info("Created build environment directory at '(build root)/buildenv'.");
            }

            CurrentTask = "dependencies";
            await Dependencies.ValidateAll();

            if(!args.NoPackage) {
                Dependencies.EnsureXorrisoInstalled();
            } else {
                if(args.ShouldRunAfterBuild) {
                    Log.Error("Cannot run Azerou after building without running the package task.");
                    Environment.Exit(1);
                    return;
                }

                Log.Info("The package task has been omitted - no ISO file will be generated.");
            }

            CurrentTask = "build:nativelib";
            BuildNativeLib(args);

            CurrentTask = "build:bootloader";
            await BuildBootloader(args);

            CurrentTask = "build:kernel";
            await BuildKernel(args);

            CurrentTask = "package";
            await Package(args);

            if(args.ShouldRunAfterBuild) {
                CurrentTask = "run";
                await Run(args);
            }
        }

        static void BuildNativeLib(StringArguments args)
        {
            Log.Info("Building Azerou.NativeLib...");
            Directory.SetCurrentDirectory(Path.Combine(BuildRootDirectory, "Azerou.NativeLib"));
            Log.WriteSectionStart("MSBuild Output");
            var exitCode = Platform.StartProcessOutputForwarded("msbuild", $"/p:Configuration={args.Profile};Platform=x64");
            Log.WriteHorizontalLine();

            if (exitCode != 0) {
                Log.Error($"The MSBuild task failed with exit code {exitCode}.");
                Environment.Exit(exitCode);
            }

            Log.Success("The Azerou.NativeLib build has succeded.");
        }

        static async Task DotnetPublishFromCurrentDir(StringArguments args)
        {
            Log.WriteSectionStart("dotnet publish Output");

            var exitCode = Platform.StartProcessFormatted(
                "dotnet",
                // The "win-x64" is just to compile it to a PE file; doesn't use any Windows-intrinsic features
                $"publish -c {args.Profile} --nologo -r win-x64",
                await DotnetPublishOutputFormatter.GetGlobal()
            );

            Log.WriteHorizontalLine();

            if (exitCode != 0) {
                Log.Error($"The publish task failed with exit code {exitCode}.");
                Environment.Exit(exitCode);
            }
        }

        static async Task BuildBootloader(StringArguments args)
        {
            Log.Info("Building Azerou.Bootloader...");
            Directory.SetCurrentDirectory(Path.Combine(BuildRootDirectory, "Azerou.Bootloader"));
            await DotnetPublishFromCurrentDir(args);
        }

        static async Task BuildKernel(StringArguments args)
        {
            Log.Info("Building Azerou...");
            Directory.SetCurrentDirectory(Path.Combine(BuildRootDirectory, "Azerou"));
            await DotnetPublishFromCurrentDir(args);
        }

        static async Task Package(StringArguments args)
        {
            Log.Info("Packaging output...");

            // The output ISO will be located in this directory.
            var binPath = Path.Combine(BuildRootDirectory, "bin");
            Directory.CreateDirectory(binPath);

            // Any temporary files will be located in this directory.
            var workPath = Path.Combine(binPath, "work");
            Directory.CreateDirectory(workPath);

            // The CD contents that will be written to the ISO 9660 file.
            var isoPath = Path.Combine(workPath, "iso");
            Directory.CreateDirectory(isoPath);

            // All system files that the kernel/bootloader will need to load
            // on boot-time will be located here.
            var systemFiles = Path.Combine(isoPath, "azerou");
            Directory.CreateDirectory(systemFiles);

            // This will contain the kernel binary, which is read by the bootloader.
            var bootFiles = Path.Combine(systemFiles, "boot");
            Directory.CreateDirectory(bootFiles);

            var kernelBinaryOutput = Path.Combine(
                BuildRootDirectory,
                $"Azerou/bin/{args.Profile}/net{DotnetVersion}/win-x64/native/"
            );

            var loaderBinaryOutput = Path.Combine(
                BuildRootDirectory,
                $"Azerou.Bootloader/bin/{args.Profile}/net{DotnetVersion}/win-x64/native/"
            );

            File.Copy(
                Path.Combine(kernelBinaryOutput, "Azerou.exe"),
                Path.Combine(bootFiles, "kernel.bin")
            );

            Log.Info("Creating EFI FAT floppy...");

            var floppyPath = Path.Combine(workPath, "fat.img");
            using (var floppyStream = File.Create(floppyPath)) {
                using var floppy = FatFileSystem.FormatFloppy(floppyStream, DiscUtils.FloppyDiskType.HighDensity, null);
                floppy.CreateDirectory(@"EFI\BOOT");
                using var efiBootImageFs = floppy.OpenFile(@"EFI\BOOT\BOOTX64.EFI", FileMode.Create);
                var loader = await File.ReadAllBytesAsync(Path.Combine(loaderBinaryOutput, "Azerou.Bootloader.exe"));
                efiBootImageFs.Write(loader);
            }

            Directory.SetCurrentDirectory(workPath);

            Log.Info("Creating ISO...");
            Log.WriteSectionStart("xorriso Output");

            var exitCode = Platform.StartProcessOutputForwarded("xorriso", $"""
            -as mkisofs
            -rock
            -e fat.img
            -no-emul-boot
            -output azerou.iso
            -volid Azerou
            iso
            """
            );

            Log.WriteHorizontalLine();

            if(exitCode != 0) {
                Log.Error($"Could not create the ISO; xorriso failed with code {exitCode}.");
                Environment.Exit(exitCode);
            }

            File.Move(
                Path.Combine(workPath, "azerou.iso"),
                Path.Combine(binPath, "azerou.iso")
            );

            Log.Success($"Packaged to {binPath}!");
        }
    
        static async Task Run(StringArguments args)
        {
            await Dependencies.EnsureQEMUExists();
            await Dependencies.EnsureOVMFDownloaded();

            // Create disk image if it doesn't exist
            var hardDiskPath = Path.Combine(BuildEnvDirectory, "vm", "disk.img");
            if (!File.Exists(hardDiskPath)) {
                Log.Info("VM hard drive image doesn't exist; creating qcow2 image @ ./buildenv/vm/disk.img");
                var exitCode = Platform.StartProcessOutputForwarded("qemu-img", $"create -f qcow2 \"{hardDiskPath}\" 10G");

                if(exitCode != 0) {
                    Log.Error($"Could not create hard drive image; qemu-img failed with exit code {exitCode}.");
                    Environment.Exit(1);
                    return;
                }
            }

            // Generate GDB init file
            var gdbInitPath = Path.Combine(BuildEnvDirectory, "init.gdb");
            await File.WriteAllTextAsync(gdbInitPath, $"""
                # QEMU should be running on this port over localhost.
                target remote localhost:1234
                
                # Add the kernel as a dynamic symbol file, as it is loaded by our bootloader.
                #   "The add-symbol-file command reads additional symbol table information
                #    from the file filename. You would use this command when filename has
                #    been dynamically loaded (by some other means) into the program that is
                #    running."
                add-symbol-file {Path.Combine(BuildRootDirectory, $"Azerou/obj/{args.Profile}/net{DotnetVersion}/win-x64/native/Azerou.obj")} 0xFFFFF80000000000
                
                echo >> Booting Azerou in the {args.Profile} configuration.\n
                echo QEMU Monitor commands can be entered into this console. Please\n
                echo refer to https://qemu-project.gitlab.io/qemu/system/monitor.html\n
                echo for more information.\n
                echo \n
                echo Please note that symbols have not been loaded for the bootloader due to UEFI\n
                echo applications having dynamic image bases. In order to load the symbols for the\n
                echo bootloader, identify the base address of the bootloader image - this is displayed\n
                echo in the EFI-supplied standard output stream. The following command can be used to\n
                echo load the appropriate symbols:\n
                echo    add-symbol-file ../Azerou.Bootloader/obj/{args.Profile}/net{DotnetVersion}/win-x64/native/Azerou.obj <image base>\n
                echo \n
                echo Please note that symbol files may be required for unwinding the stack.\n
                echo If you do not need to debug the bootloader, you can ignore these steps.\n

                # Continue the boot process.
                c
                """);

            Directory.SetCurrentDirectory(BuildRootDirectory);
            Log.Info("Starting QEMU...");
            Process.Start(new ProcessStartInfo()
            {
                FileName = "qemu-system-x86_64",
                UseShellExecute = true,
                ArgumentList =
                {
                    "-bios", Path.Combine(BuildEnvDirectory, "OVMF.fd"),
                    "-d", "cpu_reset,guest_errors",
                    "-serial", "stdio,tcp:1234,server",
                    "-no-reboot",
                    "-no-shutdown",
                    "-m", $"{GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1048576 / 3}M",
                    "-monitor", "stdio",
                    "-smp", $"{Environment.ProcessorCount / 2}",
                    "-usb",
                    "-audio", "model=hda",
                    "-cdrom", Path.Combine(BuildRootDirectory, "bin", "azerou.iso"),
                    "-drive", $"file={hardDiskPath},media=disk,if=ide",
                    "-gdb tcp::1234", // enable GDB
                    "-S", // wait for GDB "continue" statement before booting
                    "-device", "vga,vgamem_mb=256",
                    "-netdev", "user,id=n1,hostfwd=tcp::5555-:5555",
                    "-device", "rtl8139,netdev=n1",
                    // Enable additional logging
                    "-trace", "qemu_system_shutdown_request",
                    "-trace", "qemu_system_powerdown_request",
                    "-trace", "cpu_set_apic_base",
                    "-trace", "cpu_get_apic_base",
                    "-trace", "ps2_reset_keyboard",
                    "-trace", "ide_reset",
                    "-trace", "ide_bus_reset_aio",
                    "-trace", "ahci_*",
                    "-trace", "acpi_*"
                }
            });

            Log.Info("Starting GDB...");
            Process.Start(new ProcessStartInfo()
            {
                FileName = "gdb",
                UseShellExecute = true,
                ArgumentList =
                {
                    "-x", gdbInitPath
                }
            });

            Log.Success("All processes have been launched. You can close");
            Log.Success("this window and continue debugging.");
        }
    }
}
