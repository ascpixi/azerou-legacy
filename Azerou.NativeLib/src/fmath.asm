; fmath.asm - callable x87 floating point math operations
; Arguments are stored in RCX, RDX, etc...

_TEXT SEGMENT

; void init_fpu()
init_fpu PROC
    mov rax, cr0		 ; EAX <- CR0, so we can write to it
    and ax, 0FFFBh		 ; Disable FPU emulation (CR0.EM) by clearing bit 2. FPU emulation causes an exception whenever an FPU instruction is called, which is useful for software emulation, but we're not doing that.
    or  ax, 0010b		 ; Controls interaction of WAIT/FWAIT instructions with TS flag in CR0 (CR0.MP)
    mov cr0, rax		 ; Apply our changes
    mov rax, cr4		 ; EAX <- CR4, so we can write to it
    or  ax, 11000000000b ; Enable CR4.OSFXSR and CR4.OSXMMEXCPT at the same time
                         ;    OSFXSR - if set, enables Streaming SIMD Extensions (SSE) instructions and fast FPU save & restore
                         ;	  OSXMMEXCPT - if set, enables unmasked SSE exceptions
    mov cr4, rax		 ; Apply our changes
    ret					 ; We're done; SSE is enabled!
init_fpu ENDP

; In MASM, floating-point precision is defined by DWORD/QWORD.
;     DWORD - single precision, 32-bit
;     QWORD - double precision, 64-bit

; void _fabs(float* x)
_fabs PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fabs                ; Computes absolute value of a number, removing the sign
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_fabs ENDP

; void _fabsd(double* x)
_fabsd PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    fabs                ; Computes absolute value of a number, removing the sign
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret                 ; return
_fabsd ENDP

; void _fyl2x(float* x, float* y)
_fyl2x PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fld DWORD PTR [rdx] ; ST1 = *(float*)y
    fyl2x               ; Replace ST(1) with 'ST(1) * log2 ST(0)' and pops the register stack.
    fst DWORD PTR [rdx] ; y = *(float*)ST1
    ret                 ; return
_fyl2x ENDP

; void _fyl2xd(double* x, double* y)
_fyl2xd PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    fld QWORD PTR [rdx] ; ST1 = *(double*)y
    fyl2x               ; Replace ST(1) with 'ST(1) * log2 ST(0)' and pops the register stack.
    fst QWORD PTR [rdx] ; y = *(double*)ST1
    ret                 ; return
_fyl2xd ENDP

; void _fsqrt(float* x)
_fsqrt PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fsqrt               ; Computes square root of ST(0) and stores the result in ST(0).
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_fsqrt ENDP

; double _fsqrtd(double x)
_fsqrtd PROC
    sqrtsd  xmm0, xmm0
    ret
_fsqrtd ENDP

; void _fcos(float* x)
_fcos PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fcos                ; Replace ST(0) with its approximate cosine.
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_fcos ENDP

; void _fcosd(double* x)
_fcosd PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    fcos                ; Replace ST(0) with its approximate cosine.
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret                 ; return
_fcosd ENDP

; void _fsin(float* x)
_fsin PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fsin                ; Replace ST(0) with the approximate of its sine.
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_fsin ENDP

; void _fsind(double* x)
_fsind PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    fsin                ; Replace ST(0) with the approximate of its sine.
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret                 ; return
_fsind ENDP

; void _fptan(float* x)
_fptan PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    fptan               ; Computes the approximate tangent of the source operand in register ST(0), stores the result in ST(0), and pushes a 1.0 onto the FPU register stack.
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_fptan ENDP

; void _fptand(double* x)
_fptand PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    fptan               ; Computes the approximate tangent of the source operand in register ST(0), stores the result in ST(0), and pushes a 1.0 onto the FPU register stack.
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret                 ; return
_fptand ENDP

; void _frndint(float* x)
_frndint PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    frndint             ; Round ST(0) to an integer.
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret                 ; return
_frndint ENDP

; void _frndintd(double* x)
_frndintd PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    frndint             ; Round ST(0) to an integer.
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret                 ; return
_frndintd ENDP

; void _f2xm1(float* x)
_f2xm1 PROC
    fld DWORD PTR [rcx] ; ST0 = *(float*)x
    f2xm1				; Replace ST(0) with ((2 ^ ST(0)) – 1).
    fst DWORD PTR [rcx] ; *(float*)x = ST0
    ret					; return
_f2xm1 ENDP

; void _f2xm1d(double* x)
_f2xm1d PROC
    fld QWORD PTR [rcx] ; ST0 = *(double*)x
    f2xm1				; Replace ST(0) with ((2 ^ ST(0)) – 1).
    fst QWORD PTR [rcx] ; *(double*)x = ST0
    ret					; return
_f2xm1d ENDP

; double _fclampd(double d, double min, double max)
_fclampd PROC
    maxsd xmm0, xmm1
    minsd xmm0, xmm2
    ret
_fclampd ENDP

; float _fclamp(float d, float min, float max)
_fclamp PROC
    maxss xmm0, xmm1
    minss xmm0, xmm2
    ret
_fclamp ENDP

; double _fmind(double a, double b)
_fmind PROC
    minsd xmm0, xmm1
    ret
_fmind ENDP

; float _fmin(float a, float b)
_fmin PROC
    minss xmm0, xmm1
    ret
_fmin ENDP

; double _fmaxd(double a, double b)
_fmaxd PROC
    maxsd xmm0, xmm1
    ret
_fmaxd ENDP

; float _fmax(float a, float b)
_fmax PROC
    maxss xmm0, xmm1
    ret
_fmax ENDP

_TEXT ENDS
END