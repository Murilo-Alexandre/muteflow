using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Vitra
{
    /// <summary>The language of the app: what Windows uses, unless chosen in it. The texts are in English and in
    /// Brazilian Portuguese in the code; the other languages, in app/lang, are found by the English text.</summary>
    public static class Lang
    {
        /// <summary>Each language, by its own name.</summary>
        public static readonly string[][] All =
        {
            new[] { "pt-BR", "Português (Brasil)" }, new[] { "en", "English" }, new[] { "es", "Español" }, new[] { "zh-CN", "简体中文" },
            new[] { "fr", "Français" }, new[] { "de", "Deutsch" }, new[] { "it", "Italiano" }, new[] { "ja", "日本語" },
            new[] { "ko", "한국어" }, new[] { "pt-PT", "Português (Portugal)" }, new[] { "ru", "Русский" },
        };

        static string code; static Dictionary<string, string> table; static List<KeyValuePair<Regex, string>> shapes;

        public static string Code
        {
            get { if (code == null) Code = Resolve(); return code; }
            set { table = Table(value); shapes = Shapes(table); code = value; }
        }

        public static string Name(string of) { foreach (var l in All) if (l[0] == of) return l[1]; return of; }

        public static string Resolve()
        {
            string chosen = Store.App("language");
            foreach (var l in All) if (l[0] == chosen) return chosen;
            var c = CultureInfo.CurrentUICulture; string two = c.TwoLetterISOLanguageName;
            if (two == "pt") return c.Name == "pt-PT" ? "pt-PT" : "pt-BR";
            if (two == "zh") return "zh-CN";
            foreach (var l in All) if (l[0] == two) return two;
            return "en";
        }

        static Dictionary<string, string> Table(string of)
        {
            var t = new Dictionary<string, string>();
            using (var s = typeof(Lang).Assembly.GetManifestResourceStream("lang." + of + ".json"))
                if (s != null) using (var r = new StreamReader(s)) foreach (var p in Setup.Json.Map(r.ReadToEnd())) t[p.Key] = (string)p.Value;
            return t;
        }

        // "Vitra {v} is ready": the texts that already come with something of theirs inside.
        static List<KeyValuePair<Regex, string>> Shapes(Dictionary<string, string> t)
        {
            var all = new List<KeyValuePair<Regex, string>>();
            foreach (var p in t) if (p.Key.Contains("{v}")) all.Add(new KeyValuePair<Regex, string>(new Regex("^" + Regex.Escape(p.Key).Replace("\\{v}", "(.+)") + "$", RegexOptions.Singleline), p.Value));
            return all;
        }

        public static string T(string en, string pt) { return Code == "pt-BR" ? pt ?? en : Of(en) ?? pt; }

        static string Of(string en)
        {
            string s;
            if (en == null || table.Count == 0) return en;
            if (table.TryGetValue(en, out s)) return s;
            foreach (var p in shapes) { var m = p.Key.Match(en); if (m.Success) return p.Value.Replace("{v}", m.Groups[1].Value); }
            return en;
        }

        /// <summary>The widgets' texts, written in Portuguese, in the language of the app.</summary>
        public static string Tr(string pt)
        {
            string en;
            return Code != "pt-BR" && pt != null && Texts.TryGetValue(pt, out en) ? Of(en) : pt;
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
