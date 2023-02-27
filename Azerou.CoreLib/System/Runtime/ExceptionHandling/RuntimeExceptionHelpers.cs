using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Runtime.ExceptionHandling
{
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/RuntimeExceptionHelpers.cs
    internal static class RuntimeExceptionHelpers
    {
        public static bool SafeToPerformRichExceptionSupport = false;
        public static OutOfMemoryException PreallocatedOOMException = new();
        private static bool allocatingOOMException = false; // used to catch infinite recursion

        /// <summary>
        /// Initializes the <see cref="RuntimeExceptionHelpers"/> class.
        /// </summary>
        public static void EarlyInitialize()
        {
            // We need to pre-allocate the OOM exception object, so that we don't fall into
            // an infinite loop of trying to allocate the exception while we don't have enough memory for it.
            PreallocatedOOMException = new OutOfMemoryException();
        }

        // This is the classlib-provided "get exception" function that will be invoked whenever the runtime
        // needs to throw an exception back to a method in a non-runtime module. The classlib is expected
        // to convert every code in the ExceptionIDs enum to an exception object.
        [RuntimeExport("GetRuntimeException")]
        public static Exception? GetRuntimeException(ExceptionIDs id)
        {
            if (!SafeToPerformRichExceptionSupport)
                return null;

            // This method is called by the runtime's EH dispatch code and is not allowed to leak exceptions
            // back into the dispatcher.
            try {
                // @TODO: this function should return pre-allocated exception objects, either frozen in the image
                // or preallocated during DllMain(). In particular, this function will be called when out of memory,
                // and failure to create an exception will result in infinite recursion and therefore a stack overflow.
                switch (id) {
                    case ExceptionIDs.OutOfMemory:
                        Exception outOfMemoryException = PreallocatedOOMException;

                        // If possible, try to allocate proper out-of-memory exception with error message and stack trace
                        if (!allocatingOOMException) {
                            allocatingOOMException = true;

                            try {
                                outOfMemoryException = new OutOfMemoryException();
                            }
                            catch {
                            }

                            allocatingOOMException = false;
                        }

                        return outOfMemoryException;
                    case ExceptionIDs.Arithmetic: return new ArithmeticException();
                    case ExceptionIDs.ArrayTypeMismatch: return new ArrayTypeMismatchException();
                    case ExceptionIDs.DivideByZero:  return new DivideByZeroException();
                    case ExceptionIDs.IndexOutOfRange: return new IndexOutOfRangeException();
                    case ExceptionIDs.InvalidCast: return new InvalidCastException();
                    case ExceptionIDs.Overflow: return new OverflowException();
                    case ExceptionIDs.NullReference: return new NullReferenceException();
                    case ExceptionIDs.AccessViolation:
                        Debug.Panic("An attempt to throw a AccessViolationException through GetRuntimeException has been made. This is not supported by the runtime.");
                        return null;
                    case ExceptionIDs.DataMisaligned: return new DataMisalignedException();
                    case ExceptionIDs.EntrypointNotFound: return new EntryPointNotFoundException();
                    case ExceptionIDs.AmbiguousImplementation: return new AmbiguousImplementationException();
                    default:
                        Debug.Panic("The runtime requires an exception for a case that this class library does not understand.");
                        return null;
                }
            }
            catch {
                return null; // returning null will cause the runtime to FailFast via the class library.
            }
        }
    
        // TODO: more stuff here
    }
}
