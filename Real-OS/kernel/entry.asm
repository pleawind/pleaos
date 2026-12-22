bits 32

; multiboot header: lets the bootloader recognize the kernel
section .multiboot
align 4
    dd 0x1BADB002           ; magic
    dd 0                    ; flags
    dd -0x1BADB002          ; checksum: all three add up to 0

section .text
global _start
_start: 
    mov word [0xB8000], 0x2F4F  ; 'O', white on green
    mov word [0xB8002], 0x2F4B  ; 'K', white on green

.hang:
    cli
    hlt
    jmp .hang

section .note.GNU-stack noalloc noexec nowrite progbits