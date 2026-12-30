// ==WindhawkMod==
// @id              vitra-capture
// @name            Vitra Capture
// @name:pt-BR      Vitra Capture
// @description     Makes Windows 11's own Snipping Tool better: print and search from its toolbar, and draw on the screen while it records
// @description:pt-BR Melhora a própria Ferramenta de Captura do Windows 11: imprimir e pesquisar pela barra dela, e desenhar na tela durante a gravação
// @version         1.0.0
// @author          Murilo-Alexandre
// @github          https://github.com/Murilo-Alexandre
// @include         SnippingTool.exe
// @architecture    x86-64
// @license         GPL-3.0
// @compilerOptions -lcomctl32 -lole32 -loleaut32 -lruntimeobject -lshlwapi -lshell32 -luser32
// ==/WindhawkMod==

// ==WindhawkModReadme==
/*
# Vitra Capture
Part of [Vitra](https://github.com/Murilo-Alexandre/vitra). It adds to the Snipping Tool that comes with Windows 11,
without replacing it: its shortcuts, its toolbar and its files stay the same.

* **Print** what was selected, with what was drawn on it, from the toolbar of the selection.
* **Search with the image** in the default browser, with Google Lens, Bing, Yandex or TinEye.
* **Quick markup also in recordings**: the button that was off for videos now brings Vitra's drawing panel, that is
  seen by who records and never by who watches.

The panel, the drawings, the printing and the search are done by Vitra's app. Without it, the Snipping Tool works as always.

---

Parte do [Vitra](https://github.com/Murilo-Alexandre/vitra). Soma à Ferramenta de Captura do Windows 11 sem substituí-la:
os atalhos, a barra e os arquivos dela continuam os mesmos. O painel, os desenhos, a impressão e a pesquisa são feitos
pelo aplicativo do Vitra. Sem ele, a Ferramenta de Captura funciona como sempre.
*/
// ==/WindhawkModReadme==

