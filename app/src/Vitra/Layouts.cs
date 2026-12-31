using System;
using System.Collections.Generic;
using System.Linq;

namespace Vitra
{
    /// <summary>A look that is several options at once: choosing it sets them, and each one can be changed afterwards.</summary>
    public sealed class Style
    {
        public string Key; public Words Name; public Dictionary<string, string> Values;
        public string Credit; // whose theme it comes from
        public Words Group;   // the heading it is under
        public string Draw;   // what its picture needs beyond the values
        public Style(string key, Words name, string values, string credit = null)
        {
            Key = key; Name = name; Credit = credit;
            Values = new Dictionary<string, string>(); // the last word counts
            foreach (var x in values.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) { int i = x.IndexOf('='); Values[x.Substring(0, i).Trim()] = x.Substring(i + 1).Trim(); }
        }
    }

    /// <summary>Options that belong together, under a title; seen only while `When` holds.</summary>
    public sealed class Place
    {
        public Words Name, Hint; public string When;
        public string Cards;            // the option chosen with pictures
        public string Styles;           // the list of Styles chosen with pictures
        public string[] Rows = new string[0]; // "key" or "key ? when"
    }

    public sealed class Sheet { public string Key; public Words Name, Hint; public List<Place> Places = new List<Place>(); }

    /// <summary>
    /// Where each option is in the app: by what it is for, and only when it has an effect with what is chosen.
    /// The options themselves come from the modules (see SchemaReader); one without a place shows in the last sheet.
    /// </summary>
    public static class Layouts
    {
        static Sheet S(string key, Words name, Words hint, params Place[] places) { return new Sheet { Key = key, Name = name, Hint = hint, Places = places.ToList() }; }
        static Place P(Words name, string when, params string[] rows) { return new Place { Name = name, When = when, Rows = rows }; }
        static Place P(Words name, Words hint, string when, params string[] rows) { return new Place { Name = name, Hint = hint, When = when, Rows = rows }; }
        static Place Cards(Words name, Words hint, string key, string when = null) { return new Place { Name = name, Hint = hint, Cards = key, When = when }; }
        static Place Looks(Words name, Words hint, string list) { return new Place { Name = name, Hint = hint, Styles = list }; }
        static readonly Words None = new Words(null, null);

        /// <summary>Kept by the module as a result of another option: never shown.</summary>
        public static readonly HashSet<string> Derived = new HashSet<string> { "Island/islandAutoHide", "Island/islandLineClick", "Dock/appearance.style", "Dock/animation.enabled", "Dock/animation.motion", "Dock/liquid.enabled", "Island/islandLiquidGlass", "Island/islandFrosted", "Start/menu.theme", "Center/panels.theme" };

        /// <summary>Shown the other way round: how transparent, for what is kept as how opaque.</summary>
        public static readonly HashSet<string> Inverted = new HashSet<string> { "Dock/appearance.opacity", "Dock/line.opacity", "Island/islandLineOpacity", "Island/islandOpacity", "Glass/effect.windowOpacity", "Glass/inactive.windowOpacity", "Glass/effect.opacity", "Glass/inactive.opacity", "Start/look.opacity", "Center/look.opacity", "Dock/icons.tileOpacity", "Island/glass.tint", "Island/glass.panelTint" };

        /// <summary>Simpler names than the modules' own, where the place already says what it is about.</summary>
        public static readonly Dictionary<string, Words[]> Names = new Dictionary<string, Words[]>
        {
            { "Dock/appearance.opacity", new[] { new Words("Transparency", "Transparência"), new Words("How much of what is behind shows through", "O quanto se vê do que está atrás") } },
            { "Dock/appearance.gap", new[] { new Words("Space between the pieces", "Espaço entre as peças"), None } },
            { "Dock/icons.tileOpacity", new[] { new Words("Transparency", "Transparência"), None } },
            { "Dock/icons.tileColor", new[] { new Words("Color", "Cor"), new Words("Empty: follows Windows' light or dark mode", "Vazio: acompanha o modo claro ou escuro do Windows") } },
            { "Dock/icons.tileCorners", new[] { new Words("Rounded corners", "Cantos arredondados"), new Words("0: square; 100: round", "0: quadrado; 100: redondo") } },
            { "Dock/icons.tileSize", new[] { new Words("Room around the icon", "Folga em volta do ícone"), None } },
            { "Dock/elements.indicators", new[] { new Words("Mark the open apps", "Marcar os aplicativos abertos"), None } },
            { "Dock/elements.markSize", new[] { new Words("Size of the mark (%)", "Tamanho da marca (%)"), None } },
            { "Dock/elements.markColor", new[] { new Words("Color of the app in use", "Cor do aplicativo em uso"), new Words("Empty: Windows' accent color", "Vazio: a cor de destaque do Windows") } },
            { "Dock/elements.othersColor", new[] { new Words("Color of the other open apps", "Cor dos outros aplicativos abertos"), new Words("Empty: a soft gray", "Vazio: um cinza suave") } },
            { "Start/look.opacity", new[] { new Words("Transparency", "Transparência"), new Words("How much of what is behind shows through", "O quanto se vê do que está atrás") } },
            { "Center/look.opacity", new[] { new Words("Transparency", "Transparência"), new Words("How much of what is behind shows through", "O quanto se vê do que está atrás") } },
            { "Start/look.blur", new[] { new Words("Blur", "Desfoque"), new Words("How blurred what is behind looks", "O quanto o que está atrás fica embaçado") } },
            { "Center/look.blur", new[] { new Words("Blur", "Desfoque"), new Words("How blurred what is behind looks", "O quanto o que está atrás fica embaçado") } },
            { "Dock/appearance.blur", new[] { new Words("Blur", "Desfoque"), new Words("How blurred what is behind looks", "O quanto o que está atrás fica embaçado") } },
            { "Dock/appearance.saturation", new[] { new Words("Vividness", "Vivacidade"), new Words("How strong the colors behind look; 100 leaves them as they are", "A força das cores que estão atrás; 100 deixa como são") } },
            { "Dock/appearance.color", new[] { new Words("Color", "Cor"), new Words("Empty: follows Windows' light or dark mode", "Vazio: acompanha o modo claro ou escuro do Windows") } },
            { "Dock/appearance.border", new[] { new Words("Border", "Borda"), None } },
            { "Dock/appearance.borderColor", new[] { new Words("Border color", "Cor da borda"), None } },
            { "Dock/appearance.highlight", new[] { new Words("Shine at the top", "Brilho na parte de cima"), None } },
            { "Dock/appearance.height", new[] { new Words("Height", "Altura"), None } },
            { "Dock/appearance.cornerRadius", new[] { new Words("Rounded corners", "Cantos arredondados"), None } },
            { "Dock/appearance.minWidth", new[] { new Words("Minimum width", "Largura mínima"), new Words("0: as wide as the icons. At the end: the whole screen", "0: a largura dos ícones. No fim: a tela inteira") } },
            { "Dock/appearance.padding", new[] { new Words("Room at the ends", "Espaço nas pontas"), None } },
            { "Dock/icons.size", new[] { new Words("Size", "Tamanho"), None } },
            { "Dock/icons.spacing", new[] { new Words("Space between them", "Espaço entre eles"), None } },
            { "Dock/animation.scale", new[] { new Words("How much (%)", "Quanto (%)"), new Words("How much the icon under the mouse grows or jumps", "Quanto o ícone sob o mouse cresce ou salta") } },
            { "Dock/animation.radius", new[] { new Words("Reach", "Alcance"), new Words("How far from the mouse the icons still move", "Até que distância do mouse os ícones ainda se mexem") } },
            { "Dock/animation.spread", new[] { new Words("Neighbors move away (%)", "Vizinhos se afastam (%)"), None } },
            { "Dock/liquid.intensity", new[] { new Words("Height of the wave (%)", "Altura da onda (%)"), None } },
            { "Dock/liquid.reach", new[] { new Words("Width of the wave", "Largura da onda"), None } },
            { "Dock/liquid.elasticity", new[] { new Words("Bounce (%)", "Balanço (%)"), new Words("How much the wave swings before it stops", "Quanto a onda balança antes de parar") } },
            { "Dock/line.opacity", new[] { new Words("Transparency", "Transparência"), None } },
            { "Island/islandLineOpacity", new[] { new Words("Transparency", "Transparência"), None } },
            { "Island/islandOpacity", new[] { new Words("Transparency", "Transparência"), new Words("Of the open island", "Da ilha aberta") } },
            { "Island/islandExpand", new[] { new Words("How it opens and closes", "Como ela abre e fecha"), None } },
            { "Island/islandAutoHideDelay", new[] { new Words("Closes after", "Fecha depois de"), None } },
            { "Island/islandGlassBlur", new[] { new Words("Blur", "Desfoque"), new Words("How blurred what is behind looks", "O quanto o que está atrás fica embaçado") } },
            { "Island/glass.tint", new[] { new Words("Transparency", "Transparência"), new Words("How much of what is behind shows through", "O quanto se vê do que está atrás") } },
            { "Island/glass.panelTint", new[] { new Words("Transparency of the panels", "Transparência dos painéis"), new Words("Of the panels that the island opens", "Dos painéis que a ilha abre") } },
            { "Island/glass.saturation", new[] { new Words("Vividness", "Vivacidade"), new Words("How strong the colors behind look; 100 leaves them as they are", "A força das cores que estão atrás; 100 deixa como são") } },
            { "Island/glass.shine", new[] { new Words("Shine", "Brilho"), None } },
            { "Island/glass.edge", new[] { new Words("Border of light", "Borda de luz"), None } },
            { "Island/glass.shadow", new[] { new Words("Shadow", "Sombra"), None } },
            { "Island/islandGlassTranslucent", new[] { new Words("Lighter glass", "Vidro mais leve"), new Words("Less color over it, and livelier colors behind", "Menos cor por cima e cores mais vivas atrás") } },
            { "Island/islandGlassLight", new[] { new Words("Light and shadow, as on macOS", "Luz e sombra, como no macOS"), None } },
            { "Island/islandEdge", new[] { new Words("Border", "Borda"), None } },
            { "Island/islandPillHeight", new[] { new Words("Height", "Altura"), None } },
            { "Island/islandPillCorners", new[] { new Words("Rounded corners", "Cantos arredondados"), None } },
            { "Island/islandPillEnds", new[] { new Words("Room at the ends", "Espaço nas pontas"), None } },
            { "Island/islandSize", new[] { new Words("Whole island", "Ilha inteira"), None } },
            { "Island/islandIconSize", new[] { new Words("Icons", "Ícones"), None } },
            { "Island/islandTextSize", new[] { new Words("Texts", "Textos"), None } },
            { "Island/islandPanelSize", new[] { new Words("Panels", "Painéis"), None } },
            { "Glass/effect.opacity", new[] { new Words("Transparency", "Transparência"), new Words("How much of what is behind shows through the glass. Less is easier to read", "O quanto se vê do que está atrás pelo vidro. Menos facilita a leitura") } },
            { "Glass/inactive.opacity", new[] { new Words("Transparency", "Transparência"), None } },
            { "Glass/effect.windowOpacity", new[] { new Words("Transparency of everything", "Transparência de tudo"), new Words("Of the whole window, its texts and pictures too; works in any app", "Da janela inteira, também dos textos e imagens; funciona em qualquer aplicativo") } },
            { "Glass/inactive.windowOpacity", new[] { new Words("Transparency of everything", "Transparência de tudo"), None } },
            { "Glass/effect.colorDark", new[] { new Words("Color, in dark mode", "Cor, no modo escuro"), None } },
            { "Glass/effect.colorLight", new[] { new Words("Color, in light mode", "Cor, no modo claro"), None } },
        };

