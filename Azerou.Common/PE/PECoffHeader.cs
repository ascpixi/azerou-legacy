using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Azerou.Common.PE
{
    /// <summary>
    /// The COFF header of a PE file.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct PECoffHeader
    {
        const uint PE_COFF_SIGNATURE = 0x4550; // PE\0\0

        /// <summary>
        /// Should be <see cref="PE_COFF_SIGNATURE"/>.
        /// </summary>
        public uint Signature;

        /// <summary>
        /// The number that identifies the type of target machine.
        /// </summary>
        public PEMachineType Machine;

        /// <summary>
        /// The number of sections. This indicates the size of the section table, which immediately follows the headers.
        /// </summary>
        public ushort NumberOfSections;

        /// <summary>
        /// The low 32 bits of the number of seconds since 00:00 January 1, 1970 (a C run-time time_t value), which indicates when the file was created.
        /// </summary>
        public uint TimeDateStamp;

        /// <summary>
        /// The file offset of the COFF symbol table, or zero if no COFF symbol table is present. This value should be zero for an image because COFF debugging information is deprecated.
        /// </summary>
        public uint PointerToSymbolTable;

        /// <summary>
        /// The number of entries in the symbol table. This data can be used to locate the string table, which immediately follows the symbol table. This value should be zero for an image because COFF debugging information is deprecated.
        /// </summary>
        public uint NumberOfSymbols;

        /// <summary>
        /// The size of the optional header, which is required for executable files but not for object files. This value should be zero for an object file.
        /// </summary>
        public ushort SizeOfOptionalHeader;

        /// <summary>
        /// The flags that indicate the attributes of the file.
        /// </summary>
        public PECoffCharacteristics Characteristics;

        /// <summary>
        /// The optional header. The size of this structure is equal to <see cref="SizeOfOptionalHeader"/>.
        /// </summary>
        public PEOptionalHeader OptionalHeader;

        public unsafe PESectionHeader* Sections {
            get {
                fixed (PECoffHeader* self = &this) {
                    return (PESectionHeader*)((byte*)&self->OptionalHeader + SizeOfOptionalHeader);
                }
            }
        }

        /// <summary>
        /// Finds a section by its name.
        /// </summary>
        /// <param name="name">The name of the section to find. Should not be greater than 8 characters in length.</param>
        /// <returns>If found, the pointer to the section header. Otherwise, a null pointer is returned.</returns>
        public unsafe PESectionHeader* FindSectionByName(string name)
        {
            if (name.Length > 8) {
                Debug.Panic("Attempted to find a section with a name over 8 characters; state/memory corruption might have occured.");
                return (PESectionHeader*)0;
            }

            byte* ascii = stackalloc byte[8];
            for (int i = 0; i < name.Length; i++) {
                ascii[i] = (byte)name[i];
            }

            // stackalloc SHOULD be initialized to 0. If this is not the case,
            // fill all unset values with 0s here.

            ulong nameU8 = *(ulong*)ascii;

            for (int i = 0; i < NumberOfSections; i++) {
                var section = &Sections[i];

                if (section->RawName == nameU8) {
                    return section;
                }
            }

            return null;
        }

        /// <summary>
        /// Reads the PE image at the given address.
        /// </summary>
        /// <param name="ptr">The pointer to the beginning of the image; also known as the image base. The first bytes under this address should read 'M' and 'Z' in ASCII.</param>
        /// <returns>The read PE header. If a kernel panic has occured, the function will return a null pointer.</returns>
        public unsafe static PECoffHeader* ReadPE(void* ptr)
        {
            byte* bPtr = (byte*)ptr;

            if (bPtr[0] != (byte)'M' || bPtr[1] != (byte)'Z') {
                Debug.Panic("Invalid PE image read @ " + (ulong)ptr + "; MZ signature invalid. This may mean a possible image base mismatch.");
                return null;
            }

            uint e_lfaNew = *(uint*)&bPtr[0x3c];

            var coff = (PECoffHeader*)(bPtr + e_lfaNew);
            if(coff->Signature != PE_COFF_SIGNATURE) {
                Debug.Panic("Invalid PE image read @ " + (ulong)ptr + "; COFF PE signature invalid. This might mean either memory corruption or an invalid image at compile time. (MZ signature is valid)");
                return null;
            }

            return coff;
        }
    }

}