// ==WindhawkModSettings==
/*
- images:
  - print: true
    $name: "Print button"
    $name:pt-BR: "Botão Imprimir"
    $description: "In the Snipping Tool's own toolbar: prints what was selected, with what was drawn on it, without saving it first"
    $description:pt-BR: "Na própria barra da Ferramenta de Captura: imprime o que foi selecionado, com as marcações, sem salvar antes"
  - printer: ask
    $name: "When printing"
    $name:pt-BR: "Ao imprimir"
    $options:
    - ask: "Show the preview and choose the printer"
    - direct: "Straight to the default printer"
    $options:pt-BR:
    - ask: "Mostrar a prévia e escolher a impressora"
    - direct: "Direto na impressora padrão"
  - fit: page
    $name: "Size on the paper"
    $name:pt-BR: "Tamanho no papel"
    $options:
    - page: "As large as the page"
    - real: "As it is on the screen"
    $options:pt-BR:
    - page: "O maior que couber na folha"
    - real: "O mesmo da tela"
  - search: true
    $name: "Search with the image"
    $name:pt-BR: "Pesquisar com a imagem"
    $description: "The visual search button uses the engine chosen here, in the default browser. The image is only sent when you click it"
    $description:pt-BR: "O botão de pesquisa visual usa o mecanismo escolhido aqui, no navegador padrão. A imagem só é enviada quando você clica nele"
  - engine: lens
    $name: "Search engine"
    $name:pt-BR: "Mecanismo de pesquisa"
    $options:
    - lens: "Google Lens"
    - bing: "Bing"
    - yandex: "Yandex"
    - tineye: "TinEye"
    $options:pt-BR:
    - lens: "Google Lens"
    - bing: "Bing"
    - yandex: "Yandex"
    - tineye: "TinEye"
  $name: "Images"
  $name:pt-BR: "Capturas de imagem"
- record:
  - annotate: true
    $name: "Quick markup in recordings"
    $name:pt-BR: "Marcação rápida nas gravações"
    $description: "The Snipping Tool's markup button also works for videos: on, the tools come with the recording"
    $description:pt-BR: "O botão de marcação da Ferramenta de Captura também vale para vídeos: ligado, as ferramentas vêm com a gravação"
  - start: use
    $name: "When it starts"
    $name:pt-BR: "Ao começar"
    $options:
    - use: "Using the computer"
    - pen: "With the pen"
    - last: "With the last tool"
    $options:pt-BR:
    - use: "Usando o computador"
    - pen: "Com a caneta"
    - last: "Com a última ferramenta"
  $name: "Screen recording"
  $name:pt-BR: "Gravação de tela"
- tools:
  - color: "#FF3B30"
    $name: "Color"
    $name:pt-BR: "Cor"
  - width: 5
    $name: "Thickness"
    $name:pt-BR: "Espessura"
  - opacity: 100
    $name: "Opacity (%)"
    $name:pt-BR: "Opacidade (%)"
  - fill: none
    $name: "Shapes"
    $name:pt-BR: "Formas"
    $options:
    - none: "Only the outline"
    - soft: "Outline and a light fill"
    - full: "Filled"
    $options:pt-BR:
    - none: "Só o contorno"
    - soft: "Contorno e preenchimento leve"
    - full: "Preenchidas"
  - dash: solid
    $name: "Line"
    $name:pt-BR: "Linha"
    $options:
    - solid: "Solid"
    - dash: "Dashed"
    - dot: "Dotted"
    $options:pt-BR:
    - solid: "Contínua"
    - dash: "Tracejada"
    - dot: "Pontilhada"
  - arrow: filled
    $name: "Arrow"
    $name:pt-BR: "Seta"
    $options:
    - filled: "Filled head"
    - open: "Open head"
    - both: "At both ends"
    - taper: "Growing toward the head"
    $options:pt-BR:
    - filled: "Ponta cheia"
    - open: "Ponta aberta"
    - both: "Nas duas pontas"
    - taper: "Que engrossa até a ponta"
  - text: 32
    $name: "Text size"
    $name:pt-BR: "Tamanho do texto"
  - plate: false
    $name: "Background behind texts"
    $name:pt-BR: "Fundo atrás dos textos"
    $description: "Easier to read over any screen"
    $description:pt-BR: "Mais fácil de ler sobre qualquer tela"
  - smooth: true
    $name: "Smooth what is drawn by hand"
    $name:pt-BR: "Suavizar o desenho à mão"
  - shadow: true
    $name: "Soft shadow under the marks"
    $name:pt-BR: "Sombra suave nas marcações"
  - temporary: false
    $name: "Marks that go away by themselves"
    $name:pt-BR: "Marcações que somem sozinhas"
    $description: "Each one disappears softly after the time below. In the panel, the clock button turns it on and off"
    $description:pt-BR: "Cada uma desaparece suavemente depois do tempo abaixo. No painel, o botão do relógio liga e desliga"
  - seconds: 4
    $name: "They stay for (seconds)"
    $name:pt-BR: "Ficam por (segundos)"
  - favorites: "#FF3B30,#FF9500,#FFD60A,#34C759,#0A84FF,#BF5AF2,#FFFFFF,#101218"
    $name: "Favorite colors"
    $name:pt-BR: "Cores favoritas"
    $description: "In the panel, the star keeps the current one"
    $description:pt-BR: "No painel, a estrela guarda a cor atual"
  $name: "Drawing tools"
  $name:pt-BR: "Ferramentas de anotação"
- panel:
  - direction: horizontal
    $name: "Direction"
    $name:pt-BR: "Direção"
    $options:
    - horizontal: "Horizontal"
    - vertical: "Vertical"
    $options:pt-BR:
    - horizontal: "Horizontal"
    - vertical: "Vertical"
  - order: common
    $name: "Tools shown"
    $name:pt-BR: "Ferramentas à vista"
    $description: "The others stay in the panel's “more”"
    $description:pt-BR: "As outras ficam no “mais” do painel"
    $options:
    - common: "The most used"
    - all: "All of them"
    - few: "Only the essential"
    $options:pt-BR:
    - common: "As mais usadas"
    - all: "Todas"
    - few: "Só o essencial"
  - size: 100
    $name: "Size (%)"
    $name:pt-BR: "Tamanho (%)"
  - collapsed: false
    $name: "Starts folded"
    $name:pt-BR: "Começa recolhido"
  - tips: true
    $name: "Names and shortcuts under the mouse"
    $name:pt-BR: "Nomes e atalhos sob o mouse"
  $name: "Floating panel"
  $name:pt-BR: "Painel flutuante"
- look:
  - theme: liquid
    $name: "Material"
    $name:pt-BR: "Material"
    $options:
    - liquid: "Liquid glass"
    - frosted: "Frosted glass"
    - dark: "Dark"
    - light: "Light"
    $options:pt-BR:
    - liquid: "Vidro líquido"
    - frosted: "Vidro fosco"
    - dark: "Escuro"
    - light: "Claro"
  - opacity: 55
    $name: "Opacity of the panel (%)"
    $name:pt-BR: "Opacidade do painel (%)"
  - accent: "#0A84FF"
    $name: "Color of what is chosen"
    $name:pt-BR: "Cor do que está escolhido"
  - round: 100
    $name: "Rounded corners (%)"
    $name:pt-BR: "Cantos arredondados (%)"
  $name: "Look and materials"
  $name:pt-BR: "Aparência e materiais"
- motion:
  - enabled: true
    $name: "Animations of the panel"
    $name:pt-BR: "Animações do painel"
  - speed: 100
    $name: "Speed (%)"
    $name:pt-BR: "Velocidade (%)"
  - draw: true
    $name: "Shapes appear softly"
    $name:pt-BR: "As formas surgem suavemente"
  $name: "Animations"
  $name:pt-BR: "Animações"
- focus:
  - dim: 60
    $name: "How dark the rest gets (%)"
    $name:pt-BR: "Quanto o resto escurece (%)"
  - shape: rect
    $name: "Shape"
    $name:pt-BR: "Formato"
    $options:
    - rect: "Rectangle"
    - round: "Ellipse"
    $options:pt-BR:
    - rect: "Retângulo"
    - round: "Elipse"
  - soft: true
    $name: "Soft edge"
    $name:pt-BR: "Borda suave"
  $name: "Focus"
  $name:pt-BR: "Foco"
- zoom:
  - scale: 200
    $name: "How close (%)"
    $name:pt-BR: "Aproximação (%)"
  - time: 260
    $name: "Time to get there (ms)"
    $name:pt-BR: "Tempo até chegar (ms)"
  $name: "Zoom"
  $name:pt-BR: "Zoom"
- laser:
  - color: "#FF2D55"
    $name: "Color"
    $name:pt-BR: "Cor"
  - size: 16
    $name: "Size"
    $name:pt-BR: "Tamanho"
  - glow: 80
    $name: "Intensity (%)"
    $name:pt-BR: "Intensidade (%)"
  - trail: 60
    $name: "Trail (%)"
    $name:pt-BR: "Rastro (%)"
    $description: "0: none"
    $description:pt-BR: "0: nenhum"
  $name: "Laser pointer"
  $name:pt-BR: "Ponteiro laser"
- clicks:
  - enabled: false
    $name: "Show the clicks"
    $name:pt-BR: "Mostrar os cliques"
    $description: "Left, right and double clicks look different"
    $description:pt-BR: "Clique esquerdo, direito e duplo têm visuais diferentes"
  - style: ring
    $name: "Effect"
    $name:pt-BR: "Efeito"
    $options:
    - ring: "Rings"
    - drop: "Drop"
    - spark: "Sparks"
    $options:pt-BR:
    - ring: "Anéis"
    - drop: "Gota"
    - spark: "Faíscas"
  - left: "#0A84FF"
    $name: "Left button"
    $name:pt-BR: "Botão esquerdo"
  - right: "#FF9500"
    $name: "Right button"
    $name:pt-BR: "Botão direito"
  - double: "#BF5AF2"
    $name: "Double click"
    $name:pt-BR: "Clique duplo"
  - size: 44
    $name: "Size"
    $name:pt-BR: "Tamanho"
  $name: "Clicks"
  $name:pt-BR: "Cliques"
- keys:
  - enabled: false
    $name: "Show the shortcuts used"
    $name:pt-BR: "Mostrar os atalhos usados"
    $description: "Only combinations such as Ctrl + C, and keys such as Esc and F5. What is typed never shows, so passwords don't either"
    $description:pt-BR: "Só combinações, como Ctrl + C, e teclas como Esc e F5. O que é digitado nunca aparece, e as senhas também não"
  - place: bottom
    $name: "Where"
    $name:pt-BR: "Onde"
    $options:
    - bottom: "Below, in the center"
    - left: "Below, on the left"
    - right: "Below, on the right"
    - top: "Above, in the center"
    $options:pt-BR:
    - bottom: "Embaixo, no centro"
    - left: "Embaixo, à esquerda"
    - right: "Embaixo, à direita"
    - top: "Em cima, no centro"
  - size: 100
    $name: "Size (%)"
    $name:pt-BR: "Tamanho (%)"
  - seconds: 2
    $name: "They stay for (seconds)"
    $name:pt-BR: "Ficam por (segundos)"
  $name: "Keys"
  $name:pt-BR: "Teclas"
- privacy:
  - mode: mosaic
    $name: "How they are hidden"
    $name:pt-BR: "Como são ocultadas"
    $options:
    - mosaic: "Pixels"
    - blur: "Blur"
    - solid: "Solid color"
    $options:pt-BR:
    - mosaic: "Pixelização"
    - blur: "Desfoque"
    - solid: "Cor sólida"
  - strength: 60
    $name: "Strength (%)"
    $name:pt-BR: "Intensidade (%)"
    $description: "For passwords and documents, prefer the solid color: nothing of what is behind is left in the video"
    $description:pt-BR: "Para senhas e documentos, prefira a cor sólida: não sobra nada do que está atrás no vídeo"
  - color: "#101218"
    $name: "Color"
    $name:pt-BR: "Cor"
  $name: "Hidden regions"
  $name:pt-BR: "Regiões ocultas"
- keysof:
  - toggle: "Alt+Shift+D"
    $name: "Draw or use the computer"
    $name:pt-BR: "Desenhar ou usar o computador"
    $description: "Only while recording. Empty: none"
    $description:pt-BR: "Só durante a gravação. Vazio: nenhum"
  - pen: "Alt+Shift+1"
    $name: "Pen"
    $name:pt-BR: "Caneta"
  - marker: "Alt+Shift+2"
    $name: "Highlighter"
    $name:pt-BR: "Marca-texto"
  - arrow: "Alt+Shift+3"
    $name: "Arrow"
    $name:pt-BR: "Seta"
  - rect: "Alt+Shift+4"
    $name: "Rectangle"
    $name:pt-BR: "Retângulo"
  - text: "Alt+Shift+5"
    $name: "Text"
    $name:pt-BR: "Texto"
  - step: "Alt+Shift+6"
    $name: "Numbered step"
    $name:pt-BR: "Passo numerado"
  - laser: "Alt+Shift+L"
    $name: "Laser pointer"
    $name:pt-BR: "Ponteiro laser"
  - focus: "Alt+Shift+F"
    $name: "Focus"
    $name:pt-BR: "Foco"
  - zoom: "Alt+Shift+Q"
    $name: "Zoom"
    $name:pt-BR: "Zoom"
  - hide: "Alt+Shift+H"
    $name: "Hide or show the marks"
    $name:pt-BR: "Ocultar ou mostrar as marcações"
  - undo: "Alt+Shift+Z"
    $name: "Undo"
    $name:pt-BR: "Desfazer"
  - clear: "Alt+Shift+X"
    $name: "Clear everything"
    $name:pt-BR: "Limpar tudo"
  - panel: "Alt+Shift+P"
    $name: "Show or fold the panel"
    $name:pt-BR: "Mostrar ou recolher o painel"
  - pause: "Alt+Shift+Space"
    $name: "Pause or resume the recording"
    $name:pt-BR: "Pausar ou retomar a gravação"
  $name: "Shortcuts"
  $name:pt-BR: "Atalhos"
- island:
  - show: true
    $name: "Recording on the island"
    $name:pt-BR: "Gravação na ilha"
    $description: "Time, pause, stop, microphone and the drawing panel, while it records"
    $description:pt-BR: "Tempo, pausar, finalizar, microfone e o painel de anotações, enquanto grava"
  - hidden: true
    $name: "Island out of the video"
    $name:pt-BR: "Ilha fora do vídeo"
    $description: "You see it; who watches doesn't"
    $description:pt-BR: "Você vê; quem assiste ao vídeo não"
  - done: true
    $name: "Tell when the video is ready"
    $name:pt-BR: "Avisar quando o vídeo ficar pronto"
    $description: "With a click to open it"
    $description:pt-BR: "Com um clique para abrir"
  $name: "On the island"
  $name:pt-BR: "Na ilha"
*/
// ==/WindhawkModSettings==

