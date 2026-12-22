; The boot sector: the first 512 bytes of the disk. The BIOS loads it to 0x7C00 and starts it in
; 16-bit mode. It loads the kernel from the sectors after it, switches the CPU to 32-bit mode,
; copies the kernel to 1 MiB and jumps to it.

bits 16
KERNEL_SECTORS equ 32       ; 16 KiB
KERNEL_TEMP    equ 0x8000   ; the BIOS loads it here first
KERNEL_ADDRESS equ 0x100000 ; 1 MiB, as in linker.ld
KERNEL_ENTRY   equ 0x100010 ; _start, after the Multiboot header

org 0x7C00                  ; the BIOS puts us at this address

start:
    mov ax, 0
    mov ds, ax              ; all segments = 0
    mov es, ax
    mov ss, ax
    mov sp, 0x7C00          ; stack grows down from here

    mov si, message
    call print

    mov ah, 0x02            ; BIOS: read sectors
    mov al, KERNEL_SECTORS  ; how many
    mov ch, 0               ; cylinder 0
    mov dh, 0               ; head 0
    mov cl, 2               ; start at sector 2
    mov bx, KERNEL_TEMP     ; where to put it in memory
    int 0x13                ; call the BIOS
    jc disk_error           ; it failed

    in al, 0x92             ; turn on the A20 line, needed above 1 MiB
    or al, 2
    out 0x92, al

    cli                     ; no interrupts from here on
    lgdt [gdt_descriptor]   ; tell the CPU where the table is
    mov eax, cr0
    or eax, 1               ; bit 0 = protected mode
    mov cr0, eax
    jmp 0x08:protected_mode ; continue in 32-bit code

disk_error:
    mov si, error_message
    call print

hang:
    cli
    hlt
    jmp hang

; Prints the text at si, up to the 0 at its end.
print:
    mov al, [si]            ; al = current letter
    cmp al, 0               ; end of the text?
    je .done                ; yes: go back
    mov ah, 0x0E            ; no: print it
    mov bh, 0               ; screen page 0
    int 0x10
    inc si                  ; go to the next letter
    jmp print
.done:
    ret

bits 32
protected_mode:
    mov ax, 0x10            ; the data segment in the table
    mov ds, ax
    mov es, ax
    mov ss, ax
    mov esp, 0x7C00

    cld                     ; copy forwards
    mov esi, KERNEL_TEMP    ; from
    mov edi, KERNEL_ADDRESS ; to
    mov ecx, KERNEL_SECTORS * 512
    rep movsb               ; copy ecx bytes

    jmp KERNEL_ENTRY        ; start the kernel

; Global Descriptor Table: all memory for code, all memory for data
gdt:
    dq 0                    ; 0x00: must be empty
    dq 0x00CF9A000000FFFF   ; 0x08: code, 0 - 4 GiB, 32-bit
    dq 0x00CF92000000FFFF   ; 0x10: data, 0 - 4 GiB, 32-bit
gdt_end:

gdt_descriptor:
    dw gdt_end - gdt - 1    ; size - 1
    dd gdt                  ; address

message:       db "PleaOS bootloader", 13, 10, 0
error_message: db "Disk error!", 0

times 510 - ($ - $$) db 0   ; fill up to byte 510 with zeros
dw 0xAA55                   ; boot signature