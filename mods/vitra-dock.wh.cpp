// ==WindhawkMod==
// @id              vitra-dock
// @name            Vitra Dock
// @name:pt-BR      Vitra Dock
// @description     Turns the native Windows 11 taskbar into a floating glass dock: one continuous background that follows the icons, macOS-like magnification without clipping, and options kept in sync with Windows
// @description:pt-BR Transforma a barra de tarefas nativa do Windows 11 em uma dock flutuante de vidro: fundo contínuo que acompanha os ícones, ampliação estilo macOS sem recortes e opções sincronizadas com o Windows
// @version         1.4.0
// @author          Murilo-Alexandre
// @github          https://github.com/Murilo-Alexandre
// @include         explorer.exe
// @include         SystemSettings.exe
// @include         chrome.exe
// @include         msedge.exe
// @include         msedgewebview2.exe
// @include         brave.exe
// @include         opera.exe
// @include         vivaldi.exe
// @include         thorium.exe
// @include         chromium.exe
// @include         claude.exe
// @include         ChatGPT.exe
// @include         Codex.exe
// @include         Spotify.exe
// @include         Discord.exe
// @include         slack.exe
// @include         Code.exe
// @include         VSCodium.exe
// @include         Cursor.exe
// @include         ms-teams.exe
// @include         WhatsApp.exe
// @include         GitHubDesktop.exe
// @include         Notion.exe
// @include         Figma.exe
// @include         obsidian.exe
// @include         steamwebhelper.exe
// @include         Docker Desktop.exe
// @architecture    x86-64
// @compilerOptions -lcomctl32 -lole32 -loleaut32 -lruntimeobject -lshlwapi -lshell32 -lgdi32 -ldwmapi -lshcore -luuid
// @license         GPL-3.0
// ==/WindhawkMod==

// ==WindhawkModReadme==
/*
# Vitra Dock

*Windows, reimagined.* Part of **Vitra**, a set of independent modules.

Turns the **native** Windows 11 taskbar into a floating dock. The buttons are
still the ones from Windows, so pinning, dragging, thumbnails, jump lists and
badges work as usual; the mod only takes care of the look, the arrangement and
the animations.

* Its own background, measured from the icons on the screen: never cut short,
  never too long.
* macOS-like magnification with extra room above the bar: nothing is clipped.
* The clock, the tray, Start, pinned apps and running indicators can be hidden.
* Works on every monitor, with rules per monitor.

## In sync with Windows
Auto-hide, monitors, alignment, search, task view and position are Windows'
own settings. With **"Follow Windows"** the mod just obeys *Settings ›
Personalization › Taskbar*. Any other value is written to Windows once; if you
change it in Windows later, the latest change wins. Windhawk doesn't let a mod
rewrite its own settings page, so the value shown there may differ from the one
in effect.

## Don't use together with
*Taskbar Dock Animation (Plus)*. With *Windows 11 Taskbar Styler*, choose the
background "Leave it to Windows or to a Taskbar Styler theme" to use its themes
and XAML styles.

## Português
Barra de tarefas nativa transformada em dock flutuante. Todas as opções têm
nome e descrição em português. Com "Seguir o Windows" vale o que está em
Configurações › Personalização › Barra de Tarefas; outro valor é gravado no
Windows uma vez, e depois vale a mudança mais recente.

## Credits
GPL-3.0. Blur brush from *Windows 11 Taskbar Styler* (m417z) and
*TranslucentTB*. Access to the taskbar's XAML by m417z and by *Mac Island &
Dock* (caliberda), which also inspired the taller window. The magnification
wave was inspired by *Taskbar Dock Animation* (Ph0en1x-dev) and *Plus*
(incconutwo). The default look is based on the *WindowGlass* theme.
*/
// ==/WindhawkModReadme==

// ==WindhawkModSettings==
/*
- appearance:
  - style: ""
    $name: Style
    $name:pt-BR: Estilo
    $description: "The style chosen in Vitra's app. It only says where the other options came from"
    $description:pt-BR: "O estilo escolhido no app do Vitra. Só diz de onde vieram as outras opções"
  - background: liquid
    $name: Background
    $name:pt-BR: Fundo
    $options:
    - glass: Glass (WindowGlass blur)
    - liquid: Liquid glass (clearer and more vivid)
    - transparent: Transparent
    - solid: Solid colour
    - native: Leave it to Windows or to a Taskbar Styler theme
    $options:pt-BR:
    - glass: Vidro (desfoque do WindowGlass)
    - liquid: Vidro líquido (mais transparente e vivo)
    - transparent: Transparente
    - solid: Cor sólida
    - native: Deixar com o Windows ou com um tema do Taskbar Styler
  - shape: together
    $name: Pieces
    $name:pt-BR: Peças
    $description: "One piece, or cut into several"
    $description:pt-BR: "Uma peça só, ou cortada em várias"
    $options:
    - together: One piece
    - groups: In groups
    - pieces: One for each icon
    $options:pt-BR:
    - together: Uma peça só
    - groups: Em grupos
    - pieces: Uma para cada ícone
  - gap: 6
    $name: Space between the pieces
    $name:pt-BR: Espaço entre as peças
    $description: "From 0 to 30"
    $description:pt-BR: "De 0 a 30"
  - color: ""
    $name: Background colour
    $name:pt-BR: Cor do fundo
    $description: "Hexadecimal, such as 1F1F1F. Empty: follows Windows' light or dark mode"
    $description:pt-BR: "Hexadecimal, como 1F1F1F. Vazio: acompanha o modo claro ou escuro do Windows"
  - color2: ""
    $name: Second colour
    $name:pt-BR: Segunda cor
    $description: "The background goes from the first colour, at the top, to this one. Empty: a single colour"
    $description:pt-BR: "O fundo vai da primeira cor, no alto, até esta. Vazio: uma cor só"
  - opacity: 70
    $name: Colour opacity (%)
    $name:pt-BR: Opacidade da cor (%)
  - blur: 5
    $name: Blur intensity
    $name:pt-BR: Intensidade do desfoque
    $description: From 0 to 60. The original WindowGlass uses 5
    $description:pt-BR: De 0 a 60. O WindowGlass original usa 5
  - saturation: 100
    $name: Saturation of what is behind (%)
    $name:pt-BR: Saturação do que está atrás (%)
    $description: Above 100 makes colours more vivid, as in Liquid Glass
    $description:pt-BR: Acima de 100 deixa as cores mais vivas, como no Liquid Glass
  - cornerRadius: 25
    $name: Corner radius
    $name:pt-BR: Arredondamento das extremidades
  - height: 44
    $name: Background height
    $name:pt-BR: Altura do fundo
  - padding: 8
    $name: Inner margin at the ends
    $name:pt-BR: Margem interna nas pontas
  - edgeDistance: 2
    $name: Distance from the screen edge
    $name:pt-BR: Distância da borda da tela
    $description: "0: touching the edge. Larger values: floating"
    $description:pt-BR: "0: encostada na borda. Valores maiores: flutuante"
  - minWidth: 0
    $name: Minimum background width
    $name:pt-BR: Largura mínima do fundo
    $description: "0: automatic, following the number of apps"
    $description:pt-BR: "0: automática, conforme a quantidade de aplicativos"
  - border: true
    $name: Thin outline
    $name:pt-BR: Contorno fino
  - borderColor: ""
    $name: Outline colour
    $name:pt-BR: Cor do contorno
    $description: "Hexadecimal, optionally with opacity first (80FFFFFF). Empty: the WindowGlass gradient"
    $description:pt-BR: "Hexadecimal, com opacidade opcional na frente (80FFFFFF). Vazio: o degradê do WindowGlass"
  - highlight: false
    $name: Light reflection at the top
    $name:pt-BR: Reflexo de luz na parte de cima
  $name: Appearance
  $name:pt-BR: Aparência
- icons:
  - size: 24
    $name: Icon size
    $name:pt-BR: Tamanho dos ícones
    $description: From 16 to 64
    $description:pt-BR: De 16 a 64
  - spacing: 20
    $name: Space between icons
    $name:pt-BR: Espaço entre os ícones
  - highRes: true
    $name: High resolution icons
    $name:pt-BR: Ícones em alta resolução
    $description: Uses the app's large icon, so it stays sharp when magnified
    $description:pt-BR: Usa a versão grande do ícone do aplicativo, para não ficar borrado ao ampliar
  - plate: true
    $name: Highlight behind the icon (active app and hover)
    $name:pt-BR: Realce atrás do ícone (aplicativo ativo e mouse em cima)
  - tile: none
    $name: Tile behind each icon
    $name:pt-BR: Azulejo atrás de cada ícone
    $options:
    - none: None
    - solid: Solid color
    - glass: Glass
    $options:pt-BR:
    - none: Nenhum
    - solid: Cor sólida
    - glass: Vidro
  - tileColor: ""
    $name: Color of the tile
    $name:pt-BR: Cor do azulejo
    $description: "Hexadecimal. Empty: follows Windows' light or dark mode"
    $description:pt-BR: "Hexadecimal. Vazio: acompanha o modo claro ou escuro do Windows"
  - tileOpacity: 60
    $name: Opacity of the tile (%)
    $name:pt-BR: Opacidade do azulejo (%)
  - tileCorners: 40
    $name: Rounded corners of the tile (%)
    $name:pt-BR: Cantos arredondados do azulejo (%)
    $description: "0: square; 100: round"
    $description:pt-BR: "0: quadrado; 100: redondo"
  - tileSize: 7
    $name: Room of the tile around the icon
    $name:pt-BR: Folga do azulejo em volta do ícone
    $description: "From 0 to 16"
    $description:pt-BR: "De 0 a 16"
  $name: Icons
  $name:pt-BR: Ícones
- elements:
  - apps: all
    $name: Apps
    $name:pt-BR: Aplicativos
    $options:
    - all: Pinned and running
    - running: Running only
    $options:pt-BR:
    - all: Fixados e abertos
    - running: Somente os abertos
  - start: true
    $name: Start button
    $name:pt-BR: Botão Iniciar
  - search: windows
    $name: Search
    $name:pt-BR: Pesquisa
    $options:
    - windows: Follow Windows
    - hidden: Hidden
    - icon: Icon only
    - box: Search box
    - label: Icon and label
    $options:pt-BR:
    - windows: Seguir o Windows
    - hidden: Oculta
    - icon: Somente o ícone
    - box: Caixa de pesquisa
    - label: Ícone e rótulo
  - taskView: windows
    $name: Task view
    $name:pt-BR: Visão de tarefas
    $options:
    - windows: Follow Windows
    - show: Show
    - hide: Hide
    $options:pt-BR:
    - windows: Seguir o Windows
    - show: Mostrar
    - hide: Ocultar
  - widgets: windows
    $name: Widgets and weather
    $name:pt-BR: Widgets e clima
    $description: "Hidden only in the bar: Windows lets no program change its own option. Turned on there, it comes back"
    $description:pt-BR: "Oculto só na barra: o Windows não deixa nenhum programa mudar a opção dele. Ligado lá, volta a aparecer"
    $options:
    - windows: Follow Windows
    - hide: Hide
    $options:pt-BR:
    - windows: Seguir o Windows
    - hide: Ocultar
  - resume: windows
    $name: Resume from the phone
    $name:pt-BR: Continuar do celular
    $description: "The button of what was open on the phone, in the Windows that has it"
    $description:pt-BR: "O botão do que estava aberto no celular, no Windows que tem isso"
    $options:
    - windows: Follow Windows
    - hide: Hide
    $options:pt-BR:
    - windows: Seguir o Windows
    - hide: Ocultar
  - clock: false
    $name: Clock
    $name:pt-BR: Relógio
    $description: "The same as Windows' own option, in Settings > Time & language > Date & time"
    $description:pt-BR: "A mesma opção do Windows, em Configurações > Hora e idioma > Data e hora"
  - tray: false
    $name: System tray (icons, network, sound, battery)
    $name:pt-BR: Bandeja do sistema (ícones, rede, som, bateria)
  - indicators: true
    $name: Running indicators
    $name:pt-BR: Indicadores de aplicativos em execução
  - mark: windows
    $name: Style of the indicator
    $name:pt-BR: Estilo do indicador
    $description: "How the open apps are marked"
    $description:pt-BR: "Como os aplicativos abertos são marcados"
    $options:
    - windows: Windows' own
    - dot: Dot
    - line: Line
    - wide: Wide line
    - top: Line above
    - outline: Outline
    - fill: Filled
    $options:pt-BR:
    - windows: Do Windows
    - dot: Ponto
    - line: Traço
    - wide: Traço largo
    - top: Traço em cima
    - outline: Contorno
    - fill: Preenchido
  - markSize: 100
    $name: Size of the indicator (%)
    $name:pt-BR: Tamanho do indicador (%)
    $description: "From 50 to 250"
    $description:pt-BR: "De 50 a 250"
  - markColor: ""
    $name: Color of the indicator
    $name:pt-BR: Cor do indicador
    $description: "Of the app in use. Empty: Windows' accent color"
    $description:pt-BR: "Do aplicativo em uso. Vazio: a cor de destaque do Windows"
  - othersColor: ""
    $name: Color of the others
    $name:pt-BR: Cor dos outros
    $description: "Of the other open apps. Empty: a soft gray"
    $description:pt-BR: "Dos outros aplicativos abertos. Vazio: um cinza suave"
  $name: Apps and elements
  $name:pt-BR: Aplicativos e elementos
- animation:
  - enabled: true
    $name: Magnify icons on hover
    $name:pt-BR: Ampliar ícones ao passar o mouse
  - motion: zoom
    $name: What the icons do
    $name:pt-BR: O que os ícones fazem
    $options:
    - zoom: Grow
    - lift: Jump, at the same size
    - fan: Open like a fan
    $options:pt-BR:
    - zoom: Crescem
    - lift: Saltam, no mesmo tamanho
    - fan: Abrem em leque
  - light: 0
    $name: Light that follows the mouse (%)
    $name:pt-BR: Luz que acompanha o mouse (%)
    $description: "From 0 to 100"
    $description:pt-BR: "De 0 a 100"
  - breathe: false
    $name: The icon under the mouse breathes
    $name:pt-BR: O ícone sob o mouse respira
  - launch: none
    $name: When an app opens
    $name:pt-BR: Quando um aplicativo abre
    $options:
    - none: Nothing
    - bounce: Its icon bounces
    - pulse: Its icon pulses
    $options:pt-BR:
    - none: Nada
    - bounce: O ícone quica
    - pulse: O ícone pulsa
  - scale: 160
    $name: Maximum magnification (%)
    $name:pt-BR: Ampliação máxima (%)
    $description: From 100 to 250
    $description:pt-BR: De 100 a 250
  - radius: 110
    $name: Reach over the neighbours
    $name:pt-BR: Raio de influência nos vizinhos
  - curve: smooth
    $name: Curve
    $name:pt-BR: Curva
    $options:
    - smooth: Smooth (macOS)
    - linear: Linear
    - sharp: Sharp
    $options:pt-BR:
    - smooth: Suave (macOS)
    - linear: Linear
    - sharp: Acentuada
  - spread: 100
    $name: How far the neighbours move away (%)
    $name:pt-BR: Afastamento dos vizinhos (%)
    $description: "100: icons never overlap"
    $description:pt-BR: "100: os ícones nunca se sobrepõem"
  - speed: 16
    $name: Speed
    $name:pt-BR: Velocidade
    $description: "From 4 to 40. Lower: softer. Higher: more immediate"
    $description:pt-BR: "De 4 a 40. Menor: mais suave. Maior: mais imediato"
  - reflow: true
    $name: Animate apps coming in and moving
    $name:pt-BR: Animar a entrada de aplicativos e o reposicionamento
  $name: Animations
  $name:pt-BR: Animações
- liquid:
  - enabled: true
    $name: The glass follows the icons
    $name:pt-BR: O vidro acompanha os ícones
    $description: The background bulges like elastic glass around the magnified icons. Off, it keeps the traditional flat shape
    $description:pt-BR: O fundo se deforma como vidro elástico em volta dos ícones ampliados. Desligado, mantém o formato tradicional
  - intensity: 100
    $name: Deformation intensity (%)
    $name:pt-BR: Intensidade da deformação (%)
    $description: "How much glass there is around the magnified icon, from 0 to 200. Icons never leave the glass"
    $description:pt-BR: "Quanto vidro sobra em volta do ícone ampliado, de 0 a 200. Os ícones nunca saem do vidro"
  - reach: 100
    $name: Width of the wave
    $name:pt-BR: Alcance horizontal da onda
    $description: From 40 to 400
    $description:pt-BR: De 40 a 400
  - speed: 16
    $name: Speed of the wave
    $name:pt-BR: Velocidade da onda
    $description: From 4 to 40
    $description:pt-BR: De 4 a 40
  - elasticity: 35
    $name: Elasticity (%)
    $name:pt-BR: Elasticidade (%)
    $description: "0: no bounce. 100: very springy"
    $description:pt-BR: "0: sem balanço. 100: bem elástico"
  $name: Liquid glass wave
  $name:pt-BR: Onda de vidro líquido
- line:
  - open: mouse
    $name: Opens the taskbar
    $name:pt-BR: Como a barra abre
    $description: "With a click, passing the mouse by the edge no longer brings the taskbar. Needs the thin line on"
    $description:pt-BR: "Com um clique, passar o mouse na borda deixa de trazer a barra. Precisa da listra ligada"
    $options:
    - mouse: Passing the mouse over the line
    - click: Clicking the line
    $options:pt-BR:
    - mouse: Ao passar o mouse na listra
    - click: Ao clicar na listra
  - length: 10
    $name: Length (%)
    $name:pt-BR: Comprimento (%)
    $description: "From 0 to 100. 0: a dot; 100: as long as the open bar"
    $description:pt-BR: "De 0 a 100. 0: um pontinho; 100: o tamanho da barra aberta"
  - thickness: 5
    $name: Thickness (px)
    $name:pt-BR: Grossura (px)
    $description: From 2 to 20
    $description:pt-BR: De 2 a 20
  - corners: 100
    $name: Roundness (%)
    $name:pt-BR: Arredondamento (%)
    $description: "From 0 to 100. 0: square corners; 100: round ends"
    $description:pt-BR: "De 0 a 100. 0: cantos retos; 100: pontas redondas"
  - color: ""
    $name: Colour
    $name:pt-BR: Cor
    $description: "Hexadecimal, such as 2F6BFF. Empty: a light gray, seen over dark and light"
    $description:pt-BR: "Hexadecimal, como 2F6BFF. Vazio: um cinza claro, visível sobre o escuro e o claro"
  - opacity: 100
    $name: Opacity (%)
    $name:pt-BR: Opacidade (%)
    $description: From 0 to 100. Less is more see-through
    $description:pt-BR: De 0 a 100. Quanto menos, mais transparente
  $name: Line of the hidden bar
  $name:pt-BR: Listra da barra oculta
- behavior:
  - hiding: windows
    $name: Hiding
    $name:pt-BR: Ocultação
    $options:
    - windows: Follow Windows
    - always: Always visible
    - auto: Hide automatically
    - permanent: Always hidden
    $options:pt-BR:
    - windows: Seguir o Windows
    - always: Sempre visível
    - auto: Ocultar automaticamente
    - permanent: Oculta permanentemente
  - line: true
    $name: Thin line while hidden
    $name:pt-BR: Listra enquanto oculta
    $description: "Shows where the taskbar is. Drag it to another edge of the screen to take the taskbar there"
    $description:pt-BR: "Mostra onde a barra está. Arraste para outra borda da tela para levar a barra até lá"
  - showDelay: 50
    $name: Delay before showing (ms)
    $name:pt-BR: Espera para aparecer (ms)
  - hideDelay: 400
    $name: Delay before hiding (ms)
    $name:pt-BR: Espera para desaparecer (ms)
  - showDuration: 220
    $name: Show duration (ms)
    $name:pt-BR: Duração ao aparecer (ms)
  - hideDuration: 200
    $name: Hide duration (ms)
    $name:pt-BR: Duração ao desaparecer (ms)
  - position: windows
    $name: Taskbar position
    $name:pt-BR: Posição da barra
    $description: Uses Windows' own position setting, on the Windows versions that have it
    $description:pt-BR: Usa a posição nativa do Windows, nas versões que a oferecem
    $options:
    - windows: Follow Windows
    - bottom: Bottom
    - top: Top
    - left: Left
    - right: Right
    $options:pt-BR:
    - windows: Seguir o Windows
    - bottom: Inferior
    - top: Superior
    - left: Esquerda
    - right: Direita
  - alignment: windows
    $name: Alignment
    $name:pt-BR: Alinhamento
    $options:
    - windows: Follow Windows
    - center: Centre
    - start: Start (left or top)
    - end: End (right or bottom)
    $options:pt-BR:
    - windows: Seguir o Windows
    - center: Centro
    - start: Início (esquerda ou topo)
    - end: Fim (direita ou embaixo)
  - clickThrough: true
    $name: The empty area beside the taskbar lets clicks through
    $name:pt-BR: A área vazia ao lado da barra deixa o clique passar
  $name: Behaviour
  $name:pt-BR: Comportamento
- windows:
  - badges: windows
    $name: Badges on the icons
    $name:pt-BR: Selos de notificação nos ícones
    $options:
    - windows: Follow Windows
    - show: Show
    - hide: Hide
    $options:pt-BR:
    - windows: Seguir o Windows
    - show: Mostrar
    - hide: Ocultar
  - flashing: windows
    $name: Flash the icon of an app that asks for attention
    $name:pt-BR: Piscar o ícone do aplicativo que pede atenção
    $options:
    - windows: Follow Windows
    - on: Yes
    - off: No
    $options:pt-BR:
    - windows: Seguir o Windows
    - on: Sim
    - off: Não
  - showDesktop: windows
    $name: Show desktop at the taskbar's corner
    $name:pt-BR: Mostrar área de trabalho no canto da barra
    $options:
    - windows: Follow Windows
    - show: Show
    - hide: Hide
    $options:pt-BR:
    - windows: Seguir o Windows
    - show: Mostrar
    - hide: Ocultar
  - combine: windows
    $name: Combine the buttons
    $name:pt-BR: Combinar os botões
    $options:
    - windows: Follow Windows
    - always: Always combine, no labels
    - full: When the taskbar is full
    - never: Never combine
    $options:pt-BR:
    - windows: Seguir o Windows
    - always: Sempre combinar, sem rótulos
    - full: Quando a barra estiver cheia
    - never: Nunca combinar
  - combineOthers: windows
    $name: Combine the buttons on the other monitors
    $name:pt-BR: Combinar os botões nos outros monitores
    $options:
    - windows: Follow Windows
    - always: Always combine, no labels
    - full: When the taskbar is full
    - never: Never combine
    $options:pt-BR:
    - windows: Seguir o Windows
    - always: Sempre combinar, sem rótulos
    - full: Quando a barra estiver cheia
    - never: Nunca combinar
  $name: Windows' own options
  $name:pt-BR: Opções do próprio Windows
- monitors:
  - show: windows
    $name: Where to show the taskbar
    $name:pt-BR: Onde mostrar a barra
    $options:
    - windows: Follow Windows
    - all: On every monitor
    - primary: Only on the main one
    $options:pt-BR:
    - windows: Seguir o Windows
    - all: Em todos os monitores
    - primary: Somente no principal
  - buttons: windows
    $name: Buttons of open apps
    $name:pt-BR: Botões dos aplicativos abertos
    $options:
    - windows: Follow Windows
    - all: On every taskbar
    - primaryAndCurrent: On the main one and where the window is
    - current: Only where the window is
    $options:pt-BR:
    - windows: Seguir o Windows
    - all: Em todas as barras
    - primaryAndCurrent: Na principal e na barra onde a janela está
    - current: Somente na barra onde a janela está
  - rules:
    - - monitor: ""
        $name: Monitor
        $name:pt-BR: Monitor
        $description: '"primary", "secondary" or part of the name, such as DISPLAY1'
        $description:pt-BR: '"primary" (principal), "secondary" (secundário) ou parte do nome, como DISPLAY1'
      - mode: hide
        $name: What to do
        $name:pt-BR: O que fazer
        $options:
        - hide: Hide these apps
        - only: Show only these apps
        - noBar: Don't show the taskbar on this monitor
        $options:pt-BR:
        - hide: Ocultar estes aplicativos
        - only: Mostrar somente estes aplicativos
        - noBar: Não mostrar a barra neste monitor
      - apps: ""
        $name: Apps
        $name:pt-BR: Aplicativos
        $description: "Separated by commas; part of the name or of the identifier, such as Chrome, Spotify"
        $description:pt-BR: "Separados por vírgula; parte do nome ou do identificador, como Chrome, Spotify"
    $name: Rules per monitor
    $name:pt-BR: Regras por monitor
  $name: Monitors
  $name:pt-BR: Monitores
*/
// ==/WindhawkModSettings==

#include <windhawk_utils.h>

#include <initguid.h>

#include <commctrl.h>
#include <d2d1_1.h>
#include <dwmapi.h>
#include <roapi.h>
#include <winstring.h>
#include <shellapi.h>
#include <shellscalingapi.h>
#include <shlobj.h>
#include <windows.graphics.effects.h>

#include <algorithm>
#include <atomic>
#include <cmath>
#include <list>
#include <map>
#include <mutex>
#include <optional>
#include <string>
#include <vector>

#undef GetCurrentTime

#include <winrt/Windows.ApplicationModel.Core.h>
#include <winrt/Windows.Foundation.Collections.h>
#include <winrt/Windows.Foundation.h>
#include <winrt/Windows.Foundation.Numerics.h>
#include <winrt/Windows.Graphics.Effects.h>
#include <winrt/Windows.Graphics.h>
#include <winrt/Windows.Storage.Streams.h>
#include <winrt/Windows.System.h>
#include <winrt/Windows.UI.Composition.h>
#include <winrt/Windows.UI.Core.h>
#include <winrt/Windows.UI.Xaml.Automation.h>
#include <winrt/Windows.UI.Xaml.Controls.h>
#include <winrt/Windows.UI.Xaml.Hosting.h>
#include <winrt/Windows.UI.Xaml.Input.h>
#include <winrt/Windows.UI.Xaml.Media.Imaging.h>
#include <winrt/Windows.UI.Xaml.Media.h>
#include <winrt/Windows.UI.Xaml.Shapes.h>
#include <winrt/Windows.UI.Xaml.h>

using namespace winrt::Windows::UI::Xaml;
namespace wf = winrt::Windows::Foundation;
namespace wge = winrt::Windows::Graphics::Effects;
namespace wuc = winrt::Windows::UI::Composition;
namespace awge = ABI::Windows::Graphics::Effects;
using winrt::Windows::UI::Color;

#ifdef DEV_LOG
void DevLog(PCWSTR fmt, ...) {
    static FILE* f = _wfsopen(DEV_DIR L"vitra-dock.log", L"a, ccs=UTF-8", 0x40);
    if (!f) return;
    va_list a; va_start(a, fmt);
    fwprintf(f, L"%llu ", GetTickCount64() % 10000000);
    vfwprintf(f, fmt, a); fputwc(L'\n', f); fflush(f); va_end(a);
}
#define Log(...) DevLog(__VA_ARGS__)
#else
#define Log(...) Wh_Log(__VA_ARGS__)
#endif

////////////////////////////////////////////////////////////////////////////////
// Composition effects, from Windows 11 Taskbar Styler (m417z, GPL-3.0), which
// copied them from TranslucentTB (GPL-3.0).
// Blur background implementation, copied from TranslucentTB.
////////////////////////////////////////////////////////////////////////////////
// clang-format off
template <> inline constexpr winrt::guid winrt::impl::guid_v<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>{
    winrt::impl::guid_v<winrt::Windows::Foundation::IPropertyValue>
};

typedef enum MY_D2D1_GAUSSIANBLUR_OPTIMIZATION
{
    MY_D2D1_GAUSSIANBLUR_OPTIMIZATION_SPEED = 0,
    MY_D2D1_GAUSSIANBLUR_OPTIMIZATION_BALANCED = 1,
    MY_D2D1_GAUSSIANBLUR_OPTIMIZATION_QUALITY = 2,
    MY_D2D1_GAUSSIANBLUR_OPTIMIZATION_FORCE_DWORD = 0xffffffff

} MY_D2D1_GAUSSIANBLUR_OPTIMIZATION;


