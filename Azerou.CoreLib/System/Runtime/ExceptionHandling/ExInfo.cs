using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.ExceptionHandling
{
    /// <summary>
    /// Specifies information about an exception that is about to be thrown.
    /// The fields in this structure may be filled in by the compiler.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/master/src/coreclr/nativeaot/Runtime/thread.h#L52
    [StructLayout(LayoutKind.Explicit)]
    internal unsafe /*ref*/ struct ExInfo
    {
        internal void Init(object exceptionObj, bool instructionFault = false)
        {
            _exception = exceptionObj;
            if (instructionFault)
                _kind |= ExKind.InstructionFaultFlag;
        }

        internal void Init(object exceptionObj, ref ExInfo rethrownExInfo)
        {
            _exception = exceptionObj;
            _kind = rethrownExInfo._kind | ExKind.RethrowFlag;
        }

        internal object ThrownException {
            get {
                return _exception;
            }
        }

        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_pPrevExInfo)]  internal void* _pPrevExInfo;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_pExContext)]   internal PAL_LIMITED_CONTEXT* _pExContext;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_exception)]    private object _exception;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_kind)]         internal ExKind _kind;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_passNumber)]   internal byte _passNumber;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_idxCurClause)] internal uint _idxCurClause;

        // normally initialized with C# in the default runtime
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_frameIter)]        internal StackFrameIterator _frameIter;
        [FieldOffset(AsmOffsets.OFFSETOF__ExInfo__m_notifyDebuggerSP)] volatile internal UIntPtr _notifyDebuggerSP;
    }
}
