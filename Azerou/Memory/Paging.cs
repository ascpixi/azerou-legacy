using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory
{
    public static class Paging
    {
        /// <summary>
        /// The starting address of the lower half part of the virtual
        /// address space. This is also known as the user-space virtual
        /// memory begin address.
        /// </summary>
        public const ulong LowerHalfStart = 0x0000000000000000;

        /// <summary>
        /// The ending address of the lower part of the virtual
        /// address space.
        /// </summary>
        public const ulong LowerHalfEnd = 0x0000800000000000;

        // ...non-canonical addresses in between...

        /// <summary>
        /// The starting address of the higher half part of the virtual
        /// address space. This is also known as the kernel-space virtual
        /// memory begin address.
        /// </summary>
        public const ulong HigherHalf = 0xFFFF800000000000;

        /// <summary>
        /// The ending address of the higher half part of the virtual
        /// address space.
        /// </summary>
        public const ulong HigherHalfEnd = 0xFFFFFFFFFFFFFFFF;

        /// <summary>
        /// Maps a physical address to a virtual address, performing a
        /// <c>y = <paramref name="physicalAddress"/> + n</c> mapping,
        /// where <c>y</c> is the virtual address, and <c>n</c> is the
        /// kernel image base.
        /// </summary>
        /// <returns>
        /// The virtual address that maps to the physical address.
        /// The address can then be used to access the data from the kernel.
        /// </returns>
        public unsafe static void* MapIdentityKernel(nuint physicalAddress)
        {
            // TODO: implement
        }
    }
}
