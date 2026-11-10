# PleaOS — Unity Simulation

The Unity version of PleaOS: a Windows XP–style desktop that runs on an in-game computer screen. This folder is a complete Unity project; open it directly in Unity Hub.

> **Work in progress.** Features and structure may still change.

## Requirements

- **Unity 6000.5.3f1** (other versions may upgrade or break the project)
- Packages, installed automatically from `Packages/manifest.json`: Universal Render Pipeline, uGUI, TextMeshPro, Input System

## Getting started

1. Install Unity 6000.5.3f1 through Unity Hub.
2. In Unity Hub, choose **Add project from disk** and pick this `Unity-Simulation` folder.
3. Open `Assets/PleaOS/SampleScene.unity` and press Play.

The first import downloads the packages and builds the `Library` folder, so it takes a few minutes.

## Features

### Login screen
- Shown whenever the OS starts or the player logs off
- `Enter` logs in, `Esc` leaves the computer screen
- Leaving the screen raises an `onExitScreen` Unity event that the host game can listen to

### Window system
- Open, close, minimize, and maximize/restore windows
- Drag windows by the title bar (disabled while maximized); resize from the corner within size limits
- Clicking a window brings it to the front; windows can be set to open maximized

### Taskbar and start menu
- One button per open window, with Windows-style click behavior: restore, bring to front, or minimize
- Start menu with apps, lock and log off; menus rise and fade in like XP's
- Desktop icons open apps on double-click

### System tray
- **Sound menu:** volume slider and mute, saved between sessions
- **Network:** signal bars (0–3) with a network menu and "Connection Lost" / "Weak Signal" balloons
- **Notifications:** balloons over the tray and an unread count on the bell
- **Timer:** counts up in the tray's time slot

### System sounds
- `SystemSoundManager` plays click, error, warning and notification sounds at the system volume

## Built-in apps

| App | Details |
| --- | --- |
| Minesweeper | 9×9 grid with 10 mines, safe first click, flags, mine counter, timer, win/lose states. Empty areas open with a BFS flood fill. |
| Paint | Pixel canvas with a round brush, eraser and brush sizes; fast strokes are joined with Bresenham's line algorithm. |
| Notepad | Plain text editing. |
| Terminal | Throws a fake DOS-style crash screen that gets angrier the more keys you press. |
| This PC | Planned. |

## Project structure

```text
Unity-Simulation/
├── Assets/
│   ├── PleaOS/
│   │   ├── Art/               # Wallpapers and icons (sources in Art/SOURCES.md)
│   │   ├── Sounds/            # System sounds (CC0)
│   │   ├── Prefabs/           # Taskbar item, Minesweeper cell
│   │   ├── Resources/         # Prefabs loaded at runtime
│   │   ├── SampleScene.unity  # The full desktop
│   │   ├── Editor/            # Tools > PleaOS > Test
│   │   └── Scripts/
│   │       ├── Core/          # Window, taskbar, desktop icons, menus, tray, notifications, sound
│   │       └── Apps/          # Minesweeper, Paint, Terminal
│   ├── Settings/              # URP render settings
│   └── TextMesh Pro/          # TextMeshPro fonts and shaders
├── Packages/
└── ProjectSettings/
```

All code is in the `PleaOS` namespace and the `PleaOS` assembly (`PleaOS.Editor` for editor tools).

## Connecting a host game

PleaOS doesn't depend on any game code. A game that shows it on a screen talks to it through a few entry points:

| What | How |
| --- | --- |
| Player leaves the screen | Hook a method to **On Exit Screen** on `LoginScreenController` in the Inspector |
| Set the network signal | `Signal.Set(bars, online)`, 0–3 bars; without a call it stays full and online |
| Show a notification | `Notifications.Post(new Notification(title, message))` |
| Start the tray timer | `TrayTimer.StartTimer(seconds)`; `TrayTimer.Finished` fires when it ends |

## Adding an app

1. Build the app's window in `SampleScene` as a UI object under `Screen/Area_Windows` and give it a `Window` component. The taskbar picks it up on its own.
2. Add a desktop icon (`DesktopIcon`) and/or a start menu entry that opens the window.
3. Put its scripts in `Scripts/Apps/<AppName>/`.
4. If it uses new art or sounds, add a row to `Art/SOURCES.md`.

## Testing

`Tools > PleaOS > Test` (play mode only) posts test notifications, switches the signal between 0–3 bars, and starts or stops the timer.

## Credits

Icons come from Fluent Emoji, Fluent UI System Icons (Microsoft, MIT) and Tabler Icons (Paweł Kuna, MIT); the wallpaper from Poly Haven (CC0); sounds from OpenGameArt (qubodup and Kenney, CC0). The full list, with the MIT copyright lines, is in [`Assets/PleaOS/Art/SOURCES.md`](Assets/PleaOS/Art/SOURCES.md).
