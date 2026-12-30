<p align="center"><a href="https://github.com/Murilo-Alexandre/vitra/releases/latest"><img src="docs/media/banner.png" alt="Vitra: Windows, reimagined."></a></p>

<p align="center">
  <a href="https://github.com/Murilo-Alexandre/vitra/releases/latest"><img src="https://img.shields.io/github/v/release/Murilo-Alexandre/vitra?label=version&color=5b6bff" alt="Version"></a>
  <a href="https://github.com/Murilo-Alexandre/vitra/actions/workflows/vitra.yml"><img src="https://img.shields.io/github/actions/workflow/status/Murilo-Alexandre/vitra/vitra.yml?branch=main&label=tests" alt="Tests"></a>
  <img src="https://img.shields.io/badge/Windows-11-2bd6ff" alt="Windows 11">
  <a href="LICENSE"><img src="https://img.shields.io/github/license/Murilo-Alexandre/vitra?color=b14a9b" alt="License: GPL-3.0"></a>
</p>

<p align="center"><b>English</b> · <a href="README.pt-BR.md">Português</a></p>

<p align="center">A liquid glass dock, a living island at the top of the screen, animated windows, cursors with character and small widgets.<br>Free, open source, and every part can be turned off by itself.</p>

<h3 align="center"><a href="https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe">⬇ Download Vitra for Windows 11</a></h3>

<p align="center"><a href="#install">Install</a> · <a href="docs/guide.md">Guide</a> · <a href="CONTRIBUTING.md">Contribute</a> · <a href="ROADMAP.md">Roadmap</a> · <a href="https://github.com/Murilo-Alexandre/vitra/discussions">Discussions</a></p>

## See it

### Taskbar
Your real taskbar, floating in glass. A wave rises under the mouse and carries the icons.

<p align="center"><img src="docs/media/dock.gif" width="720" alt="The dock's wave following the mouse"></p>

### Dynamic Island
Clock, control center, brightness of each monitor, volume, mixer, music, notifications and tray icons. It rests as a thin line at the edge, opens with the mouse, and can be on every monitor.

<p align="center"><img src="docs/media/island.gif" width="720" alt="The island opening, and its control center"></p>

### Cursors
49 collections drawn for all 17 states of Windows' cursors, with click effects and trails. You can also import your own `.cur`, `.ani`, `.png` or `.zip`.

<p align="center"><img src="docs/media/cursors.gif" width="720" alt="Twelve of the cursor collections, moving"></p>

### Windows that move, windows of glass
<p align="center"><img src="docs/media/windows.gif" width="720" alt="A window going to the taskbar and back, as the genie"></p>

Fourteen animation styles to open, close, minimize and restore, such as the genie, an ink splash and dust. Blur, acrylic or Mica for all windows or for each app, File Explorer included.

<p align="center"><img src="docs/media/animations-page.png" width="720" alt="The animations page"></p>

### One place for everything
Switches, options, ready looks and profiles, in eleven languages. Changes apply at once.

<p align="center"><img src="docs/media/center.png" width="720" alt="The Vitra center"></p>

| Part | What it does |
|---|---|
| **Taskbar** | A floating dock, islands or a whole bar: ready themes, and its shape, material, icons and animation as you like |
| **Dynamic island** | Clock, control center, media, notifications, tray and network at the top of the screen |
| **Window animations** | Opening, closing, minimizing, restoring, maximizing and switching |
| **Start menu** | Ready themes, such as Rosé Pine and liquid glass, and its color, glass, corners and border |
| **Notification center** | The same for the notifications, the calendar and the quick settings |
| **Screen capture** | Windows' own Snipping Tool with printing, image search and, while it records, drawing, focus, zoom, laser and hidden regions, from a panel that never shows in the video |
| **Window material** | Blur, acrylic, Mica or a tint, with rules for each app |
| **Cursors** | Collections, click effects and trails |
| **MuteFlow** | A floating button that turns audio outputs on and off |
| **Player** | What plays now, in any app. With your Spotify account: queue, playlists and search |
| **Brightness** | A floating control of each monitor's brightness |
| **Notepad as a note** | A pin on Notepad's title bar keeps it above everything, as a sticky note |

