using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Azerou.Memory
{
    /// <summary>
    /// Represents a single entry in a page map.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PageMapEntry<T> where T : unmanaged
    {
        ulong v;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool GetBit(int b) => (v & (1u << b)) != 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void SetBit(uint b, bool value)
        {
            if (value) {
                v |= (b << 0);
            } else {
                v &= ~(b << 0);
            }
        }

        /// <summary>
        /// Whether this mapping is present and valid. If this is <see langword="false"/>,
        /// when the processor will try to access the virtual address that maps to this
        /// entry, a page fault will occur.
        /// </summary>
        public bool Present {
            get => GetBit(0);
            set => SetBit(0, value);
        }

        /// <summary>
        /// Whether write access is permitted to this page. If this is <see langword="false"/>,
        /// any writes performed to the pages that this entry refers to will result in a page fault.
        /// </summary>
        public bool Writeable {
            get => GetBit(1);
            set => SetBit(1, value);
        }

        /// <summary>
        /// Whether user-mode (unprivilidged) code can access this page.
        /// </summary>
        public bool AccessibleByUsermode {
            get => GetBit(2);
            set => SetBit(2, value);
        }

        /// <summary>
        /// Controls the caching strategy. If <see langword="true"/>, write-through is used,
        /// which means that writes to the page get to RAM sooner. This may prove useful for
        /// audio buffers and graphical framebuffers. If <see langword="false"/>, write-back
        /// is used, which is appropriate for more general use-cases.
        /// </summary>
        public bool WriteThrough {
            get => GetBit(3);
            set => SetBit(3, value);
        }

        /// <summary>
        /// Whether the pages represented by this entry should not be cached.
        /// </summary>
        public bool DisableCache {
            get => GetBit(4);
            set => SetBit(4, value);
        }

        /// <summary>
        /// Set by the MMU (Memory Management Unit) of the CPU when the entry is accessed.
        /// Needs to be cleared by the operating system.
        /// </summary>
        public bool Accessed {
            get => GetBit(5);
            set => SetBit(5, value);
        }

        //public bool PageSize {
        //    get => GetBit(7);
        //    set => SetBit(7, value);
        //}

        /// <summary>
        /// The physical address of the next paging structure in the hierarchy. The value is
        /// 4KiB aligned; the alignment of address assignments to this property is enforced by
        /// discarding the last bits. The top 24 bits of the address are discarded, making the
        /// value a 48-bit address.
        /// </summary>
        public ulong PhysicalAddress {
            get => v & ~(0b11111_1_111111UL | (0b1_11111111111_111111111111UL << 40));
            set {
                // Remove the old physical address.
                v &= 0b11111_1_111111UL | (0b1_11111111111_111111111111UL << 40);

                // Sanitize the given value; make sure it's 4KiB aligned and doesn't have
                // anything in the reserved values.
                value &= ~(0b11111_1_111111UL | (0b1_11111111111_111111111111UL << 40));

                // Apply the new, sanitized address.
                v |= value;
            }
        }

        /// <summary>
        /// If supported by the CPU, when this property is set to <see langword="true"/>,
        /// instruction fetches are not allowed from the region controlled by this entry.
        /// </summary>
        public bool ExecuteDisable {
            get => GetBit(63);
            set => SetBit(63, value);
        }
    }

    /// <summary>
    /// Represents a level-4 page map.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Size = 512 * sizeof(ulong))]
    public unsafe struct PageMapL4
    {
        public PageMapEntry<PageDPTable>* Entries {
            get {
                fixed(PageMapL4* self = &this) {
                    return (PageMapEntry<PageDPTable>*)self;
                }
            }
        }
    }

    /// <summary>
    /// Represents a level-3 page directory pointer table map.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Size = 512 * sizeof(ulong))]
    public unsafe struct PageDPTable
    {
        public PageMapEntry<PageDirectory>* Entries {
            get {
                fixed (PageDPTable* self = &this) {
                    return (PageMapEntry<PageDirectory>*)self;
                }
            }
        }
    }

    /// <summary>
    /// Represents a level-2 page directory map.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Size = 512 * sizeof(ulong))]
    public unsafe struct PageDirectory
    {
        public PageMapEntry<PageTable>* Entries {
            get {
                fixed (PageDirectory* self = &this) {
                    return (PageMapEntry<PageTable>*)self;
                }
            }
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PageTableEntry
    {

    }

    /// <summary>
    /// Represents a page table. The page table is the lowest-level paging structure, and
    /// directly describes the pages.
    /// </summary>
    public unsafe struct PageTable
    {
        ulong v;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool GetBit(int b) => (v & (1u << b)) != 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void SetBit(uint b, bool value)
        {
            if (value) {
                v |= (b << 0);
            } else {
                v &= ~(b << 0);
            }
        }

        /// <summary>
        /// Whether this mapping is present and valid. If this is <see langword="false"/>,
        /// when the processor will try to access the virtual address that maps to this
        /// entry, a page fault will occur.
        /// </summary>
        public bool Present {
            get => GetBit(0);
            set => SetBit(0, value);
        }

        /// <summary>
        /// Whether write access is permitted to this page. If this is <see langword="false"/>,
        /// any writes performed to the pages that this entry refers to will result in a page fault.
        /// </summary>
        public bool Writeable {
            get => GetBit(1);
            set => SetBit(1, value);
        }

        /// <summary>
        /// Whether user-mode (unprivilidged) code can access this page.
        /// </summary>
        public bool AccessibleByUsermode {
            get => GetBit(2);
            set => SetBit(2, value);
        }

        /// <summary>
        /// Controls the caching strategy. If <see langword="true"/>, write-through is used,
        /// which means that writes to the page get to RAM sooner. This may prove useful for
        /// audio buffers and graphical framebuffers. If <see langword="false"/>, write-back
        /// is used, which is appropriate for more general use-cases.
        /// </summary>
        public bool WriteThrough {
            get => GetBit(3);
            set => SetBit(3, value);
        }

        /// <summary>
        /// Whether the page represented by this entry should not be cached.
        /// </summary>
        public bool DisableCache {
            get => GetBit(4);
            set => SetBit(4, value);
        }

        /// <summary>
        /// Set by the MMU (Memory Management Unit) of the CPU when the entry is accessed.
        /// Needs to be cleared by the operating system.
        /// </summary>
        public bool Accessed {
            get => GetBit(5);
            set => SetBit(5, value);
        }

        /// <summary>
        /// Set by the MMU (Memory Management Unit) of the CPU when the page represented by
        /// this entry is written to. Needs to be cleared by the operating system.
        /// </summary>
        public bool Dirty {
            get => GetBit(6);
            set => SetBit(6, value);
        }

        public bool UsePageAttributeTable {
            get => GetBit(7);
            set => SetBit(7, value);
        }

        public bool IsGlobal {
            get => GetBit(8);
            set => SetBit(8, value);
        }


    }
}
