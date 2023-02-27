using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT.GC
{
    // https://github.com/dotnet/runtime/blob/master/src/coreclr/inc/gcinfodecoder.h#L201
    internal enum GcInfoDecoderFlags
    {
        DECODE_EVERYTHING = 0x0,
        DECODE_SECURITY_OBJECT = 0x01,    // stack location of security object
        DECODE_CODE_LENGTH = 0x02,
        DECODE_VARARG = 0x04,
        DECODE_INTERRUPTIBILITY = 0x08,
        DECODE_GC_LIFETIMES = 0x10,
        DECODE_NO_VALIDATION = 0x20,
        DECODE_PSP_SYM = 0x40,
        DECODE_GENERICS_INST_CONTEXT = 0x80,    // stack location of instantiation context for generics
                                                // (this may be either the 'this' ptr or the instantiation secret param)
        DECODE_GS_COOKIE = 0x100,           // stack location of the GS cookie
        DECODE_FOR_RANGES_CALLBACK = 0x200,
        DECODE_PROLOG_LENGTH = 0x400,       // length of the prolog (used to avoid reporting generics context)
        DECODE_EDIT_AND_CONTINUE = 0x800,
        DECODE_REVERSE_PINVOKE_VAR = 0x1000,
        DECODE_RETURN_KIND = 0x2000,
    };

    /// <summary>
    /// A minimal implementation of the NAOT GcInfoDecoder object.
    /// Used only for exception handling purposes.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/gcinfodecoder.cpp
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct GcInfoDecoder
    {
        BitStreamReader m_Reader;
        uint m_InstructionOffset;

        bool m_IsVarArg;
        bool m_GenericSecretParamIsMD;
        bool m_GenericSecretParamIsMT;

#if ARCH_AMD64
        bool m_WantsReportOnlyLeaf;
#endif

        int m_GSCookieStackSlot;
        int m_ReversePInvokeFrameStackSlot;
        uint m_ValidRangeStart;
        uint m_ValidRangeEnd;
        int m_PSPSymStackSlot;
        int m_GenericsInstContextStackSlot;
        uint m_CodeLength;
        uint m_StackBaseRegister;
        uint m_SizeOfEditAndContinuePreservedArea;

        ReturnKind m_ReturnKind;

        //GcInfoDecoderFlags m_Flags;
        //byte* m_GcInfoAddress; // PTR_CBYTE

        //uint m_NumSafePoints;
        //uint m_SafePointIndex;

        //uint m_NumInterruptibleRanges;

        //uint m_SizeOfStackOutgoingAndScratchArea;

        uint m_Version;

        #region Constants
        public const int NO_GS_COOKIE = -1;
        public const int NO_PSP_SYM = -1;
        public const int NO_GENERICS_INST_CONTEXT = -1;
        public const uint NO_STACK_BASE_REGISTER = 0xffffffff;   // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L600
        public const int NO_REVERSE_PINVOKE_FRAME = -1;
        public const int GENERICS_INST_CONTEXT_STACK_SLOT_ENCBASE = 6;
        public const int PSP_SYM_STACK_SLOT_ENCBASE = 6;
        public const int GS_COOKIE_STACK_SLOT_ENCBASE = 6;       // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L635
        public const int CODE_LENGTH_ENCBASE = 8;
        public const int SIZE_OF_RETURN_KIND_IN_SLIM_HEADER = 2; // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L637
        public const int SIZE_OF_RETURN_KIND_IN_FAT_HEADER = 4;
        public const int STACK_BASE_REGISTER_ENCBASE = 3;
        public const int REVERSE_PINVOKE_FRAME_ENCBASE = 6;
        public const int NORM_PROLOG_SIZE_ENCBASE = 5;
        public const int NORM_EPILOG_SIZE_ENCBASE = 3;
        public const int SIZE_OF_EDIT_AND_CONTINUE_PRESERVED_AREA_ENCBASE = 4;
        public const uint NO_SIZE_OF_EDIT_AND_CONTINUE_PRESERVED_AREA = 0xffffffff;
        #endregion

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/gcinfodecoder.cpp#L86
        public GcInfoDecoder(GCInfoToken gcInfoToken, GcInfoDecoderFlags flags = GcInfoDecoderFlags.DECODE_EVERYTHING, uint breakOffset = 0)
        {
            m_Reader = new BitStreamReader((byte*)gcInfoToken.Info);
            m_InstructionOffset = breakOffset;
            // m_IsInterruptible = false;
            // m_ReturnKind(RT_Illegal)
            m_Version = gcInfoToken.Version;

            GcInfoHeaderFlags headerFlags;
            bool slimHeader = (m_Reader.ReadOneFast() == 0);
            // Use flag mask to bail out early if we already decoded all the pieces that caller requested
            int remainingFlags = flags == GcInfoDecoderFlags.DECODE_EVERYTHING ? ~0 : (int)flags;

            if (slimHeader) {
                headerFlags = (m_Reader.ReadOneFast() != 0 ? GcInfoHeaderFlags.GC_INFO_HAS_STACK_BASE_REGISTER : 0);
            } else {
                int numFlagBits = (int)((m_Version == 1) ? GcInfoHeaderFlags.GC_INFO_FLAGS_BIT_SIZE_VERSION_1 : GcInfoHeaderFlags.GC_INFO_FLAGS_BIT_SIZE);
                headerFlags = (GcInfoHeaderFlags)m_Reader.Read(numFlagBits);
            }

            m_IsVarArg = (headerFlags & GcInfoHeaderFlags.GC_INFO_IS_VARARG) != 0;
            int hasGSCookie = (int)(headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_GS_COOKIE);
            int hasPSPSym = (int)(headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_PSP_SYM);
            bool hasGenericsInstContext = (headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_MASK) != GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_NONE;
            m_GenericSecretParamIsMD = (headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_MASK) == GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_MD;
            m_GenericSecretParamIsMT = (headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_MASK) == GcInfoHeaderFlags.GC_INFO_HAS_GENERICS_INST_CONTEXT_MT;
            int hasStackBaseRegister = (int)(headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_STACK_BASE_REGISTER);

#if ARCH_AMD64
            m_WantsReportOnlyLeaf = ((headerFlags & GcInfoHeaderFlags.GC_INFO_WANTS_REPORT_ONLY_LEAF) != 0);
#endif

            int hasEncInfo = (int)(headerFlags & GcInfoHeaderFlags.GC_INFO_HAS_EDIT_AND_CONTINUE_INFO);
            int hasReversePInvokeFrame = (int)(headerFlags & GcInfoHeaderFlags.GC_INFO_REVERSE_PINVOKE_FRAME);
            
            int returnKindBits = (slimHeader) ? SIZE_OF_RETURN_KIND_IN_SLIM_HEADER : SIZE_OF_RETURN_KIND_IN_FAT_HEADER;
            m_ReturnKind = (ReturnKind)((uint)m_Reader.Read(returnKindBits));

            remainingFlags &= ~(int)(GcInfoDecoderFlags.DECODE_RETURN_KIND | GcInfoDecoderFlags.DECODE_VARARG);

            // #define DENORMALIZE_CODE_LENGTH(x) (x)       // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L639
            m_CodeLength = (uint)((uint)m_Reader.DecodeVarLengthUnsigned(CODE_LENGTH_ENCBASE));
            remainingFlags &= ~(int)(GcInfoDecoderFlags.DECODE_CODE_LENGTH);

            if (hasGSCookie != 0) {
                // Note that normalization as a code offset can be different than
                // normalization as code length

                // #define NORMALIZE_CODE_OFFSET(x) (x)
                uint normCodeLength = m_CodeLength;

                // Decode prolog/epilog information
                uint normPrologSize = (uint)m_Reader.DecodeVarLengthUnsigned(NORM_PROLOG_SIZE_ENCBASE) + 1;
                uint normEpilogSize = (uint)m_Reader.DecodeVarLengthUnsigned(NORM_EPILOG_SIZE_ENCBASE);

                m_ValidRangeStart = (uint)(normPrologSize);
                m_ValidRangeEnd = (uint)(normCodeLength - normEpilogSize);

                // _ASSERTE(m_ValidRangeStart < m_ValidRangeEnd);
                if (m_ValidRangeStart >= m_ValidRangeEnd) {
                    Debug.LogError("GcInfoDecoder::.ctor assert fail: " + m_ValidRangeStart + " < " + m_ValidRangeEnd);
                }
            } else if (hasGenericsInstContext) {
                // Decode prolog information
                uint normPrologSize = (uint)m_Reader.DecodeVarLengthUnsigned(NORM_PROLOG_SIZE_ENCBASE) + 1;
                m_ValidRangeStart = (uint)(normPrologSize);
                // satisfy asserts that assume m_GSCookieValidRangeStart != 0 ==> m_GSCookieValidRangeStart < m_GSCookieValidRangeEnd
                m_ValidRangeEnd = m_ValidRangeStart + 1;
            } else {
                m_ValidRangeStart = m_ValidRangeEnd = 0;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_PROLOG_LENGTH;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }

            // #define DENORMALIZE_STACK_SLOT(x) ((x)<<3)   // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L614

            // Decode the offset to the GS cookie.
            if (hasGSCookie != 0) {
                m_GSCookieStackSlot = (int)(m_Reader.DecodeVarLengthSigned(GS_COOKIE_STACK_SLOT_ENCBASE) << 3);
            } else {
                m_GSCookieStackSlot = NO_GS_COOKIE;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_GS_COOKIE;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }

            // Decode the offset to the PSPSym.
            // The PSPSym is relative to the caller SP on IA64 and the initial stack pointer before any stack allocation on X64 (InitialSP).
            if (hasPSPSym != 0) {
                m_PSPSymStackSlot = (int)(m_Reader.DecodeVarLengthSigned(PSP_SYM_STACK_SLOT_ENCBASE) << 3);
            } else {
                m_PSPSymStackSlot = NO_PSP_SYM;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_PSP_SYM;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }

            // Decode the offset to the generics type context.
            if (hasGenericsInstContext) {
                m_GenericsInstContextStackSlot = (int)(m_Reader.DecodeVarLengthSigned(GENERICS_INST_CONTEXT_STACK_SLOT_ENCBASE) << 3);
            } else {
                m_GenericsInstContextStackSlot = NO_GENERICS_INST_CONTEXT;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_GENERICS_INST_CONTEXT;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }

            // #define DENORMALIZE_STACK_BASE_REGISTER(x) ((x) ^ 5)

            if (hasStackBaseRegister != 0) {
                if (slimHeader) {
                    //m_StackBaseRegister = (uint)DENORMALIZE_STACK_BASE_REGISTER(0);
                    m_StackBaseRegister = (uint)((0) ^ 5);
                } else {
                    //m_StackBaseRegister = (uint)DENORMALIZE_STACK_BASE_REGISTER(m_Reader.DecodeVarLengthUnsigned(STACK_BASE_REGISTER_ENCBASE));
                    m_StackBaseRegister = (uint)((m_Reader.DecodeVarLengthUnsigned(STACK_BASE_REGISTER_ENCBASE)) ^ 5);
                }
            } else {
                m_StackBaseRegister = NO_STACK_BASE_REGISTER;
            }

            if (hasEncInfo != 0) {
                m_SizeOfEditAndContinuePreservedArea = (uint)m_Reader.DecodeVarLengthUnsigned(SIZE_OF_EDIT_AND_CONTINUE_PRESERVED_AREA_ENCBASE);
            } else {
                m_SizeOfEditAndContinuePreservedArea = NO_SIZE_OF_EDIT_AND_CONTINUE_PRESERVED_AREA;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_EDIT_AND_CONTINUE;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }

            if (hasReversePInvokeFrame != 0) {
                m_ReversePInvokeFrameStackSlot = (int)((m_Reader.DecodeVarLengthSigned(REVERSE_PINVOKE_FRAME_ENCBASE)) << 3);
            } else {
                m_ReversePInvokeFrameStackSlot = NO_REVERSE_PINVOKE_FRAME;
            }

            remainingFlags &= ~(int)GcInfoDecoderFlags.DECODE_REVERSE_PINVOKE_VAR;
            if (remainingFlags == 0) {
                // Bail, if we've decoded enough,
                return;
            }
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/gcinfodecoder.cpp#L571
        public uint GetStackBaseRegister() => m_StackBaseRegister;

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/gcinfodecoder.cpp#L497
        public int GetReversePInvokeFrameStackSlot() => m_ReversePInvokeFrameStackSlot;
    }
}
