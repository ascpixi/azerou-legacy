using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/inc/rhbinder.h#L342
    [Flags]
    internal enum PInvokeTransitionFrameFlags : uint
    {
        // NOTE: Keep in sync with src\coreclr\nativeaot\Runtime\[amd64|i386]\AsmMacros.inc

        // NOTE: The order in which registers get pushed in the PInvokeTransitionFrame's m_PreservedRegs list has
        //       to match the order of these flags (that's also the order in which they are read in StackFrameIterator.cpp

        // standard preserved registers
        PTFF_SAVE_RBX = 0x00000001,
        PTFF_SAVE_RSI = 0x00000002,
        PTFF_SAVE_RDI = 0x00000004,
        PTFF_SAVE_RBP = 0x00000008,   // should never be used, we require RBP frames for methods with
                                      // pinvoke and it is saved into the frame pointer field instead
        PTFF_SAVE_R12 = 0x00000010,
        PTFF_SAVE_R13 = 0x00000020,
        PTFF_SAVE_R14 = 0x00000040,
        PTFF_SAVE_R15 = 0x00000080,

        PTFF_SAVE_RSP = 0x00008000,   // Used for 'coop pinvokes' in runtime helper routines.  Methods with
                                      // PInvokes are required to have a frame pointers, but methods which
                                      // call runtime helpers are not.  Therefore, methods that call runtime
                                      // helpers may need RSP to seed the stackwalk.
                                      //
                                      // NOTE: despite the fact that this flag's bit is out of order, it is
                                      // still expected to be saved here after the preserved registers and
                                      // before the scratch registers
        PTFF_SAVE_RAX = 0x00000100,
        PTFF_SAVE_RCX = 0x00000200,
        PTFF_SAVE_RDX = 0x00000400,
        PTFF_SAVE_R8 = 0x00000800,
        PTFF_SAVE_R9 = 0x00001000,
        PTFF_SAVE_R10 = 0x00002000,
        PTFF_SAVE_R11 = 0x00004000,

        PTFF_RAX_IS_GCREF = 0x00010000,   // used by hijack handler to report return value of hijacked method
        PTFF_RAX_IS_BYREF = 0x00020000,
        PTFF_RDX_IS_GCREF = 0x00040000,
        PTFF_RDX_IS_BYREF = 0x00080000,

        PTFF_THREAD_ABORT = 0x00100000,   // indicates that ThreadAbortException should be thrown when returning from the transition
    };

    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/inc/rhbinder.h#L400
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct PInvokeTransitionFrame
    {
        internal void* m_RIP;
        internal void* m_FramePointer;
        internal void* m_pThread;
        internal PInvokeTransitionFrameFlags m_Flags;
        internal nuint m_PreservedRegs; // array, unknown size


    }
}