////////////////////////////////////////////////////////////////////////////////
// windows.graphics.effects.interop.h
#ifndef BUILD_WINDOWS
namespace ABI {
#endif
namespace Windows {
namespace Graphics {
namespace Effects {

typedef interface IGraphicsEffectSource                         IGraphicsEffectSource;
typedef interface IGraphicsEffectD2D1Interop                    IGraphicsEffectD2D1Interop;


typedef enum GRAPHICS_EFFECT_PROPERTY_MAPPING
{
    GRAPHICS_EFFECT_PROPERTY_MAPPING_UNKNOWN,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_VECTORX,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_VECTORY,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_VECTORZ,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_VECTORW,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_RECT_TO_VECTOR4,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_RADIANS_TO_DEGREES,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_COLORMATRIX_ALPHA_MODE,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_COLOR_TO_VECTOR3,
    GRAPHICS_EFFECT_PROPERTY_MAPPING_COLOR_TO_VECTOR4
} GRAPHICS_EFFECT_PROPERTY_MAPPING;

//+-----------------------------------------------------------------------------
//
//  Interface:
//      IGraphicsEffectD2D1Interop
//
//  Synopsis:
//      An interface providing a Interop counterpart to IGraphicsEffect
//      and allowing for metadata queries.
//
//------------------------------------------------------------------------------

#undef INTERFACE
#define INTERFACE IGraphicsEffectD2D1Interop
DECLARE_INTERFACE_IID_(IGraphicsEffectD2D1Interop, IUnknown, "2FC57384-A068-44D7-A331-30982FCF7177")
{
    STDMETHOD(GetEffectId)(
        _Out_ GUID * id
        ) PURE;

    STDMETHOD(GetNamedPropertyMapping)(
        LPCWSTR name,
        _Out_ UINT * index,
        _Out_ GRAPHICS_EFFECT_PROPERTY_MAPPING * mapping
        ) PURE;

    STDMETHOD(GetPropertyCount)(
        _Out_ UINT * count
        ) PURE;

    STDMETHOD(GetProperty)(
        UINT index,
        _Outptr_ winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue> ** value
        ) PURE;

    STDMETHOD(GetSource)(
        UINT index,
        _Outptr_ IGraphicsEffectSource ** source
        ) PURE;

    STDMETHOD(GetSourceCount)(
        _Out_ UINT * count
        ) PURE;
};


} // namespace Effects
} // namespace Graphics
} // namespace Windows
#ifndef BUILD_WINDOWS
} // namespace ABI
#endif

template <> inline constexpr winrt::guid winrt::impl::guid_v<ABI::Windows::Graphics::Effects::IGraphicsEffectD2D1Interop>{
    0x2FC57384, 0xA068, 0x44D7, { 0xA3, 0x31, 0x30, 0x98, 0x2F, 0xCF, 0x71, 0x77 }
};


////////////////////////////////////////////////////////////////////////////////
// CompositeEffect.h
struct CompositeEffect : winrt::implements<CompositeEffect, wge::IGraphicsEffect, wge::IGraphicsEffectSource, awge::IGraphicsEffectD2D1Interop>
{
public:
    // IGraphicsEffectD2D1Interop
    HRESULT STDMETHODCALLTYPE GetEffectId(GUID* id) noexcept override;
    HRESULT STDMETHODCALLTYPE GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept override;
    HRESULT STDMETHODCALLTYPE GetPropertyCount(UINT* count) noexcept override;
    HRESULT STDMETHODCALLTYPE GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSourceCount(UINT* count) noexcept override;

    // IGraphicsEffect
    winrt::hstring Name();
    void Name(winrt::hstring name);

    std::vector<wge::IGraphicsEffectSource> Sources;
    D2D1_COMPOSITE_MODE Mode = D2D1_COMPOSITE_MODE_SOURCE_OVER;
private:
    winrt::hstring m_name = L"CompositeEffect";
};

