using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    /// <summary>
    /// Represents the start of ReadyToRun information in a PE file.
    /// See https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/readytorun-format.md for more information.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct ReadyToRunHeader
    {
        public uint Signature;
        public ushort MajorVersion;
        public ushort MinorVersion;
        public ReadyToRunCoreHeader CoreHeader;

        public static unsafe ReadyToRunHeader* AsR2RHeader(void* ptr)
        {
            var r2r = (ReadyToRunHeader*)ptr;

            if(r2r->Signature != 0x00525452) {
                Debug.Panic("Attempted to read a memory address as a R2R header, while its signature is invalid.");
            }

            return r2r;
        }
    }

    [Flags]
    internal enum ReadyToRunFlags : uint
    {
        /// <summary>
        /// Set if the original IL image was platform neutral. The platform neutrality is part of assembly name. This flag can be used to reconstruct the full original assembly name.
        /// </summary>
        PlatformNeutralSource = 0x00000001,

        /// <summary>
        /// The image represents a composite R2R file resulting from a combined compilation of a larger number of input MSIL assemblies.
        /// </summary>
        Composite = 0x00000002,

        Partial = 0x00000004,

        /// <summary>
        /// PInvoke stubs compiled into image are non-shareable (no secret parameter)
        /// </summary>
        NonSharedPInvokeStubs = 0x00000008,

        /// <summary>
        /// Input MSIL is embedded in the R2R image.
        /// </summary>
        EmbeddedMSIL = 0x00000010,

        /// <summary>
        /// This is a component assembly of a composite R2R image
        /// </summary>
        Component = 0x00000020,

        /// <summary>
        /// This R2R module has multiple modules within its version bubble (For versions before version 6.3, all modules are assumed to possibly have this characteristic)
        /// </summary>
        MultiModuleVersionBubble = 0x00000040,

        /// <summary>
        /// This R2R module has code in it that would not be naturally encoded into this module
        /// </summary>
        UnrelatedR2RCode = 0x00000080
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal unsafe struct ReadyToRunCoreHeader
    {
        public ReadyToRunFlags Flags;
        public uint NumberOfSections;
        private ReadyToRunSection _firstSection;

        public ReadyToRunSection* Sections {
            get {
                fixed(ReadyToRunCoreHeader* self = &this) {
                    return &self->_firstSection;
                }
            }
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct ReadyToRunSection
    {
        public ReadyToRunSectionType Type;
        public uint SectionVirtualAddress;
        public uint SectionSize;
    }

    [Flags]
    internal enum ReadyToRunSectionType : uint
    {
        //
        // CoreCLR ReadyToRun sections
        //
        CompilerIdentifier = 100,
        ImportSections = 101,
        RuntimeFunctions = 102,
        MethodDefEntryPoints = 103,
        ExceptionInfo = 104,
        DebugInfo = 105,
        DelayLoadMethodCallThunks = 106,
        // 107 is deprecated - it was used by an older format of AvailableTypes
        AvailableTypes = 108,
        InstanceMethodEntryPoints = 109,
        InliningInfo = 110, // Added in v2.1, deprecated in 4.1
        ProfileDataInfo = 111, // Added in v2.2
        ManifestMetadata = 112, // Added in v2.3
        AttributePresence = 113, // Added in V3.1
        InliningInfo2 = 114, // Added in 4.1
        ComponentAssemblies = 115, // Added in 4.1
        OwnerCompositeExecutable = 116, // Added in 4.1
        PgoInstrumentationData = 117, // Added in 5.2
        ManifestAssemblyMvids = 118, // Added in 5.3
        CrossModuleInlineInfo = 119, // Added in 6.3
        HotColdMap = 120, // Added in 8.0

        //
        // NativeAOT ReadyToRun sections
        //
        StringTable = 200, // Unused
        GCStaticRegion = 201,
        ThreadStaticRegion = 202,
        InterfaceDispatchTable = 203,
        TypeManagerIndirection = 204,
        EagerCctor = 205,
        FrozenObjectRegion = 206,
        DehydratedData = 207,
        ThreadStaticOffsetRegion = 208,
        // 209 is unused - it was used by ThreadStaticGCDescRegion
        // 210 is unused - it was used by ThreadStaticIndex
        // 211 is unused - it was used by LoopHijackFlag
        ImportAddressTables = 212,
        ModuleInitializerList = 213,

        // Sections 300 - 399 are reserved for RhFindBlob backwards compatibility
        ReadonlyBlobRegionStart = 300,
        ReadonlyBlobRegionEnd = 399,
    }
}
