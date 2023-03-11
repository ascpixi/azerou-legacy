using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Azerou.Memory.Virtual
{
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

    /// <summary>
    /// Represents a page table. The page table is the lowest-level paging structure, and
    /// directly describes the pages.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Size = 512 * sizeof(ulong))]
    public unsafe struct PageTable
    {
        public PageTableEntry* Entries {
            get {
                fixed (PageTable* self = &this) {
                    return (PageTableEntry*)self;
                }
            }
        }


    }
}
