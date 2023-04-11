using Azerou.Debugging.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Multitasking.Threading
{
    /// <summary>
    /// Represents a circular queue of threads.
    /// </summary>
    internal sealed class ThreadQueue
    {
        /// <summary>
        /// The thread node that is next in queue.
        /// </summary>
        public ThreadQueueNode Current { get; private set; }

        /// <summary>
        /// The first node in the queue/chain.
        /// </summary>
        public ThreadQueueNode First { get; private set; }

        /// <summary>
        /// The last node in the queue/chain.
        /// </summary>
        public ThreadQueueNode Last { get; private set; }

        /// <summary>
        /// Initializes a new thread queue, with a single main thread
        /// mode that points to itself.
        /// </summary>
        public ThreadQueue(Thread mainThread)
        {
            Current = new ThreadQueueNode(mainThread);

            // Initialize the one node to point to itself.
            First = Last = Current;
        }

        /// <summary>
        /// Gets the thread that is currently at the head of the queue,
        /// and moves the queue forward.
        /// </summary>
        public Thread GetAndStepNext()
        {
            var node = Current;
            Current = Current.Next;
            return node.Thread;
        }

        /// <summary>
        /// Registers the specified thread in the queue if it has not
        /// been already registered.
        /// </summary>
        /// <param name="thread">The thread to register.</param>
        /// <returns><see langword="true"/> if the thread was not previously registered, and has been added to the queue; <see langword="false"/> otherwise.</returns>
        public bool TryRegisterThread(Thread thread)
        {
            if(thread.SchedulerNode == null) {
                RegisterThread(thread);
                return true;
            }

            // The thread is already registered and has its own scheduler
            // thread queue node.
            return false;
        }

        /// <summary>
        /// Registers a thread in the queue.
        /// </summary>
        /// <param name="thread">The thread to register.</param>
        /// <exception cref="InvalidOperationException">Thrown when an attempt is made to register an already registered thread.</exception>
        public void RegisterThread(Thread thread)
        {
            if(thread.SchedulerNode != null) {
                throw new InvalidOperationException("The thread is already registered.");
            }

            // This constructor will make the created node point to the
            // first node as the next one (so we have a cycle/loop in the flow),
            // and will also set the previous node at the Last node (which is now
            // the node that was *previously* last in chain. We have not done that
            // yet, but we'll do it in the next couple of lines.)
            var node = new ThreadQueueNode(thread, First, Last);

            Last.Next = node; // This pointed to the First node; now it will point to our node.
            Last = node;      // The node we've created is now the last node.

            thread.SchedulerNode = node;
        }

        public void UnregisterThread(Thread thread)
        {
            if(thread.SchedulerNode != null) {
                if(thread.SchedulerNode.Next == thread.SchedulerNode) {
                    // If the scheduler node points to itself, that means
                    // that it's the last one remaining - this means that
                    // the last thread has exited, and there is no work
                    // to be done.
                    ThreadScheduler.Terminate();
                    return;
                }

                // Change the flow, so that the node preceding the node
                // to remove now points to the node that was proceding
                // the node, effectively removing this node from the flow.
                thread.SchedulerNode.Previous = thread.SchedulerNode.Next;

                if(First == thread.SchedulerNode) {
                    First = thread.SchedulerNode.Next;
                }

                if(Last == thread.SchedulerNode) {
                    // Next points to the First node; and of course, Last can't
                    // be First if there are other nodes in the flow.
                    Last = thread.SchedulerNode.Previous;
                }

                // The node has been unregistered, update this change in the
                // Thread object as well.
                thread.SchedulerNode = null;
            } else {
                // TODO: log here
            }
        }
    }

    internal sealed class ThreadQueueNode
    {
        public ThreadQueueNode Next { get; set; }
        public ThreadQueueNode Previous { get; set; }

        public Thread Thread { get; private set; }

        public ThreadQueueNode(Thread thread)
        {
            // When a thread queue node is constructed, and there are no other nodes
            // in the chain, we initialize the flow in the configuration shown by the
            // following diagram:
            //      ┌────────┐
            //      │  Node  │  ───┐
            //      └────────┘     │
            //          ┖──────────┘
            // The node points to itself, meaning we get an infinite loop of ticking
            // the same thread.
            Thread = thread;
            Next = this;
            Previous = this;
        }

        public ThreadQueueNode(Thread thread, ThreadQueueNode first, ThreadQueueNode last)
        {
            // When a thread queue node is constructed, and there are other nodes
            // in the chain, we change the flow of the nodes, so that:
            //      - the node that was previously last now points at our node, so it's previous,
            //      - the node that is next in the chain is the first node, so that we loop back,
            //      - this node is now the last node.
            //  Previously:   ┌────────┐      ┌────────┐      ┌────────┐
            //                │  Node  │  ->  │  Node  │  ->  │  Node  │
            //                │   01   │  <┄  │   02   │  <┄  │   03   │
            //                └────────┘      └────────┘      └────────┘
            //                    ┖─────────────────────────────────┘ 
            Thread = thread;
            Previous = last;
            Next = first;
        }
    }
}
