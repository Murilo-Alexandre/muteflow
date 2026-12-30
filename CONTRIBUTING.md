# Contributing to Vitra
[Português](CONTRIBUTING.pt-BR.md)

Thank you for being here. Vitra grows with cursors, looks, translations, ideas, bug reports and code, and most of these need no programming.

| I want to… | Go to |
|---|---|
| send a cursor collection | [Cursors](docs/cursors.md): fill in a form and attach a `.zip`, or open a pull request |
| share a ready look | [Looks](docs/themes.md) |
| tell about a problem | [Bug report](https://github.com/Murilo-Alexandre/vitra/issues/new?template=bug.yml) |
| suggest something | [Idea](https://github.com/Murilo-Alexandre/vitra/issues/new?template=idea.yml) |
| ask or show something | [Discussions](https://github.com/Murilo-Alexandre/vitra/discussions) |
| fix or add code | [Developing](docs/developing.md) · [Widgets](docs/widgets.md) |
| tell about a security problem | [SECURITY](SECURITY.md), in private |

## How a contribution enters
1. For anything bigger than a small fix, open an issue first, so that nobody works twice.
2. Fork, make a branch from `main` (`feature/…` or `fix/…`), and open a pull request to `main`. One subject for each.
3. The checks run by themselves: contributed files, the build, and the installer in a clean Windows.
4. Murilo reviews it. Nothing enters without a review. It may take some days: this is done in free time.
5. Your name goes in the release notes, and in the app when it is a collection.

## What we look for
- **Yours to give.** Send only what you made, or what has a license that allows it, and say where it came from. No characters, logos or art of games, films or brands.
- **Light.** Nothing polls, animates or stays in memory while it isn't needed.
- **Reversible.** A switch turns it off, and uninstalling leaves nothing behind.
- **Private.** Nothing about the user leaves the computer. Take names, addresses and networks out of screenshots and logs.
- **Respectful of Windows.** No protection turned off or gone around.
- **In both languages.** Texts are in English and in Brazilian Portuguese. If you don't write one of them, say so and we will help. The other languages are in `app/lang`, from each English text to its translation: corrections there are welcome, and `python tools/lang.py` says what is missing.

Code is accepted under the [GPL-3.0](LICENSE), or MIT inside the two mods that are MIT. Drawings may use any of the licenses listed in the [cursors guide](docs/cursors.md). You keep your copyright.

Using an AI assistant is fine. Say so in the pull request, and understand and test what you send.

Everyone here follows the [code of conduct](CODE_OF_CONDUCT.md).