        static readonly Words Glass = new Words("Liquid glass", "Vidro líquido"), Frosted = new Words("Frosted glass", "Vidro fosco"), Solid = new Words("Solid color", "Cor sólida"), Clear = new Words("Transparent", "Transparente");
        const string Bare = "appearance.shape=together;appearance.gap=6;icons.tile=none;icons.tileColor=;icons.tileOpacity=60;icons.tileCorners=40;icons.tileSize=7;elements.mark=windows;elements.markSize=100;elements.markColor=;elements.othersColor=;";
        const string Plain = Bare + "appearance.cornerRadius=25;appearance.height=44;appearance.padding=8;appearance.edgeDistance=2;appearance.minWidth=0;appearance.border=1;appearance.borderColor=;appearance.color=;appearance.color2=;appearance.saturation=100;appearance.highlight=0;";
        const string Whole = Bare + "appearance.cornerRadius=0;appearance.height=44;appearance.padding=8;appearance.edgeDistance=0;appearance.minWidth=4000;appearance.saturation=100;appearance.border=0;appearance.borderColor=;appearance.color2=;appearance.highlight=0;";
        const string Tiles = Bare + "appearance.background=transparent;appearance.border=0;appearance.height=44;appearance.edgeDistance=2;appearance.minWidth=0;appearance.color2=;appearance.highlight=0;appearance.saturation=100;appearance.padding=8;";
        static readonly Words OfVitra = new Words("Vitra's", "Do Vitra"), OfTiles = new Words("With tiles", "Com azulejos"), OfColors = new Words("Colors", "Cores"), OfGlass = new Words("Glass", "Vidro"), OfSystems = new Words("Of other systems", "De outros sistemas"), OfTimes = new Words("Windows of other times", "Windows de outras épocas"), OfWhole = new Words("The whole width", "A largura toda");

        static readonly Words OfWindows = new Words("Windows' own, changed", "O do Windows, mudado"), OfShape = new Words("Another shape", "Outro formato");
        const string CenterOwn = "look.material=theme;look.color=;look.opacity=60;look.blur=20;look.ownCorners=0;look.ownBorder=0";
        const string StartOwn = "look.material=theme;look.color=;look.opacity=60;look.blur=20;look.ownCorners=0;look.ownBorder=0;look.textColor=";

