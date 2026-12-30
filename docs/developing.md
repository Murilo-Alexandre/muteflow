# Developing Vitra
## The map
| Folder | What is in it |
|---|---|
| `mods/` | The four Windhawk mods, in C++: dock, island, animations and glass |
| `app/src/` | The app, in C# and WPF. `Vitra/Central.cs` is the center, `Vitra/Cursors/` the cursors, `Vitra/Player/` the player, `Vitra/Setup/` the installer and the updates |
| `app/presets/` | The ready looks |
| `app/tests/` | Tests of the app, one script for each subject |
| `community/cursors/` | Collections sent by the community |
| `schema/` | The island's options, generated from its code by `tools/island-schema.py` |
| `tools/` | Build, package, sign, release and the installer's tests |
| `notes/` | What is new in each version |

The app and the mods talk through `HKCU\Software\Vitra\<part>`: the center writes an option, the mod is told by Windows and applies it. The options of the dock, the animations and the glass are declared in each mod's own settings block, and the center builds its pages from them. A new option in a mod appears in the center by itself.

## Build
You need Windows 11, [Windhawk](https://windhawk.net) 1.7 or later (its compiler makes the mods), Git Bash, and Python with PyYAML. The app uses the C# compiler that comes with Windows.

```powershell
.\app\build.ps1                          # the app, in app\bin
bash tools/build-mod.sh vitra-dock 64    # a mod: the dock only for 64 bits, the others with "both"
.\tools\package.ps1 -Test                # the installer, signed with a key made for the test
```

To try a mod, open it in Windhawk's editor and compile it there. To try the app without installing it, run `app\bin\Vitra.vbs`.

The island is a very large file, and takes some minutes to compile.

## Branches
- **`main`** is the official version: always working, and where releases come from. Nobody pushes to it directly.
- **`feature/<name>`** and **`fix/<name>`** are short: they come out of `main`, go back to it by a pull request, and are deleted.

There is no `develop`. What waits for the next version is in `main`, and people only receive it when there is a release.

## Test
```powershell
powershell -STA -File app\tests\layouts.ps1    # every option has its place in the app
powershell -STA -File app\tests\hits.ps1       # everything clickable answers in all of its area
python tools\nothing-lost.py                    # nothing that a released version had is missing
powershell -STA -File app\tests\store.ps1      # options, profiles and presets
powershell -STA -File app\tests\import.ps1     # cursors from files
powershell -STA -File app\tests\spotify.ps1    # the player, with a pretend server
python tools\check-community.py                # contributed files
python tools\check-private.py                  # nothing private in the files
```

`tools\test-setup.ps1` installs, updates, breaks and removes Vitra. **It changes the whole computer: run it only in a disposable Windows**, as the pull request's checks do.

`tools\check-working.ps1` uses an installed Vitra with the mouse and measures the screen: dock, island, control center, glass, animations, cursor, widget, MuteFlow and the center. `app\tests\window.ps1` does the same for the center's window. Both move the mouse. `tools\ask-to-test.ps1 -What … -Test …` asks whoever is at the computer first, stops with ESC, and puts the settings back.

`tools/vm/run.py` (Linux with KVM) installs a Windows 11 from Microsoft's image, opens `Vitra-Setup.exe` in it as a person would, runs the two above and restarts. It does so in Windows 11 Home and Pro, in four cases: nothing else installed, Windhawk never used, Windhawk with another mod, and a 3.0.2 whose mods don't load.

Say in the pull request what you saw working, in which version of Windows, scale and number of monitors.

## A cursor collection in code
Each one is a class in `app/src/Vitra/Cursors`, derived from `Family` (a style) or `Cast` (a theme). It draws on a canvas of 64 x 64, whatever the final size, and `a.T` goes from 0 to 1 in a loop. Override `Body`, `Arrow` and `Busy` to begin, and add it to `Collection` in `Families3.cs`. `Vitra.ps1 --cursors out` draws every state of all of them.

## Making a release
For the maintainer. Change `VERSION`, write `notes\<version>.en.md` and `notes\<version>.pt-BR.md`, update `CHANGELOG.md`, bring it all to `main` by a pull request, and run `tools\release.ps1` there. [GitHub Actions](../.github/workflows/vitra.yml) builds everything, signs the files, tries those very files in new copies of Windows 11, attests and publishes them, and then downloads them and tries them again. **If a part doesn't work, nothing is published.** Installed copies find the new version by themselves.
