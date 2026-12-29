# Envie uma coleção de cursores
[English](cursors.md) · [Contribuindo](../CONTRIBUTING.pt-BR.md)

Você desenha, o Vitra faz o resto: tamanhos, escala de cada monitor, efeitos de clique e rastros. Sem código.

## O jeito fácil
1. Faça suas imagens (veja abaixo) e coloque em um `.zip`.
2. Experimente: *Central Vitra › Cursores › Importar cursores*, e escolha o `.zip`.
3. Preencha [este formulário](https://github.com/Murilo-Alexandre/vitra/issues/new?template=cursors.yml) e arraste o `.zip` para ele.

É só isso. Depois de uma revisão, a coleção vem na próxima versão, com o seu nome, para todo mundo.

## As imagens
- **PNG com fundo transparente**, quadrado, 128 x 128 (de 32 a 512). Para animação, use `.ani`. `.cur` também serve.
- **O nome de cada arquivo é o estado.** `Arrow` e `Hand` são necessários. Os outros são opcionais, e os do Windows completam o que faltar.

| Arquivo | Quando aparece | | Arquivo | Quando aparece |
|---|---|---|---|---|
| **`Arrow`** | normal | | `SizeNS` | redimensionar na vertical |
| **`Hand`** | sobre um link | | `SizeWE` | redimensionar na horizontal |
| `Wait` | ocupado | | `SizeNWSE` | redimensionar na diagonal `\` |
| `AppStarting` | trabalhando em segundo plano | | `SizeNESW` | redimensionar na diagonal `/` |
| `IBeam` | sobre texto | | `SizeAll` | mover |
| `No` | não permitido | | `Help` | ajuda |
| `Crosshair` | precisão | | `NWPen` | escrita à mão |
| `UpArrow` | alternativo | | `Pin`, `Person` | escolher um local, uma pessoa |

- **Para onde aponta.** Em um PNG, o Vitra acha a ponta sozinho: o canto superior esquerdo da seta, o topo do dedo. Nos outros, o centro. Um `.cur` já traz a sua.
- Deixe uma borda clara e uma escura, para aparecer em qualquer fundo. Olhe em tamanho pequeno: a maioria usa 32 pixels.

## A licença
O desenho precisa ser seu, ou ter uma licença que permita. Nada de personagens ou logotipos de jogos, filmes ou marcas, mesmo redesenhados. Escolha uma:

- `CC0-1.0`: qualquer pessoa usa para qualquer coisa.
- `CC-BY-4.0`: o mesmo, com o seu nome.
- `CC-BY-SA-4.0`: com o seu nome, e o que for feito a partir dele continua aberto.
- `MIT` ou `GPL-3.0`: se preferir uma licença de código.

## Com um pull request
Crie uma pasta em [`community/cursors`](../community/cursors), com letras minúsculas e "-" no nome, as imagens e um `about.txt`:

```ini
name=Paper Planes
name:pt-BR=Aviões de Papel
author=Seu nome
license=CC-BY-4.0
source=https://de-onde-veio, se não for seu
```

`python tools/check-community.py` diz em palavras simples se falta algo. A mesma verificação roda no pull request.
