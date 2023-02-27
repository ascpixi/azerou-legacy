using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.NAOT.PE;
using Azerou.Common.PE;

namespace System.Runtime.NAOT.SEH
{
    // This minimal Structured Exception Handling (SEH) implementation has been
    // sourced from ReactOS, and is only used for internal C# kernel exception halding.
    // ReactOS is licensed using the GNU Public License.
    internal static unsafe class StructuredExceptionHandling
    {
        #region Helper Macros
        // https://doxygen.reactos.org/d6/d42/freeldr_8h_source.html#l00024
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void* RVA(ulong b, ulong m)
            // #define RVA(m, b) ((PVOID)((ULONG_PTR)(b) + (ULONG_PTR)(m)))
            => ((void*)(b + m));

        // https://doxygen.reactos.org/da/dc1/umtypes_8h_source.html#l00085
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong ALIGN_DOWN_BY(void* size, int align)
            // #define ALIGN_DOWN_BY(size, align) ((ULONG_PTR)(size) & ~((ULONG_PTR)(align) - 1))
            => ((ulong)(uint*)(size) & ~(ulong)((uint*)(align) - 1));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong ALIGN_UP_BY(void* size, int align)
            // #define ALIGN_UP_BY(size, align) (ALIGN_DOWN_BY(((ULONG_PTR)(size) + align - 1), align))
            => (ALIGN_DOWN_BY(((uint*)(size) + align - 1), align));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void* ALIGN_UP_POINTER_BY(void* ptr, int align)
            // #define ALIGN_UP_POINTER_BY(ptr, align) ((PVOID)ALIGN_UP_BY(ptr, align))
            => ((void*) ALIGN_UP_BY(ptr, align));

