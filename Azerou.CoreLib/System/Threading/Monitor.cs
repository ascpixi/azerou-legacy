using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Threading
{
    /// <summary>
    /// Provides a mechanism that synchronizes access to objects.
    /// </summary>
    // This implementation of Monitor is intrinsic to Azerou.
    public static class Monitor
    {
        // The initial capacity of the thread object lock array, i.e. how
        // many objects the kernel can have locks on at a time without having
        // to resize the array to a higher size.
        const int INITIAL_LOCK_CAPACITY = 16;

        volatile static ThreadObjectLock[] locks = new ThreadObjectLock[INITIAL_LOCK_CAPACITY]; // dynamic array; goes from n to n^2
        volatile static uint lockAllocNextTicket = 0;       // the next available ticket for lock allocation
        volatile static uint lockAllocTicketCanAlloc = 0;   // the ticket that can allocate a lock

        // TODO: Update this to use syncblk

        sealed class ThreadObjectLock
        {
            /// <summary>
            /// The object the lock refers to.
            /// </summary>
            public object objectReference;

            /// <summary>
            /// The next available ticket for a thread to take.
            /// </summary>
            public uint nextThreadTicket = 0;

            /// <summary>
            /// The ticket of the thread that can acquire a lock on the <see cref="objectReference"/>.
            /// </summary>
            public uint threadWithTicketCanLock = 0;

            /// <summary>
            /// Whether any thread has a lock over the object.
            /// </summary>
            public bool IsUnused {
                get => nextThreadTicket == threadWithTicketCanLock;
            }

            public ThreadObjectLock(object reference)
            {
                objectReference = reference;
            }
        }

        static int GetNextFreeLockSlot()
        {
            for (int i = 0; i < locks.Length; i++) {
                if (locks[i].IsUnused) {
                    return i;
                }
            }

            int oldLength = locks.Length;
            var resized = new ThreadObjectLock[oldLength << 1];
            Array.Copy(locks, resized, locks.Length);
#if !GC_IMPLEMENTED
            locks.Dispose();
#endif
            locks = resized;
            return oldLength;
        }

        /// <summary>
        /// Acquires an exclusive lock on the specified object.
        /// </summary>
        public unsafe static void Enter(object obj)
        {
            bool ourTurnToAlloc = false;

            checkForExisting:
            // Check if there's any thread has previously locked this object. If so, we can
            // avoid unnecessary allocations.
            for (int i = 0; i < locks.Length; i++) {
                if (locks[i].objectReference == obj) {
                    ThreadObjectLock objectLock = locks[i];

                    if(objectLock.nextThreadTicket == objectLock.threadWithTicketCanLock) {
                        // No other threads in queue.
                        objectLock.nextThreadTicket++;
                        return; // Our turn to use the object, since there's no other threads that want to acquire a lock on it for now.
                    } else {
                        uint myTicket = objectLock.nextThreadTicket++;

                        // There is at least one thread that currently has a lock over the object,
                        // and there might be several others that are also waiting in the queue to
                        // also acquire a lock for said object. Until it's our time to acquire a lock,
                        // simply sleep, only being awaken when a thread lock interrupt occurs (which is
                        // fired every time a thread lock is updated)
                        while (objectLock.threadWithTicketCanLock != myTicket) {
                            Platform.WaitUntilThreadLockInterrupt();
                        }

                        return; // It's our turn to use the object. We later give it back when Exit is called.
                    }
                }
            }

            if(ourTurnToAlloc) {
                // This block only is executed when we wanted to verify that
                // previous threads have not placed locks on the same object we
                // are operating on.
                goto proceedWithLockAllocation;
            }

            // No thread has previously locked this object or the lock cache has been wiped.
            // We would normally use a lock here to synchronize access to the array, but this IS
            // the lock code, which would cause infinite recursion.
            if(lockAllocNextTicket == lockAllocTicketCanAlloc) {
                // No other threads are allocating a lock.
                lockAllocNextTicket++;
            } else {
                uint myAllocTicket = lockAllocNextTicket++;

                while (lockAllocTicketCanAlloc != myAllocTicket) {
                    // wait impatiently (spin)
                }

                ourTurnToAlloc = true;

                // Now, wait! What if it just so happened that two threads have noticed
                // that there is no lock available, and they both fell into this alloc
                // portion of the code? This would result in two locks for the same object.
                // We don't want to do that, so, first, re-check that the thread we were
                // waiting for didn't allocate a lock for the object we're looking for.
                goto checkForExisting;
            }

            proceedWithLockAllocation:
            int nextFreeLockSlot = GetNextFreeLockSlot();
            locks[nextFreeLockSlot] = new ThreadObjectLock(obj);
            locks[nextFreeLockSlot].nextThreadTicket++;

            lockAllocTicketCanAlloc++; // We're done with the allocation, other threads can do it now
        }

        /// <summary>
        /// Releases an exclusive lock on the specified object.
        /// </summary>
        /// <param name="obj">The object on which to release the lock.</param>
        public static void Exit(object obj)
        {
            // Get the ThreadObjectLock instance that describes the object.
            for (int i = 0; i < locks.Length; i++) {
                if (locks[i].objectReference == obj) {
                    // Advance the "now serving" counter.
                    locks[i].threadWithTicketCanLock++;

                    // Lock has changed, wake up any sleepy threads that are waiting
                    // for their turn to get a lock on the object.
                    Platform.TriggerThreadLockInterrupt();

                    return;
                }
            }

            // No thread locks that describe the object. This means that either:
            //    a) the clean-up routine has deleted a lock that was still in use
            //    b) the caller has provided an object that hasn't been locked before.
            // In either case, report this anomaly, since any threads that might have
            // been waiting for their turn for a lock will now either wait indefinetly or
            // error out, since they don't have a valid reference to said lock.
            Debug.LogWarning("An attempt to release a lock for an object that doesn't have an active lock has been made.");
        }
    }
}
