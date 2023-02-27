using System;
using System.Collections.Generic;

namespace Azerou.Bootloader
{
    internal static class Virtualization
    {
        /// <summary>
        /// Determines whether the OS is virtualized and ran under a hypervisor. 
        /// </summary>
        /// <returns><see langword="true"/> if a hypervisor is present; otherwise, <see langword="false"/>.</returns>
        public static bool IsVirtualized()
        {
            var info = CPU.GetInformation(CPUIDFunction.InfoAndFeatures);
            return (info.ECX & ~(1 << 31)) != 0;
        }

        /// <summary>
        /// Determines whether the operating system is running under a virtual machine (VM).
        /// </summary>
        public static HypervisorID GetHypervisor()
        {
            // Bochs doesn't expose any hypervisor information, nor does it set the hypervisor bit.
            // This will only work if Bochs is compiled with ENABLE_PORT_E9_HACK.
            // Any other methods of detecting Bochs aren't reliable.
            if (IOPort.Read8(0xE9) == 0xE9)
                return HypervisorID.Bochs;

            if (!IsVirtualized())
                return HypervisorID.UnknownOrNone;

            // Comformant hypervisors should guarantee CPUID leaves 0x40000000 and 0x40000001 are available.

            var hvInfo = CPU.GetInformation(CPUIDFunction.HypervisorID);

            switch (hvInfo.ToIDString()) {
                case "TCGTCGTCGTCG":
                    return HypervisorID.QEMU;
                case "KVMKVMKVM\0\0\0":
                case " KVMKVMKVM  ":
                    return HypervisorID.KVM;
                case "VMwareVMware":
                    return HypervisorID.VMWare;
                case "VBoxVBoxVBox":
                    return HypervisorID.VirtualBox;
                case "XenVMMXenVMM":
                    return HypervisorID.Xen;
                case "Microsoft Hv":
                    return HypervisorID.HyperV;
                case " prl hyperv ":
                case " lrpepyh vr ":
                    return HypervisorID.Parallels;
                case "byhve byhve ":
                    return HypervisorID.Byhve;
                case " QNXQVMBSQG ":
                    return HypervisorID.QNX;
                case "ACRNACRNACRN":
                    return HypervisorID.ACRN;
            }

            return HypervisorID.UnknownOrNone;
        }
    
        /// <summary>
        /// Gets the name of the specified hypervisor.
        /// </summary>
        /// <param name="hypervisor">The hypervisor to get the display name of.</param>
        /// <returns>The name of the hypervisor, or <see langword="null"/> if <paramref name="hypervisor"/> is <see cref="HypervisorID.UnknownOrNone"/>.</returns>
        public static string? GetNameOfHypervisor(HypervisorID hypervisor)
        {
            return hypervisor switch
            {
                HypervisorID.UnknownOrNone => null,
                HypervisorID.QEMU => "QEMU",
                HypervisorID.KVM => "KVM",
                HypervisorID.VMWare => "VMWare",
                HypervisorID.VirtualBox => "VirtualBox",
                HypervisorID.Xen => "Xen",
                HypervisorID.HyperV => "HyperV",
                HypervisorID.Parallels => "Parallels",
                HypervisorID.Byhve => "Byhve",
                HypervisorID.QNX => "QNX",
                HypervisorID.ACRN => "ACRN",
                HypervisorID.Bochs => "Bochs",
                _ => null,
            };
        }
    }

    /// <summary>
    /// Represents the internal IDs of known hypervisors.
    /// </summary>
    enum HypervisorID
    {
        UnknownOrNone,
        QEMU,
        KVM,
        VMWare,
        VirtualBox,
        Xen,
        HyperV,
        Parallels,
        Byhve,
        QNX,
        ACRN,
        Bochs, // not defined by CPUID
    }
}
