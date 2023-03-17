#if true

using Azerou.Memory.Unmanaged;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Azerou.Multitasking.Threading;

namespace Azerou.Memory.ARC.SMR
{
    /// <summary>
    /// This class changes its implementation based on the <c>ArcMemoryBackend</c> build option.
    /// The current Acquire/Retire backend is <b>hazard pointers.</b>
    /// 
    /// <br></br><br></br>
    /// 
    /// An interface for safe memory reclamation that protects reference-counted
    /// resources by deferring their reference count decrements until no thread
    /// is still reading them.
    /// 
    /// <br></br><br></br>
    /// 
    /// Unlike hazard pointers, acquire-retire allows multiple concurrent retires
    /// of the same handle, which is what makes it suitable for managing reference
    /// counted pointers, since multiple copies of the same reference counted pointer
    /// may need to be destructed (i.e., have their counter decremented) concurrently.
    /// 
    /// <br></br><br></br>
    /// 
    /// 
    /// </summary>
    internal static unsafe class AcquireRetireBackend
    {
        static LocalSlot[] announcementSlots = null!;
        static bool[] inProgress = null!;
        static List<DeferredDestruct>[] deferredDestructs = null!;
        static List<DeferredDestruct>[] deferredDestructBuffers = null!;
        static uint[] amortizedWork = null!;

        const int NumberOfRetireTypes = 3;
        const int SnapshotSlots = 7;

        struct DeferredDestruct : IEquatable<DeferredDestruct>
        {
            public void* Object;
            public RetireType Type;

            public DeferredDestruct(void* obj, RetireType type)
            {
                Object = obj;
                Type = type;
            }

            public bool Equals(DeferredDestruct other) => Object == other.Object && Type == other.Type;

            public override int GetHashCode()
            {
                var v1 = (ulong)Object;
                var v2 = (int)Type;

                // v2 can be at most 2 (0, 1, 2), meaning we need 2 bits for it
                // shift v1, the object pointer by 32 to the right, since those
                // bits are redundant
                return unchecked((int)((v1 >> 32) & 0xFFFFFFFCul) | v2);
            }
        }

        // TODO: False sharing can occur with this structure. It can be aligned to 128 bytes
        //       to avoid this. This does not affect the functionality, only performance.
        struct LocalSlot
        {
            public void* Annoucement;
            public fixed ulong _SnapshotAnnouncements[SnapshotSlots];
            public long LastFree;

            public void** SnapshotAnnouncements {
                get {
                    fixed (ulong* ptr = _SnapshotAnnouncements)
                        return (void**)ptr;
                }
            }
        }

        /// <summary>
        /// The maximum number of deferred ejects that will be held by any one
        /// worker thread is at most eject_delay * #threads.
        /// </summary>
        public const int EjectDelay = 2;

        internal static void Initialize()
        {
            var threadCnt = Concurrency.GetHardwareConcurrency();
            announcementSlots = new LocalSlot[threadCnt];
            deferredDestructs = new List<DeferredDestruct>[threadCnt];
            deferredDestructBuffers = new List<DeferredDestruct>[threadCnt];
            amortizedWork = new uint[threadCnt];
            inProgress = new bool[threadCnt];
            
            for (int i = 0; i < threadCnt; i++) {
                deferredDestructs[i] = new List<DeferredDestruct>();
                deferredDestructBuffers[i] = new List<DeferredDestruct>();
            }
        }

        /// <summary>
        /// Determines whether the object at the given address is an array
        /// of object references.
        /// </summary>
        private static bool ObjectIsReferenceArray(void* pointer)
        {
            var type = Type.GetTypeFromHandle(new RuntimeTypeHandle((EEType*)pointer));
            return type!.IsArray && !type!.GetElementType()!.IsValueType;
        }

        private static void DecrementRefCountOfArrayElements(void* pointer)
        {
            // Layout:
            //    Type                  │ Offset │ Description
            //    ──────────────────────┼────────┼─────────────────────────────────────────
            //    CountedObjectHeader   │ -16    │ Contains ARC information
            //    (managed header)      | -8     | Contains syncblk, etc.
            //    MethodTable*/EEType*  │ 0      │ A pointer to the type information
            //    Int32                 │ 4      │ The length of the array
            //    (elements)            ┆ 8      ┆ The elements of the array; variable size       
            var arrayData = (byte*)pointer + sizeof(EEType*);
            var length = *(int*)arrayData;
            var elements = (void**)(arrayData + sizeof(int));

            // As the array holds object references, we know that each pointer is 8 bytes
            // long. Decrease the reference count of all elements by one.
            for (int i = 0; i < length; i++) {
                MemoryManager.DecrementRefCount(elements[i]);
            }
        }

