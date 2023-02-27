using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT.GC
{
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfodecoder.h#L224
    internal enum GcInfoHeaderFlags
    {
        GC_INFO_IS_VARARG = 0x1,
        // unused                           = 0x2, // was GC_INFO_HAS_SECURITY_OBJECT
        GC_INFO_HAS_GS_COOKIE = 0x4,
        GC_INFO_HAS_PSP_SYM = 0x8,
        GC_INFO_HAS_GENERICS_INST_CONTEXT_MASK = 0x30,
        GC_INFO_HAS_GENERICS_INST_CONTEXT_NONE = 0x00,
        GC_INFO_HAS_GENERICS_INST_CONTEXT_MT = 0x10,
        GC_INFO_HAS_GENERICS_INST_CONTEXT_MD = 0x20,
        GC_INFO_HAS_GENERICS_INST_CONTEXT_THIS = 0x30,
        GC_INFO_HAS_STACK_BASE_REGISTER = 0x40,
#if ARCH_AMD64
        GC_INFO_WANTS_REPORT_ONLY_LEAF = 0x80,
#endif
        GC_INFO_HAS_EDIT_AND_CONTINUE_INFO = 0x100,
        GC_INFO_REVERSE_PINVOKE_FRAME = 0x200,

        GC_INFO_FLAGS_BIT_SIZE_VERSION_1 = 9,
        GC_INFO_FLAGS_BIT_SIZE = 10,
    };
}
