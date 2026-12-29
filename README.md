<p align="center"><img src="assets/vitra.svg" width="96" alt="Vitra"></p>
<h1 align="center">Vitra</h1>
<p align="center"><b>Windows, reimagined.</b><br><a href="README.pt-BR.md">Português</a></p>

A set of independent parts for Windows 11: a glass dock, a small island at the top of the screen, window animations, window glass and floating widgets. One app sets them all. Use one, a few or all of them.

![The center](docs/center.png)

## Installing
### [⬇ Download Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)

Open it and choose what to turn on. That is all: every part comes ready, and [Windhawk](https://windhawk.net), the free engine that the dock, the island and the windows' effects run on, is installed from its official page if you don't have it. It needs 64-bit Windows 11 (Intel or AMD).

- **"Windows protected your PC"**: the installer has no publisher's certificate yet. Click *More info* and *Run anyway*.
- **With Smart App Control on**, Windows doesn't open the `.exe`. Paste this in PowerShell instead. It makes the same installation, checks the package's signature and turns no protection off:

```powershell
irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
```

**Updates** arrive by themselves, or when you ask for them, in *Vitra center › Updates*. Your options, profiles and imported cursors stay. **To remove it**: *Windows Settings › Apps › Vitra*. The taskbar, the windows, the cursors and the sound go back to Windows' own.

| Part | What it is | Where it runs |
|---|---|---|
| **Vitra Dock** | The real taskbar as a floating dock: blur, magnification, and a liquid glass wave that rises with the icons | Windhawk mod |
| **Vitra Island** | Clock, control center, brightness of each monitor, volume, mixer, media, notifications, tray icons, Wi-Fi and Ethernet side by side. It shrinks to a thin line and can open with the mouse | Windhawk mod |
| **Vitra Animations** | Opening, closing, minimizing, restoring, maximizing and switching windows, 14 styles | Windhawk mod |
| **Vitra Glass** | Blur, acrylic, Mica or a solid tint, for all windows or for each app. Also inside File Explorer, Settings, Calculator and Terminal | Windhawk mod |
| **Vitra Cursors** | 41 collections drawn for every state of Windows' cursors, with click reactions, effects and trails | App |
| **MuteFlow** | A floating button that allows or blocks audio outputs, as in *Settings › Sound* | App |
| **Player** | What plays now, in any app. With a Spotify account: queue, playlists, search, recent songs and devices | App |
| **Brightness** | A floating control of each monitor's brightness | App |
| **The center** | Every option, presets, profiles and Windows' own related settings, in English and Brazilian Portuguese | App |

## Building
Needs Windows 11, [Windhawk](https://windhawk.net) 1.7 or later (its compiler makes the mods), Git Bash and Python with PyYAML. The app uses the C# compiler that comes with Windows.

```powershell
.\app\build.ps1                          # the app, in app\bin
bash tools/build-mod.sh vitra-dock 64    # each mod: the dock only for 64 bits, the others with "both"
```

A release is made by [GitHub Actions](.github/workflows/vitra.yml): it builds everything, installs, updates, breaks and removes Vitra in clean Windows machines, signs the package and publishes it. For a new version, change `VERSION`, write what is new in `notes\<version>.en.md` and `notes\<version>.pt-BR.md`, commit, and run `tools\release.ps1`.

## How updates work
- A scheduled task looks at the latest release every six hours, for a moment, and downloads what is new. Nothing stays open for it, and it sends nothing about you or your computer.
- The package is described by a file signed with Vitra's key (RSA 3072). A second task, which users can start but not change, checks the signature, the SHA-256 and that the version is newer, and only then installs.
- Each version has a folder of its own in `C:\Program Files\Vitra`. If the new one doesn't start, or Explorer closes right after it, the previous one comes back, also after a power cut.

## Options
The mods can be set in Windhawk or in the center. The center writes in `HKCU\Software\Vitra`, which has priority over Windhawk's settings and applies at once without an administrator. Resetting an option in the center goes back to its default.

A profile (`.vitra`) is a text file with what differs from the defaults. It holds your rules and exceptions, but no devices, so look through it before sharing it.

## Cursors
![Some states of each collection](docs/cursors.png)

There are 41 collections, all drawn by the app's own code at each size and scale.

- **15 themes**, where each state is another character or object of the same world: heroes, the frontier, a fighting tournament, realms at war, insects, pirates, a haunted night, racing, football, dinosaurs, a reef, a dungeon and a grimoire in pixels, snacks, and the beach. They are Vitra's own worlds, unrelated to any game, film or brand.
- **26 styles**, with the same drawing in every state: liquid glass, glitch, notebook doodle, wood, marble and gold, holographic sticker, jelly, RGB, neon, chrome, ice, origami, a gauntlet, a ghost, a cat and more.
- **Yours**: *Import cursors* takes `.cur`, `.ani`, `.png`, or the `.zip` of a pack that you downloaded, and finds what each file is for from its name or the `.inf`. They stay only in your computer.

- Choose a collection for everything, or one for each state, or keep Windows' own. Size (from 14 to 128 pixels), colors, animation, left and right click effects, trail and intensity are separate options.
- They are installed as any Windows cursor scheme. What was there before is kept, and comes back when the part is turned off or the app is removed.
- Effects are drawn in a window that takes no clicks or focus. The app only listens to the mouse, without a hook, and sleeps while nothing moves. They pause in full screen, and in the apps you list.
- The cursors work without the app running; the effects need it.

## Island
- The glass look is the default. The preset *Original* brings back the black island and its simple player.
- The order, the visibility and the behavior of each item on the pill are in the island's options.
- Right click on an item, on the pill or in the control center, opens its page in Windows' Settings: Wi-Fi, Ethernet, mobile hotspot, Bluetooth, sound, display, battery, notifications, clock and accessibility.

## Player
Play, pause, skip, seek and volume work with any app that tells Windows what it plays, browsers included, without an account.

The island's own player has pages for the queue, playlists, search, recent songs and devices. Vitra's app has to be installed: it talks to Spotify and keeps the sign-in, encrypted for your Windows user, and the island only asks it for rows.

The queue, playlists, search and devices use Spotify's official Web API and are optional. They need a Premium account and a Client ID of your own, made for free in [Spotify's developer dashboard](https://developer.spotify.com/dashboard). The sign-in happens in your browser: the app never sees your password. The API can add to the queue and skip ahead to one of its songs, but not reorder or remove from it. Adding to playlists needs one more permission, which Spotify asks for once in the browser. YouTube has no official API for its queue or playback, so it only gets the common controls.

## Compatibility
- Turn off *Mouse Cursor Themes*, or any other mod that changes the cursors, while Vitra's are on.
- Do not enable the original version of a part and Vitra's at once: *Mac Island & Dock*, *Windows Animations*, *MacOS Minimize Animation*, *Translucent Windows* or *Taskbar Dock Animation*.
- Taskbar Styler themes work with the dock's background set to *Leave it to Windows or to a Taskbar Styler theme*.
- With *Windows 11 File Explorer Styler* loaded, Vitra Glass leaves File Explorer alone: only one of them can change its bars.
- Glass inside File Explorer needs dark mode. Settings and Calculator show a plain color while their window is inactive, as Windows does.
- Chrome, Edge and other Chromium apps paint their own opaque background, so there is no blur behind their pages.
- In Windows Terminal, the switch in *Glass* adds a settings fragment with acrylic for PowerShell and Command Prompt. Its row of tabs stays opaque.
- With Smart App Control on, Windows refuses unsigned programs. So the app is a library that Windows PowerShell loads, and no protection has to be turned off.

## Licenses
The repository is under the [GPL-3.0](LICENSE). `mods/vitra-animations.wh.cpp` and `mods/vitra-glass.wh.cpp` are under the MIT License, as in their headers. The work it builds upon is in [CREDITS.md](CREDITS.md).

Parts of the code were written with the help of an AI assistant and tested on a real computer.
