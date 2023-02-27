#if BINARY_FORMAT_PE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.NAOT.GC;
using System.Runtime.NAOT.SEH;
using Azerou.Common.PE;
using size_t = System.UInt64;

namespace System.Runtime.NAOT.PE
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal unsafe struct CoffNativeMethodInfo
    {
        internal PERuntimeFunction* mainRuntimeFunction;
        internal PERuntimeFunction* runtimeFunction;
        internal bool executionAborted;
    };

    /// <summary>
    /// An NAOT runtime object. The code manager when compiling code to a COFF (PE) file.<br></br>
    /// <b>NOTE: The structure of this object differs from the default CoreRT implementation.</b>
    /// </summary>
    /// <remarks>
    /// The Azerou implementation of this class differs from the default CoreCLR implementation, as normally,
    /// the code manager would be initialized using RhRegisterOSModule, which in turn gets called by InitializeRuntime,
    /// which is defined in main.cpp (https://github.com/dotnet/corert/blob/master/src/Native/Bootstrap/main.cpp).
    /// </remarks>
    // NOTE: This object must be changed if the project won't be compiled to a COFF file!
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal unsafe struct CoffNativeCodeManager
    {
        internal IntPtr moduleBase;

        // Not present and not used in Azerou.
        //internal void* pvManagedCodeStartRange;
        //internal uint cbManagedCodeRange;

        internal PERuntimeFunction* pRuntimeFunctionTable;
        internal uint nRuntimeFunctionTable;

        // Not present and not used in Azerou.
        //internal void** pClasslibFunctions;
        //internal uint nClasslibFunctions;

        /// <summary>
        /// The global <see cref="CoffNativeCodeManager"/> instance.
        /// </summary>
        public static CoffNativeCodeManager Global;

        #region Constants
        internal const int UBF_FUNC_KIND_MASK = 0x03;
        internal const int UBF_FUNC_KIND_ROOT = 0x00;
        internal const int UBF_FUNC_KIND_HANDLER = 0x01;
        internal const int UBF_FUNC_KIND_FILTER = 0x02;

        internal const int UBF_FUNC_HAS_EHINFO = 0x04;
        internal const int UBF_FUNC_REVERSE_PINVOKE = 0x8;
        internal const int UBF_FUNC_HAS_ASSOCIATED_DATA = 0x10;
        #endregion

        /// <summary>
        /// Creates a new <see cref="CoffNativeCodeManager"/> instance. Azerou intrinsic.
        /// </summary>
        /// <param name="moduleBase">The image base where the main PE file can be found.</param>
        // This constructor is intrinsic to Azerou.
        public CoffNativeCodeManager(IntPtr moduleBase)
        {
            if(moduleBase == IntPtr.Zero) {
                Debug.Panic("CoffNativeCodeManager::.ctor called with a NULL module base");
            }

            this.moduleBase = moduleBase;

            var pe = PECoffHeader.ReadPE((void*)moduleBase);

            // locate the .pdata section - this section is simply an array of RUNTIME_FUNCTION structures on x64
            // see https://learn.microsoft.com/en-us/windows/win32/debug/pe-format#the-pdata-section for more info
            var exceptionDataSection = pe->FindSectionByName(".pdata");

            if(exceptionDataSection == null) {
                Debug.Panic("No .pdata exception section in the kernel binary - cannot initialize exception support");
            }

            // nRuntimeFunctionTable - amount of PERuntimeFunctions in the given pRuntimeFunctionTable
            nRuntimeFunctionTable = exceptionDataSection->VirtualSize / (uint)sizeof(PERuntimeFunction);

            // pRuntimeFunctionTable - pointer to a table of PERuntimeFunction structures
            pRuntimeFunctionTable = (PERuntimeFunction*)((ulong)moduleBase + exceptionDataSection->PointerToRawData);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static size_t ALIGN_UP(size_t val, size_t alignment)
        {
            size_t result = (val + (alignment - 1)) & ~(alignment - 1);
            return result;
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L98
        static void* GetUnwindDataBlob(IntPtr moduleBase, PERuntimeFunction* pRuntimeFunction, size_t* pSize)
        {
            var pUnwindInfo = (SEHUnwindInfo*)(moduleBase + pRuntimeFunction->UnwindInfoAddress);

            // Chained unwind info is not supported at this time
            if((pUnwindInfo->Flags & SEHUnwindInfoFlags.CHAININFO) != 0) {
                Debug.LogError("CoffNativeCodeManager::GetUnwindDataBlob assert failed: chained unwind info not supported");
            }

            size_t size = SEHUnwindInfo.OFFSETOF__UnwindCode + ((uint)sizeof(SEHUnwindCode) * pUnwindInfo->CountOfUnwindCodes);

            if ((pUnwindInfo->Flags & (SEHUnwindInfoFlags.EHANDLER | SEHUnwindInfoFlags.UHANDLER)) != 0) {
                // Personality routine
                size = ALIGN_UP(size, sizeof(uint)) + sizeof(uint);
            }

            *pSize = size;

            return pUnwindInfo;
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L315
        internal void* GetFramePointer(NAOTMethodInfo* pMethInfo, REGDISPLAY* pRegisterSet)
        {
            var pMethodInfo = (CoffNativeMethodInfo*)pMethInfo;

            size_t unwindDataBlobSize;
            void* pUnwindDataBlob = GetUnwindDataBlob(moduleBase, pMethodInfo->runtimeFunction, &unwindDataBlobSize);

            byte unwindBlockFlags = *((byte*)pUnwindDataBlob + unwindDataBlobSize);

            // Return frame pointer for methods with EH and funclets
            if ((unwindBlockFlags & UBF_FUNC_HAS_EHINFO) != 0 || (unwindBlockFlags & UBF_FUNC_KIND_MASK) != UBF_FUNC_KIND_ROOT) {
                return (void*)(*pRegisterSet->pRbp);
            }

            return (void*)0;
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L246
        internal bool FindMethodInfo(void* ControlPC, NAOTMethodInfo* pMethodInfoOut)
        {
            // Stackwalker may call this with ControlPC that does not belong to this code manager
            //if (
            //    ((nuint)ControlPC < (nuint)pvManagedCodeStartRange) || 
            //    ((nuint)pvManagedCodeStartRange + cbManagedCodeRange <= (nuint)ControlPC))
            //{
            //    Debug.LogDebug("Could not find the method info for " + (ulong)ControlPC + "; out of range");
            //    return false;
            //}

            var pMethodInfo = (CoffNativeMethodInfo*)pMethodInfoOut;
            nuint relativePC = (nuint)ControlPC - (nuint)moduleBase;
            int MethodIndex = LookupUnwindInfoForMethod((uint)relativePC, pRuntimeFunctionTable, 0, (int)(nRuntimeFunctionTable - 1));

            if (MethodIndex < 0) {
                Debug.LogDebug("Could not find the method info for " + (ulong)ControlPC + "; LookupUnwindInfoForMethod failed");
                return false;
            }

            PERuntimeFunction* pRuntimeFunction = pRuntimeFunctionTable + MethodIndex;

            pMethodInfo->runtimeFunction = pRuntimeFunction;

            // The runtime function could correspond to a funclet.  We need to get to the
            // runtime function of the main method.
            for (; ; )
            {
                size_t unwindDataBlobSize;
                void* pUnwindDataBlob = GetUnwindDataBlob(moduleBase, pRuntimeFunction, &unwindDataBlobSize);

                byte unwindBlockFlags = *((byte*)(pUnwindDataBlob) + unwindDataBlobSize);
                if ((unwindBlockFlags & UBF_FUNC_KIND_MASK) == UBF_FUNC_KIND_ROOT)
                    break;

                pRuntimeFunction--;
            }

            pMethodInfo->mainRuntimeFunction = pRuntimeFunction;

            pMethodInfo->executionAborted = false;

            return true;
        }

        // https://github.com/dotnet/runtime/blob/master/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L189
        static int LookupUnwindInfoForMethod(uint relativePc, PERuntimeFunction* pRuntimeFunctionTable, int low, int high)
        {
            // Binary search the RUNTIME_FUNCTION table
            // Use linear search once we get down to a small number of elements
            // to avoid Binary search overhead.
            while (high - low > 10) {
                int middle = low + ((high - low) / 2);

                PERuntimeFunction* pFunctionEntryI = pRuntimeFunctionTable + middle;
                if (relativePc < pFunctionEntryI->BeginAddress) {
                    high = middle - 1;
                } else {
                    low = middle;
                }
            }

            for (int i = low; i < high; i++) {
                PERuntimeFunction* pNextFunctionEntry = pRuntimeFunctionTable + (i + 1);
                if (relativePc < pNextFunctionEntry->BeginAddress) {
                    high = i;
                    break;
                }
            }

            PERuntimeFunction* pFunctionEntry = pRuntimeFunctionTable + high;
            if (relativePc >= pFunctionEntry->BeginAddress) {
                return high;
            }

            Debug.LogError("CoffNativeCodeManager::LookupUnwindInfoForMethod failed; invalid code address");
            return -1;
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L427
        internal nuint GetConservativeUpperBoundForOutgoingArgs(NAOTMethodInfo* pMethodInfo, REGDISPLAY* pRegisterSet)
        {
            // Return value
            nuint upperBound;
            var pNativeMethodInfo = (CoffNativeMethodInfo*)pMethodInfo;

            size_t unwindDataBlobSize;
            void* pUnwindDataBlob = GetUnwindDataBlob(moduleBase, pNativeMethodInfo->runtimeFunction, &unwindDataBlobSize);
            byte* p = ((byte*)pUnwindDataBlob) + unwindDataBlobSize;
            byte unwindBlockFlags = *p++;

            if ((unwindBlockFlags & UBF_FUNC_HAS_ASSOCIATED_DATA) != 0)
                p += sizeof(Int32);

            if ((unwindBlockFlags & UBF_FUNC_REVERSE_PINVOKE) != 0) {
                IntPtr basePointer = *pRegisterSet->pRbp;

                // Get the method's GC info
                var decoder = new GcInfoDecoder(new GCInfoToken(p), GcInfoDecoderFlags.DECODE_REVERSE_PINVOKE_VAR);
                uint stackBasedRegister = decoder.GetStackBaseRegister();

                if (stackBasedRegister == GcInfoDecoder.NO_STACK_BASE_REGISTER) {
                    basePointer = pRegisterSet->SP;
                } else {
                    basePointer = *pRegisterSet->pRbp;
                }
                // Reverse PInvoke case.  The embedded reverse PInvoke frame is guaranteed to reside above
                // all outgoing arguments.
                int slot = decoder.GetReversePInvokeFrameStackSlot();
                upperBound = ((nuint)basePointer + (nuint)slot);
            } else {
                // Check for a pushed RBP value
                if (GetFramePointer(pMethodInfo, pRegisterSet) == (void*)0) {
                    // Unwind the current method context to get the caller's stack pointer
                    // and obtain the upper bound of the callee is the value just below the caller's return address on the stack
                    size_t EstablisherFrame;
                    void* HandlerData;
                    CPUContext context;
                    context.Rsp = (ulong)pRegisterSet->SP;
                    context.Rbp = (ulong)*pRegisterSet->pRbp;
                    context.Rip = (ulong)pRegisterSet->IP;

                    // This was originally a WinApi call to RtlVirtualUnwind. Of course, we don't
                    // have those in Azerou, so this has to be implemented manually.
                    StructuredExceptionHandling.RtlVirtualUnwind(
                        0, // NULL                                              // HandlerType
                        (ulong)moduleBase, // dac_cast<TADDR>(m_moduleBase),    // ImageBase                        
                        (ulong)pRegisterSet->IP,                                // ControlPc
                        pNativeMethodInfo->runtimeFunction,                     // FunctionEntry
                        &context,                                               // ContextRecord
                        &HandlerData,                                           // HandlerData
                        &EstablisherFrame,                                      // EstablisherFrame
                        (void*)0 // NULL                                        // ContextPointers
                    );

                    upperBound = (nuint)(context.Rsp - (ulong)sizeof(void*));
                } else {
                    // In amd64, it is guaranteed that if there is a pushed RBP
                    // value at the top of the frame it resides above all outgoing arguments.  Unlike x86,
                    // the frame pointer generally points to a location that is separated from the pushed RBP
                    // value by an offset that is recorded in the info header.  Recover the address of the
                    // pushed RBP value by subtracting this offset.
                    upperBound = (nuint)(*pRegisterSet->pRbp) - ((SEHUnwindInfo*)pUnwindDataBlob)->FrameOffset;
                }
            }

            return upperBound;
        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L537
        internal bool UnwindStackFrame(NAOTMethodInfo* pMethodInfo, REGDISPLAY* pRegisterSet, PInvokeTransitionFrame** ppPreviousTransitionFrame)
        {

        }

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/windows/CoffNativeCodeManager.cpp#L290
        internal bool IsFunclet(NAOTMethodInfo* pMethInfo) // parameter naming kept in sync with .NET
        {
            var pMethodInfo = (CoffNativeMethodInfo*)pMethInfo;

            size_t unwindDataBlobSize;
            void* pUnwindDataBlob = GetUnwindDataBlob(moduleBase, pMethodInfo->runtimeFunction, &unwindDataBlobSize);

            byte unwindBlockFlags = *((byte*)pUnwindDataBlob + unwindDataBlobSize);

            // A funclet will have an entry in funclet to main method map
            return (unwindBlockFlags & UBF_FUNC_KIND_MASK) != UBF_FUNC_KIND_ROOT;
        }
    }
}
#endif