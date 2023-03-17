using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Hardware
{
    /// <summary>
    /// Manages the Advanced Programmable Interrupt Controller.
    /// </summary>
    public static class APIC
    {
        public static void Initialize()
        {
            var info = CPU.GetInformation(CPUIDFunction.InfoAndFeatures);
            if((info.EDX & (1 << 9)) == 0) {
                throw new NotSupportedException("The APIC is not supported on this system.");
            }
        }
    }
}
