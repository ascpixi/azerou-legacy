; intmath.asm - optimized integer operations
; Arguments are stored in RCX, RDX, etc...

_TEXT SEGMENT

; The following procedures will be replaced in the future when RyuJIT gets
; to the point that it can optimize these out to its full extent. Only
; in .NET 8 RyuJIT has gained the ability to perform conditional moves.

; ─────────────────────────────── MAX/MIN ────────────────────────────
; short _imax_i16(short a, short b)
_imax_i16 PROC
    mov    eax, edx
    cmp    cx, dx
    cmovge eax, ecx
    ret
_imax_i16 ENDP

; short _imin_i16(short a, short b)
_imin_i16 PROC
    mov     eax, edx
    cmp     cx, dx
    cmovle  eax, ecx
    ret
_imin_i16 ENDP

; ushort _imax_u16(ushort a, ushort b)
_imax_u16 PROC
    mov    eax, edx
    cmp    cx, dx
    cmova  eax, ecx
    ret
_imax_u16 ENDP

; ushort _imin_u16(ushort a, ushort b)
_imin_u16 PROC
    mov     eax, edx
    cmp     cx, dx
    cmovb   eax, ecx
    ret
_imin_u16 ENDP

; int _imax_i32(int a, int b)
_imax_i32 PROC
    mov    eax, edx
    cmp    ecx, edx
    cmovge eax, ecx
    ret
_imax_i32 ENDP

; int _imin_i32(int a, int b)
_imin_i32 PROC
    mov     eax, edx
    cmp     ecx, edx
    cmovle  eax, ecx
    ret
_imin_i32 ENDP

; uint _imax_u32(uint a, uint b)
_imax_u32 PROC
    mov    eax, edx
    cmp    ecx, edx
    cmova  eax, ecx
    ret
_imax_u32 ENDP

; uint _imin_u32(uint a, uint b)
_imin_u32 PROC
    mov     eax, edx
    cmp     ecx, edx
    cmovb   eax, ecx
    ret
_imin_u32 ENDP

; long _imax_i64(long a, long b)
_imax_i64 PROC
    mov     rax, rdx
    cmp     rcx, rdx
    cmovge  rax, rcx
    ret
_imax_i64 ENDP

; long _imin_i64(long a, long b)
_imin_i64 PROC
    mov     rax, rdx
    cmp     rcx, rdx
    cmovle  rax, rcx
    ret
_imin_i64 ENDP

; ulong _imax_u64(ulong a, ulong b)
_imax_u64 PROC
    mov     rax, rdx
    cmp     rcx, rdx
    cmova   rax, rcx
    ret
_imax_u64 ENDP

; ulong _imin_u64(ulong a, ulong b)
_imin_u64 PROC
    mov     rax, rdx
    cmp     rcx, rdx
    cmovb   rax, rcx
    ret
_imin_u64 ENDP

; ─────────────────────────────────────────────────────────────────────────


; ────────────────────────────────── CLAMP ────────────────────────────────
; ushort _iclamp_u16(ushort v, ushort min, ushort max)
_iclamp_u16 PROC
    cmp     cx, r8w
    cmovbe  r8d, ecx
    mov     eax, edx
    cmp     cx, dx
    cmovae  eax, r8d
    ret
_iclamp_u16 ENDP

; short _iclamp_i16(short v, short min, short max)
_iclamp_i16 PROC
    cmp     cx, r8w
    cmovle  r8d, ecx
    mov     eax, edx
    cmp     cx, dx
    cmovge  eax, r8d
    ret
_iclamp_i16 ENDP

; uint _iclamp_u32(uint v, uint min, uint max)
_iclamp_u32 PROC
    mov     eax, r8d
    cmp     ecx, r8d
    cmovbe  eax, ecx
    cmp     ecx, edx
    cmovb   eax, edx
    ret
_iclamp_u32 ENDP

; int _iclamp_i32(int v, int min, int max)
_iclamp_i32 PROC
    mov     eax, r8d
    cmp     ecx, r8d
    cmovle  eax, ecx
    cmp     ecx, edx
    cmovl   eax, edx
    ret
_iclamp_i32 ENDP

; ulong _iclamp_u64(ulong v, ulong min, ulong max)
_iclamp_u64 PROC
    cmp     rcx, r8
    cmovbe  r8d, ecx
    mov     rax, rdx
    cmp     rcx, rdx
    cmovae  eax, r8d
    ret
_iclamp_u64 ENDP

; long _iclamp_i64(long v, long min, long max)
_iclamp_i64 PROC
    cmp     rcx, r8
    cmovle  r8d, ecx
    mov     rax, rdx
    cmp     rcx, rdx
    cmovge  eax, r8d
    ret
_iclamp_i64 ENDP
; ─────────────────────────────────────────────────────────────────────────

_TEXT ENDS
END