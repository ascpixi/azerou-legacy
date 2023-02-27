using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azerou.ILWeaving
{
    internal static class MemoryManagerTest
    {
        public static void NullBarrier<T>(ref T address) where T : class
        {
            address = null;
        }
    }
}
