# PleaOS (formerly FireballOS)

PleaOS began as a desktop operating system made to run inside games: the player sits at an in-game computer, and PleaOS is what's on its screen. It also runs in the browser, and a real operating system of the same name is now being built on the Linux kernel.

The look of the simulations is inspired by Windows XP: a login screen, desktop icons, draggable windows, a taskbar, a start menu, and a system tray with balloon notifications.

The project was called **FireballOS** until November 2026.

> **Work in progress.** PleaOS is under active development, and more will be added in later stages.

## Folders

Each folder in this repository is a separate implementation of PleaOS.

| Folder | Built with | Status |
| --- | --- | --- |
| [`Unity-Simulation/`](Unity-Simulation/README.md) | Unity 6 (C#) | In development |
| [`Web-Simulation/`](Web-Simulation/README.md) | Angular 22 | Temporarily suspended, [online](https://pleaos.vercel.app) |
| [`Real-OS/`](Real-OS/) | C, on the Linux kernel | Just started |

## Real OS

[`Real-OS/`](Real-OS/) is PleaOS as a real operating system, built on the Linux kernel so that it can run on real hardware. It is also a learning project, built in small steps.

It is at the very beginning: the Linux kernel starts in QEMU and runs PleaOS's own first program (`init`, written in C), which prints a greeting. A shell comes next, then a kernel built with our own settings, starting from a USB stick on a real computer, and in the end a desktop. The full list is in [`Real-OS/roadmap.md`](Real-OS/roadmap.md) (in Turkish).

To try it on Ubuntu or Linux Mint, with `gcc`, `cpio` and `qemu-system-x86` installed:

```bash
cd Real-OS
sudo install -m 644 /boot/vmlinuz-$(uname -r) vmlinuz    # copy of the system's own kernel
gcc -static -Wall init.c -o init
echo init | cpio -o -H newc | gzip > initramfs.gz
qemu-system-x86_64 -m 512 -kernel vmlinuz -initrd initramfs.gz -append "console=ttyS0 quiet" -nographic
```

To leave QEMU, press `Ctrl+A`, then `X`.

### The earlier kernel

Before moving to Linux, Real OS was a small kernel written from scratch in C and Assembly (32-bit x86), to learn how an operating system starts: its own bootloader, the switch to 32-bit mode, text output with scrolling, serial messages and debugging with GDB. It runs in QEMU and is kept under the Git tag `real-os-from-scratch`:

```bash
git switch --detach real-os-from-scratch
cd Real-OS/boot
make run
```

## Web Simulation

[`Web-Simulation/`](Web-Simulation/README.md) is PleaOS in the browser, online at [pleaos.vercel.app](https://pleaos.vercel.app). It is built with Angular 22 (standalone components and signals). It is a single page that shows the PleaOS desktop:

- **Desktop** with the PleaOS wallpaper and the This PC, Browser and Images icons
- **A browser window** showing [ataernn.com](https://ataernn.com), which can be browsed inside it (Back, Forward and Home work). Type a web address or a search in the address bar to go elsewhere; sites that refuse to be shown in a frame, such as YouTube and GitHub, can be opened in a new tab with the button beside Go. Drag it by the title bar; maximize it with the button or a double click. It cannot be minimized or closed
- **A notice in the top-right corner, behind the window:** a blinking "under construction", the PleaOS name, the version (v0.0.1 Alpha) and a note that it is still in development
- **Taskbar** in the same XP style as the Unity version, with the Start button and the open window
- **System tray** with the PleaGuard shield, Wi-Fi, sound, notifications and a live clock

It uses the Unity version's art (wallpaper, icons, taskbar, tray and title bar buttons) and its sizes: everything is measured in the Unity scene's 1920 x 1080 units, so the page scales with the window like the Unity screen does.

Each part has its own folder under `src/app/` (desktop icons, notice, window, Browser app, taskbar, tray), and `app.ts` only puts them together; images are in `public/os/`. Work on it is paused while the Unity version comes first; for now it has only the Browser app.

Running it needs Node.js 22.22.3+, 24.15+ or 26+:

```bash
cd Web-Simulation/frontend
npm install
npm start        # dev server at http://localhost:4200
npm run build    # production build in dist/frontend/browser
```

It deploys to Vercel from `Web-Simulation/frontend` (`vercel.json` points Vercel at the Angular build output).

## Unity Simulation

[`Unity-Simulation/`](Unity-Simulation/README.md) is the full version, made with Unity 6. Setup steps and details are in its README. It has:

- **Login screen** with log in and lock
- **Window system:** open, close, minimize, maximize, drag, resize and snap
- **Taskbar and start menu** that work like Windows
- **System tray:** sound, network signal, notifications, the PleaGuard antivirus and a clock
- **Power cuts:** a black, silent screen, then a restart screen and the lock screen
- **English and Turkish**, switchable at runtime
- **Its own cursor**, drawn inside the OS
- **Built-in apps:** Minesweeper, Paint, Notepad, Terminal, PleaGuard, About PleaOS and a Tutorial; This PC is planned

## Credits

Most icons are drawn for PleaOS; the rest come from Fluent Emoji, Fluent UI System Icons (Microsoft, MIT), Tabler Icons (Paweł Kuna, MIT) and the Tango Icon Library (public domain); the wallpaper from the WordPress Photo Directory (CC0); sounds from OpenGameArt (qubodup and Kenney, CC0). The full list is in [`Unity-Simulation/Assets/PleaOS/Art/SOURCES.md`](Unity-Simulation/Assets/PleaOS/Art/SOURCES.md).
