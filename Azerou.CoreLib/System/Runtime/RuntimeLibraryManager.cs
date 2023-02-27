using Internal.Runtime;
using Internal.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.ExceptionHandling;
using System.Runtime.NAOT;
using Azerou.Common.PE;
using System.Runtime.NAOT.PE;
using Azerou.Memory;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Runtime
{
    /// <summary>
    /// Manages the runtime library, also known as the corelib.
    /// </summary>
    // Azerou intrinsic.
    public static class RuntimeLibraryManager
    {
        static IntPtr _currentImageBase = IntPtr.Zero;

        /// <summary>
        /// GC handle of an array with s_moduleCount elements, each representing and array of GC static bases of the types in the module.
        /// </summary>
        static object[] s_moduleGCStaticsSpines;

        /// <summary>
        /// Whether the runtime is fully initialized.
        /// </summary>
        public static bool Initialized => _currentImageBase != IntPtr.Zero;

        /// <summary>
        /// Initializes the runtime for the executable.
        /// </summary>
        public static unsafe void Initialize()
        {
            var imageBase = (IntPtr)ExecutableInformation.ImageBase;

            if (_currentImageBase == imageBase) {
                Debug.LogWarning("Attempted to initialize the runtime while it's already initialized for the given image base. Ignoring the request.");
                return;
            }

            var pe = PECoffHeader.ReadPE((void*)imageBase);
            if ((pe->Characteristics | PECoffCharacteristics.LargeAddressAware) == 0) {
                // If this branch ever gets executed, that means that the kernel build is invalid.
                Debug.Panic("Cannot initialize the runtime for the given image @ " + (ulong)imageBase + ", as it cannot handle addresses larger than 2GB. (characteristic flag 0x20 not set)");
                return;
            }

            PESectionHeader* modulesSection = pe->FindSectionByName(".modules");
            if (modulesSection == null) {
                Debug.Panic("Cannot initialize the runtime for the given image @ " + (ulong)imageBase + ", as it's missing the '.modules' PE section.");
                return;
            }

            // Initialize classes that need to be ready before all other classes. This can include
            // things such as safe-guards if further initialization goes wrong, e.g. preallocating an OOM exception.
            RuntimeExceptionHelpers.EarlyInitialize();

            var modulePointers = (IntPtr*)((byte*)imageBase + modulesSection->PointerToRawData);
            InitializeModules(
                imageBase,
                modulePointers,
                modulesSection->VirtualSize / (uint)sizeof(IntPtr),
                (IntPtr*)0, // TODO: https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Bootstrap/main.cpp#L122
                0
            );

            CoffNativeCodeManager.Global = new CoffNativeCodeManager(imageBase);
        }

        static unsafe void InitializeModules(IntPtr osModule, IntPtr* pModuleHeaders, uint count, IntPtr* pClasslibFunctions, uint nClasslibFunctions)
        {
            //RuntimeImports.RhpRegisterOsModule(osModule);
            var modules = TypeManager.CreateTypeManagers(osModule, pModuleHeaders, count, pClasslibFunctions, nClasslibFunctions);
            object[] gcStaticBaseSpines = new object[count];

            for (int i = 0; i < modules.Length; i++) {
                fixed (TypeManager* module = &modules[i]) {
                    InitializeGlobalTablesForModule(module, i, gcStaticBaseSpines);
                }
            }

            //s_moduleGCStaticsSpines = RuntimeImports.RhHandleAlloc(gcStaticBaseSpines, GCHandleType.Normal);
            s_moduleGCStaticsSpines = gcStaticBaseSpines;

            // We are now at a stage where we can use GC statics - publish the list of modules
            // so that the eager constructors can access it.
            TypeManager.Modules = modules;
            //s_moduleCount = modules.Length;

            // These two loops look funny but it's important to initialize the global tables before running
            // the first class constructor to prevent them calling into another uninitialized module
            for (int i = 0; i < modules.Length; i++) {
                RunInitializers(TypeManager.GetHandle(i), ReadyToRunSectionType.EagerCctor);
            }
        }

        /// <summary>
        /// Each managed module linked into the final binary may have its own global tables for strings,
        /// statics, etc that need initializing. InitializeGlobalTables walks through the modules
        /// and offers each a chance to initialize its global tables.
        /// </summary>
        private static unsafe void InitializeGlobalTablesForModule(TypeManager* typeManager, int moduleIndex, object[] gcStaticBaseSpines)
        {
            // Configure the module indirection cell with the newly created TypeManager. This allows EETypes to find
            // their interface dispatch map tables.
            int length;
            var section = (TypeManagerSlot*)typeManager->GetModuleSection(ReadyToRunSectionType.TypeManagerIndirection, &length);
            section->TypeManager = new TypeManagerHandle(typeManager);
            section->ModuleIndex = moduleIndex;

            // Initialize statics if any are present
            var staticsSection = (IntPtr)typeManager->GetModuleSection(ReadyToRunSectionType.GCStaticRegion, &length);
            if (staticsSection != IntPtr.Zero) {
                //Debug.Assert(length % IntPtr.Size == 0);

                object[] spine = InitializeStatics(staticsSection, length);

                // Call write barrier directly. Assigning object reference does a type check.
                //Debug.Assert((uint)moduleIndex < (uint)gcStaticBaseSpines.Length);
                ref object rawSpineIndexData = ref Unsafe.As<byte, object>(ref Unsafe.As<RawArrayData>(gcStaticBaseSpines).Data);

#if GC_IMPLEMENTED
                MemoryManager.RhpAssignRef(
#else
                RuntimeExports.RhpAssignRef(
#endif
                    (void**)Unsafe.AsPointer(ref Unsafe.Add(ref rawSpineIndexData, moduleIndex)),
                    Unsafe.AsPointer(ref spine)
                );
            }

#if GC_IMPLEMENTED
            // Initialize frozen object segment for the module with GC present
            var frozenObjectSection = (IntPtr)typeManager->GetModuleSection(ReadyToRunSectionType.FrozenObjectRegion, &length);
            if (frozenObjectSection != IntPtr.Zero) {
                //Debug.Assert(length % IntPtr.Size == 0);
                InitializeModuleFrozenObjectSegment(frozenObjectSection, length);
            }
#endif
        }

#if GC_IMPLEMENTED
        [DllImport("*")]
        static extern unsafe void InitializeModuleFrozenObjectSegment(IntPtr segmentStart, int length);
#endif

        internal static void RunModuleInitializers()
        {
            for (int i = 0; i < TypeManager.Modules.Length; i++) {
                RunInitializers(TypeManager.GetHandle(i), ReadyToRunSectionType.ModuleInitializerList);
            }
        }

        private static unsafe void RunInitializers(TypeManagerHandle typeManager, ReadyToRunSectionType section)
        {
            var initializers = (delegate*<void>*)typeManager.GetModuleSection(section, out int length);
            //Debug.Assert(length % IntPtr.Size == 0);
            int count = length / sizeof(IntPtr);
            for (int i = 0; i < count; i++) {
                initializers[i]();
            }
        }

        private static unsafe object[] InitializeStatics(IntPtr gcStaticRegionStart, int length)
        {
            IntPtr gcStaticRegionEnd = (IntPtr)((byte*)gcStaticRegionStart + length);

            object[] spine = new object[length / sizeof(IntPtr)];

            ref object rawSpineData = ref Unsafe.As<byte, object>(ref Unsafe.As<RawArrayData>(spine).Data);

            int currentBase = 0;
            for (IntPtr* block = (IntPtr*)gcStaticRegionStart; block < (IntPtr*)gcStaticRegionEnd; block++) {
                // Gc Static regions can be shared by modules linked together during compilation. To ensure each
                // is initialized once, the static region pointer is stored with lowest bit set in the image.
                // The first time we initialize the static region its pointer is replaced with an object reference
                // whose lowest bit is no longer set.
                IntPtr* pBlock = (IntPtr*)*block;
                nint blockAddr = *pBlock;
                if ((blockAddr & GCStaticRegionConstants.Uninitialized) == GCStaticRegionConstants.Uninitialized) {
                    //object? obj = null;

                    //RuntimeImports.RhAllocateNewObject(
                    //    new IntPtr(blockAddr & ~GCStaticRegionConstants.Mask),
                    //    (uint)GC_ALLOC_FLAGS.GC_ALLOC_PINNED_OBJECT_HEAP,
                    //    Unsafe.AsPointer(ref obj));

                    //if (obj == null) {
                    //    RuntimeExceptionHelpers.FailFast("Failed allocating GC static bases");
                    //}

                    object obj = RuntimeExports.RhpNewFast((MethodTable*)(blockAddr & ~GCStaticRegionConstants.Mask));

                    if ((blockAddr & GCStaticRegionConstants.HasPreInitializedData) == GCStaticRegionConstants.HasPreInitializedData) {
                        // The next pointer is preinitialized data blob that contains preinitialized static GC fields,
                        // which are pointer relocs to GC objects in frozen segment.
                        // It actually has all GC fields including non-preinitialized fields and we simply copy over the
                        // entire blob to this object, overwriting everything.
                        IntPtr pPreInitDataAddr = *(pBlock + 1);
                        RuntimeImports.RhBulkMoveWithWriteBarrier(ref obj.GetRawData(), ref *(byte*)pPreInitDataAddr, obj.GetRawDataSize());
                    }

                    // Call write barrier directly. Assigning object reference does a type check.
                    //Debug.Assert(currentBase < spine.Length);
                    InternalCalls.RhpAssignRef(ref Unsafe.Add(ref rawSpineData, currentBase), obj);

                    // Update the base pointer to point to the pinned object
                    *pBlock = *(IntPtr*)Unsafe.AsPointer(ref obj);
                }

                currentBase++;
            }

            return spine;
        }
    }
}
