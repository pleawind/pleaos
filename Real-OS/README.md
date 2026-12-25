# PleaOS — Real OS

PleaOS as a real operating system: the Linux kernel at the bottom, PleaOS's own programs on top. The goal is a system that starts on a real computer and has its own desktop.

> **Just started.** For now it runs in QEMU, runs the programs in `/bin` by name: `ls`, `cat` and `echo` so far. The shell's own commands are `help`, `cd`, `exit`, `shutdown` and `restart`.

It is also a learning project, built in small steps. The kernel is not ours: Linux takes care of the memory, the processes and the hardware. What runs on it is written here, starting with the very first program.

## Requirements

- Ubuntu or Linux Mint, 64-bit
- `gcc`, `make`, `cpio` and QEMU:

```bash
sudo apt install build-essential cpio qemu-system-x86
```

## Getting started

Copy the system's own Linux kernel into `kernel/`. This is needed only once:

```bash
cd Real-OS
mkdir -p kernel
sudo install -m 644 /boot/vmlinuz-$(uname -r) kernel/vmlinuz
```

Then build and start PleaOS:

```bash
make run
```

After a few seconds it answers in the terminal:

```text
Hello from PleaOS! My PID is 1
Linux version 7.0.0-56-generic ...
MemTotal:         464724 kB
Shell started. My PID is 74
PleaOS /> cd /proc
PleaOS /proc>
```

`shutdown` turns PleaOS off and closes QEMU. If it does not answer, press `Ctrl+A`, then `X`.

| Command | What it does |
| --- | --- |
| `make run` | Builds what has changed and starts PleaOS in QEMU |
| `make clean` | Deletes `build/`; the kernel stays |

## How it starts

1. QEMU loads the Linux kernel and a small package, `initramfs.gz`.
2. The kernel sets up the hardware and unpacks the package into memory. It becomes the root folder, `/`.
3. The kernel starts `/init` as process 1. This is PleaOS's first program, and it never ends.
4. `init` starts the shell, `/bin/shell`, and starts it again whenever it ends.

## Project structure

```text
Real-OS/
├── src/
│   ├── init.c         # The first program: mounts /proc, /sys and /dev, starts the shell
│   ├── shell.c        # The shell: reads commands and runs them
│   ├── echo.c         # Prints its parameters
│   ├── cat.c          # Prints a file
│   └── ls.c           # Lists a folder
├── Makefile
├── roadmap.md         # What is done and what comes next (in Turkish)
├── PLEAOS.md          # Working notes (in Turkish)
├── build/             # Made by make, not in the repository
│   ├── rootfs/        # Becomes / inside PleaOS
│   └── initramfs.gz   # rootfs, packed
└── kernel/
    └── vmlinuz        # The Linux kernel, not in the repository
```

## Roadmap

- [x] **1. The Linux kernel and our own `init`**
- [ ] **2. A simple shell** (in progress): running programs, `ls`, `cat`, `>` and `|`
- [ ] **3. Our own kernel build:** Linux compiled with our settings, and a small kernel module
- [ ] **4. A real computer:** a disk image that starts from a USB stick and keeps its files
- [ ] **5. A desktop:** mouse, windows, taskbar and start menu

The small steps are in [`roadmap.md`](roadmap.md).
