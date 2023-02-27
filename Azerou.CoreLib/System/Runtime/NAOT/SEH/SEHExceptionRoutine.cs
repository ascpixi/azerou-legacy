using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT.SEH
{
    internal unsafe delegate SEHExceptionDisposition SEHExceptionRoutine(
        SEHExceptionRecord* ExceptionRecord,
        void* EstablisherFrame
    );
}