////////////////////////////////////////////////////////////////////////////////
// CompositeEffect.cpp
HRESULT CompositeEffect::GetEffectId(GUID* id) noexcept
{
    if (id == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *id = CLSID_D2D1Composite;
    return S_OK;
}

HRESULT CompositeEffect::GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept
{
    if (index == nullptr || mapping == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    const std::wstring_view nameView(name);
    if (nameView == L"Mode")
    {
        *index = D2D1_COMPOSITE_PROP_MODE;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    return E_INVALIDARG;
}

HRESULT CompositeEffect::GetPropertyCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = 1;
    return S_OK;
}

HRESULT CompositeEffect::GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept try
{
    if (value == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    switch (index)
    {
        case D2D1_COMPOSITE_PROP_MODE:
            *value = wf::PropertyValue::CreateUInt32((UINT32)Mode).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        default:
            return E_BOUNDS;
    }

    return S_OK;
}
catch (...)
{
    return winrt::to_hresult();
}

HRESULT CompositeEffect::GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept try
{
    if (source == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    winrt::copy_to_abi(Sources.at(index), *reinterpret_cast<void**>(source));
    return S_OK;
}
catch (...)
{
    return winrt::to_hresult();
}

HRESULT CompositeEffect::GetSourceCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = static_cast<UINT>(Sources.size());
    return S_OK;
}

winrt::hstring CompositeEffect::Name()
{
    return m_name;
}

void CompositeEffect::Name(winrt::hstring name)
{
    m_name = name;
}

////////////////////////////////////////////////////////////////////////////////
// FloodEffect.h
struct FloodEffect : winrt::implements<FloodEffect, wge::IGraphicsEffect, wge::IGraphicsEffectSource, awge::IGraphicsEffectD2D1Interop>
{
public:
    // IGraphicsEffectD2D1Interop
    HRESULT STDMETHODCALLTYPE GetEffectId(GUID* id) noexcept override;
    HRESULT STDMETHODCALLTYPE GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept override;
    HRESULT STDMETHODCALLTYPE GetPropertyCount(UINT* count) noexcept override;
    HRESULT STDMETHODCALLTYPE GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSourceCount(UINT* count) noexcept override;

    // IGraphicsEffect
    winrt::hstring Name();
    void Name(winrt::hstring name);

    winrt::Windows::UI::Color Color{};
private:
    winrt::hstring m_name = L"FloodEffect";
};

////////////////////////////////////////////////////////////////////////////////
// FloodEffect.cpp
HRESULT FloodEffect::GetEffectId(GUID* id) noexcept
{
    if (id == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *id = CLSID_D2D1Flood;
    return S_OK;
}

HRESULT FloodEffect::GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept
{
    if (index == nullptr || mapping == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    const std::wstring_view nameView(name);
    if (nameView == L"Color")
    {
        *index = D2D1_FLOOD_PROP_COLOR;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    return E_INVALIDARG;
}

HRESULT FloodEffect::GetPropertyCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = 1;
    return S_OK;
}

HRESULT FloodEffect::GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept try
{
    if (value == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    switch (index)
    {
        case D2D1_FLOOD_PROP_COLOR:
            *value = wf::PropertyValue::CreateSingleArray({
                Color.R / 255.0f,
                Color.G / 255.0f,
                Color.B / 255.0f,
                Color.A / 255.0f,
            }).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        default:
            return E_BOUNDS;
    }

    return S_OK;
}
catch (...)
{
    return winrt::to_hresult();
}

HRESULT FloodEffect::GetSource(UINT, awge::IGraphicsEffectSource** source) noexcept
{
    if (source == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    return E_BOUNDS;
}

HRESULT FloodEffect::GetSourceCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = 0;
    return S_OK;
}

winrt::hstring FloodEffect::Name()
{
    return m_name;
}

void FloodEffect::Name(winrt::hstring name)
{
    m_name = name;
}

////////////////////////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////
// GaussianBlurEffect.h
struct GaussianBlurEffect : winrt::implements<GaussianBlurEffect, wge::IGraphicsEffect, wge::IGraphicsEffectSource, awge::IGraphicsEffectD2D1Interop>
{
public:
    // IGraphicsEffectD2D1Interop
    HRESULT STDMETHODCALLTYPE GetEffectId(GUID* id) noexcept override;
    HRESULT STDMETHODCALLTYPE GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept override;
    HRESULT STDMETHODCALLTYPE GetPropertyCount(UINT* count) noexcept override;
    HRESULT STDMETHODCALLTYPE GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSourceCount(UINT* count) noexcept override;

    // IGraphicsEffect
    winrt::hstring Name();
    void Name(winrt::hstring name);

    wge::IGraphicsEffectSource Source;

    float BlurAmount = 3.0f;
    MY_D2D1_GAUSSIANBLUR_OPTIMIZATION Optimization = MY_D2D1_GAUSSIANBLUR_OPTIMIZATION_BALANCED;
    D2D1_BORDER_MODE BorderMode = D2D1_BORDER_MODE_SOFT;
private:
    winrt::hstring m_name = L"GaussianBlurEffect";
};

////////////////////////////////////////////////////////////////////////////////
// GaussianBlurEffect.cpp
HRESULT GaussianBlurEffect::GetEffectId(GUID* id) noexcept
{
    if (id == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *id = CLSID_D2D1GaussianBlur;
    return S_OK;
}

HRESULT GaussianBlurEffect::GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept
{
    if (index == nullptr || mapping == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    const std::wstring_view nameView(name);
    if (nameView == L"BlurAmount")
    {
        *index = D2D1_GAUSSIANBLUR_PROP_STANDARD_DEVIATION;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }
    else if (nameView == L"Optimization")
    {
        *index = D2D1_GAUSSIANBLUR_PROP_OPTIMIZATION;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }
    else if (nameView == L"BorderMode")
    {
        *index = D2D1_GAUSSIANBLUR_PROP_BORDER_MODE;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    return E_INVALIDARG;
}

HRESULT GaussianBlurEffect::GetPropertyCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = 3;
    return S_OK;
}

HRESULT GaussianBlurEffect::GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept try
{
    if (value == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    switch (index)
    {
        case D2D1_GAUSSIANBLUR_PROP_STANDARD_DEVIATION:
            *value = wf::PropertyValue::CreateSingle(BlurAmount).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        case D2D1_GAUSSIANBLUR_PROP_OPTIMIZATION:
            *value = wf::PropertyValue::CreateUInt32((UINT32)Optimization).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        case D2D1_GAUSSIANBLUR_PROP_BORDER_MODE:
            *value = wf::PropertyValue::CreateUInt32((UINT32)BorderMode).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        default:
            return E_BOUNDS;
    }

    return S_OK;
}
catch (...)
{
    return winrt::to_hresult();
}

HRESULT GaussianBlurEffect::GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept
{
    if (source == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    if (index == 0)
    {
        winrt::copy_to_abi(Source, *reinterpret_cast<void**>(source));
        return S_OK;
    }
    else
    {
        return E_BOUNDS;
    }
}

HRESULT GaussianBlurEffect::GetSourceCount(UINT* count) noexcept
{
    if (count == nullptr) [[unlikely]]
    {
        return E_INVALIDARG;
    }

    *count = 1;
    return S_OK;
}

winrt::hstring GaussianBlurEffect::Name()
{
    return m_name;
}

void GaussianBlurEffect::Name(winrt::hstring name)
{
    m_name = name;
}

////////////////////////////////////////////////////////////////////////////////
// ColorMatrixEffect.h
struct ColorMatrixEffect : winrt::implements<ColorMatrixEffect, wge::IGraphicsEffect, wge::IGraphicsEffectSource, awge::IGraphicsEffectD2D1Interop>
{
public:
    // IGraphicsEffectD2D1Interop
    HRESULT STDMETHODCALLTYPE GetEffectId(GUID* id) noexcept override;
    HRESULT STDMETHODCALLTYPE GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept override;
    HRESULT STDMETHODCALLTYPE GetPropertyCount(UINT* count) noexcept override;
    HRESULT STDMETHODCALLTYPE GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept override;
    HRESULT STDMETHODCALLTYPE GetSourceCount(UINT* count) noexcept override;

    // IGraphicsEffect
    winrt::hstring Name();
    void Name(winrt::hstring name);

    wge::IGraphicsEffectSource Source{nullptr};

    // D2D1_MATRIX_5X4_F: 5 rows x 4 columns (20 floats), initialized to identity.
    float Matrix[20] = {
        1, 0, 0, 0,
        0, 1, 0, 0,
        0, 0, 1, 0,
        0, 0, 0, 1,
        0, 0, 0, 0,
    };

    uint32_t AlphaMode = D2D1_COLORMATRIX_ALPHA_MODE_PREMULTIPLIED;
    bool ClampOutput = false;
private:
    winrt::hstring m_name = L"ColorMatrixEffect";
};

////////////////////////////////////////////////////////////////////////////////
// ColorMatrixEffect.cpp
HRESULT ColorMatrixEffect::GetEffectId(GUID* id) noexcept
{
    if (!id)
    {
        return E_INVALIDARG;
    }

    *id = CLSID_D2D1ColorMatrix;
    return S_OK;
}

HRESULT ColorMatrixEffect::GetNamedPropertyMapping(LPCWSTR name, UINT* index, awge::GRAPHICS_EFFECT_PROPERTY_MAPPING* mapping) noexcept
{
    if (!index || !mapping)
    {
        return E_INVALIDARG;
    }

    const std::wstring_view nameView(name);
    if (nameView == L"ColorMatrix")
    {
        *index = D2D1_COLORMATRIX_PROP_COLOR_MATRIX;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    if (nameView == L"AlphaMode")
    {
        *index = D2D1_COLORMATRIX_PROP_ALPHA_MODE;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    if (nameView == L"ClampOutput")
    {
        *index = D2D1_COLORMATRIX_PROP_CLAMP_OUTPUT;
        *mapping = awge::GRAPHICS_EFFECT_PROPERTY_MAPPING_DIRECT;

        return S_OK;
    }

    return E_INVALIDARG;
}

HRESULT ColorMatrixEffect::GetPropertyCount(UINT* count) noexcept
{
    if (!count)
    {
        return E_INVALIDARG;
    }

    *count = 3;
    return S_OK;
}

HRESULT ColorMatrixEffect::GetProperty(UINT index, winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>** value) noexcept try
{
    if (!value)
    {
        return E_INVALIDARG;
    }

    switch (index)
    {
        case D2D1_COLORMATRIX_PROP_COLOR_MATRIX:
            *value = wf::PropertyValue::CreateSingleArray(
                winrt::array_view<const float>(Matrix, Matrix + 20)
            ).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        case D2D1_COLORMATRIX_PROP_ALPHA_MODE:
            *value = wf::PropertyValue::CreateUInt32(AlphaMode).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        case D2D1_COLORMATRIX_PROP_CLAMP_OUTPUT:
            *value = wf::PropertyValue::CreateBoolean(ClampOutput).as<winrt::impl::abi_t<winrt::Windows::Foundation::IPropertyValue>>().detach();
            break;

        default:
            return E_BOUNDS;
    }

    return S_OK;
}
catch (...)
{
    return winrt::to_hresult();
}

HRESULT ColorMatrixEffect::GetSource(UINT index, awge::IGraphicsEffectSource** source) noexcept
{
    if (!source)
    {
        return E_INVALIDARG;
    }

    if (index == 0 && Source)
    {
        winrt::copy_to_abi(Source, *reinterpret_cast<void**>(source));
        return S_OK;
    }

    return E_BOUNDS;
}

HRESULT ColorMatrixEffect::GetSourceCount(UINT* count) noexcept
{
    if (!count)
    {
        return E_INVALIDARG;
    }

    *count = 1;
    return S_OK;
}

winrt::hstring ColorMatrixEffect::Name()
{
    return m_name;
}

void ColorMatrixEffect::Name(winrt::hstring name)
{
    m_name = name;
}

// clang-format on

////////////////////////////////////////////////////////////////////////////////
// Settings. The Vitra app stores a value per user in HKCU, applied live and
// without elevation; it takes precedence over the value in Windhawk until that
// one is changed in Windhawk again: the latest change wins.

#define VITRA_KEY L"Software\\Vitra\\Dock"
[[clang::no_destroy]] std::map<std::wstring, std::wstring> g_windhawkValues;
[[clang::no_destroy]] std::mutex g_cfgMutex;

bool UserValue(const std::wstring& name, std::wstring* out) {
    WCHAR buf[2048];
    DWORD size = sizeof(buf);
    if (RegGetValue(HKEY_CURRENT_USER, VITRA_KEY, name.c_str(), RRF_RT_REG_SZ, nullptr, buf, &size)) return false;
    *out = buf;
    return true;
}

std::wstring CfgStr(const std::wstring& name) {
    std::wstring own = WindhawkUtils::StringSetting(Wh_GetStringSetting(L"%s", name.c_str())).get(), user;
    std::lock_guard lock(g_cfgMutex);
    g_windhawkValues[name] = own;
    return UserValue(name, &user) ? user : own;
}

int CfgInt(const std::wstring& name) {
    int own = Wh_GetIntSetting(L"%s", name.c_str());
    std::wstring user;
    std::lock_guard lock(g_cfgMutex);
    g_windhawkValues[name] = L"#" + std::to_wstring(own);
    return UserValue(name, &user) ? _wtoi(user.c_str()) : own;
}

void ForgetUserValuesChangedInWindhawk() {
    std::lock_guard lock(g_cfgMutex);
    for (auto& [name, old] : g_windhawkValues) {
        std::wstring now = !old.empty() && old[0] == L'#'
            ? L"#" + std::to_wstring(Wh_GetIntSetting(L"%s", name.c_str()))
            : std::wstring(WindhawkUtils::StringSetting(Wh_GetStringSetting(L"%s", name.c_str())).get());
        if (now != old) RegDeleteKeyValue(HKEY_CURRENT_USER, VITRA_KEY, name.c_str());
    }
}

HANDLE g_watchStop, g_watchThread;
void SettingsChanged();
// When Windows starts, the mod is there before the taskbar, and the taskbar
// before its buttons: it is applied again and again until it takes hold.
std::atomic<bool> g_attached;
void TryAgain();

void FollowNativeSettings();

// Auto-hiding: the taskbar only writes it later, so its state is looked at.
HANDLE g_hidingChanged;
bool AutoHideOn();

DWORD WINAPI WatchUserValues(void*) {
    // This user's values, and where Windows keeps the taskbar's settings.
    constexpr PCWSTR kKeys[] = {VITRA_KEY,
        L"Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
        L"Software\\Microsoft\\Windows\\CurrentVersion\\Search",
        L"Software\\Microsoft\\Windows\\CurrentVersion\\CrossDeviceResume\\Notification",
        L"Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StuckRects3"};
    constexpr int kCount = ARRAYSIZE(kKeys);
    HKEY keys[kCount]{};
    HANDLE waits[kCount + 1] = {g_watchStop};
    auto watch = [&](int i) {
        if (keys[i]) RegNotifyChangeKeyValue(keys[i], TRUE, REG_NOTIFY_CHANGE_NAME | REG_NOTIFY_CHANGE_LAST_SET, waits[i + 1], TRUE);
    };
    for (int i = 0; i < kCount; i++) {
        waits[i + 1] = CreateEvent(nullptr, FALSE, FALSE, nullptr);
        if (i) RegOpenKeyEx(HKEY_CURRENT_USER, kKeys[i], 0, KEY_NOTIFY, &keys[i]);
        else RegCreateKeyEx(HKEY_CURRENT_USER, kKeys[i], 0, nullptr, 0, KEY_NOTIFY | KEY_READ, nullptr, &keys[i], nullptr);
        watch(i);
    }
    g_hidingChanged = waits[kCount];
    bool followed = false;
    for (;;) {
        const DWORD w = WaitForMultipleObjects(kCount + 1, waits, FALSE, g_attached ? (followed ? INFINITE : 3000) : 500);
        if (w == WAIT_TIMEOUT) {
            // (Changed while the mod wasn't there: once, with the taskbar ready.)
            if (g_attached) { followed = true; FollowNativeSettings(); } else TryAgain();
            continue;
        }
        const int i = (int)(w - WAIT_OBJECT_0) - 1;
        if (i < 0 || i >= kCount) break;
        watch(i);
        // Several values usually change together (presets, sliders).
        if (WaitForSingleObject(g_watchStop, i ? 300 : 40) == WAIT_OBJECT_0) break;
        if (!i) SettingsChanged();
        else if (g_attached) FollowNativeSettings();
    }
    g_hidingChanged = nullptr;
    for (int i = 0; i < kCount; i++) {
        CloseHandle(waits[i + 1]);
        if (keys[i]) RegCloseKey(keys[i]);
    }
    return 0;
}

struct AppRule {
    std::wstring monitor;
    bool onlyThese, noBar;
    std::vector<std::wstring> apps;
};

struct Settings {
    std::wstring fundo;
    bool ligado;
    std::optional<Color> cor, cor2, corBorda;
    double opacidade, desfoque, saturacao, cantos, altura, margemInterna,
        distanciaBorda, larguraMinima;
    bool borda, brilho, salto, leque, respira;
    int corte;                  // 0 one piece, 1 in groups, 2 one for each icon
    double folga;
    int azulejo;                // 0 none, 1 solid, 2 glass
    std::optional<Color> corAzulejo, corMarca, corMarcaOutros;
    double opacidadeAzulejo, cantosAzulejo, folgaAzulejo;
    int marca;                  // 0 Windows' own; see Mark
    double tamanhoMarca, luz;
    int abertura;               // 0 nothing, 1 bounce, 2 pulse
    double tamanho, espaco;
    bool altaResolucao, realce;
    bool risco, riscoClique;
    double riscoComprimento, riscoGrossura, riscoCantos, riscoOpacidade;
    std::optional<Color> riscoCor;
    bool soAbertos, iniciar, widgets, continuar, relogio, bandeja, indicadores;
    bool ampliar;
    double ampliacao, raio, espalhar, velocidade;
    int curva;
    bool entradaSaida;
    bool onda;
    double ondaForca, ondaAlcance, ondaVelocidade, ondaElastica;
    bool permanente;
    int atrasoMostrar, atrasoOcultar, duracaoMostrar, duracaoOcultar;
    bool alinharFim;
    bool cliqueVazio;
    std::vector<AppRule> regras;
} g_s;

#ifdef DEV_LOG
POINT g_devMouse;  // simulated cursor, for tests: HKCU\\...\\Dock "dev.mouse" = "x,y"
#endif
std::atomic<bool> g_unloading;
// Unloading, or turned off in the Vitra app.
bool Off() { return g_unloading || !g_s.ligado; }

std::wstring Lower(std::wstring s) {
    for (auto& c : s) c = (WCHAR)towlower(c);
    return s;
}

std::wstring StrSetting(PCWSTR name) { return CfgStr(name); }

double NumSetting(PCWSTR name, double lo, double hi) {
    return std::clamp((double)CfgInt(name), lo, hi);
}

std::optional<Color> ParseColor(std::wstring s) {
    if (!s.empty() && s[0] == L'#') s.erase(0, 1);
    if (s.size() != 6 && s.size() != 8) return {};
    WCHAR* end;
    DWORD v = wcstoul(s.c_str(), &end, 16);
    if (*end) return {};
    return Color{(BYTE)(s.size() == 8 ? v >> 24 : 255), (BYTE)(v >> 16), (BYTE)(v >> 8), (BYTE)v};
}

void LoadSettings() {
    Settings s{};
    s.fundo = StrSetting(L"appearance.background");
    s.cor = ParseColor(StrSetting(L"appearance.color"));
    s.cor2 = ParseColor(StrSetting(L"appearance.color2"));
    s.corBorda = ParseColor(StrSetting(L"appearance.borderColor"));
#ifdef DEV_LOG
    std::wstring dev;
    g_devMouse = {};
    if (UserValue(L"dev.mouse", &dev)) swscanf_s(dev.c_str(), L"%ld,%ld", &g_devMouse.x, &g_devMouse.y);
#endif
    s.ligado = true;
    std::wstring on;
    if (UserValue(L"enabled", &on)) s.ligado = on != L"0";
    s.opacidade = NumSetting(L"appearance.opacity", 0, 100) / 100;
    s.desfoque = NumSetting(L"appearance.blur", 0, 60);
    s.saturacao = NumSetting(L"appearance.saturation", 0, 300) / 100;
    s.cantos = NumSetting(L"appearance.cornerRadius", 0, 60);
    s.altura = NumSetting(L"appearance.height", 24, 120);
    s.margemInterna = NumSetting(L"appearance.padding", 0, 60);
    s.distanciaBorda = NumSetting(L"appearance.edgeDistance", 0, 40);
    s.larguraMinima = NumSetting(L"appearance.minWidth", 0, 10000);
    s.borda = CfgInt(L"appearance.border");
    s.brilho = CfgInt(L"appearance.highlight");
    s.tamanho = NumSetting(L"icons.size", 16, 64);
    s.espaco = NumSetting(L"icons.spacing", 0, 60);
    s.altaResolucao = CfgInt(L"icons.highRes");
    s.realce = CfgInt(L"icons.plate");
    s.soAbertos = StrSetting(L"elements.apps") == L"running";
    s.iniciar = CfgInt(L"elements.start");
    s.widgets = StrSetting(L"elements.widgets") != L"hide";
    s.continuar = StrSetting(L"elements.resume") != L"hide";
    s.relogio = CfgInt(L"elements.clock");
    s.bandeja = CfgInt(L"elements.tray");
    s.indicadores = CfgInt(L"elements.indicators");
    s.ampliar = CfgInt(L"animation.enabled");
    s.ampliacao = NumSetting(L"animation.scale", 100, 250) / 100;
    s.salto = StrSetting(L"animation.motion") == L"lift";
    s.leque = StrSetting(L"animation.motion") == L"fan";
    s.respira = CfgInt(L"animation.breathe");
    s.luz = NumSetting(L"animation.light", 0, 100) / 100;
    const std::wstring abertura = StrSetting(L"animation.launch"), corte = StrSetting(L"appearance.shape"),
                       azulejo = StrSetting(L"icons.tile"), marca = StrSetting(L"elements.mark");
    s.abertura = abertura == L"bounce" ? 1 : abertura == L"pulse" ? 2 : 0;
    s.corte = corte == L"groups" ? 1 : corte == L"pieces" ? 2 : 0;
    s.folga = NumSetting(L"appearance.gap", 0, 30);
    s.azulejo = azulejo == L"solid" ? 1 : azulejo == L"glass" ? 2 : 0;
    s.corAzulejo = ParseColor(StrSetting(L"icons.tileColor"));
    s.opacidadeAzulejo = NumSetting(L"icons.tileOpacity", 0, 100) / 100;
    s.cantosAzulejo = NumSetting(L"icons.tileCorners", 0, 100) / 100;
    s.folgaAzulejo = NumSetting(L"icons.tileSize", 0, 16);
    constexpr PCWSTR kMarks[] = {L"windows", L"dot", L"line", L"wide", L"top", L"outline", L"fill"};
    s.marca = 0;
    for (int i = 0; i < (int)ARRAYSIZE(kMarks); i++) if (marca == kMarks[i]) s.marca = i;
    s.tamanhoMarca = NumSetting(L"elements.markSize", 50, 250) / 100;
    s.corMarca = ParseColor(StrSetting(L"elements.markColor"));
    s.corMarcaOutros = ParseColor(StrSetting(L"elements.othersColor"));
    s.raio = NumSetting(L"animation.radius", 20, 500);
    std::wstring curva = StrSetting(L"animation.curve");
    s.curva = curva == L"linear" ? 1 : curva == L"sharp" ? 2 : 0;
    s.espalhar = NumSetting(L"animation.spread", 0, 150) / 100;
    s.velocidade = NumSetting(L"animation.speed", 4, 40);
    s.entradaSaida = CfgInt(L"animation.reflow");
    s.onda = CfgInt(L"liquid.enabled") && s.ampliar && s.ampliacao > 1.01 && s.fundo != L"native";
    s.ondaForca = NumSetting(L"liquid.intensity", 0, 200) / 100;
    s.ondaAlcance = NumSetting(L"liquid.reach", 40, 400);
    s.ondaVelocidade = NumSetting(L"liquid.speed", 4, 40);
    s.ondaElastica = NumSetting(L"liquid.elasticity", 0, 100) / 100;
    s.permanente = StrSetting(L"behavior.hiding") == L"permanent";
    s.risco = CfgInt(L"behavior.line");
    s.riscoClique = StrSetting(L"line.open") == L"click";
    s.riscoComprimento = NumSetting(L"line.length", 0, 100);
    s.riscoGrossura = NumSetting(L"line.thickness", 2, 20);
    s.riscoCantos = NumSetting(L"line.corners", 0, 100) / 100;
    s.riscoOpacidade = NumSetting(L"line.opacity", 0, 100) / 100;
    s.riscoCor = ParseColor(StrSetting(L"line.color"));
    s.atrasoMostrar = (int)NumSetting(L"behavior.showDelay", 10, 5000);
    s.atrasoOcultar = (int)NumSetting(L"behavior.hideDelay", 10, 10000);
    s.duracaoMostrar = (int)NumSetting(L"behavior.showDuration", 0, 1000);
    s.duracaoOcultar = (int)NumSetting(L"behavior.hideDuration", 0, 1000);
    s.alinharFim = StrSetting(L"behavior.alignment") == L"end";
    s.cliqueVazio = CfgInt(L"behavior.clickThrough");
    for (int i = 0; i < 50; i++) {
        const std::wstring rule = L"monitors.rules[" + std::to_wstring(i) + L"]";
        AppRule r;
        r.monitor = Lower(CfgStr(rule + L".monitor"));
        std::wstring modo = CfgStr(rule + L".mode");
        std::wstring apps = Lower(CfgStr(rule + L".apps"));
        if (r.monitor.empty() && apps.empty() && modo.empty()) break;
        r.onlyThese = modo == L"only";
        r.noBar = modo == L"noBar";
        size_t p = 0;
        while (p <= apps.size()) {
            size_t c = std::min(apps.find(L',', p), apps.size());
            std::wstring a = apps.substr(p, c - p);
            a.erase(0, std::min(a.find_first_not_of(L" \t"), a.size()));
            while (!a.empty() && a.back() == L' ') a.pop_back();
            if (!a.empty()) r.apps.push_back(a);
            p = c + 1;
        }
        if (!r.monitor.empty() && (r.noBar || !r.apps.empty())) s.regras.push_back(r);
    }
    g_s = std::move(s);
}

////////////////////////////////////////////////////////////////////////////////
// Working together with Windows' own settings.

constexpr WCHAR kAdvanced[] =
    L"Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced";
constexpr WCHAR kSearch[] =
    L"Software\\Microsoft\\Windows\\CurrentVersion\\Search";

DWORD ReadDword(PCWSTR key, PCWSTR name, DWORD def) {
    DWORD v = def, size = sizeof(v);
    RegGetValue(HKEY_CURRENT_USER, key, name, RRF_RT_REG_DWORD, nullptr, &v, &size);
    return v;
}

// Whether the mod's option changed since it was last written in Windows.
// Only then is it written: a change made later in Windows itself
// stays in effect.
std::wstring OptionNow(PCWSTR name) {
    if (wcscmp(name, L"elements.clock")) return StrSetting(name);
    return CfgInt(name) ? L"1" : L"0";
}

bool ChosenNow(PCWSTR name, std::wstring* value) {
    *value = OptionNow(name);
    WCHAR last[64] = L"";
    std::wstring key = std::wstring(L"applied.") + name;
    Wh_GetStringValue(key.c_str(), last, ARRAYSIZE(last));
    if (*value == last) return false;
    Wh_SetStringValue(key.c_str(), value->c_str());
    return !value->empty() && *value != L"windows";
}

bool AutoHideOn() {
    APPBARDATA abd{sizeof(abd)};
    return SHAppBarMessage(ABM_GETSTATE, &abd) & ABS_AUTOHIDE;
}

// This mod's options that are Windows' own: each choice and its value there.
struct NativeOption {
    PCWSTR name, key, value;
    int def;  // Windows' when it isn't written
    std::vector<std::pair<PCWSTR, int>> choices;
};
const std::vector<NativeOption>& NativeOptions() {
    [[clang::no_destroy]] static const std::vector<NativeOption> all{
        {L"elements.search", kSearch, L"SearchboxTaskbarMode", 2, {{L"hidden", 0}, {L"icon", 1}, {L"box", 2}, {L"label", 3}}},
        {L"elements.clock", kAdvanced, L"ShowSystrayDateTimeValueName", 1, {{L"1", 1}, {L"0", 0}}},
        {L"elements.taskView", kAdvanced, L"ShowTaskViewButton", 1, {{L"show", 1}, {L"hide", 0}}},
        {L"behavior.alignment", kAdvanced, L"TaskbarAl", 1, {{L"center", 1}, {L"start", 0}, {L"end", 0}}},
        {L"behavior.position", kAdvanced, L"TaskbarLocation", 3, {{L"left", 0}, {L"top", 1}, {L"right", 2}, {L"bottom", 3}}},
        {L"monitors.show", kAdvanced, L"MMTaskbarEnabled", 0, {{L"all", 1}, {L"primary", 0}}},
        {L"monitors.buttons", kAdvanced, L"MMTaskbarMode", 0, {{L"all", 0}, {L"primaryAndCurrent", 1}, {L"current", 2}}},
        {L"windows.badges", kAdvanced, L"TaskbarBadges", 1, {{L"show", 1}, {L"hide", 0}}},
        {L"windows.flashing", kAdvanced, L"TaskbarFlashing", 1, {{L"on", 1}, {L"off", 0}}},
        {L"windows.showDesktop", kAdvanced, L"TaskbarSd", 1, {{L"show", 1}, {L"hide", 0}}},
        {L"windows.combine", kAdvanced, L"TaskbarGlomLevel", 0, {{L"always", 0}, {L"full", 1}, {L"never", 2}}},
        {L"windows.combineOthers", kAdvanced, L"MMTaskbarGlomLevel", 0, {{L"always", 0}, {L"full", 1}, {L"never", 2}}},
    };
    return all;
}
constexpr WCHAR kHiding[] = L"behavior.hiding";

// Windows keeps these for itself: no program may change them, and none is
// changed here. Hidden in the dock, they come back when the person turns them
// on in Windows. (What Windows had when they were hidden is remembered.)
constexpr WCHAR kResume[] = L"Software\\Microsoft\\Windows\\CurrentVersion\\CrossDeviceResume\\Notification";
struct { PCWSTR name, key, value; } constexpr kOnlyHere[] = {
    {L"elements.widgets", kAdvanced, L"TaskbarDa"},
    {L"elements.resume", kResume, L"Status"},
};
constexpr WCHAR kClock[] = L"elements.clock", kClockWas[] = L"windows.clockWas";

// The edge of the screen, asked of the taskbar as Windows' own settings do.
constexpr UINT kTaskbarSetting = 0x5CA;
#define VITRA_WINDOWS_KEY L"Software\\Vitra\\Windows"
constexpr WPARAM kSettingLocation = 6;
HWND PrimaryBar();

// What was in Windows before Vitra changed it, for who removes Vitra to have it
// back (the app reads it: Native.cs). Changed by the person since, it is theirs.
void WillChange(PCWSTR key, PCWSTR name, DWORD to) {
    const std::wstring kept = VITRA_WINDOWS_KEY L"\\" + std::wstring(name);
    const DWORD now = ReadDword(key, name, ~0u);
    if (now == to) return;
    if (const DWORD ours = ReadDword(kept.c_str(), L"Now", ~0u); ours == ~0u || ours != now) {
        if (now == ~0u) RegDeleteKeyValue(HKEY_CURRENT_USER, kept.c_str(), L"Was");
        else RegSetKeyValue(HKEY_CURRENT_USER, kept.c_str(), L"Was", REG_DWORD, &now, sizeof(now));
        RegSetKeyValue(HKEY_CURRENT_USER, kept.c_str(), L"Key", REG_SZ, key, (DWORD)(wcslen(key) + 1) * sizeof(WCHAR));
    }
    RegSetKeyValue(HKEY_CURRENT_USER, kept.c_str(), L"Now", REG_DWORD, &to, sizeof(to));
}

void PutTaskbarAt(int edge) {  // (The registry's numbers are ABE_'s.)
    DWORD d = edge;
    WillChange(kAdvanced, L"TaskbarLocation", d);
    RegSetKeyValue(HKEY_CURRENT_USER, kAdvanced, L"TaskbarLocation", REG_DWORD, &d, sizeof(d));
    if (HWND h = PrimaryBar()) PostMessage(h, kTaskbarSetting, kSettingLocation, edge);
}
[[clang::no_destroy]] std::mutex g_nativeMutex;

void ApplyNativeSettings() {
    std::lock_guard lock(g_nativeMutex);
    bool changed = false;
    std::wstring v;
    for (auto& o : NativeOptions()) {
        if (!ChosenNow(o.name, &v)) continue;
        for (auto& [choice, x] : o.choices) {
            // (Never written, it is Windows' default: nothing to change, and nothing to give back.)
            if (v != choice || ReadDword(o.key, o.value, o.def) == (DWORD)x) continue;
            DWORD d = x;
            // Given back to Windows when the dock goes.
            if (!x && !wcscmp(o.name, kClock)) Wh_SetIntValue(kClockWas, 1);
            WillChange(o.key, o.value, d);
            RegSetKeyValue(HKEY_CURRENT_USER, o.key, o.value, REG_DWORD, &d, sizeof(d));
            if (!wcscmp(o.value, L"TaskbarLocation")) PutTaskbarAt(x);
            Log(L"Windows: %s = %d", o.value, x);
            changed = true;
        }
    }
    if (changed)
        SendNotifyMessage(HWND_BROADCAST, WM_SETTINGCHANGE, 0, (LPARAM)L"TraySettings");
    for (auto& o : kOnlyHere)
        if (ChosenNow(o.name, &v)) Wh_SetIntValue((std::wstring(L"seen.") + o.name).c_str(), (int)ReadDword(o.key, o.value, 1));
    if (ChosenNow(kHiding, &v)) {
        APPBARDATA abd{sizeof(abd)};
        UINT state = (UINT)SHAppBarMessage(ABM_GETSTATE, &abd);
        UINT want = v == L"always" ? state & ~ABS_AUTOHIDE : state | ABS_AUTOHIDE;
        if (want != state) {
            // (Windows keeps this one in a value of its own kind.)
            constexpr WCHAR kHidden[] = VITRA_WINDOWS_KEY L"\\(autohide)";
            const DWORD was = state & ABS_AUTOHIDE ? 1 : 0, now = !was;
            if (ReadDword(kHidden, L"Now", ~0u) != was) RegSetKeyValue(HKEY_CURRENT_USER, kHidden, L"Was", REG_DWORD, &was, sizeof(was));
            RegSetKeyValue(HKEY_CURRENT_USER, kHidden, L"Now", REG_DWORD, &now, sizeof(now));
            abd.lParam = want;
            SHAppBarMessage(ABM_SETSTATE, &abd);
        }
    }
}

// Without the dock, Windows' taskbar has its clock again.
void GiveClockBack() {
    if (!Wh_GetIntValue(kClockWas, 0)) return;
    Wh_DeleteValue(kClockWas);
    Wh_DeleteValue((std::wstring(L"applied.") + kClock).c_str());
    if (ReadDword(kAdvanced, L"ShowSystrayDateTimeValueName", 1)) return;
    DWORD d = 1;
    RegSetKeyValue(HKEY_CURRENT_USER, kAdvanced, L"ShowSystrayDateTimeValueName", REG_DWORD, &d, sizeof(d));
    SendNotifyMessage(HWND_BROADCAST, WM_SETTINGCHANGE, 0, (LPARAM)L"TraySettings");
}

// The other way round: changed in Windows' settings, the option chosen here
// becomes that one, so that the Vitra app shows what is really in effect.
void FollowNativeSettings() {
    std::lock_guard lock(g_nativeMutex);
    auto follow = [](PCWSTR name, auto same) {
        std::wstring v = OptionNow(name);
        WCHAR last[64] = L"";
        Wh_GetStringValue((std::wstring(L"applied.") + name).c_str(), last, ARRAYSIZE(last));
        // (Chosen here but not written in Windows yet: see ApplyNativeSettings.)
        if (v.empty() || v == L"windows" || v != last) return;
        PCWSTR now = same(v);
        if (!now) return;
        Wh_SetStringValue((std::wstring(L"applied.") + name).c_str(), now);
        RegSetKeyValue(HKEY_CURRENT_USER, VITRA_KEY, name, REG_SZ, now, (DWORD)(wcslen(now) + 1) * sizeof(WCHAR));
        Log(L"Changed in Windows: %s = %s", name, now);
    };
    for (auto& o : NativeOptions())
        follow(o.name, [&](const std::wstring& v) -> PCWSTR {
            const int real = (int)ReadDword(o.key, o.value, o.def);
            PCWSTR now = nullptr;
            for (auto& [choice, x] : o.choices) {
                if (x != real) continue;
                if (v == choice) return nullptr;
                if (!now) now = choice;
            }
            return now;
        });
    for (auto& o : kOnlyHere)
        follow(o.name, [&](const std::wstring&) -> PCWSTR {
            const std::wstring seen = std::wstring(L"seen.") + o.name;
            const int real = (int)ReadDword(o.key, o.value, 1);
            if (real == Wh_GetIntValue(seen.c_str(), real)) return nullptr;
            Wh_SetIntValue(seen.c_str(), real);
            return real ? L"windows" : nullptr;
        });
    follow(kHiding, [](const std::wstring& v) -> PCWSTR {
        const bool on = AutoHideOn();
        return on == (v != L"always") ? nullptr : on ? L"auto" : L"always";
    });
}

////////////////////////////////////////////////////////////////////////////////
// Access to the taskbar's XAML (m417z; Mac Island & Dock).

void* CTaskBand_ITaskListWndSite_vftable;
void* CSecondaryTaskBand_ITaskListWndSite_vftable;
using GetTaskbarHost_t = void*(WINAPI*)(void*, void**);
GetTaskbarHost_t CTaskBand_GetTaskbarHost;
GetTaskbarHost_t CSecondaryTaskBand_GetTaskbarHost;
void* TaskbarHost_FrameHeight;
using Decref_t = void(WINAPI*)(void*);
Decref_t std__Ref_count_base__Decref;

FrameworkElement FindDown(FrameworkElement const& root, PCWSTR cls, PCWSTR name,
                          int depth = 10) {
    std::vector<FrameworkElement> level{root};
    for (int d = 0; d < depth && !level.empty(); d++) {
        std::vector<FrameworkElement> next;
        for (auto& e : level) {
            int n = Media::VisualTreeHelper::GetChildrenCount(e);
            for (int i = 0; i < n; i++) {
                auto c = Media::VisualTreeHelper::GetChild(e, i).try_as<FrameworkElement>();
                if (!c) continue;
                if ((!cls || winrt::get_class_name(c) == cls) && (!name || c.Name() == name))
                    return c;
                next.push_back(c);
            }
        }
        level = std::move(next);
    }
    return nullptr;
}

void* BandSite(HWND wnd, bool primary) {
    HWND band = primary ? (HWND)GetProp(wnd, L"TaskbandHWND")
                        : FindWindowEx(wnd, nullptr, L"WorkerW", nullptr);
    void* p = band ? (void*)GetWindowLongPtr(band, 0) : nullptr;
    if (!p) return nullptr;
    void* vt = primary ? CTaskBand_ITaskListWndSite_vftable
                       : CSecondaryTaskBand_ITaskListWndSite_vftable;
    for (int i = 0; *(void**)p != vt; i++) {
        if (i == 20) return nullptr;
        p = (void**)p + 1;
    }
    return p;
}

XamlRoot GetBarXamlRoot(HWND wnd, bool primary) {
    void* p = BandSite(wnd, primary);
    if (!p) return nullptr;
    void* host[2]{};
    (primary ? CTaskBand_GetTaskbarHost : CSecondaryTaskBand_GetTaskbarHost)(p, host);
    XamlRoot root{nullptr};
    if (host[0]) {
        size_t off = 0x10;
        const BYTE* b = (const BYTE*)TaskbarHost_FrameHeight;
        if (b[0] == 0x48 && b[1] == 0x83 && b[2] == 0xEC && b[4] == 0x48 &&
            b[5] == 0x83 && b[6] == 0xC1 && b[7] <= 0x7F)
            off = b[7];
        if (auto* unk = *(IUnknown**)((BYTE*)host[0] + off)) {
            FrameworkElement e{nullptr};
            unk->QueryInterface(winrt::guid_of<FrameworkElement>(), winrt::put_abi(e));
            if (e) root = e.XamlRoot();
        }
    }
    if (host[1]) std__Ref_count_base__Decref(host[1]);
    return root;
}

////////////////////////////////////////////////////////////////////////////////
// The glass.

// The glass is one shape made of composition visuals: what is behind it, blurred
// and tinted, clipped by a path; and strokes along that same path. The path is
// rebuilt while the wave moves, so blur, outline and light always follow it.

struct __declspec(uuid("0657AF73-53FD-47CF-84FF-C8492D2A80A3")) IGeometrySource2DInterop_ : ::IUnknown {
    virtual HRESULT STDMETHODCALLTYPE GetGeometry(ID2D1Geometry** value) = 0;
    virtual HRESULT STDMETHODCALLTYPE TryGetGeometryUsingFactory(ID2D1Factory* factory, ID2D1Geometry** value) = 0;
};
template <> inline constexpr winrt::guid winrt::impl::guid_v<IGeometrySource2DInterop_>{
    0x0657AF73, 0x53FD, 0x47CF, {0x84, 0xFF, 0xC8, 0x49, 0x2D, 0x2A, 0x80, 0xA3}};

struct GeometrySource : winrt::implements<GeometrySource, winrt::Windows::Graphics::IGeometrySource2D, IGeometrySource2DInterop_> {
    winrt::com_ptr<ID2D1Geometry> g;
    GeometrySource(winrt::com_ptr<ID2D1Geometry> x) : g(std::move(x)) {}
    HRESULT STDMETHODCALLTYPE GetGeometry(ID2D1Geometry** v) override { g.copy_to(v); return S_OK; }
    HRESULT STDMETHODCALLTYPE TryGetGeometryUsingFactory(ID2D1Factory*, ID2D1Geometry** v) override { *v = nullptr; return S_OK; }
};

using CreateD2D_t = HRESULT(WINAPI*)(D2D1_FACTORY_TYPE, REFIID, const D2D1_FACTORY_OPTIONS*, void**);
[[clang::no_destroy]] winrt::com_ptr<ID2D1Factory> g_d2d;

ID2D1Factory* D2D() {
    if (!g_d2d) {
        HMODULE m = LoadLibraryEx(L"d2d1.dll", nullptr, LOAD_LIBRARY_SEARCH_SYSTEM32);
        auto create = m ? (CreateD2D_t)GetProcAddress(m, "D2D1CreateFactory") : nullptr;
        if (create) create(D2D1_FACTORY_TYPE_SINGLE_THREADED, __uuidof(ID2D1Factory), nullptr, g_d2d.put_void());
    }
    return g_d2d.get();
}

// The outline, in DIPs along the taskbar (m) and away from the screen edge (c).
struct Shape {
    double start = 0, end = 0, nearC = 0, farC = 0, radius = 0;
    double pos = 0, amp = 0, sigma = 1;
    struct Part {
        double start, end, up;  // `up`: how much further from the edge than the rest
    };
    std::vector<Part> parts;    // none: a single piece
    bool operator==(const Shape& o) const {
        auto same = [](double a, double b) { return std::abs(a - b) < 0.04; };
        if (!std::equal(parts.begin(), parts.end(), o.parts.begin(), o.parts.end(), [&](const Part& a, const Part& b) {
                return same(a.start, b.start) && same(a.end, b.end) && same(a.up, b.up);
            })) return false;
        return same(start, o.start) && same(end, o.end) && same(nearC, o.nearC) && same(farC, o.farC) &&
               same(radius, o.radius) && same(amp, o.amp) && same(sigma, o.sigma) &&
               (std::abs(amp) < 0.05 || same(pos, o.pos));
    }
    double Lift(double m) const { const double u = (m - pos) / sigma; return amp * std::exp(-u * u / 2); }
    double Slope(double m) const { return -(m - pos) / (sigma * sigma) * Lift(m); }
};

struct Glass {
    wuc::Compositor c{nullptr};
    wuc::ContainerVisual root{nullptr};   // the glass, and over it the tiles and the indicators
    wuc::ContainerVisual box{nullptr}, marks{nullptr};
    wuc::SpriteVisual spot{nullptr};      // the light that follows the mouse
    wuc::SpriteVisual back{nullptr}, tone{nullptr}, light{nullptr};
    wuc::ShapeVisual lines{nullptr};
    wuc::CompositionPathGeometry path{nullptr};
    wuc::CompositionPathGeometry inside{nullptr};  // up to the edge's line, for the highlights
    wf::Numerics::float2 at{};                     // origin of both, in the taskbar's frame
    std::vector<wuc::CompositionLinearGradientBrush> gradients;
    wuc::CompositionLinearGradientBrush toneBrush{nullptr}, lightBrush{nullptr};  // of these, the ones with an origin of their own
    Shape now;
    bool drawn = false;
};

constexpr float kSpot = 90;  // reach of the light that follows the mouse

wuc::CompositionBrush BackBrush(wuc::Compositor const& c, float blurAmount, float s, Color tint) {
    auto blur = winrt::make_self<GaussianBlurEffect>();
    blur->Source = wuc::CompositionEffectSourceParameter(L"backdrop");
    blur->BlurAmount = blurAmount;
    wge::IGraphicsEffectSource top = *blur;
    if (s != 1) {
        const float i = 1 - s, r = .2126f, g = .7152f, b = .0722f;
        auto sat = winrt::make_self<ColorMatrixEffect>();
        sat->Source = top;
        auto& m = sat->Matrix;
        m[0] = i * r + s; m[1] = i * r; m[2] = i * r; m[3] = 0;
        m[4] = i * g; m[5] = i * g + s; m[6] = i * g; m[7] = 0;
        m[8] = i * b; m[9] = i * b; m[10] = i * b + s; m[11] = 0;
        m[12] = m[13] = m[14] = 0; m[15] = 1;
        m[16] = m[17] = m[18] = m[19] = 0;
        top = *sat;
    }
    auto flood = winrt::make_self<FloodEffect>();
    flood->Color = tint;
    auto comp = winrt::make_self<CompositeEffect>();
    comp->Sources.push_back(top);
    comp->Sources.push_back(*flood);
    auto brush = c.CreateEffectFactory(*comp).CreateBrush();
    brush.SetSourceParameter(L"backdrop", c.CreateBackdropBrush());
    return brush;
}

winrt::com_ptr<ID2D1Geometry> Outline(const Shape& s, int edge) {
    auto* d2d = D2D();
    winrt::com_ptr<ID2D1PathGeometry> g;
    winrt::com_ptr<ID2D1GeometrySink> k;
    if (!d2d || FAILED(d2d->CreatePathGeometry(g.put())) || FAILED(g->Open(k.put()))) return nullptr;
    k->SetFillMode(D2D1_FILL_MODE_WINDING);
    // Local coordinates: origin at the start of the glass and at its far limit
    // (or at the screen edge, for bars at the top or on the left).
    auto pt = [&](double m, double c) {
        const float a = (float)(m - s.start), far_ = (float)c;
        switch (edge) {
            case ABE_BOTTOM: return D2D1::Point2F(a, -far_);
            case ABE_TOP: return D2D1::Point2F(a, far_);
            case ABE_LEFT: return D2D1::Point2F(far_, a);
            default: return D2D1::Point2F(-far_, a);
        }
    };
    auto figure = [&](double from1, double to1, double up) {
        const double far1 = s.farC + up;
        const double h = far1 - s.nearC, w = to1 - from1;
        const double r = std::max(0.0, std::min({s.radius, h / 2, w / 2}));
        const double q = r * 0.5523;
        auto top = [&](double m) { return far1 + s.Lift(m); };
        auto curve = [&](D2D1_POINT_2F a, D2D1_POINT_2F b, D2D1_POINT_2F c) { k->AddBezier({a, b, c}); };
        k->BeginFigure(pt(from1 + r, s.nearC), D2D1_FIGURE_BEGIN_FILLED);
        curve(pt(from1 + r - q, s.nearC), pt(from1, s.nearC + r - q), pt(from1, s.nearC + r));
        // End caps lean on the wave when it reaches them.
        double m = from1 + r;
        k->AddLine(pt(from1, top(m) - r));
        curve(pt(from1, top(m) - r + q), pt(m - q, top(m) - q * s.Slope(m)), pt(m, top(m)));
        const double last = to1 - r, from = std::clamp(s.pos - 3.6 * s.sigma, m, last), to = std::clamp(s.pos + 3.6 * s.sigma, m, last);
        if (std::abs(s.amp) > 0.05 && to > from) {
            if (from > m) k->AddLine(pt(from, top(from)));
            const int n = std::max(4, (int)std::ceil((to - from) / std::max(4.0, s.sigma / 4)));
            const double d = (to - from) / n;
            for (int i = 0; i < n; i++) {
                const double a = from + d * i, b = a + d;
                curve(pt(a + d / 3, top(a) + s.Slope(a) * d / 3), pt(b - d / 3, top(b) - s.Slope(b) * d / 3), pt(b, top(b)));
            }
        }
        k->AddLine(pt(last, top(last)));
        curve(pt(last + q, top(last) + q * s.Slope(last)), pt(to1, top(last) - r + q), pt(to1, top(last) - r));
        k->AddLine(pt(to1, s.nearC + r));
        curve(pt(to1, s.nearC + r - q), pt(to1 - r + q, s.nearC), pt(to1 - r, s.nearC));
        k->EndFigure(D2D1_FIGURE_END_CLOSED);
    };
    if (s.parts.empty()) figure(s.start, s.end, 0);
    for (auto& part : s.parts) figure(part.start, part.end, part.up);
    if (FAILED(k->Close())) return nullptr;
    return g;
}

////////////////////////////////////////////////////////////////////////////////
// The state of each taskbar (all of it on the taskbar's thread).

enum class Kind { App, Start, Tray, Search, Widgets, Resume, Other };

// A highlight that Windows draws behind an icon, and its cut in the glass's shape.
struct Plate {
    winrt::weak_ref<FrameworkElement> el;
    wuc::CompositionPathGeometry in{nullptr};
    wuc::CompositionGeometricClip clip{nullptr};
    wf::Numerics::float2 offset{};
    float scale = 0;
};

struct Item {
    bool apart = false;  // the tray, where Windows has it out of the row
    bool still = false;  // keeps its size under the mouse: the tray, the search box
    winrt::weak_ref<FrameworkElement> el;
    void* key = nullptr;
    Kind kind = Kind::Other;
    std::wstring appId, appName;
    winrt::weak_ref<Controls::Image> image;
    std::vector<Plate> plates;
    winrt::weak_ref<FrameworkElement> indicator;
    Media::CompositeTransform tf{nullptr};
    Media::ImageSource own{nullptr}, big{nullptr};
    std::wstring bigId;
    wuc::ImplicitAnimationCollection implicitAnims{nullptr};
    // Current position (centre) and scale; smoothed magnification and presence.
    bool placed = false, shown = true, seen = false;
    double pos = 0, mag = 1, presence = 0;
    double plateNow = -1;
    // What is drawn with it: the tile behind, and the mark of an open app.
    wuc::ContainerVisual tile{nullptr};
    wuc::ShapeVisual mark{nullptr};
    wuc::CompositionRoundedRectangleGeometry markShape{nullptr};
    wuc::CompositionColorBrush markInk{nullptr};
    wuc::CompositionSpriteShape markBody{nullptr};
    VisualStateGroup states{nullptr};
    int running = -1;          // -1: not looked at yet
    double use = 0;            // 0 open, 1 in use
    double opening = -1;       // seconds since it opened, while it moves
    double turn = 0, over = 0; // in degrees; and how long the mouse has been on it
    wf::Numerics::float3 tileAt{-1, -1, -1}, markAt{-1, -1, -1};
};

// What stays of the dock while it is hidden: a thin line on its edge, as the
// island's, that also takes the dock to another edge.
struct Line {
    HWND wnd = nullptr;
    double show = 0, hover = 0, held = 0;       // 0 to 1
    double x = 0, y = 0, w = 0, h = 0;          // centre and size on the screen
    bool placed = false;
    bool armed = false, moved = false;          // pressed; and dragged
    bool hold = false;                          // opened from it: the edge still takes the press
    bool wanted = false;
    POINT from{};
    int to = -1;                                // the edge it is being taken to
    int before = -1;                            // the one it left
    ULONGLONG asked = 0;                        // since when it waits for the taskbar there
    RECT drawn{};
    int look = -1;
    double corners = -1, opacity = -1;          // as it was drawn
    DWORD ink = 0;
    HMONITOR mon = nullptr;
    Line() = default;
    Line(const Line&) = delete;
    ~Line() { if (wnd) DestroyWindow(wnd); }
};

struct Bar {
    void* own = nullptr;       // Windows' object of a taskbar of another monitor
    void* site = nullptr;      // where Windows' settings object says whose it is
    void* settings = nullptr;  // and that object
    bool arrived = true;  // on this edge, and not hidden there yet
    int turned = 0;  // times to come out, since it changed edge (see RenewSearchIcon)
    bool renewSearch = false;
    Line line;
    HWND wnd = nullptr;
    bool primary = false;
    winrt::weak_ref<FrameworkElement> frame, repeater, root;
    winrt::weak_ref<FrameworkElement> tray, trayItem;
    bool trayApart = false;  // see FindTray
    Controls::Canvas host{nullptr};
    Glass glass;
    // Spring of the wave: centre and strength.
    double wavePos = 0, waveV = 0, waveA = 0, waveAV = 0, anchor = 0;
    std::vector<Item> items;
    FrameworkElement::LayoutUpdated_revoker layout;
    FrameworkElement::ActualThemeChanged_revoker theme;
    wf::IInspectable moved{nullptr};
    int edge = ABE_BOTTOM;
    int extra = 0;     // the window's extra room (px)
    int held = 0;      // how much of the way out it doesn't go (px): see Stay
    int hiddenPx = 0;  // line of the hidden background (px), from the inner margin
    bool hovering = false;
    bool dirty = true;
    double gs = 0, ge = 0;  // current background (start, end) along the taskbar
    bool glassInit = false;
    RECT pill{};       // in window pixels
    RECT region{};
    bool regionSet = false;
    mutable HMONITOR mon = nullptr;  // see ScreenOf
    int wrong = 0;  // checks in a row that found it out of place
    bool visible = true;
    double age = 0;       // seconds of drawing since it was attached
    bool lively = false;  // an icon goes past the dock by itself
    double spot = 0, spotPos = 0;  // the light that follows the mouse
    std::vector<std::pair<const Item*, POINT>> told;  // see TellIcons
};

// Where each app's icon is, for the window animations (Vitra Animations), as
// the taskbar tells nothing about its buttons while it is hidden. In screen
// pixels, with the dock on the screen. An entry without text: the dock itself.
struct SharedIcon {
    DWORD monitor;
    LONG x, y;
    WCHAR appId[160], name[120];
};
struct SharedIcons {
    DWORD magic;
    volatile LONG version;  // odd while it is being written
    LONG count;
    SharedIcon icons[160];
};
constexpr DWORD kSharedIconsMagic = 0x31494456;
constexpr WCHAR kSharedIconsName[] = L"Local\\Vitra.Dock.Icons";
HANDLE g_sharedMap = nullptr;
SharedIcons* g_shared = nullptr;

const HMODULE g_module = [] {
    HMODULE m = nullptr;
    GetModuleHandleEx(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (PCWSTR)&kSharedIconsMagic, &m);
    return m;
}();
[[clang::no_destroy]] std::list<Bar> g_bars;
[[clang::no_destroy]] Media::CompositionTarget::Rendering_revoker g_rendering;
LARGE_INTEGER g_lastTick;
bool g_ownMove, g_regrow;
constexpr WCHAR kHostName[] = L"VitraDockBackground";
constexpr UINT_PTR kTimer = 0x4C44, kHoverTimer = 0x4C45;
const UINT g_msgApply = RegisterWindowMessage(L"VitraDock_Apply");
const UINT g_msgLoad = RegisterWindowMessage(L"VitraDock_Load");
const UINT g_msgRemove = RegisterWindowMessage(L"VitraDock_Remove");
const UINT g_msgEdge = RegisterWindowMessage(L"VitraDock_Edge");

Bar* FindBar(HWND w) {
    for (auto& b : g_bars) if (b.wnd == w) return &b;
    return nullptr;
}

template <typename F>
void Safely(PCWSTR what, F f) {
    try {
        f();
    } catch (winrt::hresult_error const& e) {
        Log(L"%s: %08X %s", what, (unsigned)e.code(), e.message().c_str());
    } catch (...) {
        Log(L"%s: error", what);
    }
}

bool Vertical(const Bar& b) { return b.edge == ABE_LEFT || b.edge == ABE_RIGHT; }
double Scale(const Bar& b) { return GetDpiForWindow(b.wnd) / 96.0; }

// The monitor that a taskbar is of, as Windows has it: next to another monitor,
// a hidden one is almost entirely on that one.
HMONITOR HomeOf(HWND wnd);

int EdgeOf(HWND wnd, HMONITOR* mon) {
    RECT r{};
    GetWindowRect(wnd, &r);
    // When hidden, the taskbar is almost entirely outside its monitor: what
    // counts is the monitor that holds its innermost point.
    HMONITOR m = HomeOf(wnd);
    if (!m) m = MonitorFromPoint({(r.left + r.right) / 2, r.top}, MONITOR_DEFAULTTONULL);
    if (!HomeOf(wnd) && r.right - r.left < r.bottom - r.top)
        m = MonitorFromPoint({r.left, (r.top + r.bottom) / 2}, MONITOR_DEFAULTTONULL);
    if (!m) m = MonitorFromWindow(wnd, MONITOR_DEFAULTTONEAREST);
    MONITORINFO mi{sizeof(mi)};
    GetMonitorInfo(m, &mi);
    if (mon) *mon = m;
    const RECT& s = mi.rcMonitor;
    if (r.right - r.left < r.bottom - r.top)
        return (r.left + r.right) / 2 < (s.left + s.right) / 2 ? ABE_LEFT : ABE_RIGHT;
    return (r.top + r.bottom) / 2 < (s.top + s.bottom) / 2 ? ABE_TOP : ABE_BOTTOM;
}

// The screen of a taskbar. Windows gives the monitors other handles when one is
// plugged in or out: with the old one a taskbar would look hidden forever.
RECT ScreenOf(const Bar& b) {
    MONITORINFO mi{sizeof(mi)};
    if (!GetMonitorInfo(b.mon, &mi)) {
        EdgeOf(b.wnd, &b.mon);
        GetMonitorInfo(b.mon, &mi);
    }
    return mi.rcMonitor;
}

// Measures across the taskbar, from the screen edge, in DIPs.
struct Metrics {
    double pillNear, pillFar;  // background: distance from the edge (near, far)
    double iconNear;           // foot of the icon
    double top;                // the highest point drawn
};
// Glass above the magnified icon.
double CrestMargin() { return 3 + 6 * g_s.ondaForca; }

Metrics GetMetrics() {
    Metrics m;
    m.pillNear = g_s.distanciaBorda;
    m.pillFar = m.pillNear + g_s.altura;
    m.iconNear = m.pillNear + (g_s.altura - g_s.tamanho) / 2;
    const double max = g_s.ampliar ? g_s.ampliacao : 1;
    m.top = std::max(m.pillFar, m.iconNear + g_s.tamanho * max + 6 * max);
    if (g_s.abertura == 1) m.top = std::max(m.top, m.iconNear + g_s.tamanho * 1.55 + g_s.folgaAzulejo + 4);
    if (g_s.onda)  // room for the crest and for the bounce
        m.top = std::max(m.top, m.iconNear + g_s.tamanho * (1 + (max - 1) * (1 + 0.35 * g_s.ondaElastica)) + CrestMargin() + 1);
    return m;
}

int WantedExtra(double baseDips, double scale) {
    if (Off()) return 0;
    return (int)std::ceil(std::max(0.0, GetMetrics().top + 2 - baseDips) * scale);
}

////////////////////////////////////////////////////////////////////////////////
// High resolution icons (read outside the taskbar's thread).

constexpr GUID kAppsFolder = {0x1e87508d, 0x89c2, 0x42f0, {0x8a, 0x7e, 0x64, 0x5a, 0x0f, 0x50, 0xca, 0x58}};

struct IconJob {
    std::wstring id;
    int size;
    winrt::Windows::System::DispatcherQueue queue{nullptr};
};
[[clang::no_destroy]] std::map<std::wstring, Media::ImageSource> g_icons;
[[clang::no_destroy]] std::map<std::wstring, bool> g_iconsAsked;
std::atomic<int> g_iconThreads;
int g_iconPixels = 0;
void StartRendering();

// Premultiplied pixels; returns the share of the picture that is opaque.
double LoadPixels(IShellItemImageFactory* factory, int size, std::vector<BYTE>& p, int& w, int& h) {
    HBITMAP bmp = nullptr;
    if (FAILED(factory->GetImage({size, size}, SIIGBF_ICONONLY | SIIGBF_BIGGERSIZEOK, &bmp))) return 0;
    BITMAP bm{};
    GetObject(bmp, sizeof(bm), &bm);
    w = bm.bmWidth;
    h = std::abs(bm.bmHeight);
    BITMAPINFO bi{{sizeof(BITMAPINFOHEADER), w, -h, 1, 32, BI_RGB}};
    p.resize((size_t)w * h * 4);
    HDC dc = GetDC(nullptr);
    if (!GetDIBits(dc, bmp, 0, h, p.data(), &bi, DIB_RGB_COLORS)) p.clear();
    ReleaseDC(nullptr, dc);
    DeleteObject(bmp);
    bool alpha = false, straight = false;
    for (size_t i = 0; i < p.size(); i += 4) {
        alpha |= p[i + 3] != 0;
        straight |= std::max({p[i], p[i + 1], p[i + 2]}) > p[i + 3];
    }
    size_t opaque = 0;
    for (size_t i = 0; i < p.size(); i += 4) {
        if (!alpha) p[i + 3] = 255;
        else if (straight)
            for (int c = 0; c < 3; c++) p[i + c] = (BYTE)(p[i + c] * p[i + 3] / 255);
        opaque += p[i + 3] > 128;
    }
    return p.empty() ? 0 : opaque * 4.0 / p.size();
}

void CALLBACK LoadIconProc(PTP_CALLBACK_INSTANCE inst, void* param) {
    std::unique_ptr<IconJob> job((IconJob*)param);
    HRESULT co = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    auto pixels = std::make_shared<std::vector<BYTE>>();
    int w = 0, h = 0;
    {
        winrt::com_ptr<IShellItemImageFactory> factory;
        SHCreateItemInKnownFolder(kAppsFolder, 0, job->id.c_str(),
                                  IID_PPV_ARGS(factory.put()));
        if (!factory && job->id.size() > 3 && job->id[1] == L':')
            SHCreateItemFromParsingName(job->id.c_str(), nullptr, IID_PPV_ARGS(factory.put()));
        if (factory) {
            double full = LoadPixels(factory.get(), job->size, *pixels, w, h);
            // Without a large icon, Windows puts the small one in a frame.
            if (job->size > 48) {
                std::vector<BYTE> small_;
                int sw = 0, sh = 0;
                if (LoadPixels(factory.get(), 48, small_, sw, sh) > full * 1.6) {
                    pixels->swap(small_);
                    w = sw;
                    h = sh;
                }
            }
        }
    }
    if (SUCCEEDED(co)) CoUninitialize();
    // What is dispatched holds the module only through the counter: removing
    // the mod waits for it.
    if (!Off() && !pixels->empty()) {
        g_iconThreads++;
        bool ok = false;
        try {
            ok = job->queue.TryEnqueue([id = job->id, pixels, w, h] {
                if (!Off()) Safely(L"Icon", [&] {
                    Media::Imaging::WriteableBitmap wb(w, h);
                    memcpy(wb.PixelBuffer().data(), pixels->data(), pixels->size());
                    wb.Invalidate();
                    g_icons.insert_or_assign(id, wb);
                    for (auto& b : g_bars) b.dirty = true;
                    StartRendering();
                });
                g_iconThreads--;
            });
        } catch (...) {}
        if (!ok) g_iconThreads--;
    }
    g_iconThreads--;
}

Media::ImageSource BigIcon(const std::wstring& id, double scale) {
    int px = std::clamp((int)std::ceil(g_s.tamanho * (g_s.ampliar ? g_s.ampliacao : 1) * scale), 32, 256);
    px = px <= 32 ? 32 : px <= 48 ? 48 : px <= 64 ? 64 : px <= 96 ? 96 : px <= 128 ? 128 : 256;
    if (px > g_iconPixels) {
        g_iconPixels = px;
        g_icons.clear();
        g_iconsAsked.clear();
    }
    if (auto it = g_icons.find(id); it != g_icons.end()) return it->second;
    if (!g_iconsAsked[id]) {
        g_iconsAsked[id] = true;
        auto queue = winrt::Windows::System::DispatcherQueue::GetForCurrentThread();
        if (queue) {
            g_iconThreads++;
            auto* job = new IconJob{id, g_iconPixels, queue};
            if (!TrySubmitThreadpoolCallback(LoadIconProc, job, nullptr)) {
                delete job;
                g_iconThreads--;
            }
        }
    }
    return nullptr;
}

void UpdateIcon(Item& it, double scale) {
    auto img = it.image.get();
    if (!img) return;
    auto now = img.Source();
    if (!g_s.altaResolucao || Off()) {
        if (it.big && now == it.big && it.own) img.Source(it.own);
        it.big = nullptr;
        return;
    }
    if (it.appId.empty()) return;
    if (it.big && now == it.big && it.bigId == it.appId) return;
    if (!it.big || now != it.big) it.own = now;
    auto big = BigIcon(it.appId, scale);
    if (!big) {
        if (it.big && now == it.big && it.own) img.Source(it.own);
        it.big = nullptr;
        return;
    }
    if (std::isnan(img.Width())) return;  // without a fixed size it would grow
    img.Source(big);
    it.big = big;
    it.bigId = it.appId;
}

////////////////////////////////////////////////////////////////////////////////
// Items.

std::wstring MonitorName(HMONITOR m, bool* primary) {
    MONITORINFOEX mi{};
    mi.cbSize = sizeof(mi);
    GetMonitorInfo(m, &mi);
    *primary = mi.dwFlags & MONITORINFOF_PRIMARY;
    return Lower(mi.szDevice);
}

bool RuleApplies(const AppRule& r, const std::wstring& name, bool primary) {
    return r.monitor == L"primary" ? primary
         : r.monitor == L"secondary" ? !primary
         : name.find(r.monitor) != std::wstring::npos;
}

bool BarAllowed(const Bar& b) {
    bool primary;
    std::wstring name = MonitorName(b.mon, &primary);
    for (auto& r : g_s.regras) if (r.noBar && RuleApplies(r, name, primary)) return false;
    return true;
}

bool RuledOut(const Bar& b, const Item& it) {
    if (g_s.regras.empty() || it.kind != Kind::App) return false;
    bool primary;
    std::wstring name = MonitorName(b.mon, &primary);
    std::wstring what = Lower(it.appId + L"|" + it.appName);
    for (auto& r : g_s.regras) {
        bool here = RuleApplies(r, name, primary);
        if (!here || r.noBar) continue;
        bool match = false;
        for (auto& a : r.apps) match |= what.find(a) != std::wstring::npos;
        if (match != r.onlyThese) return true;
    }
    return false;
}

void ResetItem(Item& it) {
    auto el = it.el.get();
    if (!el) return;
    Safely(L"Restore item", [&] {
        if (it.tf && el.RenderTransform() == it.tf)
            el.ClearValue(UIElement::RenderTransformProperty());
        el.ClearValue(UIElement::OpacityProperty());
        el.ClearValue(UIElement::IsHitTestVisibleProperty());
        for (auto& p : it.plates)
            if (auto e = p.el.get()) {
                e.ClearValue(UIElement::OpacityProperty());
                if (p.clip) Hosting::ElementCompositionPreview::GetElementVisual(e).Clip(nullptr);
            }
        if (auto e = it.indicator.get()) e.ClearValue(UIElement::OpacityProperty());
        for (auto v : {it.tile.try_as<wuc::Visual>(), it.mark.try_as<wuc::Visual>()})
            if (v && v.Parent()) v.Parent().Children().Remove(v);
        it.tile = nullptr;
        it.mark = nullptr;
        if (it.implicitAnims)
            Hosting::ElementCompositionPreview::GetElementVisual(el).ImplicitAnimations(it.implicitAnims);
        if (auto img = it.image.get(); img && it.big && img.Source() == it.big && it.own)
            img.Source(it.own);
    });
}

// Windows' search icon is an animation. Made while the taskbar is hidden, as it
// turns to another edge, nothing of it shows: made again once it comes out.
// (Microsoft.UI.Xaml.Controls.IAnimatedVisualPlayer, not in Windows' SDK.)
constexpr GUID kPlayer{0xbf7f8865, 0x7b79, 0x5354, {0x97, 0x88, 0xc2, 0x1e, 0x52, 0x35, 0x91, 0xea}};
void RenewSearchIcon(FrameworkElement const& search) {
    auto icon = FindDown(search, L"Microsoft.UI.Xaml.Controls.AnimatedVisualPlayer", nullptr, 8);
    if (!icon) return;
    winrt::com_ptr<IUnknown> player;
    if (FAILED(((IUnknown*)winrt::get_abi(icon))->QueryInterface(kPlayer, player.put_void()))) return;
    void** vt = *(void***)player.get();
    winrt::com_ptr<IUnknown> source;
    winrt::Windows::UI::Composition::CompositionObject at{nullptr};
    float progress = 0;
    ((HRESULT(WINAPI*)(void*, void**))vt[18])(player.get(), winrt::put_abi(at));
    if (auto set = at.try_as<winrt::Windows::UI::Composition::CompositionPropertySet>()) set.TryGetScalar(L"Progress", progress);
    ((HRESULT(WINAPI*)(void*, void**))vt[8])(player.get(), source.put_void());
    if (!source) return;
    using Put_t = HRESULT(WINAPI*)(void*, void*);
    ((Put_t)vt[9])(player.get(), nullptr);
    ((Put_t)vt[9])(player.get(), source.get());
    ((HRESULT(WINAPI*)(void*, double))vt[24])(player.get(), progress);
    Log(L"Search icon made again, at %.3f", progress);
}

// The phone's button is an extension of the row too, told by what is in it.
bool HasResume(DependencyObject const& e, int depth = 5) {
    if (std::wstring_view(winrt::get_class_name(e)).find(L"CrossDeviceResume") != std::wstring_view::npos) return true;
    for (int i = 0, n = depth ? Media::VisualTreeHelper::GetChildrenCount(e) : 0; i < n; i++)
        if (HasResume(Media::VisualTreeHelper::GetChild(e, i), depth - 1)) return true;
    return false;
}

void ReadItem(Item& it, FrameworkElement const& el) {
    auto cls = winrt::get_class_name(el);
    auto aid = Automation::AutomationProperties::GetAutomationId(el);
    if (cls == L"Taskbar.TaskListButton") {
        it.kind = Kind::App;
        std::wstring_view v(aid);
        if (v.starts_with(L"Appid: ")) v.remove_prefix(7);
        it.appId = v;
        it.appName = Automation::AutomationProperties::GetName(el);
    } else if (cls == L"Taskbar.TaskbarExtensionElement") {
        // The search box is one too: only the tray has the tray in it.
        if (it.kind != Kind::Tray && it.kind != Kind::Search && it.kind != Kind::Resume)
            it.kind = FindDown(el, L"SystemTray.SystemTrayFrame", nullptr, 5) ? Kind::Tray : Kind::Search;
        if (it.kind == Kind::Search && HasResume(el)) it.kind = Kind::Resume;
        it.still = it.kind == Kind::Tray || el.ActualWidth() > 60;
    } else if (aid == L"StartButton") {
        it.kind = Kind::Start;
    } else if (aid == L"WidgetsButton" || cls == L"Taskbar.AugmentedEntryPointButton") {
        it.kind = Kind::Widgets;
    } else if (std::wstring_view(cls).find(L"CrossDeviceResume") != std::wstring_view::npos) {
        it.kind = Kind::Resume;
    }
    auto had = std::exchange(it.plates, {});
    if (it.kind == Kind::Tray || it.kind == Kind::Search) return;
    auto addPlate = [&](FrameworkElement const& e) {
        auto f = std::find_if(had.begin(), had.end(), [&](Plate& p) { return p.el.get() == e; });
        if (f != had.end()) {
            it.plates.push_back(std::move(*f));
            had.erase(f);
        } else {  // Windows makes some of them only when they are needed
            it.plates.push_back({e});
            it.plateNow = -1;
        }
    };
    auto panel = Media::VisualTreeHelper::GetChildrenCount(el) > 0
        ? Media::VisualTreeHelper::GetChild(el, 0).try_as<FrameworkElement>() : nullptr;
    if (!panel) return;
    if (it.kind == Kind::App) {
        int n = Media::VisualTreeHelper::GetChildrenCount(panel);
        winrt::weak_ref<FrameworkElement> ind;
        for (int i = 0; i < n; i++) {
            auto c = Media::VisualTreeHelper::GetChild(panel, i).try_as<FrameworkElement>();
            if (!c) continue;
            auto name = c.Name();
            if (name == L"Icon") {
                if (auto img = c.try_as<Controls::Image>(); img && it.image.get() != img) {
                    it.image = img;
                    it.own = it.big = nullptr;
                }
            } else if (name == L"RunningIndicator") {
                ind = c;
            } else if (c.try_as<Controls::Border>()) {
                addPlate(c);
            }
        }
        it.indicator = ind;
        if (!it.states)
            for (auto const& group : VisualStateManager::GetVisualStateGroups(panel))
                if (group.Name() == L"RunningIndicatorStates") it.states = group;
    } else if (auto p = FindDown(panel, nullptr, L"BackgroundElement", 3)) {
        addPlate(p);
    }
}

bool IsRunning(const Item& it) {
    auto i = it.indicator.get();
    return i && i.Visibility() == Visibility::Visible && i.ActualWidth() > 0;
}

// The tray is one of the row's items in the newest Windows 11, and beside the
// row's frame in the others: there it is put in the row here.
FrameworkElement FindTray(Bar& b) {
    auto tray = b.tray.get();
    if (tray) return tray;
    auto frame = b.frame.get();
    if (!frame) return nullptr;
    tray = FindDown(frame, L"SystemTray.SystemTrayFrame", nullptr);
    b.trayApart = !tray;
    if (!tray)
        if (auto up = Media::VisualTreeHelper::GetParent(frame).try_as<FrameworkElement>())
            tray = FindDown(up, L"SystemTray.SystemTrayFrame", nullptr, 3);
    if (tray) b.tray = tray;
    return tray;
}

void RefreshItems(Bar& b) {
    auto rep = b.repeater.get();
    if (!rep) return;
    int n = Media::VisualTreeHelper::GetChildrenCount(rep);
    for (auto& it : b.items) it.seen = false;
    for (int i = 0; i < n; i++) {
        auto el = Media::VisualTreeHelper::GetChild(rep, i).try_as<FrameworkElement>();
        if (!el) continue;
        void* key = winrt::get_abi(el);
        auto f = std::find_if(b.items.begin(), b.items.end(), [&](Item& x) {
            return x.key == key && x.el.get() == el;
        });
        if (f == b.items.end()) {
            b.items.emplace_back();
            f = std::prev(b.items.end());
            f->el = el;
            f->key = key;
            // Positions are animated here: the repeater's own animation
            // would add a second movement.
            auto visual = Hosting::ElementCompositionPreview::GetElementVisual(el);
            if (auto a = visual.ImplicitAnimations()) {
                f->implicitAnims = a;
                visual.ImplicitAnimations(nullptr);
            }
        }
        f->seen = true;
        const std::wstring before = f->appId;
        ReadItem(*f, el);
        if (b.renewSearch && f->kind == Kind::Search) {
            b.renewSearch = false;
            RenewSearchIcon(el);
        }
#ifdef DEV_LOG
        if (static int n; n < 400) {
            n++;
            Log(L"item %d %s '%s' %s w %.0f h %.0f at %.0f,%.0f vis %d", i, winrt::get_class_name(el).c_str(), el.Name().c_str(),
                Automation::AutomationProperties::GetAutomationId(el).c_str(), el.ActualWidth(), el.ActualHeight(), el.ActualOffset().x, el.ActualOffset().y, (int)el.Visibility());
        }
#endif
        if (f->placed && before != f->appId) {  // a reused button
            f->placed = false;
            f->presence = 0;
        }
    }
    if (auto tray = FindTray(b); tray && b.trayApart) {
        void* key = winrt::get_abi(tray);
        auto f = std::find_if(b.items.begin(), b.items.end(), [&](Item& x) { return x.key == key && x.el.get() == tray; });
        if (f == b.items.end()) {
            b.items.emplace_back();
            f = std::prev(b.items.end());
            f->el = tray;
            f->key = key;
            f->kind = Kind::Tray;
            f->still = f->apart = true;
        }
        f->seen = true;
    }
    std::erase_if(b.items, [](Item& x) {
        if (x.seen) return false;
        ResetItem(x);
        return true;
    });
}

////////////////////////////////////////////////////////////////////////////////
// Clock and tray.

void UpdateTray(Bar& b) {
    auto rep = b.repeater.get();
    if (!rep) return;
    auto tray = FindTray(b);
    if (!tray) return;
    auto vis = [](UIElement const& e, bool on) {
        if (on) e.ClearValue(UIElement::VisibilityProperty());
        else if (e.Visibility() != Visibility::Collapsed) e.Visibility(Visibility::Collapsed);
    };
    const bool clock = g_s.relogio || Off(), icons = g_s.bandeja || Off();
    vis(tray, clock || icons);
    if (auto grid = FindDown(tray, nullptr, L"SystemTrayFrameGrid", 3)) {
        int n = Media::VisualTreeHelper::GetChildrenCount(grid);
        for (int i = 0; i < n; i++) {
            auto c = Media::VisualTreeHelper::GetChild(grid, i).try_as<FrameworkElement>();
            if (!c) continue;
            auto name = c.Name();
            bool isClock = name == L"NotificationCenterButton" || name == L"SecondaryClockStack";
            vis(c, isClock ? clock : icons);
        }
    }
}

////////////////////////////////////////////////////////////////////////////////
// Background.

bool LightTheme() {
    return ReadDword(L"Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
                     L"SystemUsesLightTheme", 0) != 0;
}

// (Asked at every frame: looked at once in a while.)
bool LightNow() {
    static ULONGLONG when;
    static bool light;
    if (const ULONGLONG t = GetTickCount64(); !when || t - when > 1000) when = t, light = LightTheme();
    return light;
}

bool NativeBackground() { return g_s.fundo == L"native"; }

// The background made by Windows, or by a Taskbar Styler theme.
void ShowNative(Bar& b) {
    auto root = b.root.get();
    auto bg = root ? FindDown(root, L"Taskbar.TaskbarBackground", nullptr, 2) : nullptr;
    if (!bg) return;
    if (!NativeBackground()) {
        bg.ClearValue(FrameworkElement::MarginProperty());
        bg.Opacity(0);
        return;
    }
    bg.ClearValue(UIElement::OpacityProperty());
}

wuc::CompositionLinearGradientBrush Gradient(Bar& b, std::initializer_list<std::pair<double, Color>> stops) {
    auto g = b.glass.c.CreateLinearGradientBrush();
    g.MappingMode(wuc::CompositionMappingMode::Absolute);
    for (auto& [at, col] : stops) g.ColorStops().Append(b.glass.c.CreateColorGradientStop((float)at, col));
    b.glass.gradients.push_back(g);
    return g;
}

void StyleGlass(Bar& b) {
    if (!b.host) return;
    ShowNative(b);
    b.host.Visibility(Visibility::Visible);
    Glass& g = b.glass;
    g = {};
    g.c = Hosting::ElementCompositionPreview::GetElementVisual(b.host).Compositor();
    g.root = g.c.CreateContainerVisual();
    g.box = g.c.CreateContainerVisual();
    g.marks = g.c.CreateContainerVisual();
    g.root.Children().InsertAtTop(g.box);
    g.root.Children().InsertAtTop(g.marks);
    for (auto& it : b.items) it.tile = nullptr, it.mark = nullptr;
    g.path = g.c.CreatePathGeometry();
    g.inside = g.c.CreatePathGeometry();
    g.box.Clip(g.c.CreateGeometricClip(g.path));

    Color tint = g_s.cor.value_or(LightTheme() ? Color{255, 0xE6, 0xE6, 0xE6} : Color{255, 0x1F, 0x1F, 0x1F});
    double op = g_s.opacidade, blur = g_s.desfoque, sat = g_s.saturacao;
    const bool liquid = g_s.fundo == L"liquid", clear = g_s.fundo == L"transparent" || NativeBackground();
    if (liquid) {
        op *= 0.5;
        blur *= 2.4;
        sat *= 1.5;
    }
    tint.A = (BYTE)std::lround(255 * op);
    if (!clear) {
        g.back = g.c.CreateSpriteVisual();
        g.back.RelativeSizeAdjustment({1, 1});
        // (With two colours, the glass has none of its own, and they go over it.)
        const Color tint2 = g_s.cor2 ? Color{tint.A, g_s.cor2->R, g_s.cor2->G, g_s.cor2->B} : tint;
        const Color tint1 = tint;
        if (g_s.cor2) tint.A = 0;
        g.back.Brush(g_s.fundo == L"solid" ? g.c.CreateColorBrush(tint).as<wuc::CompositionBrush>()
                                           : BackBrush(g.c, (float)blur, (float)sat, tint));
        g.box.Children().InsertAtTop(g.back);
        if (g_s.cor2) {
            g.tone = g.c.CreateSpriteVisual();
            g.tone.RelativeSizeAdjustment({1, 1});
            g.tone.Brush(g.toneBrush = Gradient(b, {{0, tint1}, {1, tint2}}));
            g.box.Children().InsertAtTop(g.tone);
        }
    }
    const Color white0{0, 255, 255, 255};
    auto white = [](int a) { return Color{(BYTE)a, 255, 255, 255}; };
    const bool shine = (g_s.brilho || liquid) && !clear;
    if (shine) {
        g.light = g.c.CreateSpriteVisual();
        g.light.RelativeSizeAdjustment({1, 1});
        g.light.Brush(g.lightBrush = Gradient(b, {{0, white(0x34)}, {.4, white(0x0C)}, {.6, white0}, {.85, white0}, {1, white(0x12)}}));
        g.box.Children().InsertAtTop(g.light);
    }
    if (g_s.luz > 0 && !clear) {
        g.spot = g.c.CreateSpriteVisual();
        g.spot.Size({kSpot * 2, kSpot * 2});
        auto glow = g.c.CreateRadialGradientBrush();
        const auto level = [](double a) { return Color{(BYTE)std::lround(a * 255 * g_s.luz), 255, 255, 255}; };
        glow.ColorStops().Append(g.c.CreateColorGradientStop(0, level(.6)));
        glow.ColorStops().Append(g.c.CreateColorGradientStop(.45f, level(.18)));
        glow.ColorStops().Append(g.c.CreateColorGradientStop(1, level(0)));
        g.spot.Brush(glow);
        g.spot.Opacity(0);
        g.box.Children().InsertAtTop(g.spot);
    }
    g.lines = g.c.CreateShapeVisual();
    g.lines.RelativeSizeAdjustment({1, 1});
    // Half of each stroke falls outside and is clipped away.
    auto line = [&](double width, wuc::CompositionBrush brush) {
        auto shape = g.c.CreateSpriteShape(g.path);
        shape.StrokeBrush(brush);
        shape.StrokeThickness((float)(width * 2));
        g.lines.Shapes().Append(shape);
    };
    if (shine) {  // the thickness of the glass
        line(7, Gradient(b, {{0, white(0x0E)}, {.5, white(0x05)}, {1, white(0x0A)}}));
        line(3, Gradient(b, {{0, white(0x1C)}, {.5, white(0x08)}, {1, white(0x12)}}));
    }
    if (g_s.borda && !clear) {
        if (g_s.corBorda) line(1, g.c.CreateColorBrush(*g_s.corBorda));
        else if (shine) line(1, Gradient(b, {{0, white(0x90)}, {.45, white(0x2C)}, {1, white(0x50)}}));
        else line(1, Gradient(b, {{0, {0x50, 0x80, 0x80, 0x80}}, {.25, {0x30, 0x40, 0x40, 0x40}}, {1, {0x40, 0x80, 0x80, 0x80}}}));
    }
    g.box.Children().InsertAtTop(g.lines);
    Hosting::ElementCompositionPreview::SetElementChildVisual(b.host, g.root);
    b.dirty = true;
}

// `thick`: height of the taskbar element, in DIPs.
void DrawGlass(Bar& b, const Shape& s, wf::Point hostAt, double thick) {
    Glass& g = b.glass;
    if (!g.box || (g.drawn && s == g.now)) return;
    auto geo = Outline(s, b.edge);
    if (!geo) return;
    g.path.Path(wuc::CompositionPath(winrt::make<GeometrySource>(geo)));
    Shape in = s;  // same origin, so it is measured from the same start
    const double line = std::min({1.0, (s.farC - s.nearC) / 4, (s.end - s.start) / 4});
    in.end -= 2 * line;
    for (auto& part : in.parts) part.end -= 2 * line;
    in.pos -= line;
    in.nearC += line;
    in.farC -= line;
    in.radius = std::max(0.0, s.radius - line);
    if (auto inner = Outline(in, b.edge)) g.inside.Path(wuc::CompositionPath(winrt::make<GeometrySource>(inner)));
    g.now = s;
    g.drawn = true;
    double most = std::max(0.0, s.amp);
    for (auto& part : s.parts) most = std::max(most, part.up);
    const double tall = s.farC + most + 2, w = s.end - s.start;
    const bool vert = Vertical(b), farSide = b.edge == ABE_BOTTOM || b.edge == ABE_RIGHT;
    // The path is measured from the screen edge: that is the origin of the box.
    wf::Numerics::float3 at{(float)s.start, (float)(farSide ? thick : 0), 0};
    if (vert) std::swap(at.x, at.y);
    g.at = {at.x + (float)(vert ? 0 : line), at.y + (float)(vert ? line : 0)};
    at.x -= hostAt.X;
    at.y -= hostAt.Y;
    g.box.Offset(at);
    g.box.Size(vert ? wf::Numerics::float2{(float)tall, (float)w} : wf::Numerics::float2{(float)w, (float)tall});
    // Bars at the bottom or on the right grow towards negative coordinates.
    wf::Numerics::float3 back{};
    if (farSide) (vert ? back.x : back.y) = -(float)tall;
    for (auto v : {g.back.try_as<wuc::Visual>(), g.tone.try_as<wuc::Visual>(), g.light.try_as<wuc::Visual>()}) if (v) v.Offset(back);
    g.lines.Offset(back);
    g.lines.ViewBox(g.lines.ViewBox() ? g.lines.ViewBox() : g.c.CreateViewBox());
    g.lines.ViewBox().Offset({back.x, back.y});
    g.lines.ViewBox().Size(g.box.Size());
    g.lines.ViewBox().Stretch(wuc::CompositionStretch::None);
    g.lines.ViewBox().HorizontalAlignmentRatio(0);
    g.lines.ViewBox().VerticalAlignmentRatio(0);
    const float f = (float)(s.farC + most), n = (float)s.nearC;
    for (size_t i = 0; i < g.gradients.size(); i++) {
        auto& gr = g.gradients[i];
        // Light comes from above. The sheen has its own origin.
        float y0 = b.edge == ABE_BOTTOM ? -f : b.edge == ABE_TOP ? n : 0;
        float y1 = b.edge == ABE_BOTTOM ? -n : b.edge == ABE_TOP ? f : (float)w;
        if ((gr == g.lightBrush || gr == g.toneBrush) && b.edge == ABE_BOTTOM) y0 += (float)tall, y1 += (float)tall;
        gr.StartPoint({0, y0});
        gr.EndPoint({0, y1});
    }
}

// Windows' highlights are squares, made larger with their icons: at the ends of the
// dock, and under the wave, their corners went past the glass. Each one is cut by the
// glass's own outline, which is told where that highlight is.
void CutPlates(Bar& b, Item& it, FrameworkElement const& el, wf::Point repAt) {
    Glass& g = b.glass;
    const bool cut = g.drawn && !NativeBackground() && g_s.fundo != L"transparent";
    for (auto& p : it.plates) {
        auto e = p.el.get();
        if (!e) continue;
        if (!cut) {
            if (p.clip) Hosting::ElementCompositionPreview::GetElementVisual(e).Clip(nullptr);
            p.clip = nullptr;
            p.in = nullptr;
            continue;
        }
        if (p.in != g.inside) {
            p.in = g.inside;
            p.clip = g.c.CreateGeometricClip(g.inside);
            p.scale = 0;
            Hosting::ElementCompositionPreview::GetElementVisual(e).Clip(p.clip);
        }
        // From the frame to the button, whose transform is undone, and to the highlight in it.
        const float S = std::max(0.01f, (float)it.tf.ScaleX());
        const float cx = (float)it.tf.CenterX(), cy = (float)it.tf.CenterY();
        const auto o = el.ActualOffset();
        float px = 0, py = 0;
        for (auto n = e; n && n != el; n = Media::VisualTreeHelper::GetParent(n).try_as<FrameworkElement>()) {
            const auto a = n.ActualOffset();
            px += a.x;
            py += a.y;
        }
        const wf::Numerics::float2 offset{
            cx - px + (g.at.x - (o.x + repAt.X) - (float)it.tf.TranslateX() - cx) / S,
            cy - py + (g.at.y - (o.y + repAt.Y) - (float)it.tf.TranslateY() - cy) / S};
        if (std::abs(p.scale - 1 / S) < 0.0005f && std::abs(p.offset.x - offset.x) < 0.02f && std::abs(p.offset.y - offset.y) < 0.02f) continue;
        p.scale = 1 / S;
        p.offset = offset;
        p.clip.Scale({p.scale, p.scale});
        p.clip.Offset(offset);
    }
}

void RemoveHosts(Controls::Panel const& panel) {
    for (uint32_t i = panel.Children().Size(); i-- > 0;)
        if (auto e = panel.Children().GetAt(i).try_as<FrameworkElement>(); e && e.Name() == kHostName)
            panel.Children().RemoveAt(i);
}

////////////////////////////////////////////////////////////////////////////////
// The window: extra room and region.

bool NativeBackground();
void SetRegion(Bar& b, RECT r) {
    if (b.regionSet && EqualRect(&b.region, &r)) return;
    b.region = r;
    b.regionSet = true;
    HRGN h = CreateRectRgnIndirect(&r);
    const bool own = std::exchange(g_ownMove, true);
    if (!SetWindowRgn(b.wnd, h, TRUE)) DeleteObject(h);
    g_ownMove = own;
}

bool WindowHidden(const Bar& b, const RECT& w) {
    const RECT s = ScreenOf(b);
    switch (b.edge) {
        case ABE_BOTTOM: return w.bottom > s.bottom + 1;
        case ABE_TOP: return w.top < s.top - 1;
        case ABE_LEFT: return w.left < s.left - 1;
        default: return w.right > s.right + 1;
    }
}

// Hiding at an edge with another monitor beyond it, it would end up over there:
// seen on it, and with that one's scale. It goes no further than less than half
// of itself, and what is left of the way is cut from it instead (see ClipBar).
bool Beyond(const Bar& b, const RECT& s) {
    for (int i = 1; i <= 3; i++) {
        const int x = s.left + (s.right - s.left) * i / 4, y = s.top + (s.bottom - s.top) * i / 4;
        const POINT p = b.edge == ABE_BOTTOM ? POINT{x, s.bottom + 1} : b.edge == ABE_TOP ? POINT{x, s.top - 2}
                      : b.edge == ABE_LEFT ? POINT{s.left - 2, y} : POINT{s.right + 1, y};
        if (MonitorFromPoint(p, MONITOR_DEFAULTTONULL)) return true;
    }
    return false;
}

// Where it would be without that.
void Unheld(const Bar& b, RECT* r) {
    OffsetRect(r, b.edge == ABE_LEFT ? -b.held : b.edge == ABE_RIGHT ? b.held : 0,
               b.edge == ABE_TOP ? -b.held : b.edge == ABE_BOTTOM ? b.held : 0);
}

void Stay(Bar& b, WINDOWPOS* p) {
    if (p->flags & SWP_NOMOVE) return;
    b.held = 0;
    const RECT s = ScreenOf(b);
    if (Off() || !Beyond(b, s)) return;
    RECT now;
    GetWindowRect(b.wnd, &now);
    const bool sized = !(p->flags & SWP_NOSIZE);
    const int cx = sized ? p->cx : now.right - now.left, cy = sized ? p->cy : now.bottom - now.top;
    const int most = (Vertical(b) ? cx : cy) * 2 / 5;
    const int out = b.edge == ABE_BOTTOM ? p->y + cy - s.bottom : b.edge == ABE_TOP ? s.top - p->y
                  : b.edge == ABE_LEFT ? s.left - p->x : p->x + cx - s.right;
    b.held = std::max(0, out - most);
    if (b.edge == ABE_BOTTOM) p->y -= b.held;
    else if (b.edge == ABE_TOP) p->y += b.held;
    else if (b.edge == ABE_LEFT) p->x += b.held;
    else p->x -= b.held;
}

// The region: at rest, only the dock takes clicks; with the mouse on it, also the
// room of the magnified icons; hidden or sliding, all but the extra room.
void ClipBar(Bar& b) {
    if (Off()) return;
    const bool roomy = b.hovering || b.lively;
    if (!b.visible || b.line.moved) return SetRegion(b, {});
    RECT w;
    GetWindowRect(b.wnd, &w);
    const int cx = w.right - w.left, cy = w.bottom - w.top;
    RECT r{0, 0, cx, cy};
    const bool hidden = WindowHidden(b, w);
    if (hidden || IsRectEmpty(&b.pill) || !g_s.cliqueVazio || NativeBackground()) {
        if (hidden || !roomy) {
            const int cut = hidden ? b.hiddenPx : b.extra;
            if (b.edge == ABE_BOTTOM) r.top = std::min((int)cut, std::max(0, (int)b.pill.top));
            else if (b.edge == ABE_TOP) r.bottom = cy - b.extra;
            else if (b.edge == ABE_LEFT) r.right = cx - b.extra;
            else r.left = b.extra;
        }
    } else {
        const int m = (int)std::ceil(2 * Scale(b));
        RECT p = b.pill;
        InflateRect(&p, m, m);
        if (b.edge == ABE_BOTTOM) { p.bottom = cy; if (roomy) p.top = 0; }
        else if (b.edge == ABE_TOP) { p.top = 0; if (roomy) p.bottom = cy; }
        else if (b.edge == ABE_LEFT) { p.left = 0; if (roomy) p.right = cx; }
        else { p.right = cx; if (roomy) p.left = 0; }
        if (roomy) {  // room for the icons at the ends
            const int e = (int)std::ceil(g_s.tamanho * g_s.ampliacao * Scale(b));
            if (Vertical(b)) InflateRect(&p, 0, e); else InflateRect(&p, e, 0);
            // In steps, so that it doesn't change on every animation frame.
            p.left &= ~63; p.top &= ~63;
            p.right = (p.right + 63) & ~63; p.bottom = (p.bottom + 63) & ~63;
        }
        IntersectRect(&r, &r, &p);
    }
    if (hidden) {
        if (b.edge == ABE_BOTTOM) r.top += b.held;
        else if (b.edge == ABE_TOP) r.bottom -= b.held;
        else if (b.edge == ABE_LEFT) r.right -= b.held;
        else r.left += b.held;
        RECT s = ScreenOf(b);
        if (Beyond(b, s)) {
            OffsetRect(&s, -w.left, -w.top);
            IntersectRect(&r, &r, &s);
        }
    }
    SetRegion(b, r);
}

// The position chosen by Windows, plus the extra room.
RECT Grow(const Bar& b, RECT r, int extra) {
    switch (b.edge) {
        case ABE_BOTTOM: {
            r.top -= extra;
            // Hidden: a background taller than the taskbar must not show.
            if (r.top + extra >= ScreenOf(b).bottom - 8 && extra + 2 > b.hiddenPx + 2)
                OffsetRect(&r, 0, extra - b.hiddenPx);
            break;
        }
        case ABE_TOP: r.bottom += extra; break;
        case ABE_LEFT: r.right += extra; break;
        case ABE_RIGHT: r.left -= extra; break;
    }
    return r;
}

int Thickness_(const Bar& b, int cx, int cy) { return Vertical(b) ? cx : cy; }

void OnPosChanging(Bar& b, WINDOWPOS* p) {
    if (g_ownMove || (p->flags & (SWP_NOMOVE | SWP_NOSIZE)) == (SWP_NOMOVE | SWP_NOSIZE)) return;
    RECT now;
    GetWindowRect(b.wnd, &now);
    Unheld(b, &now);
    RECT base;
    const bool sized = !(p->flags & SWP_NOSIZE), moved = !(p->flags & SWP_NOMOVE);
    int cx = sized ? p->cx : now.right - now.left, cy = sized ? p->cy : now.bottom - now.top;
    if (cx <= 0 || cy <= 0) return;
    if (!sized) {
        if (Vertical(b)) cx -= b.extra; else cy -= b.extra;
    }
    int x = moved ? p->x : now.left, y = moved ? p->y : now.top;
    if (!moved) {
        if (b.edge == ABE_BOTTOM) y += b.extra;
        if (b.edge == ABE_RIGHT) x += b.extra;
    }
    base = {x, y, x + cx, y + cy};
    // A change of edge or of monitor.
    const bool vertical = cx < cy;
    MONITORINFO mi{sizeof(mi)};
    POINT inner = vertical ? POINT{x + 1, y + cy / 2} : POINT{x + cx / 2, y + 1};
    HMONITOR m = HomeOf(b.wnd);
    if (!m) m = MonitorFromPoint(inner, MONITOR_DEFAULTTONULL);
    if (!m) m = MonitorFromRect(&base, MONITOR_DEFAULTTONEAREST);
    GetMonitorInfo(m, &mi);
    const RECT& s = mi.rcMonitor;
    int edge = vertical ? ((base.left + base.right) / 2 < (s.left + s.right) / 2 ? ABE_LEFT : ABE_RIGHT)
                        : ((base.top + base.bottom) / 2 < (s.top + s.bottom) / 2 ? ABE_TOP : ABE_BOTTOM);
    UINT dx = 96, dy = 96;
    GetDpiForMonitor(m, MDT_EFFECTIVE_DPI, &dx, &dy);
    const double sc = dx / 96.0;
    const int thick = vertical ? cx : cy;
    if (edge != b.edge || m != b.mon) {
        b.arrived = true;
        b.turned = 4;  // (it comes out and goes in as it turns, and only then is it as it stays)
        b.edge = edge;
        b.mon = m;
        b.dirty = true;
        for (auto& i : b.items) i.placed = false;
    }
    if (thick / sc > 200) return;  // a temporary size during a change of edge
    const int extra = WantedExtra(thick / sc, sc);
    const Metrics mt = GetMetrics();
    b.extra = extra;
    // Line of the window where the background starts: when hidden, only what is
    // above it (2 px, transparent) stays on the screen.
    b.hiddenPx = std::max(0, std::min(extra, (int)std::floor(extra + thick - mt.pillFar * sc) - 2));
    base = Grow(b, base, extra);
    p->x = base.left; p->y = base.top;
    p->cx = base.right - base.left; p->cy = base.bottom - base.top;
    p->flags &= ~(SWP_NOMOVE | SWP_NOSIZE);
}

// Sizes the window again for the current options.
void Regrow(Bar& b, bool restore) {
    RECT r;
    GetWindowRect(b.wnd, &r);
    Unheld(b, &r);
    if (b.extra) {
        if (b.edge == ABE_BOTTOM) {
            if (WindowHidden(b, r)) OffsetRect(&r, 0, -(b.extra - b.hiddenPx));
            r.top += b.extra;
        } else if (b.edge == ABE_TOP) r.bottom -= b.extra;
        else if (b.edge == ABE_LEFT) r.right -= b.extra;
        else r.left += b.extra;
    }
    if (restore) {
        g_ownMove = true;
        b.extra = 0;
    } else {
        g_regrow = true;
    }
    SetWindowPos(b.wnd, nullptr, r.left, r.top, r.right - r.left, r.bottom - r.top,
                 SWP_NOZORDER | SWP_NOACTIVATE);
    g_ownMove = g_regrow = false;
}

// A taskbar that isn't as it should be (a monitor plugged in or out, another
// resolution or scale, Explorer moving it in a way not seen here): put right.
void CheckBar(Bar& b) {
    RECT w;
    if (Off() || !GetWindowRect(b.wnd, &w)) return;
    Unheld(b, &w);
    const RECT s = ScreenOf(b);
    const double sc = Scale(b);
    const int thick = Thickness_(b, w.right - w.left, w.bottom - w.top) - b.extra;
    bool wrong = thick > 0 && thick / sc <= 200 && WantedExtra(thick / sc, sc) != b.extra;
    if (b.edge == ABE_BOTTOM) {
        // Neither at the edge nor hidden with its line on the screen.
        const int line = w.top + b.hiddenPx;
        wrong |= line < s.bottom - 8 ? std::abs(w.bottom - s.bottom) > 1 : line >= s.bottom;
    }
    b.wrong = wrong ? b.wrong + 1 : 0;
    if (b.wrong >= 2) {
        b.wrong = 0;
        Log(L"Taskbar %p out of place (%d,%d of %d; extra %d): put right", b.wnd, w.top, w.bottom, s.bottom, b.extra);
        const bool hidden = b.edge == ABE_BOTTOM && w.top + b.hiddenPx >= s.bottom - 8;
        Regrow(b, false);
        GetWindowRect(b.wnd, &w);
        Unheld(b, &w);
        if (b.edge == ABE_BOTTOM) {
            const int cy = w.bottom - w.top;
            const int top = hidden ? s.bottom - 2 - b.hiddenPx : s.bottom - cy;
            if (top != w.top) {
                g_ownMove = true;
                SetWindowPos(b.wnd, nullptr, w.left, top, w.right - w.left, cy, SWP_NOZORDER | SWP_NOACTIVATE);
                g_ownMove = false;
            }
        }
        b.regionSet = false;
        ClipBar(b);
    }
    // The region may have been replaced too.
    RECT box{};
    if (b.regionSet && (GetWindowRgnBox(b.wnd, &box) == ERROR || !EqualRect(&box, &b.region)) &&
        !(IsRectEmpty(&box) && IsRectEmpty(&b.region))) {
        b.regionSet = false;
        ClipBar(b);
    }
}

////////////////////////////////////////////////////////////////////////////////
// Layout and animation.

double Wave(double d) {
    d = std::abs(d) / g_s.raio;
    if (d >= 1) return 0;
    switch (g_s.curva) {
        case 1: return 1 - d;
        case 2: return std::pow(1 - d, 3);
        default: return (std::cos(d * 3.14159265358979) + 1) / 2;
    }
}

#define SET_NUM(obj, prop, value)                                    \
    do {                                                             \
        const double v_ = (value);                                   \
        if (std::abs((obj).prop() - v_) > 0.01) (obj).prop(v_);      \
    } while (0)

void TellIcons(Bar& b, std::vector<std::pair<const Item*, POINT>>&& now) {
    auto same = [](auto& x, auto& y) { return x.first == y.first && x.second.x == y.second.x && x.second.y == y.second.y; };
    if (std::equal(now.begin(), now.end(), b.told.begin(), b.told.end(), same)) return;
    b.told = std::move(now);
    if (!g_shared) {
        g_sharedMap = CreateFileMapping(INVALID_HANDLE_VALUE, nullptr, PAGE_READWRITE, 0, sizeof(SharedIcons), kSharedIconsName);
        if (g_sharedMap) g_shared = (SharedIcons*)MapViewOfFile(g_sharedMap, FILE_MAP_WRITE, 0, 0, 0);
        if (!g_shared) return;
        g_shared->version &= ~1;
    }
    InterlockedIncrement(&g_shared->version);
    LONG n = 0;
    for (auto& bar : g_bars) {
        for (auto& [item, at] : bar.told) {
            if (n == ARRAYSIZE(g_shared->icons)) break;
            auto& out = g_shared->icons[n++];
            out.monitor = (DWORD)(UINT_PTR)bar.mon;
            out.x = at.x;
            out.y = at.y;
            wcsncpy_s(out.appId, item ? item->appId.c_str() : L"", _TRUNCATE);
            wcsncpy_s(out.name, item ? item->appName.c_str() : L"", _TRUNCATE);
        }
    }
    g_shared->count = n;
    g_shared->magic = kSharedIconsMagic;
    InterlockedIncrement(&g_shared->version);
}

// 0 closed, 1 open, 2 in use, 3 asking for attention.
int StateOf(const Item& it) {
    if (it.kind != Kind::App || !IsRunning(it)) return 0;
    if (auto now = it.states ? it.states.CurrentState() : nullptr) {
        const auto name = now.Name();
        std::wstring_view v(name);
        if (v.starts_with(L"No")) return 0;
        if (v.find(L"Attention") != v.npos) return 3;
        return v.starts_with(L"Active") ? 2 : 1;
    }
    const auto i = it.indicator.get();
    return i && i.ActualWidth() > 10 ? 2 : 1;
}

Color Accent() {
    const DWORD v = ReadDword(L"Software\\Microsoft\\Windows\\DWM", L"AccentColor", 0xFFD47800);
    return {255, (BYTE)v, (BYTE)(v >> 8), (BYTE)(v >> 16)};
}

// The tile and the mark of an icon. `along` and `foot`: its centre along the taskbar and
// its foot across it; `size`: its size now.
void DrawMarks(Bar& b, Item& it, double along, double foot, double ground, double size, int state, double seen,
               double thick, wf::Point hostAt, double k) {
    Glass& g = b.glass;
    if (!g.marks) return;
    const bool vert = Vertical(b), farSide = b.edge == ABE_BOTTOM || b.edge == ABE_RIGHT;
    auto place = [&](double m, double c) {
        const double across = farSide ? thick - c : c;
        return vert ? wf::Numerics::float2{(float)(across - hostAt.X), (float)(m - hostAt.Y)}
                    : wf::Numerics::float2{(float)(m - hostAt.X), (float)(across - hostAt.Y)};
    };
    const bool light = LightNow();
    const float ratio = (float)(size / g_s.tamanho);
    if (g_s.azulejo) {
        const float side = (float)(g_s.tamanho + 2 * g_s.folgaAzulejo), round = (float)(side / 2 * g_s.cantosAzulejo);
        if (!it.tile) {
            it.tile = g.c.CreateContainerVisual();
            it.tile.Size({side, side});
            auto shape = g.c.CreateRoundedRectangleGeometry();
            shape.Size({side, side});
            shape.CornerRadius({round, round});
            Color ink = g_s.corAzulejo.value_or(light ? Color{255, 0xF6, 0xF6, 0xF8} : Color{255, 0x20, 0x20, 0x24});
            ink.A = (BYTE)std::lround(255 * g_s.opacidadeAzulejo);
            auto body = g.c.CreateSpriteVisual();
            body.Size({side, side});
            body.Clip(g.c.CreateGeometricClip(shape));
            if (g_s.azulejo == 2) {
                ink.A = (BYTE)(ink.A / 2);
                body.Brush(BackBrush(g.c, 14, 1.3f, ink));
            } else {
                body.Brush(g.c.CreateColorBrush(ink));
            }
            it.tile.Children().InsertAtTop(body);
            if (g_s.azulejo == 2) {
                auto lines = g.c.CreateShapeVisual();
                lines.Size({side, side});
                auto edge = g.c.CreateRoundedRectangleGeometry();
                edge.Offset({.5f, .5f});
                edge.Size({side - 1, side - 1});
                edge.CornerRadius({std::max(0.f, round - .5f), std::max(0.f, round - .5f)});
                auto line = g.c.CreateSpriteShape(edge);
                line.StrokeBrush(g.c.CreateColorBrush({0x48, 255, 255, 255}));
                line.StrokeThickness(1);
                lines.Shapes().Append(line);
                it.tile.Children().InsertAtTop(lines);
            }
            it.tileAt = {-1, -1, -1};
            g.marks.Children().InsertAtBottom(it.tile);
        }
        const auto at = place(along, foot + size / 2);
        const wf::Numerics::float3 now{at.x - side * ratio / 2, at.y - side * ratio / 2, ratio};
        if (std::abs(now.x - it.tileAt.x) + std::abs(now.y - it.tileAt.y) + std::abs(now.z - it.tileAt.z) * 20 > .02f) {
            it.tileAt = now;
            it.tile.Offset({now.x, now.y, 0});
            it.tile.Scale({ratio, ratio, 1});
        }
        if (std::abs(it.tile.Opacity() - (float)seen) > .01f) it.tile.Opacity((float)seen);
    }
    if (!g_s.marca || it.kind != Kind::App) return;
    const bool on = g_s.indicadores && state;
    if (!it.mark) {
        if (!on) return;
        it.mark = g.c.CreateShapeVisual();
        it.mark.Size({160, 160});
        it.markShape = g.c.CreateRoundedRectangleGeometry();
        it.markBody = g.c.CreateSpriteShape(it.markShape);
        it.markInk = g.c.CreateColorBrush();
        if (g_s.marca == 5) it.markBody.StrokeBrush(it.markInk); else it.markBody.FillBrush(it.markInk);
        it.mark.Shapes().Append(it.markBody);
        it.markAt = {-1, -1, -1};
        g.marks.Children().InsertAtTop(it.mark);
    }
    const float seenNow = on ? (float)seen : 0;
    if (std::abs(it.mark.Opacity() - seenNow) > .01f) it.mark.Opacity(seenNow);
    if (!on) return;
    it.use += ((state >= 2 ? 1 : 0) - it.use) * k;
    const double u = it.use, z = g_s.tamanhoMarca;
    double w = 0, h = 0, c = ground / 2 + g_s.distanciaBorda / 2, corner = -1;
    c = g_s.distanciaBorda + std::max(2.5 * z, (ground - g_s.distanciaBorda) / 2);
    switch (g_s.marca) {
        case 1: w = h = (4 + u) * z; break;
        case 2: w = (6 + 10 * u) * z; h = 3 * z; break;
        case 3: w = g_s.tamanho * (.6 + .4 * u); h = 2.5 * z; break;
        case 4: w = (8 + 12 * u) * z; h = 2.5 * z; c = foot + size + 3 + h / 2; break;
        default: {  // around the icon
            const double room = (g_s.azulejo ? g_s.folgaAzulejo : 6) * ratio;
            w = h = size + 2 * room;
            c = foot + size / 2;
            corner = w / 2 * (g_s.azulejo ? g_s.cantosAzulejo : .4);
            if (g_s.marca == 5) {
                it.markBody.StrokeThickness((float)(1.6 * z));
                w = h = w - 1.6 * z;
            }
        }
    }
    if (corner < 0) corner = std::min(w, h) / 2;
    const wf::Numerics::float2 body = vert ? wf::Numerics::float2{(float)h, (float)w} : wf::Numerics::float2{(float)w, (float)h};
    it.markShape.Size(body);
    it.markShape.Offset({80 - body.x / 2, 80 - body.y / 2});
    it.markShape.CornerRadius({(float)corner, (float)corner});
    const auto at = place(along, c);
    const wf::Numerics::float3 now{at.x - 80, at.y - 80, 0};
    if (std::abs(now.x - it.markAt.x) + std::abs(now.y - it.markAt.y) > .02f) it.mark.Offset(it.markAt = now);
    Color a = g_s.corMarcaOutros.value_or(light ? Color{0x90, 0x30, 0x30, 0x30} : Color{0x90, 0xF0, 0xF0, 0xF0}),
          d = state == 3 ? Color{255, 0xFF, 0x8A, 0x3C} : g_s.corMarca.value_or(Accent());
    if (g_s.marca == 6) a.A = (BYTE)(a.A * .35), d.A = (BYTE)(d.A * .45);
    auto mix = [&](BYTE x, BYTE y) { return (BYTE)std::lround(x + (y - x) * u); };
    const Color ink{mix(a.A, d.A), mix(a.R, d.R), mix(a.G, d.G), mix(a.B, d.B)};
    if (it.markInk.Color() != ink) it.markInk.Color(ink);
}

bool Tick(Bar& b, double dt) {
    auto frame = b.frame.get();
    auto rep = b.repeater.get();
    if (!frame || !rep || !b.host || !IsWindow(b.wnd)) return false;
    if (b.dirty) {
        b.dirty = false;
        if (const bool v = BarAllowed(b); v != b.visible) {
            b.visible = v;
            ClipBar(b);
        }
        RefreshItems(b);
        UpdateTray(b);
    }
    const bool vert = Vertical(b);
    const double scale = Scale(b);
    const double len = vert ? frame.ActualHeight() : frame.ActualWidth();
    const double thick = vert ? frame.ActualWidth() : frame.ActualHeight();
    if (len < 50 || thick < 10) return false;
    const Metrics mt = GetMetrics();
    // Distance from the screen edge -> coordinate across the frame.
    auto cross = [&](double d) {
        return b.edge == ABE_BOTTOM || b.edge == ABE_RIGHT ? thick - d : d;
    };

    struct Slot { Item* it; FrameworkElement el{nullptr}; double lay, w, base, size, rest, mag; float crossLay; double crossSize; double beat = 1, leap = 0; int state = 0; };
    std::vector<Slot> row;
    auto repAt = rep.TransformToVisual(frame).TransformPoint({0, 0});
    const double k = 1 - std::exp(-dt * g_s.velocidade);
    bool busy = false;
    for (auto& it : b.items) {
        auto el = it.el.get();
        if (!el) continue;
        auto o = el.ActualOffset();
        auto from = repAt;
        if (it.apart) {
            auto up = Media::VisualTreeHelper::GetParent(el).try_as<UIElement>();
            if (!up) continue;
            from = up.TransformToVisual(frame).TransformPoint({0, 0});
        }
        const double w = vert ? el.ActualHeight() : el.ActualWidth();
        const double at = (vert ? o.y + from.Y : o.x + from.X);
        bool show = w > 1 && at > -1000 && at < len + 3000 && el.Visibility() == Visibility::Visible;
        if (it.kind == Kind::Tray) show = show && (g_s.relogio || g_s.bandeja);
        if (it.kind == Kind::Start) show = show && g_s.iniciar;
        if (it.kind == Kind::Widgets) show = show && g_s.widgets;
        if (it.kind == Kind::Resume) show = show && g_s.continuar;
        if (it.kind == Kind::App)
            show = show && !(g_s.soAbertos && !IsRunning(it)) && !RuledOut(b, it);
        if (it.shown != show || !it.placed) {
            it.shown = show;
            el.IsHitTestVisible(show);
            if (!show) { el.Opacity(0); it.presence = 0; it.placed = true; }
        }
        if (!show) continue;
        Slot s{&it, el, at + w / 2, w};
        s.base = it.still ? 1 : g_s.tamanho / 24;
        // A usual button is 20 wider than its icon: that is the native spacing.
        const double pad = it.still ? 0 : 20;
        s.size = std::max(0.0, w - pad) * s.base;
        s.crossLay = vert ? o.x + from.X : o.y + from.Y;
        s.crossSize = vert ? el.ActualWidth() : el.ActualHeight();
        row.push_back(s);
    }
    if (row.empty()) return false;
    std::stable_sort(row.begin(), row.end(), [](const Slot& a, const Slot& c) {
        if ((a.it->kind == Kind::Tray) != (c.it->kind == Kind::Tray)) return c.it->kind == Kind::Tray;
        return a.lay < c.lay;
    });

    // At rest: icons side by side.
    double total = 0;
    for (auto& s : row) total += s.size + g_s.espaco;
    const double avail = len - 2 * g_s.margemInterna - 8;
    const double fit = total > avail ? avail / total : 1;
    const DWORD al = ReadDword(kAdvanced, L"TaskbarAl", 1);
    double start = (len - total * fit) / 2;
    if (g_s.alinharFim) start = len - total * fit - g_s.margemInterna - 4;
    else if (!al) start = g_s.margemInterna + 4;
    double x = start;
    for (auto& s : row) {
        const double slot = (s.size + g_s.espaco) * fit;
        s.rest = x + slot / 2;
        x += slot;
    }

    {
        MONITORINFO mi{sizeof(mi)};
        RECT wr{};
        GetWindowRect(b.wnd, &wr);
        GetMonitorInfo(MonitorFromWindow(b.wnd, MONITOR_DEFAULTTONEAREST), &mi);
        auto from = frame.TransformToVisual(nullptr).TransformPoint({0, 0});
        const LONG in = std::lround((g_s.distanciaBorda + g_s.altura / 2) * scale);
        auto at = [&](double along) {
            const LONG v = std::lround((along + (vert ? from.Y : from.X)) * scale) + (vert ? wr.top : wr.left);
            return b.edge == ABE_BOTTOM ? POINT{v, mi.rcMonitor.bottom - in} : b.edge == ABE_TOP ? POINT{v, mi.rcMonitor.top + in}
                 : b.edge == ABE_LEFT ? POINT{mi.rcMonitor.left + in, v} : POINT{mi.rcMonitor.right - in, v};
        };
        std::vector<std::pair<const Item*, POINT>> icons;
        for (auto& s : row)
            if (s.it->kind == Kind::App) icons.push_back({s.it, at(s.rest)});
        icons.push_back({nullptr, at(start + total * fit / 2)});
        TellIcons(b, std::move(icons));
    }

    // Mouse.
    POINT pt{};
    GetCursorPos(&pt);
#ifdef DEV_LOG
    if (g_devMouse.y) pt = g_devMouse;
#endif
    POINT cl = pt;
    ScreenToClient(b.wnd, &cl);
    RECT hot = b.pill;
    if (b.hovering) {
        if (b.edge == ABE_BOTTOM) hot.top = 0;
        RECT wr; GetClientRect(b.wnd, &wr);
        if (b.edge == ABE_TOP) hot.bottom = wr.bottom;
        if (b.edge == ABE_LEFT) hot.right = wr.right;
        if (b.edge == ABE_RIGHT) hot.left = 0;
    }
    RECT wr; GetClientRect(b.wnd, &wr);
    if (b.edge == ABE_BOTTOM) hot.bottom = wr.bottom;
    if (b.edge == ABE_TOP) hot.top = 0;
    if (b.edge == ABE_LEFT) hot.left = 0;
    if (b.edge == ABE_RIGHT) hot.right = wr.right;
    RECT win; GetWindowRect(b.wnd, &win);
    bool hover = b.visible && PtInRect(&hot, cl) && !WindowHidden(b, win);
    if (hover) {
        HWND under = GetAncestor(WindowFromPoint(pt), GA_ROOT);
        hover = under == b.wnd || (under && under == b.line.wnd);
#ifdef DEV_LOG
        if (g_devMouse.y) hover = true;
#endif
    }
    // While a button is dragged, the row stands still.
    const bool dragging = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) && hover;
    if (hover != b.hovering) {
        b.hovering = hover;
        if (hover) SetTimer(b.wnd, kHoverTimer, 50, nullptr); else KillTimer(b.wnd, kHoverTimer);
        ClipBar(b);
    }
    auto origin = frame.TransformToVisual(nullptr).TransformPoint({0, 0});
    const double mouse = vert ? cl.y / scale - origin.Y : cl.x / scale - origin.X;
    const bool wave = hover && g_s.ampliar && !dragging;
    if (g_s.onda) {
        // Two springs. A new hover starts where the mouse is.
        if (wave && std::abs(b.waveA) < 0.02) b.wavePos = mouse, b.waveV = 0;
        const double w0 = g_s.ondaVelocidade * 1.15, zeta = 1 - 0.62 * g_s.ondaElastica;
        const double goal = wave ? mouse : b.wavePos;
        const int steps = (int)std::ceil(dt / 0.004);
        for (int i = 0; i < steps; i++) {
            const double h = dt / steps;
            b.waveV += (w0 * w0 * 1.6 * (goal - b.wavePos) - 2 * zeta * w0 * 1.265 * b.waveV) * h;
            b.wavePos += b.waveV * h;
            b.waveAV += (w0 * w0 * ((wave ? 1 : 0) - b.waveA) - 2 * zeta * w0 * b.waveAV) * h;
            b.waveA += b.waveAV * h;
        }
        if (std::abs(b.waveA - (wave ? 1 : 0)) < 0.002 && std::abs(b.waveAV) < 0.02) b.waveA = wave ? 1 : 0, b.waveAV = 0; else busy = true;
        if (std::abs(goal - b.wavePos) < 0.05 && std::abs(b.waveV) < 0.5) b.wavePos = goal, b.waveV = 0; else busy = true;
    }
    b.age += dt;
    const bool lively = std::exchange(b.lively, false);
    double before = 0;
    // Leaving, the icons shrink around the point where the mouse was.
    if (wave) b.anchor = mouse;
    double mm = std::clamp(g_s.onda ? b.wavePos : b.anchor, start, start + total * fit);
    std::vector<double> grow(row.size());
    for (size_t i = 0; i < row.size(); i++) {
        auto& s = row[i];
        double want = 1;
        if (wave && !s.it->still) want = 1 + (g_s.ampliacao - 1) * Wave(mouse - s.rest);
        double& mag = s.it->mag;
        if (g_s.onda) {
            mag = s.it->still ? 1 : std::max(0.85, 1 + (g_s.ampliacao - 1) * b.waveA * Wave(b.wavePos - s.rest));
        } else {
            mag += (want - mag) * k;
            if (std::abs(want - mag) < 0.002) mag = want; else busy = true;
        }
        // Breathing: under a mouse that rests there.
        const bool on = wave && !s.it->still && std::abs(mouse - s.rest) < (s.size + g_s.espaco) * fit / 2;
        s.it->over = on ? s.it->over + dt : 0;
        s.beat = 1;
        if (g_s.respira && on) {
            busy = true;
            if (s.it->over > .5) s.beat = 1 + .035 * std::min(1.0, (s.it->over - .5) * 3) * (1 - std::cos((s.it->over - .5) * 5.2)) ;
        }
        // Like a fan: each icon leans away from the mouse.
        const double lean = g_s.leque && wave && !s.it->still
            ? std::sin(std::clamp((s.rest - mouse) / g_s.raio, -1.0, 1.0) * 3.14159265358979) * 60 * (g_s.ampliacao - 1) : 0;
        s.it->turn += (std::clamp(lean, -40.0, 40.0) - s.it->turn) * k;
        if (std::abs(lean - s.it->turn) < .05) s.it->turn = lean; else if (std::abs(lean) <= 40) busy = true;
        // An app that opens.
        s.state = StateOf(*s.it);
        if (s.it->kind == Kind::App) {
            if (g_s.abertura && s.state && !s.it->running && b.age > 4) s.it->opening = 0;
            if (g_s.abertura && s.state && s.it->running < 0 && b.age > 4) s.it->opening = 0;
            s.it->running = s.state != 0;
        }
        if (s.it->opening >= 0) {
            busy = b.lively = true;
            const double t = s.it->opening += dt;
            if (g_s.abertura == 1) {
                const int n = (int)(t / .42);
                const double u = t / .42 - n;
                if (n >= 3) s.it->opening = -1;
                else s.leap = 4 * u * (1 - u) * .55 * g_s.tamanho * std::pow(.8, n);
            } else {
                if (t > .9) s.it->opening = -1;
                else s.beat *= 1 + .22 * std::sin(t / .9 * 3 * 3.14159265358979) * (1 - t / .9);
            }
        }
        s.mag = mag;
        const double slot = (s.size + g_s.espaco) * fit;
        grow[i] = g_s.salto ? 0 : (mag - 1) * s.size * fit * g_s.espalhar;
        const double l = s.rest - slot / 2;
        before += grow[i] * std::clamp((mm - l) / slot, 0.0, 1.0);
    }
    // What is under the mouse stays in place.
    double shift = -before;
    Shape shape;
    shape.sigma = g_s.ondaAlcance * 0.42;
    shape.pos = b.wavePos;
    double gs = 1e9, ge = -1e9, lastPart = -1;
    const auto markAt = b.host.TransformToVisual(frame).TransformPoint({0, 0});
    for (size_t i = 0; i < row.size(); i++) {
        auto& s = row[i];
        Item& it = *s.it;
        const double target = s.rest + shift + grow[i] / 2;
        shift += grow[i];
        // The resting position is followed smoothly (apps coming and going);
        // the wave's is smooth already.
        if (!it.placed) {
            it.placed = true;
            it.pos = s.rest;
            it.presence = g_s.entradaSaida && b.glassInit ? 0 : 1;
        }
        const double kp = g_s.entradaSaida ? 1 - std::exp(-dt * 14) : 1;
        it.pos += (s.rest - it.pos) * kp;
        if (std::abs(s.rest - it.pos) < 0.05) it.pos = s.rest; else busy = true;
        it.presence += (1 - it.presence) * kp;
        if (it.presence > 0.998) it.presence = 1; else busy = true;
        const double center = it.pos + (target - s.rest);
        // (Jumping, the icon goes up as much as it would have grown.)
        double hop = g_s.salto && !it.still ? (s.mag - 1) * g_s.tamanho * fit : 0;
        hop += s.leap;
        const double S = s.base * fit * (g_s.salto ? 1 : s.mag) * (0.4 + 0.6 * it.presence) * s.beat;

        if (!it.tf || s.el.RenderTransform() != it.tf) {
            it.tf = Media::CompositeTransform();
            s.el.RenderTransformOrigin({0, 0});
            s.el.RenderTransform(it.tf);
        }
        // Scales from the foot of the icon, which stands still.
        const double iconHalf = 12;
        double cNative, cTarget;
        if (it.still) {
            cNative = s.crossSize / 2;
            cTarget = cross((mt.pillNear + mt.pillFar) / 2) - s.crossLay;
        } else {
            const double mid = s.crossSize / 2;
            const bool farSide = b.edge == ABE_BOTTOM || b.edge == ABE_RIGHT;
            cNative = farSide ? mid + iconHalf : mid - iconHalf;
            cTarget = cross(mt.iconNear + g_s.tamanho * (1 - fit) / 2 + hop) - s.crossLay;
        }
        auto& tf = it.tf;
        const double tMain = center - s.lay, tCross = cTarget - cNative;
        SET_NUM(tf, CenterX, vert ? cNative : s.w / 2);
        SET_NUM(tf, CenterY, vert ? s.w / 2 : cNative);
        if (std::abs(tf.ScaleX() - S) > 0.0005) { tf.ScaleX(S); tf.ScaleY(S); }
        SET_NUM(tf, Rotation, vert ? (b.edge == ABE_LEFT ? 1 : -1) * it.turn : b.edge == ABE_TOP ? -it.turn : it.turn);
        SET_NUM(tf, TranslateX, vert ? tCross : tMain);
        SET_NUM(tf, TranslateY, vert ? tMain : tCross);
        if (std::abs(s.el.Opacity() - it.presence) > 0.01 || (it.presence == 1 && s.el.Opacity() != 1))
            s.el.Opacity(it.presence);
        // The highlight behind the icon fades as it grows.
        double plate = g_s.realce ? 1 : 0;
        if (g_s.ampliar && g_s.ampliacao > 1.01) plate *= 1 - std::clamp((s.mag - 1) / (g_s.ampliacao - 1), 0.0, 1.0);
        if (std::abs(plate - it.plateNow) > 0.01) {
            it.plateNow = plate;
            for (auto& p : it.plates) if (auto e = p.el.get()) e.Opacity(plate);
            if (auto e = it.indicator.get()) e.Opacity(g_s.indicadores && !g_s.marca ? 1 : 0);
        }
        UpdateIcon(it, scale);
        if (g_s.onda && b.waveA > 0 && !it.still) {
            // As much crest as this icon needs to stay inside the glass.
            const double tall = mt.iconNear + g_s.tamanho * fit * s.mag * std::max(1.0, s.beat) + CrestMargin() * std::min(1.0, b.waveA) - mt.pillFar;
            const double side = std::max(0.0, std::abs(center - b.wavePos) - s.size * fit * s.mag * 0.1);
            const double u = side / shape.sigma;
            if (tall > 0 && u < 2.2) shape.amp = std::max(shape.amp, tall / std::exp(-u * u / 2));
        }
        const double half = ((s.size * (g_s.salto ? 1 : s.mag) + g_s.espaco) * fit) / 2;
        if (!it.still && (g_s.azulejo || g_s.marca)) {
            const double size = g_s.tamanho * fit * (g_s.salto ? 1 : s.mag) * (0.4 + 0.6 * it.presence) * s.beat;
            DrawMarks(b, it, center, mt.iconNear + g_s.tamanho * (1 - fit) / 2 + hop, mt.iconNear, size, s.state, it.presence, thick, markAt, k);
            if (s.state && std::abs((s.state >= 2 ? 1 : 0) - it.use) > .01) busy = true;
        }
        if (g_s.corte && !NativeBackground()) {
            const double part = it.kind == Kind::Tray ? 2 : it.kind == Kind::App ? 1 : 0;
            const double cut = g_s.folga / 2;
            const double up = g_s.corte == 2 && !it.still ? std::max(0.0, mt.iconNear + hop + g_s.tamanho * fit * (g_s.salto ? 1 : s.mag) + (g_s.altura - g_s.tamanho) / 2 * .8 - mt.pillFar) : 0;
            if (shape.parts.empty() || g_s.corte == 2 || part != lastPart)
                shape.parts.push_back({center - half + cut, center + half - cut, up});
            else shape.parts.back().end = center + half - cut;
            lastPart = part;
        }
        gs = std::min(gs, center - half);
        ge = std::max(ge, center + half);
    }

    // Background: always around the icons that are on the screen.
    gs -= g_s.margemInterna - g_s.espaco * fit / 4;
    ge += g_s.margemInterna - g_s.espaco * fit / 4;
    if (ge - gs < g_s.larguraMinima) {
        const double c = (gs + ge) / 2, w = g_s.larguraMinima >= len ? len : std::min(g_s.larguraMinima, len - 8);
        gs = c - w / 2;
        ge = c + w / 2;
    }
    gs = std::max(gs, 1.0);
    ge = std::min(ge, len - 1);
    if (!shape.parts.empty()) {
        for (auto& part : shape.parts) part.start = std::max(part.start, gs), part.end = std::max(part.start + 4, std::min(part.end, ge));
        if (g_s.corte == 1) shape.parts.front().start = gs, shape.parts.back().end = ge;
        if (g_s.corte == 2) shape.amp = 0;  // each piece grows with its own icon
    }
    b.gs = gs;
    b.ge = ge;
    b.glassInit = true;
    auto hostAt = b.host.TransformToVisual(frame).TransformPoint({0, 0});
    shape.amp = std::min(shape.amp, mt.top - mt.pillFar);
    if (g_s.onda && b.waveA < 0) shape.amp = std::max(-3.0, b.waveA * 12);  // a slight dip on the way back
    shape.start = gs;
    shape.end = ge;
    shape.nearC = mt.pillNear;
    shape.farC = mt.pillFar;
    shape.radius = g_s.cantos;
    DrawGlass(b, shape, hostAt, thick);
    if (auto& spot = b.glass.spot) {
        const double want = wave ? 1 : 0;
        if (b.spot < .02) b.spotPos = mouse;
        b.spot += (want - b.spot) * k;
        b.spotPos += (mouse - b.spotPos) * (wave ? std::min(1.0, k * 1.6) : 0);
        if (std::abs(want - b.spot) < .01) b.spot = want; else busy = true;
        if (wave && std::abs(mouse - b.spotPos) > .3) busy = true;
        spot.Opacity((float)b.spot);
        const double m = b.spotPos - gs, c = (mt.pillNear + mt.pillFar) / 2;
        const bool farSide = b.edge == ABE_BOTTOM || b.edge == ABE_RIGHT;
        const double a = farSide ? -c : c;
        spot.Offset(vert ? wf::Numerics::float3{(float)a - kSpot, (float)m - kSpot, 0} : wf::Numerics::float3{(float)m - kSpot, (float)a - kSpot, 0});
    }
    if (b.lively != lively) ClipBar(b);
    for (auto& s : row) CutPlates(b, *s.it, s.el, repAt);
    const double c1 = std::min(cross(mt.pillNear), cross(mt.pillFar));
    const double L = vert ? c1 : gs, T = vert ? gs : c1;
    const double W = vert ? g_s.altura : ge - gs, H = vert ? ge - gs : g_s.altura;
    RECT pill{(LONG)std::floor((L + origin.X) * scale), (LONG)std::floor((T + origin.Y) * scale),
              (LONG)std::ceil((L + origin.X + W) * scale), (LONG)std::ceil((T + origin.Y + H) * scale)};
    if (!EqualRect(&pill, &b.pill)) {
        b.pill = pill;
        ClipBar(b);
    }
    return busy;
}

////////////////////////////////////////////////////////////////////////////////
// An edge for each monitor. Windows has one setting, the main monitor's here:
// the others' taskbars follow it until the dock is taken elsewhere on one of
// them, which is kept under the monitor's own name. Inside, each of them has its
// place, and its own object with the settings that its buttons are laid out by.

constexpr WCHAR kEdges[] = VITRA_KEY L"\\Edges";
using GetTrayWindow_t = HWND(WINAPI*)(void*);
GetTrayWindow_t CSecondaryTray_GetTrayWindow;
using SetStuckPlace_t = void(WINAPI*)(void*, DWORD);
SetStuckPlace_t SetStuckPlace_Original;
using LoadSecondary_t = HRESULT(WINAPI*)(void*);
LoadSecondary_t LoadSecondary_Original;
using Location_t = int(WINAPI*)(void*);
Location_t Location_Original;
using TellChanged_t = void(WINAPI*)(void*, void* const*, void* const*);
TellChanged_t TellChanged;
void* PutSize;

bool EachItsEdge() {
    return CSecondaryTray_GetTrayWindow && SetStuckPlace_Original && LoadSecondary_Original && Location_Original && TellChanged && PutSize;
}

std::wstring MonitorKey(HMONITOR m) {
    MONITORINFOEX mi{};
    mi.cbSize = sizeof(mi);
    DISPLAY_DEVICE dd{sizeof(dd)};
    if (!GetMonitorInfo(m, &mi)) return {};
    return EnumDisplayDevices(mi.szDevice, 0, &dd, EDD_GET_DEVICE_INTERFACE_NAME) && *dd.DeviceID ? dd.DeviceID : mi.szDevice;
}

// The edge chosen for this one alone (-1: Windows').
int OwnEdge(const Bar& b) {
    if (b.primary || Off() || !EachItsEdge()) return -1;
    const DWORD e = ReadDword(kEdges, MonitorKey(b.mon).c_str(), 99);
    return e <= ABE_BOTTOM ? (int)e : -1;
}

void KeepEdge(const Bar& b, int edge) {
    DWORD d = edge;
    RegSetKeyValue(HKEY_CURRENT_USER, kEdges, MonitorKey(b.mon).c_str(), REG_DWORD, &d, sizeof(d));
}

// Its object: kept by its window, with the part that has GetTrayWindow.
void* OwnOf(HWND wnd) {
    if (!CSecondaryTray_GetTrayWindow) return nullptr;
    auto p = (void**)GetWindowLongPtr(wnd, 0);
    MEMORY_BASIC_INFORMATION mbi;
    if (!p || !VirtualQuery(p, &mbi, sizeof(mbi)) || mbi.State != MEM_COMMIT || mbi.Protect & (PAGE_NOACCESS | PAGE_GUARD)) return nullptr;
    HMODULE m = GetModuleHandle(L"taskbar.dll");
    for (int i = 0; i < 12; i++) {
        HMODULE of = nullptr;
        if (!p[i] || !GetModuleHandleEx(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (PCWSTR)p[i], &of) || of != m) continue;
        auto vt = (void**)p[i];
        for (int k = 0; k < 24; k++) if (vt[k] == (void*)CSecondaryTray_GetTrayWindow && CSecondaryTray_GetTrayWindow(&p[i]) == wnd) return &p[i];
    }
    return nullptr;
}
void FindOwn(Bar& b) { if (!b.own && !b.primary && EachItsEdge()) b.own = OwnOf(b.wnd); }

bool IsBar(HWND h, bool* primary);
HMONITOR HomeOf(HWND wnd) {
    bool primary = false;
    if (!IsBar(wnd, &primary)) return nullptr;
    if (primary) return MonitorFromPoint({0, 0}, MONITOR_DEFAULTTOPRIMARY);
    Bar* b = FindBar(wnd);
    auto own = (BYTE*)(b && b->own ? b->own : OwnOf(wnd));
    if (!own) return nullptr;
    // (Next to its window, in the object.)
    HMONITOR m = *(HMONITOR*)(own + 0x28);
    MONITORINFO mi{sizeof(mi)};
    return m && GetMonitorInfo(m, &mi) ? m : nullptr;
}

// Its buttons are laid out again for the edge it has now. The object tells who
// listens to it; where that is comes from Windows' own code that does it.
void TellSettings(Bar& b) {
    if (!b.settings) return;
    static const auto [toObject, toEvent] = [] {
        std::pair<int, int> at{0, 0};
        auto c = (const BYTE*)PutSize;
        for (int i = 0; i < 0x60; i++) {
            if (!at.first && c[i] == 0x4C && c[i + 1] == 0x8D && c[i + 2] == 0x41) at.first = -(signed char)c[i + 3];
            if (!at.second && c[i] == 0x48 && c[i + 1] == 0x8D && c[i + 2] == 0x99) at.second = *(const int*)(c + i + 3);
        }
        return at;
    }();
    if (toObject <= 0 || toObject > 0x80 || toEvent <= 0 || toEvent > 0x400) return;
    void* sender = (BYTE*)b.settings + toObject;
    void* none = nullptr;
    TellChanged((BYTE*)b.settings + toEvent, &sender, &none);
}

// (On the taskbar's thread, and not from inside its own code.)
void TakeTo(Bar& b, int edge) {
    if (b.primary) {
        // The others stay where they are.
        if (EachItsEdge()) for (auto& o : g_bars) if (!o.primary && OwnEdge(o) < 0) KeepEdge(o, o.edge);
        return PutTaskbarAt(edge);
    }
    if (!EachItsEdge()) return PutTaskbarAt(edge);
    FindOwn(b);
    if (!b.own) return;
    KeepEdge(b, edge);
    SetStuckPlace_Original(b.own, edge);
    TellSettings(b);
}

void WINAPI SetStuckPlace_Hook(void* self, DWORD place) {
    if (Bar* b = FindBar(CSecondaryTray_GetTrayWindow(self))) {
        b->own = self;
        if (const int own = OwnEdge(*b); own >= 0) place = own;
    }
    SetStuckPlace_Original(self, place);
}

// Read again, Windows' setting would take it back there.
thread_local int g_readAs = -1;
HRESULT WINAPI LoadSecondary_Hook(void* self) {
    for (auto& b : g_bars) if (b.own && (BYTE*)b.own >= (BYTE*)self && (BYTE*)b.own < (BYTE*)self + 12 * sizeof(void*)) g_readAs = OwnEdge(b);
    const HRESULT hr = LoadSecondary_Original(self);
    g_readAs = -1;
    return hr;
}
using RegGetValueW_t = decltype(&RegGetValueW);
RegGetValueW_t RegGetValueW_Original;
LSTATUS WINAPI RegGetValueW_Hook(HKEY key, LPCWSTR sub, LPCWSTR value, DWORD flags, LPDWORD type, PVOID data, LPDWORD size) {
    const LSTATUS r = RegGetValueW_Original(key, sub, value, flags, type, data, size);
    if (g_readAs >= 0 && !r && data && value && !wcscmp(value, L"TaskbarLocation")) *(DWORD*)data = g_readAs;
    return r;
}

int WINAPI Location_Hook(void* self) {
    static const DWORD thread = GetWindowThreadProcessId(PrimaryBar(), nullptr);
    if (!Off() && GetCurrentThreadId() == thread) for (auto& b : g_bars) {
        if (b.primary || !b.site) continue;
        if (b.settings != self) {
            if (b.settings) continue;
            // (It keeps who it belongs to among its first members.)
            bool its = false;
            for (int i = 0x40; i <= 0xC0; i += 8) its |= *(void**)((BYTE*)self + i) == b.site;
            if (!its) continue;
            b.settings = self;
        }
        if (const int own = OwnEdge(b); own >= 0) return own;
        break;
    }
    return Location_Original(self);
}

////////////////////////////////////////////////////////////////////////////////
// The line of a hidden dock.

constexpr WCHAR kLineClass[] = L"VitraDockLine";
constexpr UINT_PTR kLineOpen = 1;
constexpr UINT_PTR kHideTimer = 2, kUnhideTimer = 3;
void StartRendering();

// A game, a video: nothing over them.
bool ScreenTaken(const Bar& b) {
    const RECT s = ScreenOf(b);
    HWND h = WindowFromPoint({(s.left + s.right) / 2, (s.top + s.bottom) / 2});
    h = h ? GetAncestor(h, GA_ROOT) : nullptr;
    RECT w;
    if (!h || !GetWindowRect(h, &w) || IsZoomed(h)) return false;
    WCHAR cls[32] = L"";
    GetClassName(h, cls, ARRAYSIZE(cls));
    if (!wcscmp(cls, L"Progman") || !wcscmp(cls, L"WorkerW") || !wcscmp(cls, L"XamlExplorerHostIslandWindow")) return false;
    return w.left <= s.left && w.top <= s.top && w.right >= s.right && w.bottom >= s.bottom;
}

bool LineWanted(const Bar& b) {
    RECT w;
    return g_s.risco && b.visible && !g_s.permanente && !IsRectEmpty(&b.pill) && GetWindowRect(b.wnd, &w) &&
           WindowHidden(b, w) && !ScreenTaken(b);
}

// As long as chosen: a small one at 10, and up to all of the open dock.
double LineLength(const Bar& b, double most, double grown, double more) {
    const double sc = Scale(b), p = g_s.riscoComprimento;
    const double full = std::min<double>(Vertical(b) ? b.pill.bottom - b.pill.top : b.pill.right - b.pill.left, most);
    const double length = p <= 10 ? (24 + 4.8 * p) * sc : 72 * sc + (full - 72 * sc) * (p - 10) / 90;
    return std::min(std::min(length, full) * (1 + grown / 3) + more * sc, full);
}

int NearestEdge(const RECT& s, POINT p) {
    const LONG d[] = {p.x - s.left, p.y - s.top, s.right - p.x, s.bottom - p.y};  // in ABE_'s order
    return (int)(std::min_element(d, d + 4) - d);
}

void DrawLine(Bar& b) {
    Line& l = b.line;
    const double sc = Scale(b), show = l.show;
    // Around it, unseen, room for the mouse.
    const bool upright = l.h > l.w;
    const double grip = 8 * sc, wide = 24 * sc;
    const double hw = std::max(l.w, upright ? grip : l.w + wide) / 2, hh = std::max(l.h, upright ? l.h + wide : grip) / 2;
    RECT r{(LONG)std::floor(l.x - hw), (LONG)std::floor(l.y - hh), (LONG)std::ceil(l.x + hw), (LONG)std::ceil(l.y + hh)};
    MONITORINFO mi{sizeof(mi)};
    if (GetMonitorInfo(l.mon ? l.mon : b.mon, &mi)) IntersectRect(&r, &r, &mi.rcMonitor);
    const int look = (int)(show * 255) | (int)(l.held * 255) << 8 | (int)(l.hover * 255) << 16;
    const auto& own = g_s.riscoCor;
    const DWORD ink = own ? 0xFF000000 | own->R << 16 | own->G << 8 | own->B : 0;
    if (EqualRect(&r, &l.drawn) && look == l.look && !l.moved && ink == l.ink && l.corners == g_s.riscoCantos && l.opacity == g_s.riscoOpacidade) return;
    l.drawn = r;
    l.look = look;
    l.ink = ink;
    l.corners = g_s.riscoCantos;
    l.opacity = g_s.riscoOpacidade;
    const int W = r.right - r.left, H = r.bottom - r.top;
    if (W <= 0 || H <= 0) return;
    BITMAPINFO bi{{sizeof(BITMAPINFOHEADER), W, -H, 1, 32, BI_RGB}};
    void* bits = nullptr;
    HDC dc = CreateCompatibleDC(nullptr);
    HBITMAP bmp = CreateDIBSection(dc, &bi, DIB_RGB_COLORS, &bits, nullptr, 0);
    if (bmp) {
        const bool takes = l.wanted || l.hold || l.armed;
        const double rad = std::min(l.w, l.h) / 2 * g_s.riscoCantos, ex = l.w / 2 - rad, ey = l.h / 2 - rad;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
            const double px = std::abs(r.left + x + 0.5 - l.x) - ex, py = std::abs(r.top + y + 0.5 - l.y) - ey;
            const double d = std::hypot(std::max(px, 0.0), std::max(py, 0.0)) + std::min(std::max(px, py), 0.0) - rad;
            const double in = std::clamp(0.5 - d, 0.0, 1.0), rim = in * std::clamp(1.5 + d, 0.0, 1.0);
            // The island's own gray, seen over dark and light, and its bright rim.
            // One of the user's: that colour, and no rim over it.
            const double a = own ? in : in * (0.74 + 0.14 * l.held), k = 0.55 + 0.2 * l.hover + 0.35 * l.held;
            const double ra = own ? 0 : 0.3 * rim, seen = show * g_s.riscoOpacidade;
            const BYTE al = (BYTE)std::max(takes ? 1.0 : 0.0, std::round((a + ra * (1 - a)) * seen * 255));
            auto part = [&](double c) { return (DWORD)std::min<double>(al, std::round((std::min(c, 1.0) * a * (1 - ra) + ra) * seen * 255)); };
            auto lit = [&](BYTE c) { const double v = c / 255.0; return v + (1 - v) * (0.12 * l.hover + 0.2 * l.held); };
            ((DWORD*)bits)[y * W + x] = own ? al << 24 | part(lit(own->R)) << 16 | part(lit(own->G)) << 8 | part(lit(own->B))
                                            : al << 24 | part(k) * 0x010101;
        }
        HGDIOBJ old = SelectObject(dc, bmp);
        POINT at{r.left, r.top}, zero{};
        SIZE size{W, H};
        BLENDFUNCTION bf{AC_SRC_OVER, 0, 255, AC_SRC_ALPHA};
        UpdateLayeredWindow(l.wnd, nullptr, &at, &size, dc, &zero, 0, &bf, ULW_ALPHA);
        SelectObject(dc, old);
        DeleteObject(bmp);
    }
    DeleteDC(dc);
}

bool LineTick(Bar& b, double dt) {
    Line& l = b.line;
    l.wanted = LineWanted(b);
    if (!l.wanted && !l.armed && !l.hold && !l.asked && l.show <= 0) {
        if (l.wnd && IsWindowVisible(l.wnd)) ShowWindow(l.wnd, SW_HIDE);
        l.placed = false;
        return false;
    }
    if (!l.wnd) {
        l.wnd = CreateWindowEx(WS_EX_LAYERED | WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE, kLineClass, L"", WS_POPUP,
                               0, 0, 1, 1, nullptr, nullptr, g_module, b.wnd);
        if (!l.wnd) return false;
    }
    const double sc = Scale(b);
    POINT pt;
    GetCursorPos(&pt);
    RECT w, s = ScreenOf(b);
    GetWindowRect(b.wnd, &w);
    int edge = b.edge;
    double along = Vertical(b) ? w.top + (b.pill.top + b.pill.bottom) / 2.0 : w.left + (b.pill.left + b.pill.right) / 2.0;
    if (l.moved) {
        l.mon = b.mon;  // (each monitor has its own)
        pt = {std::clamp(pt.x, s.left, s.right - 1), std::clamp(pt.y, s.top, s.bottom - 1)};
        MONITORINFO mi{sizeof(mi)};
        GetMonitorInfo(l.mon, &mi);
        s = mi.rcMonitor;
        const int near_ = NearestEdge(s, pt);
        // Not back and forth at the corners.
        auto away = [&](int e) { return e == ABE_LEFT ? pt.x - s.left : e == ABE_TOP ? pt.y - s.top : e == ABE_RIGHT ? s.right - pt.x : s.bottom - pt.y; };
        if (l.to < 0 || away(near_) + 40 * sc < away(l.to)) l.to = near_;
        edge = l.to;
        const double side = edge == ABE_LEFT || edge == ABE_RIGHT ? s.bottom - s.top : s.right - s.left;
        const double room = std::min(std::max(70 * sc, LineLength(b, side, 1, 40) / 2), side / 2);
        along = edge == ABE_LEFT || edge == ABE_RIGHT ? std::clamp<double>(pt.y, s.top + room, s.bottom - room)
                                                     : std::clamp<double>(pt.x, s.left + room, s.right - room);
    } else if (l.asked) {
        if (b.edge == l.to) {  // there: it opens where it was left
            l.asked = 0;
            l.to = l.before = -1;
            PostMessage(b.wnd, WM_TIMER, kUnhideTimer, 0);
        } else if (GetTickCount64() - l.asked > 2500) {  // a Windows that keeps it at the bottom
            PostMessage(b.wnd, g_msgEdge, l.before, 0);
            l.asked = 0;
            l.to = l.before = -1;
        } else {
            edge = l.to;
            along = edge == ABE_LEFT || edge == ABE_RIGHT ? (s.top + s.bottom) / 2.0 : (s.left + s.right) / 2.0;
        }
    }
    const bool upright = edge == ABE_LEFT || edge == ABE_RIGHT;
    // The mouse on it.
    const double reach = (upright ? l.h : l.w) / 2 + 12 * sc;
    const double off = edge == ABE_LEFT ? pt.x - s.left : edge == ABE_TOP ? pt.y - s.top : edge == ABE_RIGHT ? s.right - 1 - pt.x : s.bottom - 1 - pt.y;
    const bool over = off >= 0 && off < std::max(8.0, g_s.riscoGrossura + 3) * sc && std::abs((upright ? pt.y : pt.x) - along) < reach;
    if (l.hold && !l.armed && (!over || !g_s.risco)) l.hold = false;
    const double goShow = l.wanted || l.moved || l.asked ? 1 : 0, goHover = over || l.armed ? 1 : 0, goHeld = l.moved || l.asked ? 1 : 0;
    bool busy = l.moved || l.asked || l.hold;
    auto near1 = [&](double& v, double goal, double speed, double small) {
        v += (goal - v) * (1 - std::exp(-dt * speed));
        if (std::abs(goal - v) < small) v = goal; else busy = true;
    };
    near1(l.show, goShow, goShow ? 9 : 16, 0.01);
    near1(l.hover, goHover, 18, 0.01);
    near1(l.held, goHeld, 18, 0.01);
    const double length = LineLength(b, upright ? s.bottom - s.top : s.right - s.left, l.hover, 40 * l.held), thick = (g_s.riscoGrossura + 3 * l.hover) * sc;
    const double tw = upright ? thick : length, th = upright ? length : thick;
    const double tx = upright ? (edge == ABE_LEFT ? s.left + thick / 2 : s.right - thick / 2) : along;
    const double ty = upright ? along : (edge == ABE_TOP ? s.top + thick / 2 : s.bottom - thick / 2);
    if (!l.placed || !(l.moved || l.asked || l.held > 0)) {
        l.x = tx; l.y = ty; l.w = tw; l.h = th;
        l.placed = true;
    } else {
        near1(l.x, tx, 24, 0.2); near1(l.y, ty, 24, 0.2); near1(l.w, tw, 24, 0.2); near1(l.h, th, 24, 0.2);
    }
    if (!l.moved && !l.asked && l.held <= 0) l.mon = nullptr;
    DrawLine(b);
    if (!IsWindowVisible(l.wnd)) SetWindowPos(l.wnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
    return busy;
}

// A press on the edge that wasn't a drag belongs to what is under the line.
void PassClick(Line& l) {
    l.hold = l.wanted = false;
    ShowWindow(l.wnd, SW_HIDE);
    const bool swapped = GetSystemMetrics(SM_SWAPBUTTON);
    INPUT in[2]{};
    in[0].type = in[1].type = INPUT_MOUSE;
    in[0].mi.dwFlags = swapped ? MOUSEEVENTF_RIGHTDOWN : MOUSEEVENTF_LEFTDOWN;
    in[1].mi.dwFlags = swapped ? MOUSEEVENTF_RIGHTUP : MOUSEEVENTF_LEFTUP;
    SendInput(2, in, sizeof(INPUT));
}

LRESULT CALLBACK LineProc(HWND wnd, UINT msg, WPARAM wp, LPARAM lp) {
    if (msg == WM_NCCREATE) SetWindowLongPtr(wnd, GWLP_USERDATA, (LONG_PTR)((CREATESTRUCT*)lp)->lpCreateParams);
    Bar* b = FindBar((HWND)GetWindowLongPtr(wnd, GWLP_USERDATA));
    if (!b || b->line.wnd != wnd) return DefWindowProc(wnd, msg, wp, lp);
    Line& l = b->line;
    switch (msg) {
        case WM_MOUSEACTIVATE: return MA_NOACTIVATE;
        case WM_SETCURSOR:
            SetCursor(LoadCursor(nullptr, l.moved ? IDC_SIZEALL : IDC_ARROW));
            return TRUE;
        case WM_MOUSEMOVE: {
            StartRendering();
            POINT pt;
            GetCursorPos(&pt);
            if (!l.armed) {
                // It covers the edge, where the taskbar feels the mouse.
                if (l.wanted && !l.hold && !g_s.riscoClique) { l.hold = true; SetTimer(wnd, kLineOpen, g_s.atrasoMostrar, nullptr); }
            } else if (!l.moved && std::hypot(pt.x - l.from.x, pt.y - l.from.y) > 6 * Scale(*b)) {
                l.moved = true;
                l.to = b->edge;
                b->hovering = false;
                SetCursor(LoadCursor(nullptr, IDC_SIZEALL));
                ClipBar(*b);
            }
            return 0;
        }
        case WM_TIMER:
            KillTimer(wnd, wp);
            if (wp == kLineOpen && l.hold && !l.armed) PostMessage(b->wnd, WM_TIMER, kUnhideTimer, 0);
            return 0;
        case WM_LBUTTONDOWN:
            l.armed = true;
            l.moved = false;
            GetCursorPos(&l.from);
            SetCapture(wnd);
            StartRendering();
            return 0;
        case WM_LBUTTONUP: {
            const bool armed = std::exchange(l.armed, false), moved = std::exchange(l.moved, false);
            const int to = l.to;
            if (moved && to >= 0 && to != b->edge) {
                l.before = b->edge;
                l.asked = GetTickCount64();
            } else l.to = -1;
            ReleaseCapture();
            l.hold = false;
            ClipBar(*b);
            StartRendering();
            RECT w;
            GetWindowRect(b->wnd, &w);
            if (l.asked) PostMessage(b->wnd, g_msgEdge, to, 0);
            else if (armed && !moved && !WindowHidden(*b, w)) PassClick(l);
            else if (armed) PostMessage(b->wnd, WM_TIMER, kUnhideTimer, 0);
            return 0;
        }
        case WM_RBUTTONDOWN: l.hold = false; return 0;
        case WM_CAPTURECHANGED:
            if (l.armed) {  // taken away: it goes back
                l.armed = l.moved = l.hold = false;
                l.to = -1;
                ClipBar(*b);
                StartRendering();
            }
            return 0;
    }
    return DefWindowProc(wnd, msg, wp, lp);
}

void LineClass(bool on) {
    WNDCLASS wc{};
    wc.lpfnWndProc = LineProc;
    wc.hInstance = g_module;
    wc.lpszClassName = kLineClass;
    if (on) RegisterClass(&wc); else UnregisterClass(kLineClass, g_module);
}

void OnRendering(wf::IInspectable const&, wf::IInspectable const&) {
    LARGE_INTEGER now, f;
    QueryPerformanceCounter(&now);
    QueryPerformanceFrequency(&f);
    const double dt = std::clamp((double)(now.QuadPart - g_lastTick.QuadPart) / f.QuadPart, 0.001, 0.05);
    g_lastTick = now;
    bool busy = false;
    for (auto& b : g_bars) Safely(L"Frame", [&] { busy |= Tick(b, dt); busy |= LineTick(b, dt); });
    if (!busy) g_rendering.revoke();
}

void StartRendering() {
    if (Off() || g_rendering) return;
    QueryPerformanceCounter(&g_lastTick);
    g_rendering = Media::CompositionTarget::Rendering(winrt::auto_revoke, OnRendering);
}

////////////////////////////////////////////////////////////////////////////////
// Turning the mod on and off on a taskbar.

void Detach(Bar& b) {
    Safely(L"Release taskbar", [&] {
        b.layout.revoke();
        b.theme.revoke();
        for (auto& i : b.items) ResetItem(i);
        b.items.clear();
        if (auto frame = b.frame.get()) {
            if (b.moved) frame.RemoveHandler(UIElement::PointerMovedEvent(), b.moved);
            frame.ClearValue(FrameworkElement::VerticalAlignmentProperty());
            frame.ClearValue(FrameworkElement::HorizontalAlignmentProperty());
        }
        if (auto root = b.root.get()) {
            if (auto p = root.try_as<Controls::Panel>()) RemoveHosts(p);
            if (auto bg = FindDown(root, L"Taskbar.TaskbarBackground", nullptr, 2))
                { bg.ClearValue(UIElement::OpacityProperty()); bg.ClearValue(FrameworkElement::MarginProperty()); }
        }
        if (Off()) UpdateTray(b);
    });
    b.moved = nullptr;
    b.host = nullptr;
    b.glass = {};
}

void AlignFrame(Bar& b, FrameworkElement const& frame) {
    // The window is larger than the frame, which stays at the screen edge.
    auto va = b.edge == ABE_BOTTOM ? VerticalAlignment::Bottom
            : b.edge == ABE_TOP ? VerticalAlignment::Top : VerticalAlignment::Stretch;
    auto ha = b.edge == ABE_LEFT ? HorizontalAlignment::Left
            : b.edge == ABE_RIGHT ? HorizontalAlignment::Right : HorizontalAlignment::Stretch;
    if (frame.VerticalAlignment() != va) frame.VerticalAlignment(va);
    if (frame.HorizontalAlignment() != ha) frame.HorizontalAlignment(ha);
}

bool Attach(Bar& b) {
    auto xr = GetBarXamlRoot(b.wnd, b.primary);
    auto content = xr ? xr.Content().try_as<FrameworkElement>() : nullptr;
    if (!content) return false;
    auto frame = winrt::get_class_name(content) == L"Taskbar.TaskbarFrame"
        ? content : FindDown(content, L"Taskbar.TaskbarFrame", nullptr);
    if (!frame) return false;
    auto root = FindDown(frame, nullptr, L"RootGrid", 3);
    auto rep = root ? FindDown(root, nullptr, L"TaskbarFrameRepeater", 4) : nullptr;
    auto panel = root.try_as<Controls::Panel>();
    if (!rep || !panel) return false;
    b.frame = frame;
    b.root = root;
    if (!b.primary) {
        b.settings = nullptr;
        b.site = BandSite(b.wnd, false);
        FindOwn(b);
        if (const int own = OwnEdge(b); own >= 0) PostMessage(b.wnd, g_msgEdge, own, 0);
    }
    b.repeater = rep;
    b.tray = nullptr;
    AlignFrame(b, frame);
    ShowNative(b);
    RemoveHosts(panel);
    Controls::Canvas host;
    host.Name(kHostName);
    host.IsHitTestVisible(false);
    host.HorizontalAlignment(HorizontalAlignment::Left);
    host.VerticalAlignment(VerticalAlignment::Top);
    Controls::Grid::SetRowSpan(host, 20);
    Controls::Grid::SetColumnSpan(host, 20);
    panel.Children().InsertAt(0, host);
    b.host = host;
    b.glassInit = false;
    StyleGlass(b);
    HWND wnd = b.wnd;
    b.layout = frame.LayoutUpdated(winrt::auto_revoke, [wnd](auto&&, auto&&) {
        if (Bar* b = FindBar(wnd)) {
            b->dirty = true;
            StartRendering();
        }
    });
    b.theme = frame.ActualThemeChanged(winrt::auto_revoke, [wnd](auto&&, auto&&) {
        if (Bar* b = FindBar(wnd)) Safely(L"Theme", [&] { StyleGlass(*b); });
    });
    b.moved = winrt::box_value(Input::PointerEventHandler([](auto&&, auto&&) { StartRendering(); }));
    frame.AddHandler(UIElement::PointerMovedEvent(), b.moved, true);
    b.dirty = true;
    StartRendering();
    Log(L"Taskbar %p attached (edge %d, extra %d)", b.wnd, b.edge, b.extra);
    return true;
}

LRESULT CALLBACK BarProc(HWND wnd, UINT msg, WPARAM wp, LPARAM lp, DWORD_PTR);

bool IsBar(HWND h, bool* primary) {
    WCHAR c[32];
    if (!GetClassName(h, c, ARRAYSIZE(c))) return false;
    *primary = !_wcsicmp(c, L"Shell_TrayWnd");
    return *primary || !_wcsicmp(c, L"Shell_SecondaryTrayWnd");
}

// Finds new taskbars and those whose XAML was replaced (taskbar's thread).
void Sync() {
    if (Off()) return;
    LineClass(true);  // (Nothing where it is there already.)
    for (auto i = g_bars.begin(); i != g_bars.end();) {
        if (!IsWindow(i->wnd)) { Detach(*i); i = g_bars.erase(i); } else ++i;
    }
    EnumThreadWindows(GetCurrentThreadId(), [](HWND h, LPARAM) -> BOOL {
        bool primary;
        if (!IsBar(h, &primary)) return TRUE;
        Bar* b = FindBar(h);
        if (!b) {
            g_bars.emplace_back();
            b = &g_bars.back();
            b->wnd = h;
            b->primary = primary;
            b->edge = EdgeOf(h, &b->mon);
            WindhawkUtils::SetWindowSubclassFromAnyThread(h, BarProc, 0);
            Regrow(*b, false);
            // Keeps looking until its buttons are there, and after they change.
            if (primary) SetTimer(h, kTimer, 1000, nullptr);
        }
        if (!b->frame.get() || !b->host) Safely(L"Attach taskbar", [&] {
            Detach(*b);
            if (Attach(*b) && b->primary) g_attached = true;
        });
        return TRUE;
    }, 0);
}

void ReapplyAll() {
    for (auto& b : g_bars) Safely(L"Apply again", [&] {
        for (auto& i : b.items) { i.plateNow = -1; i.big = nullptr; }
        b.tray = nullptr;
        Regrow(b, false);
        if (auto f = b.frame.get()) AlignFrame(b, f);
        StyleGlass(b);
        b.dirty = true;
        b.regionSet = false;
        ClipBar(b);
    });
    StartRendering();
}

// Maximized windows leave 2 px for a taskbar that hides by itself, for it to
// paint: nothing paints them here, and the desktop would show as a line. So
// the taskbar isn't registered as such: they use the whole screen, and it is
// still above them, unseen, feeling the mouse. It hides as before.
bool HiddenBarAt(HWND wnd, HMONITOR monitor, UINT message, UINT edge, BOOL on) {
    APPBARDATA data{sizeof(data), wnd};
    data.uEdge = edge;
    MONITORINFO mi{sizeof(mi)};
    GetMonitorInfo(monitor, &mi);
    data.rc = mi.rcMonitor;
    data.lParam = on;
    return SHAppBarMessage(message, &data) == (message == ABM_GETAUTOHIDEBAREX ? (UINT_PTR)wnd : TRUE);
}

bool g_registering;
void RegisterHiddenBar(const Bar& b, bool on) {
    g_registering = true;
    // (Hidden past an edge, Windows may have it on the next monitor, whose own
    // taskbar would be refused that edge, with a message: taken from them all.)
    std::vector<HMONITOR> all;
    EnumDisplayMonitors(nullptr, nullptr, [](HMONITOR m, HDC, LPRECT, LPARAM to) -> BOOL { ((std::vector<HMONITOR>*)to)->push_back(m); return TRUE; }, (LPARAM)&all);
    for (HMONITOR m : all)
        for (UINT edge = ABE_LEFT; edge <= ABE_BOTTOM; edge++)
            if (on ? m == b.mon && edge == (UINT)b.edge && AutoHideOn() : HiddenBarAt(b.wnd, m, ABM_GETAUTOHIDEBAREX, edge, FALSE))
                HiddenBarAt(b.wnd, m, ABM_SETAUTOHIDEBAREX, edge, on);
    g_registering = false;
}

// The taskbar registering itself again.
bool RegistersHiddenBar(const COPYDATASTRUCT* data) {
    // SHAppBarMessage's own format: APPBARDATA with 32-bit handles, then the message.
    constexpr DWORD kWindowAt = 4, kOnAt = 32, kMessageAt = 40;
    if (g_registering || !data || data->dwData != 0 || data->cbData < kMessageAt + sizeof(DWORD) || !data->lpData) return false;
    auto at = [&](DWORD place) { return *(const DWORD*)((const BYTE*)data->lpData + place); };
    const DWORD message = at(kMessageAt);
    return (message == ABM_SETAUTOHIDEBAR || message == ABM_SETAUTOHIDEBAREX) && at(kOnAt) &&
           FindBar((HWND)(LONG_PTR)(LONG)at(kWindowAt));
}

LRESULT CALLBACK BarProc(HWND wnd, UINT msg, WPARAM wp, LPARAM lp, DWORD_PTR) {
    if (msg == g_msgEdge) {
        if (wp == 99 && !Off()) for (auto& o : g_bars) if (const int own = OwnEdge(o); own >= 0) Safely(L"Edge", [&] { TakeTo(o, own); });
        if (Bar* it = FindBar(wnd); it && !Off() && wp <= ABE_BOTTOM) Safely(L"Edge", [&] { TakeTo(*it, (int)wp); });
        return 0;
    }
    if (msg == g_msgApply) {
        Safely(L"Apply", [&] {
            Sync();
            if (wp) ReapplyAll();
            SetTimer(wnd, kTimer, 1000, nullptr);
        });
        return 0;
    }
    if (msg == g_msgLoad) {
        LoadSettings();
        if (!Off()) return 0;
        msg = g_msgRemove;
    }
    if (msg == g_msgRemove) {
        KillTimer(wnd, kTimer);
        g_rendering.revoke();
        for (auto& b : g_bars) {
            Detach(b);
            Regrow(b, true);
            SetWindowRgn(b.wnd, nullptr, TRUE);
            RegisterHiddenBar(b, true);
        }
        g_bars.clear();
        LineClass(false);
        g_icons.clear();
        g_iconsAsked.clear();
        return 0;
    }
    Bar* b = Off() ? nullptr : FindBar(wnd);
    switch (msg) {
        case WM_COPYDATA:
            if (!Off() && RegistersHiddenBar((COPYDATASTRUCT*)lp)) return TRUE;
            break;
        case WM_TIMER:
            if (wp == kHoverTimer) {
                // (The hover also ends where the taskbar hides under the mouse.)
                if (b && b->hovering) StartRendering(); else KillTimer(wnd, wp);
                return 0;
            }
            if (wp == kTimer) {
                if (!Off()) Safely(L"Check", [&] {
                    Sync();
                    // States that change without a new layout (app opened,
                    // rules, native alignment).
                    // Nobody sees a hidden one: it waits for its turn, or to be shown.
                    static unsigned turn;
                    turn++;
                    static bool hiding = AutoHideOn();
                    const bool changed = hiding != AutoHideOn();
                    bool draw = false;
                    for (auto& x : g_bars) {
                        RECT w;
                        if (turn % 5 == 0 || !GetWindowRect(x.wnd, &w) || !WindowHidden(x, w)) x.dirty = draw = true;
                        CheckBar(x);
                        draw |= LineWanted(x) != x.line.wanted;
                        if (GetWindowRect(x.wnd, &w) && WindowHidden(x, w)) x.arrived = false;
                        // Come to another edge, Windows' main taskbar waits for the mouse to pass
                        // before it hides. Asked to; it says no while in use.
                        if (POINT pt; turn % 2 == 0 && x.wnd == PrimaryBar() && x.arrived && AutoHideOn() && !g_s.permanente && !x.line.asked &&
                            GetWindowRect(x.wnd, &w) && !WindowHidden(x, w) && GetCursorPos(&pt) && !PtInRect(&w, pt))
                            PostMessage(x.wnd, WM_TIMER, kHideTimer, 0);
                        // (Registering again is refused as it happens: see WM_COPYDATA.)
                        if (changed || turn < 5 || turn % 10 == 0) RegisterHiddenBar(x, false);
                    }
                    if (draw) StartRendering();
                    if (changed) {
                        hiding = !hiding;
                        if (g_hidingChanged) SetEvent(g_hidingChanged);
                    }
                });
                return 0;
            }
            break;
        case WM_WINDOWPOSCHANGING:
            if (b) {
                // The taskbar undoes movements that it didn't ask for: this mod's
                // don't go through it.
                if (g_ownMove) { Stay(*b, (WINDOWPOS*)lp); return 0; }
                LRESULT r = g_regrow ? 0 : DefSubclassProc(wnd, msg, wp, lp);
                OnPosChanging(*b, (WINDOWPOS*)lp);
                Stay(*b, (WINDOWPOS*)lp);
                return r;
            }
            break;
        case WM_WINDOWPOSCHANGED:
            if (b) {
                LRESULT r = DefSubclassProc(wnd, msg, wp, lp);
                if (b->hovering) {
                    RECT w; GetWindowRect(wnd, &w);
                    if (WindowHidden(*b, w)) b->hovering = false;
                }
                ClipBar(*b);
                if (auto f = b->frame.get()) Safely(L"Align", [&] { AlignFrame(*b, f); });
                StartRendering();
                return r;
            }
            break;
        case WM_SETTINGCHANGE:
        case WM_DISPLAYCHANGE:
        case WM_DPICHANGED:
            if (b) {
                LRESULT r = DefSubclassProc(wnd, msg, wp, lp);
                b->edge = EdgeOf(wnd, &b->mon);
                Safely(L"Change", [&] {
                    if (lp && msg == WM_SETTINGCHANGE && !wcscmp((PCWSTR)lp, L"ImmersiveColorSet")) StyleGlass(*b);
                });
                b->dirty = true;
                StartRendering();
                return r;
            }
            break;
        case WM_NCDESTROY:
            for (auto i = g_bars.begin(); i != g_bars.end(); ++i)
                if (i->wnd == wnd) { Detach(*i); g_bars.erase(i); break; }
            break;
    }
    return DefSubclassProc(wnd, msg, wp, lp);
}

////////////////////////////////////////////////////////////////////////////////
// Showing and hiding.


void Slide(Bar& b, RECT to, int ms, bool show) {
    RECT from;
    GetWindowRect(b.wnd, &from);
    Unheld(b, &from);
    static int depth;
    if (EqualRect(&from, &to)) return;
    if (depth || ms <= 0) ms = 0;
    depth++;
    LARGE_INTEGER f, t0, t;
    QueryPerformanceFrequency(&f);
    QueryPerformanceCounter(&t0);
    for (double p = 0; p < 1;) {
        if (ms) DwmFlush();
        QueryPerformanceCounter(&t);
        p = ms ? std::min(1.0, (double)(t.QuadPart - t0.QuadPart) * 1000 / f.QuadPart / ms) : 1;
        const double e = show ? 1 - std::pow(1 - p, 4) : p * p * (3 - 2 * p);
        auto mix = [&](LONG a, LONG c) { return (LONG)std::lround(a + (c - a) * e); };
        g_ownMove = true;
        SetWindowPos(b.wnd, nullptr, mix(from.left, to.left), mix(from.top, to.top),
                     to.right - to.left, to.bottom - to.top, SWP_NOZORDER | SWP_NOACTIVATE);
        g_ownMove = false;
    }
    depth--;
}

using SlideWindow_t = void(WINAPI*)(void*, HWND, const RECT*, HMONITOR, bool, bool);
SlideWindow_t SlideWindow_Original;
void WINAPI SlideWindow_Hook(void* self, HWND wnd, const RECT* rect, HMONITOR mon, bool show, bool animate) {
    Bar* b = Off() ? nullptr : FindBar(wnd);
    if (!b) return SlideWindow_Original(self, wnd, rect, mon, show, animate);
    if (show && g_s.permanente) {
        PostMessage(wnd, WM_TIMER, kHideTimer, 0);
        return;
    }
    if (MONITORINFO mi{sizeof(mi)}; mon && GetMonitorInfo(mon, &mi)) b->mon = mon;
    Log(L"Slide %p show=%d animate=%d (%d,%d)", wnd, show, animate, rect->top, rect->bottom);
    if (show) b->dirty = true;
    // A maximized app that draws its own title (without the menu in its style) looks to Windows like a
    // game in full screen: the taskbar leaves the front and would open behind it.
    if (show && !(GetWindowLongPtr(wnd, GWL_EXSTYLE) & WS_EX_TOPMOST) && !ScreenTaken(*b))
        SetWindowPos(wnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOOWNERZORDER);
    if (show && b->turned) b->turned--, b->renewSearch = true;
    if (animate) {
        Slide(*b, Grow(*b, *rect, b->extra), show ? g_s.duracaoMostrar : g_s.duracaoOcultar, show);
    }
    SlideWindow_Original(self, wnd, rect, mon, show, false);
    if ((b = FindBar(wnd))) ClipBar(*b);
}

using SetTimer_t = decltype(&SetTimer);
SetTimer_t SetTimer_Original;
UINT_PTR WINAPI SetTimer_Hook(HWND h, UINT_PTR id, UINT ms, TIMERPROC proc) {
    if (h && (id == kHideTimer || id == kUnhideTimer) && !Off()) {
        bool primary;
        if (IsBar(h, &primary)) {
            ms = id == kHideTimer ? g_s.atrasoOcultar : g_s.atrasoMostrar;
            // Only a click on the line opens it: the mouse by the edge doesn't, unless it brings something.
            if (id == kUnhideTimer && g_s.riscoClique && GetAsyncKeyState(VK_LBUTTON) >= 0 && GetAsyncKeyState(VK_RBUTTON) >= 0)
                if (Bar* b = FindBar(h); b && LineWanted(*b)) return id;
        }
    }
    return SetTimer_Original(h, id, ms, proc);
}

using StartTaskbar_t = void(WINAPI*)(void*);
StartTaskbar_t StartTaskbar_Original;
void WINAPI StartTaskbar_Hook(void* self) {
    StartTaskbar_Original(self);
    Safely(L"New taskbar", [] { Sync(); });
}

using InitModelAndHost_t = void(WINAPI*)(void*, void*);
InitModelAndHost_t InitModelAndHost_Original;
void WINAPI InitModelAndHost_Hook(void* self, void* model) {
    InitModelAndHost_Original(self, model);
    Safely(L"New taskbar", [] { Sync(); });
}

// Newer Windows hide the taskbar at the bottom only: on another edge it stays,
// and pushes the windows aside. The rest of Windows' code hides it anywhere, as
// it always did; what stops it is one switch, seen as off while the dock is on.
using OnlyAtBottom_t = bool(WINAPI*)(void*);
OnlyAtBottom_t OnlyAtBottom_Original;
bool WINAPI OnlyAtBottom_Hook(void* self) {
    return Off() ? OnlyAtBottom_Original(self) : false;
}

// Windows looks at it as the taskbar changes edge: there and back, for one that
// was on another edge already.
void LookAtEdgeAgain() {
    const DWORD edge = ReadDword(kAdvanced, L"TaskbarLocation", ABE_BOTTOM);
    HWND h = PrimaryBar();
    // (The other monitors' own edges come and go with the dock too.)
    DWORD own = 0;
    HKEY key;
    if (!RegOpenKeyEx(HKEY_CURRENT_USER, kEdges, 0, KEY_READ, &key)) {
        RegQueryInfoKey(key, nullptr, nullptr, nullptr, nullptr, nullptr, nullptr, &own, nullptr, nullptr, nullptr, nullptr);
        RegCloseKey(key);
    }
    if (!h || edge > ABE_BOTTOM || (edge == ABE_BOTTOM && !own)) return;
    DWORD_PTR done;
    for (DWORD e : {(DWORD)(edge == ABE_BOTTOM ? ABE_TOP : ABE_BOTTOM), edge}) SendMessageTimeout(h, kTaskbarSetting, kSettingLocation, e, SMTO_ABORTIFHUNG, 3000, &done);
    if (own && !Off()) SendMessageTimeout(h, g_msgEdge, 99, 0, SMTO_ABORTIFHUNG, 3000, &done);
}

////////////////////////////////////////////////////////////////////////////////
// Windhawk.

bool HookSymbolsAll() {
    HMODULE m = LoadLibraryEx(L"taskbar.dll", nullptr, LOAD_LIBRARY_SEARCH_SYSTEM32);
    if (!m) return false;
    // taskbar.dll
    WindhawkUtils::SYMBOL_HOOK h[] = {
        {{LR"(const CTaskBand::`vftable'{for `ITaskListWndSite'})"}, &CTaskBand_ITaskListWndSite_vftable},
        {{LR"(const CSecondaryTaskBand::`vftable'{for `ITaskListWndSite'})"}, &CSecondaryTaskBand_ITaskListWndSite_vftable},
        {{LR"(public: virtual class std::shared_ptr<class TaskbarHost> __cdecl CTaskBand::GetTaskbarHost(void)const )"}, &CTaskBand_GetTaskbarHost},
        {{LR"(public: virtual class std::shared_ptr<class TaskbarHost> __cdecl CSecondaryTaskBand::GetTaskbarHost(void)const )"}, &CSecondaryTaskBand_GetTaskbarHost},
        {{LR"(public: int __cdecl TaskbarHost::FrameHeight(void)const )"}, &TaskbarHost_FrameHeight},
        {{LR"(public: void __cdecl std::_Ref_count_base::_Decref(void))"}, &std__Ref_count_base__Decref},
        {{LR"(public: virtual void __cdecl TrayUI::StartTaskbar(void))"}, &StartTaskbar_Original, StartTaskbar_Hook},
        {{LR"(public: virtual void __cdecl CSecondaryTray::InitModelAndHost(struct winrt::WindowsUdk::UI::Shell::TaskbarModel))"}, &InitModelAndHost_Original, InitModelAndHost_Hook},
        {{LR"(public: virtual void __cdecl TrayUI::SlideWindow(struct HWND__ *,struct tagRECT const *,struct HMONITOR__ *,bool,bool))"}, &SlideWindow_Original, SlideWindow_Hook},
        {{LR"(public: bool __cdecl wil::details::FeatureImpl<struct __WilFeatureTraits_Feature_61970341>::__private_IsEnabled(void))"}, &OnlyAtBottom_Original, OnlyAtBottom_Hook, true},
        {{LR"(public: virtual struct HWND__ * __cdecl CSecondaryTray::GetTrayWindow(void))"}, &CSecondaryTray_GetTrayWindow, nullptr, true},
        {{LR"(public: virtual void __cdecl CSecondaryTray::SetStuckPlace(unsigned long))"}, &SetStuckPlace_Original, SetStuckPlace_Hook, true},
        {{LR"(private: long __cdecl CSecondaryTray::_LoadSettings(void))"}, &LoadSecondary_Original, LoadSecondary_Hook, true},
        {{LR"(public: enum winrt::WindowsUdk::UI::Shell::TaskbarLocation __cdecl winrt::WindowsUdk::UI::Shell::implementation::TaskbarSettings::Location(void))"}, &Location_Original, Location_Hook, true},
        {{LR"(public: void __cdecl winrt::event<struct winrt::Windows::Foundation::TypedEventHandler<struct winrt::WindowsUdk::UI::Shell::TaskbarSettings,struct winrt::Windows::Foundation::IInspectable> >::operator()<struct winrt::WindowsUdk::UI::Shell::TaskbarSettings,std::nullptr_t>(struct winrt::WindowsUdk::UI::Shell::TaskbarSettings const &,std::nullptr_t const &))"}, &TellChanged, nullptr, true},
        {{LR"(public: virtual int __cdecl winrt::impl::produce<struct winrt::WindowsUdk::UI::Shell::implementation::TaskbarSettings,struct winrt::WindowsUdk::UI::Shell::ITaskbarSettings>::put_Size(int))"}, &PutSize, nullptr, true},
    };
    return WindhawkUtils::HookSymbols(m, h, ARRAYSIZE(h));
}

HWND PrimaryBar() {
    HWND h = nullptr;
    while ((h = FindWindowEx(nullptr, h, L"Shell_TrayWnd", nullptr))) {
        DWORD pid;
        GetWindowThreadProcessId(h, &pid);
        if (pid == GetCurrentProcessId()) return h;
    }
    return nullptr;
}

// In the browsers and the apps made with Chromium. When no taskbar is registered
// as hidden (see RegisterHiddenBar) they look at the taskbar's state instead, and
// leave its 2 px all the same. The answer is changed only then, so with the dock
// off or removed nothing changes.
bool g_guest;
decltype(&SHAppBarMessage) SHAppBarMessage_Original;
UINT_PTR WINAPI SHAppBarMessage_Hook(DWORD message, PAPPBARDATA data) {
    UINT_PTR answer = SHAppBarMessage_Original(message, data);
    if (message != ABM_GETSTATE || !(answer & ABS_AUTOHIDE)) return answer;
    MONITORINFO mi{sizeof(mi)};
    if (!GetMonitorInfo(MonitorFromWindow(FindWindow(L"Shell_TrayWnd", nullptr), MONITOR_DEFAULTTOPRIMARY), &mi)) return answer;
    for (UINT edge = ABE_LEFT; edge <= ABE_BOTTOM; edge++) {
        APPBARDATA ask{sizeof(ask)};
        ask.uEdge = edge;
        ask.rc = mi.rcMonitor;
        if (SHAppBarMessage_Original(ABM_GETAUTOHIDEBAREX, &ask)) return answer;
    }
    return answer & ~ABS_AUTOHIDE;
}

// Windows' settings say that hiding needs the taskbar at the bottom. It hides on
// every edge: the note, which belongs to the bar made for touch, goes away while
// the dock is on. (It is two: a bar when the taskbar is elsewhere, and a line of help
// when it is at the bottom.) The page asks each option what it shows by name.
constexpr GUID kSettingItem{0x40C037CC, 0xD8BF, 0x489E, {0x86, 0x97, 0xD6, 0x6B, 0xAA, 0x32, 0x21, 0xBF}};
constexpr int kGetValueAt = 13;
using GetValue_t = HRESULT(WINAPI*)(void*, HSTRING, IInspectable**);
GetValue_t GetValue_Original;
HRESULT WINAPI GetValue_Hook(void* self, HSTRING name, IInspectable** value) {
    PCWSTR n = WindowsGetStringRawBuffer(name, nullptr);
    std::wstring on;
    if (value && (!wcscmp(n, L"IsInfoBarOpen") || !wcscmp(n, L"IsInfoBarApplicable") || !wcscmp(n, L"IsAdditionalDescriptionApplicable")) && !(UserValue(L"enabled", &on) && on == L"0")) {
        *value = (IInspectable*)winrt::detach_abi(winrt::box_value(false));
        return S_OK;
    }
    return GetValue_Original(self, name, value);
}

// Newer pages have the same words written in them, whatever the options say, under
// the box for hiding: that note is taken out of the page as it is laid out.
struct Page {
    winrt::weak_ref<FrameworkElement> root, note;
    winrt::event_token token{};
    bool looking = false;
};
Page g_page;  // of the thread of the Settings window
winrt::Windows::UI::Core::CoreDispatcher g_pageThread{nullptr};

FrameworkElement FindIn(DependencyObject const& at, bool (*is)(FrameworkElement const&), int depth) {
    const int n = depth > 0 ? Media::VisualTreeHelper::GetChildrenCount(at) : 0;
    for (int i = 0; i < n; i++) {
        auto c = Media::VisualTreeHelper::GetChild(at, i);
        auto e = c.try_as<FrameworkElement>();
        if (e && is(e)) return e;
        if (auto f = FindIn(c, is, depth - 1)) return f;
    }
    return nullptr;
}
bool IsHideBox(FrameworkElement const& e) {
    const auto id = Automation::AutomationProperties::GetAutomationId(e);
    return std::wstring_view(id).starts_with(L"SystemSettings_Taskbar_Autohide_");
}
bool IsNote(FrameworkElement const& e) {
    return winrt::get_class_name(e) == L"Microsoft.UI.Xaml.Controls.InfoBar";
}
void LookForNote() try {
    if (auto n = g_page.note.get(); n && n.IsLoaded()) return;
    auto root = g_page.root.get();
    auto box = root ? FindIn(root, IsHideBox, 80) : nullptr;
    if (!box) return;
    // (The first with this name is the whole row, with the box and the note.)
    if (auto n = FindIn(box, IsNote, 20)) {
        n.Visibility(Visibility::Collapsed);
        g_page.note = n;
        Log(L"Settings: note taken out");
    }
} catch (...) {
    Log(L"Settings: %08X", (unsigned)winrt::to_hresult());
}
void WatchPage() {
    std::wstring on;
    if (UserValue(L"enabled", &on) && on == L"0") return;
    static std::atomic<bool> once;
    if (once.exchange(true)) return;
    try {
        g_pageThread = winrt::Windows::ApplicationModel::Core::CoreApplication::MainView().Dispatcher();
        g_pageThread.RunAsync(winrt::Windows::UI::Core::CoreDispatcherPriority::Normal, [] {
            try {
                auto root = Window::Current().Content().try_as<FrameworkElement>();
                if (!root) once = false;  // (too early: at the next option)
                if (!root || g_unloading) return;
                g_page.root = root;
                g_page.token = root.LayoutUpdated([](auto&&, auto&&) {
                    // Once for all that changed together.
                    if (std::exchange(g_page.looking, true)) return;
                    g_pageThread.RunAsync(winrt::Windows::UI::Core::CoreDispatcherPriority::Low, [] {
                        g_page.looking = false;
                        if (!g_unloading) LookForNote();
                    });
                });
                Log(L"Settings: watching the page");
                LookForNote();
            } catch (...) {
                Log(L"Settings: no page, %08X", (unsigned)winrt::to_hresult());
            }
        });
    } catch (...) {
        Log(L"Settings: no thread, %08X", (unsigned)winrt::to_hresult());
        once = false;
    }
}
void LeavePage() {
    if (!g_pageThread) return;
    g_unloading = true;
    HANDLE done = CreateEvent(nullptr, TRUE, FALSE, nullptr);
    try {
        g_pageThread.RunAsync(winrt::Windows::UI::Core::CoreDispatcherPriority::High, [done] {
            try {
                if (auto r = g_page.root.get(); r && g_page.token) r.LayoutUpdated(g_page.token);
                if (auto n = g_page.note.get()) n.Visibility(Visibility::Visible);
            } catch (...) {
            }
            g_page = {};
            SetEvent(done);
        });
    } catch (...) {
        SetEvent(done);
    }
    // A Settings window in the background is asleep: what it still has to call stays.
    if (WaitForSingleObject(done, 2000) != WAIT_OBJECT_0) {
        HMODULE self;
        GetModuleHandleEx(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_PIN, (PCWSTR)LeavePage, &self);
    } else {
        CloseHandle(done);
    }
    g_pageThread = nullptr;
}

using GetSetting_t = HRESULT(WINAPI*)(HSTRING, IUnknown**, HSTRING, void*);
GetSetting_t GetSetting_Original;
HRESULT WINAPI GetSetting_Hook(HSTRING id, IUnknown** item, HSTRING a, void* b) {
    const HRESULT hr = GetSetting_Original(id, item, a, b);
    static std::atomic<bool> once;
    WatchPage();
    if (SUCCEEDED(hr) && item && *item && !wcscmp(WindowsGetStringRawBuffer(id, nullptr), L"SystemSettings_DesktopTaskbar_ExpandableTaskbar")) {
        winrt::com_ptr<IUnknown> it;
        if (SUCCEEDED((*item)->QueryInterface(kSettingItem, it.put_void())) && !once.exchange(true)) {
            WindhawkUtils::SetFunctionHook((GetValue_t)(*(void***)it.get())[kGetValueAt], GetValue_Hook, &GetValue_Original);
            Wh_ApplyHookOperations();
        }
    }
    return hr;
}

BOOL InSettings() {
    HMODULE m = LoadLibraryEx(L"SettingsHandlers_DesktopTaskbar.dll", nullptr, LOAD_LIBRARY_SEARCH_SYSTEM32);
    auto get = m ? (GetSetting_t)GetProcAddress(m, "GetSetting") : nullptr;
    return get && WindhawkUtils::SetFunctionHook(get, GetSetting_Hook, &GetSetting_Original);
}

BOOL Wh_ModInit() {
    WCHAR path[MAX_PATH]{};
    GetModuleFileName(nullptr, path, MAX_PATH);
    PCWSTR name = wcsrchr(path, L'\\');
    if (_wcsicmp(name ? name + 1 : path, L"explorer.exe")) {
        g_guest = true;
        if (!_wcsicmp(name ? name + 1 : path, L"SystemSettings.exe")) return InSettings();
        // Only the process with the windows.
        if (wcsstr(GetCommandLine(), L"--type=")) return FALSE;
        WindhawkUtils::SetFunctionHook(SHAppBarMessage, SHAppBarMessage_Hook, &SHAppBarMessage_Original);
        return TRUE;
    }
    LoadSettings();
    if (!HookSymbolsAll()) {
        Log(L"Taskbar symbols not found: the mod won't be applied");
        return FALSE;
    }
    WindhawkUtils::SetFunctionHook(SetTimer, SetTimer_Hook, &SetTimer_Original);
    auto get = (RegGetValueW_t)GetProcAddress(GetModuleHandle(L"kernelbase.dll"), "RegGetValueW");
    if (get) WindhawkUtils::SetFunctionHook(get, RegGetValueW_Hook, &RegGetValueW_Original);
    return TRUE;
}

void Wh_ModAfterInit() {
    if (g_guest) return;
    if (HWND h = PrimaryBar()) {
        WindhawkUtils::SetWindowSubclassFromAnyThread(h, BarProc, 0);
        if (!Off()) {
            SendMessage(h, g_msgApply, 1, 0);
            ApplyNativeSettings();
            if (OnlyAtBottom_Original) LookAtEdgeAgain();
        }
    }
    g_watchStop = CreateEvent(nullptr, TRUE, FALSE, nullptr);
    g_watchThread = CreateThread(nullptr, 0, WatchUserValues, nullptr, 0, nullptr);
}

// The settings are read on the taskbar's thread, which is the one using them.
void SettingsChanged() {
    static std::mutex one;
    std::lock_guard lock(one);
    HWND h = PrimaryBar();
    if (!h) return;
    const bool was = !Off();
    SendMessage(h, g_msgLoad, 0, 0);
    const bool again = was == Off() && OnlyAtBottom_Original;
    if (g_unloading || !g_s.ligado) {
        GiveClockBack();
        if (again) LookAtEdgeAgain();
        return;
    }
    ApplyNativeSettings();
    SendMessage(h, g_msgApply, 1, 0);
    if (again) LookAtEdgeAgain();
}

void TryAgain() {
    // Off: nothing to wait for. (Turned on, the change of the value applies it.)
    if (!g_s.ligado) g_attached = true;
    else if (PrimaryBar()) SettingsChanged();
}

void Wh_ModSettingsChanged() {
    if (g_guest) return;
    ForgetUserValuesChangedInWindhawk();
    SettingsChanged();
}

void Wh_ModUninit() {
    if (g_guest) return;
    LeavePage();
    SetEvent(g_watchStop);
    // The thread may be waiting for the taskbar, which is not blocked here.
    WaitForSingleObject(g_watchThread, INFINITE);
    CloseHandle(g_watchThread);
    CloseHandle(g_watchStop);
    HWND h = PrimaryBar();
    g_unloading = true;
    GiveClockBack();
    if (h) {
        std::vector<HWND> bars;
        for (HWND s = nullptr; (s = FindWindowEx(nullptr, s, L"Shell_SecondaryTrayWnd", nullptr));) bars.push_back(s);
        bars.push_back(h);
        SendMessage(h, g_msgRemove, 0, 0);
        for (HWND w : bars) WindhawkUtils::RemoveWindowSubclassFromAnyThread(w, BarProc);
    }
    if (OnlyAtBottom_Original) LookAtEdgeAgain();
    for (int i = 0; i < 300 && g_iconThreads > 0; i++) Sleep(10);
    if (g_shared) {
        g_shared->count = 0;
        UnmapViewOfFile(g_shared);
        CloseHandle(g_sharedMap);
    }
}
