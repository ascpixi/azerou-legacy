using Azerou.Memory.Concurrent;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Azerou.Memory.ARC
{
    /// <summary>
    /// Represents the header of an object that is subject to ARC (Automatic Reference Counting).
    /// </summary>
    internal struct CountedObjectHeader
    {
        StickyCounterU32 refCnt;
        StickyCounterU32 weakCnt;

        // The layout of a counted object:
        //      ┌─ Type ────────────────────┬─ Offset ──────┐
        //      │  CountedObjectHeader      │  -16          │
        //      ┆      refCnt:  uint        ┆     -16       │
        //      ┆      weakCnt: uint        ┆     -12       │
        //      ├───────────────────────────┼───────────────┤
        //      │  (managed header)         ┆  -8           │
        //      ├───────────────────────────┼───────────────┤
        //      │  MethodTable*             │  0            │ <- (object reference)
        //      ├───────────────────────────┼───────────────┤
        //      │  (object data)            │  8            │
        //      └───────────────────────────────────────────┘

        /// <summary>
        /// Constructs a new instance of the <see cref="CountedObjectHeader{T}"/> structure.
        /// Please note that this should be rarely used, as creating new <see cref="CountedObjectHeader{T}"/>s
        /// and allocating them to objects should be done only by the memory manager.
        /// </summary>
        public CountedObjectHeader()
        {
            refCnt = new(1);
            weakCnt = new(1);
        }

        public uint GetUseCount() => refCnt.Load();

        public uint GetWeakCount() => weakCnt.Load();

        public bool AddReferences(uint count) => refCnt.Increment(count);

        public unsafe void DisposeObject()
        {
            fixed(CountedObjectHeader* self = &this) {
                byte* selfRaw = (byte*)self;
                // https://devblogs.microsoft.com/wp-content/uploads/sites/31/2019/06/clip_image002_thumb9.png
                var obj = Unsafe.AsRef<object>(selfRaw + sizeof(CountedObjectHeader) + sizeof(nint));
                obj.GCFinalize();
            }
        }

        public EjectAction ReleaseReferences(uint count)
        {
            // A decrement-release + an acquire fence is recommended by Boost's documentation:
            // https://www.boost.org/doc/libs/1_57_0/doc/html/atomic/usage_examples.html
            // Alternatively, an acquire-release decrement would work, but might be less efficient since the
            // acquire is only relevant if the decrement zeros the counter.
            if(refCnt.Decrement(count)) {
                // acquire fence here

                // If there are no live weak pointers, we can immediately destroy
                // everything. Otherwise, we have to defer the disposal of the
                // managed object since an atomic_weak_ptr might be about to
                // take a snapshot...
                if(weakCnt.Load() == 1) {
                    // Immediately destroy the managed object and
                    // collect the control data, since no more
                    // live (strong or weak) references exist
                    DisposeObject();
                    return EjectAction.Destroy;
                } else {
                    // At least one weak reference exists, so we have to
                    // delay the destruction of the managed object
                    return EjectAction.Delay;
                }
            }

            return EjectAction.Nothing;
        }

        public bool AddWeakReferences(uint count)
        {
            return weakCnt.Increment(count);
        }

        /// <summary>
        /// Release weak references to the object. If this causes the weak reference count
        /// to hit zero, returns <see langword="true"/>, indicating that the caller should delete this object.
        /// </summary>
        public bool ReleaseWeakRefs(uint count)
        {
            return weakCnt.Decrement(count);
        }
    }
}
