# Usando o Vitra

[English](guide.md) · [Voltar ao início](../README.pt-BR.md)

Cada parte em detalhe: o que faz, do que precisa e quais são os limites.

## Como as atualizações funcionam
- Uma tarefa agendada olha a versão mais recente a cada seis horas, por um instante, e baixa o que for novo. Nada fica aberto para isso, e nada sobre você ou seu computador é enviado.
- O pacote é descrito por um arquivo assinado com a chave do Vitra (RSA 3072). Uma segunda tarefa, que os usuários podem iniciar mas não alterar, confere a assinatura, o SHA-256 e se a versão é mais nova, e só então instala.
- Cada versão tem a própria pasta em `C:\Program Files\Vitra`. Se a nova não abrir, ou se o Explorer fechar logo depois dela, a anterior volta, também depois de uma queda de energia.

## Opções
Os mods podem ser configurados no Windhawk ou na central. A central grava em `HKCU\Software\Vitra`, que tem prioridade sobre o Windhawk e vale na hora, sem administrador. Redefinir uma opção na central volta ao padrão dela.

Um perfil (`.vitra`) é um arquivo de texto com o que difere do padrão. Ele guarda suas regras e exceções, mas nenhum dispositivo: dê uma olhada antes de compartilhar.

## Cursores
![Alguns estados de cada coleção](media/cursors-states.png)

São 49 coleções. 41 são desenhadas pelo código do próprio aplicativo, em cada tamanho e escala; 8 são imagens, em oito tamanhos.

- **15 temáticas**, em que cada estado é outro personagem ou objeto do mesmo mundo: heróis, faroeste, torneio de lutas, reinos em guerra, insetos, piratas, assombração, corrida, futebol, dinossauros, recife, uma masmorra e um grimório em pixels, lanches e praia. São mundos originais do Vitra, sem ligação com jogos, filmes ou marcas.
- **34 estilos**, com o mesmo traço em todos os estados: vidro líquido, falha digital, rabisco de caderno, madeira, mármore e ouro, adesivo holográfico, gelatina, RGB, neon, cromo, gelo, origami, uma manopla, um fantasma, um gato, ruído digital, um seixo de nanquim, um abismo, uma nebulosa, bola oito, fósforo, herbário, mercúrio e outros.
- **As suas**: *Importar cursores* aceita `.cur`, `.ani`, `.png` ou o `.zip` de um pacote que você baixou, e descobre para que serve cada arquivo pelo nome ou pelo `.inf`. Eles ficam só no seu computador.

- Escolha uma coleção para tudo, uma para cada estado, ou mantenha os cursores do Windows. Tamanho (de 14 a 128 pixels), cores, animação, efeitos do clique esquerdo e do direito, rastro e intensidade são opções separadas.
- São instalados como qualquer esquema de cursores do Windows. O que havia antes fica guardado e volta quando você desliga a parte ou remove o aplicativo.
- Os efeitos são desenhados em uma janela que não recebe cliques nem foco. O aplicativo só escuta o mouse, sem interceptá-lo, e dorme quando nada se move. Eles pausam em tela cheia e nos aplicativos que você listar.
- Os cursores funcionam sem o aplicativo aberto; os efeitos precisam dele.

## Ilha
- O visual de vidro é o padrão. O preset *Original* traz de volta a ilha preta e o player simples.
- A ordem, a visibilidade e o comportamento de cada item da pílula ficam nas opções da ilha.
- O botão direito em um item, na pílula ou na central de controle, abre a página dele nas Configurações do Windows: Wi-Fi, Ethernet, hotspot móvel, Bluetooth, som, tela, bateria, notificações, relógio e acessibilidade.

