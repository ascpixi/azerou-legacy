using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader.UEFI.IO
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct EFIFileProtocol
    {
        /// <summary>
        /// The version of the EFI_FILE_PROTOCOL interface.
        /// </summary>
        public ulong Revision;

        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIFileProtocol**, char*, ulong, ulong, EFIStatus> _Open;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIStatus> _Close;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIStatus> _Delete;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, nuint*, void*, EFIStatus> _Read;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, nuint*, void*, EFIStatus> _Write;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, ulong, EFIStatus> _SetPosition;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, ulong*, EFIStatus> _GetPosition;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIGuid*, nuint*, void*, EFIStatus> _GetInfo;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIGuid*, nuint, void*, EFIStatus> _SetInfo;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIStatus> _Flush;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIFileProtocol**, char*, ulong, ulong, EFIFileIOToken*, EFIStatus> _OpenEx;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIFileIOToken*, EFIStatus> _ReadEx;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIFileIOToken*, EFIStatus> _WriteEx;
        delegate* unmanaged[Stdcall]<EFIFileProtocol*, EFIFileIOToken*, EFIStatus> _FlushEx;
         
        // TODO: document
        public EFIStatus Open(out EFIFileProtocol* newHandle, string fileName, EFIFileMode openMode, EFIFileAttribute attributes)
        {
            fixed (EFIFileProtocol* self = &this)
            fixed (EFIFileProtocol** newHandlePtr = &newHandle)
            fixed (char* fileNamePtr = fileName)
                return _Open(self, newHandlePtr, fileNamePtr, (ulong)openMode, (ulong)attributes);
        }

        public EFIStatus GetInfo<T>(in EFIGuid informationType, out T info) where T : unmanaged
        {
            nuint size = (nuint)sizeof(T);

            fixed (EFIFileProtocol* self = &this)
            fixed (EFIGuid* informationTypePtr = &informationType)
            fixed (T* infoPtr = &info)
                return _GetInfo(self, informationTypePtr, &size, infoPtr);
        }

        public EFIStatus Read(nuint bufferSize, void* buffer)
        {
            fixed (EFIFileProtocol* self = &this)
                return _Read(self, &bufferSize, buffer);
        }

        public EFIStatus SetPosition(ulong position)
        {
            fixed (EFIFileProtocol* self = &this)
                return _SetPosition(self, position);
        }
    }
}
