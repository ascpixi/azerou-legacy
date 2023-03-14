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
        private byte* buffer;

        /// <summary>
        /// The address of the next instruction.
        /// </summary>
        public nuint NextInstructionPointer => (nuint)buffer;

        /// <summary>
        /// Creates a new instance of the <see cref="X8664Emitter"/> structure,
        /// operating on the given buffer.
        /// </summary>
        public X8664Emitter(byte* buffer)
        {
            if (buffer == null) {
                throw new ArgumentNullException(nameof(buffer));
            }

            this.buffer = buffer;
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

        public enum XMMRegister : byte
        {
            XMM0,
            XMM1,
            XMM2,
            XMM3,
            XMM4,
            XMM5,
            XMM6,
            XMM7
        }

        const byte REXPrefix = 0b0100 << 4;
        const byte REX_W = REXPrefix | (1 << 3); // When 1, a 64-bit operand size is used.
        const byte REX_R = REXPrefix | (1 << 2); // This 1-bit value is an extension to the MODRM.reg field.
        const byte REX_X = REXPrefix | (1 << 1); // This 1-bit value is an extension to the SIB.index field.
        const byte REX_B = REXPrefix | (1 << 0); // This 1-bit value is an extension to the MODRM.rm field or the SIB.base field.

        const byte OperandSizeOverride = 0x66;
        const byte OpCodeSeq1 = 0x0F;

        static byte ModRM(byte mod, byte reg, byte rm)
            => (byte)((mod << 6) | (reg << 3) | rm);

        static byte SIB(byte scale, byte index, byte baseRegister)
            => (byte)((scale << 6) | (index << 3) | baseRegister);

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
            *buffer++ = REX_W;          // rex prefix
            *buffer++ = 0xB8;           // MOV r64, imm64
            *(nuint*)buffer = address;  // (immediate)
            buffer += sizeof(nuint);

            *buffer++ = 0xFF; // CALL r/m64
            *buffer++ = ModRM(0b11, 2, (byte)Register.RAX); // 2 = call opcode extension, not used as a register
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
            *buffer++ = REX_B;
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
            *buffer++ = REX_W;
            *buffer++ = 0xCF; // iret(q)
        }

        /// <summary>
        /// Returns from a procedure.
        /// </summary>
        public void Return()
        {
            *buffer++ = 0xC3; // ret
        }

        /// <summary>
        /// Moves data from register <paramref name="src"/> to <paramref name="dst"/>.
        /// </summary>
        public void Move(Register dst, Register src)
        {
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0x89;  // mov
            *buffer++ = ModRM(0b11, (byte)src, (byte)dst);
        }

        /// <summary>
        /// Moves data from register <paramref name="src"/> to <paramref name="dst"/>
        /// with the given displacement.
        /// </summary>
        public void Move(Register dst, Register src, sbyte displacement)
        {
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0x8B;  // mov
            // mod = 0b10, reg = dst, rm = src
            *buffer++ = ModRM(0b01, (byte)src, (byte)dst);
            *buffer++ = unchecked((byte)displacement);
        }

        /// <summary>
        /// Moves an immediate value to <paramref name="dst"/>.
        /// </summary>
        public void Move(Register dst, uint immediate)
        {
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0xC7;  // mov
            *buffer++ = ModRM(0b11, 0, (byte)dst);
            *(uint*)buffer = immediate;
            buffer += sizeof(uint);
        }

        /// <summary>
        /// Loads the effective address of <c>[src + displacement]</c> to <paramref name="dst"/>.
        /// </summary>
        public void LoadEffectiveAddress(Register dst, Register src, sbyte displacement)
        {
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0x8D;  // lea
            *buffer++ = ModRM(0b01, (byte)dst, (byte)src);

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
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0x83;  // add
            *buffer++ = ModRM(0b11, 0, (byte)dst);
            *buffer++ = unchecked((byte)value);
        }

        /// <summary>
        /// Subtracts <paramref name="value"/> from the <paramref name="dst"/> register.
        /// </summary>
        public void Subtract(Register dst, sbyte value)
        {
            // 83 /5 ib
            *buffer++ = REX_W; // REX.W
            *buffer++ = 0x83;  // sub
            *buffer++ = ModRM(0b11, 5, (byte)dst);
            *buffer++ = unchecked((byte)value);
        }

        /// <summary>
        /// Move aligned packed integer values from <paramref name="xmm1"/> to <paramref name="m128"/>.
        /// </summary>
        public void MoveAlignedDoubleQuadword(Register m128, XMMRegister xmm1)
        {
            *buffer++ = OperandSizeOverride;
            *buffer++ = OpCodeSeq1;
            *buffer++ = 0x7F; // movdqa xmm2/m128, xmm1
            *buffer++ = ModRM(0b00, (byte)xmm1, (byte)m128);
            *buffer++ = SIB(0b00, (byte)m128, (byte)m128);
        }

        /// <summary>
        /// Move aligned packed integer values from <paramref name="m128"/> to <paramref name="xmm1"/>.
        /// </summary>
        public void MoveAlignedDoubleQuadword(XMMRegister xmm1, Register m128)
        {
            *buffer++ = OperandSizeOverride;
            *buffer++ = OpCodeSeq1;
            *buffer++ = 0x6F; // movdqa xmm1, xmm2/m128
            *buffer++ = ModRM(0b00, (byte)xmm1, (byte)m128); // TODO: this won't work with all registers
            *buffer++ = SIB(0b00, (byte)m128, (byte)m128);
        }

        /// <summary>
        /// r/m64 AND imm8 (sign-extended).
        /// </summary>
        public void And(Register dst, sbyte immediate)
        {
            *buffer++ = REX_W;
            *buffer++ = 0x83; // and
            *buffer++ = ModRM(0b11, 4, (byte)dst);
            *buffer++ = unchecked((byte)immediate);
        }

        /// <summary>
        /// Aligns the stack on a 16-byte boundary, pushes the previous
        /// unaligned address, and pushes XMM0, XMM1, XMM2, XMM3, XMM4,
        /// XMM5, XMM6, XMM7.
        /// </summary>
        /// <param name="scratch1">A register to discard.</param>
        public void PushXMMRegisters(Register scratch1)
        {
            // We'll be aligning RSP, so we need to push the current one after aligning
            Move(scratch1, Register.RSP);
            And(Register.RSP, -16);
            Subtract(Register.RSP, 8); // Align next push
            Push(scratch1);

            for (int i = 0; i < 8; i++) {
                // Push all 8 registers
                Subtract(Register.RSP, 16);
                MoveAlignedDoubleQuadword(Register.RSP, (XMMRegister)i);
            }
        }

        /// <summary>
        /// Pops XMM0, XMM1, XMM2, XMM3, XMM4, XMM5, XMM6, XMM7, and
        /// pops the previously pushed unaligned address of the stack.
        /// </summary>
        public void PopXMMRegisters()
        {
            for (int i = 7; i >= 0; i--) {
                // Pop all 8 registers
                MoveAlignedDoubleQuadword((XMMRegister)i, Register.RSP);
                Add(Register.RSP, 16);
            }

            Pop(Register.RSP); // Pop the unaligned stack address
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
