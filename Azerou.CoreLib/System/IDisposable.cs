using System;
using System.Collections.Generic;

namespace System
{
    /// <summary>
    /// Provides a mechanism for releasing unmanaged resources.
    /// </summary>
    public interface IDisposable
    {
        /// <summary>
        /// Completely frees this object from memory.
        /// </summary>
        public void Dispose();
    }
}
