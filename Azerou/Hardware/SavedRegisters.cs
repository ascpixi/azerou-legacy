using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Hardware
{
    internal readonly ref struct SavedRegisters
    {
        public readonly ulong RAX;
        public readonly ulong RCX;
        public readonly ulong RDX;
        public readonly ulong RBX;
        public readonly ulong RSI;
        public readonly ulong RDI;
        public readonly ulong R8;
        public readonly ulong R9;
        public readonly ulong R10;
        public readonly ulong R11;
        public readonly ulong R12;
        public readonly ulong R13;
        public readonly ulong R14;
        public readonly ulong R15;
    }
}
