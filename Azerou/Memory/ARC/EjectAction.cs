using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.ARC
{
    internal enum EjectAction
    {
        /// <summary>
        /// No action should be taken.
        /// </summary>
        Nothing,

        /// <summary>
        /// Defer the destruction of the object (retire the object).
        /// </summary>
        Delay,

        /// <summary>
        /// Destroy the object.
        /// </summary>
        Destroy
    }
}
