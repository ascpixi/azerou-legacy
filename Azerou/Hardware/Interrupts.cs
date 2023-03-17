using Azerou.Hardware.Emit;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static Azerou.Hardware.Emit.X8664Emitter;

namespace Azerou.Hardware
{
    internal static class Interrupts
    {
        static IDT idt;
        static ISRMemoryRegion interruptHandlers;

        // Interrupt vector mapping:
        const int AmountOfISRsDefined =
            (31 - 0) +      // 0 - 31, protected mode exceptions
            (32 - 48);      // 32 - 48, remapped IRQs
        // We remap IRQs from their usual mapping to 32 - 48, as normally
        // the default mappings conflict with the protected mode exception
        // vectors reserved by Intel. This is a design flaw by IBM.

        /// <summary>
        /// Represents the currently loaded Interrupt Descriptor Table.
        /// </summary>
        public static IDT InterruptDescriptors => idt;

        /// <summary>
        /// Represents a region of memory reserved for interrupt service routines.
        /// </summary>
        // Reserve 256 bytes for the each ISR.
        [StructLayout(LayoutKind.Explicit, Size = AmountOfISRsDefined * 256)]
        struct ISRMemoryRegion
        {
            unsafe byte** Entries {
                get {
                    fixed (ISRMemoryRegion* self = &this) {
                        return (byte**)self;
                    }
                }
            }

            public unsafe byte* this[uint idx] {
                get => Entries[idx];
                set => Entries[idx] = value;
            }
        }

        /// <summary>
        /// Initializes interrupt handling support.
        /// </summary>
        public static unsafe void Initialize()
        {
            idt = new IDT();

            fixed(ISRMemoryRegion* isrRegionT = &interruptHandlers) {
                byte* isrRegion = (byte*)isrRegionT;

                // Initialize CPU exception handlers.
                idt[0] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleDivideByZero, false);
                idt[1] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleDebugException, false);
                idt[2] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleNMI, false);
                idt[3] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleBreakpoint, false, usermodeCanInvoke: true);
                idt[4] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleOverflow, false);
                idt[5] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleBoundRangeExceeded, false);
                idt[6] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleInvalidOpCode, false);
                idt[7] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleDeviceNotAvailable, false);
                idt[8] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleDoubleFault, false);
                // idt[9] was "Coprocessor Segment Overrun", now is reserved
                idt[10] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleInvalidTSS, false);
                idt[11] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleSegmentNotPresent, false);
                idt[12] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleStackSegmentFault, false);
                idt[13] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleGeneralProtectionFault, false);
                idt[14] = EmitNextISR(ref isrRegion, &CPUExceptions.HandlePageFault, false);
                // idt[15] is reserved
                idt[16] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleX87Error, false);
                idt[17] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleAlignmentError, false);
                idt[18] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleMachineCheckError, false);
                idt[19] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleSIMDException, false);
                idt[20] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleVirtualizationException, false);
                idt[21] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleControlProtectionException, false);
                // idt[22] to idt[27] is reserved
                idt[28] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleHypervisorInjectionException, false);
                idt[29] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleVMMCommunicationException, false);
                idt[30] = EmitNextISR(ref isrRegion, &CPUExceptions.HandleSecurityException, false);
                // idt[31] is reserved

                // Initialize IRQ handlers. We remap them so that IRQ0 is interrupt vector 32.
                idt[32] = EmitNextISR(ref isrRegion, &IRQs.HandleIRQ0, false);
            }
        }

        static unsafe IDTEntry CreateDescriptor(byte* region, bool usermodeCanInvoke)
        {
            return new IDTEntry()
            {
                DescriptorPrivilegeLevel = usermodeCanInvoke ? (byte)3 : (byte)0,
                GateType = IDTGateType.InterruptGate64,
                SegmentSelector = 0x8,
                ISRAddress = (nuint)region,
            };
        }

        static unsafe IDTEntry EmitNextISR(ref byte* region, delegate*<void> handler, bool saveXMM, bool usermodeCanInvoke = false)
        {
            // The descriptor will point to the emitted ISR code.
            var entry = CreateDescriptor(region, usermodeCanInvoke);
            region += EmitISR(region, handler, saveXMM);
            return entry;
        }

        static unsafe IDTEntry EmitNextISR(ref byte* region, delegate*<ulong, void> handler, bool saveXMM, bool usermodeCanInvoke = false)
        {
            var entry = CreateDescriptor(region, usermodeCanInvoke);
            region += EmitISR(region, handler, saveXMM);
            return entry;
        }

        unsafe static nuint EmitISR(byte* target, delegate*<void> handler, bool saveXMM)
            => EmitISR(target, handler, requiresContext: false, popErrorCode: false, saveXMM);

        unsafe static nuint EmitISR(byte* target, delegate*<ulong, void> handler, bool saveXMM)
            => EmitISR(target, handler, requiresContext: false, popErrorCode: true, saveXMM);

        unsafe static nuint EmitISR(byte* target, delegate*<ref SavedRegisters, void> handler, bool saveXMM)
            => EmitISR(target, handler, requiresContext: true, popErrorCode: false, saveXMM);

        unsafe static nuint EmitISR(byte* target, void* handler, bool requiresContext, bool popErrorCode, bool saveXMM)
        {
            // WARNING: Extremely unsafe code. This needs extra caution,
            // as if this method fails, and we emit invalid code, the CPU
            // will attempt to execute garbage data when handling interrupts.
            X8664Emitter asm = new(target);
            asm.Push(Register.RBP);
            asm.Move(Register.RBP, Register.RSP);

            // RBP now points to pushed previous RBP.
            //              ┌──────────────┐
            //       low    │    SS:RSP    │  -32/-40
            //              ├──────────────┤
            //              │    RFLAGS    │  -24/-32
            //              ├──────────────┤
            //              │      CS      │  -16/-24
            //              ├──────────────┤
            //              │      RIP     │  -8/-16
            //              ├┄┄┄┄┄┄┄┄┄┄┄┄┄┄┤
            //              ┆  Error Code  ┆   NaN/-8
            //              ├┄┄┄┄┄┄┄┄┄┄┄┄┄┄┤
            //        high  │   prev. RBP  │   0   <- RSP, RBP
            //              └──────────────┘
            // After pushing any value, RBP will still point to the previous RBP,
            // meaning we can use it as an anchor.
            asm.PushRegisters64();

            // Argument order: RCX, RDX.
            if(popErrorCode) {
                asm.Move(Register.RCX, Register.RBP, -8);
            }

            if (requiresContext) {
                // Assuming the x86-64 ABI, we store the first parameter in RCX.
                asm.Move(popErrorCode ? Register.RDX : Register.RCX, Register.RSP);
            }

            if (saveXMM) {
                asm.PushXMMRegisters();
            }

            asm.Subtract(Register.RSP, 16);
            asm.Call(handler);
            asm.Add(Register.RSP, 16);

            if (saveXMM) {
                asm.PopXMMRegisters();
            }

            asm.PopRegisters64();
            asm.Pop(Register.RBP);
            
            if(popErrorCode) {
                asm.Subtract(Register.RSP, 8);
            }

            asm.ReturnFromInterrupt64();
            return asm.NextInstructionPointer - (nuint)target;
        }
    }
}