        // TODO: Optimize the following two methods
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong AddSignedToUnsigned(ulong a, int b) => (b >= 0) ? a + (uint)b : a - (uint)(-b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong SubtractSignedFromUnsigned(ulong a, int b) => (b >= 0) ? a - (uint)b : a + (uint)(-b);
        #endregion

        /// <summary>
        /// Retrieves the invocation context of the function that precedes the specified function context.
        /// </summary>
        /// <remarks>
        /// Under Azerou, the implementation of this function is minimal, and does not equal the behavior of
        /// the Windows Structured Exception Handling (SEH) <c>RtlVirtualUnwind</c> function.
        /// </remarks>
        /// <param name="HandlerType">The handler type.</param>
        /// <param name="ImageBase">The base address of the module to which the function belongs.</param>
        /// <param name="ControlPc">The virtual address where control left the specified function.</param>
        /// <param name="FunctionEntry">The address of the function table entry for the specified function.</param>
        /// <param name="ContextRecord">A pointer to a <see cref="CONTEXT"/> structure that represents the context of the previous frame.</param>
        /// <param name="HandlerData">The location of the PC. If this parameter is 0, the PC is in the prologue, epilogue, or a null frame region of the function. If this parameter is 1, the PC is in the body of the function.</param>
        /// <param name="EstablisherFrame">A pointer to a FRAME_POINTERS structure that receives the establisher frame pointer value. The real frame pointer is defined only if InFunction is 1.</param>
        /// <param name="ContextPointers"><b>Under Azerou, this value must be NULL.</b></param>
        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a03c91b6c437066272ebc2c2fff051a4c
        internal static void* RtlVirtualUnwind(
            uint HandlerType,
            ulong ImageBase,
            ulong ControlPc,
            PERuntimeFunction* FunctionEntry,
            CPUContext* ContextRecord,
            void** HandlerData,
            ulong* EstablisherFrame,
            void* ContextPointers
        )
        {
            SEHUnwindInfo* UnwindInfo;
            uint* ControlRva, CodeOffset;
            uint i, Offset;
            SEHUnwindCode UnwindCode;
            byte Reg;
            uint* LanguageHandler;

            /* Get relative virtual address */
            uint ControlRvaInt = (uint)(ControlPc - ImageBase);
            ControlRva = (uint*)ControlRvaInt;

            /* Sanity checks */
            if ((ControlRvaInt < FunctionEntry->BeginAddress) ||
                 (ControlRvaInt >= FunctionEntry->EndAddress)) {
                return null;
            }

            /* Get a pointer to the unwind info */
            UnwindInfo = (SEHUnwindInfo*)RVA(ImageBase, FunctionEntry->UnwindData);

            /* The language specific handler data follows the unwind info */
            LanguageHandler = (uint*)ALIGN_UP_POINTER_BY(&UnwindInfo->UnwindCode[UnwindInfo->CountOfUnwindCodes], sizeof(uint));

            /* Calculate relative offset to function start */
            CodeOffset = ControlRva - FunctionEntry->BeginAddress;

            *EstablisherFrame = GetEstablisherFrame(ContextRecord, UnwindInfo, CodeOffset);

            /* Check if we are in the function epilog and try to finish it */
            if (((ulong)CodeOffset > UnwindInfo->SizeOfProlog) && (UnwindInfo->CountOfUnwindCodes > 0)) {
                if (RtlpTryToUnwindEpilog(ContextRecord, ControlPc, ContextPointers, ImageBase, FunctionEntry)) {
                    /* There's no exception routine */
                    return null;
                }
            }

            /* Skip all Ops with an offset greater than the current Offset */
            i = 0;
            while ((i < UnwindInfo->CountOfUnwindCodes) &&
                   (UnwindInfo->UnwindCode[i].CodeOffset > (ulong)CodeOffset)) {
                i += UnwindOpSlots(UnwindInfo->UnwindCode[i]);
            }

        RepeatChainedInfo:

            /* Process the remaining unwind ops */
            while (i < UnwindInfo->CountOfUnwindCodes) {
                UnwindCode = UnwindInfo->UnwindCode[i];
                switch (UnwindCode.UnwindOp) {
                    case SEHUnwindOpCode.PUSH_NONVOL:
                        Reg = UnwindCode.OpInfo;
                        PopReg(ContextRecord, ContextPointers, Reg);
                        i++;
                        break;

                    case SEHUnwindOpCode.ALLOC_LARGE:
                        if (UnwindCode.OpInfo != 0) {
                            Offset = *(uint*)(&UnwindInfo->UnwindCode[i + 1]);
                            ContextRecord->Rsp += Offset;
                            i += 3;
                        } else {
                            Offset = UnwindInfo->UnwindCode[i + 1].FrameOffset;
                            ContextRecord->Rsp += Offset * 8;
                            i += 2;
                        }
                        break;

                    case SEHUnwindOpCode.ALLOC_SMALL:
                        ContextRecord->Rsp += (ulong)(UnwindCode.OpInfo + 1) * 8;
                        i++;
                        break;

                    case SEHUnwindOpCode.SET_FPREG:
                        Reg = UnwindInfo->FrameRegister;
                        ContextRecord->Rsp = SubtractSignedFromUnsigned(GetReg(ContextRecord, Reg), (UnwindInfo->FrameOffset * 16));
                        i++;
                        break;

                    case SEHUnwindOpCode.SAVE_NONVOL:
                        Reg = UnwindCode.OpInfo;
                        Offset = UnwindInfo->UnwindCode[i + 1].FrameOffset;
                        SetRegFromStackValue(ContextRecord, ContextPointers, Reg, (ulong*)ContextRecord->Rsp + Offset);
                        i += 2;
                        break;

                    case SEHUnwindOpCode.SAVE_NONVOL_FAR:
                        Reg = UnwindCode.OpInfo;
                        Offset = *(uint*)(&UnwindInfo->UnwindCode[i + 1]);
                        SetRegFromStackValue(ContextRecord, ContextPointers, Reg, (ulong*)ContextRecord->Rsp + Offset);
                        i += 3;
                        break;

                    //case SEHUnwindOpCode.EPILOG:
                    //    i += 1;
                    //    break;

                    //case SEHUnwindOpCode.SPARE_CODE:
                    //    //ASSERT(FALSE);
                    //    i += 2;
                    //    break;

                    case SEHUnwindOpCode.SAVE_XMM128:
                        Reg = UnwindCode.OpInfo;
                        Offset = UnwindInfo->UnwindCode[i + 1].FrameOffset;
                        SetXmmRegFromStackValue(ContextRecord, ContextPointers, Reg, (Fp128*)ContextRecord->Rsp + Offset);
                        i += 2;
                        break;

                    case SEHUnwindOpCode.SAVE_XMM128_FAR:
                        Reg = UnwindCode.OpInfo;
                        Offset = *(uint*)(&UnwindInfo->UnwindCode[i + 1]);
                        SetXmmRegFromStackValue(ContextRecord, ContextPointers, Reg, (Fp128*)ContextRecord->Rsp + Offset);
                        i += 3;
                        break;

                    case SEHUnwindOpCode.PUSH_MACHFRAME:
                        /* OpInfo is 1, when an error code was pushed, otherwise 0. */
                        ContextRecord->Rsp += (ulong)UnwindCode.OpInfo * sizeof(ulong);

                        /* Now pop the MACHINE_FRAME (RIP/RSP only. And yes, "magic numbers", deal with it) */
                        ContextRecord->Rip = *(ulong*)(ContextRecord->Rsp + 0x00);
                        ContextRecord->Rsp = *(ulong*)(ContextRecord->Rsp + 0x18);
                        //ASSERT((i + 1) == UnwindInfo->CountOfUnwindCodes);
                        goto Exit;
                }
            }

            /* Check for chained info */
            if ((UnwindInfo->Flags & SEHUnwindInfoFlags.CHAININFO) != 0) {
                /* See https://docs.microsoft.com/en-us/cpp/build/exception-handling-x64?view=msvc-160#chained-unwind-info-structures */
                FunctionEntry = (PERuntimeFunction*)&(UnwindInfo->UnwindCode[(UnwindInfo->CountOfUnwindCodes + 1) & ~1]);
                UnwindInfo = (SEHUnwindInfo*)RVA(ImageBase, FunctionEntry->UnwindData);
                i = 0;
                goto RepeatChainedInfo;
            }

            /* Unwind is finished, pop new Rip from Stack */
            if (ContextRecord->Rsp != 0) {
                ContextRecord->Rip = *(ulong*)ContextRecord->Rsp;
                ContextRecord->Rsp += sizeof(ulong);
            }

        Exit:

            /* Check if we have a handler and return it */
            if ((UnwindInfo->Flags & (SEHUnwindInfoFlags)HandlerType & (SEHUnwindInfoFlags.EHANDLER | SEHUnwindInfoFlags.UHANDLER)) != 0) {
                *HandlerData = (LanguageHandler + 1);
                return RVA(ImageBase, *LanguageHandler);
            }

            return null;
        }

        /// <summary>
        /// Helper function that tries to unwind epilog instructions.
        /// </summary>
        /// <param name="Context"></param>
        /// <param name="ControlPc"></param>
        /// <param name="ContextPointers"></param>
        /// <param name="ImageBase"></param>
        /// <param name="FunctionEntry"></param>
        /// <returns><see langword="true"/> if we have been in an epilog and it could be unwound. <see langword="false"/> if the instructions were not allowed for an epilog.</returns>
        // https://docs.microsoft.com/en-us/cpp/build/unwind-procedure
        // https://docs.microsoft.com/en-us/cpp/build/prolog-and-epilog
        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#aa8d195541200b96879a2b6df3cb36d6c
        internal static bool RtlpTryToUnwindEpilog(
            CPUContext* Context,
            ulong ControlPc,
            void* ContextPointers,
            ulong ImageBase,
            PERuntimeFunction* FunctionEntry
        )
        {
            CPUContext LocalContext;
            byte* InstrPtr;
            uint Instr;
            byte Reg, Mod;
            ulong EndAddress;

            /* Make a local copy of the context */
            LocalContext = *Context;

            InstrPtr = (byte*)ControlPc;

            /* Check if first instruction of epilog is "add rsp, x" */
            Instr = *(uint*)InstrPtr;
            if ((Instr & 0x00fffdff) == 0x00c48148) {
                if ((Instr & 0x0000ff00) == 0x8300) {
                    /* This is "add rsp, 0x??" */
                    LocalContext.Rsp += Instr >> 24;
                    InstrPtr += 4;
                } else {
                    /* This is "add rsp, 0x???????? */
                    LocalContext.Rsp += *(uint*)(InstrPtr + 3);
                    InstrPtr += 7;
                }
            }
            /* Check if first instruction of epilog is "lea rsp, ..." */
            else if ((Instr & 0x38fffe) == 0x208d48) {
                /* Get the register */
                Reg = (byte)((Instr >> 16) & 0x7);

                /* REX.R */
                Reg += (byte)((Instr & 1) * 8);

                LocalContext.Rsp = GetReg(&LocalContext, Reg);

                /* Get adressing mode */
                Mod = (byte)((Instr >> 22) & 0x3);
                if (Mod == 0) {
                    /* No displacement */
                    InstrPtr += 3;
                } else if (Mod == 1) {
                    /* 1 byte displacement */
                    LocalContext.Rsp = AddSignedToUnsigned(LocalContext.Rsp, (sbyte)(Instr >> 24));
                    InstrPtr += 4;
                } else if (Mod == 2) {
                    /* 4 bytes displacement */
                    LocalContext.Rsp = AddSignedToUnsigned(LocalContext.Rsp, *(int*)(InstrPtr + 3));
                    InstrPtr += 7;
                }
            }

            /* Loop the following instructions before the ret */
            EndAddress = FunctionEntry->EndAddress + ImageBase - 1;
            while ((ulong)InstrPtr < EndAddress) {
                Instr = *(uint*)InstrPtr;

                /* Check for a simple pop */
                if ((Instr & 0xf8) == 0x58) {
                    /* Opcode pops a basic register from stack */
                    Reg = (byte)(Instr & 0x7);
                    PopReg(&LocalContext, ContextPointers, Reg);
                    InstrPtr++;
                    continue;
                }

                /* Check for REX + pop */
                if ((Instr & 0xf8fb) == 0x5841) {
                    /* Opcode is pop r8 .. r15 */
                    Reg = (byte)(((Instr >> 8) & 0x7) + 8);
                    PopReg(&LocalContext, ContextPointers, Reg);
                    InstrPtr += 2;
                    continue;
                }

                /* Opcode not allowed for Epilog */
                return false;
            }

            // check for popfq

            // also allow end with jmp imm, jmp [target], iretq

            /* Check if we are at the ret instruction */
            if ((ulong)InstrPtr != EndAddress) {
                /* If we went past the end of the function, something is broken! */
                //ASSERT((DWORD64)InstrPtr <= EndAddress);
                return false;
            }

            /* Make sure this is really a ret instruction */
            if (*InstrPtr != 0xc3) {
                //ASSERT(FALSE);
                return false;
            }

            /* Unwind is finished, pop new Rip from Stack */
            LocalContext.Rip = *(ulong*)LocalContext.Rsp;
            LocalContext.Rsp += sizeof(ulong);

            *Context = LocalContext;
            return true;
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a57ef599c611dcdefb93d5bda32af4819
        internal static ulong GetEstablisherFrame(CPUContext* Context, SEHUnwindInfo* UnwindInfo, uint* CodeOffset)
        {
            uint i;

            /* Check if we have a frame register */
            if (UnwindInfo->FrameRegister == 0) {
                /* No frame register means we use Rsp */
                return Context->Rsp;
            }

            if (((ulong)CodeOffset >= UnwindInfo->SizeOfProlog) ||
                ((UnwindInfo->Flags & SEHUnwindInfoFlags.CHAININFO) != 0)) {
                return GetReg(Context, UnwindInfo->FrameRegister) -
                       (ulong)UnwindInfo->FrameOffset * 16;
            }

            /* Loop all unwind ops */
            for (i = 0;
                 i < UnwindInfo->CountOfUnwindCodes;
                 i += UnwindOpSlots(UnwindInfo->UnwindCode[i])) {
                /* Skip codes past our code offset */
                if (UnwindInfo->UnwindCode[i].CodeOffset > (ulong)CodeOffset) {
                    continue;
                }

                /* Check for SET_FPREG */
                if (UnwindInfo->UnwindCode[i].UnwindOp == SEHUnwindOpCode.SET_FPREG) {
                    return GetReg(Context, UnwindInfo->FrameRegister) -
                               (ulong)UnwindInfo->FrameOffset * 16;
                }
            }

            return Context->Rsp;
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a9ace9ccebdf63147ae998d2680681b7f
        static ulong GetReg(CPUContext* Context, byte Reg)
        {
            return ((ulong*)(&Context->Rax))[Reg];
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a1544fd53fb72c4ac529d9a5b9c0cd28e
        static void PopReg(CPUContext* Context, void* ContextPointers, byte Reg)
        {
            SetRegFromStackValue(Context, ContextPointers, Reg, (ulong*)Context->Rsp);
            Context->Rsp += sizeof(ulong);
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a80af791c0ec8007aaf5bd7b4b7581021
        static void SetRegFromStackValue(CPUContext* Context, void* ContextPointers, byte Reg, ulong* ValuePointer)
        {
            SetReg(Context, Reg, *ValuePointer);

            // under Azerou, ContextPointers will always be NULL
            //if (ContextPointers != NULL)
            //{
            //    ContextPointers->IntegerContext[Reg] = ValuePointer;
            //}
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a78b2ccd05096b35688393fd4bdc25832
        static void SetReg(CPUContext* Context, byte Reg, ulong Value)
        {
            ((ulong*)(&Context->Rax))[Reg] = Value;
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#abf1d715b64bc14cafc7b227fd9d16f04
        static void SetXmmRegFromStackValue(CPUContext* Context, void* ContextPointers, byte Reg, Fp128* ValuePointer)
        {
            SetXmmReg(Context, Reg, *ValuePointer);
            //if (ContextPointers != NULL)
            //{
            //    ContextPointers->FloatingContext[Reg] = ValuePointer;
            //}
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a785da3a689cdb0b585a3e189e239bf46
        static void SetXmmReg(CPUContext* Context, byte Reg, Fp128 Value)
        {
            ((Fp128*)(&Context->Xmm0))[Reg] = Value;
        }

        // https://doxygen.reactos.org/d8/d2f/unwind_8c.html#a966d8765847156957762a8a74b411e06
        static uint UnwindOpSlots(SEHUnwindCode UnwindCode)
        {
            if ((UnwindCode.UnwindOp == SEHUnwindOpCode.ALLOC_LARGE) && (UnwindCode.OpInfo != 0)) {
                return 3;
            } else {
                return UnwindCode.UnwindOp switch
                {
                    SEHUnwindOpCode.PUSH_NONVOL => 0U,
                    SEHUnwindOpCode.ALLOC_LARGE => 1,
                    SEHUnwindOpCode.ALLOC_SMALL => 0,
                    SEHUnwindOpCode.SET_FPREG => 0,
                    SEHUnwindOpCode.SAVE_NONVOL => 1,
                    SEHUnwindOpCode.SAVE_NONVOL_FAR => 2,
                    SEHUnwindOpCode.EPILOG => 1,
                    SEHUnwindOpCode.SPARE_CODE => 2,
                    SEHUnwindOpCode.SAVE_XMM128 => 1,
                    SEHUnwindOpCode.SAVE_XMM128_FAR => 2,
                    SEHUnwindOpCode.PUSH_MACHFRAME => 0,
                    SEHUnwindOpCode.SET_FPREG_LARGE => 2,
                    _ => 0,
                } + 1;

                // return UnwindOpExtraSlotTable[UnwindCode.UnwindOp] + 1;
            }
        }
    }
}
