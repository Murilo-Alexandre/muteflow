using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Vitra
{
    /// <summary>A text in the languages of the app.</summary>
    public struct Words
    {
        public string En, Pt;
        public Words(string en, string pt) { En = en; Pt = pt; }
        public override string ToString() { return Lang.T(En, Pt) ?? ""; }
        public bool Has(string text)
        {
            return (En != null && En.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0) ||
                   (Pt != null && Pt.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0) ||
                   ToString().IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }
    }

    public enum FieldKind { Toggle, Number, Choice, Color, Text, List }

    public sealed class Choice { public string Value; public Words Name; }

    /// <summary>One option of a module, as its settings block describes it.</summary>
    public sealed class Field
    {
        public string Key, Default = "";
        public Words Name, Hint;
        public FieldKind Kind = FieldKind.Text;
        public double Min, Max = 100, Step = 1;
        public readonly List<Choice> Choices = new List<Choice>();
        public readonly List<Field> Children = new List<Field>(); // of a group, or of each item of a list
    }

    /// <summary>
    /// Reads the part of YAML that Windhawk's settings blocks use, so that the app always shows
    /// exactly the options that each module has.
    /// </summary>
    public sealed class SchemaReader
    {
        readonly List<string> lines = new List<string>();
        int at;

        public static List<Field> Read(string path, string module)
        {
            var r = new SchemaReader();
            foreach (var l in File.ReadAllLines(path, Encoding.UTF8))
                if (l.Trim().Length > 0) r.lines.Add(l.TrimEnd());
            var root = new Field();
            r.Items(0, root);
            foreach (var g in root.Children)
            {
                if (g.Children.Count == 0 || g.Kind == FieldKind.List) { Finish(g, module, g.Key); continue; }
                foreach (var f in g.Children) Finish(f, module, module == "Island" ? f.Key : g.Key + "." + f.Key);
            }
            return root.Children;
        }

        static int Indent(string l) { int n = 0; while (n < l.Length && l[n] == ' ') n++; return n; }

        static string Value(string v)
        {
            v = v.Trim();
            if (v.Length > 1 && v[0] == '"' && v[v.Length - 1] == '"') return v.Substring(1, v.Length - 2).Replace("\\\"", "\"");
            if (v.Length > 1 && v[0] == '\'' && v[v.Length - 1] == '\'') return v.Substring(1, v.Length - 2).Replace("''", "'");
            return v;
        }

        static bool Pair(string s, out string key, out string value)
        {
            int i = s.IndexOf(':');
            // "$name:pt-BR: text"
            while (i >= 0 && i + 1 < s.Length && s[i + 1] != ' ') i = s.IndexOf(':', i + 1);
            key = i < 0 ? s : s.Substring(0, i);
            value = i < 0 ? "" : Value(s.Substring(i + 1));
            return i >= 0;
        }

        /// <summary>The "- " entries at this indentation, into the parent.</summary>
        void Items(int indent, Field parent)
        {
            while (at < lines.Count && Indent(lines[at]) == indent && lines[at].Substring(indent).StartsWith("- "))
            {
                string rest = lines[at].Substring(indent + 2);
                if (rest.StartsWith("- "))
                {
                    // An item of a list, with fields of its own.
                    parent.Kind = FieldKind.List;
                    lines[at] = new string(' ', indent + 2) + rest;
                    if (parent.Children.Count == 0) Items(indent + 2, parent); else { var skip = new Field(); Items(indent + 2, skip); }
                    continue;
                }
                string key, value;
                Pair(rest, out key, out value);
                var f = new Field { Key = key };
                if (value.StartsWith("[")) { f.Kind = FieldKind.List; value = ""; }
                f.Default = value;
                at++;
                Attributes(indent + 2, f);
                parent.Children.Add(f);
            }
        }

        void Attributes(int indent, Field f)
        {
            while (at < lines.Count && Indent(lines[at]) == indent)
            {
                string l = lines[at].Substring(indent), key, value;
                if (l.StartsWith("- ")) { Items(indent, f); continue; }
                Pair(l, out key, out value);
                at++;
                switch (key)
                {
                    case "$name": f.Name.En = value; break;
                    case "$name:pt-BR": f.Name.Pt = value; break;
                    case "$description": f.Hint.En = value; break;
                    case "$description:pt-BR": f.Hint.Pt = value; break;
                    case "$range":
                        var r = value.Split(' ').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        f.Min = r[0]; f.Max = r[1]; f.Step = r[2]; f.Kind = FieldKind.Number;
                        break;
                    case "$options": Options(indent, f, false); break;
                    case "$options:pt-BR": Options(indent, f, true); break;
                }
            }
        }

        void Options(int indent, Field f, bool pt)
        {
            f.Kind = FieldKind.Choice;
            while (at < lines.Count && Indent(lines[at]) == indent && lines[at].Substring(indent).StartsWith("- "))
            {
                string key, value;
                Pair(lines[at++].Substring(indent + 2), out key, out value);
                key = Value(key);
                var c = f.Choices.FirstOrDefault(x => x.Value == key);
                if (c == null) f.Choices.Add(c = new Choice { Value = key });
                if (pt) c.Name.Pt = value; else c.Name.En = value;
            }
        }

        // Ranges that the settings blocks don't state in words.
        static readonly Dictionary<string, double[]> Ranges = new Dictionary<string, double[]>
        {
            { "Capture/tools.width", new double[] { 1, 40, 1 } }, { "Capture/tools.opacity", new double[] { 10, 100, 1 } }, { "Capture/tools.text", new double[] { 12, 160, 1 } }, { "Capture/tools.seconds", new double[] { 1, 60, 1 } },
            { "Capture/panel.size", new double[] { 70, 160, 1 } },
            { "Capture/look.opacity", new double[] { 10, 100, 1 } }, { "Capture/look.round", new double[] { 10, 100, 1 } },
            { "Capture/motion.speed", new double[] { 50, 200, 1 } },
            { "Capture/focus.dim", new double[] { 10, 95, 1 } },
            { "Capture/zoom.scale", new double[] { 125, 500, 1 } }, { "Capture/zoom.time", new double[] { 0, 900, 1 } },
            { "Capture/laser.size", new double[] { 6, 60, 1 } }, { "Capture/laser.glow", new double[] { 0, 100, 1 } }, { "Capture/laser.trail", new double[] { 0, 100, 1 } },
            { "Capture/clicks.size", new double[] { 20, 140, 1 } },
            { "Capture/keys.size", new double[] { 60, 220, 1 } }, { "Capture/keys.seconds", new double[] { 1, 8, 1 } },
            { "Capture/privacy.strength", new double[] { 20, 100, 1 } },
            { "Dock/appearance.opacity", new double[] { 0, 100, 1 } }, { "Dock/appearance.saturation", new double[] { 0, 250, 5 } },
            { "Dock/appearance.cornerRadius", new double[] { 0, 60, 1 } }, { "Dock/appearance.height", new double[] { 24, 120, 1 } },
            { "Dock/appearance.padding", new double[] { 0, 40, 1 } }, { "Dock/appearance.edgeDistance", new double[] { 0, 40, 1 } },
            { "Dock/appearance.minWidth", new double[] { 0, 4000, 20 } }, { "Dock/appearance.blur", new double[] { 0, 60, 1 } }, { "Dock/icons.spacing", new double[] { 0, 60, 1 } },
            { "Dock/icons.tileOpacity", new double[] { 0, 100, 1 } }, { "Dock/icons.tileCorners", new double[] { 0, 100, 1 } },
            { "Start/look.opacity", new double[] { 0, 100, 1 } }, { "Center/look.opacity", new double[] { 0, 100, 1 } },
            { "Dock/line.length", new double[] { 0, 100, 1 } }, { "Dock/line.thickness", new double[] { 2, 20, 1 } },
            { "Dock/animation.radius", new double[] { 40, 400, 5 } }, { "Dock/animation.spread", new double[] { 0, 200, 5 } },
            { "Animations/close.duration", new double[] { 50, 3000, 10 } }, { "Animations/close.blockSize", new double[] { 1, 40, 1 } },
            { "Animations/maximize.duration", new double[] { 80, 1000, 10 } }, { "Animations/switch.duration", new double[] { 50, 1000, 10 } },
            { "Animations/motion.intensity", new double[] { 0, 200, 5 } }, { "Animations/taskbar.revealDuration", new double[] { 0, 2000, 10 } },
        };
        static readonly Regex FromTo = new Regex(@"[Ff]rom (-?\d+) to (\d+)");

        static void Finish(Field f, string module, string key)
        {
            f.Key = key;
            if (f.Kind == FieldKind.List) { foreach (var c in f.Children) Finish(c, module, c.Key); return; }
            if (f.Kind != FieldKind.Text) return;
            double n;
            if (f.Default == "true" || f.Default == "false") { f.Kind = FieldKind.Toggle; f.Default = f.Default == "true" ? "1" : "0"; return; }
            if (f.Default.StartsWith("#") || key.IndexOf("color", StringComparison.OrdinalIgnoreCase) >= 0) { f.Kind = FieldKind.Color; return; }
            if (!double.TryParse(f.Default, out n)) return;
            f.Kind = FieldKind.Number;
            double[] r;
            var m = FromTo.Match(f.Hint.En ?? "");
            if (Ranges.TryGetValue(module + "/" + key, out r)) { }
            else if (m.Success) r = new[] { double.Parse(m.Groups[1].Value), double.Parse(m.Groups[2].Value), 1 };
            else if (key.EndsWith("Delay")) r = new double[] { 0, 2000, 10 };
            else if (key.EndsWith("Duration")) r = new double[] { 0, 1000, 10 };
            else if (key.EndsWith("duration")) r = new double[] { 100, 2000, 10 };
            else r = new double[] { n < 0 ? -1 : 0, 100, 1 };
            f.Min = r[0]; f.Max = r[1]; f.Step = r[2];
        }
    }
}
