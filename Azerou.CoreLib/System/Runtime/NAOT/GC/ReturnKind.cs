using System;
using System.Collections.Generic;

namespace System.Runtime.NAOT.GC
{
    /// <summary>
    /// Encoding return type information in GcInfo.
    /// </summary>
    /// <remarks>
    /// When a method is stopped at a call - site for GC (ex: via return-address
    /// hijacking) the runtime needs to know whether the value is a GC - value
    /// (gc - pointer or gc - pointers stored in an aggregate).
    /// It needs this information so that mark - phase can preserve the gc-pointers
    /// being returned.
    /// 
    /// <br/><br/>
    /// 
    /// The Runtime doesn't need the precise return-type of a method.
    /// It only needs to find the GC-pointers in the return value.
    /// The only scenarios currently supported by CoreCLR are:
    /// 1. Object references
    /// 2. ByRef pointers
    /// 3. ARM64/X64 only : Structs returned in two registers
    /// 4. X86 only : Floating point returns to perform the correct save/restore
    ///               of the return value around return-hijacking.
    ///               
    /// <br/><br/>
    /// 
    /// Based on these cases, the legal set of ReturnKind enumerations are specified
    /// for each architecture/encoding.
    /// A value of this enumeration is stored in the GcInfo header.
    /// </remarks>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfotypes.h#L187
    enum ReturnKind
    {
        // Cases for Return in one register

        RT_Scalar = 0,
        RT_Object = 1,
        RT_ByRef = 2,

        RT_Float = 3,       // Encoding 3 means RT_Float on X86

        /// <summary>
        /// An intermediate step for staged bringup. When ReturnKind is RT_Unset, it means that the JIT did not set
        /// the ReturnKind in the GCInfo, and therefore the VM cannot rely on it, and must use other mechanisms
        /// (similar to GcInfo ver 1) to determine the Return type's GC information.
        /// </summary>
        RT_Unset = 3,       // RT_Unset on other platforms

        // Cases for Struct Return in two registers
        //
        // We have the following equivalencies, because the VM's behavior is the same
        // for both cases:
        // RT_Scalar_Scalar == RT_Scalar
        // RT_Obj_Scalar    == RT_Object
        // RT_ByRef_Scalar  == RT_Byref
        // The encoding for these equivalencies will play out well because
        // RT_Scalar is zero.
        //
        // Naming: RT_firstReg_secondReg
        // Encoding: <Two bits for secondRef> <Two bits for first Reg>
        //
        // This encoding with exclusive bits for each register is chosen for ease of use,
        // and because it doesn't cost any more bits.
        // It can be changed (ex: to a linear sequence) if necessary.
        // For example, we can encode the GC-information for the two registers in 3 bits (instead of 4)
        // if we approximate RT_Obj_ByRef and RT_ByRef_Obj as RT_ByRef_ByRef.

        // RT_Scalar_Scalar = RT_Scalar
        RT_Scalar_Obj = RT_Object << 2 | RT_Scalar,
        RT_Scalar_ByRef = RT_ByRef << 2 | RT_Scalar,

        // RT_Obj_Scalar   = RT_Object
        RT_Obj_Obj = RT_Object << 2 | RT_Object,
        RT_Obj_ByRef = RT_ByRef << 2 | RT_Object,

        // RT_ByRef_Scalar  = RT_Byref
        RT_ByRef_Obj = RT_Object << 2 | RT_ByRef,
        RT_ByRef_ByRef = RT_ByRef << 2 | RT_ByRef,

        // Illegal or uninitialized value,
        // Not a valid encoding, never written to image.
        RT_Illegal = 0xFF
    };
}
