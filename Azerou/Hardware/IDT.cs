using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azerou.Hardware
{
    /// <summary>
    /// Represents an x86 Interrupt Descriptor Table (IDT).
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16 * 256)]
    public struct IDT
    {
        unsafe IDTEntry* Entries {
            get {
                fixed(IDT* self = &this) {
                    return (IDTEntry*)self;
                }
            }
        }

        /// <summary>
        /// Gets the interrupt descriptor under the given index.
        /// </summary>
        // By limiting the index to be a byte, we ensure that we cannot
        // get values above 255 - which means we cannot get an index
        // that is out of bounds.
        public unsafe IDTEntry this[byte idx] {
            get => Entries[idx];
            set => Entries[idx] = value;
        }
    }

    /// <summary>
    /// Represents an interrupt descriptor; that is, an entry of a Interrupt Descriptor Table.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct IDTEntry
    {
        ushort offsetLow;

        /// <summary>
        /// A segment selector that points to a valid code segment.
        /// </summary>
        public ushort SegmentSelector;

        /// <summary>
        /// A 3-bit value which is an offset into the Interrupt Stack Table, which is stored in the Task State Segment. If the bits are all set to zero, the Interrupt Stack Table is not used.
        /// </summary>
        public byte IST;

        byte typeAttributes;
        ushort offsetMid;
        uint offsetHigh;
        readonly uint reserved;

        /// <summary>
        /// The address of the interrupt service routine (ISR) that will be
        /// called when the interrupt vector described by this IDT entry is
        /// called.
        /// </summary>
        public nuint ISRAddress {
            get => offsetLow | ((nuint)offsetMid << 16) | ((nuint)offsetHigh << 32);
            set {
                offsetLow = (ushort)(value & 0xFFFF);
                offsetMid = (ushort)((value >> 16) & 0xFFFF);
                offsetHigh = (ushort)((value >> 32) & 0xFFFF_FFFF);
            }
        }

        /// <summary>
        /// A 4-bit value which defines the type of gate this Interrupt Descriptor represents.
        /// </summary>
        public IDTGateType GateType {
            get => (IDTGateType)(typeAttributes & 0b1111);
            set {
                typeAttributes &= 0b1111_0000;
                typeAttributes |= (byte)value;
            }
        }

        /// <summary>
        /// A 2-bit value which defines the CPU Privilege Levels which are allowed to access this interrupt
        /// via the <c>INT</c> instruction. Hardware interrupts ignore this mechanism.
        /// </summary>
        public byte DescriptorPrivlidgeLevel {
            get => (byte)((typeAttributes & 0b0110_0000) >> 5);
            set {
                typeAttributes &= 0b1001_1111;
                typeAttributes |= (byte)((value & 0b11) << 5);
            }
        }

        /// <summary>
        /// Whether the entry is present. Must be <see langword="true"/> in
        /// order for the descriptor to be valid.
        /// </summary>
        public bool Present {
            get => (typeAttributes & 0b1000_0000) != 0;
            set {
                if(value) {
                    typeAttributes |= 0b1000_0000;
                } else {
                    typeAttributes &= 0b0111_1111;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public IDTEntry()
        {

        }
    }

    public enum IDTGateType : byte
    {
        CallGate32 = 0b0000,
        TaskGate32 = 0b0001,
        InterruptGate32 = 0b0100,
        TrapGate32 = 0b0101,
        InterruptGate64 = 0b1110,
        TrapGate64 = 0b1111
    }
}
