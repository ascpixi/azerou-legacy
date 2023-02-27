//using Internal.Runtime;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Runtime.ExceptionHandling;

//namespace System.Runtime.NAOT
//{
//    internal static class Classlib
//    {
//        /// <summary>
//        /// Gets the classlib function for the given function ID in the form of a
//        /// function pointer. This should only be used if the function needs to be accessed
//        /// dynamically at runtime.
//        /// </summary>
//        /// <param name="id"></param>
//        /// <returns></returns>
//        public unsafe static void* GetClasslibFunction(ClasslibFunctionId id)
//        {
//            switch (id) {
//                case ClasslibFunctionId.GetRuntimeException: {
//                    delegate*<ExceptionIDs, Exception?> func = &RuntimeExceptionHelpers.GetRuntimeException;
//                    return func;
//                }
//                case ClasslibFunctionId.FailFast: {
//                    delegate*<string, void> func = &Debug.Panic;
//                    return func;
//                }
//                case ClasslibFunctionId.UnhandledExceptionHandler: {
//                    return (void*)0;
//                }
//                case ClasslibFunctionId.AppendExceptionStackFrame: {
//                    return (void*)0;
//                }
//                case ClasslibFunctionId.GetSystemArrayEEType: {
//                    delegate*<MethodTable*> func = &Array.GetSystemArrayEEType;
//                    return func;
//                }
//                case ClasslibFunctionId.OnFirstChanceException: { 
//                }
//                    break;
//                case ClasslibFunctionId.OnUnhandledException:
//                    break;
//                case ClasslibFunctionId.IDynamicCastableIsInterfaceImplemented:
//                    break;
//                case ClasslibFunctionId.IDynamicCastableGetInterfaceImplementation:
//                    break;
//                case ClasslibFunctionId.ObjectiveCMarshalTryGetTaggedMemory:
//                    break;
//                case ClasslibFunctionId.ObjectiveCMarshalGetIsTrackedReferenceCallback:
//                    break;
//                case ClasslibFunctionId.ObjectiveCMarshalGetOnEnteredFinalizerQueueCallback:
//                    break;
//                default:
//                    break;
//            }
//        }
//    }
//}
