using System;
using System.Collections.Generic;
using System.Globalization;

namespace Vitra
{
    /// <summary>English or Brazilian Portuguese: what Windows uses, unless chosen in the app.</summary>
    public static class Lang
    {
        public static bool English = Resolve();

        public static bool Resolve()
        {
            string chosen = Store.App("language");
            if (chosen == "en") return true;
            if (chosen == "pt-BR") return false;
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "pt";
        }

        public static string T(string en, string pt) { return English ? en : pt; }

        /// <summary>The widgets' texts, written in Portuguese, in the language of the app.</summary>
        public static string Tr(string pt)
        {
            string en;
            return English && pt != null && Texts.TryGetValue(pt, out en) ? en : pt;
        }

        static readonly Dictionary<string, string> Texts = new Dictionary<string, string>
        {
            { "Alto-falantes", "Speakers" }, { "Painel de dispositivos", "Device panel" }, { "Personalizar…", "Customize…" },
            { "Iniciar com o Windows", "Start with Windows" }, { "Configurações de som do Windows", "Windows sound settings" },
            { "Sair do MuteFlow", "Quit" }, { "Áudio", "Audio" }, { "Controle dos dispositivos", "Device control" },
            { "Nenhum dispositivo de saída encontrado.", "No output device found." }, { "Personalizar", "Customize" },
            { "Aparência, animação e widgets do MuteFlow · as mudanças valem na hora", "MuteFlow's look, animation and widgets · changes apply at once" },
            { "Prévia ao vivo · clique para ver cada transição", "Live preview · click to see each transition" },
            { "Ativo", "On" }, { "Misto", "Mixed" }, { "Desativado", "Off" }, { "Repetir animações", "Repeat the animations" },
            { "Estilo", "Style" }, { "Define a paleta, a espessura e o brilho do ícone.", "Sets the icon's palette, thickness and glow." },
            { "Animação", "Animation" }, { "Como o ícone se transforma ao desativar e ativar.", "How the icon changes when turned off and on." },
            { "Velocidade", "Speed" }, { "Calma", "Calm" }, { "Rápida", "Fast" }, { "Tamanho e brilho", "Size and glow" }, { "Tamanho", "Size" },
            { "Intensidade do brilho", "Glow" }, { "Sem brilho", "No glow" }, { "Cores", "Colors" },
            { "Escolha uma cor por estado, ou deixe a do estilo.", "Pick a color for each state, or keep the style's." },
            { "Alto-falante", "Speaker" }, { "Ativo (ondas)", "On (waves)" }, { "Desativado (X)", "Off (X)" },
            { "Cada widget controla um dispositivo ou um grupo. O nome é só seu: não muda nada no Windows.", "Each widget controls a device or a group. The name is only yours: nothing changes in Windows." },
            { "Adicionar widget", "Add a widget" }, { "Quais saídas aparecem no painel (e em “Ativar/Desativar todos”).", "Which outputs show in the panel (and in “Turn all on/off”)." },
            { "Geral", "General" }, { "Abre os widgets ao entrar na sua conta", "Opens the widgets when you sign in" },
            { "MuteFlow · ativa/desativa saídas de áudio como “Permitir / Não permitir” do Windows", "MuteFlow · turns audio outputs on and off, like “Allow / Don't allow” in Windows" },
            { "Padrão, ciano", "Default, cyan" }, { "Violeta intenso", "Deep violet" }, { "Vidro, azul da ilha", "Glass, the island's blue" }, { "Champanhe", "Champagne" }, { "Sofisticado", "Refined" },
            { "Fluxo", "Flow" }, { "Tesoura", "Scissors" }, { "Eco", "Echo" }, { "Sutil", "Subtle" }, { "Ondas recolhem, o X gira", "Waves fold, the X spins" },
            { "As ondas viram o X", "The waves become the X" }, { "Eco ao ativar", "Echo when turned on" }, { "Calma, sem molas", "Calm, no springs" },
            { "Ativar todos", "Turn all on" }, { "Desativar todos", "Turn all off" }, { "Central Vitra", "Vitra center" },
        };
    }
}
