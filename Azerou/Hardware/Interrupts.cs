using Azerou.Hardware.Emit;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Hardware
{
    internal class Interrupts
    {
        /// <summary>
        /// Emits a interrupt service routine wrapper that calls
        /// the handler at the given address.
        /// </summary>
        /// <param name="target">The location where to write the ISR.</param>
        /// <param name="handler">The C# method to call from the ISR stub.</param>
        /// <param name="saveXMM">Whether to save XMM registers. Saving XMM registers requires aligning the stack and 8 copies of 16 bytes.</param>
        /// <returns>The amount of bytes written.</returns>
        unsafe static nuint EmitISR(byte* target, delegate*<void> handler, bool saveXMM)
            => EmitISR(target, handler, requiresContext: false, saveXMM);

        /// <summary>
        /// Emits a interrupt service routine wrapper that calls the handler at
        /// the given address, providing the handler with a pointer to the saved
        /// register context.
        /// </summary>
        /// <param name="target">The location where to write the ISR.</param>
        /// <param name="handler">The C# method to call from the ISR stub.</param>
        /// <param name="saveXMM">Whether to save XMM registers. Saving XMM registers requires aligning the stack and 8 copies of 16 bytes.</param>
        /// <returns>The amount of bytes written.</returns>
        unsafe static nuint EmitISR(byte* target, delegate*<ref SavedRegisters, void> handler, bool saveXMM)
            => EmitISR(target, handler, requiresContext: true, saveXMM);

        unsafe static nuint EmitISR(byte* target, void* handler, bool requiresContext, bool saveXMM)
        {
            // WARNING: Extremely unsafe code. This needs extra caution,
            // as if this method fails, and we emit invalid code, the CPU
            // will attempt to execute garbage data when handling interrupts.
            X8664Emitter asm = new(target);
            asm.Push(X8664Emitter.Register.RBP);
            asm.Move(X8664Emitter.Register.RBP, X8664Emitter.Register.RSP);
            asm.PushRegisters64();

            if (requiresContext) {
                // Assuming the x86-64 ABI, we store the first parameter in RCX.
                asm.Move(X8664Emitter.Register.RCX, X8664Emitter.Register.RSP);
            }

            if (saveXMM) {
                asm.PushXMMRegisters(X8664Emitter.Register.RAX);
            }

            asm.Subtract(X8664Emitter.Register.RSP, 16);
            asm.Call(handler);
            asm.Add(X8664Emitter.Register.RSP, 16);

            if (saveXMM) {
                asm.PopXMMRegisters();
            }

            asm.PopRegisters64();
            asm.Pop(X8664Emitter.Register.RBP);
            asm.ReturnFromInterrupt64();
            return asm.NextInstructionPointer - (nuint)target;
        }
    }
}
