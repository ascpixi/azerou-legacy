using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.ExceptionHandling;
using System.Runtime.NAOT;
using System.Runtime.NAOT.PE;

// Ported from https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp
// and adapted for Azerou.

namespace System.Runtime
{
    internal static unsafe class StackFrameIteratorImpl
    {
        // https://github.com/dotnet/corert/blob/main/src/Native/Runtime/ICodeManager.h#L28
        public enum GCRefKind : byte
        {
            GCRKScalar = 0,
            GCRKObject = 0x01,
            GCRKByref = 0x02,
            GCRKLastValid = GCRKByref,
            GCRKUnknown = 0xFF,
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.h#L124
        const uint ApplyReturnAddressAdjustment = 1;
        const uint CollapseFunclets = 2;
        const uint ExCollide = 4;
        const uint RemapHardwareFaultsToSafePoint = 8;
        const uint MethodStateCalculated = 0x10;
        const uint UnwoundReversePInvoke = 0x20;
        const uint GcStackWalkFlags = (CollapseFunclets | RemapHardwareFaultsToSafePoint);
        const uint EHStackWalkFlags = ApplyReturnAddressAdjustment;
        const uint StackTraceStackWalkFlags = GcStackWalkFlags;

        const nint TOP_OF_STACK_MARKER = -1;