#include <windhawk_utils.h>

#include <commctrl.h>
#include <roapi.h>
#include <shellapi.h>
#include <shlobj.h>
#include <winstring.h>

#include <atomic>
#include <functional>
#include <string>
#include <vector>

#undef GetCurrentTime
#include <winrt/Windows.Foundation.Collections.h>
#include <winrt/Windows.Foundation.h>
#include <winrt/Windows.UI.Xaml.Automation.Peers.h>
#include <winrt/Windows.UI.Xaml.Automation.Provider.h>
#include <winrt/Windows.UI.Xaml.Automation.h>
#include <winrt/Windows.UI.Xaml.Controls.Primitives.h>
#include <winrt/Windows.UI.Xaml.Controls.h>
#include <winrt/Windows.UI.Xaml.Hosting.h>
#include <winrt/Windows.UI.Xaml.Media.h>
#include <winrt/Windows.UI.Xaml.h>

using namespace winrt::Windows::UI::Xaml;
using Media::VisualTreeHelper;

#ifdef DEV_LOG
void DevLog(PCWSTR fmt, ...) {
    static FILE* f = _wfsopen(DEV_DIR L"vitra-capture.log", L"a, ccs=UTF-8", 0x40);
    if (!f) return;
    va_list a; va_start(a, fmt);
    fwprintf(f, L"%llu ", GetTickCount64() % 10000000);
    vfwprintf(f, fmt, a); fputwc(L'\n', f); fflush(f); va_end(a);
}
#define Log(...) DevLog(__VA_ARGS__)
#else
#define Log(...) Wh_Log(__VA_ARGS__)
#endif

