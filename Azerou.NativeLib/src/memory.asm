; memory.asm - x86 memory-related operations
; Arguments are stored in RCX, RDX, R8, R9 etc...

_TEXT SEGMENT

; void memcpy(void* src, void* dst, ulong size)
memcpy PROC
	cld				; Clear direction flag. With DF = 0, movsb goes up in address.
	push rsi		; RSI and RDI are non-volatile per the x64 ABI, save them so we 
	push rdi		; can restore them later.

	mov rsi, rcx	; movsb.src = src
	mov rdi, rdx	; movsb.dst = dst
	mov rcx, r8		; movsb.cnt = size

	rep movsb		; Start moving bytes from RSI to RDI, decrementing RCX until it's == 0.

	pop rdi			; Restore the non-volatile registers we modified.
	pop rsi
	
	ret             ; return
memcpy ENDP

; void memset(void* dst, byte c, ulong size)
memset PROC
	cld			; Clear direction flag. With DF = 0, stosb goes up in address.
	push rdi	; RDI is non-volatile; save it for later.

	mov rdi, rcx	; stosb.dst = dst
	mov rax, rdx	; stosb.byte = c
	mov rcx, r8		; stosb.size = size

	rep stosb		; Set (RCX) bytes in (RDI) to (RAX).

	pop rdi		; Restore RDI, as it's non-volatile.
	ret			; return
memset ENDP

; void memzero(void* dst, ulong size)
memzero PROC
	cld			; Clear direction flag. With DF = 0, stosb goes up in address.
	push rdi	; RDI is non-volatile; save it for later.

	mov rdi, rcx	; stosb.dst = dst
	xor rax, rax	; stosb.byte = 0
	mov rcx, rdx	; stosb.size = size

	rep stosb		; Set (RCX) bytes in (RDI) to (RAX [= 0]).

	pop rdi		; Restore RDI, as it's non-volatile.
	ret			; return
memzero ENDP

; bool memcmp(void* ptr1, void* ptr2, nuint num)
memcmp PROC
	cld			; Clear direction flag. With DF = 0, stosb goes up in address.
	push rsi		; RSI and RDI are non-volatile per the x64 ABI, save them so we 
	push rdi		; can restore them later.

	mov rsi, rcx	; cmpb.src = ptr1
	mov rdi, rdx	; cmpb.dst = ptr2
	mov rcx, r8  	; cmpb.size = num

	repe cmpsb		; Compare (RCX) bytes between (RSI) and (RDI).
	jnz .no_match
	mov rax, 1
	pop rdi
	pop rsi
	ret			; return

	.no_match:
		xor rax, rax
		pop rdi
		pop rsi
		ret			; return
memzero ENDP

_TEXT ENDS
END