using Internal.Runtime;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    // NOTE: In the default runtime, a TypeManager struct is only implemented as a private
    // type of TypeManagerHandle. https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Common/src/Internal/Runtime/TypeManagerHandle.cs
    // As we implement the whole runtime using C# in Azerou, this is implemented in its entirety.

    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct TypeManager
    {
        public IntPtr osModule;
        public ReadyToRunHeader* pHeader;
        public IntPtr pDispatchMapTable;
        public byte* pStaticsGCDataSection;
        public byte* pThreadStaticsDataSection;
        public void** pClasslibFunctions;
        public uint nClasslibFunctions;

        const int MODULEINFOFLAGS_HAS_END_POINTER = 0x1;

        /// <summary>
        /// The type managers for all loaded modules. Only available after initializing the runtime.
        /// </summary>
        // This is set through RuntimeLibraryManager.Initialize.
        // In the default .NET NAOT core library implementation, this would be in
        // StartupCodeHelpers as an array of TypeManagerHandles. However, as we
        // are implementing TypeManager itself within managed Azerou code,
        // we store the data directly.
        //
        // This has to be initialized through RuntimeLibraryManager.Initialize,
        // since when we're initializing type managers, we can't use statics.
        public static TypeManager[] Modules;
        
        /// <summary>
        /// Gets the handle for a module under the specified index in the <see cref="Modules"/> array.
        /// </summary>
        public static TypeManagerHandle GetHandle(int n)
        {
            if(n >= Modules.Length) {
                return default; // return a null handle
            }

            fixed(TypeManager* ptr = Modules) {
                return new TypeManagerHandle(ptr + n);
            }
        }

        struct ModuleInfoRow
        {
            public int SectionId;
            public int Flags;
            public void* Start;
            public void* End;

            public bool HasEndPointer() => (Flags & MODULEINFOFLAGS_HAS_END_POINTER) != 0;

            public int GetLength() => HasEndPointer() ? (int)((byte*)End - (byte*)Start) : sizeof(void*);
        };

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Runtime/TypeManager.cpp#L25
        public TypeManager(IntPtr osModule, void* pModuleHeader, void** pClasslibFunctions, uint nClasslibFunctions)
        {
            var pReadyToRunHeader = (ReadyToRunHeader*)pModuleHeader;

            this.osModule = osModule;
            this.pHeader = pReadyToRunHeader;
            this.pClasslibFunctions = pClasslibFunctions;
            this.nClasslibFunctions = nClasslibFunctions;

            int length;
            pStaticsGCDataSection = (byte*)GetModuleSection(ReadyToRunSectionType.GCStaticRegion, &length);
            pThreadStaticsDataSection = (byte*)GetModuleSection(ReadyToRunSectionType.ThreadStaticRegion, &length);
            pDispatchMapTable = (IntPtr)GetModuleSection(ReadyToRunSectionType.InterfaceDispatchTable, &length);
        }

        public void* GetModuleSection(ReadyToRunSectionType sectionId, int* length)
        {
            var pModuleInfoRows = (ModuleInfoRow*)(pHeader + 1);

            //ASSERT(m_pHeader->EntrySize == sizeof(ModuleInfoRow));

            // TODO: Binary search
            for (int i = 0; i < pHeader->CoreHeader.NumberOfSections; i++) {
                ModuleInfoRow* pCurrent = pModuleInfoRows + i;
                if ((int)sectionId == pCurrent->SectionId) {
                    *length = pCurrent->GetLength();
                    return pCurrent->Start;
                }
            }

            *length = 0;
            return (void*)0;
        }

        public void* GetClasslibFunction(ClasslibFunctionId functionId)
        {
            uint id = (uint)functionId;

            if (id >= nClasslibFunctions)
                return (void*)0;

            return pClasslibFunctions[id];
        }

        // https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/Common/src/Internal/Runtime/CompilerHelpers/StartupCodeHelpers.cs#L74
        internal static unsafe TypeManager[] CreateTypeManagers(IntPtr osModule, IntPtr* pModuleHeaders, uint count, IntPtr* pClasslibFunctions, uint nClasslibFunctions)
        {
            // Count the number of modules so we can allocate an array to hold the TypeManager objects.
            // At this stage of startup, complex collection classes will not work.
            int moduleCount = 0;
            for (int i = 0; i < count; i++) {
                // The null pointers are sentinel values and padding inserted as side-effect of
                // the section merging. (The global static constructors section used by C++ has
                // them too.)
                if (pModuleHeaders[i] != IntPtr.Zero)
                    moduleCount++;
            }

            var modules = new TypeManager[moduleCount];
            int moduleIndex = 0;
            for (int i = 0; i < count; i++) {
                if (pModuleHeaders[i] != IntPtr.Zero) {
                    //modules[moduleIndex] = RuntimeImports.RhpCreateTypeManager(osModule, pModuleHeaders[i], pClasslibFunctions, nClasslibFunctions);
                    modules[moduleIndex] = new TypeManager(
                        osModule,
                        (void*)pModuleHeaders[i],
                        (void**)pClasslibFunctions,
                        nClasslibFunctions
                    );

                    moduleIndex++;
                }
            }

            return modules;
        }
    }

    /// <summary>
    /// Represents an AOT module in MRT based runtimes.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct TypeManagerHandle
    {
        internal TypeManager* value;

        public TypeManagerHandle(TypeManager* ptr)
        {
            value = ptr;
        }

        /// <summary>
        /// Gets the <see cref="TypeManager"/> the handle is pointing to.
        /// Note that this will pass the type manager by-value.
        /// </summary>
        public TypeManager Dereference() => *value;

        public void* GetModuleSection(ReadyToRunSectionType sectionId, out int length)
        {
            fixed(int* lengthPtr = &length) {
                return value->GetModuleSection(sectionId, lengthPtr);
            }
        }

        public IntPtr DispatchMap => value->pDispatchMapTable;
    }

    internal unsafe struct TypeManagerSlot
    {
        public TypeManagerHandle TypeManager;
        public int ModuleIndex;
    }
}
