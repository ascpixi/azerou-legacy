
// Originally sourced from the .NET runtime, and modified for Azerou.
// 

using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionHandling;
using System.Runtime.InteropServices;
using System.Runtime.NAOT;
using Internal.Runtime;

// Disable: Filter expression is a constant. We know. We just can't do an unfiltered catch.
#pragma warning disable 7095

namespace System.Runtime.ExceptionHandling
{
    internal static unsafe partial class RuntimeExceptionHandling
    {
        /// <summary>
        /// Initializes runtime exception handling.
        /// </summary>
        internal static void Initialize()
        {
            
        }

        // Called from RhpThrowEx, which is a JIT helper that can be called by NAOT. See docs/compiler.md
        // for more information on these methods. RhpThrowEx is defined in Azerou.NativeLib/exceptions.asm.
        //    (calling convention: MS x64 ABI)
        //    (RCX: exception object) 
        [RuntimeExport("RhpThrowEx")]
        public static void RhpThrowEx(object exceptionObj)
        {
            Exception exception;

            if(exceptionObj == null) {
                // "throw null" means a NullReferenceException in vanilla CLR; lets emulate that
                exception = new NullReferenceException();
            }
            else if(exceptionObj is not Exception) {
                Debug.LogError($"Attempted to throw an object of type {exceptionObj.GetType()}.");
                exception = new Exception(exceptionObj.ToString());
            }
        }

#if false
        // Called from RhpRethrow. Similar to RhpThrowEx.
        //    (calling convention: MS x64 ABI)
        [RuntimeExport("RhpRethrow")]
        public static void RhpRethrow()
        {
            // This realistically should never be called, since we don't permit
            // try-catch handlers in Azerou.
            Debug.Panic("A 'rethrow' IL instruction has been generated.");
        }
#endif
    }
}