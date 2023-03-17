using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Multitasking.Threading
{
    /// <summary>
    /// Manages symmetric concurrent execution.
    /// </summary>
    internal class Concurrency
    {
        /// <summary>
        /// Returns the number of concurrent parallel hardware threads supported.
        /// </summary>
        /// <returns>The maximum number of concurrent execution units that can run independently of each other at a given time.</returns>
        public static int GetHardwareConcurrency()
        {
            // TODO: When we implement threading, this needs to return the actual
            // number of concurrent threads that can execute at one time.
            return 1;
        }

        /// <summary>
        /// Returns the ID of the hardware thread that this method has been called from.
        /// The returned value is guaranteed to be static for a given software thread.
        /// </summary>
        public static int GetHardwareThreadID()
        {
            return 0;
        }
    }
}
