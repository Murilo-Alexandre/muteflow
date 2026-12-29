# Make a look
A look (preset) sets the dock, the island, the animations, the glass and the cursors at once. It is a text file. *(Português: [abaixo](#em-português))*

1. In the center, set everything as you like it, and save a profile in *Presets and profiles*.
2. Open the profile, in `%LOCALAPPDATA%\Vitra\Profiles`. It ends in `.vitra`, and any text editor opens it.
3. Take out what is only yours: rules and exceptions with app names, and monitors.
4. Give it a name and a sentence, in English and Portuguese:

```ini
name=Northern Lights
name:pt-BR=Aurora Boreal
description=Green glass, slow waves
description:pt-BR=Vidro verde, ondas lentas
defaults=2
[Dock]
appearance.background=liquid
[Glass]
effect.opacity=30
```

What you leave out stays at its default. In the island, it stays as the person has it.

**To share it**, show it in [Discussions](https://github.com/Murilo-Alexandre/vitra/discussions) with a screenshot, or open a pull request with the file in [`app/presets`](../app/presets). `python tools/check-community.py` checks it.

## Em português
Ajuste tudo como gosta na Central e salve um perfil em *Presets e perfis*. Abra o arquivo `.vitra` em `%LOCALAPPDATA%\Vitra\Profiles` com qualquer editor de texto, tire o que é só seu (regras e exceções com nomes de aplicativos, e monitores) e dê um nome e uma frase nos dois idiomas, como no exemplo acima. Para compartilhar, mostre nas [Discussões](https://github.com/Murilo-Alexandre/vitra/discussions) com uma captura de tela, ou abra um pull request com o arquivo em [`app/presets`](../app/presets).
