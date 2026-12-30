<p align="center"><a href="https://github.com/Murilo-Alexandre/vitra/releases/latest"><img src="docs/media/banner.png" alt="Vitra: Windows, reimagined."></a></p>

<p align="center">
  <a href="https://github.com/Murilo-Alexandre/vitra/releases/latest"><img src="https://img.shields.io/github/v/release/Murilo-Alexandre/vitra?label=vers%C3%A3o&color=5b6bff" alt="Versão"></a>
  <a href="https://github.com/Murilo-Alexandre/vitra/actions/workflows/vitra.yml"><img src="https://img.shields.io/github/actions/workflow/status/Murilo-Alexandre/vitra/vitra.yml?branch=main&label=testes" alt="Testes"></a>
  <img src="https://img.shields.io/badge/Windows-11-2bd6ff" alt="Windows 11">
  <a href="LICENSE"><img src="https://img.shields.io/github/license/Murilo-Alexandre/vitra?label=licen%C3%A7a&color=b14a9b" alt="Licença: GPL-3.0"></a>
</p>

<p align="center"><a href="README.md">English</a> · <b>Português</b></p>

<p align="center">Uma dock de vidro líquido, uma ilha viva no topo da tela, janelas animadas, cursores com personalidade e pequenos widgets.<br>Gratuito, de código aberto, e cada parte pode ser desligada sozinha.</p>

<h3 align="center"><a href="https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe">⬇ Baixar o Vitra para Windows 11</a></h3>

<p align="center"><a href="#instalar">Instalar</a> · <a href="docs/guide.pt-BR.md">Guia</a> · <a href="CONTRIBUTING.pt-BR.md">Contribuir</a> · <a href="ROADMAP.md">Roadmap</a> · <a href="https://github.com/Murilo-Alexandre/vitra/discussions">Discussões</a></p>

## Veja

### Barra de tarefas
A sua própria barra de tarefas, flutuando em vidro. Uma onda sobe sob o mouse e leva os ícones junto.

<p align="center"><img src="docs/media/dock.gif" width="720" alt="A onda da dock acompanhando o mouse"></p>

### Ilha dinâmica
Relógio, central de controle, brilho de cada monitor, volume, mixer, música, notificações e ícones da bandeja. Descansa como uma linha fina na borda, abre com o mouse e pode ficar em todos os monitores.

<p align="center"><img src="docs/media/island.gif" width="720" alt="A ilha abrindo, e a central de controle"></p>

### Cursores
49 coleções desenhadas para os 17 estados do cursor do Windows, com efeitos de clique e rastros. Você também pode importar os seus: `.cur`, `.ani`, `.png` ou `.zip`.

<p align="center"><img src="docs/media/cursors.gif" width="720" alt="Doze das coleções de cursores, em movimento"></p>

### Janelas que se movem, janelas de vidro
<p align="center"><img src="docs/media/windows.gif" width="720" alt="Uma janela indo para a barra de tarefas e voltando, no efeito gênio"></p>

Quatorze estilos de animação para abrir, fechar, minimizar e restaurar, como o gênio, um respingo de tinta e poeira. Desfoque, acrílico ou Mica em todas as janelas ou por aplicativo, inclusive no Explorador de Arquivos.

<p align="center"><img src="docs/media/animations-page.png" width="720" alt="A página de animações"></p>

### Tudo em um só lugar
Chaves, opções, visuais prontos e perfis, em onze idiomas. As mudanças valem na hora.

<p align="center"><img src="docs/media/center.png" width="720" alt="A Central Vitra"></p>

| Parte | O que faz |
|---|---|
| **Barra de tarefas** | Dock flutuante, ilhotas ou barra inteira: temas prontos, e o formato, o material, os ícones e a animação do seu jeito |
| **Ilha dinâmica** | Relógio, central de controle, mídia, notificações, bandeja e rede no topo da tela |
| **Animações de janelas** | Abrir, fechar, minimizar, restaurar, maximizar e alternar |
| **Menu Iniciar** | Temas prontos, como Rosé Pine e vidro líquido, e a cor, o vidro, os cantos e a borda |
| **Central de notificações** | O mesmo para as notificações, o calendário e os ajustes rápidos |
| **Captura de tela** | A própria Ferramenta de Captura do Windows com impressão, pesquisa por imagem e, durante a gravação, anotações, foco, zoom, laser e regiões ocultas, em um painel que nunca aparece no vídeo |
| **Material das janelas** | Desfoque, acrílico, Mica ou cor, com regras por aplicativo |
| **Cursores** | Coleções, efeitos de clique e rastros |
| **MuteFlow** | Botão flutuante que liga e desliga saídas de áudio |
| **Tocador** | O que toca agora, em qualquer aplicativo. Com a sua conta do Spotify: fila, playlists e busca |
| **Brilho** | Controle flutuante do brilho de cada monitor |
| **Bloco de Notas como lembrete** | Um alfinete na barra de título deixa o Bloco de Notas acima de tudo, como um post-it |

