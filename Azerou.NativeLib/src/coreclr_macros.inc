; coreclr_macros.inc - Macros ported from CoreCLR
; See: https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc
;      https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/AsmMacros.inc

; Effectively is a "jmp rax" instruction, with a REX.W prefix.
; This prefix does not do anything as far as the CPU is concerned,
; but it makes the instruction an epilogue marker for stack walkers.
; When (if) we implement our own stack walker, this will already take care
; of the epilogues in these stubs.
;       See more:
;           https://stackoverflow.com/questions/36788685/meaning-of-rex-w-prefix-before-amd64-jmp-ff25
;           https://github.com/dotnet/runtime/blob/v7.0.2/src/native/corehost/ijwhost/amd64/asmmacros.inc#L149
TAILJMP_RAX TEXTEQU <DB 048h, 0FFh, 0E0h>

; Define function entry/end macros.
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L114
LEAF_ENTRY macro Name, Section
    Section segment para 'CODE'
        align   16

        public  Name
        Name    proc
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L125
LEAF_END macro Name, section
        Name    endp  
    Section ends
endm

; Define alternate entry macro.
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L233
ALTERNATE_ENTRY macro Name
    public Name
    Name label proc
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/AsmMacros.inc#L163
NESTED_ENTRY macro Name, Section, Handler
    Section segment para 'CODE'
    align   16

        public  Name
ifb <Handler>
        Name    proc    frame
else
        Name    proc    frame:Handler

    endif
        ___FRAME_REG_SET = 0
        ___STACK_ADJUSTMENT_FORBIDDEN = 0

endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/AsmMacros.inc#L186
NESTED_END macro Name, section
    Name    endp
    Section ends
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L35
alloc_stack macro Size
    .errnz ___STACK_ADJUSTMENT_FORBIDDEN, alloc_stack cannot be used after save_reg_postrsp

    sub     rsp, Size
    .allocstack Size
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L53
save_reg_postrsp macro Reg, Offset
    .errnz ___FRAME_REG_SET, save_reg_postrsp cannot be used after set_frame

    mov     Offset[rsp], Reg
    .savereg Reg, Offset

    ___STACK_ADJUSTMENT_FORBIDDEN = 1
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L73
save_xmm128_postrsp macro Reg, Offset
    .errnz ___FRAME_REG_SET, save_reg_postrsp cannot be used after set_frame

    movdqa  Offset[rsp], Reg
    .savexmm128 Reg, Offset

    ___STACK_ADJUSTMENT_FORBIDDEN = 1
endm

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/vm/amd64/AsmMacros.inc#L103
END_PROLOGUE macro
    .endprolog
endm