using Azerou.Memory.Virtual;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Multitasking
{
    /// <summary>
    /// Represents a user-mode process.
    /// </summary>
    public class Process
    {
        /// <summary>
        /// The ID of the process (PID), unique to its lifetime.
        /// </summary>
        public uint ID { get; private set; }

        /// <summary>
        /// The page map of the process. This structure defines what
        /// virtual memory addresses map to what physical addresses.
        /// This is used to abstract the memory view of the process.
        /// </summary>
        public PageMapL4 PageMap;

        /// <summary>
        /// Whether the process has reached the end of its life-time.
        /// A terminated process's ID might be reused by newly opened
        /// processes.
        /// </summary>
        public bool Terminated { get; private set; }
    }
}
