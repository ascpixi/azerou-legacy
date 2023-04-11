using Internal.Runtime;
using Internal.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Runtime
{
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs
    internal static class RuntimeExports
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/tools/aot/ILCompiler.Compiler/Compiler/JitHelper.cs#L231
        [RuntimeExport("RhpPInvoke")]
        static void RhpPInvoke(IntPtr frame) { } // PInvokeBegin

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/tools/aot/ILCompiler.Compiler/Compiler/JitHelper.cs#L234
        [RuntimeExport("RhpPInvokeReturn")]
        static void RhpPInvokeReturn(IntPtr frame) { } // PInvokeEnd

        internal static unsafe void SetEEType(IntPtr obj, EEType* type)
        {
            Platform.CopyMemory(obj, (IntPtr)(&type), (ulong)sizeof(IntPtr));
        }

#if GC_IMPLEMENTED
        // GC* methods
        [DllImport("*")]
        public static extern IntPtr GCCreateNewObjectMemory(ulong objectSize);

        [DllImport("*")]
        public static extern IntPtr GCCreateNewArrayMemory(ulong totalSize);
#endif

        [RuntimeExport("RhpNewFast")]
        public static unsafe object RhpNewFast(EEType* pEEType)
        {
            var size = pEEType->BaseSize;

            // Round to next power of 8
            if (size % 8 > 0)
                size = ((size / 8) + 1) * 8;

#if GC_IMPLEMENTED
            var data = GCCreateNewObjectMemory(size);
#else
            var data = (IntPtr)Platform.Allocate(size);
#endif
            var obj = Unsafe.As<IntPtr, object>(ref data);
            Platform.ZeroMemory(data, size);
            SetEEType(data, pEEType);

            return obj;
        }

        [RuntimeExport("RhpNewArray")]
        internal static unsafe object RhpNewArray(EEType* pEEType, int length)
        {
            var size = pEEType->BaseSize + (ulong)length * pEEType->ComponentSize;

            // Round to next power of 8
            if (size % 8 > 0)
                size = ((size / 8) + 1) * 8;

#if GC_IMPLEMENTED
            var data = GCCreateNewArrayMemory(size);
#else
            var data = (IntPtr)Platform.Allocate(size);
#endif

            var obj = Unsafe.As<IntPtr, object>(ref data);
            Platform.ZeroMemory(data, size);
            SetEEType(data, pEEType);

            var b = (byte*)data;
            b += sizeof(IntPtr);
            Platform.CopyMemory((IntPtr)b, (IntPtr)(&length), sizeof(int));

            return obj;
        }

#if !GC_IMPLEMENTED
        [RuntimeExport("RhpAssignRef")]
        public static unsafe void RhpAssignRef(void** address, void* obj)
        {
            *address = obj;
        }

        [RuntimeExport("RhpByRefAssignRef")]
        static unsafe void RhpByRefAssignRef(void** address, void* obj)
        {
            *address = obj;
        }

        [RuntimeExport("RhpCheckedAssignRef")]
        static unsafe void RhpCheckedAssignRef(void** address, void* obj)
        {
            *address = obj;
        }
#endif

        [RuntimeExport("RhpStelemRef")]
        static unsafe void RhpStelemRef(Array array, int index, object obj)
        {
            fixed (int* n = &array._numComponents) {
                var ptr = (byte*)n;
                ptr += 8;   // Array length is padded to 8 bytes on 64-bit
                ptr += index * array.ObjEEType->ComponentSize;  // Component size should always be 8, seeing as it's a pointer...
                var pp = (IntPtr*)ptr;
                *pp = Unsafe.As<object, IntPtr>(ref obj);
            }
        }

        // Simplified implementation of https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/TypeCast.cs#L44
        [RuntimeExport("RhTypeCast_IsInstanceOfClass")]
        static unsafe object? RhTypeCast_IsInstanceOfClass(EEType* pTargetType, object obj)
        {
            if (obj == null)
                return null;

            if (pTargetType == obj.ObjEEType)
                return obj;

            var bt = obj.ObjEEType->RawBaseType;

            while (true) {
                if (bt == null)
                    return null;

                if (pTargetType == bt)
                    return obj;

                bt = bt->RawBaseType;
            }
        }
    }
}
