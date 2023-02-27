using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.NAOT.SEH;

namespace System.Runtime.NAOT.SEH
{
    /// <summary>
    /// Contains information about the exception handling behavior of a function, including the address of the function's
    /// exception handler and a flag indicating whether the function has an exception handler or a termination handler. 
    /// </summary>
    // https://github.com/dotnet/corert/blob/master/src/Native/Runtime/windows/CoffNativeCodeManager.cpp#L83
    [StructLayout(LayoutKind.Explicit)]
    unsafe struct SEHUnwindInfo
    {
        /// <summary>
        /// A packed field. See <see cref="Version"/> and <see cref="Flags"/>.
        /// </summary>
        [FieldOffset(0)] internal byte VersionAndFlags;

        /// <summary>
        /// Length of the function prolog in bytes.
        /// </summary>
        [FieldOffset(1)] internal byte SizeOfProlog;

        /// <summary>
        /// The number of slots in the unwind codes array. Some unwind codes, for example, UWOP_SAVE_NONVOL, require more than one slot in the array.
        /// </summary>
        [FieldOffset(2)] internal byte CountOfUnwindCodes;

        /// <summary>
        /// A packed field. See <see cref="FrameOffset"/> and <see cref="FrameRegister"/>.
        /// </summary>
        [FieldOffset(3)] internal byte FrameRegisterAndOffset;

        // this is an array of 1 in the original source, meaning it might have any size.
        // this means that sizeof(UNWIND_INFO) is incorrect, and should *not* be used
        [FieldOffset(4)] internal SEHUnwindCode _UnwindCode;

        internal const uint OFFSETOF__UnwindCode = 4;

        /// <summary>
        /// An array of items that explains the effect of the prolog on the nonvolatile registers and RSP. See the section on UNWIND_CODE for the meanings of individual items. For alignment purposes, this array always has an even number of entries, and the final entry is potentially unused. In that case, the array is one longer than indicated by the count of unwind codes field.
        /// </summary>
        internal SEHUnwindCode* UnwindCode {
            get {
                fixed(SEHUnwindInfo* self = &this) {
                    return &self->_UnwindCode;
                }
            }
        }
        
        /// <summary>
        /// The Version field specifies the version of the <see cref="SEHUnwindInfo"/> structure. It should be set to 1.
        /// </summary>
        internal byte Version => (byte)(VersionAndFlags & 0b00001111);

        /// <summary>
        /// Specifies the exception handling behavior of the function.
        /// </summary>
        internal SEHUnwindInfoFlags Flags => (SEHUnwindInfoFlags)(VersionAndFlags >> 4);
        
        /// <summary>
        /// If nonzero, then the function uses a frame pointer (FP), and this field is the number of the nonvolatile register used as the frame pointer, using the same encoding for the operation info field of UNWIND_CODE nodes.
        /// </summary>
        internal byte FrameRegister => (byte)(FrameRegisterAndOffset & 0b00001111);

        /// <summary>
        /// If the frame register field is nonzero, this field is the scaled offset from RSP that is applied to the FP register when it's established. The actual FP register is set to RSP + 16 * this number, allowing offsets from 0 to 240. This offset permits pointing the FP register into the middle of the local stack allocation for dynamic stack frames, allowing better code density through shorter instructions. (That is, more instructions can use the 8-bit signed offset form.)
        /// </summary>
        internal byte FrameOffset => (byte)(FrameRegisterAndOffset >> 4);
    }
}
