//using System;
//using System.Runtime;
//using System.Runtime.InteropServices;

//using Internal.Runtime.CompilerServices;

//// https://github.com/MichalStrehovsky/SeeSharpSnake/blob/master/MiniRuntime.cs#L6

//namespace Internal.Runtime.CompilerHelpers
//{
//    //[McgIntrinsics]
//    class StartupCodeHelpers
//    {
        



//        public static unsafe void InitialiseRuntime(IntPtr modulesSeg)
//        {
//            var modules = (IntPtr*)modulesSeg;

//            for (int i = 0; ; i++) {
//                var addr = modules[i];

//                if (addr.Equals(IntPtr.Zero))
//                    break;

//                InitialiseModule(addr, i);
//            }
//        }

//        static unsafe void InitialiseModule(IntPtr addr, int index)
//        {
//            var header = (ReadyToRunHeader*)addr;
//            var sections = (ModuleInfoRow*)(header + 1);

//            for (int i = 0; i < header->NumberOfSections; i++) {
//                if (sections[i].SectionId != 201)   // We only care about GCStaticRegion right now
//                    continue;

//                InitialiseStatics(sections[i].Start, sections[i].End);
//                break;
//            }
//        }

//        static unsafe void InitialiseStatics(IntPtr rgnStart, IntPtr rgnEnd)
//        {
//            for (var block = (IntPtr*)rgnStart; block < (IntPtr*)rgnEnd; block++) {
//                var pBlock = (IntPtr*)*block;
//                var blockAddr = (long)(*pBlock);

//                if ((blockAddr & 1) == 1) { // GCStaticRegionConstants.Uninitialized
//                    var obj = RhpNewFast((EEType*)new IntPtr(blockAddr & ~(1 | 2)));
//                    var handle = Platform.Allocate((ulong)sizeof(IntPtr));
//                    *(IntPtr*)handle = Unsafe.As<object, IntPtr>(ref obj);
//                    *pBlock = handle;
//                }
//            }
//        }

//        [StructLayout(LayoutKind.Sequential)]
//        struct ReadyToRunHeader
//        {
//            public uint Signature;  // "RTR"
//            public ushort MajorVersion;
//            public ushort MinorVersion;
//            public uint Flags;
//            public ushort NumberOfSections;
//            public byte EntrySize;
//            public byte EntryType;
//        }

//        [StructLayout(LayoutKind.Sequential)]
//        struct ModuleInfoRow
//        {
//            public int SectionId;
//            public int Flags;
//            public IntPtr Start;
//            public IntPtr End;

//            public bool HasEndPointer => !End.Equals(IntPtr.Zero);
//            public int Length => (int)((ulong)End - (ulong)Start);
//        }
//    }
//}