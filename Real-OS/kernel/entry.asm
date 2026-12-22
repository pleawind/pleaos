; The kernel's entry point. The bootloader finds the kernel by the Multiboot header and jumps to
; _start in 32-bit mode. It sets up a 16 KiB stack, which C needs, and calls kernel_main. If that
; ever returns, the CPU is stopped for good.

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
extern bss_start
extern bss_end
_start:
    cld
    mov edi, bss_start          ; fill .bss with zeros
    mov ecx, bss_end
    sub ecx, edi                ; how many bytes
    mov al, 0
    rep stosb

    mov esp, stack_top          ; set up the stack
    call kernel_main            ; jump into C

.hang:
    cli
    hlt
    jmp .hang

section .note.GNU-stack noalloc noexec nowrite progbits