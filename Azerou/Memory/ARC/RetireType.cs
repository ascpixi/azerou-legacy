using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory.ARC
{
    internal enum RetireType
    {
        DecrementStrongCount,
        DecrementWeakCount,
        Dispose
    }
}
