# PleaOS art sources

Every image here is either from an openly licensed set or drawn for PleaOS. No personal-use or
unknown-source images are left.

## Licenses

| Source | License | Attribution needed |
|---|---|---|
| [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) (Microsoft), 3D | MIT | Yes: copyright line + MIT text in the credits (only in `Icon_Minesweeper`, modified) |
| [Fluent UI System Icons](https://github.com/microsoft/fluentui-system-icons) (Microsoft) | MIT | Yes: copyright line + MIT text in the credits |
| [Tabler Icons](https://github.com/tabler/tabler-icons) (Paweł Kuna) | MIT | Yes: copyright line + MIT text in the credits |
| [WordPress Photo Directory](https://wordpress.org/photos/photo/729668503b/), mountain lake (parthbackstagedev) | CC0 (every photo in the directory is CC0) | No |
| [Tango Icon Library](http://tango.freedesktop.org/) 0.8.90 (Tango Desktop Project) | Public domain (the package's `COPYING`: "released into the Public Domain") | No |
| Drawn for PleaOS (Python/PIL) | ours | — |

MIT copyright lines: "Copyright (c) Microsoft Corporation" (Fluent Emoji), "Copyright (c) 2020 Microsoft
Corporation" (Fluent UI System Icons), "Copyright (c) 2020-2026 Paweł Kuna" (Tabler Icons).

## Files

| File | Source |
|---|---|
| `Icons/Icon_Folder` | ours (drawn in code: 2D yellow folder, XP-style outline and shadow) |
| `Icons/Icon_ThisPC` | ours (drawn in code: modern monitor and keyboard, XP-style, blue gradient screen) |
| `Icons/Icon_LoginArrow` | Fluent System Icons, arrow_right (white) |
| `Icons/Icon_Power` | Fluent System Icons, power (white) |
| `Icons/Start/Icon_Tutorial` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): blue square, white "i" |
| `Logo/PleaOS_Logo` | ours (PIL: the PleaOS logo, the restart screen's ring of three arcs, 15 bars each, 120° apart; PNG transparent, JPG on black; on the login screen and the Start button) |
| `Logo/PleaOS_Logo_Padded.jpg` | ours (PIL: same as PleaOS_Logo.jpg, 512×512 on black, logo at 75% with margins) |
| `Profile/DefaultUser` | ours (PIL: light person silhouette on a dark grey-blue square, 256×256; the default user picture) |
| `Tutorial/TutorialIcons` | ours (`Icon_TrayShield` and `Icon_TrayShieldAlert` scaled to 64 px side by side; TMP sprite asset `TutorialIcons.asset`) |
| `Tutorial/Arrow` | ours (yellow arrow, dark outline, shadow; points at what the tutorial is talking about) |
| `Cursor/Cursor_Arrow` | ours (white arrow, black outline; PleaOS's own cursor) |
| `Cursor/Cursor_ResizeDiagonal`, `Cursor_Text` | ours, drawn in code (white double arrow and I-beam, black outline; the resize corner and text fields) |
| `Icons/Antivirus/Icon_ShieldSafe` | ours (green shield with a tick) |
| `Icons/Alert/Icon_Error` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): red circle, white X |
| `Icons/Alert/Icon_Info` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): blue circle, white "i"; tutorial and power notice |
| `Icons/Alert/Icon_Warning` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): yellow triangle, exclamation mark |
| `Icons/Notification/Icon_YellowBell` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): yellow bell, ringing lines |
| `Icons/Notification/Icon_RedBell` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): red bell, ringing lines |
| `Icons/Paint/Icon_Eraser` | Fluent System Icons, eraser |
| `Icons/Paint/Icon_PaintBrush` | Fluent System Icons, paint_brush |
| `Icons/Paint/Icon_SizeDot` | ours |
| `Icons/Paint/Icon_Clear` | ours (bin) |
| `Icons/Start/Icon_Lock` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): yellow padlock |
| `Icons/Start/Icon_LogOff` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): door |
| `Icons/Start/Icon_Minesweeper` | Fluent Emoji, Bomb, modified: darker navy body, highlight top left, slightly smaller, XP-style outline and shadow |
| `Icons/Start/Icon_Notepad` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): spiral notepad |
| `Icons/Start/Icon_Paint` | ours (drawn in code: glossy 2D XP-style set, outline in a darker shade of its own colour, shadow to the bottom right): palette and brush |
| `Icons/Start/Icon_Terminal` | Tango, apps/utilities-terminal (slightly more vivid) |
| `Taskbar/Button_Start`, `Taskbar/Tray` | ours (drawn in code, Windows XP colours; the tray a shade lighter than the taskbar's blue) |
| `Icons/Taskbar/Icon_TrayShield`, `Icon_TrayShieldAlert` | ours (white shield; with a tick and with an exclamation mark) |
| `Icons/Taskbar/Icon_Ethernet` | Tabler Icons, sitemap (white) |
| `Icons/Taskbar/Icon_Sound` | Fluent System Icons, speaker_2 (white) |
| `Icons/Taskbar/Icon_WhiteBell` | Fluent System Icons, alert (white) |
| `Icons/Taskbar/Icon_Wireless` | Fluent System Icons, wifi_1 (white) |
| `Icons/Taskbar/Icon_Wifi0..3` | Fluent System Icons, wifi_1..wifi_4 (white, missing bars faded); a red X of our own on 0 |
| `Icons/Notification/Icon_WifiLost` | `Icon_Wifi0` in dark grey (in the balloon) |
| `NetworkMenu/WifiDark0..3` | `Icon_Wifi0..3` in dark grey (network menu, "Connected" balloon) |
| `Background.jpg` (desktop) | WordPress Photo Directory, parthbackstagedev, [729668503b](https://wordpress.org/photos/photo/729668503b/) (mountain lake), CC0; cropped to 16:9, 2560×1440, water brightened and shifted towards blue |
| `LoginBackground.png` | ours (wavy blue, generated in code) |
| `SoundMenu/Icon_SoundMuted` | Fluent System Icons, speaker_2 (white) + an X of our own |
| `Window/*`, `SoundMenu/*`, `Taskbar/*`, `Minesweeper/*`, `Notifications/*`, `StartMenu/*` | ours |

When adding art: first these sets (MIT/Apache/CC0), then a row in this table. No Flaticon/Icons8.

## Sounds

`Assets/PleaOS/Sounds/`. All from OpenGameArt.org, CC0; no attribution needed.

| File | Source | License |
|---|---|---|
| `Notification.ogg` | qubodup (Iwan Gabovitch, http://qubodup.net) | CC0 |
| `Question.ogg` | qubodup (Iwan Gabovitch, http://qubodup.net) | CC0 |
| `Shutdown.ogg` | qubodup (Iwan Gabovitch, http://qubodup.net) | CC0 |
| `Start.ogg` | qubodup (Iwan Gabovitch, http://qubodup.net) | CC0 |
| `Confirmation.ogg` | Kenney (https://www.kenney.nl) | CC0 |
| `Error.ogg` | Kenney (https://www.kenney.nl) | CC0 |
| `Warning.ogg` | Kenney (https://www.kenney.nl) | CC0 |
| `VolumeTest.ogg` | Kenney (https://www.kenney.nl) | CC0 |