        #region Public RHP Exports
        // The methods in this region would be exported from the C++ files to be used in C#.
        // They will be called by other C# classes.

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1934
        public static bool RhpSfiInit(StackFrameIterator* pThis, PAL_LIMITED_CONTEXT* pStackwalkCtx, bool instructionFault)
        {
            //Thread* pCurThread = ThreadStore::GetCurrentThread();

            //// The stackwalker is intolerant to hijacked threads, as it is largely expecting to be called from C++
            //// where the hijack state of the thread is invariant.  Because we've exposed the iterator out to C#, we 
            //// need to unhijack every time we callback into C++ because the thread could have been hijacked during our
            //// time executing C#.
            //pCurThread->Unhijack();

            // Passing NULL is a special-case to request a standard managed stack trace for the current thread.
            if (pStackwalkCtx == null) {
                //InternalInitForStackTrace(pThis);
                // This branch should never be taken - the ExInfo context is always filled in.
                // If this message is present, something probably went wrong in the JIT helper entry points,
                // as they are responsible for filling out that field. These helpers are defined in exceptions.asm.
                Debug.Panic("RhpSfiInit: pStackwalkCtx is NULL. This is not supported under Azerou.");
            } else {
                InternalInitForEH(pThis, pStackwalkCtx, instructionFault);
            }

            bool isValid = IsValid(pThis);
            if (isValid)
                CalculateCurrentMethodState(pThis);

            return isValid;
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1956
        public static bool RhpSfiNext(StackFrameIterator* pThis, uint* puExCollideClauseIdx, bool* pfUnwoundReversePInvoke)
        {
            // The stackwalker is intolerant to hijacked threads, as it is largely expecting to be called from C++
            // where the hijack state of the thread is invariant.  Because we've exposed the iterator out to C#, we
            // need to unhijack every time we callback into C++ because the thread could have been hijacked during our
            // time executing C#.
            //ThreadStore::GetCurrentThread()->Unhijack();

            const uint MaxTryRegionIdx = 0xFFFFFFFF;

            ExInfo* pCurExInfo = pThis->_pNextExInfo;
            NextInternal(pThis);
            bool isValid = IsValid(pThis);
            if (isValid)
                CalculateCurrentMethodState(pThis);

            if ((pThis->_dwFlags & ExCollide) != 0) {
                //ASSERT(pCurExInfo->m_idxCurClause != MaxTryRegionIdx);
                *puExCollideClauseIdx = pCurExInfo->_idxCurClause;
                pCurExInfo->_kind = pCurExInfo->_kind | ExKind.SupersededFlag;
            } else {
                *puExCollideClauseIdx = MaxTryRegionIdx;
            }

            *pfUnwoundReversePInvoke = (pThis->_dwFlags & UnwoundReversePInvoke) != 0;
            return isValid;
        }
        #endregion

        #region Private Methods
        // The methods in this region will only be called from other methods in this class, trickling down until
        // we eventually hit a reference from an Rhp* method.

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1401
        static bool IsValid(StackFrameIterator* pThis)
        {
            return (nint)pThis->_controlPC != 0;
        }

        #region Method Group: Initialization
        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L132
        static void EnterInitialInvalidState(StackFrameIterator* pThis)
        {
            pThis->_pThread = null;       // m_pThread = pThreadToWalk;
            pThis->_pInstance = null;     // m_pInstance = GetRuntimeInstance();

            fixed(CoffNativeCodeManager* codeManagerPtr = &CoffNativeCodeManager.Global) {
                pThis->_pCodeManager = codeManagerPtr;
            }

            pThis->_pHijackedReturnValue = null;                     // m_pHijackedReturnValue = NULL;
            pThis->_HijackedReturnValueKind = GCRefKind.GCRKUnknown; // m_HijackedReturnValueKind = GCRK_Unknown;
            pThis->_pConservativeStackRangeLowerBound = null;        // m_pConservativeStackRangeLowerBound = NULL;
            pThis->_pConservativeStackRangeUpperBound = null;        // m_pConservativeStackRangeUpperBound = NULL;
            pThis->_ShouldSkipRegularGcReporting = false;            // m_ShouldSkipRegularGcReporting = false;
            pThis->_pendingFuncletFramePointer = null;               // m_pendingFuncletFramePointer = NULL;
            
            // m_pNextInfo is initialized from C# using StackFrameIterator.Init
            // m_pNextExInfo = pThreadToWalk->GetCurExInfo();

            // NOTE: We rely on m_pNextInfo being sourced from the EH-provided ExInfo acting the same as the one that would be returned by
            //       pThreadToWalk->GetCurExInfo. If this is not the case, undefined behavior may occur.
            
            SetControlPC(pThis, IntPtr.Zero);
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1810
        static void SetControlPC(StackFrameIterator* pThis, IntPtr controlPC)
        {
            pThis->_originalControlPC = pThis->_controlPC = controlPC;
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L369
        static void InternalInit(StackFrameIterator* pThis, PAL_LIMITED_CONTEXT* pCtx, uint dwFlags)
        {
            if((dwFlags & MethodStateCalculated) != 0) {
                Debug.LogWarning("Calling InternalInit on a StackFrameIterator with the method state not being calculated!");
            }

            EnterInitialInvalidState(pThis);

            pThis->_dwFlags = dwFlags;

            // We need to walk the ExInfo chain in parallel with the stackwalk so that we know when we cross over 
            // exception throw points.  So we must find our initial point in the ExInfo chain here so that we can 
            // properly walk it in parallel.
            ResetNextExInfoForSP(pThis, pCtx->Rsp);

            // This codepath is used by the hijack stackwalk and we can get arbitrary ControlPCs from there.  If this
            // context has a non-managed control PC, then we're done.

            //// TODO: _pInstance will always be null. find a way to get the code manager without it.
            //if (pThis->_pInstance->FindCodeManagerByAddress((void*)pCtx->IP) == (void*)0)
            //    return;

            //
            // control state
            //
            SetControlPC(pThis, pCtx->IP);
            pThis->_regDisplay.SP = (nuint)pCtx->Rsp;
            pThis->_regDisplay.IP = pCtx->IP;
            pThis->_regDisplay.pIP = &pCtx->IP; // PTR_TO_MEMBER(PAL_LIMITED_CONTEXT, pCtx, IP);

#if ARCH_ARM || ARCH_ARM64 || ARCH_IA32
#error InternalInit is not yet implemented for this architecture.
#endif

            //
            // preserved regs
            //
            pThis->_regDisplay.pRbp = &pCtx->Rbp;
            pThis->_regDisplay.pRsi = &pCtx->Rsi;
            pThis->_regDisplay.pRdi = &pCtx->Rdi;
            pThis->_regDisplay.pRbx = &pCtx->Rbx;

#if ARCH_AMD64
            pThis->_regDisplay.pR12 = &pCtx->R12;
            pThis->_regDisplay.pR13 = &pCtx->R13;
            pThis->_regDisplay.pR14 = &pCtx->R14;
            pThis->_regDisplay.pR15 = &pCtx->R15;

            //
            // preserved xmm regs
            //
            Fp128* src = &pCtx->Xmm6;
            Fp128* dest = pThis->_regDisplay.Xmm;
            for (int i = 0; i < (16 - 6); i++) {
                dest[i] = src[i];
            }

            // memcpy(m_RegDisplay.Xmm, &pCtx->Xmm6, sizeof(m_RegDisplay.Xmm));
#endif

            //
            // scratch regs
            //
            pThis->_regDisplay.pRax = &pCtx->Rax;
            pThis->_regDisplay.pRcx = (IntPtr*)0;
            pThis->_regDisplay.pRdx = (IntPtr*)0;

#if ARCH_AMD64
            pThis->_regDisplay.pR8 = (IntPtr*)0;
            pThis->_regDisplay.pR9 = (IntPtr*)0;
            pThis->_regDisplay.pR10 = (IntPtr*)0;
            pThis->_regDisplay.pR11 = (IntPtr*)0;
#endif
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L126
        static void ResetNextExInfoForSP(StackFrameIterator* pThis, IntPtr SP)
        {
            while (pThis->_pNextExInfo != (void*)0 && ((nuint)SP > (nuint)(pThis->_pNextExInfo)))
                pThis->_pNextExInfo = (ExInfo*)pThis->_pNextExInfo->_pPrevExInfo;
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L333
        static void InternalInitForEH(StackFrameIterator* pThis, PAL_LIMITED_CONTEXT* pCtx, bool instructionFault)
        {
            InternalInit(pThis, pCtx, EHStackWalkFlags);

            if(instructionFault) {
                // We treat the IP as a return-address and adjust backward when doing EH-related things. The faulting
                // instruction IP here will be the start of the faulting instruction and so we have the right IP for
                // EH-related things already.
                pThis->_dwFlags &= ~ApplyReturnAddressAdjustment;
                PrepareToYieldFrame(pThis);
                pThis->_dwFlags |= ApplyReturnAddressAdjustment;
            } else {
                PrepareToYieldFrame(pThis);
            }
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1685
        /// <summary>
        /// This function is called immediately before a given frame is yielded from the iterator
        /// (i.e., before a given frame is exposed outside of the iterator). At yield points,
        /// iterator must either be invalid (indicating that all managed frames have been processed)
        /// or must describe a valid managed frame. In the latter case, some common postprocessing
        /// steps must always be applied before the frame is exposed outside of the iterator.
        /// </summary>
        static void PrepareToYieldFrame(StackFrameIterator* pThis)
        {
            if (!IsValid(pThis))
                return;

            if((pThis->_dwFlags & ApplyReturnAddressAdjustment) != 0) {
                pThis->_controlPC = AdjustReturnAddressBackward(pThis->_controlPC);
            }

            pThis->_ShouldSkipRegularGcReporting = false;

            // Each time a managed frame is yielded, configure the iterator to explicitly indicate
            // whether or not unwinding to the current frame has revealed a stack range that must be
            // conservatively reported by the GC.
            if ((pThis->_pConservativeStackRangeLowerBound != (nuint*)0) && ((pThis->_dwFlags & CollapseFunclets) != 0)) {
                // Conservatively reported stack ranges always correspond to the full extent of the
                // argument set (including stack-passed arguments and spilled argument registers) that
                // flowed into a managed callsite which called into the runtime.  The runtime has no
                // knowledge of the callsite signature in these cases, and unwind through these callsites
                // is only possible via the associated assembly thunk (e.g., the ManagedCalloutThunk or
                // UniversalTransitionThunk).
                //
                // The iterator is currently positioned on the managed frame which contains the callsite of
                // interest.  The lower bound of the argument set was already computed while unwinding
                // through the assembly thunk.  The upper bound of the argument set is always at or below
                // the top of the outgoing arguments area in the current managed frame (i.e., in the
                // managed frame which contains the callsite).
                //
                // Compute a conservative upper bound and then publish the total range so that it can be
                // observed by the current GC stack walk (via HasStackRangeToReportConservatively).  Note
                // that the upper bound computation never mutates m_RegDisplay.
                CalculateCurrentMethodState(pThis);

                // NOTE: We would normally check for a debugger hijack site here, but a debugger won't set-up any hijack sites in Azerou.
                // This code assumes no debugger hijack sites exist.

                nuint rawUpperBound = pThis->_pCodeManager->GetConservativeUpperBoundForOutgoingArgs(&pThis->_methodInfo, &pThis->_regDisplay);
                pThis->_pConservativeStackRangeUpperBound = (nuint*)rawUpperBound;
            } else {
                pThis->_pConservativeStackRangeLowerBound = (nuint*)0;
                pThis->_pConservativeStackRangeUpperBound = (nuint*)0;
            }
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1867
        static IntPtr AdjustReturnAddressBackward(IntPtr controlPC)
        {
            return (IntPtr)(((byte)controlPC) - 1);
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1778
        static void CalculateCurrentMethodState(StackFrameIterator* pThis)
        {
            if ((pThis->_dwFlags & MethodStateCalculated) != 0)
                return;

            // Assume that the caller is likely to be in the same module
            if (!pThis->_pCodeManager->FindMethodInfo((void*)pThis->_controlPC, &pThis->_methodInfo)) {
                // Normally, the runtime would now try to find the code manager for the given address.
                // This only happens if the caller is in another module. However, in Azerou, this should
                // never happen, as there is only one module.
                Debug.Panic("While calculating the state for the StackFrameIterator @ 0x" + ((ulong)pThis).ToHexString() + ", the method info is missing for 0x" + pThis->_controlPC.ToHexString() + ".");
            }

            pThis->_effectiveSafePointAddress = (void*)pThis->_controlPC;
            pThis->_framePointer = (UIntPtr)pThis->_pCodeManager->GetFramePointer(&pThis->_methodInfo, &pThis->_regDisplay);

            pThis->_dwFlags |= MethodStateCalculated;
        }

        internal void InternalInit(StackFrameIterator* pThis, PInvokeTransitionFrame* pFrame, uint32_t dwFlags)
        {
            // EH stackwalks are always required to unwind non-volatile floating point state.  This
            // state is never carried by PInvokeTransitionFrames, implying that they can never be used
            // as the initial state for an EH stackwalk.
            //ASSERT_MSG(!(dwFlags & ApplyReturnAddressAdjustment),
            //    "PInvokeTransitionFrame content is not sufficient to seed an EH stackwalk");

            EnterInitialInvalidState(pThis);

            if (pFrame == (PInvokeTransitionFrame*)TOP_OF_STACK_MARKER) {
                // There are no managed frames on the stack.  Leave the iterator in its initial invalid state.
                return;
            }

            pThis->_dwFlags = dwFlags;

            // We need to walk the ExInfo chain in parallel with the stackwalk so that we know when we cross over
            // exception throw points.  So we must find our initial point in the ExInfo chain here so that we can
            // properly walk it in parallel.
            ResetNextExInfoForSP(pThis, (nint)(void*)pFrame);

            Platform.ZeroMemory(&pThis->_regDisplay, (ulong)sizeof(REGDISPLAY));
            pThis->_regDisplay.IP = (IntPtr)pFrame->m_RIP;
            pThis->_regDisplay.pIP = (IntPtr*)(&((pFrame)->m_RIP));
            SetControlPC(pThis, (IntPtr)(void*)(*(pThis->_regDisplay.pIP)));

            nuint pPreservedRegsCursor = (nuint)(&((pFrame)->m_PreservedRegs)); //PTR_HOST_MEMBER(PInvokeTransitionFrame, pFrame, m_PreservedRegs);

            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_RBX) != 0)  { pThis->_regDisplay.pRbx = (IntPtr*)pPreservedRegsCursor++; }
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_RSI) != 0)  { pThis->_regDisplay.pRsi = (IntPtr*)pPreservedRegsCursor++; }
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_RDI) != 0)  { pThis->_regDisplay.pRdi = (IntPtr*)pPreservedRegsCursor++; }
            //ASSERT(!(pFrame->m_Flags & PTFF_SAVE_RBP)); // RBP should never contain a GC ref because we require
                                                        // a frame pointer for methods with pinvokes
#if ARCH_AMD64
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_R12) != 0)  { pThis->_regDisplay.pR12 = (IntPtr*)pPreservedRegsCursor++; }
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_R13) != 0)  { pThis->_regDisplay.pR13 = (IntPtr*)pPreservedRegsCursor++; }
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_R14) != 0)  { pThis->_regDisplay.pR14 = (IntPtr*)pPreservedRegsCursor++; }
            if ((pFrame->m_Flags & PInvokeTransitionFrameFlags.PTFF_SAVE_R15) != 0)  { pThis->_regDisplay.pR15 = (IntPtr*)pPreservedRegsCursor++; }
