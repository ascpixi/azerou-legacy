// This is a slimmed down version of TransitionBlock, sourced from the default
// CoreCLR runtime. The original version can be found here:
//      https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Common/src/Internal/Runtime/TransitionBlock.cs#L4
// This version is stripped of support for architectures Azerou does not currently
// support. This is mainly for maintainability.

#if ARCH_AMD64
#define CALLDESCR_FPARGREGS                        // CallDescrWorker has FloatArgumentRegisters parameter
#define ENREGISTERED_RETURNTYPE_MAXSIZE
#define ENREGISTERED_RETURNTYPE_INTEGER_MAXSIZE
#define ENREGISTERED_PARAMTYPE_MAXSIZE
#else
#error Unknown architecture!
#endif

#pragma warning disable CS0649


// Provides an abstraction over platform specific calling conventions (specifically, the calling convention
// utilized by the JIT on that platform). The caller enumerates each argument of a signature in turn, and is
// provided with information mapping that argument into registers and/or stack locations.

using System;

namespace Internal.Runtime
{
    #region Architecture-specific
#if ARCH_AMD64
    struct ReturnBlock
    {
        public IntPtr returnValue;
    }

    struct ArgumentRegisters
    {
        public IntPtr rdx;
        public IntPtr rcx;
        public IntPtr r8;
        public IntPtr r9;
    }

    struct M128A
    {
        public IntPtr a;
        public IntPtr b;
    }

    struct FloatArgumentRegisters
    {
        public M128A d0;
        public M128A d1;
        public M128A d2;
        public M128A d3;
    }

    struct ArchitectureConstants
    {
        // To avoid corner case bugs, limit maximum size of the arguments with sufficient margin
        public const int MAX_ARG_SIZE = 0xFFFFFF;

        public const int NUM_ARGUMENT_REGISTERS = 4;
        public const int ARGUMENTREGISTERS_SIZE = NUM_ARGUMENT_REGISTERS * 8;
        public const int ENREGISTERED_RETURNTYPE_MAXSIZE = 8;
        public const int ENREGISTERED_RETURNTYPE_INTEGER_MAXSIZE = 8;
        public const int ENREGISTERED_RETURNTYPE_INTEGER_MAXSIZE_PRIMITIVE = 8;
        public const int ENREGISTERED_PARAMTYPE_MAXSIZE = 8;
        public const int STACK_ELEM_SIZE = 8;
        public static int StackElemSize(int size) { return (((size) + STACK_ELEM_SIZE - 1) & ~(STACK_ELEM_SIZE - 1)); }
    }
#endif
    #endregion

    /// <summary>
    /// TransitionBlock is layout of stack frame of method call, saved argument registers and saved callee saved registers. Even though not
    /// all fields are used all the time, we use uniform form for simplicity.
    /// </summary>
    internal struct TransitionBlock
    {
        public IntPtr m_returnBlockPadding;
        public ReturnBlock m_returnBlock;

        public static unsafe int GetOffsetOfReturnValuesBlock()
        {
            return sizeof(IntPtr);
        }

        public IntPtr m_alignmentPadding;
        public IntPtr m_ReturnAddress;
        public static unsafe int GetOffsetOfArgumentRegisters()
        {
            return sizeof(TransitionBlock);
        }

        // The transition block should define everything pushed by callee. The code assumes in number of places that
        // end of the transition block is caller's stack pointer.

        public static unsafe byte GetOffsetOfArgs()
        {
            return (byte)sizeof(TransitionBlock);
        }


        public static bool IsStackArgumentOffset(int offset)
        {
            int ofsArgRegs = GetOffsetOfArgumentRegisters();

            return offset >= (int)(ofsArgRegs + ArchitectureConstants.ARGUMENTREGISTERS_SIZE);
        }

        public static bool IsArgumentRegisterOffset(int offset)
        {
            int ofsArgRegs = GetOffsetOfArgumentRegisters();

            return offset >= ofsArgRegs && offset < (int)(ofsArgRegs + ArchitectureConstants.ARGUMENTREGISTERS_SIZE);
        }

        public static unsafe int GetArgumentIndexFromOffset(int offset)
        {
            return ((offset - GetOffsetOfArgumentRegisters()) / sizeof(IntPtr));
        }

        public static int GetStackArgumentIndexFromOffset(int offset)
        {
            return (offset - GetOffsetOfArgs()) / ArchitectureConstants.STACK_ELEM_SIZE;
        }

#if CALLDESCR_FPARGREGS
        public static bool IsFloatArgumentRegisterOffset(int offset)
        {
            return offset < 0;
        }

        public static int GetOffsetOfFloatArgumentRegisters()
        {
            return -GetNegSpaceSize();
        }
#endif

        public static unsafe int GetNegSpaceSize()
        {
            int negSpaceSize = 0;
#if CALLDESCR_FPARGREGS
            negSpaceSize += sizeof(FloatArgumentRegisters);
#endif
            return negSpaceSize;
        }

        // This pointer is in the first argument register by default
        public static int GetThisOffset() => GetOffsetOfArgumentRegisters();

        public const int InvalidOffset = -1;
    };
}