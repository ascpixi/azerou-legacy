; exceptions.asm - exception handling code
; Arguments are stored in RCX, RDX, etc...

_TEXT SEGMENT

include asmoffsets.inc

save_xmm128_postrsp MACRO Reg, Offset
        movdqa  Offset[rsp], Reg
ENDM

; void RhpThrowEx(object exceptionObject)
;       Called by NAOT. See ExceptionHandling.cs for more information.
;       This needs to be defined as an assembly procedure, since we're operating on raw registers.
;       Any compiled code may modify the registers we want to save to ExInfo.
; Depends on: GetExInfoStackHead, SetExInfoStackHead, RhThrowEx
RhpThrowEx PROC
        ; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/ExceptionHandling.asm#L101
        SIZEOF_XmmSaves equ SIZEOF__PAL_LIMITED_CONTEXT - OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6
        STACKSIZEOF_ExInfo equ ((SIZEOF__ExInfo + 15) AND (NOT 15))

        SIZEOF_OutgoingScratch  equ 20h
        rsp_offsetof_ExInfo     equ SIZEOF_OutgoingScratch
        rsp_offsetof_Context    equ SIZEOF_OutgoingScratch + STACKSIZEOF_ExInfo

        lea   rax, [rsp+8]    ; save the RSP of the throw site
        mov   rdx, [rsp]      ; get return address

        xor   r8, r8		  ; r8 = 0

        sub   rsp, SIZEOF_XmmSaves + 8h    ; reserve stack for the xmm saves (+8h to realign stack)
        push  r8
        push  r15
        push  r14
        push  r13
        push  r12
        push  rbx
        push  r8
        push  rsi
        push  rdi
        push  rbp
        push  rax			; 'faulting' RSP
        push  rdx			; 'faulting' IP

        ; allocate outgoing args area and space for the ExInfo
        sub   rsp, SIZEOF_OutgoingScratch + STACKSIZEOF_ExInfo

        save_xmm128_postrsp     Xmm6 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6
        save_xmm128_postrsp     Xmm7 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm7
        save_xmm128_postrsp     Xmm8 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm8
        save_xmm128_postrsp     Xmm9 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm9
        save_xmm128_postrsp     Xmm10, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm10
        save_xmm128_postrsp     Xmm11, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm11
        save_xmm128_postrsp     Xmm12, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm12
        save_xmm128_postrsp     Xmm13, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm13
        save_xmm128_postrsp     Xmm14, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm14
        save_xmm128_postrsp     Xmm15, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm15

        lea   rbx, [rsp + rsp_offsetof_Context + SIZEOF__PAL_LIMITED_CONTEXT + 8h]    ; rbx <- addr of return address
        
        ; (normally, if preemptive threading would be implemented, there would be an INLINE_THREAD_UNHIJACK macro call)
        mov  rdx, [rbx]															     ; rdx <- return address
        mov  [rsp + rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__IP], rdx   ; set 'faulting' IP after unhijack

        lea  rdx, [rsp + rsp_offsetof_ExInfo]           ; rdx <- ExInfo*

        ; The RDX register now holds the address to the stack-allocated ExInfo structure.

        mov  [rdx + OFFSETOF__ExInfo__m_exception], r8                           ; ExInfo._exception = null (r8 is 0x00)
        mov  byte ptr  [rdx + OFFSETOF__ExInfo__m_passNumber], 1                 ; ExInfo._passNumber = 1   (init to the first pass )
        mov  dword ptr [rdx + OFFSETOF__ExInfo__m_idxCurClause], 0FFFFFFFFh      ; ExInfo._idxCurClause = 0xFFFFFFFF
        mov  byte ptr  [rdx + OFFSETOF__ExInfo__m_kind], 1                       ; ExInfo._kind = ExKind.Throw

        ; This part is where Azerou differs from the normal .NET runtime. Usually, the current thread is fetched,
        ; and its pExInfoStackHead member is read. Normally, this part shouldn't require modification. To change
        ; what address this assembly routine will access, you can modify the GetExInfoStackHead and SetExInfoStackHead
        ; methods from C#. These functions can be found in the ExceptionHandling class.
        
        ; link the ExInfo into the thread's/main ExInfo chain
        call  GetExInfoStackHead                            ; rax = pExInfoStackHead (either Thread.pExInfoStackHead or the main one, in the case if threading isn't present)
        mov  [rdx + OFFSETOF__ExInfo__m_pPrevExInfo], rax   ; pExInfo->m_pPrevExInfo = rax (m_pExInfoStackHead)
        
        mov   r8, rcx             ; Save RCX (which contains the exception object), as RCX is the first method parameter     
        mov   rcx, rdx            ; ExceptionHandling.SetExInfoStackHead::exInfo = pExInfo
        call  SetExInfoStackHead  ; m_pExInfoStackHead = pExInfo
        mov   rcx, r8             ; Now restore what was in RCX
        
        ; set the exception context field on the ExInfo
        lea     r8, [rsp + rsp_offsetof_Context]               ; r8 <- PAL_LIMITED_CONTEXT*
        mov     [rdx + OFFSETOF__ExInfo__m_pExContext], r8     ; ExInfo._pExContext = [rsp + rsp_offsetof_Context]

        ; rcx still contains the exception object
        ; rdx contains the address of the ExInfo
        call    RhThrowEx           ; See Azerou.CoreLib/System/Runtime/ExceptionHandling/ExceptionHandling.cs for a definition

        ; We shouldn't really return from this procedure.
        int 3       ; Debug exception
        ret         ; Should NEVER be reached
RhpThrowEx ENDP

; void RhpRethrow()
;       Called by NAOT. See ExceptionHandling.cs for more information.
;       Similar to RhpThrowEx, except that it passes along the currently active ExInfo.
; Depends on: GetExInfoStackHead, SetExInfoStackHead, RhRethrow
RhpRethrow PROC
        ; https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/ExceptionHandling.asm#L194
        SIZEOF_XmmSaves equ SIZEOF__PAL_LIMITED_CONTEXT - OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6
        STACKSIZEOF_ExInfo equ ((SIZEOF__ExInfo + 15) AND (NOT 15))

        SIZEOF_OutgoingScratch  equ 20h
        rsp_offsetof_ExInfo     equ SIZEOF_OutgoingScratch
        rsp_offsetof_Context    equ SIZEOF_OutgoingScratch + STACKSIZEOF_ExInfo

        lea   rax, [rsp+8]    ; save the RSP of the throw site
        mov   rdx, [rsp]      ; get return address

        xor   r8, r8		  ; r8 = 0

        sub   rsp, SIZEOF_XmmSaves + 8h    ; reserve stack for the xmm saves (+8h to realign stack)
        push  r8
        push  r15
        push  r14
        push  r13
        push  r12
        push  rbx
        push  r8
        push  rsi
        push  rdi
        push  rbp
        push  rax			; 'faulting' RSP
        push  rdx			; 'faulting' IP

        ; allocate outgoing args area and space for the ExInfo
        sub   rsp, SIZEOF_OutgoingScratch + STACKSIZEOF_ExInfo

        save_xmm128_postrsp     Xmm6 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm6
        save_xmm128_postrsp     Xmm7 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm7
        save_xmm128_postrsp     Xmm8 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm8
        save_xmm128_postrsp     Xmm9 , rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm9
        save_xmm128_postrsp     Xmm10, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm10
        save_xmm128_postrsp     Xmm11, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm11
        save_xmm128_postrsp     Xmm12, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm12
        save_xmm128_postrsp     Xmm13, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm13
        save_xmm128_postrsp     Xmm14, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm14
        save_xmm128_postrsp     Xmm15, rsp_offsetof_Context + OFFSETOF__PAL_LIMITED_CONTEXT__Xmm15

        lea  rdx, [rsp + rsp_offsetof_ExInfo]           ; rdx <- ExInfo*

        ; The RDX register now holds the address to the stack-allocated ExInfo structure.

        mov  [rdx + OFFSETOF__ExInfo__m_exception], r8                           ; ExInfo._exception = null (r8 is 0x00)
        mov  byte ptr  [rdx + OFFSETOF__ExInfo__m_passNumber], 1                 ; ExInfo._passNumber = 1   (init to the first pass )
        mov  dword ptr [rdx + OFFSETOF__ExInfo__m_idxCurClause], 0FFFFFFFFh      ; ExInfo._idxCurClause = 0xFFFFFFFF
        mov  byte ptr  [rdx + OFFSETOF__ExInfo__m_kind], 0                       ; ExInfo._kind = ExKind.None (deterministic value)

        ; This part is where Azerou differs from the normal .NET runtime. Usually, the current thread is fetched,
        ; and its pExInfoStackHead member is read. Normally, this part shouldn't require modification. To change
        ; what address this assembly routine will access, you can modify the GetExInfoStackHead and SetExInfoStackHead
        ; methods from C#. These functions can be found in the ExceptionHandling class.
        
        ;; link the ExInfo into the thread's ExInfo chain
        call  GetExInfoStackHead    ; RAX = pExInfoStackHead
        mov   rcx, rax              ; RCX = RAX (pExInfoStackHead)
        
        mov   [rax + OFFSETOF__ExInfo__m_pPrevExInfo], rcx        ; pExInfo->m_pPrevExInfo = m_pExInfoStackHead
        
        mov   rcx, rdx              ; param 1: RDX
        call SetExInfoStackHead     ; m_pExInfoStackHead = pExInfo
        mov   rcx, rax              ; RCX = RAX (previous value, which is pExInfoStackHead)
        
        ; set the exception context field on the ExInfo
        lea     r8, [rsp + rsp_offsetof_Context]                ; r8 <- PAL_LIMITED_CONTEXT*
        mov     [rdx + OFFSETOF__ExInfo__m_pExContext], r8      ; init ExInfo.m_pExContext
        
        ; rcx contains the currently active ExInfo
        ; rdx contains the address of the new ExInfo
        call    RhRethrow
        
        ; We shouldn't really return from this procedure.
        int 3       ; Debug exception
        ret         ; Should NEVER be reached
RhpRethrow ENDP

_TEXT ENDS
END