// ------------------------------------------------------------------ what the app and the island read

// Named "Local\VitraCapture": there while the Snipping Tool is open. The app and the island only read it (but `ask`).
struct Shared {
    DWORD size;
    LONG turn;              // goes up with each change
    DWORD state;            // 0: nothing, 1: choosing, 2: recording, 3: paused
    DWORD seconds;          // on its clock
    ULONGLONG stamp;        // GetTickCount64 when `seconds` was seen to change
    DWORD mic, sound;       // 0: off, 1: on, 2: there is none
    RECT region;            // what is recorded, in pixels of the screen
    DWORD annotate;         // the markup button, for videos
    DWORD hwnd;             // who takes the orders
    DWORD pid;
    DWORD ask, askSeq;      // an order for the app, for when it wasn't open yet
};
enum : WPARAM { kChanged = 1, kPrint, kSearch, kPanel, kRemember };        // to the app
enum : WPARAM { kPause = 1, kStop, kMic, kSound, kDiscard, kAgain };       // from the app or the island

HANDLE g_map;
Shared* g_shared;
UINT g_msg;
std::atomic<bool> g_unloading;
#define VITRA_KEY L"Software\\Vitra\\Capture"

bool UserValue(PCWSTR name, std::wstring* v) {
    WCHAR buf[200]; DWORD size = sizeof(buf);
    if (RegGetValue(HKEY_CURRENT_USER, VITRA_KEY, name, RRF_RT_REG_SZ, nullptr, buf, &size)) return false;
    *v = buf; return true;
}
bool On(PCWSTR name) {
    std::wstring v;
    if (UserValue(name, &v)) return v == L"1" || v == L"true";
    return Wh_GetIntSetting(name) != 0;
}
std::wstring Text(PCWSTR name) {
    std::wstring v;
    if (UserValue(name, &v)) return v;
    PCWSTR s = Wh_GetStringSetting(name); v = s; Wh_FreeStringSetting(s); return v;
}
bool Enabled() { std::wstring v; return !g_unloading && (!UserValue(L"enabled", &v) || v != L"0"); }

struct Settings { bool on, print, search, annotate; std::wstring engine; } g_s;
void Load() { g_s = {Enabled(), On(L"images.print"), On(L"images.search"), On(L"record.annotate"), Text(L"images.engine")}; }

bool Portuguese() { return PRIMARYLANGID(GetUserDefaultUILanguage()) == LANG_PORTUGUESE; }
PCWSTR T(PCWSTR en, PCWSTR pt) {
    std::wstring code; WCHAR b[40]; DWORD n = sizeof(b);
    if (!RegGetValue(HKEY_CURRENT_USER, L"Software\\Vitra\\App", L"language", RRF_RT_REG_SZ, nullptr, b, &n)) return !wcsncmp(b, L"pt", 2) ? pt : en;
    return Portuguese() ? pt : en;
}

HWND App() { return FindWindow(nullptr, L"Vitra.Capture.Host"); }

/// To the app; when it isn't open and it is about something that was asked for, it is opened.
void Tell(WPARAM what, LPARAM more, bool open) {
    if (HWND h = App()) {
        DWORD pid = 0; GetWindowThreadProcessId(h, &pid); AllowSetForegroundWindow(pid);
        PostMessage(h, g_msg, what, more); return;
    }
    if (!open) return;
    if (g_shared) { g_shared->ask = (DWORD)what; g_shared->askSeq = (DWORD)more; }
    for (PCWSTR place : {L"%ProgramW6432%\\Vitra\\Vitra.vbs", L"%LOCALAPPDATA%\\Programs\\Vitra\\Vitra.vbs"}) {
        WCHAR at[MAX_PATH]; ExpandEnvironmentStrings(place, at, MAX_PATH);
        if (GetFileAttributes(at) == INVALID_FILE_ATTRIBUTES) continue;
        std::wstring args = std::wstring(L"\"") + at + L"\" --capture"; WCHAR script[MAX_PATH]; GetSystemDirectory(script, MAX_PATH); wcscat_s(script, L"\\wscript.exe");
        AllowSetForegroundWindow(ASFW_ANY); ShellExecute(nullptr, L"open", script, args.c_str(), nullptr, SW_SHOWNORMAL); return;
    }
}

// ------------------------------------------------------------------ the tool's own controls

std::vector<winrt::weak_ref<UIElement>> g_roots;
constexpr PCWSTR kMine = L"VitraCapture";

bool Mine(FrameworkElement const& e) { auto t = e.Tag().try_as<winrt::hstring>(); return t && *t == kMine; }