        /// <summary>The looks of each list. The dock's named after a theme take its colors and measures, drawn by Vitra's own dock.</summary>
        public static readonly Dictionary<string, Style[]> Styles = new Dictionary<string, Style[]>
        {
            { "Dock/style", new[] {
                new Style("liquid", Glass, Plain + "appearance.background=liquid;appearance.opacity=70;appearance.blur=5") { Group = OfVitra },
                new Style("glass", Frosted, Plain + "appearance.background=glass;appearance.opacity=70;appearance.blur=20") { Group = OfVitra },
                new Style("solid", Solid, Plain + "appearance.background=solid;appearance.opacity=100") { Group = OfVitra },
                new Style("clear", Clear, Plain + "appearance.background=transparent;appearance.border=0") { Group = OfVitra },
                new Style("islands", new Words("Little islands", "Ilhotas"), Plain + "appearance.background=liquid;appearance.opacity=70;appearance.blur=5;appearance.shape=pieces;appearance.cornerRadius=16;appearance.gap=8;appearance.padding=0") { Group = OfVitra },
                new Style("groups", new Words("Glass in groups", "Vidro em grupos"), Plain + "appearance.background=glass;appearance.opacity=60;appearance.blur=16;appearance.shape=groups;appearance.cornerRadius=16;appearance.gap=8") { Group = OfVitra },
                new Style("native", new Words("Windows' own", "Do Windows"), Bare + "appearance.background=native") { Group = OfVitra },
                new Style("window", new Words("Window glass", "Vidro de janela"), Plain + "appearance.background=glass;appearance.opacity=70;appearance.blur=5", "WindowGlass") { Group = OfGlass },
                new Style("tinted", new Words("Tinted glass", "Vidro fumê"), Plain + "appearance.background=glass;appearance.color=000000;appearance.opacity=50;appearance.blur=18;appearance.cornerRadius=14;appearance.border=0", "TintedGlass") { Group = OfGlass },
                new Style("frosty", new Words("Frosty glass", "Vidro gelado"), Plain + "appearance.background=glass;appearance.color=D0D0D0;appearance.opacity=26;appearance.blur=20;appearance.cornerRadius=10;appearance.borderColor=808080", "FrostyGlass") { Group = OfGlass },
                new Style("surface", new Words("Surface", "Surface"), Plain + "appearance.background=glass;appearance.color=FFFFFF;appearance.opacity=7;appearance.blur=5;appearance.cornerRadius=20;appearance.borderColor=40FFFFFF;appearance.height=56;icons.tile=solid;icons.tileColor=101014;icons.tileOpacity=90;icons.tileCorners=55;icons.tileSize=8", "Surface") { Group = OfGlass },
                new Style("luminosity", new Words("Luminosity", "Luminosity"), Plain + "appearance.background=glass;appearance.color=2A2A30;appearance.opacity=45;appearance.blur=30;appearance.cornerRadius=15;appearance.borderColor=20FFFFFF;appearance.height=50", "Luminosity Dock") { Group = OfGlass },
                new Style("rosepine", new Words("Rosé Pine", "Rosé Pine"), Tiles + "icons.tile=solid;icons.tileColor=302D47;icons.tileOpacity=100;icons.tileCorners=32;icons.tileSize=7;elements.mark=outline;elements.markColor=EBBCBA;elements.othersColor=40EBBCBA", "RosePine") { Group = OfColors },
                new Style("rosebar", new Words("Rosé Pine, in a bar", "Rosé Pine, em barra"), Plain + "appearance.background=solid;appearance.color=191724;appearance.opacity=100;appearance.cornerRadius=18;appearance.borderColor=EBBCBA;elements.mark=line;elements.markColor=EBBCBA;elements.othersColor=6E6A86", "RosePine") { Group = OfColors },
                new Style("everblush", new Words("Everblush", "Everblush"), Plain + "appearance.background=solid;appearance.color=141B1E;appearance.opacity=100;appearance.cornerRadius=12;appearance.borderColor=268CCF7E;elements.mark=line;elements.markColor=8CCF7E;elements.othersColor=5B6A6E", "Everblush") { Group = OfColors },
                new Style("night", new Words("Black", "Preta"), Tiles + "icons.tile=solid;icons.tileColor=000000;icons.tileOpacity=100;icons.tileCorners=68;icons.tileSize=7;elements.mark=line;elements.markColor=FACC15", "xdark") { Group = OfColors },
                new Style("sunset", new Words("Sunset", "Pôr do sol"), Plain + "appearance.background=solid;appearance.color=7B2D6B;appearance.color2=E8704A;appearance.opacity=80;appearance.border=1;appearance.borderColor=60FFFFFF;appearance.cornerRadius=22;elements.mark=dot;elements.markColor=FFE1C4") { Group = OfColors },
                new Style("aurora", new Words("Aurora", "Aurora"), Plain + "appearance.background=solid;appearance.color=0F3B5F;appearance.color2=1C8F7A;appearance.opacity=78;appearance.border=1;appearance.borderColor=60B8FFE8;appearance.cornerRadius=22;elements.mark=dot;elements.markColor=9DFFE0") { Group = OfColors },
                new Style("squircle", new Words("Squircle", "Squircle"), Tiles + "icons.tile=solid;icons.tileColor=000000;icons.tileOpacity=55;icons.tileCorners=26;icons.tileSize=7;elements.mark=fill;elements.markColor=FFFFFF", "Squircle") { Group = OfTiles },
                new Style("matter", new Words("Matter", "Matter"), Tiles + "icons.tile=solid;icons.tileColor=26282E;icons.tileOpacity=92;icons.tileCorners=42;icons.tileSize=7;elements.mark=line", "Matter") { Group = OfTiles },
                new Style("pills", new Words("Pills", "Pílulas"), Tiles + "icons.tile=glass;icons.tileColor=000000;icons.tileOpacity=45;icons.tileCorners=38;icons.tileSize=7;elements.mark=outline", "Pills") { Group = OfTiles },
                new Style("bubbles", new Words("Bubbles", "Bolhas"), Tiles + "icons.tile=glass;icons.tileOpacity=40;icons.tileCorners=100;icons.tileSize=8;elements.mark=outline;elements.markColor=5F87B9", "Bubbles") { Group = OfTiles },
                new Style("macos", new Words("macOS", "macOS"), Plain + "appearance.background=glass;appearance.color=101010;appearance.opacity=24;appearance.blur=8;appearance.height=54;appearance.cornerRadius=20;appearance.borderColor=40FFFFFF;appearance.edgeDistance=6;elements.mark=dot;elements.markColor=60CDFF;elements.othersColor=90FFFFFF", "OS26 Liquid Glass") { Group = OfSystems },
                new Style("oneui", new Words("One UI", "One UI"), Plain + "appearance.background=glass;appearance.color=101010;appearance.opacity=20;appearance.blur=8;appearance.height=52;appearance.cornerRadius=25;appearance.borderColor=40FFFFFF;appearance.edgeDistance=6;elements.mark=line;elements.markColor=FFFFFF", "One UI") { Group = OfSystems },
                new Style("plasma", new Words("Plasma", "Plasma"), Whole + "appearance.background=glass;appearance.color=2A2E32;appearance.opacity=80;appearance.blur=30;elements.mark=wide;elements.markColor=3DAEE9", "Plasma") { Group = OfSystems },
                new Style("block", new Words("Of blocks", "De blocos"), Plain + "appearance.background=glass;appearance.color=6B4A2B;appearance.opacity=45;appearance.blur=4;appearance.cornerRadius=0;appearance.border=1;appearance.borderColor=3A2817;icons.tile=solid;icons.tileColor=8B8B8B;icons.tileOpacity=70;icons.tileCorners=0;icons.tileSize=6;elements.mark=dot;elements.markColor=60CDFF", "Minecraft") { Group = OfSystems },
                new Style("aero", new Words("Windows 7", "Windows 7"), Whole + "appearance.background=glass;appearance.color=74B8FC;appearance.opacity=35;appearance.blur=6;appearance.border=1;appearance.borderColor=C8E2FF;appearance.highlight=1;elements.mark=fill;elements.markColor=FFFFFF", "Windows7") { Group = OfTimes },
                new Style("vista", new Words("Windows Vista", "Windows Vista"), Whole + "appearance.background=glass;appearance.color=909296;appearance.color2=040C11;appearance.opacity=80;appearance.blur=8;appearance.border=1;appearance.borderColor=333333;elements.mark=wide;elements.markColor=00BEE0;elements.othersColor=80DDDDDD", "WinVista") { Group = OfTimes },
                new Style("xp", new Words("Windows XP", "Windows XP"), Whole + "appearance.background=solid;appearance.color=4993E6;appearance.color2=245EDB;appearance.opacity=100;appearance.border=1;appearance.borderColor=3168D5;appearance.highlight=1;elements.mark=fill;elements.markColor=1A4DBF;elements.othersColor=6599E6", "WinXP") { Group = OfTimes },
                new Style("zune", new Words("Zune", "Zune"), Whole + "appearance.background=solid;appearance.color=656565;appearance.color2=363636;appearance.opacity=100;appearance.border=1;appearance.borderColor=4B4B4B;elements.mark=fill;elements.markColor=FFFFFF", "Zune") { Group = OfTimes },
                new Style("wide", new Words("Whole glass", "Vidro inteiro"), Whole + "appearance.background=glass;appearance.color=;appearance.opacity=55;appearance.blur=18") { Group = OfWhole },
                new Style("lucent", new Words("Lucent", "Lucent"), Whole + "appearance.background=solid;appearance.color=00000000;appearance.color2=000000;appearance.opacity=67;elements.mark=fill", "Lucent") { Group = OfWhole },
                new Style("accent", new Words("Accent color", "Cor de destaque"), Whole + "appearance.background=glass;appearance.color=101418;appearance.opacity=60;appearance.blur=24;elements.mark=wide", "Oversimplified&Accentuated") { Group = OfWhole },
                new Style("inset", new Words("Whole, floating", "Inteira, flutuante"), Plain + "appearance.background=glass;appearance.opacity=70;appearance.blur=5;appearance.cornerRadius=20;appearance.minWidth=3900;appearance.edgeDistance=5", "WindowGlass FullLength") { Group = OfWhole },
            } },
            { "Dock/form", new[] {
                new Style("dock", new Words("Floating dock", "Dock flutuante"), "appearance.minWidth=0;appearance.edgeDistance=2;appearance.cornerRadius=25"),
                new Style("high", new Words("Higher dock", "Dock mais alta"), "appearance.minWidth=0;appearance.edgeDistance=8;appearance.cornerRadius=18"),
                new Style("joined", new Words("Joined to the edge", "Encostada na borda"), "appearance.minWidth=0;appearance.edgeDistance=0;appearance.cornerRadius=8"),
                new Style("floating", new Words("Whole, floating", "Inteira, flutuante"), "appearance.minWidth=3900;appearance.edgeDistance=5;appearance.cornerRadius=20"),
                new Style("bar", new Words("Whole bar", "Barra inteira"), "appearance.minWidth=4000;appearance.edgeDistance=0;appearance.cornerRadius=0"),
            } },
            { "Dock/motion", new[] {
                new Style("wave", new Words("Liquid wave", "Onda líquida"), "animation.enabled=1;animation.motion=zoom;liquid.enabled=1"),
                new Style("zoom", new Words("Magnify", "Lupa"), "animation.enabled=1;animation.motion=zoom;liquid.enabled=0"),
                new Style("lift", new Words("Jump", "Salto"), "animation.enabled=1;animation.motion=lift;liquid.enabled=0"),
                new Style("bump", new Words("Jump with a wave", "Salto com onda"), "animation.enabled=1;animation.motion=lift;liquid.enabled=1"),
                new Style("fan", new Words("Open fan", "Leque"), "animation.enabled=1;animation.motion=fan;liquid.enabled=0"),
                new Style("fanwave", new Words("Fan with a wave", "Leque com onda"), "animation.enabled=1;animation.motion=fan;liquid.enabled=1"),
                new Style("still", new Words("None", "Nenhuma"), "animation.enabled=0;liquid.enabled=0"),
            } },
            { "Start/theme", new[] {
                new Style("", new Words("Windows' own", "Do Windows"), "menu.theme=;" + StartOwn) { Group = new Words("Windows' own, changed", "O do Windows, mudado"), Draw = "2B2B2B 96 8 - menu" },
                new Style("NoRecommendedSection", new Words("Without Recommended", "Sem Recomendados"), "menu.theme=NoRecommendedSection;" + StartOwn) { Group = new Words("Windows' own, changed", "O do Windows, mudado"), Draw = "2B2B2B 96 8 - pinned" },
                new Style("LiquidGlass", new Words("Liquid glass", "Vidro líquido"), "menu.theme=LiquidGlass;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "303030 20 12 808080 menu" },
                new Style("LiquidGlass2", new Words("Liquid glass, newer", "Vidro líquido, mais novo"), "menu.theme=LiquidGlass2;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "000000 14 30 A0A0A0 menu" },
                new Style("WindowGlass", new Words("Window glass", "Vidro de janela"), "menu.theme=WindowGlass;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "101010 40 22 707070 cards" },
                new Style("WindowGlass_variant_Minimal", new Words("Window glass, minimal", "Vidro de janela, mínimo"), "menu.theme=WindowGlass_variant_Minimal;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "101010 40 22 707070 menu" },
                new Style("FrostyGlass", new Words("Frosty glass", "Vidro gelado"), "menu.theme=FrostyGlass;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "404040 25 10 808080 menu" },
                new Style("TintedGlass", new Words("Tinted glass", "Vidro fumê"), "menu.theme=TintedGlass;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "000000 62 14 - menu" },
                new Style("TranslucentStartMenu", new Words("Translucent", "Translúcido"), "menu.theme=TranslucentStartMenu;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "323232 25 15 - menu" },
                new Style("Oversimplified&Accentuated", new Words("Accent color", "Cor de destaque"), "menu.theme=Oversimplified&Accentuated;" + StartOwn) { Group = new Words("Glass", "Vidro"), Draw = "101418 62 20 - menu" },
                new Style("RosePine", new Words("Rosé Pine", "Rosé Pine"), "menu.theme=RosePine;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "191724 100 25 EBBCBA menu" },
                new Style("Everblush", new Words("Everblush", "Everblush"), "menu.theme=Everblush;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "141B1E 100 8 8CCF7E menu" },
                new Style("SunValley", new Words("Sun Valley", "Sun Valley"), "menu.theme=SunValley;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2A2D33 92 8 505050 menu" },
                new Style("21996", new Words("Sun Valley, from before", "Sun Valley, antigo"), "menu.theme=21996;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2A2D33 92 8 505050 menu" },
                new Style("Fluent2Inspired", new Words("Fluent 2", "Fluent 2"), "menu.theme=Fluent2Inspired;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2C2C32 82 12 606060 menu" },
                new Style("LegacyFluent", new Words("Fluent, from before", "Fluent, antigo"), "menu.theme=LegacyFluent;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2C2C32 82 0 - menu" },
                new Style("Fluid", new Words("Fluid", "Fluid"), "menu.theme=Fluid;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2C2C2C 90 16 - menu" },
                new Style("LayerMicaUI", new Words("Mica in layers", "Mica em camadas"), "menu.theme=LayerMicaUI;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2B2E3A 94 10 454A5C cards" },
                new Style("Borderless", new Words("Borderless", "Sem bordas"), "menu.theme=Borderless;" + StartOwn) { Group = new Words("Colors", "Cores"), Draw = "2B2B2B 92 8 - menu" },
                new Style("OS26 Tahoe App Launcher_variant_DarkCenter", new Words("macOS, dark", "macOS, escuro"), "menu.theme=OS26 Tahoe App Launcher_variant_DarkCenter;" + StartOwn) { Group = new Words("Of other systems", "De outros sistemas"), Draw = "1E1E1E 56 24 707070 center" },
                new Style("OS26 Tahoe App Launcher_variant_ClearCenter", new Words("macOS, clear", "macOS, claro"), "menu.theme=OS26 Tahoe App Launcher_variant_ClearCenter;" + StartOwn) { Group = new Words("Of other systems", "De outros sistemas"), Draw = "8A8A8A 35 24 B0B0B0 center" },
                new Style("OS26 Tahoe App Launcher_variant_DarkBottom", new Words("macOS, dark, at the bottom", "macOS, escuro, embaixo"), "menu.theme=OS26 Tahoe App Launcher_variant_DarkBottom;" + StartOwn) { Group = new Words("Of other systems", "De outros sistemas"), Draw = "1E1E1E 56 24 707070 menu" },
                new Style("OS26 Tahoe App Launcher_variant_ClearBottom", new Words("macOS, clear, at the bottom", "macOS, claro, embaixo"), "menu.theme=OS26 Tahoe App Launcher_variant_ClearBottom;" + StartOwn) { Group = new Words("Of other systems", "De outros sistemas"), Draw = "8A8A8A 35 24 B0B0B0 menu" },
                new Style("Raycast", new Words("Raycast", "Raycast"), "menu.theme=Raycast;" + StartOwn) { Group = new Words("Of other systems", "De outros sistemas"), Draw = "17171A 88 12 555558 list" },
                new Style("Windows10", new Words("Windows 10", "Windows 10"), "menu.theme=Windows10;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "1F1F1F 94 0 - side10" },
                new Style("Windows10_variant_Minimal", new Words("Windows 10, minimal", "Windows 10, mínimo"), "menu.theme=Windows10_variant_Minimal;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "242424 90 0 - side10" },
                new Style("Windows10X", new Words("Windows 10X", "Windows 10X"), "menu.theme=Windows10X;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "2B2B2B 90 4 555555 menu" },
                new Style("Windows11_Metro10", new Words("Metro", "Metro"), "menu.theme=Windows11_Metro10;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "1F1F1F 94 0 - tiles" },
                new Style("Windows11_Metro10Minimal", new Words("Metro, minimal", "Metro, mínimo"), "menu.theme=Windows11_Metro10Minimal;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "1F1F1F 94 0 - tiles" },
                new Style("Down Aero", new Words("Aero", "Aero"), "menu.theme=Down Aero;" + StartOwn) { Group = new Words("Windows of other times", "Windows de outras épocas"), Draw = "5A6A7A 45 24 C0D0E0 menu" },
                new Style("SideBySide", new Words("Side by side", "Lado a lado"), "menu.theme=SideBySide;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 8 - side" },
                new Style("SideBySide2", new Words("Side by side 2", "Lado a lado 2"), "menu.theme=SideBySide2;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 8 - side" },
                new Style("SideBySideMinimal", new Words("Side by side, minimal", "Lado a lado, mínimo"), "menu.theme=SideBySideMinimal;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 8 - side" },
                new Style("FullScreen", new Words("Whole screen", "Tela inteira"), "menu.theme=FullScreen;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "202024 80 0 - full" },
                new Style("FlyoutStartMenu", new Words("Flyout", "Suspenso"), "menu.theme=FlyoutStartMenu;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 8 555555 corner" },
                new Style("UniMenu", new Words("UniMenu", "UniMenu"), "menu.theme=UniMenu;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 94 8 - corner" },
                new Style("Command Center", new Words("Command center", "Central de comando"), "menu.theme=Command Center;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "202024 90 12 - center" },
                new Style("OnlySearch", new Words("Only the search", "Só a pesquisa"), "menu.theme=OnlySearch;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 10 - search" },
                new Style("OnlySearch_variant_Minimal", new Words("Only the search, minimal", "Só a pesquisa, mínimo"), "menu.theme=OnlySearch_variant_Minimal;" + StartOwn) { Group = new Words("Another shape", "Outro formato"), Draw = "2B2B2B 96 10 - search" },
            } },
            { "Center/theme", new[] {
                new Style("", new Words("Original", "Original"), "panels.theme=;" + CenterOwn) { Group = new Words("Windows' own", "Do Windows"), Draw = "2B2B2B 94 8 - panels" },
                new Style("FrostyGlass", new Words("Frosty glass", "Vidro gelado"), "panels.theme=FrostyGlass;" + CenterOwn) { Group = OfGlass, Draw = "404040 25 10 808080 panels" },
                new Style("LiquidGlass", new Words("Liquid glass", "Vidro líquido"), "panels.theme=LiquidGlass;" + CenterOwn) { Group = OfGlass, Draw = "303030 18 14 A0A0A0 panels" },
                new Style("WindowGlass", new Words("Window glass", "Vidro de janela"), "panels.theme=WindowGlass;" + CenterOwn) { Group = OfGlass, Draw = "202020 60 20 707070 panels" },
                new Style("WindowGlass_variant_alternative", new Words("Window glass 2", "Vidro de janela 2"), "panels.theme=WindowGlass_variant_alternative;" + CenterOwn) { Group = OfGlass, Draw = "202020 60 20 707070 panels" },
                new Style("TintedGlass", new Words("Tinted glass", "Vidro fumê"), "panels.theme=TintedGlass;" + CenterOwn) { Group = OfGlass, Draw = "000000 55 14 - panels" },
                new Style("TranslucentShell", new Words("Translucent", "Translúcido"), "panels.theme=TranslucentShell;" + CenterOwn) { Group = OfGlass, Draw = "323232 22 15 - panels" },
                new Style("Oversimplified&Accentuated", new Words("Accent color", "Cor de destaque"), "panels.theme=Oversimplified&Accentuated;" + CenterOwn) { Group = OfColors, Draw = "101418 70 20 - panels" },
                new Style("Matter", new Words("Matter", "Matter"), "panels.theme=Matter;" + CenterOwn) { Group = OfColors, Draw = "26282E 96 16 - panels" },
                new Style("Fluid", new Words("Fluid", "Fluid"), "panels.theme=Fluid;" + CenterOwn) { Group = OfColors, Draw = "2C2C2C 90 4 606060 panels" },
                new Style("LayerMicaUI", new Words("Mica in layers", "Mica em camadas"), "panels.theme=LayerMicaUI;" + CenterOwn) { Group = OfColors, Draw = "2B2E3A 94 10 454A5C panels" },
                new Style("Command Center", new Words("Command center", "Central de comando"), "panels.theme=Command Center;" + CenterOwn) { Group = OfColors, Draw = "2B2B2B 72 13 808080 panels" },
                new Style("OS26 Tahoe Glass", new Words("macOS", "macOS"), "panels.theme=OS26 Tahoe Glass;" + CenterOwn) { Group = OfSystems, Draw = "1E1E1E 50 25 878787 panels" },
                new Style("Borderless", new Words("Borderless", "Sem bordas"), "panels.theme=Borderless;" + CenterOwn) { Group = OfShape, Draw = "2B2B2B 94 8 - panels" },
                new Style("Unified", new Words("All in one", "Tudo junto"), "panels.theme=Unified;" + CenterOwn) { Group = OfShape, Draw = "2B2B2B 94 8 - panels" },
                new Style("BetterControl11", new Words("Upright sliders", "Controles em pé"), "panels.theme=BetterControl11;" + CenterOwn) { Group = OfShape, Draw = "2B2B2B 94 8 - panels" },
                new Style("Densy", new Words("Compact", "Compacto"), "panels.theme=Densy;" + CenterOwn) { Group = OfShape, Draw = "2B2B2B 96 0 606060 panels" },
                new Style("10JumpLists", new Words("Square lists", "Listas quadradas"), "panels.theme=10JumpLists;" + CenterOwn) { Group = OfShape, Draw = "2B2B2B 94 8 - panels" },
            } },
            { "Island/material", new[] {
                new Style("liquid", Glass, "islandLiquidGlass=1;islandFrosted=0"),
                new Style("frosted", Frosted, "islandLiquidGlass=0;islandFrosted=1"),
                new Style("solid", Solid, "islandLiquidGlass=0;islandFrosted=0"),
            } },
        };

        static readonly Dictionary<string, List<Sheet>> all = new Dictionary<string, List<Sheet>>
        {
            { "Dock", new List<Sheet> {
                S("style", new Words("Themes", "Temas"), new Words("Ready looks, to begin with. Its shape, background, icons and animation can be changed afterwards, each in its page.", "Visuais prontos, para começar. O formato, o fundo, os ícones e a animação podem ser mudados depois, cada um na sua página."),
                    Looks(None, None, "Dock/style")),
                S("shape", new Words("Shape", "Formato"), new Words("The outline of the bar, whatever it is made of.", "O contorno da barra, seja qual for o material dela."),
                    Looks(None, None, "Dock/form"),
                    Cards(new Words("Pieces", "Peças"), None, "appearance.shape", "appearance.background!=native,transparent"),
                    P(None, "appearance.shape=groups,pieces & appearance.background!=native,transparent", "appearance.gap"),
                    P(new Words("Measures", "Medidas"), "appearance.background!=native", "appearance.height", "appearance.cornerRadius", "appearance.padding ? appearance.shape!=pieces", "appearance.minWidth", "appearance.edgeDistance")),
                S("fill", new Words("Background", "Fundo"), new Words("What the bar is made of; below are the settings of that only.", "Do que a barra é feita; embaixo ficam só os ajustes disso."),
                    Cards(new Words("Material", "Material"), None, "appearance.background"),
                    P(new Words("Color and transparency", "Cor e transparência"), "appearance.background=liquid,glass,solid", "appearance.opacity", "appearance.blur ? appearance.background=liquid,glass", "appearance.saturation ? appearance.background=liquid,glass", "appearance.color", "appearance.color2", "appearance.highlight ? appearance.background=glass,solid"),
                    P(new Words("Border", "Borda"), "appearance.background=liquid,glass,solid", "appearance.border", "appearance.borderColor ? appearance.border=1")),
                S("icons", new Words("Icons", "Ícones"), None,
                    P(None, null, "icons.size", "icons.spacing", "icons.plate", "icons.highRes"),
                    Cards(new Words("Tile behind each icon", "Azulejo atrás de cada ícone"), None, "icons.tile"),
                    P(None, "icons.tile!=none", "icons.tileOpacity", "icons.tileColor", "icons.tileCorners", "icons.tileSize"),
                    P(new Words("Open apps", "Aplicativos abertos"), null, "elements.indicators"),
                    Cards(None, None, "elements.mark", "elements.indicators=1"),
                    P(None, "elements.indicators=1 & elements.mark!=windows", "elements.markSize", "elements.markColor", "elements.othersColor"),
                    P(new Words("Notices on the icons", "Avisos nos ícones"), null, "windows.badges", "windows.flashing")),
                S("motion", new Words("Animation", "Animação"), new Words("What happens when the mouse passes over the icons; below are the settings of that animation only.", "O que acontece quando o mouse passa pelos ícones; embaixo ficam só os ajustes dessa animação."),
                    Looks(None, None, "Dock/motion"),
                    P(new Words("Icons", "Ícones"), "animation.enabled=1", "animation.scale", "animation.radius", "animation.speed", "animation.spread ? animation.motion=zoom,fan", "animation.curve", "animation.breathe"),
                    P(new Words("Wave of the glass", "Onda do vidro"), "liquid.enabled=1 & animation.enabled=1 & appearance.shape!=pieces", "liquid.intensity", "liquid.reach", "liquid.speed", "liquid.elasticity"),
                    P(new Words("Light", "Luz"), "animation.enabled=1 & appearance.background=liquid,glass,solid", "animation.light"),
                    Cards(new Words("When an app opens", "Quando um aplicativo abre"), None, "animation.launch"),
                    P(new Words("Always", "Sempre"), null, "animation.reflow")),
                S("items", new Words("What it shows", "O que aparece"), None,
                    P(None, null, "elements.apps", "elements.start", "elements.search", "elements.taskView", "elements.widgets", "elements.resume", "elements.tray", "elements.clock", "windows.showDesktop"),
                    P(new Words("Windows of the same app", "Janelas do mesmo aplicativo"), null, "windows.combine", "windows.combineOthers")),
                S("hide", new Words("Hiding and the line", "Esconder e listra"), new Words("Hidden, the taskbar closes into a line at the edge of the screen.", "Escondida, a barra vira uma listra na borda da tela."),
                    P(None, null, "behavior.hiding", "behavior.line ? behavior.hiding!=always,permanent"),
                    P(new Words("Line", "Listra"), "behavior.line=1 & behavior.hiding!=always,permanent", "line.open", "line.length", "line.thickness", "line.corners", "line.color", "line.opacity"),
                    P(new Words("Times", "Tempos"), "behavior.hiding!=always,permanent", "behavior.showDelay", "behavior.hideDelay", "behavior.showDuration", "behavior.hideDuration")),
                S("monitors", new Words("Position and monitors", "Posição e monitores"), None,
                    P(new Words("Position", "Posição"), null, "behavior.position", "behavior.alignment", "behavior.clickThrough"),
                    P(new Words("Monitors", "Monitores"), null, "monitors.show", "monitors.buttons", "monitors.rules")),
            } },
            { "Island", new List<Sheet> {
                S("closed", new Words("Closed island", "Ilha fechada"), new Words("How the island is while you don't use it.", "Como a ilha fica enquanto você não a usa."),
                    P(None, null, "islandExpand"),
                    Cards(new Words("Shape", "Formato"), None, "line.shape", "islandExpand!=3"),
                    P(new Words("Line", "Listra"), "line.shape=0 & islandExpand!=3", "line.length", "line.thickness", "line.corners", "line.color", "islandLineOpacity"),
                    P(new Words("Drop", "Gota"), "line.shape=1 & islandExpand!=3", "drop.width", "drop.height", "drop.gap", "islandLineOpacity"),
                    P(new Words("What it shows while closed", "O que ela mostra fechada"), "islandExpand!=3", "islandHideClock", "islandHideClockEdge ? islandHideClock=1", "islandMusicLine ? islandMedia=1", "islandMusicLinePill ? islandMusicLine=1 & islandMedia=1", "islandTimerLine ? islandTimer=1", "islandTimerHides ? islandTimerLine=1 & islandTimer=1", "islandLineFills ? islandDownloadFill=1 | islandChargeFill=1"),
                    P(new Words("When it opens and closes", "Quando ela abre e fecha"), "islandExpand!=3", "islandHideWhen", "islandAutoHideDelay", "islandLineWait ? islandExpand=1,2", "islandBarAutoHide ? islandBar=1", "islandHideAllStyles ? islandBar=2 | islandPillNotches!=0", "islandActivationWidth", "islandZoneAsPill", "islandLineFade ? islandBar!=1")),
                S("open", new Words("Open island", "Ilha aberta"), new Words("Choose a shape; below are the settings of that shape only.", "Escolha um formato; embaixo ficam só os ajustes dele."),
                    Cards(None, None, "islandBar"),
                    P(new Words("Pill", "Pílula"), "islandBar=0", "islandPillNotches", "islandGap", "islandFreeDrag", "islandVerticalSides ? islandFreeDrag=1"),
                    P(new Words("Fixed", "Fixa"), "islandBar=2", "islandNotches"),
                    P(new Words("Notches", "Entalhes"), "islandBar=0 & islandPillNotches!=0 | islandBar=2 & islandNotches!=0", "islandNotchCurve", "islandNotchOpen", "islandNotchEach", "islandNotchHideEmpty", "islandNotchGlass ? islandBar=2"),
                    P(new Words("Bar", "Barra"), "islandBar=1", "islandBarSide", "islandBarAlign", "islandBarInnerCorners", "islandBarCorners", "islandBarFixedSides", "islandBarPinOpen", "islandBarClear", "islandBarClearDesktop ? islandBarClear=1"),
                    P(new Words("Shape", "Formato"), null, "islandPillHeight", "islandPillCorners", "islandPillEnds"),
                    P(new Words("Sizes", "Tamanhos"), null, "islandSize", "islandIconSize", "islandTextSize", "islandPanelSize", "islandPanelsFollow", "islandFontOtherLetters"),
                    P(new Words("Monitors", "Monitores"), null, "islandAllMonitors", "islandFollowMouse ? islandAllMonitors=0", "islandOverFullscreen")),
                S("look", new Words("Color and glass", "Cor e vidro"), new Words("Choose what the island is made of; below are the settings of that only.", "Escolha do que a ilha é feita; embaixo ficam só os ajustes disso."),
                    Looks(None, None, "Island/material"),
                    P(new Words("Glass", "Vidro"), "islandLiquidGlass=1", "glass.tint", "glass.panelTint", "islandGlassBlur", "glass.saturation", "glass.shine", "glass.edge", "glass.shadow", "islandGlassTranslucent", "islandGlassLight"),
                    P(new Words("Glass", "Vidro"), "islandFrosted=1 & islandLiquidGlass=0", "islandPanelFrosted"),
                    P(new Words("Colors", "Cores"), null, "islandTheme", "islandColorBackground ? islandTheme=7", "islandColorText ? islandTheme=7", "islandColorIcons ? islandTheme=7", "islandWindowColor", "islandIconColors", "islandOpacity", "islandEdge"),
                    P(new Words("Neon", "Neon"), "islandTheme=8", "islandViceColors", "islandViceStrength", "islandViceFlow", "islandViceSpeed ? islandViceFlow=1", "islandViceBlack", "islandViceOwnBack", "islandVicePause ? islandPower=1")),
                S("motion", new Words("Animation", "Animação"), new Words("How the island opens, closes and changes.", "Como a ilha abre, fecha e se transforma."),
                    Cards(None, None, "motion.feel"),
                    P(None, "motion.feel!=4", "motion.speed")),
                S("clock", new Words("Clock and calendar", "Relógio e calendário"), None,
                    P(None, null, "islandClock"),
                    P(new Words("Clock", "Relógio"), "islandClock=1", "islandClockFormat", "clockSeconds", "clockWeekday", "islandWeekdayFull ? clockWeekday=1", "clockDate", "clockYear ? clockDate=1", "islandDateOrder ? clockDate=1", "islandMonthNumber ? clockDate=1", "islandClockCenter"),
                    P(new Words("Calendar", "Calendário"), null, "islandCalendarEvents", "islandCalendarTasks", "calendarHolidays", "islandCalendarBigDay", "islandLunar"),
                    P(new Words("World clocks", "Relógios mundiais"), null, "islandWorldClocks", "islandWorldClocksInClock ? islandWorldClocks=1"),
                    P(new Words("Countdown", "Contagem regressiva"), null, "islandCountdown", "islandCountdownEvents ? islandCountdown=1", "islandCountdownAlarms ? islandCountdown=1", "islandCountdownTimer ? islandCountdown=1", "islandCountdownPomodoro ? islandCountdown=1")),
                S("media", new Words("Music", "Música"), None,
                    P(None, null, "islandMedia"),
                    P(new Words("On the island", "Na ilha"), "islandMedia=1", "islandMediaAlways", "mediaTitle", "islandMediaCoverOnly ? mediaTitle=1", "islandMediaTitleLimit ? mediaTitle=1 & islandMediaCoverOnly=0", "islandMediaMarquee ? mediaTitle=1 & islandMediaCoverOnly=0", "mediaButtons", "islandMediaPlayOnly ? mediaButtons=1", "islandMediaButtonsSize ? mediaButtons=1", "islandMediaWheel", "islandMediaWheelReverse ? islandMediaWheel=1", "islandSongNotice", "islandVlcTitle"),
                    P(new Words("Player", "Player"), "islandMedia=1", "islandMediaStyle", "islandMediaPanelSize", "islandMediaMore", "islandMediaPanelVolume", "islandMediaTotalTime", "islandMediaTimesAlways ? islandMediaStyle=1", "islandMediaPanelPillSwitches"),
                    P(new Words("Visualizer", "Visualizador"), "islandMedia=1", "islandVisualizer", "islandVizStyle ? islandVisualizer=1", "islandVisualizerColor ? islandVisualizer=1", "islandVizSensitivity ? islandVisualizer=1", "islandVizHeight ? islandVisualizer=1", "islandVizWidth ? islandVisualizer=1 & islandVizStyle=0,4", "islandVizSpacing ? islandVisualizer=1 & islandVizStyle=0,4", "islandVizBars ? islandVisualizer=1", "islandVizFloor ? islandVisualizer=1", "islandVizFall ? islandVisualizer=1", "islandVizGlow ? islandVisualizer=1", "islandVisualizerSmooth ? islandVisualizer=1", "islandVizAppsBlock ? islandVisualizer=1"),
                    P(new Words("Lyrics", "Letras"), "islandMedia=1", "islandLyrics", "islandLyricsSize ? islandLyrics=1", "islandLyricsColor ? islandLyrics=1", "islandLyricsWords ? islandLyrics=1", "islandLyricsInTitle ? islandLyrics=1", "islandLyricsWindow ? islandLyrics=1", "islandLyricsIcon ? islandLyrics=1")),
                S("notices", new Words("Notices", "Avisos"), None,
                    P(new Words("Notices that open the island", "Avisos que abrem a ilha"), null, "bannerEnabled", "bannerMinimized ? bannerEnabled=1", "islandBannerPlace ? bannerEnabled=1", "islandBannerTime ? bannerEnabled=1", "islandBannerSize ? bannerEnabled=1", "islandBannerApart ? bannerEnabled=1", "islandBannerWidth ? bannerEnabled=1", "islandBannerCorners ? bannerEnabled=1", "islandBannerMarquee ? bannerEnabled=1", "islandBannerClickOutside ? bannerEnabled=1", "hideWindowsBanners ? bannerEnabled=1", "bannerWebPictures ? bannerEnabled=1"),
                    P(new Words("Bell", "Sino"), null, "islandBell", "islandBellWindows ? islandBell=1", "islandMissedList ? islandBell=1", "islandApps", "islandGroupApps ? islandApps=1", "islandFoldApps ? islandApps=1", "islandNotifyClickList ? islandApps=1", "islandNotificationStacks", "islandOwnsNotifications", "islandDndSilent"),
                    P(new Words("Of the computer", "Do computador"), null, "islandStatusNotices", "islandNoticeCharger ? islandStatusNotices=1", "islandNoticeLowBattery ? islandStatusNotices=1", "islandNoticeBluetooth ? islandStatusNotices=1", "islandNoticeBluetoothLow ? islandStatusNotices=1", "islandNoticeDnd ? islandStatusNotices=1", "islandNoticeDesktop ? islandStatusNotices=1", "islandCapsLock", "islandNumLock", "islandUsbNotify", "islandClipboard", "islandCopyCodes", "islandScreenshotFolder"),
                    P(new Words("Live activities", "Atividades ao vivo"), null, "islandLiveActivities", "islandActivityNotices ? islandLiveActivities=1", "islandActivityCards ? islandLiveActivities=1")),
                S("system", new Words("System", "Sistema"), new Words("What the island shows of the computer.", "O que a ilha mostra do computador."),
                    P(None, null, "islandNetwork", "islandVolume", "islandVolumePercent ? islandVolume=1", "islandBrightness", "islandBrightnessStep ? islandBrightness=1", "islandExternalBrightness ? islandBrightness=1 | islandNetwork=1", "islandMicrophone", "islandPrivacy", "islandInputMethod", "islandCapsLockPill", "islandThemeButton"),
                    P(new Words("Battery", "Bateria"), null, "islandBattery", "islandBatteryPercent ? islandBattery=1", "islandBatteryInside ? islandBattery=1", "islandBatteryStateColors ? islandBattery=1", "islandBatteryRing"),
                    P(new Words("Power button", "Botão de desligar"), null, "islandPower", "islandPowerSleep ? islandPower=1", "islandPowerHibernate ? islandPower=1", "islandPowerRestart ? islandPower=1", "islandPowerShutDown ? islandPower=1", "islandPowerLock ? islandPower=1", "islandPowerSignOut ? islandPower=1", "islandPowerConfirm ? islandPower=1"),
                    P(new Words("The island fills like a loading bar", "A ilha enche como barra de carregamento"), null, "islandDownloadFill", "islandDownloadStalled ? islandDownloadFill=1", "islandChargeFill", "islandFillStyle ? islandDownloadFill=1 | islandChargeFill=1 | islandTimerFill=1"),
                    P(new Words("Icons of other apps", "Ícones dos outros apps"), null, "islandTray", "islandTrayStyle ? islandTray=1", "trayKeepOpen ? islandTray=1", "trayListIsland ? islandTray=1", "islandTrayColumns ? islandTray=1 & islandTrayStyle=1"),
                    P(new Words("Processor, memory and video", "Processador, memória e vídeo"), null, "usageCpu", "usageCpuTemp", "usageRam", "usageGpu", "usageGpuTemp", "usageGpuClock", "usageVram", "islandAlertVram ? usageVram=1", "islandNetSpeed")),
                S("tools", new Words("Tools", "Ferramentas"), new Words("Extras that the island can have; the settings of each one show when it is on.", "Extras que a ilha pode ter; os ajustes de cada um aparecem quando ele está ligado."),
                    P(new Words("Timer", "Timer"), null, "islandTimer", "islandTimerFill ? islandTimer=1", "islandTimerFillOnly ? islandTimer=1 & islandTimerFill=1", "islandTimerWheel ? islandTimer=1", "islandTimerRings ? islandTimer=1", "islandAlarmOwnSound", "islandAlarmRingFor"),
                    P(new Words("Weather", "Clima"), null, "islandWeather", "islandWeatherUnit ? islandWeather=1", "islandWeatherCards ? islandWeather=1"),
                    P(new Words("Notes, tasks and apps", "Anotações, tarefas e apps"), null, "islandNotes", "islandTasks", "islandTaskDates ? islandTasks=1", "islandLauncher", "islandLauncherRecent ? islandLauncher=1", "islandLauncherKey ? islandLauncher=1", "islandCommands", "islandShortcuts", "islandProfiles", "islandUpdates", "islandAiUsage", "islandAiClaude ? islandAiUsage=1", "islandAiCodex ? islandAiUsage=1", "islandAiCustom ? islandAiUsage=1"),
                    P(new Words("Files and desktop", "Arquivos e área de trabalho"), null, "islandDesktops", "islandFocusedApp", "islandFocusedTitle ? islandFocusedApp=1", "islandMiddleClose", "islandFolders", "islandFolderThumbnails ? islandFolders=1", "islandShelf", "islandShelfLimit ? islandShelf=1", "islandUsbDrives", "islandRecycleBin", "islandDesktopClick", "islandWallpaper", "islandWallpaperTransition ? islandWallpaper=1", "islandWallpaperEngine ? islandWallpaper=1"),
                    P(new Words("One-click buttons", "Botões de um clique"), null, "pillNetwork", "pillBluetooth", "pillNightLight", "pillHotspot", "pillAirplane", "pillProject", "pillCast", "pillCaptions", "pillAccessibility", "pillScreenshot", "pillLock", "pillEmoji", "pillClipboard", "pillTaskManager", "pillCalculator", "pillExplorer", "pillShowDesktop", "pillOnScreenKeyboard", "pillTouchKeyboard", "pillWindowsSettings", "pillWinXMenu", "islandActionPages"),
                    P(new Words("For other programs", "Para outros programas"), null, "islandObs", "pillKomorebi", "komorebiWhkd ? pillKomorebi=1", "komorebiMasir ? pillKomorebi=1", "islandKomorebiLayout", "islandKomorebiHideEmpty", "islandGlazeWorkspaces", "islandGlazeHideEmpty ? islandGlazeWorkspaces=1")),
                S("pet", new Words("Faísca", "Faísca"), new Words("The little creature that lives on the island. For its drop without it: Closed island › Shape › Drop.", "O bichinho que mora na ilha. Para ter a gota sem ele: Ilha fechada › Formato › Gota."),
                    P(None, null, "islandPet"),
                    P(new Words("Look", "Aparência"), "islandPet=1", "islandFaiscaShape", "islandPetColor", "islandPetMoodColor", "islandPetSize", "islandPetGlow", "islandPetLeak"),
                    P(new Words("On the closed island", "Na ilha fechada"), "islandPet=1", "islandPetLine", "islandPetRoom ? islandPetLine=1", "islandPetLineShift ? islandPetLine=1"),
                    P(new Words("What it does", "O que ela faz"), "islandPet=1", "islandPetPersonality", "islandPetFollow", "islandPetDance", "islandFaiscaMoments", "islandFaiscaMore", "islandFaiscaHide", "islandPetSounds", "islandPetSoundVolume ? islandPetSounds=1", "islandFaiscaMenu", "islandFaiscaDay", "islandPetGames", "islandPetCare", "islandPetCarePace ? islandPetCare=1", "islandPetAskPlay ? islandPetCare=1"),
                    P(new Words("Balloon", "Balão"), "islandPet=1", "islandFaiscaThoughts", "islandFaiscaBubbleTime ? islandFaiscaThoughts!=0", "islandFaiscaBubbleSize ? islandFaiscaThoughts!=0", "islandFaiscaBubbleOpacity ? islandFaiscaThoughts!=0"),
                    P(new Words("What it reacts to", "A que ela reage"), "islandPet=1", "islandPetReacts", "islandPetBusyLimit ? islandPetReacts=1", "islandPetReactAll ? islandPetReacts=1", "islandPetReactNotify ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactFiles ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactDownload ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactScreenshot ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactVolume ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactUsb ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactCharger ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactWifiDown ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactWifiUp ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactSong ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactPomodoro ? islandPetReacts=1 & islandPetReactAll=0", "islandPetReactReminder ? islandPetReacts=1 & islandPetReactAll=0")),
                S("use", new Words("Mouse and keyboard", "Mouse e teclado"), None,
                    P(new Words("Mouse", "Mouse"), null, "islandHoverOpen", "islandHoverHighlight", "islandTips", "islandOrderDrag", "islandMinimizeButton", "islandArrowPins ? islandMinimizeButton=1"),
                    P(new Words("Shortcuts", "Atalhos"), null, "islandMinimizeKey", "islandClickThroughKey", "islandFullscreenKey", "islandWinN", "islandWinA")),
            } },
            { "Start", new List<Sheet> {
                S("theme", new Words("Themes", "Temas"), new Words("Choose a ready look. Everything in it can be changed afterwards, in the pages beside.", "Escolha um visual pronto. Tudo nele pode ser mudado depois, nas páginas ao lado."),
                    Looks(None, None, "Start/theme")),
                S("look", new Words("Material and colors", "Material e cores"), new Words("What the menu is made of, whatever the theme; below are the settings of that only.", "Do que o menu é feito, seja qual for o tema; embaixo ficam só os ajustes disso."),
                    Cards(new Words("Material", "Material"), None, "look.material"),
                    P(new Words("Color and transparency", "Cor e transparência"), "look.material=glass,solid", "look.opacity", "look.blur ? look.material=glass", "look.color"),
                    P(new Words("Border", "Borda"), null, "look.ownBorder", "look.borderWidth ? look.ownBorder=1", "look.borderColor ? look.ownBorder=1"),
                    P(new Words("Rounded corners", "Cantos arredondados"), null, "look.ownCorners", "look.corners ? look.ownCorners=1"),
                    P(new Words("Texts", "Textos"), null, "look.textColor")),
                S("layout", new Words("What it shows", "O que aparece"), new Words("How the menu is organized, whatever the theme.", "Como o menu é organizado, seja qual for o tema."),
                    Cards(None, None, "menu.layout"),
                    P(None, null, "menu.recommended")),
            } },
            { "Center", new List<Sheet> {
                S("theme", new Words("Themes", "Temas"), new Words("Choose a ready look for the notifications, the calendar and the quick settings. Everything in it can be changed afterwards.", "Escolha um visual pronto para as notificações, o calendário e os ajustes rápidos. Tudo nele pode ser mudado depois."),
                    Looks(None, None, "Center/theme")),
                S("look", new Words("Material and colors", "Material e cores"), new Words("What the panels are made of, whatever the theme; below are the settings of that only.", "Do que os painéis são feitos, seja qual for o tema; embaixo ficam só os ajustes disso."),
                    Cards(new Words("Material", "Material"), None, "look.material"),
                    P(new Words("Color and transparency", "Cor e transparência"), "look.material=glass,solid", "look.opacity", "look.blur ? look.material=glass", "look.color"),
                    P(new Words("Border", "Borda"), null, "look.ownBorder", "look.borderWidth ? look.ownBorder=1", "look.borderColor ? look.ownBorder=1"),
                    P(new Words("Rounded corners", "Cantos arredondados"), null, "look.ownCorners", "look.corners ? look.ownCorners=1")),
            } },
            { "Capture", new List<Sheet> {
                S("images", new Words("Images", "Imagens"), new Words("Two buttons more in the Snipping Tool's own toolbar. Taking pictures stays as it is in Windows.", "Dois botões a mais na barra da própria Ferramenta de Captura. Tirar capturas continua como é no Windows."),
                    P(new Words("Print", "Imprimir"), null, "images.print", "images.printer ? images.print=1", "images.fit ? images.print=1"),
                    P(new Words("Search with the image", "Pesquisar com a imagem"), null, "images.search", "images.engine ? images.search=1")),
                S("record", new Words("Screen recording", "Gravação de tela"), new Words("The tools that come with a recording. Without them, the Snipping Tool records as always.", "As ferramentas que vêm com uma gravação. Sem elas, a Ferramenta de Captura grava como sempre."),
                    P(None, null, "record.annotate", "record.start ? record.annotate=1")),
                S("tools", new Words("Drawing tools", "Ferramentas de anotação"), new Words("How each mark starts; everything can be changed in the panel while recording. Draw above to try; the right button clears.", "Como cada marcação começa; tudo pode ser mudado no painel durante a gravação. Desenhe acima para experimentar; o botão direito limpa."),
                    P(new Words("Stroke", "Traço"), null, "tools.color", "tools.width", "tools.opacity", "tools.dash", "tools.smooth", "tools.shadow"),
                    P(new Words("Shapes and arrows", "Formas e setas"), null, "tools.fill", "tools.arrow"),
                    P(new Words("Text", "Texto"), null, "tools.text", "tools.plate"),
                    P(new Words("Temporary marks", "Marcações temporárias"), null, "tools.temporary", "tools.seconds ? tools.temporary=1"),
                    P(new Words("Colors", "Cores"), null, "tools.favorites")),
                S("panel", new Words("Floating panel", "Painel flutuante"), new Words("Only you see it: neither the panel nor its menus go into the video.", "Só você vê: nem o painel nem os menus dele entram no vídeo."),
                    Cards(new Words("Material", "Material"), None, "look.theme"),
                    P(new Words("Look", "Aparência"), null, "look.opacity", "look.accent", "look.round"),
                    P(new Words("Layout", "Organização"), null, "panel.direction", "panel.order", "panel.size", "panel.collapsed", "panel.tips"),
                    P(new Words("Animations", "Animações"), null, "motion.enabled", "motion.speed ? motion.enabled=1", "motion.draw ? motion.enabled=1")),
                S("effects", new Words("Focus, zoom and laser", "Foco, zoom e laser"), new Words("They show in the video, only while you use them. Pass the mouse over each picture to try.", "Aparecem no vídeo, só enquanto você usa. Passe o mouse em cada quadro para experimentar."),
                    P(new Words("Focus", "Foco"), null, "focus.dim", "focus.shape", "focus.soft"),
                    P(new Words("Zoom", "Zoom"), null, "zoom.scale", "zoom.time"),
                    P(new Words("Laser pointer", "Ponteiro laser"), null, "laser.color", "laser.size", "laser.glow", "laser.trail")),
                S("input", new Words("Mouse and keyboard", "Mouse e teclado"), new Words("For who watches to follow what you do. Click above with both buttons to try.", "Para quem assiste acompanhar o que você faz. Clique acima com os dois botões para experimentar."),
                    P(new Words("Clicks", "Cliques"), null, "clicks.enabled"),
                    Cards(None, None, "clicks.style", "clicks.enabled=1"),
                    P(None, "clicks.enabled=1", "clicks.left", "clicks.right", "clicks.double", "clicks.size"),
                    P(new Words("Keys", "Teclas"), null, "keys.enabled", "keys.place ? keys.enabled=1", "keys.size ? keys.enabled=1", "keys.seconds ? keys.enabled=1")),
                S("privacy", new Words("Privacy", "Privacidade"), new Words("Regions that you cover during the recording: what is behind doesn't go into the video.", "Regiões que você cobre durante a gravação: o que está atrás não vai para o vídeo."),
                    Cards(new Words("How they are hidden", "Como são ocultadas"), None, "privacy.mode"),
                    P(None, null, "privacy.strength ? privacy.mode=mosaic,blur", "privacy.color ? privacy.mode=solid")),
                S("keysof", new Words("Shortcuts", "Atalhos"), new Words("They only exist while a recording with the tools is on. Empty: none.", "Só existem enquanto uma gravação com as ferramentas está em andamento. Vazio: nenhum."),
                    P(new Words("Drawing", "Desenho"), null, "keysof.toggle", "keysof.pen", "keysof.marker", "keysof.arrow", "keysof.rect", "keysof.text", "keysof.step", "keysof.undo", "keysof.clear", "keysof.hide"),
                    P(new Words("Presentation", "Apresentação"), null, "keysof.laser", "keysof.focus", "keysof.zoom"),
                    P(new Words("Screen recording", "Gravação de tela"), null, "keysof.panel", "keysof.pause")),
                S("island", new Words("Dynamic island", "Ilha dinâmica"), new Words("While something is recorded. The buttons that start a capture or a recording are in the island's quick controls: Add controls.", "Enquanto algo é gravado. Os botões que iniciam uma captura ou uma gravação ficam nos controles rápidos da ilha: Adicionar controles."),
                    P(None, null, "island.show", "island.hidden", "island.done")),
            } },
            { "Animations", new List<Sheet> {
                S("minimize", new Words("Minimize", "Minimizar"), new Words("Pass the mouse over each one to see it. Below, only what that animation has to adjust.", "Passe o mouse em cada uma para ver. Embaixo, só o que essa animação tem para ajustar."),
                    P(None, null, "minimize.enabled"), Cards(None, None, "minimize.style", "minimize.enabled=1"),
                    P(None, null, "minimize.duration ? minimize.enabled=1")),
                S("restore", new Words("Restore", "Restaurar"), new Words("Pass the mouse over each one to see it. Below, only what that animation has to adjust.", "Passe o mouse em cada uma para ver. Embaixo, só o que essa animação tem para ajustar."),
                    P(None, null, "restore.enabled"), Cards(None, None, "restore.style", "restore.enabled=1"),
                    P(None, null, "restore.duration ? restore.enabled=1")),
                S("open", new Words("Open", "Abrir"), new Words("Pass the mouse over each one to see it. Below, only what that animation has to adjust.", "Passe o mouse em cada uma para ver. Embaixo, só o que essa animação tem para ajustar."),
                    P(None, null, "open.enabled"), Cards(None, None, "open.style", "open.enabled=1"),
                    P(None, null, "open.duration ? open.enabled=1")),
                S("close", new Words("Close", "Fechar"), new Words("Pass the mouse over each one to see it. Below, only what that animation has to adjust.", "Passe o mouse em cada uma para ver. Embaixo, só o que essa animação tem para ajustar."),
                    P(None, null, "close.enabled"), Cards(None, None, "close.style", "close.enabled=1"),
                    P(None, null, "close.duration ? close.enabled=1", "close.blockSize ? close.enabled=1 & close.style=thanos,shatter,perlin", "close.direction ? close.enabled=1 & close.style=genie,windows10", "close.hidden ? close.enabled=1")),
                S("maximize", new Words("Maximize and Alt+Tab", "Maximizar e Alt+Tab"), None, P(new Words("Maximize", "Maximizar"), null, "maximize.enabled", "maximize.duration ? maximize.enabled=1"), P(new Words("Alt+Tab", "Alt+Tab"), null, "switch.enabled", "switch.duration ? switch.enabled=1")),
                S("all", new Words("For all of them", "Para todas"), None, P(new Words("Movement", "Movimento"), null, "motion.curve", "motion.intensity", "motion.followWindows"), P(new Words("Surprise me", "Sortear"), null, "motion.shuffle", "motion.shuffleClose"), P(new Words("Hidden taskbar", "Barra oculta"), null, "taskbar.reveal", "taskbar.revealDuration ? taskbar.reveal=1", "taskbar.nativeShowDesktop")),
                S("apps", new Words("Exceptions and advanced", "Exceções e avançado"), None, P(None, null, "exceptions"), P(new Words("Advanced", "Avançado"), null, "advanced.gpu", "advanced.gpuClose", "advanced.log")),
            } },
            { "Glass", new List<Sheet> {
                S("effect", new Words("Window in use", "Janela em uso"), new Words("Choose the effect; below are the settings of that effect only.", "Escolha o efeito; embaixo ficam só os ajustes dele."), Cards(None, None, "effect.type"), P(None, null, "effect.opacity ? effect.type=blur,solid", "effect.colorDark ? effect.type=blur,solid", "effect.colorLight ? effect.type=blur,solid", "effect.coverage ? effect.type!=none", "effect.windowOpacity")),
                S("inactive", new Words("Other windows", "Outras janelas"), None, P(None, null, "inactive.type", "inactive.opacity ? inactive.type=blur,solid", "inactive.windowOpacity")),
                S("frame", new Words("Corners and border", "Cantos e borda"), None, P(None, null, "frame.corners", "frame.border", "frame.borderColor ? frame.border=custom")),
                S("where", new Words("Where", "Onde"), None, P(None, null, "explorer.enabled", "store.enabled", "menus.enabled"), P(new Words("Classic windows", "Janelas clássicas"), null, "controls.render", "controls.accent ? controls.render!=none", "controls.systemColors")),
                S("rules", new Words("Apps with their own rules", "Aplicativos com regra própria"), None, P(None, null, "rules")),
            } },
        };

        /// <summary>The module's sheets; what the layout forgot goes into the last one, so that no option is ever lost.</summary>
        public static List<Sheet> For(Module m)
        {
            List<Sheet> own;
            if (!all.TryGetValue(m.Id, out own))
                return m.Groups.Select(g => new Sheet { Key = g.Key, Name = g.Name, Hint = g.Hint, Places = { new Place { Rows = (g.Children.Count > 0 && g.Kind != FieldKind.List ? g.Children : new List<Field> { g }).Select(f => f.Key).ToArray() } } }).ToList();
            var lost = Lost(m);
            if (lost.Count == 0) return own;
            var r = own.ToList(); r.Add(new Sheet { Key = "more", Name = new Words("More", "Mais"), Places = { new Place { Rows = lost.ToArray() } } });
            return r;
        }

        public static List<string> Lost(Module m)
        {
            List<Sheet> own; if (!all.TryGetValue(m.Id, out own)) return new List<string>();
            var put = new HashSet<string>(own.SelectMany(s => s.Places).SelectMany(p => p.Rows.Select(Key).Concat(new[] { p.Cards })));
            return m.Fields.Select(f => f.Key).Where(k => !put.Contains(k) && !Derived.Contains(m.Id + "/" + k)).ToList();
        }

        public static string Key(string row) { int i = row.IndexOf('?'); return (i < 0 ? row : row.Substring(0, i)).Trim(); }
        public static string When(string row) { int i = row.IndexOf('?'); return i < 0 ? null : row.Substring(i + 1).Trim(); }

        static bool Same(string a, string b) { return a == b || (b == "1" && (a == "true" || a == "-1")) || (b == "0" && (a == "false" || a == "")); }

        /// <summary>"a=1,2 & b!=0 | c=1": what an option needs to have an effect.</summary>
        public static bool Holds(string when, Func<string, string> get)
        {
            if (string.IsNullOrEmpty(when)) return true;
            return when.Split('|').Any(either => either.Split('&').All(one =>
            {
                bool not = one.Contains("!="); int i = one.IndexOf(not ? "!=" : "=");
                string v = get(one.Substring(0, i).Trim()) ?? "";
                return one.Substring(i + (not ? 2 : 1)).Trim().Split(',').Any(x => Same(v, x)) != not;
            }));
        }

        public static IEnumerable<string> Watched(string when) { return string.IsNullOrEmpty(when) ? new string[0] : when.Split('|', '&').Select(x => x.Substring(0, x.IndexOfAny(new[] { '!', '=' })).Trim()); }

        /// <summary>Where an option is, and whether it has an effect now: for the search.</summary>
        public static Sheet Of(Module m, string key, out Place place, out bool now)
        {
            Sheet found = null; place = null; now = false;
            foreach (var s in For(m)) foreach (var p in s.Places)
            {
                string row = p.Cards == key ? key : p.Rows.FirstOrDefault(r => Key(r) == key);
                if (row == null) continue;
                bool on = Holds(p.When, m.Get) && Holds(When(row), m.Get);
                if (found == null || on && !now) { found = s; place = p; now = on; }
            }
            return found;
        }

        /// <summary>The look in use: the one chosen, while what defines it is still so.</summary>
        public static Style Now(Module m, string list)
        {
            var styles = Styles[list]; string said = list == "Dock/style" ? m.Get("appearance.style") : "";
            var chosen = styles.FirstOrDefault(s => s.Key == said);
            string kind = list == "Dock/style" ? "appearance.background" : null;
            if (chosen != null && (kind == null || chosen.Values[kind] == m.Get(kind))) return chosen;
            return styles.FirstOrDefault(s => kind != null ? s.Values[kind] == m.Get(kind) : list == "Start/theme" ? s.Key == m.Get("menu.theme") : list == "Center/theme" ? s.Key == m.Get("panels.theme") : s.Values.All(v => Same(m.Get(v.Key), v.Value))) ??
                   (list == "Island/material" ? styles[0] : list == "Dock/motion" && !Same(m.Get("animation.enabled"), "1") ? styles.First(x => x.Key == "still") : styles[0]);
        }

        public static void Use(Module m, string list, Style s)
        {
            foreach (var v in s.Values) if (m.Get(v.Key) != v.Value) m.Set(v.Key, v.Value);
            if (list == "Dock/style") m.Set("appearance.style", s.Key);
        }

        /// <summary>How transparent, from 0 to 100, for a value of how opaque from 0 to the most it goes; and the other way round.</summary>
        public static double Turn(Field f, double v, bool back) { double k = f.Max / 100; return back ? (100 - v) * k : 100 - v / k; }

        public static Words NameOf(Module m, Field f) { Words[] w; return Names.TryGetValue(m.Id + "/" + f.Key, out w) ? w[0] : f.Name; }
        public static Words HintOf(Module m, Field f) { Words[] w; return Names.TryGetValue(m.Id + "/" + f.Key, out w) ? w[1] : f.Hint; }
    }
}