## Captura de tela
O Vitra soma à própria Ferramenta de Captura do Windows; os atalhos, a barra e os arquivos dela continuam como são.
- **Imprimir**: `Win+Shift+S`, selecione e escolha o ícone da impressora. O que você desenhou por cima também sai.
- **Pesquisar com a imagem**: o botão de pesquisa visual abre o Google Lens ou o Bing no seu navegador. A imagem só é enviada quando você clica nele.
- **Anotar durante a gravação**: no modo de vídeo, ligue o botão *Marcação rápida* antes de iniciar. O painel vem com a gravação: canetas, setas, formas, textos, passos numerados, foco, zoom, laser e regiões ocultas. Você vê o painel; o vídeo não. O botão da seta volta a usar o computador, e o atalho `Alt+Shift+D` também.
- **Pela ilha**: *Adicionar controles* tem *Captura de tela* e *Gravação de tela*. Durante a gravação, a ilha mostra o tempo e tem pausar, finalizar, microfone e o painel de anotações.
- Para senhas e documentos, oculte a região com a cor sólida. O desfoque e a pixelização deixam ilegível, mas guardam um rastro das formas. Cubra antes de aparecer: o que já foi gravado fica.

## Player
Tocar, pausar, pular, avançar e volume funcionam com qualquer aplicativo que informe ao Windows o que está tocando, navegadores incluídos, sem conta.

O player da própria ilha tem páginas para a fila, as playlists, a busca, as músicas recentes e os aparelhos. O aplicativo do Vitra precisa estar instalado: ele conversa com o Spotify e guarda o acesso, criptografado para o seu usuário do Windows, e a ilha só pede as linhas a ele.

Fila, playlists, busca e aparelhos usam a API oficial do Spotify e são opcionais. Precisam de uma conta Premium e de um Client ID seu, criado de graça no [painel de desenvolvedor do Spotify](https://developer.spotify.com/dashboard). A entrada acontece no seu navegador: o aplicativo nunca vê sua senha. A API permite acrescentar à fila e avançar até uma das músicas dela, mas não reordenar nem remover. Incluir músicas em playlists pede mais uma permissão, que o Spotify pergunta uma única vez no navegador. O YouTube não tem API oficial para a fila nem para a reprodução, então fica com os controles comuns.

## Se uma parte parar
O Vitra confere sozinho se cada parte está funcionando e tenta consertar a que parou. Se não conseguir, a Central mostra qual é, o motivo e o botão *Reparar*. Ele instala de novo só os arquivos do Vitra: suas opções e os seus outros mods do Windhawk ficam como estão.

## Compatibilidade
- Desligue o *Mouse Cursor Themes*, ou outro mod que troque os cursores, enquanto os do Vitra estiverem ligados.
- Não habilite a versão original de uma parte junto com a do Vitra: *Mac Island & Dock*, *Windows Animations*, *MacOS Minimize Animation*, *Translucent Windows*, *Windows 11 Start Menu Styler*, *Windows 11 Notification Center Styler* ou *Taskbar Dock Animation*.
- Os temas do Taskbar Styler funcionam com o fundo da dock em *Deixar com o Windows ou com um tema do Taskbar Styler*.
- Com o *Windows 11 File Explorer Styler* carregado, o Vitra Vidro não mexe no Explorador de Arquivos: só um dos dois pode mudar as barras dele.
- O vidro dentro do Explorador precisa do modo escuro. Configurações e Calculadora mostram uma cor lisa enquanto a janela está inativa, como o Windows faz.
- Chrome, Edge e outros aplicativos Chromium pintam o próprio fundo opaco, então não há desfoque atrás das páginas.
- No Windows Terminal, a chave em *Vidro* acrescenta um fragmento de configuração com acrílico para o PowerShell e o Prompt de Comando. A linha de abas continua opaca.
- Com o Smart App Control ativo, o Windows recusa programas sem assinatura. Por isso o aplicativo é uma biblioteca carregada pelo PowerShell do Windows, e nenhuma proteção precisa ser desligada.

Mais sobre o widget de áudio em [docs/MUTEFLOW.pt-BR.md](MUTEFLOW.pt-BR.md).
