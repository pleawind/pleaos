pleaos.img: boot.bin kernel.bin
	cat boot.bin kernel.bin > pleaos.img
	truncate -s 1M pleaos.img

boot.bin: boot.asm
	nasm -f bin boot.asm -o boot.bin

kernel.bin: kernel
	objcopy -O binary ../kernel/kernel.elf kernel.bin

kernel:
	make -C ../kernel

run: pleaos.img
	qemu-system-i386 -drive format=raw,file=pleaos.img -serial stdio

clean:
	rm -f boot.bin kernel.bin pleaos.img

.PHONY: kernel run clean