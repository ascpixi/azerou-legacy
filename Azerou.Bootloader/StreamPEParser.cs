using Azerou.Common.PE;
using System;
using System.Collections.Generic;
using Azerou.Bootloader.UEFI.IO;
using Azerou.Bootloader.UEFI;

namespace Azerou.Bootloader
{
    internal static class StreamPELoader
    {
        const ushort PE_SECTION_AMOUNT_SANE_LIMIT = 32;

        public unsafe static EFIStatus Load(EFIFileProtocol* file, out PECoffHeader loaded)
        {
            EFIStatus status;

            status = file->GetInfo<EFIFileInfo>(in EFIFileInfo.Guid, out var info);
            if (status != EFIStatus.Success) {
                // handle
            }

            byte* vb = stackalloc byte[4]; // verification buffer

            Debug.Log("Loading kernel binary of %s bytes...", info.FileSize);
            file->Read(2, vb);
            if (vb[0] != (byte)'M' || vb[1] != (byte)'Z') {
                loaded = default;
                return ErrorReporting.ReportError(EFIStatus.LoadError, "Couldn't load the kernel binary; MZ signature incorrect. Read: 0x%x, 0x%x", vb[0], vb[1]);
            }

            // Signature valid, 0x3C holds the location of the COFF header
            file->SetPosition(0x3C);
            file->Read(sizeof(uint), vb);

            uint lfaNew = *(uint*)vb;

            file->SetPosition(lfaNew);
            file->Read(2, vb);

            if (vb[0] != (byte)'P' || vb[1] != (byte)'E' || vb[2] != 0x00 || vb[3] != 0x00) {
                loaded = default;
                return ErrorReporting.ReportError(EFIStatus.LoadError, "Couldn't load the kernel binary; PE signature incorrect. Read: 0x%x, 0x%x, 0x%x, 0x%x", vb[0], vb[1], vb[2], vb[3]);
            }

            uint coff = lfaNew + 4;

            file->SetPosition(coff + 0);
            file->Read(sizeof(PEMachineType), vb);

            if ((*(PEMachineType*)vb) != PEMachineType.AMD64) {
                loaded = default;
                return ErrorReporting.ReportError(EFIStatus.LoadError, "Couldn't load the kernel binary; not a 64-bit executable. Machine type ID: 0x%x", *(ushort*)vb);
            }

            file->SetPosition(coff + 2);
            file->Read(sizeof(ushort), vb);
            ushort numberOfSections = *(ushort*)vb;

            if (numberOfSections > PE_SECTION_AMOUNT_SANE_LIMIT) {
                Debug.LogWarning("The number of section in the kernel binary (%s) is over the sanity check limit.", numberOfSections);
            }

            file->SetPosition(coff + 16);
            file->Read(sizeof(ushort), vb);
            ushort sizeOfOptionalHeader = *(ushort*)vb;

            uint optional = coff + 18 + 2;

            file->SetPosition(optional + 0);
            file->Read(2, vb);

            if (*(ushort*)vb != 0x20Bu) {
                loaded = default;
                return ErrorReporting.ReportError(EFIStatus.LoadError, "Couldn't load the kernel binary; not a PE32+ file. ID: 0x%x", *(ushort*)vb);
            }

            // Section headers always follow all PE headers
            ulong sectionInfoStart =
                coff + // everything behind the COFF header (DOS stub, Rich information, etc.)
                20 +   // COFF header (always 20 bytes)
                sizeOfOptionalHeader;

            // stackalloc length verified previously
            var sections = stackalloc PESectionHeader[numberOfSections];
            file->SetPosition(sectionInfoStart);
            file->Read((nuint)sizeof(PESectionHeader) * numberOfSections, sections);

            ulong virtSize = 0;
            for (int i = 0; i < numberOfSections; i++) {
                var sec = &sections[i];
                virtSize =
                    virtSize > sec->VirtualAddress + sec->VirtualSize
                    ? virtSize
                    : sec->VirtualAddress + sec->VirtualSize;
            }
        }
    }
}
