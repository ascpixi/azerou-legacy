using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Hardware.Emit
{
    /// <summary>
    /// Creates x86-64 procedures by emitting raw instructions.
    /// </summary>
    // The emitter is limited to the stack, as it should only be used
    // with simple procedures. It should never be stored on the stack.
    // The emitter object fits into a single stack slot.
    internal unsafe ref struct X8664Emitter
    {
        byte* buffer;

        /// <summary>
        /// The address of the next instruction.
        /// </summary>
        public nuint NextInstructionPointer => (nuint)buffer;

        public X8664Emitter(byte* buffer)
        {
            this.buffer = buffer;
        }

        /// <summary>
        /// Call near, relative, displacement relative to next instruction.
        /// </summary>
        public void CallRelative32(int offset)
        {
            *buffer++ = 0xE8;
            *(int*)buffer = offset;
            buffer += sizeof(int);
        }

        /// <summary>
        /// Calls the procedure at the given address.
        /// </summary>
        public void Call(void* pointer)
        {
            nuint address = (nuint)pointer;

            // Calculate address relative from the instruction pointer
            // call rel32: Call near, relative, displacement relative to next instruction.
            long rel = unchecked((long)(address - NextInstructionPointer));
            if (rel is < int.MinValue or > int.MaxValue) {
                // Relative offset is too large to fit in the rel32 form.
                // We need to call it using the RAX register, as there is no
                // immediate 64-bit form.
                CallUsingRAX(address);
            } else {
                CallRelative32((int)rel);
            }
        }

        /// <summary>
        /// Calls the procedure at the given address, overwriting RAX with
        /// the pointer to the procedure, and using <c>call rax</c>.
        /// </summary>
        public void CallUsingRAX(nuint address)
        {
            *buffer++ = 0x48;           // rex prefix
            *buffer++ = 0xB8;           // MOV r64, imm64
            *(nuint*)buffer = address;  // (immediate)
            buffer += sizeof(nuint);

            *buffer++ = 0xFF; // CALL r/m64
            *buffer++ = 0xD0; // ModR/M: RAX
        }

        public enum RegisterREX : byte
        {
            R8 = 0,
            R9 = 1,
            R10 = 2,
            R11 = 3,
            R12 = 4,
            R13 = 5,
            R14 = 6,
            R15 = 7,
        }

        public enum Register : byte
        {
            RAX = 0,
            RCX = 1,
            RDX = 2,
            RBX = 3,
            RSP = 4,
            RBP = 5,
            RSI = 6,
            RDI = 7,
        }

        /// <summary>
        /// Pushes the given register.
        /// </summary>
        public void Push(Register target)
        {
            *buffer++ = (byte)(target + 0x50);
        }

        /// <summary>
        /// Pushes the given register with a REX prefix.
        /// </summary>
        public void Push(RegisterREX target)
        {
            *buffer++ = 0x41; // REX prefix
            *buffer++ = (byte)(target + 0x50);
        }

        /// <summary>
        /// Pops the given register. 
        /// </summary>
        public void Pop(Register target)
        {
            *buffer++ = (byte)(target + 0x58);
        }

        /// <summary>
        /// Pops the given register with a REX prefix.
        /// </summary>
        public void Pop(RegisterREX target)
        {
            *buffer++ = 0x41; // REX prefix
            *buffer++ = (byte)(target + 0x58);
        }

        /// <summary>
        /// Returns from a 64-bit interrupt service routine.
        /// </summary>
        public void ReturnFromInterrupt64()
        {
            *buffer++ = 0x48;
            *buffer++ = 0xCF;
        }

        /// <summary>
        /// Returns from a procedure.
        /// </summary>
        public void Return()
        {
            *buffer++ = 0xC3;
        }

        /// <summary>
        /// Moves data from register <paramref name="src"/> to <paramref name="dst"/>.
        /// </summary>
        public void Move(Register dst, Register src)
        {
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0x89; // mov
            // mod = 0b11, reg = dst, rm = src
            *buffer++ = (byte)((0b11 << 6) | ((byte)src << 3) | (byte)dst);
        }

        /// <summary>
        /// Moves data from register <paramref name="src"/> to <paramref name="dst"/>
        /// with the given displacement.
        /// </summary>
        public void Move(Register dst, Register src, sbyte displacement)
        {
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0x8B; // mov
            // mod = 0b10, reg = dst, rm = src
            *buffer++ = (byte)((0b01 << 6) | ((byte)src << 3) | (byte)dst);
            *buffer++ = unchecked((byte)displacement);
        }

        /// <summary>
        /// Moves an immediate value to <paramref name="dst"/>.
        /// </summary>
        public void Move(Register dst, uint immediate)
        {
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0xC7; // mov
            *buffer++ = (byte)((0b11 << 6) | (byte)dst);
            *(uint*)buffer = immediate;
            buffer += sizeof(uint);
        }

        /// <summary>
        /// Loads the effective address of <c>[src + displacement]</c> to <paramref name="dst"/>.
        /// </summary>
        public void LoadEffectiveAddress(Register dst, Register src, sbyte displacement)
        {
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0x8D; // lea
            // mod = 0b10, reg = dst, rm = src
            *buffer++ = (byte)((0b01 << 6) | ((byte)dst << 3) | (byte)src);

            if (src is Register.RSP) {
                *buffer++ = 0x24;
            }

            *buffer++ = unchecked((byte)displacement);
        }

        /// <summary>
        /// Adds <paramref name="value"/> to the <paramref name="dst"/> register.
        /// </summary>
        public void Add(Register dst, sbyte value)
        {
            // 83 /0 ib
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0x83; // add
            *buffer++ = (byte)((0b11 << 6) | (0 << 3) | (byte)dst);
            *buffer++ = unchecked((byte)value);
        }

        /// <summary>
        /// Subtracts <paramref name="value"/> from the <paramref name="dst"/> register.
        /// </summary>
        public void Subtract(Register dst, sbyte value)
        {
            // 83 /5 ib
            *buffer++ = 0x48; // REX.W
            *buffer++ = 0x83; // sub
            *buffer++ = (byte)((0b11 << 6) | (5 << 3) | (byte)dst);
            *buffer++ = unchecked((byte)value);
        }

        /// <summary>
        /// Pushes RAX, RCX, RDX, RBX, RSI, RDI, R8, R9, R10, R11, R12, R13,
        /// R14, and R15 to the stack.
        /// </summary>
        public void PushRegisters64()
        {
            Push(RegisterREX.R15);
            Push(RegisterREX.R14);
            Push(RegisterREX.R13);
            Push(RegisterREX.R12);
            Push(RegisterREX.R11);
            Push(RegisterREX.R10);
            Push(RegisterREX.R9);
            Push(RegisterREX.R8);
            Push(Register.RDI);
            Push(Register.RSI);
            Push(Register.RBX);
            Push(Register.RDX);
            Push(Register.RCX);
            Push(Register.RAX);
        }

        /// <summary>
        /// Pops R15, R14, R13, R12, R11, R10, R9, R8, RDI, RSI, RDX, RCX, RAX
        /// from the stack.
        /// </summary>
        public void PopRegisters64()
        {
            Pop(Register.RAX);
            Pop(Register.RCX);
            Pop(Register.RDX);
            Pop(Register.RBX);
            Pop(Register.RSI);
            Pop(Register.RDI);
            Pop(RegisterREX.R8);
            Pop(RegisterREX.R9);
            Pop(RegisterREX.R10);
            Pop(RegisterREX.R11);
            Pop(RegisterREX.R12);
            Pop(RegisterREX.R13);
            Pop(RegisterREX.R14);
            Pop(RegisterREX.R15);
        }
    }
}
