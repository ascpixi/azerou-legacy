#include <stdint.h>
#include <intrin.h>

#define IDTE_TA_GATETYPE_INTERRUPT (0b1110)  // Specifies that the IDT entry describes an Interrupt Service Routine.
#define IDTE_TA_GATETYPE_TRAP	(0b1111)     // Specifies that the IDT entry describes an exception handler.
#define IDTE_TA_DPL_0 (0 << 5)		// Specifies that only ring 0 code can access this interrupt. 
#define IDTE_TA_DPL_1 (1 << 5)      // Specifies that ring 1 and 0 code can access this interrupt.
#define IDTE_TA_DPL_2 (2 << 5)		// Specifies that ring 2, 1, and 0 can access this interrupt.
#define IDTE_TA_DPL_3 (3 << 5)		// Specifies that code from all protection rings can use this interrupt. 
#define IDTE_TA_PRESENT (1 << 7)	// Specifies that the IDT entry is present. This flag must be present for all valid IDTEs.

// This constant will be used as the type attribute value for all IDTs.
#define IDTE_TYPEATTR_KERNEL_INT (IDTE_TA_GATETYPE_INTERRUPT | IDTE_TA_DPL_0 | IDTE_TA_PRESENT)

// Represents a Interrupt Descriptor Table entry.
typedef struct IDTEntry {
	// Bits 0..15 of the address of the entry point of the Interrupt Service Routine.
	uint16_t base_low;

	// A segment selector with multiple fields which must point to a valid code segment in the GDT.
	uint16_t selector;

	// Reserved. First three bits contain the IST offset, which is not used if all of the bits are set to 0.
	uint8_t reserved0;

	// Contains the following:
	//     - bits 0..3: Gate Type: A 4-bit value which defines the type of gate this Interrupt Descriptor represents.
	//                             In long mode there are two valid type values:
	//								- 0b1110 or 0xE: 64-bit Interrupt Gate
	//								- 0b1111 or 0xF: 64-bit Trap Gate
	//     - bits 5..6: DPL: A 2-bit value which defines the CPU Privilege Levels which are allowed to access this interrupt via the INT instruction.
    //                       Hardware interrupts ignore this mechanism.
	//     - bit 7: Present bit. Must be set (1) for the descriptor to be valid.
	uint8_t type_attr;

	// Bits 16..31 of the address of the entry point of the Interrupt Service Routine.
	uint16_t base_mid;

	// Bits 32..63 of the address of the entry point of the Interrupt Service Routine.
	uint32_t base_high;

	// Reserved.
	uint32_t reserved1;
} IDTEntry;

int
isr0(), isr1(), isr2(), isr3(), isr4(), isr5(), isr6(), isr7(),
isr8(), isr9(), isr10(), isr11(), isr12(), isr13(), isr14(), isr15(),
isr16(), isr17(), isr18(), isr19(), isr20(), isr21(), isr22(), isr23(),
isr24(), isr25(), isr26(), isr27(), isr28(), isr29(), isr30(), isr31(),
isr128();

int
irq0(), irq1(), irq2(), irq3(), irq4(), irq5(), irq6(), irq7(),
irq8(), irq9(), irq10(), irq11(), irq12(), irq13(), irq14(), irq15();


void load_gdt(void* gdtr) {
	_lgdt(gdtr);
	_reload_segreg();
}

// Sets the attributes of the given IDT entry.
void idt_set(IDTEntry* idt, int idx, uintptr_t base, uint16_t selector, uint8_t type_attr) {
	idt[idx].base_low = base & 0xFFFF;
	idt[idx].base_mid = (base >> 16) & 0xFFFF;
	idt[idx].base_high = (base >> 32) & 0xFFFFFFFF;
	idt[idx].selector = selector;
	idt[idx].type_attr = type_attr;
	idt[idx].reserved0 = 0;
	idt[idx].reserved1 = 0;
}

// Sets up the IDT.
void set_idt_entries(IDTEntry* idt) {
	/* set ISR entries */
	idt_set(idt, 0, (uintptr_t)isr0, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 1, (uintptr_t)isr1, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 2, (uintptr_t)isr2, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 3, (uintptr_t)isr3, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 4, (uintptr_t)isr4, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 5, (uintptr_t)isr5, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 6, (uintptr_t)isr6, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 7, (uintptr_t)isr7, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 8, (uintptr_t)isr8, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 9, (uintptr_t)isr9, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 10, (uintptr_t)isr10, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 11, (uintptr_t)isr11, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 12, (uintptr_t)isr12, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 13, (uintptr_t)isr13, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 14, (uintptr_t)isr14, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 15, (uintptr_t)isr15, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 16, (uintptr_t)isr16, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 17, (uintptr_t)isr17, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 18, (uintptr_t)isr18, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 19, (uintptr_t)isr19, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 20, (uintptr_t)isr20, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 21, (uintptr_t)isr21, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 22, (uintptr_t)isr22, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 23, (uintptr_t)isr23, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 24, (uintptr_t)isr24, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 25, (uintptr_t)isr25, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 26, (uintptr_t)isr26, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 27, (uintptr_t)isr27, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 28, (uintptr_t)isr28, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 29, (uintptr_t)isr29, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 30, (uintptr_t)isr30, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 31, (uintptr_t)isr31, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 128, (uintptr_t)isr128, 0x08, IDTE_TYPEATTR_KERNEL_INT);

	/* set IDT entries */
	idt_set(idt, 32, (uintptr_t)irq0, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 33, (uintptr_t)irq1, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 34, (uintptr_t)irq2, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 35, (uintptr_t)irq3, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 36, (uintptr_t)irq4, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 37, (uintptr_t)irq5, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 38, (uintptr_t)irq6, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 39, (uintptr_t)irq7, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 40, (uintptr_t)irq8, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 41, (uintptr_t)irq9, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 42, (uintptr_t)irq10, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 43, (uintptr_t)irq11, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 44, (uintptr_t)irq12, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 45, (uintptr_t)irq13, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 46, (uintptr_t)irq14, 0x08, IDTE_TYPEATTR_KERNEL_INT);
	idt_set(idt, 47, (uintptr_t)irq15, 0x08, IDTE_TYPEATTR_KERNEL_INT);
}

int isr0()
{
	return 0;
}

int isr128()
{
	return 0;
}

int isr31()
{
	return 0;
}

int isr30()
{
	return 0;
}

int isr29()
{
	return 0;
}

int isr28()
{
	return 0;
}

int isr27()
{
	return 0;
}

int isr26()
{
	return 0;
}

int isr25()
{
	return 0;
}

int isr24()
{
	return 0;
}

int isr23()
{
	return 0;
}

int isr22()
{
	return 0;
}

int isr21()
{
	return 0;
}

int isr20()
{
	return 0;
}

int isr19()
{
	return 0;
}

int isr18()
{
	return 0;
}

int isr17()
{
	return 0;
}

int isr16()
{
	return 0;
}

int isr15()
{
	return 0;
}

int isr14()
{
	return 0;
}

int isr13()
{
	return 0;
}

int isr12()
{
	return 0;
}

int isr11()
{
	return 0;
}

int isr10()
{
	return 0;
}

int isr9()
{
	return 0;
}

int isr8()
{
	return 0;
}

int isr7()
{
	return 0;
}

int isr6()
{
	return 0;
}

int isr5()
{
	return 0;
}

int isr4()
{
	return 0;
}

int isr3()
{
	return 0;
}

int isr2()
{
	return 0;
}

int isr1()
{
	return 0;
}