FrameworkElement Down(DependencyObject const& o, PCWSTR name, int depth = 0) {
    if (!o || depth > 40) return nullptr;
    if (auto e = o.try_as<FrameworkElement>()) if (e.Name() == name && !Mine(e)) return e;
    int n = VisualTreeHelper::GetChildrenCount(o);
    for (int i = 0; i < n; i++) if (auto r = Down(VisualTreeHelper::GetChild(o, i), name, depth + 1)) return r;
    return nullptr;
}
/// In the windows of the tool, and in what it opens over them.
FrameworkElement Find(PCWSTR name) {
    for (size_t i = g_roots.size(); i-- > 0;) {
        auto r = g_roots[i].get();
        if (!r) { g_roots.erase(g_roots.begin() + i); continue; }
        try {
            if (auto e = Down(r, name)) return e;
            if (auto x = r.XamlRoot()) for (auto const& p : VisualTreeHelper::GetOpenPopupsForXamlRoot(x)) if (auto e = Down(p.Child(), name)) return e;
        } catch (winrt::hresult_error const&) {}
    }
    return nullptr;
}
bool Seen(FrameworkElement const& e) {
    if (!e || !e.IsLoaded() || e.ActualWidth() < 1) return false;
    for (DependencyObject o = e; o; o = VisualTreeHelper::GetParent(o)) if (auto u = o.try_as<UIElement>()) if (u.Visibility() != Visibility::Visible) return false;
    return true;
}
Controls::FontIcon Icon(DependencyObject const& o, int depth = 0) {
    if (!o || depth > 8) return nullptr;
    if (auto i = o.try_as<Controls::FontIcon>()) return i;
    int n = VisualTreeHelper::GetChildrenCount(o);
    for (int i = 0; i < n; i++) if (auto r = Icon(VisualTreeHelper::GetChild(o, i), depth + 1)) return r;
    return nullptr;
}
std::wstring Glyph(DependencyObject const& o, int depth = 0) {
    if (!o || depth > 8) return {};
    if (auto i = o.try_as<Controls::FontIcon>()) return std::wstring(i.Glyph());
    if (auto i = o.try_as<Controls::SymbolIcon>()) return std::wstring(1, (wchar_t)i.Symbol());
    int n = VisualTreeHelper::GetChildrenCount(o);
    for (int i = 0; i < n; i++) { auto r = Glyph(VisualTreeHelper::GetChild(o, i), depth + 1); if (!r.empty()) return r; }
    return {};
}
bool Press(FrameworkElement const& e) {
    if (!e) return false;
    auto peer = Automation::Peers::FrameworkElementAutomationPeer::CreatePeerForElement(e); if (!peer) return false;
    if (auto i = peer.GetPattern(Automation::Peers::PatternInterface::Invoke).try_as<Automation::Provider::IInvokeProvider>()) { i.Invoke(); return true; }
    if (auto t = peer.GetPattern(Automation::Peers::PatternInterface::Toggle).try_as<Automation::Provider::IToggleProvider>()) { t.Toggle(); return true; }
    return false;
}
/// "00:01:23", in as many texts as the tool likes, to seconds.
void Numbers(DependencyObject const& o, std::vector<int>& all) {
    if (auto t = o.try_as<Controls::TextBlock>()) { auto x = t.Text(); PCWSTR c = x.c_str(); while (*c) { if (iswdigit(*c)) { all.push_back(_wtoi(c)); while (iswdigit(*c)) c++; } else c++; } return; }
    int n = VisualTreeHelper::GetChildrenCount(o); for (int i = 0; i < n; i++) Numbers(VisualTreeHelper::GetChild(o, i), all);
}
DWORD Clock() {
    auto e = Find(L"DurationTimerControl"); if (!e) return 0;
    std::vector<int> all; Numbers(e, all); DWORD s = 0; for (int x : all) s = s * 60 + x; return s;
}

#ifdef DEV_LOG
void Tree(DependencyObject const& o, int d) {
    if (!o || d > 40) return;
    auto e = o.try_as<FrameworkElement>(); std::wstring name = e ? std::wstring(e.Name()) : L"", more;
    if (auto t = o.try_as<Controls::TextBlock>()) { more = L" text="; for (wchar_t c : std::wstring(t.Text())) { WCHAR b[8]; if (c > 0xE000) { swprintf_s(b, L"<%X>", c); more += b; } else more += c; } }
    if (e) more += L" " + std::to_wstring((int)e.ActualWidth()) + L"x" + std::to_wstring((int)e.ActualHeight()) + (e.Visibility() == Visibility::Visible ? L"" : L" hidden");
    Log(L"%*s%s #%s%s", d * 2, L"", winrt::get_class_name(o).c_str(), name.c_str(), more.c_str());
    int n = VisualTreeHelper::GetChildrenCount(o); for (int i = 0; i < n; i++) Tree(VisualTreeHelper::GetChild(o, i), d + 1);
}
void Trees() {
    for (auto& w : g_roots) if (auto r = w.get()) try { Log(L"-- root"); Tree(r, 0); if (auto x = r.XamlRoot()) for (auto const& p : VisualTreeHelper::GetOpenPopupsForXamlRoot(x)) { Log(L"-- popup"); Tree(p.Child(), 1); } } catch (...) {}
}
#endif

// ------------------------------------------------------------------ what is added

