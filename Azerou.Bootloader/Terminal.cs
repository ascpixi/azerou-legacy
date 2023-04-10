using Azerou.Bootloader.UEFI;
using Azerou.Bootloader.UEFI.Protocols;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Manages the bootloader terminal.
    /// </summary>
    internal static class Terminal
    {
        /// <summary>
        /// Sets up the EFI terminal.
        /// </summary>
        public static unsafe EFIStatus SetupTerminal()
        {
            Loader.EFISystemTable->ConOut->EnableCursor(false);

            var status = SwitchToHighestTerminalMode();
            if (status != EFIStatus.Success)
                return status; // error already reported by the method

            Loader.EFISystemTable->ConOut->SetAttribute(EFIConsoleColor.White, EFIConsoleColor.Black);
            Loader.EFISystemTable->ConOut->ClearScreen();
            return status;
        }

        /// <summary>
        /// Switches to the higher EFI terminal text mode.
        /// </summary>
        static unsafe EFIStatus SwitchToHighestTerminalMode()
        {
            nuint maxCols = 0, maxRows = 0, bestMode = 0;
            nuint cols, rows;
            EFIStatus status;

            for (uint i = 0; i < Loader.EFISystemTable->ConOut->Mode->MaxMode; i++) {
                status = Loader.EFISystemTable->ConOut->QueryMode(i, out cols, out rows);

                // sanity check; shouldn't really occur
                if (cols == 0 || rows == 0)
                    continue;

                if (status != EFIStatus.Success) {
                    switch (status) {
                        case EFIStatus.DeviceError:
                            return ErrorReporting.ReportError(status, "Couldn't query the console mode %s; encountered an internal device error.", i);
                        case EFIStatus.Unsupported:
                            Debug.LogWarning("Mode %s reported by GOP is unsupported. Ignoring.", i);
                            continue; // mode is unsupported; try to continue further
                        default:
                            return ErrorReporting.ReportUnknownError(status);
                    }
                }

                if (rows > maxRows) {
                    maxRows = rows;
                    maxCols = cols;
                    bestMode = i;
                } else if (rows == maxRows) {
                    if (cols > maxCols) {
                        maxRows = rows;
                        maxCols = cols;
                        bestMode = i;
                    }
                }
            }

            if (maxCols == 0 || maxRows == 0) {
                // couldn't set any mode - this isn't crucial to the boot process, but something is
                // definetly up - possibly a weird EFI implementation?
                Debug.LogWarning("Couldn't find any suitable console mode. The bootloader will keep the one we started in.");
                return EFIStatus.Success;
            }

            status = Loader.EFISystemTable->ConOut->SetMode(bestMode);
            if (status != EFIStatus.Success) {
                switch (status) {
                    case EFIStatus.DeviceError:
                        return ErrorReporting.ReportError(status, "Couldn't switch to the console mode %s; encountered an internal device error.", bestMode);
                    case EFIStatus.Unsupported:
                        Debug.LogWarning("Mode %s reported by GOP is unsupported, even though it could be queried and listed.", bestMode);
                        return EFIStatus.Success;
                    default:
                        return ErrorReporting.ReportUnknownError(status);
                }
            }

            return EFIStatus.Success;
        }
    }
}
