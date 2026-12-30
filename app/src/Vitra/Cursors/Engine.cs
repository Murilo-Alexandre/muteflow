using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Win32;
using WColor = System.Windows.Media.Color;

namespace Vitra.Pointers
{
    /// <summary>
    /// Puts the chosen cursors in Windows, as any cursor scheme, and what was there before back.
    /// The cursors stay by themselves; only their effects need the app.
    /// </summary>
    public sealed class Engine : IDisposable
    {
        const string Scheme = @"Control Panel\Cursors", Access = @"Software\Microsoft\Accessibility", Kept = @"Software\Vitra\CursorsBefore";
        static readonly Role[] Roles = (Role[])Enum.GetValues(typeof(Role));
        static readonly Role[] Reacting = { Role.Arrow, Role.Hand };
        readonly Module module;
        readonly DispatcherTimer later = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
        readonly object gate = new object();
        Effects effects;
        int turn;
        public event Action Applied;
        public string Problem;
        public Effects Effects { get { return effects; } }

        public static string Folder { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Vitra\Cursors"); } }

        public Engine(Module m)
        {
            module = m;
            later.Tick += delegate { later.Stop(); Apply(); };
            m.Changed += Changed;
            SystemEvents.DisplaySettingsChanged += Screens;
        }

        /// <summary>What was still being made for the choice of before isn't wanted any more: it would come late, over the new one.</summary>
        void Changed() { Interlocked.Increment(ref turn); later.Dispatcher.BeginInvoke(new Action(() => { later.Stop(); later.Start(); })); }
        void Screens(object s, EventArgs e) { if (module.Enabled) Changed(); }

        public void Dispose()
        {
            module.Changed -= Changed; SystemEvents.DisplaySettingsChanged -= Screens; later.Stop();
            Interlocked.Increment(ref turn);
            if (effects != null) effects.Dispose(); effects = null;
        }

        // ------------------------------------------------------------------ what was chosen

        static double Number(Module m, string key, double or) { double n; return double.TryParse(m.Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out n) ? n : or; }
        static WColor? Tint(Module m, string key) { WColor c; string s = m.Get(key).Trim(); if (s.Length > 0 && s[0] != '#') s = "#" + s; return MuteFlow.StylePreset.TryHex(s, out c) ? c : (WColor?)null; }
        static bool On(Module m, string key) { return m.Get(key) == "1"; }
        public static Family FamilyOf(Module m) { return Collection.Find(m.Get("cursors.family")) ?? Collection.All[0]; }

        public static Look LookOf(Module m, Family f)
        {
            bool mine = f == FamilyOf(m);   // the chosen colors belong to the main collection
            return new Look { Family = f, Main = mine ? Tint(m, "cursors.main") : null, Edge = mine ? Tint(m, "cursors.edge") : null, Glow = mine ? Tint(m, "cursors.glow") : null,
                Shadows = On(m, "cursors.shadow"), Moves = On(m, "cursors.animated"), Speed = Math.Max(0.25, Number(m, "cursors.speed", 100) / 100) };
        }

        /// <summary>The collection a state comes from; null: the one that Windows had.</summary>
        public static Family Of(Module m, Role r)
        {
            string v = m.Get("roles." + r);
            var f = v == "windows" ? null : Collection.Find(v) ?? FamilyOf(m);
            return f != null && f.Has(r) ? f : null; // an imported collection may not have every state
        }

        static List<double> Scales()
        {
            var all = new List<double>();
            IntPtr was = W.SetThreadDpiAwarenessContext((IntPtr)(-4));
            W.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, l) => { uint x, y; if (W.GetDpiForMonitor(m, 0, out x, out y) == 0 && !all.Contains(x / 96.0)) all.Add(x / 96.0); return true; }, IntPtr.Zero);
            if (was != IntPtr.Zero) W.SetThreadDpiAwarenessContext(was);
            if (all.Count == 0) all.Add(1);
            return all;
        }

        // ------------------------------------------------------------------ applying

