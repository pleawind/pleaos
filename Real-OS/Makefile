build/rootfs/init: src/init.c
	mkdir -p build/rootfs
	gcc -static -Wall src/init.c -o build/rootfs/init

build/rootfs/bin/shell: src/shell.c
	mkdir -p build/rootfs/bin
	gcc -static -Wall src/shell.c -o build/rootfs/bin/shell

build/rootfs/bin/echo: src/echo.c
	mkdir -p build/rootfs/bin
	gcc -static -Wall src/echo.c -o build/rootfs/bin/echo

build/rootfs/bin/cat: src/cat.c
	mkdir -p build/rootfs/bin
	gcc -static -Wall src/cat.c -o build/rootfs/bin/cat

build/rootfs/bin/ls: src/ls.c
	mkdir -p build/rootfs/bin
	gcc -static -Wall src/ls.c -o build/rootfs/bin/ls

build/initramfs.gz: build/rootfs/init build/rootfs/bin/shell build/rootfs/bin/echo build/rootfs/bin/cat build/rootfs/bin/ls
	cd build/rootfs && find . | cpio -o -H newc | gzip > ../initramfs.gz

run: build/initramfs.gz
	qemu-system-x86_64 -m 512 -kernel kernel/vmlinuz -initrd build/initramfs.gz -append "console=ttyS0 quiet" -nographic

clean:
	rm -rf build

.PHONY: run clean
