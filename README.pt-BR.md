<p align="center"><img src="assets/vitra.svg" width="96" alt="Vitra"></p>
<h1 align="center">Vitra</h1>
<p align="center"><b>Windows, reimagined.</b><br><a href="README.md">English</a></p>

Partes independentes para o Windows 11: uma dock de vidro, uma pequena ilha no topo da tela, animações de janelas, vidro nas janelas e widgets flutuantes. Um aplicativo configura todas. Use uma, algumas ou todas.

![A central](docs/center.png)

## Instalar
### [⬇ Baixar o Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)

Abra e escolha o que ligar. É só isso: todas as partes já vêm prontas, e o [Windhawk](https://windhawk.net), o motor gratuito que faz a dock, a ilha e os efeitos das janelas funcionarem, é instalado da página oficial se você ainda não o tiver. Precisa do Windows 11 de 64 bits (Intel ou AMD).

- **"O Windows protegeu o computador"**: o instalador ainda não tem certificado de editor. Clique em *Mais informações* e em *Executar assim mesmo*.
- **Com o Controle Inteligente de Aplicativos ligado**, o Windows não abre o `.exe`. Cole isto no PowerShell: faz a mesma instalação, confere a assinatura do pacote e não desliga proteção nenhuma:

```powershell
irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
```

**As atualizações** chegam sozinhas, ou quando você pedir, em *Central Vitra › Atualizações*. Suas opções, perfis e cursores importados continuam. **Para remover**: *Configurações do Windows › Aplicativos › Vitra*. A barra de tarefas, as janelas, os cursores e o som voltam a ser os do Windows.

| Parte | O que é | Onde roda |
|---|---|---|
| **Vitra Dock** | A própria barra de tarefas como dock flutuante: desfoque, ampliação e uma onda de vidro líquido que sobe com os ícones | Mod do Windhawk |
| **Vitra Ilha** | Relógio, central de controle, brilho de cada monitor, volume, mixer, mídia, notificações, ícones da bandeja, Wi-Fi e Ethernet lado a lado. Recolhe para uma linha fina e pode abrir com o mouse | Mod do Windhawk |
| **Vitra Animações** | Abrir, fechar, minimizar, restaurar, maximizar e alternar janelas, com 14 estilos | Mod do Windhawk |
| **Vitra Vidro** | Desfoque, acrílico, Mica ou cor sólida, para todas as janelas ou por aplicativo. Também dentro do Explorador de Arquivos, das Configurações, da Calculadora e do Terminal | Mod do Windhawk |
| **Cursores Vitra** | 41 coleções desenhadas para todos os estados do cursor do Windows, com reação ao clique, efeitos e rastros | Aplicativo |
| **MuteFlow** | Botão flutuante que permite ou bloqueia saídas de áudio, como em *Configurações › Som* | Aplicativo |
| **Player** | O que toca agora, em qualquer aplicativo. Com uma conta do Spotify: fila, playlists, busca, músicas recentes e aparelhos | Aplicativo |
| **Brilho** | Controle flutuante do brilho de cada monitor | Aplicativo |
| **A central** | Todas as opções, presets, perfis e as configurações do Windows relacionadas, em português e inglês | Aplicativo |

## Compilar
Precisa do Windows 11, do [Windhawk](https://windhawk.net) 1.7 ou mais novo (o compilador dele gera os mods), do Git Bash e do Python com PyYAML. O aplicativo usa o compilador C# que vem com o Windows.

```powershell
.\app\build.ps1                          # o aplicativo, em app\bin
bash tools/build-mod.sh vitra-dock 64    # cada mod: a dock só em 64 bits, os outros com "both"
```

Quem faz a versão pública é o [GitHub Actions](.github/workflows/vitra.yml): ele compila tudo, instala, atualiza, quebra e remove o Vitra em Windows limpos, assina o pacote e publica. Para uma versão nova, mude o `VERSION`, escreva as novidades em `notes\<versão>.pt-BR.md` e `notes\<versão>.en.md`, faça o commit e rode `tools\release.ps1`.

## Como as atualizações funcionam
- Uma tarefa agendada olha a versão mais recente a cada seis horas, por um instante, e baixa o que for novo. Nada fica aberto para isso, e nada sobre você ou seu computador é enviado.
- O pacote é descrito por um arquivo assinado com a chave do Vitra (RSA 3072). Uma segunda tarefa, que os usuários podem iniciar mas não alterar, confere a assinatura, o SHA-256 e se a versão é mais nova, e só então instala.
- Cada versão tem a própria pasta em `C:\Program Files\Vitra`. Se a nova não abrir, ou se o Explorer fechar logo depois dela, a anterior volta, também depois de uma queda de energia.

## Opções
Os mods podem ser configurados no Windhawk ou na central. A central grava em `HKCU\Software\Vitra`, que tem prioridade sobre o Windhawk e vale na hora, sem administrador. Redefinir uma opção na central volta ao padrão dela.

Um perfil (`.vitra`) é um arquivo de texto com o que difere do padrão. Ele guarda suas regras e exceções, mas nenhum dispositivo: dê uma olhada antes de compartilhar.

## Cursores
![Alguns estados de cada coleção](docs/cursors.png)

São 41 coleções. Todas são desenhadas pelo código do próprio aplicativo, em cada tamanho e escala.

- **15 temáticas**, em que cada estado é outro personagem ou objeto do mesmo mundo: heróis, faroeste, torneio de lutas, reinos em guerra, insetos, piratas, assombração, corrida, futebol, dinossauros, recife, uma masmorra e um grimório em pixels, lanches e praia. São mundos originais do Vitra, sem ligação com jogos, filmes ou marcas.
- **26 estilos**, com o mesmo traço em todos os estados: vidro líquido, falha digital, rabisco de caderno, madeira, mármore e ouro, adesivo holográfico, gelatina, RGB, neon, cromo, gelo, origami, uma manopla, um fantasma, um gato e outros.
- **As suas**: *Importar cursores* aceita `.cur`, `.ani`, `.png` ou o `.zip` de um pacote que você baixou, e descobre para que serve cada arquivo pelo nome ou pelo `.inf`. Eles ficam só no seu computador.

- Escolha uma coleção para tudo, uma para cada estado, ou mantenha os cursores do Windows. Tamanho (de 14 a 128 pixels), cores, animação, efeitos do clique esquerdo e do direito, rastro e intensidade são opções separadas.
- São instalados como qualquer esquema de cursores do Windows. O que havia antes fica guardado e volta quando você desliga a parte ou remove o aplicativo.
- Os efeitos são desenhados em uma janela que não recebe cliques nem foco. O aplicativo só escuta o mouse, sem interceptá-lo, e dorme quando nada se move. Eles pausam em tela cheia e nos aplicativos que você listar.
- Os cursores funcionam sem o aplicativo aberto; os efeitos precisam dele.

## Ilha
- O visual de vidro é o padrão. O preset *Original* traz de volta a ilha preta e o player simples.
- A ordem, a visibilidade e o comportamento de cada item da pílula ficam nas opções da ilha.
- O botão direito em um item, na pílula ou na central de controle, abre a página dele nas Configurações do Windows: Wi-Fi, Ethernet, hotspot móvel, Bluetooth, som, tela, bateria, notificações, relógio e acessibilidade.

## Player
Tocar, pausar, pular, avançar e volume funcionam com qualquer aplicativo que informe ao Windows o que está tocando, navegadores incluídos, sem conta.

O player da própria ilha tem páginas para a fila, as playlists, a busca, as músicas recentes e os aparelhos. O aplicativo do Vitra precisa estar instalado: ele conversa com o Spotify e guarda o acesso, criptografado para o seu usuário do Windows, e a ilha só pede as linhas a ele.

Fila, playlists, busca e aparelhos usam a API oficial do Spotify e são opcionais. Precisam de uma conta Premium e de um Client ID seu, criado de graça no [painel de desenvolvedor do Spotify](https://developer.spotify.com/dashboard). A entrada acontece no seu navegador: o aplicativo nunca vê sua senha. A API permite acrescentar à fila e avançar até uma das músicas dela, mas não reordenar nem remover. Incluir músicas em playlists pede mais uma permissão, que o Spotify pergunta uma única vez no navegador. O YouTube não tem API oficial para a fila nem para a reprodução, então fica com os controles comuns.

## Compatibilidade
- Desligue o *Mouse Cursor Themes*, ou outro mod que troque os cursores, enquanto os do Vitra estiverem ligados.
- Não habilite a versão original de uma parte junto com a do Vitra: *Mac Island & Dock*, *Windows Animations*, *MacOS Minimize Animation*, *Translucent Windows* ou *Taskbar Dock Animation*.
- Os temas do Taskbar Styler funcionam com o fundo da dock em *Deixar com o Windows ou com um tema do Taskbar Styler*.
- Com o *Windows 11 File Explorer Styler* carregado, o Vitra Vidro não mexe no Explorador de Arquivos: só um dos dois pode mudar as barras dele.
- O vidro dentro do Explorador precisa do modo escuro. Configurações e Calculadora mostram uma cor lisa enquanto a janela está inativa, como o Windows faz.
- Chrome, Edge e outros aplicativos Chromium pintam o próprio fundo opaco, então não há desfoque atrás das páginas.
- No Windows Terminal, a chave em *Vidro* acrescenta um fragmento de configuração com acrílico para o PowerShell e o Prompt de Comando. A linha de abas continua opaca.
- Com o Smart App Control ativo, o Windows recusa programas sem assinatura. Por isso o aplicativo é uma biblioteca carregada pelo PowerShell do Windows, e nenhuma proteção precisa ser desligada.

Mais sobre o widget de áudio em [docs/MUTEFLOW.pt-BR.md](docs/MUTEFLOW.pt-BR.md).

## Licenças
O repositório usa a [GPL-3.0](LICENSE). `mods/vitra-animations.wh.cpp` e `mods/vitra-glass.wh.cpp` usam a licença MIT, como está no início deles. Os trabalhos em que o Vitra se apoia estão em [CREDITS.md](CREDITS.md).

Partes do código foram escritas com a ajuda de um assistente de IA e testadas em um computador real.
