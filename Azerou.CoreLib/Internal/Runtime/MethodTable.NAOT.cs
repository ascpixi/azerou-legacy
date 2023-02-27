using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.NAOT;

namespace Internal.Runtime
{
    // Methods that help with getting what would otherwise be implemented internally
    // in the NAOT (CoreRT) runtime.
    internal partial struct MethodTable
    {
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/inc/MethodTable.inl#L89
        public unsafe TypeManagerHandle* GetTypeManagerPtr()
        {
            uint cbOffset = GetFieldOffset(EETypeField.ETF_TypeManagerIndirection);

            fixed (MethodTable* pThis = &this) {
                if (!IsDynamicType) {
                    return (TypeManagerHandle*)FollowRelativePointer((int*)((byte*)pThis + cbOffset));
                } else {
                    return *(TypeManagerHandle**)((byte*)pThis + cbOffset);
                }
            }
        }

        /// <summary>
        /// Equivalent to the <c>RhpGetClasslibFunctionFromEEType</c> runtime export.
        /// </summary>
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/EHHelpers.cpp#L52
        public unsafe void* GetClasslibFunction(ClasslibFunctionId functionId)
        {
            return GetTypeManagerPtr()->value->GetClasslibFunction(functionId);
        }
    }
}
