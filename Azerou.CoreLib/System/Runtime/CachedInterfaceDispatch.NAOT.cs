using Internal.Runtime;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Runtime
{
    internal struct DispatchCellInfo
    {
        public DispatchCellType CellType;
        public EETypePtr InterfaceType;
        public ushort InterfaceSlot;
        public byte HasCache;
        public uint MetadataToken;
        public uint VTableOffset;
    }

    internal enum DispatchCellType
    {
        InterfaceAndSlot = 0x0,
        MetadataToken = 0x1,
        VTableOffset = 0x2,
    }

    [StructLayout(LayoutKind.Sequential)]
    unsafe struct InterfaceDispatchCacheHeader
    {
        MethodTable* m_pInterfaceType;   // MethodTable of interface to dispatch on
        uint m_slotIndexOrMetadataTokenEncoded;

        const int CH_Mask = 0x3;
        const int CH_TypeAndSlotIndex = 0x0;
        const int CH_Shift = 0x2;
        const int CH_MetadataToken = 0x1;

        public unsafe DispatchCellInfo GetDispatchCellInfo()
        {
            DispatchCellInfo cellInfo = new();

            if ((m_slotIndexOrMetadataTokenEncoded & CH_Mask) == CH_TypeAndSlotIndex) {
                cellInfo.InterfaceType = new(m_pInterfaceType);
                cellInfo.InterfaceSlot = (ushort)(m_slotIndexOrMetadataTokenEncoded >> CH_Shift);
                cellInfo.CellType = DispatchCellType.InterfaceAndSlot;
            }
            else {
                cellInfo.MetadataToken = m_slotIndexOrMetadataTokenEncoded >> CH_Shift;
                cellInfo.CellType = DispatchCellType.MetadataToken;
            }
            cellInfo.HasCache = 1;
            return cellInfo;
        }

        public void Initialize(MethodTable* pInterfaceType, ushort interfaceSlot, uint metadataToken)
        {
            if (pInterfaceType != null) {
                //ASSERT(metadataToken == 0);
                m_pInterfaceType = pInterfaceType;
                m_slotIndexOrMetadataTokenEncoded = CH_TypeAndSlotIndex | (((uint)interfaceSlot) << CH_Shift);
            }
            else {
                //ASSERT(pInterfaceType == nullptr);
                //ASSERT(interfaceSlot == 0);
                m_pInterfaceType = null;
                m_slotIndexOrMetadataTokenEncoded = CH_MetadataToken | (metadataToken << CH_Shift);
            }
        }

        public void Initialize(DispatchCellInfo *pCellInfo)
        {
            //ASSERT((pCellInfo->CellType == DispatchCellType::InterfaceAndSlot) ||
            //       (pCellInfo->CellType == DispatchCellType::MetadataToken));
            if (pCellInfo->CellType == DispatchCellType.InterfaceAndSlot)
            {
                //ASSERT(pCellInfo->MetadataToken == 0);
                Initialize(pCellInfo->InterfaceType.Pointer, pCellInfo->InterfaceSlot, 0);
            }
            else
            {
                //ASSERT(pCellInfo->CellType == DispatchCellType::MetadataToken);
                //ASSERT(pCellInfo->InterfaceType == nullptr);
                Initialize(null, 0, pCellInfo->MetadataToken);
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct InterfaceDispatchCell
    {
        nuint m_pStub;
        nuint m_pCache;

        const int IDC_MaxVTableOffsetPlusOne = 0x1000;
        const int IDC_CachePointerMask = 0x3;
        const int IDC_CachePointerMaskShift = 0x2;
        const int IDC_CachePointerPointsAtCache = 0x0;
        const int IDC_CachePointerIsInterfaceRelativePointer = 0x3;
        const int IDC_CachePointerIsIndirectedInterfaceRelativePointer = 0x2;
        const int IDC_CachePointerIsInterfacePointerOrMetadataToken = 0x1;

        public unsafe DispatchCellInfo GetDispatchCellInfo()
        {
            // Capture m_pCache into a local for safe access (this is a volatile read of a value that may be
            // modified on another thread while this function is executing.)
            nuint cachePointerValue = m_pCache;
            DispatchCellInfo cellInfo = new();

            if ((cachePointerValue < IDC_MaxVTableOffsetPlusOne) && ((cachePointerValue & IDC_CachePointerMask) == IDC_CachePointerPointsAtCache)) {
                cellInfo.VTableOffset = (uint)cachePointerValue;
                cellInfo.CellType = DispatchCellType.VTableOffset;
                cellInfo.HasCache = 1;
                return cellInfo;
            }

            // If there is a real cache pointer, grab the data from there.
            if ((cachePointerValue & IDC_CachePointerMask) == IDC_CachePointerPointsAtCache) {
                return ((InterfaceDispatchCacheHeader*)cachePointerValue)->GetDispatchCellInfo();
            }

            // Otherwise, walk to cell with Flags and Slot field

            // The slot number/flags for a dispatch cell is encoded once per run of DispatchCells
            // The run is terminated by having an dispatch cell with a null stub pointer.
            nuint cachePointerValueFlags;

            fixed (InterfaceDispatchCell* self = &this) {
                var currentCell = self;

                while (currentCell->m_pStub != 0) {
                    currentCell = currentCell + 1;
                }

                cachePointerValueFlags = currentCell->m_pCache;
            }

            var cellType = (DispatchCellType)(cachePointerValueFlags >> 16);
            cellInfo.CellType = cellType;

            if (cellType == DispatchCellType.InterfaceAndSlot) {
                cellInfo.InterfaceSlot = (ushort)cachePointerValueFlags;

                switch (cachePointerValue & IDC_CachePointerMask) {
                    case IDC_CachePointerIsInterfacePointerOrMetadataToken:
                        cellInfo.InterfaceType = new((MethodTable*)(cachePointerValue & ~(nuint)IDC_CachePointerMask));
                        break;

                    case IDC_CachePointerIsInterfaceRelativePointer:
                    case IDC_CachePointerIsIndirectedInterfaceRelativePointer: {
                        nuint interfacePointerValue;

                        fixed (nuint* ptr = &m_pCache)
                            interfacePointerValue = (nuint)(ptr + (int)cachePointerValue);

                        interfacePointerValue &= ~(nuint)IDC_CachePointerMask;
                        if ((cachePointerValue & IDC_CachePointerMask) == IDC_CachePointerIsInterfaceRelativePointer) {
                            cellInfo.InterfaceType = new((MethodTable*)interfacePointerValue);
                        }
                        else {
                            cellInfo.InterfaceType = new(*(MethodTable**)interfacePointerValue);
                        }
                    }
                    break;
                }
            }
            else {
                cellInfo.MetadataToken = (uint)(cachePointerValue >> IDC_CachePointerMaskShift);
            }

            return cellInfo;
        }
    
        public static bool IsCache(nuint value)
        {
            if (((value & IDC_CachePointerMask) != 0) || (value < IDC_MaxVTableOffsetPlusOne)) {
                return false;
            }
            else {
                return true;
            }
        }

        public unsafe InterfaceDispatchCacheHeader* GetCache()
        {
            // Capture m_pCache into a local for safe access (this is a volatile read of a value that may be
            // modified on another thread while this function is executing.)
            nuint cachePointerValue = m_pCache;
            if (IsCache(cachePointerValue)) {
                return (InterfaceDispatchCacheHeader*)cachePointerValue;
            }
            else {
                return null;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    unsafe struct InterfaceDispatchCache
    {
        public InterfaceDispatchCacheHeader m_cacheHeader;
        public InterfaceDispatchCache* m_pNextFree;
        public uint m_cEntries;
        InterfaceDispatchCacheEntry m_rgEntriesAnchor;
        
        public InterfaceDispatchCacheEntry* m_rgEntries {
            get {
                fixed(InterfaceDispatchCacheEntry* anchor = &m_rgEntriesAnchor) {
                    return anchor;
                }
            }
        }
    }

    unsafe struct InterfaceDispatchCacheEntry
    {
        public MethodTable* m_pInstanceType;  // Potential type of the object instance being dispatched on
        public void* m_pTargetCode;           // Method to dispatch to if the actual instance type matches the above
    };

    static unsafe partial class CachedInterfaceDispatch
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#LL41C10-L42C63
        const int CID_MAX_CACHE_SIZE_LOG2 = 6;
        const int CID_MAX_CACHE_SIZE = (1 << CID_MAX_CACHE_SIZE_LOG2);

        static readonly object g_sListLock = new();

        static InterfaceDispatchCache* g_pDiscardedCacheList;
        static readonly InterfaceDispatchCache*[] g_rgFreeLists = new InterfaceDispatchCache*[CID_MAX_CACHE_SIZE_LOG2 + 1];
        static readonly delegate*<void>[] g_rgDispatchStubs = new delegate*<void>[] {
            &RhpInterfaceDispatch1,
            &RhpInterfaceDispatch2,
            &RhpInterfaceDispatch4,
            &RhpInterfaceDispatch8,
            &RhpInterfaceDispatch16,
            &RhpInterfaceDispatch32,
            &RhpInterfaceDispatch64
        };

        // These are defined in "cid.asm" of Azerou.NativeLib.
        [DllImport("*")] extern static void RhpInterfaceDispatch1();
        [DllImport("*")] extern static void RhpInterfaceDispatch2();
        [DllImport("*")] extern static void RhpInterfaceDispatch4();
        [DllImport("*")] extern static void RhpInterfaceDispatch8();
        [DllImport("*")] extern static void RhpInterfaceDispatch16();
        [DllImport("*")] extern static void RhpInterfaceDispatch32();
        [DllImport("*")] extern static void RhpInterfaceDispatch64();

        // Helper method for updating an interface dispatch cache entry atomically. See comments by the usage of
        // this method for the details of why we need this. If a racing update is detected false is returned and the
        // update abandoned. This is necessary since it's not safe to update a valid cache entry (one with a non-NULL
        // m_pInstanceType field) outside of a GC.
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#L135
        static bool UpdateCacheEntryAtomically(InterfaceDispatchCacheEntry* pEntry,
                                               MethodTable* pInstanceType,
                                               void* pTargetCode)
        {
            return UpdatePointerPairAtomically(pEntry, pInstanceType, pTargetCode, true) == null;
        }

        // Helper function for updating two adjacent pointers (which are aligned on a double pointer-sized boundary)
        // atomically.
        //
        // This is used to update interface dispatch cache entries and also the stub/cache pair in
        // interface dispatch indirection cells. The cases have slightly different semantics: cache entry updates
        // (fFailOnNonNull == true) require that the existing values in the location are both NULL whereas indirection
        // cell updates have no such restriction. In both cases we'll try the update once; on failure we'll return the
        // new value of the second pointer and on success we'll the old value of the second pointer.
        //
        // This suits the semantics of both callers. For indirection cell updates the caller needs to know the address
        // of the cache that can now be scheduled for release and the cache pointer is the second one in the pair. For
        // cache entry updates the caller only needs a success/failure indication: on success the return value will be
        // NULL and on failure non-NULL.
        static void* UpdatePointerPairAtomically(void* pPairLocation,
                                                 void* pFirstPointer,
                                                 void* pSecondPointer,
                                                 bool fFailOnNonNull)
        {
            // The same comments apply to the AMD64 version. The CompareExchange looks a little different since the
            // API was refactored in terms of int64_t to avoid creating a 128-bit integer type.

            long* rgComparand = stackalloc long[2];
            if (!fFailOnNonNull) {
                rgComparand[0] = *(long*)pPairLocation;
                rgComparand[1] = *((long*)pPairLocation + 1);
            }

            byte bResult = Interlocked.CompareExchange((long*)pPairLocation, (long)pSecondPointer, (long)pFirstPointer, rgComparand);
            if (bResult == 1) {
                // Success, return old value of second pointer (rgComparand is updated by
                // PalInterlockedCompareExchange128 with the old pointer values in this case).
                return (void*)rgComparand[1];
            }

            // Failure, return the new second pointer value.
            return pSecondPointer;
        }

        [DllImport("*")]
        static extern void RhpVTableOffsetDispatch();

        // Map a cache size into a linear index.
        static uint CacheSizeToIndex(uint cCacheEntries)
        {
            switch (cCacheEntries) {
                case 1:
                    return 0;
                case 2:
                    return 1;
                case 4:
                    return 2;
                case 8:
                    return 3;
                case 16:
                    return 4;
                case 32:
                    return 5;
                case 64:
                    return 6;
                default:
                    Debug.Panic("CachedInterfaceDispatch::CacheSizeToIndex(): Unreachable code reached.");
                    return 6;
            }
        }

        static nuint AllocateCache(uint cCacheEntries, InterfaceDispatchCache* pExistingCache, DispatchCellInfo* pNewCellInfo, void** ppStub)
        {
            if (pNewCellInfo->CellType == DispatchCellType.VTableOffset) {
                *ppStub = (delegate*<void>)&RhpVTableOffsetDispatch;
                //ASSERT(!InterfaceDispatchCell::IsCache(pNewCellInfo->VTableOffset));
                return pNewCellInfo->VTableOffset;
            }

            //ASSERT((cCacheEntries >= 1) && (cCacheEntries <= CID_MAX_CACHE_SIZE));
            //ASSERT((pExistingCache == NULL) || (pExistingCache->m_cEntries < cCacheEntries));

            InterfaceDispatchCache* pCache = null;

            // Transform cache size back into a linear index.
            uint idxCacheSize = CacheSizeToIndex(cCacheEntries);

            // Attempt to allocate the head of the free list of the correct cache size.
            if (g_rgFreeLists[idxCacheSize] != null) {
                lock(g_sListLock) {
                    pCache = g_rgFreeLists[idxCacheSize];
                    if (pCache != null) {
                        g_rgFreeLists[idxCacheSize] = pCache->m_pNextFree;
                        //CID_COUNTER_INC(CacheReallocates);
                    }
                }
            }

            if (pCache == null) {
                // No luck with the free list, allocate the cache.
                pCache = (InterfaceDispatchCache*)Platform.Allocate(
                    (ulong)(sizeof(InterfaceDispatchCache) + (sizeof(InterfaceDispatchCacheEntry) * cCacheEntries))
                );

                if (pCache == null)
                    return 0;

                //CID_COUNTER_INC(CacheAllocates);
            }

            // We have a cache block, now initialize it.
            pCache->m_pNextFree = null;
            pCache->m_cEntries = cCacheEntries;
            pCache->m_cacheHeader.Initialize(pNewCellInfo);

            // Copy over entries from previous version of the cache (if any) and zero the rest.
            if (pExistingCache != null) {
                Platform.CopyMemory(
                    pCache->m_rgEntries,
                    pExistingCache->m_rgEntries,
                    (ulong)sizeof(InterfaceDispatchCacheEntry) * pExistingCache->m_cEntries
                );

                Platform.ZeroMemory(
                    &pCache->m_rgEntries[pExistingCache->m_cEntries],
                    (cCacheEntries - pExistingCache->m_cEntries) * (ulong)sizeof(InterfaceDispatchCacheEntry)
                );
            }
            else {
                Platform.ZeroMemory(
                    pCache->m_rgEntries,
                    cCacheEntries * (ulong)sizeof(InterfaceDispatchCacheEntry)
                );
            }

            // Pass back the stub the corresponds to this cache size.
            *ppStub = g_rgDispatchStubs[idxCacheSize];

            return (nuint)pCache;
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#L450
        static void* RhpUpdateDispatchCellCache(InterfaceDispatchCell* pCell, void* pTargetCode, MethodTable* pInstanceType, DispatchCellInfo* pNewCellInfo)
        {
            // Attempt to update the cache with this new mapping (if we have any cache at all, the initial state
            // is none).
            var pCache = (InterfaceDispatchCache*)pCell->GetCache();
            uint cOldCacheEntries = 0;
            if (pCache != null) {
                InterfaceDispatchCacheEntry* pCacheEntry = pCache->m_rgEntries;
                for (uint i = 0; i < pCache->m_cEntries; i++, pCacheEntry++) {
                    if (pCacheEntry->m_pInstanceType == null) {
                        if (UpdateCacheEntryAtomically(pCacheEntry, pInstanceType, pTargetCode))
                            return pTargetCode;
                    }
                }

                cOldCacheEntries = pCache->m_cEntries;
            }

            // Failed to update an existing cache, we need to allocate a new cache. The old one, if any, might
            // still be in use so we can't simply reclaim it. Instead we keep it around until the next GC at which
            // point we know no code is holding a reference to it. Particular cache sizes are associated with a
            // (globally shared) stub which implicitly knows the size of the cache.

            if (cOldCacheEntries == CID_MAX_CACHE_SIZE) {
                // We already reached the maximum cache size we wish to allocate. For now don't attempt to cache
                // the mapping we just did: there's no safe way to update the existing cache right now if it
                // doesn't have an empty entries. There are schemes that would let us do this at the next GC point
                // but it's not clear whether we should do this or re-tune the cache max size, we need to measure
                // this.
                //CID_COUNTER_INC(CacheSizeOverflows);
                return pTargetCode;
            }

            uint cNewCacheEntries = cOldCacheEntries != 0 ? cOldCacheEntries * 2 : 1;
            void* pStub;
            nuint newCacheValue = AllocateCache(cNewCacheEntries, pCache, pNewCellInfo, &pStub);
            if (newCacheValue == 0) {
                //CID_COUNTER_INC(CacheOutOfMemory);
                return pTargetCode;
            }

            if (InterfaceDispatchCell.IsCache(newCacheValue)) {
                pCache = (InterfaceDispatchCache*)newCacheValue;

                // Add entry to the first unused slot.
                InterfaceDispatchCacheEntry* pCacheEntry = &pCache->m_rgEntries[cOldCacheEntries];
                pCacheEntry->m_pInstanceType = pInstanceType;
                pCacheEntry->m_pTargetCode = pTargetCode;
            }

            // Publish the new cache by atomically updating both the cache and stub pointers in the indirection
            // cell. This returns us a cache to discard which may be NULL (no previous cache), the previous cache
            // value or the cache we just allocated (another thread performed an update first).
            InterfaceDispatchCache* pDiscardedCache = UpdateCellStubAndCache(pCell, pStub, (ushort)newCacheValue);
            if (pDiscardedCache != null)
                DiscardCache(pDiscardedCache);

            return (void*)pTargetCode;
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#L149
        // Helper method for updating an interface dispatch indirection cell's stub and cache pointer atomically.
        // Returns the value of the cache pointer that is not referenced by the cell after this operation. This can be
        // NULL on the initial cell update, the value of the old cache pointer or the value of the new cache pointer
        // supplied (in the case where another thread raced with us for the update and won). In any case, if the
        // returned pointer is non-NULL it represents a cache that should be scheduled for release.
        static InterfaceDispatchCache* UpdateCellStubAndCache(InterfaceDispatchCell* pCell,
                                                              void* pStub,
                                                              ushort newCacheValue)
        {
            //C_ASSERT(offsetof(InterfaceDispatchCell, m_pStub) == 0);
            //C_ASSERT(offsetof(InterfaceDispatchCell, m_pCache) == sizeof(void*));

            nuint oldCacheValue = (nuint)UpdatePointerPairAtomically(pCell, pStub, (void*)newCacheValue, false);

            if (InterfaceDispatchCell.IsCache(oldCacheValue)) {
                return (InterfaceDispatchCache*)oldCacheValue;
            }
            else {
                return null;
            }
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#L347
        // Discards a cache by adding it to a list of caches that may still be in use but will be made available for
        // re-allocation at the next GC.
        static void DiscardCache(InterfaceDispatchCache* pCache)
        {
            //CID_COUNTER_INC(CacheDiscards);

            //CrstHolder lh(&g_sListLock);

            lock(g_sListLock) {
#if ARCH_AMD64 || ARCH_ARM64
                // on AMD64 and ARM64, we can thread the list through the blocks directly
                pCache->m_pNextFree = g_pDiscardedCacheList;
                g_pDiscardedCacheList = pCache;
#else
#error CachedInterfaceDispatch.DiscardCache is not yet implemented for the current architecture.
#endif
            }
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/CachedInterfaceDispatch.cpp#L521
        static void* RhpSearchDispatchCellCache(InterfaceDispatchCell* pCell, MethodTable* pInstanceType)
        {
            // This function must be implemented in native code so that we do not take a GC while walking the cache
            var pCache = (InterfaceDispatchCache*)pCell->GetCache();
            if (pCache != null) {
                InterfaceDispatchCacheEntry* pCacheEntry = pCache->m_rgEntries;
                for (uint i = 0; i < pCache->m_cEntries; i++, pCacheEntry++)
                    if (pCacheEntry->m_pInstanceType == pInstanceType)
                        return pCacheEntry->m_pTargetCode;
            }

            return null;
        }
    }
}
