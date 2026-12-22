; The boot sector: the first 512 bytes of the disk. The BIOS loads it to 0x7C00 and starts it in
; 16-bit mode. For now it only prints one letter.

bits 16
org 0x7C00                  ; the BIOS puts us at this address

start:
    mov ax, 0
    mov ds, ax              ; data segment = 0
    mov si, message         ; si = address of the first letter

.next:
    mov al, [si]            ; al = current letter
    cmp al, 0               ; end of the text?
    je .hang                ; yes: stop
    mov ah, 0x0E            ; no: print it
    int 0x10
    inc si                  ; go to the next letter
    jmp .next

.hang:
    cli
    hlt
    jmp .hang

message: db "PleaOS bootloader", 0

times 510 - ($ - $$) db 0   ; fill up to byte 510 with zeros
dw 0xAA55                   ; boot signature