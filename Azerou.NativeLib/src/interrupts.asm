_TEXT SEGMENT

; Pushes all GPRs to the stack, with the exception of RBP and RSP registers. 
pushaq MACRO
    push r15
    push r14
    push r13
    push r12
    push r11
    push r10
    push r9
    push r8
    push rdi
    push rsi
    push rbx
    push rdx
    push rcx
    push rax
ENDM

; Pops all GPRs from the stack, with the exception of RBP and RSP registers.
popaq MACRO
    pop rax
    pop rcx
    pop rdx
    pop rbx
    pop rsi
    pop rdi
    pop r8
    pop r9
    pop r10
    pop r11
    pop r12
    pop r13
    pop r14
    pop r15
ENDM

; This symbol name is expected to be defined by a C# RuntimeExport.
EXTERN exception_handler: PROC

; This macro creates an ISR handler that will call the C#-defined exception handler (symbol name "exception_handler")
isr MACRO num
    PUBLIC isr&num

    isr&num PROC
        mov rcx, num
        call exception_handler
        hlt
    isr&num ENDP
ENDM

; This macro creates an IRQ handler that will call a C#-defined IRQ handler.
; The symbol name depends on the given IRQ number; the format of the name is "irq(IRQ NUMBER)_handler".
; For example, "irq 0" will create an IRQ handler that calls "irq0_handler".
irq MACRO num
    EXTERN irq&num&_handler: PROC
    PUBLIC irq&num

    irq&num PROC
        push rbp
        mov rbp, rsp
        pushaq
        call irq&num&_handler
        popaq
        pop rbp
        iretq
    irq&num ENDP
ENDM

isr 0
isr 1
isr 2
isr 3
isr 4
isr 5
isr 6
isr 7
isr 8
isr 9
isr 10
isr 11
isr 12
isr 13
isr 14
isr 15
isr 16
isr 17
isr 18
isr 19
isr 20
isr 21
isr 22
isr 23
isr 24
isr 25
isr 26
isr 27
isr 28
isr 29
isr 30
isr 31
isr 128

irq 0
irq 1
irq 2
irq 3
irq 4
irq 5
irq 6
irq 7
irq 8
irq 9
irq 10
irq 11
irq 12
irq 13
irq 14
irq 15

PUBLIC _reload_segreg
_reload_segreg PROC
    mov cx, 10h			; Set DS, ES, FS, GS, and SS segments to 0x10
    mov ds, cx		
    mov es, cx
    mov fs, cx
    mov gs, cx
    mov ss, cx
    
    ; Set code selector
    mov dx, 08h			; We will be using 0x08 as a code selector.
    movzx rdx, dx		; Clear everything that was beyond the first byte in RDX.
    lea rcx, exit		; Load the address of the exit to RCX.
    push rdx			; Code selector  (A)		RDX
    push rcx			; Return address (B)		RCX
    retfq				; Pops (A) and (B) and effectively jumps to exit

    exit:
        ret					; Pops the value on the stack, in our case the original return address
_reload_segreg ENDP

PUBLIC load_idt
load_idt PROC
    lidt FWORD PTR[rcx]
    ret
load_idt ENDP

PUBLIC _cli
_cli PROC
    cli
    ret
_cli ENDP

PUBLIC _sti
_sti PROC
    sti
    ret
_sti ENDP

PUBLIC _hlt
_hlt PROC
    hlt
    ret
_hlt ENDP


_TEXT ENDS

END