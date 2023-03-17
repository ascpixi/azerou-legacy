using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Memory.Virtual
{
    /// <summary>
    /// Represents an entry of a page table, that maps a single
    /// virtual 4KiB page to a physical address.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PageTableEntry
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
