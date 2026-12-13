# PleaOS (formerly FireballOS)

PleaOS is a desktop operating system made to run inside games: the player sits at an in-game computer, and PleaOS is what's on its screen. The look is inspired by Windows XP: a login screen, desktop icons, draggable windows, a taskbar, a start menu, and a system tray with balloon notifications.

The project was called **FireballOS** until November 2026.

> **Work in progress.** PleaOS is under active development, and more will be added in later stages.

## Simulations

Each folder in this repository is a separate implementation of PleaOS.

| Folder | Engine | Status |
| --- | --- | --- |
| [`Unity-Simulation/`](Unity-Simulation/README.md) | Unity 6 (C#) | In development |
| [`Web-Simulation/`](Web-Simulation/README.md) | Angular | Suspended Temporarily |

To try it, follow the steps in [`Unity-Simulation/README.md`](Unity-Simulation/README.md).

## What's in it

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
