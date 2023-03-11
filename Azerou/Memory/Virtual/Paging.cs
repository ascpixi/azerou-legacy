using Azerou.Debugging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.Virtual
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
        /// Also known as <c>MAXPHYADDR</c> (or simply <c>M</c> in figures/tables) in
        /// the Intel Software Development Manual. Determines the amount of bits per
        /// physical address in paging structures.
        /// </summary>
        public static uint MaxPhysicalAddressBits = 36;

        public static uint 

        /// <summary>
        /// Initializes paging.
        /// </summary>
        public static void Initialize()
        {
            // NOTE: We can technically check whether the CPU supports extended CPUID functions,
            //       however, I cannot think of a single 64-bit CPU that does not.
            var extendedMax = CPU.GetInformation(CPUIDFunction.HighestExtendedFunctionImplemented);
            if(extendedMax.EAX >= (uint)CPUIDFunction.VirtualAndPhysicalAddressSizes) {
                // "EAX[7:0] reports the physical-address width supported by the processor."
                var info = CPU.GetInformation(CPUIDFunction.VirtualAndPhysicalAddressSizes);
                MaxPhysicalAddressBits = info.EAX | 0xFF;
            } else {
                // The CPU doesn't provide this information. The Intel SDM says:
                //     "(For processors that do not support CPUID function 80000008H,
                //      the width is generally 36 if CPUID.01H: EDX.PAE[bit 6] = 1 and
                //      32 otherwise."
                // PAE is required to switch to long mode. As Azerou is a 64-bit operating
                // system, there is no need if its enabled.
                Logger.Kernel.LogWarning("The CPU does not provide physical-address width information. Assuming 36 bits.");
                MaxPhysicalAddressBits = 36;
            }
        }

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
