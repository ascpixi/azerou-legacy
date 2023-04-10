using Azerou.Bootloader.UEFI;
using Azerou.Bootloader.UEFI.Protocols;
using Internal.Runtime.CompilerServices;
using System;
using System.Collections.Generic;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Defines methods related to multi-booting support.
    /// </summary>
    internal static class Multibooting
    {
        /// <summary>
        /// Represents an EFI boot order entry, that describes an image
        /// that is specified in the EFI boot order configuration.
        /// </summary>
        public class BootableImage
        {
            public uint Attributes;
            public ushort FilePathListLength;
            public string Description;
            public EFIDevicePathProtocol[] FilePathList;
            public byte[] OptionalData;

            /// <summary>
            /// Interprets the given data buffer as a EFI_LOAD_OPTION structure.
            /// </summary>
            public unsafe BootableImage(byte[] dataBuffer)
            {
                fixed(byte* data = dataBuffer) {
                    int p = 0;

                    Attributes = *(uint*)&data[p];
                    p += sizeof(uint);

                    FilePathListLength = *(ushort*)&data[p];
                    p += sizeof(ushort);

                    int descriptionLength = 0;
                    char* description = (char*)&data[p];
                    while (description[p] != '\0') {
                        descriptionLength++;
                        p += sizeof(char);
                    }

                    Description = new string(description);

                    FilePathList = new EFIDevicePathProtocol[FilePathListLength];
                    for (int i = 0; i < FilePathListLength; i++) {
                        FilePathList[i] = *(EFIDevicePathProtocol*)&data[p];
                        p += sizeof(EFIDevicePathProtocol);
                    }

                    OptionalData = new byte[dataBuffer.Length - p];
                    int optionalDataIdx = 0;
                    while(p < dataBuffer.Length) {
                        OptionalData[optionalDataIdx++] = dataBuffer[p++];
                    }
                }
            }
        
        
        }

        /// <summary>
        /// Gets all EFI images that are specified in the boot order. This safely ensures
        /// only EFI images that are designated to be loaded on boot are fetched.
        /// </summary>
        public static unsafe EFIStatus GetBootloaders(out BootableImage[] bootloaders)
        {
            EFIStatus status;

            status = Loader.EFISystemTable->RuntimeServices->GetVariable(
                "BootOrder",
                in EFIRuntimeServices.GlobalVariableGuid,
                out uint bootOrderAttributes,
                out byte[] bootOrder
            );

            if (status != EFIStatus.Success) {
                bootloaders = Array.Empty<BootableImage>();
                return status;
            }

            fixed(byte* bootOrderPtr = bootOrder) {
                bootloaders = new BootableImage[bootOrder.Length / sizeof(ushort)];
                ushort* bootOptions = (ushort*)bootOrderPtr;

                for (int i = 0; i < bootloaders.Length; i++) {
                    ushort bootOptionId = bootOptions[i];
                    string bootVarName = "Boot" + bootOptionId.ToHexString();

                    status = Loader.EFISystemTable->RuntimeServices->GetVariable(
                        bootVarName,
                        in EFIRuntimeServices.GlobalVariableGuid,
                        out uint bootOptionAttributes,
                        out byte[] bootOptionData
                    );

                    if (status != EFIStatus.Success)
                        return status;

                    bootloaders[i] = new BootableImage(bootOptionData);
                    bootOptionData.Dispose(); // everything is safely copied by the BootableImage constructor
                }
            }

            bootOrder.Dispose();
            return EFIStatus.Success;
        }
    }
}
