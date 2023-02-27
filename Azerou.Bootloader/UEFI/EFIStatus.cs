using System;
using System.Collections.Generic;

namespace Azerou.Bootloader.UEFI
{
    /// <summary>
    /// Represents EFI status codes.
    /// </summary>
    // https://dox.ipxe.org/Base_8h_source.html#l00972
    internal enum EFIStatus : ulong
    {
        /// <summary>
        /// The operation completed successfully.
        /// </summary>
        Success = 0,

        /// <summary>
        /// The image failed to load.
        /// </summary>
        LoadError = 1 | StatusTypeError,

        /// <summary>
        /// The parameter was incorrect.
        /// </summary>
        InvalidParameter = 2 | StatusTypeError,

        /// <summary>
        /// The operation is not supported.
        /// </summary>
        Unsupported = 3 | StatusTypeError,

        /// <summary>
        /// The buffer was not the proper size for the request.
        /// </summary>
        BadBufferSize = 4 | StatusTypeError,

        /// <summary>
        /// The buffer was not large enough to hold the requested data.
        /// The required buffer size is returned in the appropriate
        /// parameter when this error occurs.
        /// </summary>
        BufferTooSmall = 5 | StatusTypeError,

        /// <summary>
        /// There is no data pending upon return.
        /// </summary>
        NotReady = 6 | StatusTypeError,

        /// <summary>
        /// The physical device reported an error while attempting the operation.
        /// </summary>
        DeviceError = 7 | StatusTypeError,

        /// <summary>
        /// The device can not be written to.
        /// </summary>
        WriteProtected = 8 | StatusTypeError,

        /// <summary>
        /// The resource has run out.
        /// </summary>
        OutOfResources = 9 | StatusTypeError,

        /// <summary>
        /// An inconsistency was detected on the file system causing the
        /// operation to fail.
        /// </summary>
        VolumeCorrupted = 10 | StatusTypeError,

        /// <summary>
        /// There is no more space on the file system.
        /// </summary>
        VolumeFull = 11 | StatusTypeError,

        /// <summary>
        /// The device does not contain any medium to perform the operation.
        /// </summary>
        NoMedia = 12 | StatusTypeError,

        /// <summary>
        /// The medium in the device has changed since the last access.
        /// </summary>
        MediaChanged = 13 | StatusTypeError,

        /// <summary>
        /// The item was not found.
        /// </summary>
        NotFound = 14 | StatusTypeError,

        /// <summary>
        /// Access was denied.
        /// </summary>
        AccessDenied = 15 | StatusTypeError,

        /// <summary>
        /// The server was not found or did not respond to the request.
        /// </summary>
        NoResponse = 16 | StatusTypeError,

        /// <summary>
        /// A mapping to the device does not exist.
        /// </summary>
        NoMapping = 17 | StatusTypeError,

        /// <summary>
        /// A timeout time expired.
        /// </summary>
        Timeout = 18 | StatusTypeError,

        /// <summary>
        /// The protocol has not been started.
        /// </summary>
        NotStarted = 19 | StatusTypeError,

        /// <summary>
        /// The protocol has already been started.
        /// </summary>
        AlreadyStarted = 20 | StatusTypeError,

        /// <summary>
        /// The operation was aborted.
        /// </summary>
        Aborted = 21 | StatusTypeError,

        /// <summary>
        /// An ICMP error occurred during the network operation.
        /// </summary>
        ICMPError = 22 | StatusTypeError,

        /// <summary>
        /// A TFTP error occurred during the network operation.
        /// </summary>
        TFTPError = 23 | StatusTypeError,

        /// <summary>
        /// A protocol error occurred during the network operation.
        /// </summary>
        ProtocolError = 24 | StatusTypeError,

        /// <summary>
        /// A function encountered an internal version that was
        /// incompatible with a version requested by the caller.
        /// </summary>
        IncompatibleVersion = 25 | StatusTypeError,

        /// <summary>
        /// The function was not performed due to a security violation.
        /// </summary>
        SecurityViolation = 26 | StatusTypeError,

        /// <summary>
        /// A CRC error was detected.
        /// </summary>
        CRCError = 27 | StatusTypeError,

        /// <summary>
        /// The beginning or end of media was reached.
        /// </summary>
        EndOfMedia = 28 | StatusTypeError,

        /// <summary>
        /// The end of the file was reached.
        /// </summary>
        EndOfFile = 31 | StatusTypeError,

        /// <summary>
        /// The language specified was invalid.
        /// </summary>
        InvalidLanguage = 32 | StatusTypeError,

        /// <summary>
        /// The security status of the data is unknown or compromised
        /// and the data must be updated or replaced to restore a valid
        /// security status.
        /// </summary>
        CompromisedData = 33 | StatusTypeError,

        /// <summary>
        /// A HTTP error occurred during the network operation.
        /// </summary>
        HTTPError = 35 | StatusTypeError,

        /// <summary>
        /// Used as a bit-mask for error status codes.
        /// </summary>
        StatusTypeError = 0x8000000000000000,
    }
}