#endif // TARGET_AMD64

            pThis->_regDisplay.pRbp = (IntPtr*)(&((pFrame)->m_FramePointer));

            if (pFrame->m_Flags & PTFF_SAVE_RSP) { m_RegDisplay.SP = *pPreservedRegsCursor++; }

            if (pFrame->m_Flags & PTFF_SAVE_RAX) { m_RegDisplay.pRax = pPreservedRegsCursor++; }
            if (pFrame->m_Flags & PTFF_SAVE_RCX) { m_RegDisplay.pRcx = pPreservedRegsCursor++; }
            if (pFrame->m_Flags & PTFF_SAVE_RDX) { m_RegDisplay.pRdx = pPreservedRegsCursor++; }
#if ARCH_AMD64
            if (pFrame->m_Flags & PTFF_SAVE_R8) { m_RegDisplay.pR8 = pPreservedRegsCursor++; }
            if (pFrame->m_Flags & PTFF_SAVE_R9) { m_RegDisplay.pR9 = pPreservedRegsCursor++; }
            if (pFrame->m_Flags & PTFF_SAVE_R10) { m_RegDisplay.pR10 = pPreservedRegsCursor++; }
            if (pFrame->m_Flags & PTFF_SAVE_R11) { m_RegDisplay.pR11 = pPreservedRegsCursor++; }
