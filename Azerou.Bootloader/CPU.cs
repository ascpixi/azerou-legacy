using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Bootloader
{
    /// <summary>
    /// Manages the CPU.
    /// </summary>
    internal static class CPU
    {
        [DllImport("*")] static extern bool x86_supports_cpuid(); // x86.asm
        [DllImport("*")] static extern unsafe void x86_cpuid(uint eax, uint ecx, CPUIDInfo* info); // x86.asm
        [DllImport("*")] static extern void init_fpu(); // fmath.asm

        /// <summary>
        /// Whether the CPU that's currently executing this method supports the <c>CPUID</c> instruction.
        /// </summary>
        public static bool SupportsCPUID => x86_supports_cpuid();

        /// <summary>
        /// Returns the output for the given CPUID function for the running processor.
        /// </summary>
        /// <param name="function">The value of the EAX register.</param>
        /// <param name="argument">The value of the ECX register.</param>
        /// <returns>The information returned by the CPU.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe CPUIDInfo GetInformation(CPUIDFunction function, uint argument = 0)
        {
            var info = new CPUIDInfo();
            x86_cpuid((uint)function, argument, &info);
            return info;
        }

        /// <summary>
        /// Initializes the FPU (floating-point unit) and all required
        /// SIMD extensions (such as SSE/SSE2).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void InitializeFPU() => init_fpu();
    }

    /// <summary>
    /// Represents the value for the <c>EAX</c> register that dictates the
    /// behavior of the <c>CPUID</c> instruction.
    /// </summary>
    public enum CPUIDFunction : uint
    {
        /// <summary>
        /// Returns the CPU's manufacturer ID string – a twelve-character ASCII string stored in EBX, EDX, ECX (in that order). The highest basic calling parameter (largest value that EAX can be set to before calling CPUID) is returned in EAX.
        /// </summary>
        HighestFunctionAndManufacturerID = 0,

        /// <summary>
        /// Returns the CPU's stepping, model, and family information in register EAX (also called the signature of a CPU), feature flags in registers EDX and ECX, and additional feature info in register EBX.
        /// </summary>
        InfoAndFeatures = 1,

        /// <summary>
        /// Returns a list of descriptors indicating cache and TLB capabilities in EAX, EBX, ECX and EDX registers.
        /// </summary>
        CacheAndTLBDescriptorInfo = 2,

        /// <summary>
        /// Returns the processor's serial number. The processor serial number was introduced on Intel Pentium III, but due to privacy concerns, this feature is no longer implemented on later models (the PSN feature bit is always cleared). Transmeta's Efficeon and Crusoe processors also provide this feature. AMD CPUs however, do not implement this feature in any CPU models.
        /// </summary>
        SerialNumber = 3,

        /// <summary>
        /// Intrinsic to Intel CPUs. See https://en.wikipedia.org/wiki/CPUID#EAX=4_and_EAX=Bh:_Intel_thread/core_and_cache_topology
        /// for more information.
        /// </summary>
        IntelThreadCoreCacheTopology = 4,

        /// <summary>
        /// Returns information about the thermal and power management capabilities of the CPU.
        /// </summary>
        ThermalAndPowerManagement = 6,

        /// <summary>
        /// Returns extended feature flags in EBX, ECX, and EDX. Returns the maximum ECX value for EAX=7 in EAX.
        /// </summary>
        ExtendedFeatures = 7,

        // https://en.wikipedia.org/wiki/CPUID#EAX=0Dh,_ECX=1
        ExtendedFeatures0Dh = 0x0D,

        // https://en.wikipedia.org/wiki/CPUID#EAX=12h,_ECX=0:_SGX_Leaf_Functions
        SGXLeafFunctions = 0x12,

        /// <summary>
        /// Returns whether the CPU supports the <c>ptwrite</c> instruction.
        /// </summary>
        SupportsProcessorTracePacket = 0x14,

        /// <summary>
        /// Returns information about the CPUs key locker capabilities.
        /// </summary>
        AESKeyLockerFeatures = 0x19,

        /// <summary>
        /// The hypervisor ID is returned in EBX, ECX, and EDX.
        /// </summary>
        HypervisorID = 0x40000000,

        /// <summary>
        /// The highest calling parameter is returned in EAX.
        /// </summary>
        HighestExtendedFunctionImplemented = 0x80000000,

        /// <summary>
        /// Returns extended feature flags in EDX and ECX. Bits 0 through 9, 12 through 17, 23, and 24 of EDX are duplicates of EDX from the EAX=1 leaf.
        /// </summary>
        ExtendedInfoAndFeatures = 0x80000001,

        /// <summary>
        /// Return the processor brand string in EAX, EBX, ECX and EDX. CPUID must be issued with each parameter in sequence to get the entire 48-byte null-terminated ASCII processor brand string.[29] It is necessary to check whether the feature is present in the CPU by issuing CPUID with EAX = 80000000h first and checking if the returned value is not less than 80000004h.
        /// </summary>
        ProcessorBrandString = 0x80000002, // up to 0x80000004

        /// <summary>
        /// This function contains the processor’s L1 cache and TLB characteristics.
        /// </summary>
        L1CacheAndTLBIdentifiers = 0x80000005,

        /// <summary>
        /// Returns details of the L2 cache in ECX, including the line size in bytes (Bits 07 - 00), type of associativity (encoded by a 4 bits field; Bits 15 - 12) and the cache size in KB (Bits 31 - 16).
        /// </summary>
        ExtendedL2CacheFeatures = 0x80000006,

        /// <summary>
        /// This function provides advanced power management feature identifiers. EDX bit 8 indicates support for invariant TSC.
        /// </summary>
        AdvancedPowerManagementInfo = 0x80000007,

        /// <summary>
        /// EDX provides information specific to RDPRU (the maximum register identifier allowed) in 31-16. The current number as of Zen 2 is 1 for MPERF and APERF.
        /// </summary>
        VirtualAndPhysicalAddressSizes = 0x80000008,

        EncryptedMemoryCapabilities = 0x8000001F,
        ExtendedFeatureIdentification2 = 0x80000021,

        /// <summary>
        /// Several AMD CPU models will, for CPUID with EAX=8FFFFFFFh, return an Easter Egg string in EAX, EBX, ECX and EDX.
        /// <br></br><br></br>
        /// Known Easter Egg strings include:
        /// <list type="bullet">
        ///     <item><b>AMD K6: </b> <c>NexGen‍erationAMD</c></item>
        ///     <item><b>AMD K8: </b> <c>IT'S HAMMER TIME</c></item>
        ///     <item><b>AMD Jaguar: </b> <c>HELLO KITTY! ^-^</c></item>
        /// </list>
        /// </summary>
        // extremely important function to document - never remove this.
        AMDEasterEgg = 0x8FFFFFFF
    }

    /// <summary>
    /// Represents the state of the EAX, EBX, ECX and EDX registers after executing
    /// a <c>CPUID</c> instruction. Provides parsing functionality.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CPUIDInfo
    {
        public uint EAX; // 0
        public uint EBX; // 4
        public uint ECX; // 8
        public uint EDX; // 12

        /// <summary>
        /// Interprets this <see cref="CPUIDInfo"/> structure as a brand string.
        /// An brand string is a 12-character ASCII string that can be returned by
        /// e.g. <see cref="CPUIDFunction.HighestFunctionAndManufacturerID"/>.
        /// </summary>
        /// <returns>The structure, interpreted as a 12-character string.</returns>
        public unsafe string ToBrandString()
        {
            // EBX, EDX, ECX
            char* buffer = stackalloc char[12];
            uint* buffer32 = (uint*)buffer;
            *buffer32++ = EBX;
            *buffer32++ = EDX;
            *buffer32 = ECX;
            return new string(buffer, 0, 12);
        }

        /// <summary>
        /// Interprets this <see cref="CPUIDInfo"/> structure as an ID string.
        /// An ID string is a 12-character ASCII string that can be returned by
        /// e.g. <see cref="CPUIDFunction.HypervisorID"/>.
        /// </summary>
        /// <returns>The structure, interpreted as a 12-character string.</returns>
        public unsafe string ToIDString()
        {
            // EBX, ECX, EDX
            char* buffer = stackalloc char[12];
            uint* buffer32 = (uint*)buffer;
            *buffer32++ = EBX;
            *buffer32++ = ECX;
            *buffer32 = EDX;
            return new string(buffer, 0, 12);
        }

        public override string ToString()
            => "(CPUID: EAX=" + EAX.ToHexString() + ", EBX=" + EBX.ToHexString() + ", ECX=" + ECX.ToHexString() + ", EDX=" + EDX.ToHexString() + ")";

        /// <summary>
        /// The highest basic calling parameter (largest value that EAX can be set to before calling CPUID).
        /// Only valid for <see cref="CPUIDFunction.HighestFunctionAndManufacturerID"/>.
        /// </summary>
        public uint HighestCallingParameter => EAX;

        /// <summary>
        /// Whether the CPU contains an FPU and supports x87. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool HasFPU => (EDX & (1 << 0)) != 0;

        /// <summary>
        /// Whether the CPU supports Page Size Extension, which allows for pages larger than the traditional 4 KiB size. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsPSE => (EDX & (1 << 3)) != 0;

        /// <summary>
        /// Whether the CPU supports Physical Address Extension, which allows the CPU to access more than 4GiB of memory. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsPAE => (EDX & (1 << 6)) != 0;

        /// <summary>
        /// Whether the CPU supports SSE. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSE => (EDX & (1 << 25)) != 0;

        /// <summary>
        /// Whether the CPU supports SSE2. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSE2 => (EDX & (1 << 26)) != 0;

        /// <summary>
        /// Whether the CPU supports SSE3. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSE3 => (ECX & (1 << 0)) != 0;

        /// <summary>
        /// Whether the CPU supports Supplemental SSE3. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSSE3 => (ECX & (1 << 9)) != 0;

        /// <summary>
        /// Whether the CPU supports SSE4.1. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSE4_1 => (ECX & (1 << 19)) != 0;

        /// <summary>
        /// Whether the CPU supports SSE4.2. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsSSE4_2 => (ECX & (1 << 20)) != 0;

        /// <summary>
        /// Whether the CPU supports AVX. Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsAVX => (ECX & (1 << 28)) != 0;

        /// <summary>
        /// Whether the CPU has an onboard Advanced Programmable Interrupt Controller (APIC). Only valid for <see cref="CPUIDFunction.InfoAndFeatures"/>.
        /// </summary>
        public bool SupportsAPIC => (EDX & (1 << 9)) != 0;

        // TODO: high function params
    }
}
