using Azerou.Bootloader.UEFI;
using System.Runtime.CompilerServices;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Utility methods to help with error reporting.
    /// </summary>
    internal static class ErrorReporting
    {
        /// <summary>
        /// Reports an error using the given composite format string, waits for a key-press, and returns
        /// the given <paramref name="status"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportError(EFIStatus status, string message, params object[] args)
        {
            Debug.LogError(message, args);
            Loader.EFISystemTable->BootServices->WaitForEvent(1, &Loader.EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        /// <summary>
        /// Reports an error, waits for a key-press, and returns the given <paramref name="status"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportError(EFIStatus status, string message)
        {
            Debug.LogError(message);
            Loader.EFISystemTable->BootServices->WaitForEvent(1, &Loader.EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        /// <summary>
        /// Reports an unexpected EFI error, waits for a key-press, and returns the given <paramref name="status"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportUnknownError(EFIStatus status, [CallerMemberName] string callerMethodName = "")
        {
            Debug.LogError("%s(): unrecognized EFI error 0x%x", callerMethodName, (ulong)status);
            Loader.EFISystemTable->BootServices->WaitForEvent(1, &Loader.EFISystemTable->ConIn->WaitForKey, out nuint _);
            return status;
        }

        /// <summary>
        /// Displays a warning if the given status is not <see cref="EFIStatus.Success"/>,
        /// with the given <paramref name="source"/> being appended to the end.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe void WarnIfError(EFIStatus status, string source)
        {
            if (status != EFIStatus.Success) {
                Debug.LogWarning("An EFI error has occured with the code of 0x%x %s", (ulong)status, source);
            }
        }

        /// <summary>
        /// Reports an error that occured while opening an EFI protocol,
        /// waits for a key-press, and returns the 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="protocolName"></param>
        /// <param name="guid"></param>
        /// <param name="outInterface"></param>
        /// <param name="imageHandle"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe EFIStatus ReportProtocolOpenFail(
            EFIStatus status, string protocolName, ref EFIGuid guid,
            void** outInterface, EFIHandle imageHandle
        )
        {
            switch (status) {
                case EFIStatus.InvalidParameter:
                    fixed (EFIGuid* guidPtr = &guid) {
                        ulong guidAddr = (ulong)guidPtr;
                        return ReportError(
                            EFIStatus.InvalidParameter,
                            "Cannot open %s; invalid parameter: (..., 0x%x, 0x%x, 0x%x, 0, 2)",
                            protocolName, guidAddr, (ulong)outInterface, imageHandle.Address
                        );
                    }
                case EFIStatus.AccessDenied:
                    return ReportError(EFIStatus.Unsupported, "An access denied error was encountered when trying to access the EFI %s.", protocolName);
                case EFIStatus.AlreadyStarted:
                    return ReportError(EFIStatus.AlreadyStarted, "Couldn't access the %s; EFI error AlreadyStarted. Has the bootloader been executed more than once?", protocolName);
                default:
                    return ReportUnknownError(status);
            }
        }
    }
}