/// The same button as the one beside it, with another icon.
template <class B> B Like(FrameworkElement const& other, PCWSTR glyph, PCWSTR name) {
    B b; auto o = other.as<Controls::Control>();
    b.Tag(winrt::box_value(kMine)); b.Style(o.Style());
    b.Width(o.Width()); b.Height(o.Height()); b.MinWidth(o.MinWidth()); b.MinHeight(o.MinHeight()); b.MaxWidth(o.MaxWidth()); b.Margin(o.Margin()); b.Padding(o.Padding());
    b.VerticalAlignment(o.VerticalAlignment()); b.HorizontalAlignment(o.HorizontalAlignment()); b.CornerRadius(o.CornerRadius());
    Controls::FontIcon i; i.FontFamily(Media::FontFamily(L"Segoe Fluent Icons, Segoe MDL2 Assets")); i.FontSize(16); i.Glyph(glyph); b.Icon(i);
    b.LabelPosition(Controls::CommandBarLabelPosition::Collapsed); b.Label(name);
    Controls::ToolTip t; t.Content(winrt::box_value(name)); Controls::ToolTipService::SetToolTip(b, t);
    Automation::AutomationProperties::SetName(b, name);
    return b;
}
/// Beside `other`, in whatever holds it.
bool Beside(FrameworkElement const& other, UIElement const& mine, int after) {
    auto up = other.Parent();
    if (auto p = up.try_as<Controls::Panel>()) { uint32_t i; if (!p.Children().IndexOf(other, i)) return false; p.Children().InsertAt(i + after, mine); return true; }
    if (!up) up = VisualTreeHelper::GetParent(other);
    for (int d = 0; up && d < 8; d++, up = VisualTreeHelper::GetParent(up)) {
        if (auto bar = up.try_as<Controls::CommandBar>()) {
            auto c = mine.try_as<Controls::ICommandBarElement>(), o = other.try_as<Controls::ICommandBarElement>(); uint32_t i;
            if (!c || !o || !bar.PrimaryCommands().IndexOf(o, i)) return false;
            bar.PrimaryCommands().InsertAt(i + after, c); return true;
        }
        if (auto p = up.try_as<Controls::Panel>()) { uint32_t i; for (i = 0; i < p.Children().Size(); i++) { DependencyObject at = other; while (at && at != p.Children().GetAt(i)) at = VisualTreeHelper::GetParent(at); if (at) { p.Children().InsertAt(i + after, mine); return true; } } return false; }
    }
    return false;
}
void Away(FrameworkElement const& e) {
    if (!e) return;
    try {
        if (auto p = e.Parent().try_as<Controls::Panel>()) { uint32_t i; if (p.Children().IndexOf(e, i)) p.Children().RemoveAt(i); return; }
        DependencyObject up = VisualTreeHelper::GetParent(e);
        for (int d = 0; up && d < 8; d++, up = VisualTreeHelper::GetParent(up)) if (auto bar = up.try_as<Controls::CommandBar>()) { uint32_t i; if (bar.PrimaryCommands().IndexOf(e.as<Controls::ICommandBarElement>(), i)) bar.PrimaryCommands().RemoveAt(i); return; }
    } catch (winrt::hresult_error const&) {}
}

// One for each place where the tool has the original.
struct Added { winrt::weak_ref<FrameworkElement> by, mine; int kind; bool hid; };
std::vector<Added> g_added;
FrameworkElement AddedBy(FrameworkElement const& by, int kind) {
    for (size_t i = g_added.size(); i-- > 0;) {
        auto o = g_added[i].by.get(), m = g_added[i].mine.get();
        if (!o || !m) { g_added.erase(g_added.begin() + i); continue; }
        if (o == by && g_added[i].kind == kind) return m;
    }
    return nullptr;
}
void Hide(FrameworkElement const& by, int kind, bool hide) {
    for (auto& a : g_added) if (a.kind == kind && a.by.get() == by && a.hid != hide) { a.hid = hide; by.Visibility(hide ? Visibility::Collapsed : Visibility::Visible); }
}
void Clean() {
    for (auto& a : g_added) { if (auto o = a.by.get()) if (a.hid) o.Visibility(Visibility::Visible); Away(a.mine.get()); }
    g_added.clear();
}

/// What is selected goes to the clipboard as the tool itself does it, with what was drawn; the app takes it from there.
void Take(WPARAM what) {
    DWORD seq = GetClipboardSequenceNumber();
    auto b = Find(L"CaptureButton");
    if (Seen(b)) { auto p = Find(L"PrimaryButton"); if (!Press(p ? p : b)) return; }
    else if (!Press(Find(L"copyButton"))) return;
    Tell(what, seq, true);
}

PCWSTR EngineName() { return g_s.engine == L"bing" ? L"Bing" : g_s.engine == L"yandex" ? L"Yandex" : g_s.engine == L"tineye" ? L"TinEye" : L"Google Lens"; }

void Changed() { InterlockedIncrement(&g_shared->turn); Tell(kChanged, 0, false); }

bool Annotating() { std::wstring v; return !UserValue(L"record.on", &v) || v != L"0"; }

BOOL CALLBACK Area(HWND h, LPARAM l) {
    WCHAR c[64]; GetClassName(h, c, 64);
    if (wcscmp(c, L"RecordingAreaIndicatorWindow") || !IsWindowVisible(h)) return TRUE;
    GetWindowRect(h, (RECT*)l); return FALSE;
}

