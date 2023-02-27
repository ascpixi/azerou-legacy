// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.ExceptionHandling;
using System.Runtime.InteropServices;
using System.Runtime.NAOT;
using System.Runtime.NAOT.PE;

namespace System.Runtime
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/StackFrameIterator.cs#L8
    [StructLayout(LayoutKind.Explicit, Size = AsmOffsets.SIZEOF__REGDISPLAY)]
    internal unsafe struct REGDISPLAY
    {
        #region Constant Aliases
        const int OFFSET_pRax = AsmOffsets.OFFSETOF__REGDISPLAY__pRax;
        const int OFFSET_pRcx = AsmOffsets.OFFSETOF__REGDISPLAY__pRcx;
        const int OFFSET_pRdx = AsmOffsets.OFFSETOF__REGDISPLAY__pRdx;
        const int OFFSET_pRbx = AsmOffsets.OFFSETOF__REGDISPLAY__pRbx;
        const int OFFSET_pRbp = AsmOffsets.OFFSETOF__REGDISPLAY__pRbp;
        const int OFFSET_pRsi = AsmOffsets.OFFSETOF__REGDISPLAY__pRsi;
        const int OFFSET_pRdi = AsmOffsets.OFFSETOF__REGDISPLAY__pRdi;
        const int OFFSET_pR8 = AsmOffsets.OFFSETOF__REGDISPLAY__pR8;
        const int OFFSET_pR9 = AsmOffsets.OFFSETOF__REGDISPLAY__pR9;
        const int OFFSET_pR10 = AsmOffsets.OFFSETOF__REGDISPLAY__pR10;
        const int OFFSET_pR11 = AsmOffsets.OFFSETOF__REGDISPLAY__pR11;
        const int OFFSET_pR12 = AsmOffsets.OFFSETOF__REGDISPLAY__pR12;
        const int OFFSET_pR13 = AsmOffsets.OFFSETOF__REGDISPLAY__pR13;
        const int OFFSET_pR14 = AsmOffsets.OFFSETOF__REGDISPLAY__pR14;
        const int OFFSET_pR15 = AsmOffsets.OFFSETOF__REGDISPLAY__pR15;
        const int OFFSET_SP = AsmOffsets.OFFSETOF__REGDISPLAY__SP;
        const int OFFSET_pIP = AsmOffsets.OFFSETOF__REGDISPLAY__pIP;
        const int OFFSET_IP = AsmOffsets.OFFSETOF__REGDISPLAY__IP;
        const int OFFSET_Xmm = AsmOffsets.OFFSETOF__REGDISPLAY__Xmm;
        #endregion

        [FieldOffset(OFFSET_pRax)] internal IntPtr* pRax;
        [FieldOffset(OFFSET_pRcx)] internal IntPtr* pRcx;
        [FieldOffset(OFFSET_pRdx)] internal IntPtr* pRdx;
        [FieldOffset(OFFSET_pRbx)] internal IntPtr* pRbx;
        [FieldOffset(OFFSET_pRbp)] internal IntPtr* pRbp;
        [FieldOffset(OFFSET_pRsi)] internal IntPtr* pRsi;
        [FieldOffset(OFFSET_pRdi)] internal IntPtr* pRdi;
        [FieldOffset(OFFSET_pR8)]  internal IntPtr* pR8;
        [FieldOffset(OFFSET_pR9)]  internal IntPtr* pR9;
        [FieldOffset(OFFSET_pR10)] internal IntPtr* pR10;
        [FieldOffset(OFFSET_pR11)] internal IntPtr* pR11;
        [FieldOffset(OFFSET_pR12)] internal IntPtr* pR12;
        [FieldOffset(OFFSET_pR13)] internal IntPtr* pR13;
        [FieldOffset(OFFSET_pR14)] internal IntPtr* pR14;
        [FieldOffset(OFFSET_pR15)] internal IntPtr* pR15;
        [FieldOffset(OFFSET_SP)]   internal UIntPtr SP;
        [FieldOffset(OFFSET_pIP)]  internal IntPtr* pIP;
        [FieldOffset(OFFSET_IP)]   internal IntPtr IP;

        // internally, this is a fixed array in C++, but in C# those can only be of primitive types
        internal Fp128* Xmm {
            get {
                fixed(Fp128* ptr = &Xmm0) return ptr;
            }
        }

        // elements of the fixed Xmm array
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 0))] internal Fp128 Xmm0;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 1))] internal Fp128 Xmm1;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 2))] internal Fp128 Xmm2;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 3))] internal Fp128 Xmm3;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 4))] internal Fp128 Xmm4;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 5))] internal Fp128 Xmm5;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 6))] internal Fp128 Xmm6;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 7))] internal Fp128 Xmm7;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 8))] internal Fp128 Xmm8;
        [FieldOffset(OFFSET_Xmm + (Fp128.SIZEOF * 9))] internal Fp128 Xmm9;
    }

    /// <summary>
    /// Used to walk through stack-frames when creating exception stacktraces.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/StackFrameIterator.cs#L15
    [StructLayout(LayoutKind.Explicit, Size = AsmOffsets.SIZEOF__StackFrameIterator)]
    internal unsafe struct StackFrameIterator
    {
        #region Constant Aliases
        const int OFFSET_pThread = AsmOffsets.OFFSETOF__StackFrameIterator__m_pThread;
        const int OFFSET_pInstance = AsmOffsets.OFFSETOF__StackFrameIterator__m_pInstance;
        const int OFFSET_FramePointer = AsmOffsets.OFFSETOF__StackFrameIterator__m_FramePointer;
        const int OFFSET_ControlPC = AsmOffsets.OFFSETOF__StackFrameIterator__m_ControlPC;
        const int OFFSET_RegDisplay = AsmOffsets.OFFSETOF__StackFrameIterator__m_RegDisplay;
        const int OFFSET_pCodeManager = AsmOffsets.OFFSETOF__StackFrameIterator__m_pCodeManager;
        const int OFFSET_methodInfo = AsmOffsets.OFFSETOF__StackFrameIterator__m_methodInfo;
        const int OFFSET_effectiveSafePointAddr = AsmOffsets.OFFSETOF__StackFrameIterator__m_effectiveSafePointAddress;
        const int OFFSET_HijackedReturnValue = AsmOffsets.OFFSETOF__StackFrameIterator__m_pHijackedReturnValue;
        const int OFFSET_HijackedReturnValueKind = AsmOffsets.OFFSETOF__StackFrameIterator__m_HijackedReturnValueKind;
        const int OFFSET_conStackRangeLowerBound = AsmOffsets.OFFSETOF__StackFrameIterator__m_pConservativeStackRangeLowerBound;
        const int OFFSET_conStackRangeUpperBound = AsmOffsets.OFFSETOF__StackFrameIterator__m_pConservativeStackRangeUpperBound;
        const int OFFSET_dwFlags = AsmOffsets.OFFSETOF__StackFrameIterator__m_dwFlags;
        const int OFFSET_pNextExInfo = AsmOffsets.OFFSETOF__StackFrameIterator__m_pNextExInfo;
        const int OFFSET_pendingFuncletFramePtr = AsmOffsets.OFFSETOF__StackFrameIterator__m_pendingFuncletFramePointer;
        const int OFFSET_funcletPtrs = AsmOffsets.OFFSETOF__StackFrameIterator__m_funcletPtrs;
        const int OFFSET_SkipRegularGcReporting = AsmOffsets.OFFSETOF__StackFrameIterator__m_ShouldSkipRegularGcReporting;
        const int OFFSET_OriginalControlPC = AsmOffsets.OFFSETOF__StackFrameIterator__m_OriginalControlPC;
        #endregion

        [FieldOffset(OFFSET_pThread)]                 internal void* _pThread;
        [FieldOffset(OFFSET_pInstance)]               internal void* _pInstance;
        [FieldOffset(OFFSET_FramePointer)]            internal UIntPtr _framePointer;
        [FieldOffset(OFFSET_ControlPC)]               internal IntPtr _controlPC;
        [FieldOffset(OFFSET_RegDisplay)]              internal REGDISPLAY _regDisplay;
        [FieldOffset(OFFSET_pCodeManager)]            internal CoffNativeCodeManager* _pCodeManager;
        [FieldOffset(OFFSET_methodInfo)]              internal NAOTMethodInfo _methodInfo;
        [FieldOffset(OFFSET_effectiveSafePointAddr)]  internal void* _effectiveSafePointAddress;
        [FieldOffset(OFFSET_HijackedReturnValue)]     internal void* _pHijackedReturnValue;
        [FieldOffset(OFFSET_HijackedReturnValueKind)] internal StackFrameIteratorImpl.GCRefKind _HijackedReturnValueKind;
        [FieldOffset(OFFSET_conStackRangeLowerBound)] internal nuint* _pConservativeStackRangeLowerBound;
        [FieldOffset(OFFSET_conStackRangeUpperBound)] internal nuint* _pConservativeStackRangeUpperBound;
        [FieldOffset(OFFSET_dwFlags)]                 internal uint _dwFlags;
        [FieldOffset(OFFSET_pNextExInfo)]             internal ExInfo* _pNextExInfo;
        [FieldOffset(OFFSET_pendingFuncletFramePtr)]  internal void* _pendingFuncletFramePointer;
        [FieldOffset(OFFSET_funcletPtrs)]             internal void* _funcletPtrs;
        [FieldOffset(OFFSET_SkipRegularGcReporting)]  internal bool _ShouldSkipRegularGcReporting;
        [FieldOffset(OFFSET_OriginalControlPC)]       internal IntPtr _originalControlPC;

        internal byte* ControlPC => (byte*)_controlPC;
        internal byte* OriginalControlPC => (byte*)_originalControlPC;
        internal void* RegisterSet { get { fixed (void* pRegDisplay = &_regDisplay) return pRegDisplay; } }
        internal UIntPtr SP => _regDisplay.SP;
        internal UIntPtr FramePointer => _framePointer;

        /// <summary>
        /// Initializes this <see cref="StackFrameIterator"/> instance.
        /// </summary>
        internal bool Init(PAL_LIMITED_CONTEXT* pStackwalkCtx, bool instructionFault = false)
        {
            // this would normally be sourced from pThreadToWalk->GetCurExInfo(); using a native runtime method
            // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/StackFrameIterator.cpp#L130
            _pNextExInfo = RuntimeExceptionHandling.GetExInfoStackHead(); 

            fixed(StackFrameIterator* pThis = &this) {
                return StackFrameIteratorImpl.RhpSfiInit(pThis, pStackwalkCtx, instructionFault);
            }
        }

        internal bool Next()
        {
            return Next(null, null);
        }

        internal bool Next(uint* uExCollideClauseIdx)
        {
            return Next(uExCollideClauseIdx, null);
        }

        internal bool Next(uint* uExCollideClauseIdx, bool* fUnwoundReversePInvoke)
        {
            fixed(StackFrameIterator* pThis = &this) {
                return StackFrameIteratorImpl.RhpSfiNext(pThis, uExCollideClauseIdx, fUnwoundReversePInvoke);
            }
        }
    }
}