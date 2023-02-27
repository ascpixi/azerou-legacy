using System;
using System.Collections.Generic;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/ExceptionHandling.cs#L37
    internal enum RhEHClauseKind
    {
        RH_EH_CLAUSE_TYPED = 0,
        RH_EH_CLAUSE_FAULT = 1,
        RH_EH_CLAUSE_FILTER = 2,
        RH_EH_CLAUSE_UNUSED = 3,
    }
}
