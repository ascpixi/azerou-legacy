// This file would usually be used alongside a C pre-processor, but since Azerou
// does not use one, all macros have been expanded to their value under x86-64.
// https://github.com/dotnet/corert/blob/master/src/Runtime.Base/src/AsmOffsets.cspp

namespace System
{
    // #define PLAT_ASM_OFFSET(offset, cls, member) internal const int OFFSETOF__##cls##__##member = 0x##offset;
    // #define PLAT_ASM_SIZEOF(offset, cls) internal const int SIZEOF__##cls = 0x##offset;
    // #define PLAT_ASM_CONST(constant, expr) internal const int expr = 0x##constant;

    internal static class AsmOffsets
    {
        // AsmOffsets.h
        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/AsmOffsets.h
        public const int RH_LARGE_OBJECT_SIZE = 0x14c08;
        public const int CLUMP_SIZE = 0x800;
        public const int LOG2_CLUMP_SIZE = 0xb;

        public const int OFFSETOF__Object__m_pEEType = 0x0;
        public const int OFFSETOF__Array__m_Length = 0x8;
        public const int OFFSETOF__String__m_Length = 0x8;
        public const int OFFSETOF__String__m_FirstChar = 0xC;

        public const int STRING_COMPONENT_SIZE = 0x2;
        public const int STRING_BASE_SIZE = 0x16;
        public const int MAX_STRING_LENGTH = 0x3FFFFFDF;

        public const int OFFSETOF__EEType__m_usComponentSize = 0x0;
        public const int OFFSETOF__EEType__m_usFlags = 0x2;
        public const int OFFSETOF__EEType__m_uBaseSize = 0x4;
        public const int OFFSETOF__EEType__m_VTable = 0x18;

        public const int SIZEOF__EHEnum = 0x20;

        // AsmOffsetsCpu.h
        // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/amd64/AsmOffsetsCpu.h#L73
#if !UNIX_AMD64_ABI
        public const int SIZEOF__ExInfo = 0x270;
        public const int OFFSETOF__ExInfo__m_pPrevExInfo = 0x0;
        public const int OFFSETOF__ExInfo__m_pExContext = 0x8;
        public const int OFFSETOF__ExInfo__m_exception = 0x10;
        public const int OFFSETOF__ExInfo__m_kind = 0x18;
        public const int OFFSETOF__ExInfo__m_passNumber = 0x19;
        public const int OFFSETOF__ExInfo__m_idxCurClause = 0x1C;
        public const int OFFSETOF__ExInfo__m_frameIter = 0x20;
        public const int OFFSETOF__ExInfo__m_notifyDebuggerSP = 0x260;

        public const int OFFSETOF__PInvokeTransitionFrame__m_RIP = 0x0;
        public const int OFFSETOF__PInvokeTransitionFrame__m_FramePointer = 0x8;
        public const int OFFSETOF__PInvokeTransitionFrame__m_pThread = 0x10;
        public const int OFFSETOF__PInvokeTransitionFrame__m_Flags = 0x18;
        public const int OFFSETOF__PInvokeTransitionFrame__m_PreservedRegs = 0x20;

        #region StackFrameIterator
        public const int SIZEOF__StackFrameIterator = 0x240;
        public const int OFFSETOF__StackFrameIterator__m_pThread = 0x0;                              // Thread* m_pThread;                      sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pInstance = 0x8;                            // RuntimeInstance* m_pInstance;           sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_FramePointer = 0x10;                        // PTR_VOID m_FramePointer;                sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_ControlPC = 0x18;                           // PTR_VOID m_ControlPC;                   sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_RegDisplay = 0x20;                          // REGDISPLAY m_RegDisplay;                sizeof(REGDISPLAY) = 0x90
        public const int OFFSETOF__StackFrameIterator__m_pCodeManager = 0xB0;                        // PTR_ICodeManager m_pCodeManager;        sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_methodInfo = 0xB8;                          // MethodInfo m_methodInfo;                sizeof(MethodInfo) = (5 * sizeof(TADDR)) + (8 * sizeof(Int32)) = (5 * 8) + (8 * 4) = 72 
        public const int OFFSETOF__StackFrameIterator__m_effectiveSafePointAddress = 0x100;          // PTR_VOID m_effectiveSafePointAddress;       sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pHijackedReturnValue = 0x108;               // PTR_RtuObjectRef m_pHijackedReturnValue;    sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_HijackedReturnValueKind = 0x110;            // GCRefKind m_HijackedReturnValueKind;        sizeof(GCRefKind) == 1 (unsigned char) 
        public const int OFFSETOF__StackFrameIterator__m_pConservativeStackRangeLowerBound = 0x111;  // PTR_UIntNative m_pConservativeStackRangeLowerBound;     sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pConservativeStackRangeUpperBound = 0x119;  // PTR_UIntNative m_pConservativeStackRangeUpperBound;     sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_dwFlags = 0x121;                            // UInt32 m_dwFlags                        sizeof(UInt32) = 4
        public const int OFFSETOF__StackFrameIterator__m_pNextExInfo = 0x125;                        // PTR_ExInfo m_pNextExInfo                sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pendingFuncletFramePointer = 0x12D;         // PTR_VOID m_pendingFuncletFramePointer;  sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_funcletPtrs = 0x135;                        // PreservedRegPtrs m_funcletPtrs;         sizeof(PreservedRegPtrs) = 8 * 8 = 64 (has scratch space)
        public const int OFFSETOF__StackFrameIterator__m_ShouldSkipRegularGcReporting = 0x177;       // bool m_ShouldSkipRegularGcReporting;    sizeof(bool) = 1
        public const int OFFSETOF__StackFrameIterator__m_OriginalControlPC = 0x228;                  // PTR_VOID m_OriginalControlPC;           sizeof(void*) = 8
        #endregion

