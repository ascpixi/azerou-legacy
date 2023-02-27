using System;
using System.Collections.Generic;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/ExceptionHandling.cs#L45
    internal unsafe struct RhEHClause
    {
        internal RhEHClauseKind _clauseKind;
        internal uint _tryStartOffset;
        internal uint _tryEndOffset;
        internal byte* _filterAddress;
        internal byte* _handlerAddress;
        internal void* _pTargetType;

        ///<summary>
        /// We expect the stackwalker to adjust return addresses to point at 'return address - 1' so that we
        /// can use an interval here that is closed at the start and open at the end.  When a hardware fault
        /// occurs, the IP is pointing at the start of the instruction and will not be adjusted by the
        /// stackwalker.  Therefore, it will naturally work with an interval that has a closed start and open
        /// end.
        ///</summary>
        public bool ContainsCodeOffset(uint codeOffset)
        {
            return ((codeOffset >= _tryStartOffset) &&
                    (codeOffset < _tryEndOffset));
        }
    }
}