/// Whatever the tool shows now: its state, and what is ours on it.
void Look() {
    Load();
    // The selection's toolbar and the editor's: print, and search with the engine that was chosen.
    if (auto v = Find(L"VisualSearchButton"); v && v.try_as<Controls::AppBarButton>()) {
        auto p = AddedBy(v, 1), s = AddedBy(v, 2);
        if (g_s.on && !p && v.IsLoaded()) {
            auto b = Like<Controls::AppBarButton>(v, L"\uE749", T(L"Print", L"Imprimir")); b.Click([](auto&&, auto&&) { Take(kPrint); });
            auto q = Like<Controls::AppBarButton>(v, L"\uF6FA", L""); q.Click([](auto&&, auto&&) { Take(kSearch); });
            if (Beside(v, b, 1)) g_added.push_back({winrt::make_weak(v), winrt::make_weak(b.as<FrameworkElement>()), 1, false});
            if (Beside(v, q, 1)) g_added.push_back({winrt::make_weak(v), winrt::make_weak(q.as<FrameworkElement>()), 2, false});
            p = b; s = q;
        }
        if (p) p.Visibility(g_s.on && g_s.print ? Visibility::Visible : Visibility::Collapsed);
        if (s) {
            bool ours = g_s.on && g_s.search; s.Visibility(ours ? Visibility::Visible : Visibility::Collapsed);
            auto name = std::wstring(T(L"Search with ", L"Pesquisar com o ")) + EngineName(); auto b = s.as<Controls::AppBarButton>();
            if (b.Label() != name) {
                b.Label(name); Automation::AutomationProperties::SetName(b, name); Controls::ToolTipService::SetToolTip(b, winrt::box_value(name));
            }
            Hide(v, 2, ours);
        }
    }
    // The markup button, that the tool turns off for videos.
    auto sw = Find(L"CaptureModeToggleSwitch"); auto mode = sw ? sw.try_as<Controls::ToggleSwitch>() : nullptr;
    bool choosing = Seen(sw), video = choosing && mode && mode.IsOn();
    if (auto m = Find(L"LiveAnnotationModeToggleButton"); m && m.IsLoaded()) {
        auto mine = AddedBy(m, 3); bool ours = g_s.on && g_s.annotate && video;
        if (ours && !mine) {
            auto b = Like<Controls::AppBarToggleButton>(m, L"\uED63", T(L"Quick markup while recording", L"Marcação rápida durante a gravação"));
            if (auto f = Icon(m)) { auto i = b.Icon().as<Controls::FontIcon>(); i.FontFamily(f.FontFamily()); i.Glyph(f.Glyph()); i.FontSize(f.FontSize()); if (!m.as<Controls::AppBarToggleButton>().Icon()) { b.Icon(nullptr); b.Content(i); } }
            b.IsChecked(Annotating());
            b.Click([](auto&& s, auto&&) {
                auto c = s.template as<Controls::AppBarToggleButton>().IsChecked(); bool on = c && c.Value();
                PCWSTR v = on ? L"1" : L"0"; RegSetKeyValue(HKEY_CURRENT_USER, VITRA_KEY, L"record.on", REG_SZ, v, 4);
                g_shared->annotate = on; Tell(kRemember, on, false);
            });
            if (Beside(m, b, 1)) { g_added.push_back({winrt::make_weak(m), winrt::make_weak(b.as<FrameworkElement>()), 3, false}); mine = b; }
        }
        if (mine) { mine.Visibility(ours ? Visibility::Visible : Visibility::Collapsed); Hide(m, 3, ours); }
    }
    // What it is doing.
    Shared n = *g_shared; auto pause = Find(L"PauseResumeButton");
#ifdef DEV_LOG
    if (pause) { static std::wstring was; auto c = [](std::wstring g) { return g.empty() ? 0 : (int)g[0]; }; WCHAR b[80]; swprintf_s(b, L"glyphs %X %X %X", c(Glyph(pause)), c(Glyph(Find(L"MicrophoneToggleButton"))), c(Glyph(Find(L"SystemAudioToggleButton")))); if (was != b) { was = b; Log(L"%s", b); } }
#endif
    n.annotate = g_s.on && g_s.annotate && Annotating();
    if (Seen(pause)) {
        auto g = Glyph(pause); n.state = g == L"\uF5B0" || g == L"\uE768" || g == L"\uE102" ? 3 : 2;
        DWORD at = Clock();
        if (at != n.seconds || g_shared->state != n.state) { n.seconds = at; n.stamp = GetTickCount64(); }
        auto level = [](PCWSTR name) -> DWORD { auto e = Find(name); if (!Seen(e)) return 2; auto g = Glyph(e); if (g.empty()) return 2; return g != L"\uF781" && g != L"\uE74F" && g != L"\uEC54" && g != L"\uE7F3"; };
        n.mic = level(L"MicrophoneToggleButton"); n.sound = level(L"SystemAudioToggleButton");
        RECT r{}; EnumThreadWindows(GetCurrentThreadId(), Area, (LPARAM)&r);
        if (IsRectEmpty(&r)) EnumWindows([](HWND h, LPARAM l) -> BOOL { DWORD p; GetWindowThreadProcessId(h, &p); return p == GetCurrentProcessId() ? Area(h, l) : TRUE; }, (LPARAM)&r);
        if (!IsRectEmpty(&r)) { InflateRect(&r, -2, -2); n.region = r; }
    } else n.state = choosing ? 1 : 0;
    if (memcmp(&n, g_shared, sizeof(n))) {
        bool first = n.state >= 2 && g_shared->state < 2, all = n.state != g_shared->state || n.mic != g_shared->mic || n.sound != g_shared->sound || memcmp(&n.region, &g_shared->region, sizeof(RECT));
        n.ask = g_shared->ask; n.askSeq = g_shared->askSeq; n.turn = g_shared->turn;
        *g_shared = n;
        Log(L"state %u at %u mic %u sound %u annotate %u [%d,%d,%d,%d] %s", n.state, n.seconds, n.mic, n.sound, n.annotate, n.region.left, n.region.top, n.region.right, n.region.bottom, Glyph(pause).c_str());
        if (first && n.annotate) Tell(kChanged, 0, true);
        if (all) Changed(); else InterlockedIncrement(&g_shared->turn);
#ifdef DEV_LOG
        if (first) Trees();
#endif
    }
}

// ------------------------------------------------------------------ when to look

HWND g_mine;
DWORD g_thread;
std::vector<HWND> g_windows;

LRESULT CALLBACK MineProc(HWND h, UINT m, WPARAM w, LPARAM l) {
    if (m == WM_TIMER) {
        bool seen = false;
        for (size_t i = g_windows.size(); i-- > 0;) if (!IsWindow(g_windows[i])) g_windows.erase(g_windows.begin() + i); else if (IsWindowVisible(g_windows[i])) seen = true;
        try { Look(); } catch (winrt::hresult_error const& e) { Log(L"look: %08X", (unsigned)e.code()); }
        if (!seen) KillTimer(h, 1);
        return 0;
    }
    if (g_msg && m == g_msg) try {
        Log(L"order %u", (unsigned)w);
        if (w == kPause) Press(Find(L"PauseResumeButton")); else if (w == kStop) Press(Find(L"StopButton")); else if (w == kMic) Press(Find(L"MicrophoneToggleButton"));
        else if (w == kSound) Press(Find(L"SystemAudioToggleButton")); else if (w == kDiscard) Press(Find(L"DiscardButton"));
#ifdef DEV_LOG
        else if (w == 99) Trees();
#endif
        SetTimer(h, 1, 100, nullptr);
        return 1;
    } catch (winrt::hresult_error const& e) { Log(L"order: %08X", (unsigned)e.code()); return 0; }
    if (m == WM_APP) { try { Clean(); } catch (...) {} g_roots.clear(); DestroyWindow(h); return 0; }
    return DefWindowProc(h, m, w, l);
}

