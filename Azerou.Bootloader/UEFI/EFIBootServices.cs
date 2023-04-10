using Azerou.Bootloader.UEFI.Protocols;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIBootServices
    {
        /// <summary>
        /// The table header for the EFI Boot Services Table.
        /// </summary>
        public EFITableHeader Hdr;
        delegate* unmanaged[Stdcall]<nuint, nuint> _RaiseTPL;
        delegate* unmanaged[Stdcall]<nuint, void> _RestoreTPL;
        delegate* unmanaged[Stdcall]<EFIAllocateType, EFIMemoryType, nuint, nuint*, EFIStatus> _AllocatePages;
        delegate* unmanaged[Stdcall]<nuint, nuint, EFIStatus> _FreePages;
        delegate* unmanaged[Stdcall]<nuint*, EFIMemoryDescriptor*, nuint*, nuint*, uint*, EFIStatus> _GetMemoryMap;
        delegate* unmanaged[Stdcall]<EFIMemoryType, nuint, void**, EFIStatus> _AllocatePool;
        delegate* unmanaged[Stdcall]<void*, EFIStatus> _FreePool;
        delegate* unmanaged[Stdcall]<
            uint, // Type
            nuint, // NotifyTpl
            delegate* unmanaged[Stdcall]<EFIEvent, void*, void>, // NotifyFunction,
            void*, // NotifyContext
            EFIEvent, // Event
        EFIStatus> _CreateEvent;
        delegate* unmanaged[Stdcall]<EFIEvent, EFITimerDelay, ulong, EFIStatus> _SetTimer;
        delegate* unmanaged[Stdcall]<nuint, EFIEvent*, nuint*, EFIStatus> _WaitForEvent;
        delegate* unmanaged[Stdcall]<EFIEvent, EFIStatus> _SignalEvent;
        delegate* unmanaged[Stdcall]<EFIEvent, EFIStatus> _CloseEvent;
        delegate* unmanaged[Stdcall]<EFIEvent, EFIStatus> _CheckEvent;
        delegate* unmanaged[Stdcall]<EFIHandle*, EFIGuid*, EFIInterfaceType, void*, EFIStatus> _InstallProtocolInterface;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, void*, void*, EFIStatus> _ReinstallProtocolInterface;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, void*, EFIStatus> _UninstallProtocolInterface;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, void**, EFIStatus> _HandleProtocol;
        void* _Reserved;
        delegate* unmanaged[Stdcall]<EFIGuid*, EFIEvent, void**, EFIStatus> _RegisterProtocolNotify;
        delegate* unmanaged[Stdcall]<EFILocateSearchType, EFIGuid*, void*, nuint*, EFIHandle*, EFIStatus> _LocateHandle;
        delegate* unmanaged[Stdcall]<EFIGuid*, EFIDevicePathProtocol**, EFIHandle*, EFIStatus> _LocateDevicePath;
        delegate* unmanaged[Stdcall]<EFIGuid*, void*, EFIStatus> _InstallConfigurationTable;
        delegate* unmanaged[Stdcall]<bool, EFIHandle, EFIDevicePathProtocol*, void*, nuint, EFIHandle*, EFIStatus> _LoadImage;
        delegate* unmanaged[Stdcall]<EFIHandle, nuint*, char**, EFIStatus> _StartImage;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIStatus, nuint, char*, EFIStatus> _Exit;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIStatus> _UnloadImage;
        delegate* unmanaged[Stdcall]<EFIHandle, nuint, EFIStatus> _ExitBootServices;
        delegate* unmanaged[Stdcall]<ulong*, EFIStatus> _GetNextMonotonicCount;
        delegate* unmanaged[Stdcall]<nuint, EFIStatus> _Stall;
        delegate* unmanaged[Stdcall]<nuint, ulong, nuint, char*, EFIStatus> _SetWatchdogTimer;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIHandle*, EFIDevicePathProtocol*, bool, EFIStatus> _ConnectController;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIHandle, EFIHandle, EFIStatus> _DisconnectController;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, void**, EFIHandle, EFIHandle, uint, EFIStatus> _OpenProtocol;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, EFIHandle, EFIHandle, EFIStatus> _CloseProtocol;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid*, EFIOpenProtocolInformationEntry**, nuint*, EFIStatus> _OpenProtocolInformation;
        delegate* unmanaged[Stdcall]<EFIHandle, EFIGuid***, nuint*, EFIStatus> _ProtocolsPerHandle;
        delegate* unmanaged[Stdcall]<EFILocateSearchType, EFIGuid*, void*, nuint*, EFIHandle**, EFIStatus> _LocateHandleBuffer;
        delegate* unmanaged[Stdcall]<EFIGuid*, void*, void**, EFIStatus> _LocateProtocol;
        void* _InstallMultipleProtocolInterfaces; // varargs isn't supported by function pointers
        void* _UninstallMultipleProtocolInterfaces;
        delegate* unmanaged[Stdcall]<void*, nuint, uint*, EFIStatus> _CalculateCrc32;
        delegate* unmanaged[Stdcall]<void*, void*, nuint, void> _CopyMem;
        delegate* unmanaged[Stdcall]<void*, nuint, byte, void> _SetMem;
        delegate* unmanaged[Stdcall]<
            uint, // Type
            nuint, // NotifyTpl
            delegate* unmanaged[Stdcall]<EFIEvent, void*, void>, // NotifyFunction
            void*, // NotifyContext
            EFIGuid*, // EventGroup
            EFIEvent*, // Event
        EFIStatus> _CreateEventEx;

        #region Method Group: Memory
        /// <summary>
        /// Allocates memory pages from the system.
        /// </summary>
        /// <param name="type">The type of allocation to perform.</param>
        /// <param name="memoryType">The type of memory to allocate. MemoryType values in the range 0x70000000..0x7FFFFFFF are reserved for OEM use. MemoryType values in the range 0x80000000..0xFFFFFFFF are reserved for use by UEFI OS loaders that are provided by operating system vendors.</param>
        /// <param name="pages">The number of contiguous 4 KB pages to allocate.</param>
        /// <param name="memory">The pointer to a physical address. On input, the way in which the address is used depends on the value of Type.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the requested pages were allocated, <see cref="EFIStatus.InvalidParameter"/> if 1) Type is not AllocateAnyPages or AllocateMaxAddress or AllocateAddress. 2) MemoryType is in the range EfiMaxMemoryType..0x6FFFFFFF. 3) Memory is NULL. 4) MemoryType is EfiPersistentMemory, <see cref="EFIStatus.OutOfResources"/> if the pages could not be allocated, <see cref="EFIStatus.NotFound"/> if the requested pages could not be found.</returns>
        public unsafe EFIStatus AllocatePages(EFIAllocateType type, EFIMemoryType memoryType, nuint pages, ref nuint memory)
        {
            fixed (nuint* memoryPtr = &memory) {
                return _AllocatePages(type, memoryType, pages, memoryPtr);
            }
        }

        /// <summary>
        /// Allocates pool memory.
        /// </summary>
        /// <param name="poolType">The type of pool to allocate. MemoryType values in the range 0x70000000..0x7FFFFFFF are reserved for OEM use. MemoryType values in the range 0x80000000..0xFFFFFFFF are reserved for use by UEFI OS loaders that are provided by operating system vendors.</param>
        /// <param name="size">The number of bytes to allocate from the pool.</param>
        /// <param name="buffer">A pointer to a pointer to the allocated buffer if the call succeeds; undefined otherwise.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the requested number of bytes was allocated, <see cref="EFIStatus.OutOfResources"/> if the pool requested could not be allocated, <see cref="EFIStatus.InvalidParameter"/> if <paramref name="buffer"/> is NULL OR <paramref name="poolType"/> is in the range EfiMaxMemoryType..0x6FFFFFFF OR <paramref name="poolType"/> is <see cref="EFIMemoryType.EfiPersistentMemory"/>.</returns>
        public unsafe EFIStatus AllocatePool(EFIMemoryType poolType, nuint size, ref void* buffer)
        {
            fixed (void** bufferPtr = &buffer) {
                return _AllocatePool(poolType, size, bufferPtr);
            }
        }

        /// <inheritdoc cref="AllocatePool(EFIMemoryType, nuint, ref void*)"/>
        public unsafe EFIStatus AllocatePool<T>(EFIMemoryType poolType, nuint size, ref T* buffer) where T : unmanaged
        {
            fixed (T** bufferPtr = &buffer) {
                return _AllocatePool(poolType, size, (void**)bufferPtr);
            }
        }

        /// <summary>
        /// Returns pool memory to the system.
        /// </summary>
        /// <param name="buffer">The pointer to the buffer to free.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the memory was returned to the system, or <see cref="EFIStatus.InvalidParameter"/> if <paramref name="buffer"/> was invalid.</returns>
        public unsafe EFIStatus FreePool(void* buffer) => _FreePool(buffer);

        /// <inheritdoc cref="FreePool(void*)"/>
        public EFIStatus FreePool(IntPtr buffer) => _FreePool((void*)buffer);

        /// <inheritdoc cref="FreePool(void*)"/>
        public EFIStatus FreePool<T>(ref T obj) where T : unmanaged
        {
            fixed (T* objPtr = &obj)
                return _FreePool(objPtr);
        }

        /// <summary>
        /// Copies the contents of one buffer to another buffer.
        /// </summary>
        /// <param name="destination">The pointer to the destination buffer of the memory copy.</param>
        /// <param name="source">The pointer to the source buffer of the memory copy.</param>
        /// <param name="length">Number of bytes to copy from <paramref name="source"/> to <paramref name="destination"/>.</param>
        public void CopyMem(void* destination, void* source, nuint length) => _CopyMem(destination, source, length);

        /// <inheritdoc cref="CopyMem(void*, void*, nuint)"/>
        public void CopyMem(IntPtr destination, IntPtr source, nuint length) => _CopyMem((void*)destination, (void*)source, length);

        /// <summary>
        /// Fills a buffer with a specified value.
        /// </summary>
        /// <param name="buffer">The pointer to the buffer to fill.</param>
        /// <param name="size">Number of bytes in <paramref name="buffer"/> to fill.</param>
        /// <param name="value">Value to fill <paramref name="buffer"/> with.</param>
        public void SetMem(void* buffer, nuint size, byte value) => _SetMem(buffer, size, value);

        /// <inheritdoc cref="SetMem(void*, nuint, byte)"/>
        public void SetMem(IntPtr buffer, nuint size, byte value) => _SetMem((void*)buffer, size, value);
        #endregion

        /// <summary>
        /// Sets the system's watchdog timer.
        /// </summary>
        /// <param name="timeout">	The number of seconds to set the watchdog timer to.</param>
        /// <param name="watchdogCode">The numeric code to log on a watchdog timer timeout event.</param>
        /// <param name="dataSize">The size, in bytes, of WatchdogData.</param>
        /// <param name="data"><b>Optional.</b> A data buffer that includes a null-terminated string, optionally followed by additional binary data.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the timeout has been set, <see cref="EFIStatus.InvalidParameter"/> if the supplied WatchdogCode is invalid, <see cref="EFIStatus.Unsupported"/> if the system does not have a watchdog timer, <see cref="EFIStatus.DeviceError"/> if the watchdog timer could not be programmed due to a hardware error.</returns>
        public EFIStatus SetWatchdogTimer(nuint timeout, ulong watchdogCode, nuint dataSize, char* data = null)
            => _SetWatchdogTimer(timeout, watchdogCode, dataSize, data);

        /// <summary>
        /// Stops execution until an event is signaled.
        /// </summary>
        /// <param name="numberOfEvents">The number of events in the <see cref="EFIEvent"/> array.</param>
        /// <param name="efiEvent">An array of <see cref="EFIEvent"/>.</param>
        /// <param name="index">The pointer to the index of the event which satisfied the wait condition.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the event indicated by <paramref name="index"/> was signaled, <see cref="EFIStatus.InvalidParameter"/> if 1) <paramref name="numberOfEvents"/> is 0 OR 2) The event indicated by <paramref name="index"/> is of type EVT_NOTIFY_SIGNAL, <see cref="EFIStatus.Unsupported"/> if The current TPL is not TPL_APPLICATION.</returns>
        public EFIStatus WaitForEvent(nuint numberOfEvents, EFIEvent* efiEvent, out nuint index)
        {
            fixed (nuint* indexPtr = &index) {
                return _WaitForEvent(numberOfEvents, efiEvent, indexPtr);
            }
        }

        /// <summary>
        /// Returns an array of handles that support the requested protocol in a buffer allocated from pool.
        /// </summary>
        /// <param name="searchType">Specifies which handle(s) are to be returned.</param>
        /// <param name="protocol">Provides the protocol to search by. This parameter is only valid for a SearchType of ByProtocol.</param>
        /// <param name="searchKey">Supplies the search key depending on the <paramref name="searchType"/>.</param>
        /// <param name="noHandles">The number of handles returned in <paramref name="buffer"/>.</param>
        /// <param name="buffer">A pointer to the buffer to return the requested array of handles that support <paramref name="protocol"/>.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the array of handles was returned in Buffer, and the number of handles in Buffer was returned in NoHandles, <see cref="EFIStatus.NotFound"/> if no handles match the search, <see cref="EFIStatus.OutOfResources"/> if there is not enough pool memory to store the matching results, <see cref="EFIStatus.InvalidParameter"/> if <paramref name="noHandles"/> or <paramref name="buffer"/> is <see langword="null"/>.</returns>
        public unsafe EFIStatus LocateHandleBuffer(EFILocateSearchType searchType, ref EFIGuid protocol, void* searchKey, out nuint noHandles, out EFIHandle* buffer)
        {
            fixed (EFIGuid* protocolPtr = &protocol)
            fixed (nuint* noHandlesPtr = &noHandles)
            fixed (EFIHandle** bufferPtr = &buffer)
                return _LocateHandleBuffer(searchType, protocolPtr, searchKey, noHandlesPtr, bufferPtr);
        }

        /// <summary>
        /// Queries a handle to determine if it supports a specified protocol.
        /// If the protocol is supported by the handle, it opens the protocol on behalf of the calling agent.
        /// </summary>
        /// <typeparam name="T">The unmanaged type to interpret the result as.</typeparam>
        /// <param name="handle">The handle for the protocol interface that is being opened.</param>
        /// <param name="protocol">The published unique identifier of the protocol.</param>
        /// <param name="outInterface">Supplies the address where a pointer to the corresponding Protocol Interface is returned.</param>
        /// <param name="agentHandle">The handle of the agent that is opening the protocol interface specified by <paramref name="protocol"/> and <paramref name="outInterface"/>.</param>
        /// <param name="controllerHandle">If the agent that is opening a protocol is a driver that follows the UEFI Driver Model, then this parameter is the controller handle that requires the protocol interface. If the agent does not follow the UEFI Driver Model, then this parameter is optional and may be NULL.</param>
        /// <param name="attributes">The open mode of the protocol interface specified by <paramref name="handle"/> and <paramref name="protocol"/>.</param>
        /// <returns><see cref="EFIStatus.Success"/> if an item was added to the open list for the protocol interface, and the protocol interface was returned in <paramref name="outInterface"/>, <see cref="EFIStatus.Unsupported"/> if <paramref name="handle"/> does not support <paramref name="protocol"/>, <see cref="EFIStatus.InvalidParameter"/> if one or more parameters are invalid, <see cref="EFIStatus.AccessDenied"/> if required attributes can't be supported in current environment, <see cref="EFIStatus.AlreadyStarted"/> if item on the open list already has required attributes whose agent handle is the same as <paramref name="agentHandle"/>.</returns>
        public unsafe EFIStatus OpenProtocol<T>(EFIHandle handle, in EFIGuid protocol, out T* outInterface, EFIHandle agentHandle, EFIHandle controllerHandle, uint attributes) where T : unmanaged
        {
            fixed (EFIGuid* protocolPtr = &protocol)
            fixed (T** interfacePtr = &outInterface)
                return _OpenProtocol(handle, protocolPtr, (void**)interfacePtr, agentHandle, controllerHandle, attributes);
        }

        /// <summary>
        /// Closes a protocol on a handle that was opened using OpenProtocol().
        /// </summary>
        /// <param name="handle">The handle for the protocol interface that was previously opened with OpenProtocol(), and is now being closed.</param>
        /// <param name="protocol">The published unique identifier of the protocol.</param>
        /// <param name="agentHandle">The handle of the agent that is closing the protocol interface.</param>
        /// <param name="controllerHandle">If the agent that opened a protocol is a driver that follows the UEFI Driver Model, then this parameter is the controller handle that required the protocol interface.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the protocol instance was closed, <see cref="EFIStatus.InvalidParameter"/> if 1) <paramref name="handle"/> is NULL. 2) <paramref name="agentHandle"/> is NULL. 3) <paramref name="controllerHandle"/> is not NULL and <paramref name="controllerHandle"/> is not a valid <see cref="EFIHandle"/>. 4) <paramref name="protocol"/> is NULL, <see cref="EFIStatus.NotFound"/> if 1) <paramref name="handle"/> does not support the protocol specified by <paramref name="protocol"/>. 2) The protocol interface specified by <paramref name="handle"/> and <paramref name="protocol"/> is not currently open by <paramref name="agentHandle"/> and <paramref name="controllerHandle"/>.</returns>
        public unsafe EFIStatus CloseProtocol(EFIHandle handle, in EFIGuid protocol, EFIHandle agentHandle, EFIHandle controllerHandle)
        {
            fixed (EFIGuid* protocolPtr = &protocol)
                return _CloseProtocol(handle, protocolPtr, agentHandle, controllerHandle);
        }

        /// <summary>
        /// Terminates all boot services.
        /// </summary>
        /// <param name="imageHandle">Handle that identifies the exiting image.</param>
        /// <param name="mapKey">Key to the latest memory map.</param>
        /// <returns><see cref="EFIStatus.Success"/> if boot services have been terminated, <see cref="EFIStatus.InvalidParameter"/> if <paramref name="mapKey"/> is incorrect.</returns>
        public EFIStatus ExitBootServices(EFIHandle imageHandle, nuint mapKey)
            => _ExitBootServices(imageHandle, mapKey);

        /// <summary>
        /// Induces a fine-grained stall.
        /// </summary>
        /// <param name="microseconds">The number of microseconds to stall execution.</param>
        /// <returns><see cref="EFIStatus.Success"/> on compatible firmware.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public EFIStatus Stall(nuint microseconds) => _Stall(microseconds);

        /// <summary>
        /// Returns the current memory map.
        /// </summary>
        /// <param name="memoryMapSize">A pointer to the size, in bytes, of the MemoryMap buffer. On input, this is the size of the buffer allocated by the caller. On output, it is the size of the buffer returned by the firmware if the buffer was large enough, or the size of the buffer needed to contain the map if the buffer was too small.</param>
        /// <param name="memoryMap">A pointer to the buffer in which firmware places the current memory map.</param>
        /// <param name="mapKey">A pointer to the location in which firmware returns the key for the current memory map.</param>
        /// <param name="descriptorSize">A pointer to the location in which firmware returns the size, in bytes, of an individual <see cref="EFIMemoryDescriptor"/>.</param>
        /// <param name="descriptorVersion">A pointer to the location in which firmware returns the version number associated with the <see cref="EFIMemoryDescriptor"/>.</param>
        /// <returns><see cref="EFIStatus.Success"/> if the memory map was returned in the <paramref name="memoryMap"/> buffer, <see cref="EFIStatus.BufferTooSmall"/> the <paramref name="memoryMap"/> buffer was too small. The current buffer size needed to hold the memory map is returned in <paramref name="memoryMapSize"/>, <see cref="EFIStatus.InvalidParameter"/> if 1) <paramref name="memoryMapSize"/> is NULL. 2) The <paramref name="memoryMap"/> buffer is not too small and <paramref name="memoryMap"/> is NULL.</returns>
        public unsafe EFIStatus GetMemoryMap(ref nuint memoryMapSize, EFIMemoryDescriptor* memoryMap, out nuint mapKey, out nuint descriptorSize, out uint descriptorVersion)
        {
            fixed (nuint* memoryMapSizePtr = &memoryMapSize)
            fixed (nuint* mapKeyPtr = &mapKey)
            fixed (nuint* descriptorSizePtr = &descriptorSize)
            fixed (uint* descriptorVersionPtr = &descriptorVersion)
                return _GetMemoryMap(
                    memoryMapSizePtr,
                    memoryMap,
                    mapKeyPtr,
                    descriptorSizePtr,
                    descriptorVersionPtr
                );
        }
    }
}