        public static void DeleteObject(void* objPointer)
        {
            if (ObjectIsReferenceArray(objPointer)) {
                // We need to take special care of arrays that store object
                // references, since when we free one, then every object in
                // said array gets their reference count decremented by one.
                DecrementRefCountOfArrayElements(objPointer);
            }

            // objPointer points to the object data, before said object
            // is the ARC header
            var arcHeader = MemoryManager.GetObjectArcHeader(objPointer);

            // The pointer to the ARC header is the actual head of where
            // the object has been allocated, meaning we can free it, and
            // the associated object will also be freed
            Platform.Free(arcHeader);

            //MemoryManager.DecrementAllocations();
        }

        public static void Release()
        {
            var id = Concurrency.GetHardwareThreadID();
            announcementSlots[id].Annoucement = null;
        }

        public static void Retire(void* p, RetireType type)
        {
            var id = Concurrency.GetHardwareThreadID();
            var destruct = new DeferredDestruct(p, type);
            deferredDestructs[id].Add(destruct);
            deferredDestructBuffers[id].Add(destruct);
            WorkTowardDeferredDecrements(1);
        }

        private static void ScanSlots(UnmanagedHashMap<DeferredDestruct, uint> announced)
        {
            Interlocked.MemoryBarrier();
            for (int i = 0; i < announcementSlots.Length; i++)
            {
                var announcementSlot = announcementSlots[i];
                var x = announcementSlot.Annoucement;
                if (x != null) ProcessSlot(x, announced);

                for (int j = 0; j < SnapshotSlots; j++)
                {
                    var freeSlot = announcementSlot.SnapshotAnnouncements[j];
                    var y = freeSlot;
                    if (y != null) ProcessSlot(y, announced);
                }
            }
        }

        private static void ProcessSlot(void* reserved, UnmanagedHashMap<DeferredDestruct, uint> announced)
        {
            for (int i = 0; i < NumberOfRetireTypes; i++) {
                // The first announcement needs to protect up to two actions
                var key = new DeferredDestruct(reserved, (RetireType)i);
                if (announced.TryGetValueReference(key, out uint* cnt)) {
                    *cnt = *cnt + 1;
                } else {
                    announced.Add(key, 2);
                }
            }
        }

        private static void WorkTowardDeferredDecrements(uint work = 1)
        {
            var id = Concurrency.GetHardwareThreadID();
            amortizedWork[id] = amortizedWork[id] + work;
            var threshold = Math.Max(30, EjectDelay * amortizedWork.Length);
            while (!inProgress[id] && amortizedWork[id] >= threshold) {
                amortizedWork[id] = 0;

                if (deferredDestructs[id].Count == 0)
                    break; // nothing to collect

                inProgress[id] = true;

                var deferred = deferredDestructBuffers[id]; 

                // Since there can be multiple kinds of deferred actions (delayed ejects), each announcement
                // needs to be able to protect each kind of action, since announcements do not specify which
                // actions they wish to protect against.
                using UnmanagedHashMap<DeferredDestruct, uint> announced = new();
                ScanSlots(announced);

                // For a given deferred decrement, we first check if it is announced, and, if so,
                // we defer it again. If it is not announced, it can be safely applied. If an
                // object is deferred / announced multiple times, each announcement only protects
                // against one of the deferred decrements, so for each object, the amount of
                // decrements applied in total will be #deferred - #announced
                RemoveIfDeferred(deferred, announced);
                deferredDestructs[id].AddRange(deferred);
                inProgress[id] = false;
            }
        }
    
        private static void RemoveIfDeferred(List<DeferredDestruct> deferred, UnmanagedHashMap<DeferredDestruct, uint> announced)
        {
            for (int i = deferred.Count - 1; i <= 0; i--) {
                var x = deferred[i];
                if (announced.TryGetKeyValueReference(x, out var first, out var second)) {
                    // TODO: as we have a pointer, this can be optimized
                    if (--(*second) == 0) announced.Erase(*first);
                } else {
                    MemoryManager.Eject(x.Object, x.Type);
                    deferred.RemoveAt(i);
                }
            }
        }
    }
}

#endif