        #region PAL_LIMITED_CONTEXT
        public const int SIZEOF__PAL_LIMITED_CONTEXT = 0x100;

        public const int OFFSETOF__PAL_LIMITED_CONTEXT__IP = 0x0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rsp = 0x8;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rbp = 0x10;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rdi = 0x18;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rsi = 0x20;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rax = 0x28;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rbx = 0x30;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R12 = 0x38;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R13 = 0x40;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R14 = 0x48;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R15 = 0x50;
        // UIntNative  __explicit_padding__;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6 = 0x60;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm7 = 0x70;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm8 = 0x80;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm9 = 0x80;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm10 = 0x0a0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm11 = 0x0b0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm12 = 0x0c0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm13 = 0x0d0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm14 = 0x0e0;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Xmm15 = 0x0f0;
        #endregion

        #region REGDISPLAY
        public const int SIZEOF__REGDISPLAY = 0x130;

        public const int OFFSETOF__REGDISPLAY__pRax = 0x00;
        public const int OFFSETOF__REGDISPLAY__pRcx = 0x08;
        public const int OFFSETOF__REGDISPLAY__pRdx = 0x10;
        public const int OFFSETOF__REGDISPLAY__pRbx = 0x18;
        public const int OFFSETOF__REGDISPLAY__pRbp = 0x20;
        public const int OFFSETOF__REGDISPLAY__pRsi = 0x28;
        public const int OFFSETOF__REGDISPLAY__pRdi = 0x30;
        public const int OFFSETOF__REGDISPLAY__pR8 = 0x38;
        public const int OFFSETOF__REGDISPLAY__pR9 = 0x40;
        public const int OFFSETOF__REGDISPLAY__pR10 = 0x48;
        public const int OFFSETOF__REGDISPLAY__pR11 = 0x50;
        public const int OFFSETOF__REGDISPLAY__pR12 = 0x58;
        public const int OFFSETOF__REGDISPLAY__pR13 = 0x60;
        public const int OFFSETOF__REGDISPLAY__pR14 = 0x68;
        public const int OFFSETOF__REGDISPLAY__pR15 = 0x70;
        public const int OFFSETOF__REGDISPLAY__SP = 0x78;
        public const int OFFSETOF__REGDISPLAY__pIP = 0x80;
        public const int OFFSETOF__REGDISPLAY__IP = 0x88;
        public const int OFFSETOF__REGDISPLAY__Xmm = 0x90;
        #endregion
#else
        public const int SIZEOF__ExInfo = 0x1A8;
        public const int OFFSETOF__ExInfo__m_pPrevExInfo = 0x0;
        public const int OFFSETOF__ExInfo__m_pExContext = 0x8;
        public const int OFFSETOF__ExInfo__m_exception = 0x10;
        public const int OFFSETOF__ExInfo__m_kind = 0x18;
        public const int OFFSETOF__ExInfo__m_passNumber = 0x19;
        public const int OFFSETOF__ExInfo__m_idxCurClause = 0x1C;
        public const int OFFSETOF__ExInfo__m_frameIter = 0x20;
        public const int OFFSETOF__ExInfo__m_notifyDebuggerSP = 0x1a0;

        public const int OFFSETOF__PInvokeTransitionFrame__m_RIP = 0x0;
        public const int OFFSETOF__PInvokeTransitionFrame__m_FramePointer = 0x8;
        public const int OFFSETOF__PInvokeTransitionFrame__m_pThread = 0x10;
        public const int OFFSETOF__PInvokeTransitionFrame__m_Flags = 0x18;
        public const int OFFSETOF__PInvokeTransitionFrame__m_PreservedRegs = 0x20;

        // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/StackFrameIterator.h#L190
        public const int SIZEOF__StackFrameIterator = 0x180;
        public const int OFFSETOF__StackFrameIterator__m_pThread = 0x0;                              // Thread* m_pThread;                      sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pInstance = 0x8;                            // RuntimeInstance* m_pInstance;           sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_FramePointer = 0x10;                        // PTR_VOID m_FramePointer;                sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_ControlPC = 0x18;                           // PTR_VOID m_ControlPC;                   sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_RegDisplay = 0x20;                          // REGDISPLAY m_RegDisplay;                sizeof(REGDISPLAY) = 0x90
        public const int OFFSETOF__StackFrameIterator__m_pCodeManager = 0xB0;                        // PTR_ICodeManager m_pCodeManager;        sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_methodInfo = 0xB8;                          // MethodInfo m_methodInfo;                sizeof(MethodInfo) = (5 * sizeof(TADDR)) + (8 * sizeof(Int32)) = (5 * 8) + (8 * 4) = 72 
        public const int OFFSETOF__StackFrameIterator__m_effectiveSafePointAddress = 0x100;          // PTR_VOID m_effectiveSafePointAddress;       sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pHijackedReturnValue = 0x108;               // PTR_RtuObjectRef m_pHijackedReturnValue;    sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_HijackedReturnValueKind = 0x110;            // GCRefKind m_HijackedReturnValueKind;        sizeof(GCRefKind) == 1 (unsigned char) 
        public const int OFFSETOF__StackFrameIterator__m_pConservativeStackRangeLowerBound = 0x111;  // PTR_UIntNative m_pConservativeStackRangeLowerBound;     sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pConservativeStackRangeUpperBound = 0x119;  // PTR_UIntNative m_pConservativeStackRangeUpperBound;     sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_dwFlags = 0x121;                            // UInt32 m_dwFlags                        sizeof(UInt32) = 4
        public const int OFFSETOF__StackFrameIterator__m_pNextExInfo = 0x125;                        // PTR_ExInfo m_pNextExInfo                sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_pendingFuncletFramePointer = 0x12D;         // PTR_VOID m_pendingFuncletFramePointer;  sizeof(void*) = 8
        public const int OFFSETOF__StackFrameIterator__m_funcletPtrs = 0x135;                        // PreservedRegPtrs m_funcletPtrs;         sizeof(PreservedRegPtrs) = 8 * 8 = 64 (has scratch space)
        public const int OFFSETOF__StackFrameIterator__m_ShouldSkipRegularGcReporting = 0x177;       // bool m_ShouldSkipRegularGcReporting;    sizeof(bool) = 1
        public const int OFFSETOF__StackFrameIterator__m_OriginalControlPC = 0x178;                  // PTR_VOID m_OriginalControlPC;           sizeof(void*) = 8

        public const int SIZEOF__PAL_LIMITED_CONTEXT = 0x50;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__IP = 0x0;

        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rsp = 0x8;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rbp = 0x10;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rax = 0x18;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rbx = 0x20;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__Rdx = 0x28;

        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R12 = 0x30;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R13 = 0x38;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R14 = 0x40;
        public const int OFFSETOF__PAL_LIMITED_CONTEXT__R15 = 0x48;

        public const int SIZEOF__REGDISPLAY = 0x90;

        public const int OFFSETOF__REGDISPLAY__pRax = 0x00;
        public const int OFFSETOF__REGDISPLAY__pRcx = 0x08;
        public const int OFFSETOF__REGDISPLAY__pRdx = 0x10;
        public const int OFFSETOF__REGDISPLAY__pRbx = 0x18;
        public const int OFFSETOF__REGDISPLAY__pRbp = 0x20;
        public const int OFFSETOF__REGDISPLAY__pRsi = 0x28;
        public const int OFFSETOF__REGDISPLAY__pRdi = 0x30;
        public const int OFFSETOF__REGDISPLAY__pR12 = 0x58;
        public const int OFFSETOF__REGDISPLAY__pR13 = 0x60;
        public const int OFFSETOF__REGDISPLAY__pR14 = 0x68;
        public const int OFFSETOF__REGDISPLAY__pR15 = 0x70;
        public const int OFFSETOF__REGDISPLAY__SP = 0x78;
        public const int OFFSETOF__REGDISPLAY__pIP = 0x80;
        public const int OFFSETOF__REGDISPLAY__IP = 0x88;
#endif
    }
}
