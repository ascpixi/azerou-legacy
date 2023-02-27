//global using Azerou.Memory.Global;

using Azerou.Debugging;
using Azerou.Memory.ARC;
using Azerou.Memory.ARC.SMR;
using Internal.Runtime;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azerou.Memory
{
    /// <summary>
    /// Manages heap memory.
    /// </summary>
    public static unsafe class MemoryManager
    {
        static nint frozenRegionStart;
        static nint frozenRegionEnd;

        #region Concurrent Deferred Reference Counting
        /// <summary>
        /// Initializes the memory manager.
        /// </summary>
        internal static void Initialize()
        {
            AcquireRetireBackend.Initialize();
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L71
        static void DisposePointer(void* ptr)
        {
            // assert(ptr->get_use_count() == 0);
            // TODO: ptr->dispose();
            var arc = GetObjectArcHeader(ptr);
            if (arc->ReleaseWeakRefs(1))
                Destroy(ptr);
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L77
        static void Destroy(void* ptr)
        {
            // assert(ptr->get_use_count() == 0);
            // assert(ptr->disposed.load() == true);
            AcquireRetireBackend.DeleteObject(ptr);
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L83
        static void Retire(void* ptr, RetireType type)
        {
            AcquireRetireBackend.Retire(ptr, type);
        }

        /// <summary>
        /// Perform an eject action. This can correspond to any action that
        /// should be delayed until the ptr is no longer protected.
        /// </summary>
        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L87
        internal static void Eject(void* ptr, RetireType type)
        {
            if(type == RetireType.DecrementStrongCount) {
                DecrementRefCount(ptr);
            } else if (type == RetireType.DecrementWeakCount) {
                DecrementWeakCount(ptr);
            } else {
                // assert(type == RetireType::dispose);
                DisposePointer(ptr);
            }
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L104
        internal static void IncrementRefCount(void* ptr)
        {
            GetObjectArcHeader(ptr)->AddReferences(1);
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L109
        internal static void IncrementWeakCount(void* ptr)
        {
            GetObjectArcHeader(ptr)->AddWeakReferences(1);
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L114
        internal static void DecrementRefCount(void* ptr)
        {
            var arc = GetObjectArcHeader(ptr);
            var result = arc->ReleaseReferences(1);

            if (result == EjectAction.Destroy) {
                Destroy(ptr);
            } else if (result == EjectAction.Delay) {
                Retire(ptr, RetireType.Dispose);
            }
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L125
        internal static void DecrementWeakCount(void* ptr)
        {
            //assert(ptr != nullptr);
            //assert(ptr->get_weak_count() >= 1);
            if (GetObjectArcHeader(ptr)->ReleaseWeakRefs(1)) {
                Destroy(ptr);
            }
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L133
        internal static void DelayedDecrementRefCount(void* ptr)
        {
            //assert(ptr->get_use_count() >= 1);
            Retire(ptr, RetireType.DecrementStrongCount);
        }

        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/internal/memory_manager_base.h#L138
        internal static void DelayedDecrementWeakCount(void* ptr)
        {
            //assert(ptr->get_weak_count() >= 1);
            Retire(ptr, RetireType.DecrementWeakCount);
        }

        // DecrementAllocations()
        // IncrementAllocations()
        // CurrentlyAllocated()

        #region Reference Counted Pointer Operations
        // https://github.com/cmuparlay/concurrent_deferred_rc/blob/master/include/cdrc/rc_ptr.h#L55
        private static void ClearPointer(void* ptr)
        {
            if(ptr != null) DecrementRefCount(ptr);
            // Assigning null to the data field/variable should be taken care of by the caller
        }
        #endregion
        #endregion

        /// <summary>
        /// Gets the <see cref="CountedObjectHeader"/> associated with the object
        /// at the given memory address.
        /// </summary>
        internal static CountedObjectHeader* GetObjectArcHeader(void* pointer)
        {
            //                                               syncblk etc.
            return (CountedObjectHeader*)(((byte*)pointer) - sizeof(nint) - sizeof(CountedObjectHeader));
        }

        /// <summary>
        /// Registers the frozen segment for the current module. Registering two frozen segments
        /// is not permitted, and will result in a kernel panic.
        /// </summary>
        // Called by RuntimeLibraryManager.InitializeGlobalTablesForModule. The information is
        // read directly from the executable using a R2R section.
        [RuntimeExport("InitializeModuleFrozenObjectSegment")]
        private static void RegisterFrozenSegment(IntPtr segmentStart, int length)
        {
            if(frozenRegionStart != IntPtr.Zero) {
                PanicHandler.Panic($"A frozen segment at 0x" + frozenRegionStart.ToHexString() + " has already been registered; attempted to register one at 0x" + segmentStart.ToHexString() + " of length " + length);
            }

            frozenRegionStart = segmentStart;
            frozenRegionEnd = segmentStart + length;
        }

        /// <summary>
        /// Determines whether the object at the given address belongs to the frozen
        /// object heap. Objects on the frozen object heap are excluded from GC, and
        /// are immutable - these include objects such as string literals.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsNotFrozen(nint address)
        {
            return address > frozenRegionEnd || address < frozenRegionStart;
        }

        // Referenced from the core library. See Azerou.CoreLib/System/Runtime/RuntimeExports.cs.
        [RuntimeExport("GCCreateNewObjectMemory")]
        static IntPtr GCCreateNewObjectMemory(ulong size)
        {
            var allocated = (byte*)Platform.Allocate((ulong)sizeof(CountedObjectHeader) + size);
            
            var gcHeader = (CountedObjectHeader*)allocated;
            var objectData = allocated + sizeof(CountedObjectHeader);

            *gcHeader = new CountedObjectHeader(); 

            return (IntPtr)objectData;
        }

        [RuntimeExport("GCCreateNewArrayMemory")]
        static IntPtr GCCreateNewArrayMemory(ulong size) => GCCreateNewObjectMemory(size);

        // Called by the JIT.
        [RuntimeExport("RhpAssignRef")]
        internal static void RhpAssignRef(void** address, void* obj)
        {
            if(obj != null && IsNotFrozen((nint)obj)) {
                IncrementRefCount(obj);
            }

            if(*address != null && IsNotFrozen(*(nint*)address)) {
                // The previous address is pointing to an existing object,
                // meaning we are replacing references.
                DecrementRefCount(*address);
            }

            *address = obj;
        }

        // Called by the IL weaver.
        [Obsolete("Calls to this method should only be generated by the IL weaver.", true)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void AssignNull<T>(ref T address) where T : class
        {
            ClearPointer(Unsafe.AsPointer(ref address));
            address = null!;
        }

        // Called by the JIT.
        [RuntimeExport("RhpByRefAssignRef")]
        static void RhpByRefAssignRef(void** address, void* obj)
            => RhpAssignRef(address, obj);

        [RuntimeExport("RhpCheckedAssignRef")]
        static void RhpCheckedAssignRef(void** address, void* obj)
            => RhpAssignRef(address, obj);
    }
}