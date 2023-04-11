using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Multitasking.Threading
{
    /// <summary>
    /// Represents a kernel thread.
    /// </summary>
    public sealed class Thread
    {
        /// <summary>
        /// The currently running thread.
        /// </summary>
        public static Thread Current {
            get {
                if(ThreadScheduler.Current == null) {

                }
            }
        }

        /// <summary>
        /// The internal thread scheduler queue node that is
        /// associated with the thread. If <see langword="null"/>,
        /// the thread is not in any scheduler queue, making it
        /// effectively inactive.
        /// </summary>
        internal ThreadQueueNode? SchedulerNode { get; set; }

        /// <summary>
        /// Restores control back to the kernel thread scheduler.
        /// This method can be called either by the thread itself
        /// or a timer set up by a scheduler.
        /// </summary>
        public void Yield()
        {

        }
    }
}