#endif // TARGET_AMD64

            GCRefKind retValueKind = TransitionFrameFlagsToReturnKind(pFrame->m_Flags);
            if (retValueKind != GCRK_Scalar) {
                m_pHijackedReturnValue = (PTR_RtuObjectRef)m_RegDisplay.pRax;
                m_HijackedReturnValueKind = retValueKind;
            }

            // This function guarantees that the final initialized context will refer to a managed
            // frame.  In the rare case where the PC does not refer to managed code (and refers to an
            // assembly thunk instead), unwind through the thunk sequence to find the nearest managed
            // frame.
            // NOTE: When thunks are present, the thunk sequence may report a conservative GC reporting
            // lower bound that must be applied when processing the managed frame.

            ReturnAddressCategory category = CategorizeUnadjustedReturnAddress(m_ControlPC);

            if (category == InManagedCode) {
                ASSERT(m_pInstance->IsManaged(m_ControlPC));
            } else if (IsNonEHThunk(category)) {
                UnwindNonEHThunkSequence();
                ASSERT(m_pInstance->IsManaged(m_ControlPC));
            } else {
                FAILFAST_OR_DAC_FAIL_UNCONDITIONALLY("PInvokeTransitionFrame PC points to an unexpected assembly thunk kind.");
            }

            STRESS_LOG1(LF_STACKWALK, LL_INFO10000, "   %p\n", m_ControlPC);
        }
        #endregion

        #region Method Group: Enumeration
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/StackFrameIterator.cpp#L1412
        static bool NextInternal(StackFrameIterator* pThis)
        {
        UnwindOutOfCurrentManagedFrame:
            //ASSERT(m_dwFlags & MethodStateCalculated);
            pThis->_dwFlags &= ~(ExCollide | MethodStateCalculated | UnwoundReversePInvoke | ActiveStackFrame);
            //ASSERT(IsValid());

            pThis->_pHijackedReturnValue = null;
            pThis->_HijackedReturnValueKind = GCRefKind.GCRKUnknown;

//# ifdef _DEBUG
//            SetControlPC(dac_cast<PTR_VOID>((void*)666));
//#endif // _DEBUG

            // Clear any preceding published conservative range.  The current unwind will compute a new range
            // from scratch if one is needed.
            pThis->_pConservativeStackRangeLowerBound = null;
            pThis->_pConservativeStackRangeUpperBound = null;

//#if defined(_DEBUG) && !defined(DACCESS_COMPILE)
//    uintptr_t DEBUG_preUnwindSP = m_RegDisplay.GetSP();
//#endif

            PInvokeTransitionFrame* pPreviousTransitionFrame;
            pThis->_pCodeManager->UnwindStackFrame(&pThis->_methodInfo, &pThis->_regDisplay, &pPreviousTransitionFrame);

            bool doingFuncletUnwind = pThis->_pCodeManager->IsFunclet(&pThis->_methodInfo);

            if (pPreviousTransitionFrame != null) {
                //ASSERT(!doingFuncletUnwind);

                if (pPreviousTransitionFrame == (PInvokeTransitionFrame*)TOP_OF_STACK_MARKER) {
                    SetControlPC(pThis, (nint)0);
                } else {
                    // NOTE: If this is an EH stack walk, then reinitializing the iterator using the GC stack
                    // walk flags is incorrect.  That said, this is OK because the exception dispatcher will
                    // immediately trigger a failfast when it sees the UnwoundReversePInvoke flag.
                    // NOTE: This can generate a conservative stack range if the recovered PInvoke callsite
                    // resides in an assembly thunk and not in normal managed code.  In this case InternalInit
                    // will unwind through the thunk and back to the nearest managed frame, and therefore may
                    // see a conservative range reported by one of the thunks encountered during this "nested"
                    // unwind.
                    InternalInit(m_pThread, pPreviousTransitionFrame, GcStackWalkFlags);
                    //ASSERT(m_pInstance->IsManaged(m_ControlPC));
                }
                m_dwFlags |= UnwoundReversePInvoke;
            } else {
                // if the thread is safe to walk, it better not have a hijack in place.
                ASSERT(!m_pThread->IsHijacked());

                SetControlPC(dac_cast<PTR_VOID>(*(m_RegDisplay.GetAddrOfIP())));

                PTR_VOID collapsingTargetFrame = NULL;

                // Starting from the unwound return address, unwind further (if needed) until reaching
                // either the next managed frame (i.e., the next frame that should be yielded from the
                // stack frame iterator) or a collision point that requires complex handling.

                bool exCollide = false;
                ReturnAddressCategory category = CategorizeUnadjustedReturnAddress(m_ControlPC);

                if (doingFuncletUnwind) {
                    ASSERT(m_pendingFuncletFramePointer == NULL);
                    ASSERT(m_FramePointer != NULL);

                    if (category == InFuncletInvokeThunk) {
                        // The iterator is unwinding out of an exceptionally invoked funclet.  Before proceeding,
                        // record the funclet frame pointer so that the iterator can verify that the remainder of
                        // the stack walk encounters "owner frames" (i.e., parent funclets or the main code body)
                        // in the expected order.
                        // NOTE: m_pendingFuncletFramePointer will be cleared by HandleExCollide the stack walk
                        // collides with the ExInfo that invoked this funclet.
                        m_pendingFuncletFramePointer = m_FramePointer;

                        // Unwind through the funclet invoke assembly thunk to reach the topmost managed frame in
                        // the exception dispatch code.  All non-GC stack walks collide at this point (whereas GC
                        // stack walks collide at the throw site which is reached after processing all of the
                        // exception dispatch frames).
                        UnwindFuncletInvokeThunk();
                        if (!(m_dwFlags & CollapseFunclets)) {
                            exCollide = true;
                        }
                    } else if (category == InManagedCode) {
                        // Non-exceptionally invoked funclet case.  The caller is processed as a normal managed
                        // frame, with the caveat that funclet collapsing must be applied in GC stack walks (since
                        // the caller is either a parent funclet or the main code body and the leafmost funclet
                        // already provided GC information for the entire function).
                        if (m_dwFlags & CollapseFunclets) {
                            collapsingTargetFrame = m_FramePointer;
                        }
                    } else {
                        FAILFAST_OR_DAC_FAIL_UNCONDITIONALLY("Unexpected thunk encountered when unwinding out of a funclet.");
                    }
                } else if (category != InManagedCode) {
                    // Unwinding the current (non-funclet) managed frame revealed that its caller is one of the
                    // well-known assembly thunks.  Unwind through the thunk to find the next managed frame
                    // that should be yielded from the stack frame iterator.
                    // NOTE: It is generally possible for a sequence of multiple thunks to appear "on top of
                    // each other" on the stack (e.g., the CallDescrThunk can be used to invoke the
                    // UniversalTransitionThunk), but EH thunks can never appear in such sequences.

                    if (IsNonEHThunk(category)) {
                        // Unwind the current sequence of one or more thunks until the next managed frame is reached.
                        // NOTE: This can generate a conservative stack range if one or more of the thunks in the
                        // sequence report a conservative lower bound.
                        UnwindNonEHThunkSequence();
                    } else if (category == InThrowSiteThunk) {
                        // EH stack walks collide at the funclet invoke thunk and are never expected to encounter
                        // throw sites (except in illegal cases such as exceptions escaping from the managed
                        // exception dispatch code itself).
                        FAILFAST_OR_DAC_FAIL_MSG(!(m_dwFlags & ApplyReturnAddressAdjustment),
                            "EH stack walk is attempting to propagate an exception across a throw site.");

                        UnwindThrowSiteThunk();

                        if (m_dwFlags & CollapseFunclets) {
                            uintptr_t postUnwindSP = m_RegDisplay.SP;

                            if (m_pNextExInfo && (postUnwindSP > ((uintptr_t)dac_cast<TADDR>(m_pNextExInfo)))) {
                                // This GC stack walk has processed all managed exception frames associated with the
                                // current throw site, meaning it has now collided with the associated ExInfo.
                                exCollide = true;
                            }
                        }
                    } else {
                        FAILFAST_OR_DAC_FAIL_UNCONDITIONALLY("Unexpected thunk encountered when unwinding out of a non-funclet.");
                    }
                }

                if (exCollide) {
                    // OK, so we just hit (collided with) an exception throw point.  We continue by consulting the
                    // ExInfo.

                    // In the GC stackwalk, this means walking all the way off the end of the managed exception
                    // dispatch code to the throw site.  In the EH stackwalk, this means hitting the special funclet
                    // invoke ASM thunks.

                    // Double-check that the ExInfo that is being consulted is at or below the 'current' stack pointer
                    ASSERT(DEBUG_preUnwindSP <= (uintptr_t)m_pNextExInfo);

                    ASSERT(collapsingTargetFrame == NULL);

                    collapsingTargetFrame = HandleExCollide(m_pNextExInfo);
                }

                // Now that all assembly thunks and ExInfo collisions have been processed, it is guaranteed
                // that the next managed frame has been located.  The located frame must now be yielded
                // from the iterator with the one and only exception being cases where a managed frame must
                // be skipped due to funclet collapsing.

                ASSERT(m_pInstance->IsManaged(m_ControlPC));

                if (collapsingTargetFrame != NULL) {
                    // The iterator is positioned on a parent funclet or main code body in a function where GC
                    // information has already been reported by the leafmost funclet, implying that the current
                    // frame needs to be skipped by the GC stack walk.  In general, the GC stack walk must skip
                    // all parent frames that are "part of the same function" (i.e., have the same frame
                    // pointer).
                    ASSERT(m_dwFlags & CollapseFunclets);
                    CalculateCurrentMethodState();
                    ASSERT(IsValid());
                    FAILFAST_OR_DAC_FAIL(m_FramePointer == collapsingTargetFrame);

                    // Fail if the skipped frame has no associated conservative stack range (since any
                    // attached stack range is about to be dropped without ever being reported to the GC).
                    // This should never happen since funclet collapsing cases and only triggered when
                    // unwinding out of managed frames and never when unwinding out of the thunks that report
                    // conservative ranges.
                    FAILFAST_OR_DAC_FAIL(m_pConservativeStackRangeLowerBound == NULL);

                    STRESS_LOG0(LF_STACKWALK, LL_INFO10000, "[ KeepUnwinding ]\n");
                    goto UnwindOutOfCurrentManagedFrame;
                }

                // Before yielding this frame, indicate that it was located via an ExInfo collision as
                // opposed to normal unwind.
                if (exCollide)
                    m_dwFlags |= ExCollide;
            }

            // At this point, the iterator is in an invalid state if there are no more managed frames
            // on the current stack, and is otherwise positioned on the next managed frame to yield to
            // the caller.
            PrepareToYieldFrame();
        }
        #endregion
        #endregion
    }
}
