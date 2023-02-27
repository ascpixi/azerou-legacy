using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT.SEH
{
    /// <summary>
    /// Represents an individual unwind code, which is used to specify how the stack should be
    /// unwound when an exception is thrown.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 2)]
    internal struct SEHUnwindCode
    {
        /// <summary>
        /// Specifies the offset, in bytes, of the instruction that caused the exception from the beginning of the function. This is used to determine which function in the call stack caused the exception.
        /// </summary>
        [FieldOffset(0)] internal byte CodeOffset;

        /// <summary>
        /// A packed field. See <see cref="UnwindOp"/> and <see cref="OpInfo"/>.
        /// </summary>
        [FieldOffset(1)] internal byte UnwindOpAndOpInfo;

        /// <summary>
        /// (union with <see cref="CodeOffset"/>)
        /// </summary>
        [FieldOffset(0)] internal ushort FrameOffset;

        /// <summary>
        /// Specifies the type of operation that the unwind code represents. 
        /// </summary>
        internal SEHUnwindOpCode UnwindOp {
            get {
                return (SEHUnwindOpCode)(UnwindOpAndOpInfo & 0b00001111);
            }

            set {
                UnwindOpAndOpInfo &= 0b11110000;
                UnwindOpAndOpInfo |= (byte)((byte)value & 0b00001111);
            }
        }

        /// <summary>
        /// Specifies additional information about the operation specified in the UnwindOp field. The meaning of the OpInfo field depends on the value of the UnwindOp field.
        /// </summary>
        internal byte OpInfo {
            get {
                return (byte)(UnwindOpAndOpInfo >> 4);
            }

            set {
                UnwindOpAndOpInfo &= 0b00001111;
                UnwindOpAndOpInfo |= (byte)(value << 4);
            }
        }
    }
}