## Instalar
1. Baixe o **[Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)** e abra.
2. Clique em **Instalar**. Pronto.

O instalador traz tudo. Se você não tem o [Windhawk](https://windhawk.net), o motor gratuito que faz a dock, a ilha e os efeitos das janelas funcionarem, ele é obtido da publicação oficial e fica nos bastidores: nada para abrir, compilar ou configurar. Se outro mod já faz o que uma parte do Vitra faz, o instalador oferece pausá-lo, e o religa se você desinstalar.

**Requisitos:** Windows 11 de 64 bits, Intel ou AMD.

<details>
<summary><b>Apareceu "O Windows protegeu o computador", ou o instalador não abre?</b></summary>

O instalador ainda não é assinado com um certificado de editor: eles são pagos, ou cedidos a projetos de código aberto depois de uma análise, que está [no roadmap](ROADMAP.md). Até lá:

- O **SmartScreen** avisa sobre programas novos. Clique em *Mais informações* e em *Executar assim mesmo*.
- O **Controle Inteligente de Aplicativos**, quando ligado, não abre programas sem assinatura. Deixe-o ligado e cole isto no PowerShell. Faz a mesma instalação e antes confere a assinatura do pacote:

  ```powershell
  irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
  ```

O Vitra nunca desliga nem contorna uma proteção do Windows. Cada versão traz o SHA-256 dos arquivos e o [atestado do GitHub](https://docs.github.com/actions/security-for-github-actions/using-artifact-attestations) de que eles foram gerados a partir deste código, pelo GitHub: `gh attestation verify Vitra-Setup.exe -R Murilo-Alexandre/vitra`.
</details>

**Atualizar:** as versões novas chegam sozinhas. Em *Central Vitra › Atualizações* você vê as novidades, verifica na hora ou desliga isso. Suas opções, perfis e cursores importados continuam, e se uma versão não funcionar a anterior volta.

**Desinstalar:** *Configurações do Windows › Aplicativos › Vitra*. A barra de tarefas, as janelas, os cursores e o som voltam a ser os do Windows. Suas configurações ficam guardadas para a próxima vez, a não ser que você ligue *Remover tudo, sem deixar vestígios*.

## Leve, seguro e reversível
- **Leve.** Os efeitos só desenham enquanto algo se move, e pausam em tela cheia. Com música tocando, a ilha mediu 0,08% de um núcleo e 77 MB em um notebook ([resultados](docs/RESULTADOS.pt-BR.md)).
- **Privado.** Sem conta, sem anúncios, sem telemetria. Acessa a internet para procurar atualizações e para o que você mesmo ligar, como o clima ou o Spotify.
- **Seguro.** Só instala atualizações com a assinatura do próprio Vitra, conferida por uma tarefa que programas comuns não podem alterar. Nenhum arquivo do sistema é modificado.
- **Reversível.** Cada parte tem uma chave, e desinstalar devolve tudo.

Leia [como as atualizações funcionam](docs/guide.pt-BR.md#como-as-atualizações-funcionam) e a [política de segurança](SECURITY.md).

## Participe
Não é preciso programar.

- **Desenhe cursores.** Duas imagens bastam para começar. [Como enviar uma coleção](docs/cursors.pt-BR.md).
- **Compartilhe um visual.** Um visual pronto é um pequeno arquivo de texto. [Como fazer](docs/themes.md).
- **Conte o que quebrou ou o que falta.** [Abra uma issue](https://github.com/Murilo-Alexandre/vitra/issues/new/choose) ou converse nas [Discussões](https://github.com/Murilo-Alexandre/vitra/discussions). Pode escrever em português.
- **Escreva código.** [Compilar, testar e se localizar](docs/developing.md), ou [criar um widget](docs/widgets.md).

Tudo passa por revisão antes de entrar. Comece pelo [guia de contribuição](CONTRIBUTING.pt-BR.md).

## Créditos
O Vitra foi criado e é mantido por **[Murilo Alexandre](https://github.com/Murilo-Alexandre)**.

Ele se apoia no trabalho de outras pessoas: a ilha é uma versão modificada do *Mac Island & Dock*, de caliberda. As animações derivam do *Windows Animations*, de ReDrag, e o vidro do *Translucent Windows*, de Undisputed00x. O menu Iniciar, a Central de notificações e parte da barra de tarefas vêm dos *Windows 11 Stylers*, de m417z, com temas da comunidade. Tudo roda no *Windhawk*, da Ramen Software. A lista completa, com as licenças, está em [CREDITS](CREDITS.md).

Boa parte do código foi escrita com um assistente de IA (Claude, da Anthropic), com direção, revisão e testes do Murilo em um computador real.

## Licença
[GPL-3.0](LICENSE). Os mods de animações e de vidro estão sob a licença MIT, como nos cabeçalhos deles. O Vitra não tem vínculo com a Microsoft, a Apple ou o Spotify.
