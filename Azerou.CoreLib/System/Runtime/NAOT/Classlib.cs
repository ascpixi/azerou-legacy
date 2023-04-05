using Internal.Runtime;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.ExceptionHandling;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    internal static class Classlib
    {
        /// <summary>
        /// Gets the classlib function for the given function ID in the form of a
        /// function pointer. This should only be used if the function needs to be accessed
        /// dynamically at runtime.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // This implementation is just for completeness sake. It won't realistically
        // be called from Azerou (we don't need classlib functionality, as the core
        // library is compiled in using a shared project).
        public unsafe static void* GetClasslibFunction(ClasslibFunctionId id)
        {
            switch (id) {
                case ClasslibFunctionId.GetRuntimeException: {
                    delegate*<ExceptionIDs, Exception?> func = &RuntimeExceptionHelpers.GetRuntimeException;
                    return func;
                }
                case ClasslibFunctionId.FailFast: {
                    delegate*<string, void> func = &Debug.Panic;
                    return func;
                }
                case ClasslibFunctionId.UnhandledExceptionHandler: {
                    return null;
                }
                case ClasslibFunctionId.AppendExceptionStackFrame: {
                    return null;
                }
                case ClasslibFunctionId.GetSystemArrayEEType: {
                    delegate*<MethodTable*> func = &Array.GetSystemArrayEEType;
                    return func;
                }
                case ClasslibFunctionId.OnFirstChanceException: {
                    return null;
                }
                case ClasslibFunctionId.OnUnhandledException: {
                    return null;
                }
                case ClasslibFunctionId.IDynamicCastableIsInterfaceImplemented: {
                    delegate*<IDynamicInterfaceCastable, MethodTable*, bool, bool> func = &IDynamicCastableSupport.IDynamicCastableIsInterfaceImplemented;
                    return func;
                }
                case ClasslibFunctionId.IDynamicCastableGetInterfaceImplementation: {
                    delegate*<IDynamicInterfaceCastable, MethodTable*, ushort, nint> func = &IDynamicCastableSupport.IDynamicCastableGetInterfaceImplementation;
                    return func;
                }
                default:
                    break;
            }

            return null;
        }
    }
}
