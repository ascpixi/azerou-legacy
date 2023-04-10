using Azerou.Bootloader.UEFI;
using Internal.Runtime;
using System;
using System.Collections.Generic;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Represents an EFI memory map, that describes available and special memory regions.
    /// </summary>
    internal unsafe struct MemoryMap
    {
        EFIMemoryDescriptor* memMap; // The buffer that holds the memory descriptor.
        nuint descriptorSize; // The size of a single memory descriptor.

        /// <summary>
        /// The amount of memory descriptors.
        /// </summary>
        public int Length { get; private set; }

        /// <summary>
        /// The key for this memory map.
        /// </summary>
        public nuint Key { get; private set; }

        public unsafe EFIMemoryDescriptor this[int index] => memMap[index];

        /// <summary>
        /// Retrieves the EFI memory map.
        /// </summary>
        /// <returns>Whether the operation has completed successfully.</returns>
        public unsafe bool Retrieve()
        {
            memMap = null;
            nuint size = 0, key;

            var bootServ = Loader.EFISystemTable->BootServices;

            // Get the size we need to allocate to the memory map. Pointer is null for now, but EFI won't try to allocate anything to it,
            // since size is 0; meaning we should always get BufferToSmall.
            var status = bootServ->GetMemoryMap(ref size, memMap, out key, out descriptorSize, out var descriptorVersion);

            if (status == EFIStatus.BufferTooSmall) {
                status = bootServ->AllocatePool(EFIMemoryType.EfiLoaderData, size, ref memMap);

                if(status != EFIStatus.Success) {
                    switch (status) {
                        case EFIStatus.OutOfResources:
                            OutOfResourcesHandler.LogOOM();
                            return false;
                        case EFIStatus.InvalidParameter:
                            fixed(EFIMemoryDescriptor** p = &memMap) {
                                Debug.LogError("Memory map alloc fail: AllocatePool(..., %s, 0x%x) returned INVALID_PARAMETER", size, (ulong)p);
                            }
                            return false;
                        default:
                            Debug.LogError("Unknown memory map allocation EFI error: 0x%x", (ulong)status);
                            return false;
                    }
                }

                size += descriptorSize;
                status = bootServ->GetMemoryMap(ref size, memMap, out key, out descriptorSize, out descriptorVersion);

                if (status != EFIStatus.Success) {
                    switch (status) {
                        case EFIStatus.BufferTooSmall:
                            Debug.LogError("Memory map fetch failed; BufferTooSmall when the buffer has already been adjusted (%s bytes).", size);
                            return false;
                        case EFIStatus.InvalidParameter:
                            fixed (nuint* out_descriptorSize = &descriptorSize)
                                Debug.LogError(
                                    "Memory map fetch failed; InvalidParameter for: GetMemoryMap(0x%x, 0x%x, 0x%x, 0x%x, 0x%x)",
                                    (ulong)&size, (ulong)memMap, (ulong)&key, (ulong)out_descriptorSize, (ulong)&descriptorVersion
                                );
                            return false;
                        default:
                            Debug.LogError("GetMemoryMap returned an unknown status of 0x%x", (ulong)status);
                            return false;
                    }
                }
            } else {
                // This path should never be taken! EFI should always return BufferToSmall when the size is 0, regardless of whether the pointer is null.
                Debug.LogError("GetMemoryMap returned a status of 0x%x for a size of 0; expected BUFFER_TOO_SMALL.", (ulong)status);
                return false;
            }

            Length = (int)(size / descriptorSize);
            Key = key;

            return true;
        }

        /// <summary>
        /// Returns the allocated pool memory for the memory map back to the system.
        /// </summary>
        public void Free()
        {
            Loader.EFISystemTable->BootServices->FreePool(memMap);
        }
    }
}
