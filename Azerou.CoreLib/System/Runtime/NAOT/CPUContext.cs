using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

using ULONGLONG = System.UInt64;
using LONGLONG = System.Int64;

namespace System.Runtime.NAOT
{
    /// <summary>
    /// Defines the CONTEXT structure.
    /// </summary>
    // https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-context
    [StructLayout(LayoutKind.Explicit, Pack = 16)]
    internal unsafe struct CPUContext
    {
        // Register parameter home addresses.
        //      N.B. These fields are for convience - they could be used to extend the
        //           context record in the future.
        //
        [FieldOffset(0x000)] public ulong P1Home;
        [FieldOffset(0x008)] public ulong P2Home;
        [FieldOffset(0x010)] public ulong P3Home;
        [FieldOffset(0x018)] public ulong P4Home;
        [FieldOffset(0x020)] public ulong P5Home;
        [FieldOffset(0x028)] public ulong P6Home;

        // Control flags.
        [FieldOffset(0x030)] public int ContextFlags;
        [FieldOffset(0x034)] public int MxCsr;

        // Segment Registers and processor flags.
        [FieldOffset(0x038)] public ushort SegCs;
        [FieldOffset(0x03a)] public ushort SegDs;
        [FieldOffset(0x03c)] public ushort SegEs;
        [FieldOffset(0x03e)] public ushort SegFs;
        [FieldOffset(0x040)] public ushort SegGs;
        [FieldOffset(0x042)] public ushort SegSs;
        [FieldOffset(0x044)] public int EFlags;

        // Debug registers
        [FieldOffset(0x048)] public ulong Dr0;
        [FieldOffset(0x050)] public ulong Dr1;
        [FieldOffset(0x058)] public ulong Dr2;
        [FieldOffset(0x060)] public ulong Dr3;
        [FieldOffset(0x068)] public ulong Dr6;
        [FieldOffset(0x070)] public ulong Dr7;

        // GPRs
        [FieldOffset(0x078)] public ulong Rax;
        [FieldOffset(0x080)] public ulong Rcx;
        [FieldOffset(0x088)] public ulong Rdx;
        [FieldOffset(0x090)] public ulong Rbx;
        [FieldOffset(0x098)] public ulong Rsp;
        [FieldOffset(0x0a0)] public ulong Rbp;
        [FieldOffset(0x0a8)] public ulong Rsi;
        [FieldOffset(0x0b0)] public ulong Rdi;
        [FieldOffset(0x0b8)] public ulong R8;
        [FieldOffset(0x0c0)] public ulong R9;
        [FieldOffset(0x0c8)] public ulong R10;
        [FieldOffset(0x0d0)] public ulong R11;
        [FieldOffset(0x0d8)] public ulong R12;
        [FieldOffset(0x0e0)] public ulong R13;
        [FieldOffset(0x0e8)] public ulong R14;
        [FieldOffset(0x0f0)] public ulong R15;

        // Program counter
        [FieldOffset(0x0f8)] public ulong Rip;

        // Floating point state
        #region union
        [FieldOffset(0x100)] public XMM_SAVE_AREA32 FltSave;

        #region struct
        [FieldOffset(0x100)] public Fp128 _Header;
        public Fp128* Header {
            get {
                fixed(CPUContext* self = &this) {
                    return &self->_Header;
                }
            }
        }

        [FieldOffset(0x120)] public Fp128 _Legacy;
        public Fp128* Legacy {
            get {
                fixed (CPUContext* self = &this) {
                    return &self->_Legacy;
                }
            }
        }

        [FieldOffset(0x1A0)] public Fp128 Xmm0;
        [FieldOffset(0x1B0)] public Fp128 Xmm1;
        [FieldOffset(0x1C0)] public Fp128 Xmm2;
        [FieldOffset(0x1D0)] public Fp128 Xmm3;
        [FieldOffset(0x1E0)] public Fp128 Xmm4;
        [FieldOffset(0x1F0)] public Fp128 Xmm5;
        [FieldOffset(0x200)] public Fp128 Xmm6;
        [FieldOffset(0x210)] public Fp128 Xmm7;
        [FieldOffset(0x220)] public Fp128 Xmm8;
        [FieldOffset(0x230)] public Fp128 Xmm9;
        [FieldOffset(0x240)] public Fp128 Xmm10;
        [FieldOffset(0x250)] public Fp128 Xmm11;
        [FieldOffset(0x260)] public Fp128 Xmm12;
        [FieldOffset(0x270)] public Fp128 Xmm13;
        [FieldOffset(0x280)] public Fp128 Xmm14;
        [FieldOffset(0x290)] public Fp128 Xmm15;
        #endregion
        #endregion

        // Vector registers
        [FieldOffset(0x300)] public Fp128 _VectorRegister;
        public Fp128* VectorRegister {
            get {
                fixed(CPUContext* self = &this) {
                    return &self->_VectorRegister;
                }
            }
        }

        [FieldOffset(0x4a0)] public ulong VectorControl;

        // Special debug control registers
        [FieldOffset(0x4a8)] public ulong DebugControl;
        [FieldOffset(0x4b0)] public ulong LastBranchToRip;
        [FieldOffset(0x4b8)] public ulong LastBranchFromRip;
        [FieldOffset(0x4c0)] public ulong LastExceptionToRip;
        [FieldOffset(0x4c8)] public ulong LastExceptionFromRip;
    }


    [StructLayout(LayoutKind.Explicit, Pack = 16)]
    internal unsafe struct XMM_SAVE_AREA32
    {
        [FieldOffset(0)] public ushort ControlWord;
        [FieldOffset(2)] public ushort StatusWord;
        [FieldOffset(4)] public char TagWord;
        [FieldOffset(5)] public char Reserved1;
        [FieldOffset(6)] public ushort ErrorOpcode;
        [FieldOffset(8)] public uint ErrorOffset;
        [FieldOffset(12)] public ushort ErrorSelector;
        [FieldOffset(14)] public ushort Reserved2;
        [FieldOffset(16)] public uint DataOffset;
        [FieldOffset(20)] public ushort DataSelector;
        [FieldOffset(22)] public ushort Reserved3;
        [FieldOffset(24)] public uint MxCsr;
        [FieldOffset(28)] public uint MxCsrMask;

        [FieldOffset(32)] public Fp128 _FloatRegisters;
        public Fp128* FloatRegisters {
            get {
                fixed (XMM_SAVE_AREA32* self = &this) {
                    return &self->_FloatRegisters;
                }
            }
        }

        [FieldOffset(160)] public Fp128 _XmmRegisters;
        public Fp128* XmmRegisters {
            get {
                fixed (XMM_SAVE_AREA32* self = &this) {
                    return &self->_XmmRegisters;
                }
            }
        }

        [FieldOffset(416)] public char _Reserved4;
        public char* Reserved4 {
            get {
                fixed (XMM_SAVE_AREA32* self = &this) {
                    return &self->_Reserved4;
                }
            }
        }
    }
}
