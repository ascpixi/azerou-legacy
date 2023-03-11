using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Azerou.Memory
{
    public static unsafe class MemoryAllocator
    {
        // The Azerou memory allocator.
        //      The memory allocator is based on the buddy allocation algorithm,
        //      using circular doubly-linked lists. Both Allocate() and Free() have
        //      a time complexity of O(log N).

        // The size of the header of every allocation. The header is needed to store
        // the bucket index of the allocation, while also ensuring every allocation
        // is aligned on a 8-byte boundary.
        const uint HeaderSize = 8;

        // The log2(x) of the minimum size for a single allocation. The actual size
        // is calculated at compile-time using a bit-shift. Currently, this is 16,
        // as each allocation has an 8-byte header and needs to stay 8-byte aligned.
        const uint MinimumAllocLog2 = 4;
        const uint MinimumAlloc = 1u << (int)MinimumAllocLog2;

        // The log2(x) of the maximum size for a single allocation. Please note that
        // this is a hard limit - allocations performed with the kernel allocator
        // should be as small as possible.
        const uint MaximumAllocLog2 = 31;
        const uint MaximumAlloc = 1u << (int)MaximumAllocLog2;

        // All allocations are done in powers of two. As such, each allocation size
        // has its own "bucket", meaning that each allocation falls into one of the
        // buckets. This constant specifies the amount of buckets available.
        const uint BucketCount = (MaximumAllocLog2 - MinimumAllocLog2 + 1);

        /// <summary>
        /// Represents a free list, or an element of a free list, using a circular
        /// doubly-linked list data structure.
        /// </summary>
        struct FreeList
        {
            /// <summary>
            /// The previous element in the list, right before this one - if no
            /// such element exists, this field points to <see langword="this"/>.
            /// </summary>
            public FreeList* Previous;

            /// <summary>
            /// The next element in the list, right after this one - if no such
            /// element exists, this field points to <see langword="this"/>
            /// </summary>
            public FreeList* Next;

            /// <summary>
            /// The size of a single instance of the <see cref="FreeList"/> structure.
            /// </summary>
            // We have to use this, as C# won't let us do sizeof(void*) or sizeof(nuint) at compile-time.
            public const int SizeOf = 8 + 8;

            /// <summary>
            /// Initializes this list to a blank, empty slate.
            /// </summary>
            public void Initialize()
            {
                fixed (FreeList* self = &this) {
                    Previous = self;
                    Next = self;
                }
            }

            /// <summary>
            /// Removes this entry from any list it is currently placed in.
            /// </summary>
            public void Remove()
            {
                FreeList* prev = Previous;
                FreeList* next = Next;
                prev->Next = next;
                next->Previous = prev;
            }

            /// <summary>
            /// Appends the provided <paramref name="entry"/> to the end of the list.
            /// Assumes the given element is not already on the list.
            /// </summary>
            /// <param name="entry">The entry to append to the end of the list.</param>
            public void Push(FreeList* entry)
            {
                fixed (FreeList* self = &this) {
                    FreeList* previous = Previous;
                    entry->Previous = previous;
                    entry->Next = self;
                    previous->Next = entry;
                    Previous = entry;
                }
            }

            /// <summary>
            /// Removes the first entry in the list and returns it. If the list is
            /// empty, this method returns <see langword="null"/>.
            /// </summary>
            public FreeList* Pop()
            {
                fixed (FreeList* self = &this) {
                    FreeList* back = Previous;
                    if (back == self) {
                        return null;
                    }

                    back->Remove();
                    return back;
                }
            }
        }

        /// <summary>
        /// Represents a collection of buckets for <see cref="BucketCount"/> power-of-two
        /// allocation sizes.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = (int)BucketCount * FreeList.SizeOf)]
        struct BucketCollection
        {
            /// <summary>
            /// The free lists for each bucket.
            /// </summary>
            public FreeList* Lists {
                get {
                    fixed (BucketCollection* self = &this) {
                        return (FreeList*)self;
                    }
                }
            }
        }

        /// <summary>
        /// Represents a buddy split binary tree.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = (1 << ((int)BucketCount - 1)) / 8)]
        struct SplitInfo
        {
            public byte* Map {
                get {
                    fixed (SplitInfo* self = &this) {
                        return (byte*)self;
                    }
                }
            }
        }

        static BucketCollection buckets; // each bucket corresponds to a POT alloc size
        static ulong bucketLimit;        // used to track and grow the size of the tree
        static SplitInfo splits;         // determines whether a node is "split" or "used/unused"
        static byte* heapStart;
        static byte* heapEnd;

        /// <summary>
        /// Maps the index of a node to an memory address.
        /// </summary>
        static byte* PointerFromNode(ulong index, ulong bucket)
        {
            return heapStart + ((index - (1UL << (int)bucket) + 1) << ((int)(MaximumAllocLog2 - bucket)));
        }

        /// <summary>
        /// Maps an address in memory to a node index.
        /// </summary>
        static ulong NodeFromPointer(byte* ptr, ulong bucket)
        {
            return ((ulong)(ptr - heapStart) >> ((int)MaximumAllocLog2 - (int)bucket)) + (1UL << (int)bucket) - 1;
        }

        static bool ParentIsSplit(ulong index)
        {
            index = (index - 1) / 2;
            return ((splits.Map[index / 8] >> (int)(index % 8)) & 1) != 0;
        }

        static void FlipParentIsSplit(ulong index)
        {
            index = (index - 1) / 2;
            splits.Map[index / 8] ^= (byte)(1 << (int)(index % 8));
        }

        static ulong BucketForRequest(ulong request)
        {
            ulong bucket = BucketCount - 1;
            ulong size = MinimumAlloc;

            while (size < request) {
                bucket--;
                size <<= 1;
            }

            return bucket;
        }

        static bool LowerBucketLimit(ulong bucket)
        {
            while (bucket < bucketLimit) {
                ulong root = NodeFromPointer(heapStart, bucketLimit);
                byte* rightChild;

                if (!ParentIsSplit(root)) {
                    ((FreeList*)heapStart)->Remove();
                    buckets.Lists[--bucketLimit].Initialize();
                    buckets.Lists[bucketLimit].Push((FreeList*)heapStart);
                    continue;
                }

                rightChild = PointerFromNode(root + 1, bucketLimit);
                if (rightChild + sizeof(FreeList) > heapEnd) {
                    return false;
                }

                buckets.Lists[bucketLimit].Push((FreeList*)rightChild);
                buckets.Lists[--bucketLimit].Initialize();

                root = (root - 1) / 2;

                if (root != 0) {
                    FlipParentIsSplit(root);
                }
            }

            return true;
        }

        public static void* ObjectAllocate(ulong request)
        {
            ulong originalBucket, bucket;

            /*
             * Make sure it's possible for an allocation of this size to succeed. There's
             * a hard-coded limit on the maximum allocation size because of the way this
             * allocator works.
             */
            if (request + HeaderSize > MaximumAlloc) {
                return null;
            }

            /*
             * Find the smallest bucket that will fit this request. This doesn't check
             * that there's space for the request yet.
             */
            bucket = BucketForRequest(request + HeaderSize);
            originalBucket = bucket;

            /*
             * Search for a bucket with a non-empty free list that's as large or larger
             * than what we need. If there isn't an exact match, we'll need to split a
             * larger one to get a match.
             */
            while (bucket + 1 != 0) {
                ulong size, bytesNeeded, i;
                byte* ptr;

                /*
                 * We may need to grow the tree to be able to fit an allocation of this
                 * size. Try to grow the tree and stop here if we can't.
                 */
                if (!LowerBucketLimit(bucket)) {
                    return null;
                }

                /*
                 * Try to pop a block off the free list for this bucket. If the free list
                 * is empty, we're going to have to split a larger block instead.
                 */
                ptr = (byte*)buckets.Lists[bucket].Pop();
                if (ptr == null) {
                    /*
                     * If we're not at the root of the tree or it's impossible to grow the
                     * tree any more, continue on to the next bucket.
                     */
                    if (bucket != bucketLimit || bucket == 0) {
                        bucket--;
                        continue;
                    }

                    /*
                     * Otherwise, grow the tree one more level and then pop a block off the
                     * free list again. Since we know the root of the tree is used (because
                     * the free list was empty), this will add a parent above this node in
                     * the SPLIT state and then add the new right child node to the free list
                     * for this bucket. Popping the free list will give us this right child.
                     */
                    if (!LowerBucketLimit(bucket - 1)) {
                        return null;
                    }
                    ptr = (byte*)buckets.Lists[bucket].Pop();
                }

                /*
                 * Try to expand the address space first before going any further. If we
                 * have run out of space, put this block back on the free list and fail.
                 */
                size = 1ul << (int)(MaximumAllocLog2 - bucket);
                bytesNeeded = bucket < originalBucket ? (size / 2) + (ulong)sizeof(FreeList) : size;
                if (ptr + bytesNeeded > heapEnd) {
                    buckets.Lists[bucket].Push((FreeList*)ptr);
                    return null;
                }

                /*
                 * If we got a node off the free list, change the node from UNUSED to USED.
                 * This involves flipping our parent's "is split" bit because that bit is
                 * the exclusive-or of the UNUSED flags of both children, and our UNUSED
                 * flag (which isn't ever stored explicitly) has just changed.
                 *
                 * Note that we shouldn't ever need to flip the "is split" bit of our
                 * grandparent because we know our buddy is USED so it's impossible for our
                 * grandparent to be UNUSED (if our buddy chunk was UNUSED, our parent
                 * wouldn't ever have been split in the first place).
                 */
                i = NodeFromPointer(ptr, bucket);
                if (i != 0) {
                    FlipParentIsSplit(i);
                }

                /*
                 * If the node we got is larger than we need, split it down to the correct
                 * size and put the new unused child nodes on the free list in the
                 * corresponding bucket. This is done by repeatedly moving to the left
                 * child, splitting the parent, and then adding the right child to the free
                 * list.
                 */
                while (bucket < originalBucket) {
                    i = (i * 2) + 1;
                    bucket++;
                    FlipParentIsSplit(i);
                    buckets.Lists[bucket].Push((FreeList*)PointerFromNode(i + 1, bucket)); //hotpath
                }

                /*
                 * Now that we have a memory address, write the block header (just the size
                 * of the allocation) and return the address immediately after the header.
                 */
                *(ulong*)ptr = bucket;
                return ptr + HeaderSize;
            }

            return null;
        }

        public static void ObjectFree(void* ptr)
        {
            ulong bucket, i;

            if (ptr == null) {
                return;
            }

            /*
             * We were given the address returned by "malloc" so get back to the actual
             * address of the node by subtracting off the size of the block header. Then
             * look up the index of the node corresponding to this address.
             */
            ptr = (byte*)ptr - HeaderSize;
            bucket = /*BucketForRequest(*/*(ulong*)ptr/* + HeaderSize)*/;
            i = NodeFromPointer((byte*)ptr, bucket);

            /*
             * Traverse up to the root node, flipping USED blocks to UNUSED and merging
             * UNUSED buddies together into a single UNUSED parent.
             */
            while (i != 0) {
                /*
                 * Change this node from UNUSED to USED. This involves flipping our
                 * parent's "is split" bit because that bit is the exclusive-or of the
                 * UNUSED flags of both children, and our UNUSED flag (which isn't ever
                 * stored explicitly) has just changed.
                 */
                FlipParentIsSplit(i);

                /*
                 * If the parent is now SPLIT, that means our buddy is USED, so don't merge
                 * with it. Instead, stop the iteration here and add ourselves to the free
                 * list for our bucket.
                 *
                 * Also stop here if we're at the current root node, even if that root node
                 * is now UNUSED. Root nodes don't have a buddy so we can't merge with one.
                 */
                if (ParentIsSplit(i) || bucket == bucketLimit) {
                    break;
                }

                /*
                 * If we get here, we know our buddy is UNUSED. In this case we should
                 * merge with that buddy and continue traversing up to the root node. We
                 * need to remove the buddy from its free list here but we don't need to
                 * add the merged parent to its free list yet. That will be done once after
                 * this loop is finished.
                 */
                ((FreeList*)PointerFromNode(((i - 1) ^ 1) + 1, bucket))->Remove();
                i = (i - 1) / 2;
                bucket--;
            }

            /*
             * Add ourselves to the free list for our bucket. We add to the back of the
             * list because "malloc" takes from the back of the list and we want a "free"
             * followed by a "malloc" of the same size to ideally use the same address
             * for better memory locality.
             */
            buckets.Lists[bucket].Push((FreeList*)PointerFromNode(i, bucket));
        }

        public static bool Initialize(nuint memStart)
        {
            buckets = new BucketCollection();
            splits = new SplitInfo();

            heapStart = (byte*)memStart;
            heapEnd = (byte*)memStart;

            // TODO: Use sbrk to expand the heap as needed.

            bucketLimit = BucketCount - 1;

            if (heapStart + sizeof(FreeList) > heapEnd) {
                return false;
            }

            buckets.Lists[BucketCount - 1].Initialize();
            buckets.Lists[BucketCount - 1].Push((FreeList*)heapStart);
            return true;
        }
    }
}