LRESULT CALLBACK Sub(HWND h, UINT m, WPARAM w, LPARAM l, DWORD_PTR) {
    if ((m == WM_SHOWWINDOW || m == WM_ACTIVATE || m == WM_WINDOWPOSCHANGED) && g_mine) SetTimer(g_mine, 1, 100, nullptr);
    return DefSubclassProc(h, m, w, l);
}

using Put_t = HRESULT(WINAPI*)(void*, void*);
Put_t Put_o;
HRESULT WINAPI Put_h(void* self, void* content) {
    HRESULT hr = Put_o(self, content);
    if (content && GetCurrentThreadId() == g_thread) {
        winrt::Windows::Foundation::IInspectable o{nullptr}; winrt::copy_from_abi(o, content);
        if (auto e = o.try_as<UIElement>()) { g_roots.push_back(winrt::make_weak(e)); if (g_mine) SetTimer(g_mine, 1, 100, nullptr); }
    }
    return hr;
}
using Make_t = HRESULT(WINAPI*)(void*, void*, void**, void**);
Make_t Make_o;
HRESULT WINAPI Make_h(void* self, void* outer, void** inner, void** value) {
    HRESULT hr = Make_o(self, outer, inner, value);
    if (SUCCEEDED(hr) && value && *value && !Put_o) {
        void** vt = *(void***)*value; // IDesktopWindowXamlSource: get_Content, put_Content
        WindhawkUtils::SetFunctionHook((Put_t)vt[7], Put_h, &Put_o); Wh_ApplyHookOperations();
    }
    return hr;
}

/// On the thread of the tool's windows, before the first one has something in it.
void Reach() {
    if (g_thread) return;
    g_thread = GetCurrentThreadId();
    WNDCLASS c{}; c.lpfnWndProc = MineProc; c.hInstance = GetModuleHandle(nullptr); c.lpszClassName = L"VitraCaptureOrders"; RegisterClass(&c);
    g_mine = CreateWindowEx(0, c.lpszClassName, L"Vitra.Capture.Orders", 0, 0, 0, 0, 0, HWND_MESSAGE, nullptr, c.hInstance, nullptr);
    ChangeWindowMessageFilterEx(g_mine, g_msg, MSGFLT_ALLOW, nullptr);
    if (g_shared) g_shared->hwnd = (DWORD)(DWORD_PTR)g_mine;
    try {
        auto f = winrt::get_activation_factory<Hosting::DesktopWindowXamlSource, Hosting::IDesktopWindowXamlSourceFactory>();
        void** vt = *(void***)winrt::get_abi(f);
        WindhawkUtils::SetFunctionHook((Make_t)vt[6], Make_h, &Make_o); Wh_ApplyHookOperations();
    } catch (winrt::hresult_error const& e) { Log(L"reach: %08X", (unsigned)e.code()); }
}

using CreateWindowExW_t = decltype(&CreateWindowExW);
CreateWindowExW_t CreateWindowExW_o;
HWND WINAPI CreateWindowExW_h(DWORD ex, LPCWSTR c, LPCWSTR n, DWORD s, int x, int y, int w, int h, HWND p, HMENU m, HINSTANCE i, PVOID q) {
    HWND r = CreateWindowExW_o(ex, c, n, s, x, y, w, h, p, m, i, q);
    if (!r || !c || !HIWORD(c) || g_unloading) return r;
    if (!wcscmp(c, L"XAMLMessageWindowClass") || !wcscmp(c, L"XamlWindow")) Reach();
    if (!wcscmp(c, L"XamlWindow") && GetCurrentThreadId() == g_thread) {
        g_windows.push_back(r); WindhawkUtils::SetWindowSubclassFromAnyThread(r, Sub, 0);
        if (g_mine) SetTimer(g_mine, 1, 100, nullptr);
    }
    return r;
}

BOOL Wh_ModInit() {
    g_msg = RegisterWindowMessage(L"Vitra.Capture");
    g_map = CreateFileMapping(INVALID_HANDLE_VALUE, nullptr, PAGE_READWRITE, 0, sizeof(Shared), L"Local\\VitraCapture");
    g_shared = g_map ? (Shared*)MapViewOfFile(g_map, FILE_MAP_ALL_ACCESS, 0, 0, sizeof(Shared)) : nullptr;
    if (!g_shared) return FALSE;
    *g_shared = {}; g_shared->size = sizeof(Shared); g_shared->pid = GetCurrentProcessId();
    Load();
    WindhawkUtils::SetFunctionHook(CreateWindowExW, CreateWindowExW_h, &CreateWindowExW_o);
    Log(L"init %u", GetCurrentProcessId());
    return TRUE;
}

void Wh_ModSettingsChanged() { if (g_mine) SetTimer(g_mine, 1, 100, nullptr); }

void Wh_ModBeforeUninit() { g_unloading = true; }

void Wh_ModUninit() {
    if (g_mine) SendMessageTimeout(g_mine, WM_APP, 0, 0, SMTO_NORMAL, 3000, nullptr);
    for (HWND h : g_windows) if (IsWindow(h)) WindhawkUtils::RemoveWindowSubclassFromAnyThread(h, Sub);
    UnregisterClass(L"VitraCaptureOrders", GetModuleHandle(nullptr));
    if (g_shared) { g_shared->state = 0; g_shared->hwnd = 0; Tell(kChanged, 0, false); UnmapViewOfFile(g_shared); }
    if (g_map) CloseHandle(g_map);
}
