; cid.asm - Cached Interface Dispatch Assembly stubs
; Arguments are stored in RCX, RDX, etc...

; This macro is copied directly from CoreCLR. It effectively is a "jmp rax"
; instruction, with a REX.W prefix. This prefix does not do anything as far
; as the CPU is concerned, but it makes the instruction an epilogue marker
; for stack walkers. When (if) we implement our own stack walker, this will
; already take care of the epilogues in these stubs.
;       See more:
;           https://stackoverflow.com/questions/36788685/meaning-of-rex-w-prefix-before-amd64-jmp-ff25
;           https://github.com/dotnet/runtime/blob/v7.0.2/src/native/corehost/ijwhost/amd64/asmmacros.inc#L149
TAILJMP_RAX TEXTEQU <DB 048h, 0FFh, 0E0h>

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/AsmOffsets.h#L63
OFFSETOF__InterfaceDispatchCell__m_pCache equ 8

; Stub dispatch routine for dispatch to a vtable slot
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/StubDispatch.asm#L74
RhpVTableOffsetDispatch PROC
	; r10 currently contains the indirection cell address.
    ; load rax to point to the vtable offset (which is stored in the m_pCache field).
    mov     rax, [r10 + OFFSETOF__InterfaceDispatchCell__m_pCache]

    ; Load the MethodTable from the object instance in rcx, and add it to the vtable offset
    ; to get the address in the vtable of what we want to dereference
    add     rax, [rcx]

    ; Load the target address of the vtable into rax
    mov     rax, [rax]

    TAILJMP_RAX
RhpVTableOffsetDispatch ENDP