        public void Apply()
        {
            int mine = Interlocked.Increment(ref turn);
            if (!module.Enabled)
            {
                if (effects != null) { effects.Dispose(); effects = null; }
                lock (gate) Restore();
                if (Applied != null) Applied();
                return;
            }
            int size = (int)Math.Max(Smallest, Math.Min(128, Number(module, "cursors.size", 32)));
            var from = Roles.ToDictionary(r => r, r => { var f = Of(module, r); return f == null ? null : LookOf(module, f); });
            var fx = Settings(module, size);
            bool react = On(module, "clicks.react");
            var ui = later.Dispatcher;
            var t = new Thread(() =>
            {
                try
                {
                    Reaction re = null;
                    lock (gate)
                    {
                        if (mine != turn) return;
                        var scales = Scales();
                        var files = Make(from, size, scales);
                        if (mine != turn) return;
                        Keep();
                        Put(files, size);
                        if (react) re = Pictures(from, files, size, scales);
                        Clean(files);
                    }
                    ui.BeginInvoke(new Action(() =>
                    {
                        if (mine != turn) return;
                        Problem = null; fx.Reaction = re;
                        if (fx.Any && effects == null) effects = new Effects();
                        if (effects != null) { if (fx.Any) effects.Use(fx); else { effects.Dispose(); effects = null; } }
                        if (Applied != null) Applied();
                    }));
                }
                catch (Exception ex) { MuteFlow.Log.Error("Cursors", ex); ui.BeginInvoke(new Action(() => { Problem = ex.Message; if (Applied != null) Applied(); })); }
                finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); GC.Collect(); }
            }) { IsBackground = true, Name = "Cursors", Priority = ThreadPriority.BelowNormal };
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        public static EffectSettings Settings(Module m, int size)
        {
            var f = FamilyOf(m); var l = LookOf(m, f);
            Func<WColor, System.Drawing.Color> c = x => System.Drawing.Color.FromArgb(x.R, x.G, x.B);
            Func<string, string, string> pick = (key, own) => { string v = m.Get(key); return v == "auto" ? own : v; };
            var click = Tint(m, "clicks.color"); var trail = Tint(m, "trail.color");
            return new EffectSettings
            {
                Left = pick("clicks.left", f.Left), Right = pick("clicks.right", f.Right),
                Trail = !On(m, "trail.enabled") ? "none" : m.Get("trail.style") == "auto" ? f.Trail == "none" ? "ribbon" : f.Trail : m.Get("trail.style"),
                Main = c(l.Main ?? f.Main), Second = c(l.Edge ?? f.Edge), Glow = c(l.Glow ?? f.Glow),
                ClickColor = click.HasValue ? c(click.Value) : (System.Drawing.Color?)null, TrailColor = trail.HasValue ? c(trail.Value) : (System.Drawing.Color?)null,
                Intensity = Number(m, "clicks.intensity", 100) / 100, Duration = Math.Max(0.3, Number(m, "clicks.duration", 100) / 100),
                TrailLength = Math.Max(0.3, Number(m, "trail.length", 30) / 100), TrailIntensity = Math.Max(0.3, Number(m, "trail.intensity", 30) / 100), Size = size,
                PauseFullscreen = On(m, "comfort.fullscreen"), PauseBattery = On(m, "comfort.battery"),
                Except = m.List(m.Find("comfort.except")).Select(i => { string s = i[""].Trim().ToLowerInvariant(); return s.EndsWith(".exe") ? s : s + ".exe"; }).ToList(),
            };
        }

        /// <summary>Windows takes 32 at least: a smaller pointer is drawn small in a picture of 32.</summary>
        public const int Smallest = 14;
        static int Base(int size) { return Math.Max(32, size); }

        /// <summary>After an imported collection comes or goes: what can be chosen follows.</summary>
        public static void Again(Module m)
        {
            foreach (var f in m.Fields.Where(f => f.Key == "cursors.family" || f.Key.StartsWith("roles.")))
            {
                f.Choices.RemoveAll(c => c.Value != "family" && c.Value != "windows");
                f.Choices.AddRange(Collection.All.Select(x => new Choice { Value = x.Key, Name = x.Name }));
                if (!f.Choices.Any(c => c.Value == m.Get(f.Key))) m.Reset(f.Key);
            }
        }

        const string Version = "2"; // of the drawings: a new one makes every file again

        static Dictionary<Role, string> Make(Dictionary<Role, Look> from, int size, List<double> scales)
        {
            foreach (var l in from.Values) if (l != null) l.Small = size / (double)Base(size);
            size = Base(size);
            // Every scale that a monitor may have, so that nothing is made again when one changes.
            var still = new[] { 1, 1.25, 1.5, 1.75, 2, 2.5, 3 }.Concat(scales).Select(s => Math.Min(256, (int)Math.Round(size * s))).Distinct().OrderBy(s => s).ToArray();
            var moving = new[] { 1.0, 1.5, 2 }.Concat(scales).Select(s => Math.Min(256, (int)Math.Round(size * s))).Distinct().OrderBy(s => s).ToArray();
            var files = new Dictionary<Role, string>();
            foreach (var r in from)
            {
                if (r.Value == null) continue;
                var l = r.Value;
                string say = string.Join("|", Version, l.Family.Key, l.Main, l.Edge, l.Glow, l.Shadows, l.Moves, l.Speed.ToString(CultureInfo.InvariantCulture), l.Small.ToString(CultureInfo.InvariantCulture), l.Family.Stamp, string.Join(",", still), string.Join(",", moving));
                string hash; using (var md = SHA1.Create()) hash = BitConverter.ToString(md.ComputeHash(Encoding.UTF8.GetBytes(say))).Replace("-", "").Substring(0, 12);
                string dir = Path.Combine(Folder, l.Family.Key + "-" + hash); Directory.CreateDirectory(dir);
                bool ani = l.Moves && l.Family.Frames(r.Key) > 1; string path = Path.Combine(dir, r.Key + (ani ? ".ani" : ".cur"));
                if (!File.Exists(path)) Files.Write(dir, l, r.Key, still, moving);
                files[r.Key] = path;
            }
            return files;
        }

        const int Steps = 12;

        static Reaction Pictures(Dictionary<Role, Look> from, Dictionary<Role, string> files, int size, List<double> scales)
        {
            size = Base(size); var re = new Reaction(); var sizes = scales.Select(s => Math.Min(256, (int)Math.Round(size * s))).Distinct().OrderBy(s => s).ToList();
            foreach (var role in Reacting)
            {
                var r = role; if (!files.ContainsKey(r)) continue;
                var rest = sizes.ToDictionary(s => s, s => { var p = Files.Draw(from[r], r, s, 0); Files.Aim(from[r], r, p); return p; });
                Func<bool, string[]> set = right => Enumerable.Range(0, Steps).Select(i =>
                {
                    string path = Path.Combine(Path.GetDirectoryName(files[r]), r + (right ? "-right-" : "-left-") + string.Join("-", sizes) + "-" + i + ".cur");
                    if (!File.Exists(path)) File.WriteAllBytes(path, Files.Cur(sizes.Select(s => { var p = Files.Draw(from[r], r, s, 0, (i + 0.5) / Steps, right); p.HotX = rest[s].HotX; p.HotY = rest[s].HotY; return p; }).ToList()));
                    return path;
                }).ToArray();
                re.Sets.Add(new Reaction.Set { Role = r, Left = set(false), Right = set(true) });
            }
            return re;
        }

        static void Clean(Dictionary<Role, string> files)
        {
            // The collections in use, and the last few tried: going back to them is immediate.
            var used = files.Values.Select(Path.GetDirectoryName).ToList();
            foreach (var d in new DirectoryInfo(Folder).GetDirectories().Where(d => !used.Contains(d.FullName, StringComparer.OrdinalIgnoreCase)).OrderByDescending(d => d.LastWriteTime).Skip(6))
                try { d.Delete(true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }

        // ------------------------------------------------------------------ Windows

        /// <summary>Keeps the cursors that Windows had, once.</summary>
        static void Keep()
        {
            using (var k = Registry.CurrentUser.OpenSubKey(Kept)) if (k != null) return;
            using (var from = Registry.CurrentUser.OpenSubKey(Scheme))
            using (var to = Registry.CurrentUser.CreateSubKey(Kept))
            {
                foreach (var n in new[] { "" }.Concat(Roles.Select(r => r.ToString())).Concat(new[] { "Scheme Source", "CursorBaseSize" }))
                {
                    object v = from == null ? null : from.GetValue(n, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                    if (v != null) to.SetValue(n == "" ? "(name)" : n, v, from.GetValueKind(n));
                }
                using (var a = Registry.CurrentUser.OpenSubKey(Access)) { object v = a == null ? null : a.GetValue("CursorSize"); if (v != null) to.SetValue("(size)", v, RegistryValueKind.DWord); }
            }
        }

        static object Before(string name)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(Kept)) return k == null ? null : k.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        }

        static void Put(Dictionary<Role, string> files, int size)
        {
            using (var k = Registry.CurrentUser.CreateSubKey(Scheme))
            {
                foreach (var r in Roles)
                {
                    string f; object v = files.TryGetValue(r, out f) ? f : Before(r.ToString()) ?? "";
                    k.SetValue(r.ToString(), v, RegistryValueKind.ExpandString);
                }
                k.SetValue("", "Vitra"); k.SetValue("Scheme Source", 1, RegistryValueKind.DWord); k.SetValue("CursorBaseSize", Base(size), RegistryValueKind.DWord);
            }
            Reload(Base(size));
        }

        static void Reload(int size)
        {
            W.SystemParametersInfo(0x2029, 0, (IntPtr)size, 1);   // what Windows' own settings use for the size
            if (!W.SystemParametersInfo(0x57, 0, IntPtr.Zero, 2)) throw new System.ComponentModel.Win32Exception();
        }

        /// <summary>Puts back what was there, unless something else was chosen since.</summary>
        public static bool Restore()
        {
            using (var b = Registry.CurrentUser.OpenSubKey(Kept))
            {
                if (b == null) return false;
                using (var k = Registry.CurrentUser.CreateSubKey(Scheme))
                {
                    bool ours = Roles.Any(r => ((k.GetValue(r.ToString()) as string) ?? "").StartsWith(Folder, StringComparison.OrdinalIgnoreCase)) || k.GetValue("") as string == "Vitra";
                    if (ours)
                    {
                        foreach (var n in new[] { "" }.Concat(Roles.Select(r => r.ToString())).Concat(new[] { "Scheme Source", "CursorBaseSize" }))
                        {
                            string name = n == "" ? "(name)" : n; object v = b.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                            if (v == null) k.DeleteValue(n, false); else k.SetValue(n, v, b.GetValueKind(name));
                        }
                        Reload(Convert.ToInt32(b.GetValue("CursorBaseSize", 32)));
                        // Windows' settings keep their own copy of the size.
                        object s = b.GetValue("(size)"); if (s != null) using (var a = Registry.CurrentUser.CreateSubKey(Access)) a.SetValue("CursorSize", s, RegistryValueKind.DWord);
                    }
                }
            }
            Registry.CurrentUser.DeleteSubKeyTree(Kept, false);
            return true;
        }

        /// <summary>Another mod that draws the cursors would cover these.</summary>
        public static string Rival()
        {
            using (var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                foreach (var id in new[] { "mouse-cursor-themes", "local@mouse-cursor-themes" })
                    using (var k = root.OpenSubKey(@"SOFTWARE\Windhawk\Engine\Mods\" + id))
                        if (k != null && Convert.ToInt32(k.GetValue("Disabled", 0)) == 0) return id;
            return null;
        }

        // ------------------------------------------------------------------ the module

        static Field F(string key, FieldKind kind, string or, string en, string pt, string hen = null, string hpt = null)
        {
            return new Field { Key = key, Kind = kind, Default = or, Name = new Words(en, pt), Hint = new Words(hen, hpt) };
        }
        static Field N(string key, string or, double min, double max, double step, string en, string pt, string hen = null, string hpt = null) { var f = F(key, FieldKind.Number, or, en, pt, hen, hpt); f.Min = min; f.Max = max; f.Step = step; return f; }
        static Field Pick(Field f, IEnumerable<Choice> all) { f.Choices.AddRange(all); return f; }
        static Choice C(string v, string en, string pt) { return new Choice { Value = v, Name = new Words(en, pt) }; }
        static Field Group(string key, string en, string pt, params Field[] all) { var g = new Field { Key = key, Name = new Words(en, pt) }; g.Children.AddRange(all); return g; }

        public static readonly Dictionary<Role, Words> RoleNames = new Dictionary<Role, Words>
        {
            { Role.Arrow, new Words("Normal", "Normal") }, { Role.Hand, new Words("Link", "Link") }, { Role.IBeam, new Words("Text", "Texto") }, { Role.Wait, new Words("Busy", "Ocupado") }, { Role.AppStarting, new Words("Working in background", "Em segundo plano") },
            { Role.SizeNS, new Words("Vertical resize", "Redimensionar na vertical") }, { Role.SizeWE, new Words("Horizontal resize", "Redimensionar na horizontal") }, { Role.SizeNWSE, new Words("Diagonal resize ↘", "Redimensionar na diagonal ↘") }, { Role.SizeNESW, new Words("Diagonal resize ↙", "Redimensionar na diagonal ↙") },
            { Role.SizeAll, new Words("Move", "Mover") }, { Role.Crosshair, new Words("Precision", "Precisão") }, { Role.Help, new Words("Help", "Ajuda") }, { Role.No, new Words("Unavailable", "Indisponível") }, { Role.NWPen, new Words("Handwriting", "Escrita à mão") },
            { Role.UpArrow, new Words("Alternate", "Alternativo") }, { Role.Pin, new Words("Location", "Localização") }, { Role.Person, new Words("Person", "Pessoa") },
        };

        static readonly Dictionary<string, Words> EffectNames = new Dictionary<string, Words>
        {
            { "pow", new Words("Comic punch", "Impacto de quadrinhos") }, { "slash", new Words("Slash", "Corte") }, { "web", new Words("Web", "Teia") },
            { "ripple", new Words("Ripple", "Onda") }, { "ring", new Words("Double ring", "Anel duplo") }, { "wave", new Words("Glass waves", "Ondas de vidro") }, { "shock", new Words("Shock wave", "Onda de choque") }, { "burst", new Words("Burst of light", "Explosão de luz") }, { "sparks", new Words("Sparks", "Faíscas") },
            { "blast", new Words("Energy blast", "Disparo de energia") }, { "shot", new Words("Shot with recoil", "Tiro com recuo") }, { "zoom", new Words("Zoom", "Zoom de mira") }, { "splash", new Words("Splash", "Respingo") }, { "ink", new Words("Ink", "Tinta") }, { "bubbles", new Words("Bubbles", "Bolhas") }, { "fire", new Words("Fire", "Fogo") },
            { "shards", new Words("Shards", "Estilhaços") }, { "snow", new Words("Snow", "Neve") }, { "stars", new Words("Stars", "Estrelas") }, { "hearts", new Words("Hearts", "Corações") }, { "paws", new Words("Paws", "Patinhas") }, { "confetti", new Words("Confetti", "Confete") }, { "bits", new Words("Bits", "Bits") }, { "pixels", new Words("Pixels", "Pixels") },
            { "coin", new Words("Coin", "Moeda") }, { "petals", new Words("Petals", "Pétalas") }, { "glitch", new Words("Glitch", "Falha digital") }, { "boo", new Words("Fright", "Susto") }, { "ribbon", new Words("Ribbon of light", "Fita de luz") }, { "dots", new Words("Dots", "Pontos") }, { "stardust", new Words("Stardust", "Poeira de estrelas") }, { "mist", new Words("Mist", "Névoa") },
        };

        public static Module Describe()
        {
            var m = new Module { Id = "Cursors", BuiltIn = true, Name = new Words("Cursors", "Cursores"), Hint = new Words("Complete collections of cursors, with clicks and trails of their own", "Coleções completas de cursores, com cliques e rastros próprios") };
            var families = Collection.All.Select(f => new Choice { Value = f.Key, Name = f.Name }).ToList();
            m.Groups.Add(Group("cursors", "Collection", "Coleção",
                Pick(F("cursors.family", FieldKind.Choice, "liquid", "Collection", "Coleção", "Used for every state that has no choice of its own", "Usada em todo estado que não tenha uma escolha própria"), families),
                N("cursors.size", "32", Smallest, 128, 1, "Size", "Tamanho", "In pixels at 100%. It grows with each monitor's scale", "Em pixels a 100%. Acompanha a escala de cada monitor"),
                F("cursors.main", FieldKind.Color, "", "Main color", "Cor principal", "Empty: the collection's own", "Vazio: a da própria coleção"),
                F("cursors.edge", FieldKind.Color, "", "Outline color", "Cor do contorno", "Empty: the collection's own", "Vazio: a da própria coleção"),
                F("cursors.glow", FieldKind.Color, "", "Light color", "Cor da luz", "Energy, reflections and details. Empty: the collection's own", "Energia, reflexos e detalhes. Vazio: a da própria coleção"),
                F("cursors.shadow", FieldKind.Toggle, "1", "Shadow", "Sombra"),
                F("cursors.animated", FieldKind.Toggle, "1", "Animated cursors", "Cursores animados", "Waiting, and the collections that live by themselves", "Espera e as coleções que têm vida própria"),
                N("cursors.speed", "100", 25, 300, 5, "Animation speed (%)", "Velocidade das animações (%)")));
            var own = new[] { C("family", "The collection's", "Da coleção"), C("windows", "Windows' own", "Original do Windows") }.Concat(families).ToList();
            m.Groups.Add(Group("roles", "Each state", "Cada estado", RoleNames.Select(r => Pick(new Field { Key = "roles." + r.Key, Kind = FieldKind.Choice, Default = "family", Name = r.Value }, own)).ToArray()));
            var none = C("none", "None", "Nenhum"); var auto = C("auto", "The collection's", "Da coleção");
            Func<string[], IEnumerable<Choice>> list = e => new[] { auto, none }.Concat(e.Select(x => new Choice { Value = x, Name = EffectNames[x] }));
            m.Groups.Add(Group("clicks", "Clicks", "Cliques",
                F("clicks.react", FieldKind.Toggle, "1", "The cursor reacts", "O cursor reage", "Glass wobbles, the gauntlet fires, the ghost gets a fright…", "O vidro balança, a manopla dispara, o fantasma se assusta…"),
                Pick(F("clicks.left", FieldKind.Choice, "auto", "Left button", "Botão esquerdo"), list(Effects.Clicks)), Pick(F("clicks.right", FieldKind.Choice, "auto", "Right button", "Botão direito"), list(Effects.Clicks)),
                N("clicks.intensity", "100", 20, 200, 5, "Intensity (%)", "Intensidade (%)"), N("clicks.duration", "100", 40, 250, 5, "Duration (%)", "Duração (%)"),
                F("clicks.color", FieldKind.Color, "", "Color", "Cor", "Empty: the collection's own", "Vazio: a da própria coleção")));
            m.Groups.Add(Group("trail", "Trail", "Rastro",
                F("trail.enabled", FieldKind.Toggle, "1", "Trail behind the cursor", "Rastro atrás do cursor"), Pick(F("trail.style", FieldKind.Choice, "auto", "Style", "Estilo"), new[] { auto }.Concat(Effects.Trails.Select(x => new Choice { Value = x, Name = EffectNames[x] }))),
                N("trail.length", "30", 30, 250, 5, "Length (%)", "Comprimento (%)"), N("trail.intensity", "30", 30, 200, 5, "Intensity (%)", "Intensidade (%)"), F("trail.color", FieldKind.Color, "", "Color", "Cor", "Empty: the collection's own", "Vazio: a da própria coleção")));
            m.Groups.Add(Group("comfort", "When to pause", "Quando pausar",
                F("comfort.fullscreen", FieldKind.Toggle, "1", "Pause in full screen", "Pausar em tela cheia", "Games, videos and presentations: no reaction, effect or trail", "Jogos, vídeos e apresentações: sem reação, efeito nem rastro"),
                F("comfort.battery", FieldKind.Toggle, "0", "Pause on battery", "Pausar na bateria"),
                F("comfort.except", FieldKind.List, "", "Apps without effects", "Aplicativos sem efeitos", "The name of its file, such as photoshop.exe", "O nome do arquivo, como photoshop.exe")));
            return m;
        }
    }
}
