# Using Vitra

[Português](guide.pt-BR.md) · [Back to the start](../README.md)

Every part in detail: what it does, what it needs and where its limits are.

## How updates work
- A scheduled task looks at the latest release every six hours, for a moment, and downloads what is new. Nothing stays open for it, and it sends nothing about you or your computer.
- The package is described by a file signed with Vitra's key (RSA 3072). A second task, which users can start but not change, checks the signature, the SHA-256 and that the version is newer, and only then installs.
- Each version has a folder of its own in `C:\Program Files\Vitra`. If the new one doesn't start, or Explorer closes right after it, the previous one comes back, also after a power cut.

## Options
The mods can be set in Windhawk or in the center. The center writes in `HKCU\Software\Vitra`, which has priority over Windhawk's settings and applies at once without an administrator. Resetting an option in the center goes back to its default.

A profile (`.vitra`) is a text file with what differs from the defaults. It holds your rules and exceptions, but no devices, so look through it before sharing it.

## Cursors
![Some states of each collection](media/cursors-states.png)

There are 49 collections. 41 are drawn by the app's own code at each size and scale; 8 are pictures, in eight sizes.

- **15 themes**, where each state is another character or object of the same world: heroes, the frontier, a fighting tournament, realms at war, insects, pirates, a haunted night, racing, football, dinosaurs, a reef, a dungeon and a grimoire in pixels, snacks, and the beach. They are Vitra's own worlds, unrelated to any game, film or brand.
- **34 styles**, with the same drawing in every state: liquid glass, glitch, notebook doodle, wood, marble and gold, holographic sticker, jelly, RGB, neon, chrome, ice, origami, a gauntlet, a ghost, a cat, digital noise, an ink pebble, an abyss, a nebula, an eight ball, a matchstick, a herbarium, mercury and more.
- **Yours**: *Import cursors* takes `.cur`, `.ani`, `.png`, or the `.zip` of a pack that you downloaded, and finds what each file is for from its name or the `.inf`. They stay only in your computer.

- Choose a collection for everything, or one for each state, or keep Windows' own. Size (from 14 to 128 pixels), colors, animation, left and right click effects, trail and intensity are separate options.
- They are installed as any Windows cursor scheme. What was there before is kept, and comes back when the part is turned off or the app is removed.
- Effects are drawn in a window that takes no clicks or focus. The app only listens to the mouse, without a hook, and sleeps while nothing moves. They pause in full screen, and in the apps you list.
- The cursors work without the app running; the effects need it.

## Island
- The glass look is the default. The preset *Original* brings back the black island and its simple player.
- The order, the visibility and the behavior of each item on the pill are in the island's options.
- Right click on an item, on the pill or in the control center, opens its page in Windows' Settings: Wi-Fi, Ethernet, mobile hotspot, Bluetooth, sound, display, battery, notifications, clock and accessibility.

## Screen capture
Vitra adds to Windows' own Snipping Tool; its shortcuts, toolbar and files stay as they are.
- **Print**: `Win+Shift+S`, select, and choose the printer icon. What you drew on it is printed too.
- **Search with the image**: the visual search button opens Google Lens or Bing in your browser. The image is only sent when you click it.
- **Draw while recording**: in video mode, turn the *Quick markup* button on before starting. The panel comes with the recording: pens, arrows, shapes, texts, numbered steps, focus, zoom, laser and hidden regions. You see the panel; the video doesn't. The arrow button goes back to using the computer, and so does `Alt+Shift+D`.
- **From the island**: *Add controls* has *Screenshot* and *Screen recording*. While it records, the island shows the time, and has pause, finish, microphone and the drawing panel.
- For passwords and documents, hide the region with the solid color. Blur and pixels make it unreadable, but keep a trace of its shapes. Cover it before it appears: what was recorded before stays.

## Player
Play, pause, skip, seek and volume work with any app that tells Windows what it plays, browsers included, without an account.

The island's own player has pages for the queue, playlists, search, recent songs and devices. Vitra's app has to be installed: it talks to Spotify and keeps the sign-in, encrypted for your Windows user, and the island only asks it for rows.

The queue, playlists, search and devices use Spotify's official Web API and are optional. They need a Premium account and a Client ID of your own, made for free in [Spotify's developer dashboard](https://developer.spotify.com/dashboard). The sign-in happens in your browser: the app never sees your password. The API can add to the queue and skip ahead to one of its songs, but not reorder or remove from it. Adding to playlists needs one more permission, which Spotify asks for once in the browser. YouTube has no official API for its queue or playback, so it only gets the common controls.

## If a part stops
Vitra checks by itself that each part is working, and tries to put right the one that stopped. If it can't, the center shows which one, why, and the *Repair* button. It installs only Vitra's files again: your options, and your other Windhawk mods, stay as they are.

## Compatibility
- Turn off *Mouse Cursor Themes*, or any other mod that changes the cursors, while Vitra's are on.
- Do not enable the original version of a part and Vitra's at once: *Mac Island & Dock*, *Windows Animations*, *MacOS Minimize Animation*, *Translucent Windows*, *Windows 11 Start Menu Styler*, *Windows 11 Notification Center Styler* or *Taskbar Dock Animation*.
- Taskbar Styler themes work with the dock's background set to *Leave it to Windows or to a Taskbar Styler theme*.
- With *Windows 11 File Explorer Styler* loaded, Vitra Glass leaves File Explorer alone: only one of them can change its bars.
- Glass inside File Explorer needs dark mode. Settings and Calculator show a plain color while their window is inactive, as Windows does.
- Chrome, Edge and other Chromium apps paint their own opaque background, so there is no blur behind their pages.
- In Windows Terminal, the switch in *Glass* adds a settings fragment with acrylic for PowerShell and Command Prompt. Its row of tabs stays opaque.
- With Smart App Control on, Windows refuses unsigned programs. So the app is a library that Windows PowerShell loads, and no protection has to be turned off.
