// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime;
using System.Runtime.InteropServices;

namespace Internal.Runtime
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct DynamicModule
    {
        // Size field used to indicate the number of bytes of this structure that are defined in Runtime Known ways
        // This is used to drive versioning of this field
        private int _cbSize;

        // Pointer to interface dispatch resolver that works off of a type/slot pair
        // This is a function pointer with the following signature IntPtr()(EEType* targetType, EEType* interfaceType, ushort slot)
        private delegate*<EEType*, EEType*, ushort, IntPtr> _dynamicTypeSlotDispatchResolve;

        // Starting address for the binary module corresponding to this dynamic module.
        private delegate*<ExceptionIDs, Exception> _getRuntimeException;

#if TYPE_LOADER_IMPLEMENTATION
        public int CbSize
        {
            get
            {
                return _cbSize;
            }
            set
            {
                _cbSize = value;
            }
        }
#endif

        public delegate*<EEType*, EEType*, ushort, IntPtr> DynamicTypeSlotDispatchResolve {
            get {
                if (_cbSize >= sizeof(IntPtr) * 2) {
                    return _dynamicTypeSlotDispatchResolve;
                } else {
                    return null;
                }
            }
#if TYPE_LOADER_IMPLEMENTATION
            set
            {
                _dynamicTypeSlotDispatchResolve = value;
            }
#endif
        }

        public delegate*<ExceptionIDs, Exception> GetRuntimeException {
            get {
                if (_cbSize >= sizeof(IntPtr) * 3) {
                    return _getRuntimeException;
                } else {
                    return null;
                }
            }
#if TYPE_LOADER_IMPLEMENTATION
            set
            {
                _getRuntimeException = value;
            }
#endif
        }

        /////////////////////// END OF FIELDS KNOWN TO THE MRT RUNTIME ////////////////////////
#if TYPE_LOADER_IMPLEMENTATION
        public static readonly int DynamicModuleSize = sizeof(IntPtr) * 3; // We have three fields here.

        // We can put non-low level runtime fields that are module level, that need quick access from a type here
        // For instance, we may choose to put a pointer to the metadata reader or the like here in the future.
#endif
    }
}