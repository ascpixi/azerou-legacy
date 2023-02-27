//using System;
//using System.Collections.Generic;
//using System.Runtime.InteropServices;
//using System.Runtime.NAOT.PE;

//namespace System.Runtime.NAOT
//{
//    // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/RuntimeInstance.h#L17
//    [StructLayout(LayoutKind.Sequential, Pack = 1)]
//    internal unsafe struct RuntimeInstance
//    {
//        [StructLayout(LayoutKind.Sequential, Pack = 1)]
//        internal struct OsModuleEntry
//        {
//            internal OsModuleEntry* pNext;
//            internal void* osModule;
//        }

//        [StructLayout(LayoutKind.Sequential, Pack = 1)]
//        internal struct CodeManagerEntry
//        {
//            internal CodeManagerEntry* pNext;
//            internal void* pvStartRange;
//            internal uint cbRange;
//            internal CoffNativeCodeManager* pCodeManager;
//        }

//        [StructLayout(LayoutKind.Sequential, Pack = 1)]
//        internal struct TypeManagerEntry
//        {
//            internal TypeManagerEntry* pNext;
//            internal void* pTypeManager;
//        }

//        [StructLayout(LayoutKind.Sequential, Pack = 1)]
//        internal struct UnboxingStubsRegion
//        {
//            internal void* pRegionStart;
//            internal uint cbRegion;
//            internal UnboxingStubsRegion* pNextRegion;
//        }

//        internal void* pThreadStore;
//        internal void* hPalInstance;
//        internal ReaderWriterLock moduleListLock;
//        internal SList<OsModuleEntry> osModuleList;
//        internal SList<CodeManagerEntry> codeManagerList;
//        internal SList<TypeManagerEntry> typeManagerList;
//        internal bool conservativeStackReportingEnabled;
//        internal UnboxingStubsRegion* pUnboxingStubsRegion;

//        internal CoffNativeCodeManager* FindCodeManagerByAddress(void* pvAddress)
//        {
//            for (CodeManagerEntry* pEntry = codeManagerList.GetHead(); pEntry != (void*)0; pEntry = pEntry->pNext) {
//                if (((ulong)pvAddress - (ulong)pEntry->pvStartRange) < pEntry->cbRange)
//                    return pEntry->pCodeManager;
//            }

//            return (CoffNativeCodeManager*)0; // return NULL;
//        }
//    }
//}
