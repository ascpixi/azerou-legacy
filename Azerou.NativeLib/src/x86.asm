; x86.asm - Assembly procedures intrinsic to x86
; Arguments are stored in RCX, RDX, etc...

EFLAGS_SUPPORTS_CPUID equ 21	; EFLAGS bit 21: Processor supports CPUID

_TEXT SEGMENT

; bool x86_supports_cpuid()
x86_supports_cpuid PROC
	pushfq						; Push RFLAGS
	xor rax, rax				; Clear RAX
	mov rax, qword ptr [rsp]	; EAX <- pushed EFLAGS (read a dword from the stakK
	add rsp, 8					; Reverse the pushfd, as we saved the value to the EAX register
	
	shr rax, EFLAGS_SUPPORTS_CPUID
	and rax, 1
	ret					; RAX holds the return value
x86_supports_cpuid ENDP

; void x86_cpuid(uint eaxQ, uint ecxQ, CPUIDInfo* info)
;    struct CPUIDInfo {
;		public uint EAX;
;		public uint EBX;
;		public uint ECX;
;		public uint EDX;
;    }
x86_cpuid PROC
	; eaxQ = eax, ecxQ = ecx, info = r8
	push rbx				; Non-volatile register; we need to save it
	mov eax, ecx			; eax = eaxQ
	mov ecx, edx			; ecx = ecxQ
	cpuid
	
	; Transfer registers to the CPUIDInfo struct, pointed by the R8 register
	mov [r8],	   dword ptr eax
	mov [r8 + 4],  dword ptr ebx
	mov [r8 + 8],  dword ptr ecx
	mov [r8 + 12], dword ptr edx

	pop rbx					; Restore the non-volatile register
	ret
x86_cpuid ENDP


_TEXT ENDS
END