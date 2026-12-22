bits 32

; multiboot header: lets the bootloader recognize the kernel
section .multiboot
align 4
    dd 0x1BADB002           ; magic
    dd 0                    ; flags
    dd -0x1BADB002          ; checksum: all three add up to 0

section .bss
align 16
stack_bottom:
    resb 16384              ; 16 KiB
stack_top:

section .text
global _start
extern kernel_main
_start:
    mov esp, stack_top          ; set up the stack
    mov word [0xB8000], 0x2F4F  ; 'O', white on green
    mov word [0xB8002], 0x2F4B  ; 'K', white on green
    mov word [0xB8004], 0x4F21  ; '!', white on red
    call kernel_main            ; jump into C

.hang:
    cli
    hlt
    jmp .hang

section .note.GNU-stack noalloc noexec nowrite progbits