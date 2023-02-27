using System;
using System.Collections.Generic;

namespace Azerou.Common.PE
{
    /// <summary>
    /// Specifies the CPU type for a PE image.
    /// </summary>
    internal enum PEMachineType : ushort
    {
        /// <summary>
        /// The content of this field is assumed to be applicable to any machine type
        /// </summary>
        Unknown = 0x0,
        MatsushitaAM33 = 0x1d3,
        AMD64 = 0x8664,
        ARM = 0x1c0,
        ARM64 = 0xaa64,
        ARMThumb2 = 0x1c4,
        EFIByteCode = 0xebc,
        I386 = 0x14c,
        IA64 = 0x200,
        LoongArch32 = 0x6232,
        LoongArch64 = 0x6264,
        MitsubishiM32R = 0x9041,
        MIPS16 = 0x266,
        MIPSWithFPU = 0x366,
        MIPS16WithFPU = 0x466,
        PowerPC = 0x1f0,
        PowerPCWithFloatingPoint = 0x1f1,
        R4000 = 0x166,
        RISCV32 = 0x5032,
        RISCV64 = 0x5064,
        RISCV128 = 0x5128,
        HitachiSH3 = 0x1a2,
        HitachiSH3DSP = 0x1a3,
        HitachiSH4 = 0x1a6,
        HitachiSH5 = 0x1a8,
        Thumb = 0x1c2,
        MIPSWCEv2 = 0x169,
    }
}
