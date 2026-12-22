# PleaOS (formerly FireballOS)

PleaOS is a desktop operating system made to run inside games: the player sits at an in-game computer, and PleaOS is what's on its screen. The look is inspired by Windows XP: a login screen, desktop icons, draggable windows, a taskbar, a start menu, and a system tray with balloon notifications.

The project was called **FireballOS** until November 2026.

> **Work in progress.** PleaOS is under active development, and more will be added in later stages.

## Folders

Each folder in this repository is a separate implementation of PleaOS.

| Folder | Engine | Status |
| --- | --- | --- |
| [`Unity-Simulation/`](Unity-Simulation/README.md) | Unity 6 (C#) | In development |
| [`Web-Simulation/`](Web-Simulation/README.md) | Angular | Suspended Temporarily |
| [`Real-OS/`](Real-OS/progress.md) | None: C and Assembly, runs without another OS | In development, early stage |

## Real OS

`Real-OS/` is PleaOS as a real operating system: it runs directly on the computer (bare metal, 32-bit x86), without Windows or Linux underneath. It is a learning project written from scratch in C and Assembly, and it is at an early stage. For now it runs in QEMU:

- **Bootloader:** its own; the BIOS starts it from the disk, it loads the kernel, switches the CPU to 32-bit mode and hands over
- **Start:** the kernel sets up its own stack and moves from Assembly to C
- **Screen:** colored text and numbers, centered titles, long lines that wrap, and scrolling when the screen is full
- **Serial port:** messages that show up in the terminal that started QEMU
- **Debugging:** `make debug` starts the kernel paused, ready for GDB

Interrupts come next. What is done and what is planned is in [`progress.md`](Real-OS/progress.md) (English and Turkish); how it works inside is in [`PLEAOS.md`](Real-OS/PLEAOS.md) (Turkish).

Running it needs `nasm`, `gcc`, `ld` (binutils), `make` and QEMU:

```bash
cd Real-OS/boot
make run
```

## Web Simulation

[`Web-Simulation/`](Web-Simulation/README.md) is PleaOS in the browser, built with Angular 22 (standalone components and signals). It is a single page that shows the PleaOS desktop:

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
