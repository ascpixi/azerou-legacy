using System;
using System.Collections.Generic;

namespace System.Runtime.ExceptionHandling
{
    internal enum HwExceptionCode : uint
    {
        STATUS_REDHAWK_NULL_REFERENCE = 0x00000000u,
        STATUS_REDHAWK_UNMANAGED_HELPER_NULL_REFERENCE = 0x00000042u,
        STATUS_REDHAWK_THREAD_ABORT = 0x00000043u,

        STATUS_DATATYPE_MISALIGNMENT = 0x80000002u,
        STATUS_ACCESS_VIOLATION = 0xC0000005u,
        STATUS_INTEGER_DIVIDE_BY_ZERO = 0xC0000094u,
        STATUS_INTEGER_OVERFLOW = 0xC0000095u,
    }
}
