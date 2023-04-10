; cid.asm - Cached Interface Dispatch Assembly stubs
; Arguments are stored in RCX, RDX, etc...

include coreclr_macros.inc

; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/AsmOffsets.h#L63
OFFSETOF__InterfaceDispatchCell__m_pCache       equ 8h

OFFSETOF__InterfaceDispatchCache__m_rgEntries   equ 20h

; Stub dispatch routine for dispatch to a vtable slot
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/StubDispatch.asm#L74
LEAF_ENTRY RhpVTableOffsetDispatch, _TEXT
	; r10 currently contains the indirection cell address.
    ; load rax to point to the vtable offset (which is stored in the m_pCache field).
    mov     rax, [r10 + OFFSETOF__InterfaceDispatchCell__m_pCache]

    ; Load the MethodTable from the object instance in rcx, and add it to the vtable offset
    ; to get the address in the vtable of what we want to dereference
    add     rax, [rcx]

    ; Load the target address of the vtable into rax
    mov     rax, [rax]

    TAILJMP_RAX
LEAF_END RhpVTableOffsetDispatch, _TEXT

; Macro that generates code to check a single cache entry.
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/StubDispatch.asm#L14
CHECK_CACHE_ENTRY macro entry
    NextLabel textequ @CatStr( Attempt, %entry+1 )
    cmp     rax, [r11 + OFFSETOF__InterfaceDispatchCache__m_rgEntries + (entry * 16)]
    jne     NextLabel
    jmp     qword ptr [r11 + OFFSETOF__InterfaceDispatchCache__m_rgEntries + (entry * 16) + 8]
    NextLabel:
endm

; Macro that generates a stub consuming a cache with the given number of entries.
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/StubDispatch.asm#L24
DEFINE_INTERFACE_DISPATCH_STUB macro entries
    StubName textequ @CatStr( RhpInterfaceDispatch, entries )
    StubAVLocation textequ @CatStr( RhpInterfaceDispatchAVLocation, entries )

    LEAF_ENTRY StubName, _TEXT
        ; r10 currently contains the indirection cell address.
        ; load r11 to point to the cache block.
        mov     r11, [r10 + OFFSETOF__InterfaceDispatchCell__m_pCache]

        ; Load the MethodTable from the object instance in rcx.
        ALTERNATE_ENTRY StubAVLocation
        mov     rax, [rcx]

        CurrentEntry = 0
        while CurrentEntry lt entries
            CHECK_CACHE_ENTRY %CurrentEntry
            CurrentEntry = CurrentEntry + 1
        endm

        ; r10 still contains the indirection cell address.
        jmp RhpInterfaceDispatchSlow
    LEAF_END StubName, _TEXT
endm ; DEFINE_INTERFACE_DISPATCH_STUB

DEFINE_INTERFACE_DISPATCH_STUB 1
DEFINE_INTERFACE_DISPATCH_STUB 2
DEFINE_INTERFACE_DISPATCH_STUB 4
DEFINE_INTERFACE_DISPATCH_STUB 8
DEFINE_INTERFACE_DISPATCH_STUB 16
DEFINE_INTERFACE_DISPATCH_STUB 32
DEFINE_INTERFACE_DISPATCH_STUB 64

; Defined in CachedInterfaceDispatch.cs
EXTERN RhpCidResolve : PROC

; Defined in universal_transition.asm
EXTERN RhpUniversalTransition_DebugStepTailCall : PROC

; Cache miss case, call the runtime to resolve the target and update the cache.
; Use universal transition helper to allow an exception to flow out of resolution
; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/StubDispatch.asm#L105
LEAF_ENTRY RhpInterfaceDispatchSlow, _TEXT
    ; r10 contains indirection cell address, move to r11 where it will be passed by
    ; the universal transition thunk as an argument to RhpCidResolve
    mov r11, r10
    lea r10, RhpCidResolve
    jmp RhpUniversalTransition_DebugStepTailCall
LEAF_END RhpInterfaceDispatchSlow, _TEXT

END