## Install
1. Download **[Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)** and open it.
2. Click **Install**. Done.

The installer brings everything. If you don't have [Windhawk](https://windhawk.net), the free engine that the dock, the island and the windows' effects run on, it gets it from its official release and keeps it out of your way: nothing to open, compile or set up. If another mod already does what a part of Vitra does, it offers to pause that mod, and turns it on again if you uninstall.

**Requirements:** Windows 11, 64 bits, Intel or AMD.

<details>
<summary><b>"Windows protected your PC", or the installer doesn't open?</b></summary>

The installer isn't signed with a publisher's certificate yet: they are paid, or given to open source projects after a review, which is [on the roadmap](ROADMAP.md). Until then:

- **SmartScreen** warns about new programs. Click *More info* and *Run anyway*.
- **Smart App Control**, when on, doesn't open unsigned programs at all. Keep it on, and paste this in PowerShell instead. It makes the same installation and checks the package's signature first:

  ```powershell
  irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
  ```

Vitra never turns off or goes around a protection of Windows. Every release has the SHA-256 of its files and [GitHub's attestation](https://docs.github.com/actions/security-for-github-actions/using-artifact-attestations) that they were built from this code, by GitHub: `gh attestation verify Vitra-Setup.exe -R Murilo-Alexandre/vitra`.
</details>

**Update:** new versions arrive by themselves. In *Vitra center › Updates* you see what is new, check now, or turn that off. Your options, profiles and imported cursors stay, and if a version doesn't work the previous one comes back.

**Uninstall:** *Windows Settings › Apps › Vitra*. The taskbar, the windows, the cursors and the sound go back to Windows' own. Your settings are kept for the next time, unless you turn on *Remove everything, without a trace*.

## Light, safe and reversible
- **Light.** The effects draw only while something moves, and pause in full screen. With music playing, the island measured 0.08% of one core and 77 MB on a laptop ([results, in Portuguese](docs/RESULTADOS.pt-BR.md)).
- **Private.** No account, no ads, no telemetry. It goes online to look for updates, and for what you turn on yourself, such as the weather or Spotify.
- **Safe.** Updates are only installed with Vitra's own signature, checked by a task that ordinary programs can't change. No system file is modified.
- **Reversible.** Each part has a switch, and uninstalling gives everything back.

Read [how updates work](docs/guide.md#how-updates-work) and the [security policy](SECURITY.md).

## Take part
You don't need to write code.

- **Draw cursors.** Two pictures are enough to begin. [How to send a collection](docs/cursors.md).
- **Share a look.** A ready look is a small text file. [How to make one](docs/themes.md).
- **Tell what broke or what is missing.** [Open an issue](https://github.com/Murilo-Alexandre/vitra/issues/new/choose), or talk in [Discussions](https://github.com/Murilo-Alexandre/vitra/discussions).
- **Write code.** [Build, test and find your way](docs/developing.md), or [add a widget](docs/widgets.md).

Everything is reviewed before it enters. Start with [CONTRIBUTING](CONTRIBUTING.md).

## Credits
Vitra was created and is maintained by **[Murilo Alexandre](https://github.com/Murilo-Alexandre)**.

It stands on the work of others: the island is a modified version of *Mac Island & Dock*, by caliberda. The animations derive from *Windows Animations*, by ReDrag, and the glass from *Translucent Windows*, by Undisputed00x. The Start menu, the Notification center and part of the taskbar come from the *Windows 11 Stylers*, by m417z, with themes by the community. It all runs on *Windhawk*, by Ramen Software. The full list, with licenses, is in [CREDITS](CREDITS.md).

Much of the code was written with an AI assistant (Claude, by Anthropic), directed, reviewed and tested by Murilo on a real computer.

## License
[GPL-3.0](LICENSE). The animations and glass mods are under the MIT License, as in their headers. Vitra is not affiliated with Microsoft, Apple or Spotify.
