# Send a cursor collection
[Português](cursors.pt-BR.md) · [Contributing](../CONTRIBUTING.md)

You draw, Vitra does the rest: sizes, scale of each monitor, click effects and trails. No code.

## The easy way
1. Make your pictures (see below) and put them in a `.zip`.
2. Try it: *Vitra center › Cursors › Import cursors*, and choose the `.zip`.
3. Fill in [this form](https://github.com/Murilo-Alexandre/vitra/issues/new?template=cursors.yml) and drag the `.zip` into it.

That is all. After a review it comes in the next version, with your name, for everyone.

## The pictures
- **PNG with a transparent background**, square, 128 x 128 (from 32 to 512). For animation, use `.ani`. `.cur` works too.
- **Name each file after its state.** `Arrow` and `Hand` are needed. The others are optional, and Windows' own fills what is missing.

| File | When it shows | | File | When it shows |
|---|---|---|---|---|
| **`Arrow`** | normal | | `SizeNS` | resizing up and down |
| **`Hand`** | over a link | | `SizeWE` | resizing sideways |
| `Wait` | busy | | `SizeNWSE` | resizing diagonally `\` |
| `AppStarting` | working in the background | | `SizeNESW` | resizing diagonally `/` |
| `IBeam` | over text | | `SizeAll` | moving |
| `No` | not allowed | | `Help` | help |
| `Crosshair` | precision | | `NWPen` | handwriting |
| `UpArrow` | alternate | | `Pin`, `Person` | choosing a place, a person |

- **Where it points.** In a PNG, Vitra finds the tip by itself: the top left of the arrow, the top of the finger. In the others, the center. A `.cur` says its own.
- Leave a dark and a light edge, so that it shows on any background. Look at it small: most people use 32 pixels.

## The license
It must be your own drawing, or one with a license that allows it. No characters or logos of games, films or brands, even redrawn. Choose one:

- `CC0-1.0`: anyone can use it for anything.
- `CC-BY-4.0`: the same, with your name.
- `CC-BY-SA-4.0`: with your name, and what is made from it stays open.
- `MIT` or `GPL-3.0`: if you prefer a code license.

## With a pull request
Make a folder in [`community/cursors`](../community/cursors), with small letters and "-" in its name, the pictures, and an `about.txt`:

```ini
name=Paper Planes
name:pt-BR=Aviões de Papel
author=Your name
license=CC-BY-4.0
source=https://where-it-came-from, if it isn't yours
```

`python tools/check-community.py` tells in plain words if something is missing. The same check runs in the pull request.

Do you want drawings made in code, with every size drawn and colors that people can change? See [Developing](developing.md#a-cursor-collection-in-code).
