using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Hardware
{
    internal static class CPUExceptions
    {
        // CPU exception handlers cannot use XMM registers, as set in the
        // Interrupts.Initialize method.
        public static void HandleDivideByZero()
        {

        }

        public static void HandleDebugException()
        {

        }

        public static void HandleNMI()
        {

        }

        public static void HandleBreakpoint()
        {

        }

        public static void HandleOverflow()
        {

        }

        public static void HandleBoundRangeExceeded()
        {

        }

        public static void HandleInvalidOpCode()
        {

        }

        public static void HandleDeviceNotAvailable()
        {

        }

        public static void HandleDoubleFault(ulong errorCode)
        {

        }

        public static void HandleInvalidTSS(ulong errorCode)
        {

        }

        public static void HandleSegmentNotPresent(ulong errorCode)
        {

        }

        public static void HandleStackSegmentFault(ulong errorCode)
        {

        }

        public static void HandleGeneralProtectionFault(ulong errorCode)
        {

        }

        public static void HandlePageFault(ulong errorCode)
        {

        }

        public static void HandleX87Error()
        {

        }

        public static void HandleAlignmentError(ulong errorCode)
        {

        }

        public static void HandleMachineCheckError()
        {

        }

        public static void HandleSIMDException()
        {

        }

        public static void HandleVirtualizationException()
        {

        }

        public static void HandleControlProtectionException(ulong errorCode)
        {

        }

        public static void HandleHypervisorInjectionException()
        {

        }

        public static void HandleVMMCommunicationException(ulong errorCode)
        {

        }

        public static void HandleSecurityException(ulong errorCode)
        {

        }
    }
}
