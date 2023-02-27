using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.NAOT;

namespace System.Runtime.ExceptionHandling
{
    [StructLayout(LayoutKind.Explicit, Size = AsmOffsets.SIZEOF__PAL_LIMITED_CONTEXT)]
    internal struct PAL_LIMITED_CONTEXT
    {
        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__IP)]
        internal IntPtr IP;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rsp)]
        internal IntPtr Rsp;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rbp)]
        internal IntPtr Rbp;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rdi)]
        internal IntPtr Rdi;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rsi)]
        internal IntPtr Rsi;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rax)]
        internal IntPtr Rax;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Rbx)]
        internal IntPtr Rbx;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__R12)]
        internal IntPtr R12;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__R13)]
        internal IntPtr R13;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__R14)]
        internal IntPtr R14;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__R15)]
        internal IntPtr R15;

        // UIntNative  __explicit_padding__;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6)]
        internal Fp128 Xmm6;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm7)]
        internal Fp128 Xmm7;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm8)]
        internal Fp128 Xmm8;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm9)]
        internal Fp128 Xmm9;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm10)]
        internal Fp128 Xmm10;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm11)]
        internal Fp128 Xmm11;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm12)]
        internal Fp128 Xmm12;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm13)]
        internal Fp128 Xmm13;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm14)]
        internal Fp128 Xmm14;

        [FieldOffset(AsmOffsets.OFFSETOF__PAL_LIMITED_CONTEXT__Xmm15)]
        internal Fp128 Xmm15;
    }
}
