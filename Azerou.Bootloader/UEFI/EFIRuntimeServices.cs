using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIRuntimeServices
    {
        /// <summary>
        /// The table header for the EFI Runtime Services Table.
        /// </summary>
        public EFITableHeader Hdr;

        delegate* unmanaged[Stdcall]<EFITime*, EFITimeCapabilities, EFIStatus> _GetTime;
        delegate* unmanaged[Stdcall]<EFITime*, EFIStatus> _SetTime;
        delegate* unmanaged[Stdcall]<bool*, bool*, EFITime*, EFIStatus> _GetWakeupTime;
        delegate* unmanaged[Stdcall]<bool, EFITime*, EFIStatus> _SetWakeupTime;
        delegate* unmanaged[Stdcall]<nuint, nuint, uint, EFIMemoryDescriptor*, EFIStatus> _SetVirtualAddressMap;
        delegate* unmanaged[Stdcall]<nuint, void**, EFIStatus> _ConvertPointer;
        delegate* unmanaged[Stdcall]<char*, EFIGuid*, uint*, nuint*, void*, EFIStatus> _GetVariable;
        delegate* unmanaged[Stdcall]<nuint*, char*, EFIGuid*, EFIStatus> _GetNextVariableName;
        delegate* unmanaged[Stdcall]<char*, EFIGuid*, uint, nuint, void*, EFIStatus> _SetVariable;
        delegate* unmanaged[Stdcall]<uint*, EFIStatus> _GetNextHighMonotonicCount;
        delegate* unmanaged[Stdcall]<EFIResetType, EFIStatus, nuint, void*, EFIStatus> _ResetSystem;
        delegate* unmanaged[Stdcall]<EFICapsuleHeader**, nuint, nuint, EFIStatus> _UpdateCapsule;
        delegate* unmanaged[Stdcall]<EFICapsuleHeader**, nuint, ulong*, EFIResetType*, EFIStatus> _QueryCapsuleCapabilities;
        delegate* unmanaged[Stdcall]<uint, ulong*, ulong*, ulong*, EFIStatus> _QueryVariableInfo;

        /// <summary>
        /// The GUID for global variables.
        /// </summary>
        public static EFIGuid GlobalVariableGuid;

        /// <summary>
        /// Returns the value of a variable.
        /// </summary>
        /// <param name="variableName">A Null-terminated string that is the name of the vendor's variable.</param>
        /// <param name="vendorGuid">A unique identifier for the vendor.</param>
        /// <param name="attributes">If not NULL, a pointer to the memory location to return the attributes bitmask for the variable.</param>
        /// <param name="dataSize">	On input, the size in bytes of the return Data buffer. On output the size of data returned in Data.</param>
        /// <param name="data">The buffer to return the contents of the variable. May be NULL with a zero DataSize in order to determine the size buffer needed.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the function completed successfully, <see cref="EFIStatus.NotFound"/> if the variable was not found, <see cref="EFIStatus.BufferTooSmall"/> if the DataSize is too small for the result, <see cref="EFIStatus.InvalidParameter"/> if one of the required parameters is NULL, or the DataSize is not too small and Data is NULL, <see cref="EFIStatus.DeviceError"/> if the variable could not be retrieved due to a hardware error, <see cref="EFIStatus.SecurityViolation"/> if the variable could not be retrieved due to an authentication failure.</returns>
        public EFIStatus GetVariable(string variableName, in EFIGuid vendorGuid, out uint attributes, nuint* dataSize, void* data)
        {
            fixed (char* variableNamePtr = variableName)
            fixed (EFIGuid* vendorGuidPtr = &vendorGuid)
            fixed (uint* attributesPtr = &attributes)
                return _GetVariable(variableNamePtr, vendorGuidPtr, attributesPtr, dataSize, data);
        }

        /// <summary>
        /// Returns the value of a variable, dynamically allocating the buffer.
        /// </summary>
        /// <param name="variableName">A Null-terminated string that is the name of the vendor's variable.</param>
        /// <param name="vendorGuid">A unique identifier for the vendor.</param>
        /// <param name="attributes">If not NULL, a pointer to the memory location to return the attributes bitmask for the variable.</param>
        /// <param name="data">The buffer to return the contents of the variable.</param>
        /// <returns>The EFI error to use as a return value. All errors are reported automatically.</returns>
        public EFIStatus GetVariable(string variableName, in EFIGuid vendorGuid, out uint attributes, out byte[] data)
        {
            EFIStatus status;
            nuint dataSize = 0;

            // Get the size we need for the buffer
            status = GetVariable(
                variableName,
                in vendorGuid,
                out attributes,
                &dataSize,
                null
            );

            if (status != EFIStatus.BufferTooSmall) {
                data = Array.Empty<byte>();
                return ErrorReporting.ReportError(EFIStatus.LoadError, "While getting the size of the buffer for the BootOrder EFI variable, a status code of 0x%x has been encountered.", (ulong)status);
            }

            // dataSize now holds the amount of bytes in the buffer we need
            data = new byte[dataSize];

            fixed (byte* dataPtr = data) {
                status = GetVariable(
                    variableName,
                    in vendorGuid,
                    out attributes,
                    &dataSize,
                    dataPtr
                );

                if (status == EFIStatus.Success)
                    return EFIStatus.Success;

                switch (status) {
                    case EFIStatus.NotFound:
                        return ErrorReporting.ReportError(EFIStatus.Unsupported, "The EFI variable %s could not be found.", variableName);
                    case EFIStatus.BufferTooSmall:
                        return ErrorReporting.ReportError(EFIStatus.LoadError, "Could not allocate a buffer large enough for the variable %s; allocated %s bytes.", variableName, dataSize);
                    case EFIStatus.InvalidParameter:
                        fixed (EFIGuid* globalVariableGuidPtr = &GlobalVariableGuid)
                        fixed (char* variableNamePtr = variableName)
                        fixed (uint* attributesPtr = &attributes)
                            return ErrorReporting.ReportError(EFIStatus.LoadError,
                                "A parameter was NULL while getting the EFI variable %s: GetVariable(0x%x, 0x%x, 0x%x, 0x%x, 0x%x)",
                                variableName, (ulong)variableNamePtr, (ulong)globalVariableGuidPtr, (ulong)attributesPtr, (ulong)&dataSize, (ulong)dataPtr
                            );
                    case EFIStatus.DeviceError:
                        return ErrorReporting.ReportError(EFIStatus.DeviceError, "A hardware error has occured while getting the EFI variable %s.", variableName);
                    case EFIStatus.SecurityViolation:
                        return ErrorReporting.ReportError(EFIStatus.LoadError, "Could not get the EFI variable %s; security violation.", variableName);
                    default:
                        return ErrorReporting.ReportUnknownError(status);
                }
            }
        }
    }
}
