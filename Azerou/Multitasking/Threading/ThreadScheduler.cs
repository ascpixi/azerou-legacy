using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Azerou.Multitasking.Threading
{
    /// <summary>
    /// Responsible for switching between threads and managing the
    /// distribution of threads on different cores.
    /// </summary>
    internal static class ThreadScheduler
    {
        // The registered threads. The next order in the queue is
        // indicated by the nextThread field.
        static readonly LinkedList<Thread> threads = new();

        //
        static LinkedListNode<Thread>? nextThread;

        /// <summary>
        /// Starts the thread scheduler, using the given thread as
        /// the main thread.
        /// </summary>
        public static void Start(Thread mainThread)
        {
            threads.AddFirst(mainThread);
            nextThread = threads.First;
        }

        /// <summary>
        /// The currently running thread. If this property returns <see langword="null"/>,
        /// the scheduler has either yet to start its thread schedule loop, or is currently
        /// in the process of switching thread contexts.
        /// </summary>
        public static Thread? Current { get; private set; }

        /// <summary>
        /// Signals to the scheduler that no threads are to be ticked,
        /// and that it should terminate the execution of its scheduler
        /// loop.
        /// </summary>
        public static void Terminate()
        {

        }
    }
}
