using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT
{
    /// <summary>
    /// An NAOT runtime object. Defines a lock that supports single writers and multiple readers.
    /// </summary>
    // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/RWLock.h#L7
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct ReaderWriterLock
    {
        /// <summary>
        /// Lock used for R/W synchronization
        /// </summary>
        internal volatile int RWLock;

        /// <summary>
        /// Spin count for a reader waiting for a writer to release the lock
        /// </summary>
        internal int spinCount;

        /// <summary>
        /// True if the spinning writers should block when GC is in progress
        /// </summary>
        internal bool fBlockOnGc;
    }
}
