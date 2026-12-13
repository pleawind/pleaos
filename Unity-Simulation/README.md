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
- Shown whenever the OS starts or the computer is locked; the lock slides in and out from the right
- `Enter` logs in, `Esc` leaves the computer screen
- Leaving the screen raises an `onExitScreen` Unity event that the host can listen to

### Window system
- Open, close, minimize, and maximize/restore windows
- Drag windows by the title bar, resize from the corner, snap to the left or right half or to the full screen
- Resizing stops at the taskbar and the screen's edge; a double click on the title bar maximizes or restores
- Clicking a window brings it to the front; windows can be set to open maximized

### Taskbar and start menu
- One button per open window, with Windows-style click behavior: restore, bring to front, or minimize
- Start menu with apps and lock; the PleaOS logo on the Start button spins while the menu is open
- Desktop icons open apps on double-click

### System tray
- **Sound menu:** volume slider and mute, saved between sessions
- **Network:** signal bars (0–3) with a network menu and "Connection Lost" / "Weak Signal" / "Connection Established" balloons
- **Notifications:** stacked balloons over the tray and an unread count on the bell
- **PleaGuard:** the antivirus shield; opens the PleaGuard window
- **Clock:** the computer's own time

### Power
- The power can be cut and restored: the screen goes black and silent, then the computer starts again with a restart screen and the lock screen
- Open windows are kept; after the next login a note says a power cut was detected

### Language
- English and Turkish. Scene texts are translated by `OsTranslator`, code texts through `Lang.T` / `Lang.F`
- Translations live in `Resources/Lang/tr/pleaos.txt` (`English => Türkçe`, one per line); the choice is saved between sessions

### Cursor
- PleaOS draws its own cursor: a click on the screen takes the mouse, `Esc` gives it back
- Its shape changes like Windows': a double arrow on a window's resize corner, an I-beam over text fields

### Text fields
- One click places the caret, two select the word, three the whole line (`TextClicks`)

### System sounds
- `SystemSoundManager` plays click, error, warning and notification sounds at the system volume

## Built-in apps

| App | Details |
| --- | --- |
| Minesweeper | 9×9 grid with 10 mines, safe first click, flags, mine counter, timer, win/lose states. Empty areas open with a BFS flood fill. |
| Paint | Pixel canvas with a round brush, eraser and brush sizes; fast strokes are joined with Bresenham's line algorithm. |
| Notepad | Plain text editing. |
| Terminal | A command console: `help`, `cls`, `echo`, `ver`, `pleaver`, `time`, `exit`; the arrow keys bring back earlier commands. New commands are added with `Terminal.Register`. |
| PleaGuard | The antivirus window: shows that the computer is protected. |
| About PleaOS | Version and license box, opened from the terminal with `pleaver`. |
| Tutorial | Opens after the first login and walks through windows, the start menu and taskbar, notifications and the terminal, with arrows pointing at the screen. Reopen it from the start menu. |
| This PC | Planned. |

## Project structure

```text
Unity-Simulation/
├── Assets/
│   ├── PleaOS/
│   │   ├── Art/               # Wallpapers and icons (sources in Art/SOURCES.md)
│   │   ├── Sounds/            # System sounds (CC0)
│   │   ├── Prefabs/           # Taskbar item, Minesweeper cell
│   │   ├── Resources/         # Prefabs loaded at runtime, Lang/tr/pleaos.txt
│   │   ├── SampleScene.unity  # The full desktop
│   │   ├── Editor/            # Tools > PleaOS > Test
│   │   └── Scripts/
│   │       ├── Core/          # Window, taskbar, menus, tray, notifications, sound, power, language, cursor
│   │       └── Apps/          # Minesweeper, Paint, Terminal, Antivirus, Tutorial
│   ├── Settings/              # URP render settings
│   └── TextMesh Pro/          # TextMeshPro fonts and shaders
├── Packages/
└── ProjectSettings/
```

All code is in the `PleaOS` namespace and the `PleaOS` assembly (`PleaOS.Editor` for editor tools).

## Connecting a host game

PleaOS doesn't depend on any host code. A game that shows it on a screen talks to it through a few entry points:

| What | How |
| --- | --- |
| Player leaves the screen | Hook a method to **On Exit Screen** on `LoginScreenController` in the Inspector |
| Set the network signal | `Signal.Set(bars, online)`, 0–3 bars; without a call it stays full and online |
| Show a notification | `Notifications.Post(new Notification(title, message))` |
| Cut or restore the power | `OsPower.Cut = true` / `false` |
| Only take input while the player is at the screen | `OsInput.Here = () => ...` |
| Set the OS volume from the host (e.g. distance) | `OsInput.Loudness = () => 0..1` |
| Change the language | `Lang.Set("en")` / `Lang.Set("tr")` |

## Adding an app

1. Build the app's window in `SampleScene` as a UI object under `Screen/Area_Windows` and give it a `Window` component. The taskbar picks it up on its own.
2. Add a desktop icon (`DesktopIcon`) and/or a start menu entry that opens the window.
3. Put its scripts in `Scripts/Apps/<AppName>/`.
4. Put English texts in the scene or in `Lang.T(...)`, and add their Turkish to `Resources/Lang/tr/pleaos.txt`.
5. If it uses new art or sounds, add a row to `Art/SOURCES.md`.

## Testing

`Tools > PleaOS > Test` switches the language, and in play mode posts test notifications and warnings, switches the signal between 0–3 bars, and cuts or restores the power.

## Credits

Most icons are drawn for PleaOS; the rest come from Fluent Emoji, Fluent UI System Icons (Microsoft, MIT), Tabler Icons (Paweł Kuna, MIT) and the Tango Icon Library (public domain); the wallpaper from the WordPress Photo Directory (CC0); sounds from OpenGameArt (qubodup and Kenney, CC0). The full list, with the MIT copyright lines, is in [`Assets/PleaOS/Art/SOURCES.md`](Assets/PleaOS/Art/SOURCES.md).
