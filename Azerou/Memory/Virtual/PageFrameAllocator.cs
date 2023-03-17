using System;

namespace Azerou.Memory.Virtual
{
    /// <summary>
    /// Allocates fixed-size page frames.
    /// </summary>
    public unsafe static class PageFrameAllocator
    {
        // The Azerou page frame allocator.
        //      The PFA is responsible for allocating fixed blocks of
        //      4KiB, that then can be mapped to different virtual addresses.
        //      Each free, unused page stores information about the next free
        //      page in the chain, which avoids allocations. The first page of
        //      the first memory region is always used to store the memory region
        //      information.

        static PageFrame* freePages;     // Current free pages
        static MemoryRegion* regions;    // A pointer to the conventional memory region array
        static ulong currentRegion;      // The region to use for fresh pages
        static ulong regionCount;        // The amount of regions available
        static ulong amountOfFreePages;  // The amount of elements in the freePages linked list
        static nuint heapHead;           // The next fresh page address. A "fresh" page is a page that has never been accessed before.

        const uint FreePageReserveCount = 32;
        const uint PageSize = 4096;
        const uint MaximumRegionCount = PageSize / MemoryRegion.SizeOf;

        // TODO: test this
        // TODO: proper double-free handling

        /// <summary>
        /// Represents a region of usable conventional memory.
        /// </summary>
        struct MemoryRegion
        {
            /// <summary>
            /// The physical memory address of the start of the region.
            /// </summary>
            public nuint PhysicalStart;

            /// <summary>
            /// The physical memory address of the end of the region.
            /// </summary>
            public nuint PhysicalEnd;

            // sizeof(MemoryRegion) isn't constant because of the safety rules C# imposes
            public const uint SizeOf = sizeof(ulong) + sizeof(ulong);
        }

        /// <summary>
        /// Represents a free page frame. The first bytes of free, unused pages
        /// are overwritten with the data of this structure, meaning allocations
        /// are avoided, as the page frame descriptors *are* the pages.
        /// </summary>
        struct PageFrame
        {
            /// <summary>
            /// The next free page frame.
            /// </summary>
            public PageFrame* Next;
        }

        /// <summary>
        /// Adds a region of usable physical memory.
        /// </summary>
        /// <param name="startPhysAddr">The starting physical address of the region.</param>
        /// <param name="amtOfPages">The amount of 4KiB pages the region spans.</param>
        public static void AddMemoryRegion(nuint startPhysAddr, nuint amtOfPages)
        {
            if (amtOfPages == 0) {
                return;
            }

            if (regions == null) {
                // If this is the first region, use the first page as the buffer that will
                // store the conventional memory regions.
                var memoryRegionStorage = Paging.MapIdentityKernel(startPhysAddr);
                regions = (MemoryRegion*)memoryRegionStorage;

                regions->PhysicalStart = startPhysAddr;
                regions->PhysicalEnd = startPhysAddr + (amtOfPages * PageSize);
                currentRegion = 0;
                regionCount = 1;

                // heapHead represents the address of the next page we should return
                // with AllocatePage; we skip the memory region page
                heapHead = startPhysAddr + PageSize;

                // Make sure we have at least FreePageReserveCount free pages that are
                // ready to be allocated. This will also initialize freePages.
                EnsurePageCount(FreePageReserveCount);
            } else {
                if (regionCount > PageSize / (ulong)sizeof(MemoryRegion)) {
                    // We should be able to allocate an exception at this point, since we definetly
                    // have enough memory regions, and the allocator should be functioning properly,
                    // as it can allocate a page to the kernel heap.
                    throw new InvalidOperationException("Cannot register more regions; an additional allocation would go over the page boundary (4KiB).");
                }

                regions[regionCount] = new MemoryRegion()
                {
                    PhysicalStart = startPhysAddr,
                    PhysicalEnd = startPhysAddr + (amtOfPages * PageSize)
                };

                regionCount++;
            }
        }

        /// <summary>
        /// Returns the virtual address next unused 4KiB page. The returned
        /// virtual address is in the kernel's virtual address space.
        /// </summary>
        public static void* AllocatePage()
        {
            var page = freePages;
            freePages = freePages->Next;
            amountOfFreePages--;

            EnsurePageCount(FreePageReserveCount);
            return page;
        }

        /// <summary>
        /// Marks a page as unused by its kernel address-space virtual address.
        /// Such an address can be retrieved from a physical address using
        /// <see cref="Paging.MapIdentityKernel(nuint)"/>.
        /// </summary>
        /// <param name="virtualAddress">The virtual address of the page, in the kernel higher-half virtual address space.</param>
        public static void FreePage(void* virtualAddress)
        {
            RegisterPageAsFree((PageFrame*)virtualAddress);
        }

        /// <summary>
        /// Frees the page that the specified kernel address-space virtual address
        /// belongs to. If the address is guaranteed to point to the start of the page
        /// (is 4KiB aligned), <see cref="FreePage(void*)"/> is recommended instead.
        /// </summary>
        /// <param name="virtualAddress">The virtual address whose page should be freed.</param>
        public static void FreePageOf(void* virtualAddress)
        {
            nuint vaddr = (nuint)virtualAddress;

            // Discard the last 12 bits of the address (which is the page offset)
            // in order to make it point to the top of the page (page offset 0).
            FreePage((void*)(vaddr & ~0xFFFu));
        }

        static void EnsurePageCount(uint n)
        {
            while (amountOfFreePages < n) {
                PushFreshPage();
            }
        }

        static void RegisterPageAsFree(PageFrame* page)
        {
            page->Next = freePages;
            freePages = page;
            amountOfFreePages++;
        }

        static void PushFreshPage()
        {
            if (heapHead > regions[currentRegion].PhysicalEnd) {
                // We have reached the end of the current memory region. Go to the next one.
                currentRegion++;
                // TODO: Check for array index access. If we go over the length, we have ran out of memory
                heapHead = regions[currentRegion].PhysicalStart;
            }

            // Map the page into the kernel virtual address space, so that we can
            // read from and write to it. This is required, as the page itself stores
            // its descriptor. Allocated pages stay mapped.
            var page = Paging.MapIdentityKernel(heapHead);
            RegisterPageAsFree((PageFrame*)page);

            heapHead += PageSize;
        }
    }
}
