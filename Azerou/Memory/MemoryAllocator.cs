using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory
{
    /// <summary>
    /// Manages kernel memory allocation.
    /// </summary>
    public unsafe static class MemoryAllocator
    {
        static Slab* slabMetadata;
        static Slab* slabList;
        static nuint heapStart = 0;

        /// <summary>
        /// The address at which the heap begins.
        /// </summary>
        public static nuint HeapStart => heapStart;

        const uint SlabSize = 0x1000;

        struct SlabEntry
        {
            public SlabEntry* Next;
        }

        struct Slab
        {
            public Slab* NextSlab;
            public SlabEntry* FreeList;
            public ulong SlabStart;
            public ushort Size;

            public void Initialize(ulong slabStart, ushort size)
            {
                NextSlab = null;
                SlabStart = slabStart;
                Size = size;

                // TODO: map page here
                Platform.ZeroMemory((void*)slabStart, SlabSize);

                uint numEntries = (SlabSize / size) - 1;
                FreeList = (SlabEntry*)slabStart;

                var current = FreeList;
                for (uint i = 1; i < numEntries; i++) {
                    current->Next = (SlabEntry*)(slabStart + (i * size));
                    current = current->Next;
                }
            }

            public bool Allocate(uint size, ref ulong newLocation)
            {
                if(Size != size || FreeList == null)
                    return false;

                newLocation = (ulong)FreeList;
                FreeList = FreeList->Next;
                return true;
            }

            public bool Free(ulong location)
            {
                if (location < SlabStart || location >= SlabStart + SlabSize)
                    return false;

                var newEntry = (SlabEntry*)location;
                newEntry->Next = FreeList;
                FreeList = newEntry;
                return true;
            }
        }

        static Slab* AllocateSlabMeta(ulong slabStart)
        {
            Slab slabMetadata = default;
            slabMetadata.Initialize(slabStart, (ushort)sizeof(Slab));

            ulong slabLocation = 0;
            bool didAlloc = slabMetadata.Allocate((uint)sizeof(Slab), ref slabLocation);

            if(!didAlloc || slabStart != slabLocation) {
                // error!
            }

            var newSlabMeta = (Slab*)slabLocation;
            *newSlabMeta = slabMetadata;
            return newSlabMeta;
        }

        static void InitializeSlabAllocator(nuint memStart)
        {
            heapStart = memStart;
            slabList = null;

            slabMetadata = AllocateSlabMeta(memStart);
            heapStart += SlabSize;
        }

        public static unsafe void ObjectFree(void* ptr)
        {
            if(ptr == null) return;

            ulong loc = (ulong)ptr;
            for (Slab* slab = slabList; slab != null; slab = slab->NextSlab) {
                if(slab->Free(loc)) {
                    return;
                }
            }
        }

        public static unsafe void* ObjectAllocate(uint size)
        {
            if(size > SlabSize) {
                // error!
                return null;
            }

            ulong newLocation = 0;

            var slab = slabList;
            for (; slab != null; slab = slab->NextSlab) {
                if(slab->Allocate(size, ref newLocation)) {
                    return (void*)newLocation;
                }
            }

            // We need to allocate a new slab.
            ulong slabLocation = 0;
            bool didAlloc = slabMetadata->Allocate((uint)sizeof(Slab), ref slabLocation);

            if(!didAlloc) {
                // Metadata is full - allocate a new metadata slab
                slabMetadata = AllocateSlabMeta(heapStart);
                heapStart += SlabSize;
                slabMetadata->Allocate((uint)sizeof(Slab), ref slabLocation);
            }

            var newSlab = (Slab*)slabLocation;
            newSlab->Initialize(heapStart, (ushort)size);
            heapStart += SlabSize;
            newSlab->NextSlab = slabList;
            slabList = newSlab;

            // Now, allocate the block of memory inside the new slab
            newSlab->Allocate(size, ref newLocation);
            return (void*)newLocation;
        }

        /// <summary>
        /// Allocates the given amount of bytes on the heap, and returns
        /// the pointer to the first byte of the allocated region.
        /// </summary>
        /// <param name="size">The amount of bytes to allocate.</param>
        public static unsafe void* Allocate(ulong size)
        {
            return ObjectAllocate((uint)size);
        }

        /// <summary>
        /// Marks a previously allocated heap memory region as unused.
        /// </summary>
        /// <param name="ptr">The pointer to the region of memory to free.</param>
        public static unsafe void Free(void* ptr)
        {
            ObjectFree(ptr);
        }
    }
}
