CFLAGS = -g -m32 -ffreestanding -fno-pie -fno-stack-protector -Wall -Wextra

kernel.elf: entry.o kernel.o linker.ld
	ld -m elf_i386 -T linker.ld entry.o kernel.o -o kernel.elf

entry.o: entry.asm
	nasm -f elf32 entry.asm -o entry.o

kernel.o: kernel.c
	gcc $(CFLAGS) -c kernel.c -o kernel.o

run: kernel.elf
	qemu-system-i386 -kernel kernel.elf -serial stdio

debug: kernel.elf
	qemu-system-i386 -kernel kernel.elf -serial stdio -s -S

clean:
	rm -f *.o kernel.elf

.PHONY: run clean