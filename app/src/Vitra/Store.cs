using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;

namespace Vitra
{
    /// <summary>One of the Windhawk mods of the suite, and what it is set to.</summary>
    public sealed class Module
    {
        public string Id, ModId;
        public bool BuiltIn;            // done by the app itself
        public event Action Changed;
        public Words Name, Hint;
        public List<Field> Groups = new List<Field>();
        Dictionary<string, Field> byKey;

        public string UserPath { get { return @"Software\Vitra\" + Id; } }

        public IEnumerable<Field> Fields
        {
            get { return Groups.SelectMany(g => g.Children.Count > 0 && g.Kind != FieldKind.List ? g.Children : new List<Field> { g }); }
        }

        public Field Find(string key)
        {
            if (byKey == null) { byKey = new Dictionary<string, Field>(); foreach (var f in Fields) byKey[f.Key] = f; }
            Field r;
            if (byKey.TryGetValue(key, out r)) return r;
            // "rules[2].app" and "exceptions[0]"
            int i = key.IndexOf('[');
            return i > 0 && byKey.TryGetValue(key.Substring(0, i), out r) && r.Kind == FieldKind.List ? r : null;
        }

        // While something reads many options at once (a page, the check for changes
        // made elsewhere), each key is read a single time, whole.
        [ThreadStatic] static Dictionary<string, Dictionary<string, object>> read;
        [ThreadStatic] static int reading;
        sealed class Once : IDisposable { public void Dispose() { if (--reading == 0) read = null; } }
        public static IDisposable Reading() { if (reading++ == 0) read = new Dictionary<string, Dictionary<string, object>>(); return new Once(); }

        static Dictionary<string, object> Values(string path, bool machine)
        {
            Dictionary<string, object> all; string at = (machine ? "M" : "U") + path;
            if (read != null && read.TryGetValue(at, out all)) return all;
            using (var k = machine ? Machine(path) : Registry.CurrentUser.OpenSubKey(path))
            {
                all = k == null ? null : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                if (k != null) foreach (var n in k.GetValueNames()) all[n] = k.GetValue(n);
            }
            if (read != null) read[at] = all;
            return all;
        }

        static object Value(string path, bool machine, string name)
        {
            if (reading == 0) using (var k = machine ? Machine(path) : Registry.CurrentUser.OpenSubKey(path)) return k == null ? null : k.GetValue(name);
            object o; var all = Values(path, machine);
            return all != null && all.TryGetValue(name, out o) ? o : null;
        }

        static bool Exists(string path)
        {
            if (reading > 0) return Values(path, true) != null;
            using (var k = Machine(path)) return k != null;
        }

        static RegistryKey Machine(string path)
        {
            using (var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)) return root.OpenSubKey(path);
        }

        /// <summary>The mod as Windhawk knows it: from the catalogue, or built here ("local@").</summary>
        string Installed()
        {
            foreach (var id in new[] { "local@" + ModId, ModId })
                if (Exists(@"SOFTWARE\Windhawk\Engine\Mods\" + id)) return id;
            return null;
        }

        public bool IsInstalled { get { return BuiltIn || Installed() != null; } }

        public bool IsOffInWindhawk
        {
            get
            {
                if (BuiltIn) return false;
                string id = Installed();
                if (id == null) return true;
                return Convert.ToInt32(Value(@"SOFTWARE\Windhawk\Engine\Mods\" + id, true, "Disabled") ?? 0) != 0;
            }
        }

        public bool Enabled
        {
            get { return User("enabled") != "0"; }
            set { if (value) Delete("enabled"); else Write("enabled", "0"); }
        }

        public string User(string key)
        {
            return Value(UserPath, false, key) as string;
        }

        /// <summary>The island keeps its own colors as numbers; here they are always "#RRGGBB".</summary>
        bool Numbered(string key) { return Id == "Island" && key.StartsWith("islandColor"); }
        static string Colored(string v) { int n; return v.StartsWith("#") || !int.TryParse(v, out n) ? v : "#" + (n & 0xFFFFFF).ToString("X6"); }

        public string Get(string key)
        {
            string v = User(key);
            if (v != null) return Numbered(key) ? Colored(v) : v;
            string id = BuiltIn ? null : Installed();
            if (id != null)
            {
                string path = Id == "Island" && !key.StartsWith("glass.")
                    ? @"SOFTWARE\Windhawk\Engine\ModsWritable\" + id + @"\LocalStorage" : @"SOFTWARE\Windhawk\Engine\Mods\" + id + @"\Settings";
                string name = Id == "Island" && key.StartsWith("glass.") ? "vitraGlass." + key.Substring(6) : key;
                object o = Value(path, true, name);
                if (o != null) return Numbered(key) ? Colored(o.ToString()) : o.ToString();
            }
            var f = Find(key);
            return f == null || f.Kind == FieldKind.List ? "" : f.Default;
        }

        public bool IsChanged(string key)
        {
            var f = Find(key);
            if (f != null && f.Kind == FieldKind.List) return List(f).Count > 0;
            return f != null && Get(key) != f.Default;
        }

        void Write(string key, string value) { using (var k = Mine()) k.SetValue(key, value, RegistryValueKind.String); Again(); Say(); }
        void Delete(string key) { using (var k = Mine()) k.DeleteValue(key, false); Again(); Say(); }

        /// <summary>The Start menu and the notifications run in a container, that only reads what says so: its options may be read by it, and only read.</summary>
        RegistryKey Mine()
        {
            var k = Registry.CurrentUser.CreateSubKey(UserPath);
            if (Id != "Start" && Id != "Center" || open) return k;
            try
            {
                var apps = new SecurityIdentifier("S-1-15-2-1"); var rules = k.GetAccessControl();
                if (!rules.GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<RegistryAccessRule>().Any(r => r.IdentityReference.Equals(apps)))
                    { rules.AddAccessRule(new RegistryAccessRule(apps, RegistryRights.ReadKey, AccessControlType.Allow)); k.SetAccessControl(rules); }
                open = true;
            }
            catch (Exception ex) { MuteFlow.Log.Error("Start's key", ex); }
            return k;
        }
        bool open;
        static void Again() { if (read != null) read.Clear(); }
        void Say() { var c = Changed; if (c != null) c(); }

        public void Set(string key, string value)
        {
            int n; if (Numbered(key)) { string hex = value.TrimStart('#'); if (hex.Length != 6 || !int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out n)) hex = Find(key).Default.TrimStart('#'); value = Convert.ToInt32(hex, 16).ToString(); }
            Write(key, value);
        }

        /// <summary>The value that an option had before it was born with another one, for who never touched it.</summary>
        /// <param name="installed">The module's own default, that the installer writes for all: it isn't somebody's choice.</param>
        public void Hold(string key, string value, string installed = null)
        {
            if (User(key) != null) return;
            string id = BuiltIn ? null : Installed();
            object own = id == null || key == "enabled" ? null : Value(@"SOFTWARE\Windhawk\Engine\" + (Id == "Island" ? "ModsWritable\\" + id + @"\LocalStorage" : "Mods\\" + id + @"\Settings"), true, key);
            if (own != null && (installed == null || own.ToString() != installed)) return;
            Write(key, value);
        }

        public void Reset(string key)
        {
            var f = Find(key);
            if (f == null) return;
            if (f.Kind == FieldKind.List) SetList(f, new List<Dictionary<string, string>>());
            else Set(key, f.Default);
        }

        public void ResetAll()
        {
            foreach (var f in Fields) if (IsChanged(f.Key)) Reset(f.Key);
            Enabled = true;
        }

        static string ItemKey(Field f, int i, Field part) { return f.Key + "[" + i + "]" + (part == null ? "" : "." + part.Key); }

        public List<Dictionary<string, string>> List(Field f)
        {
            var all = new List<Dictionary<string, string>>();
            for (int i = 0; i < 100; i++)
            {
                var item = new Dictionary<string, string>();
                if (f.Children.Count == 0) item[""] = Get(ItemKey(f, i, null));
                else foreach (var c in f.Children) { string v = Get(ItemKey(f, i, c)); item[c.Key] = v; }
                if (string.IsNullOrEmpty(item.First().Value)) break;
                all.Add(item);
            }
            return all;
        }

        public void SetList(Field f, List<Dictionary<string, string>> items)
        {
            int before = List(f).Count;
            // One more, empty: the end, also over the ones set in Windhawk.
            for (int i = 0; i <= Math.Max(before, items.Count); i++)
            {
                if (f.Children.Count == 0) Write(ItemKey(f, i, null), i < items.Count ? items[i][""] : "");
                else foreach (var c in f.Children) Write(ItemKey(f, i, c), i < items.Count && items[i].ContainsKey(c.Key) ? items[i][c.Key] : "");
            }
        }

        /// <summary>What was changed here, to tell a change made elsewhere.</summary>
        public string Snapshot()
        {
            var sb = new StringBuilder();
            using (Reading())
            foreach (var f in Fields)
                if (f.Kind == FieldKind.List) foreach (var i in List(f)) sb.Append(string.Join("|", i.Values)).Append(';');
                else sb.Append(Get(f.Key)).Append(';');
            return sb.Append(Enabled).Append(IsInstalled).Append(IsOffInWindhawk).ToString();
        }
    }

    /// <summary>A saved combination: a small text file with a section for each module.</summary>
    public sealed class Profile
    {
        public string Path;
        public bool Ready; // comes with the app
        public Words Name, Hint;
        public readonly Dictionary<string, Dictionary<string, string>> Values = new Dictionary<string, Dictionary<string, string>>();

        public static Profile Read(string path)
        {
            var p = new Profile { Path = path };
            Dictionary<string, string> cur = null; int age = 1;
            foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                string l = raw.Trim();
                if (l.Length == 0 || l[0] == ';') continue;
                if (l[0] == '[') { cur = p.Values[l.Trim('[', ']')] = new Dictionary<string, string>(); continue; }
                int i = l.IndexOf('=');
                if (i <= 0) continue;
                string k = l.Substring(0, i).Trim(), v = l.Substring(i + 1).Trim();
                if (cur != null) { cur[k] = v; continue; }
                if (k == "defaults") int.TryParse(v, out age); else if (k == "name") p.Name.En = v; else if (k == "name:pt-BR") p.Name.Pt = v;
                else if (k == "description") p.Hint.En = v; else if (k == "description:pt-BR") p.Hint.Pt = v;
            }
            // Written when these were born otherwise: what it leaves out is what they were then.
            if (age < 3) foreach (var o in Store.Factory) { Dictionary<string, string> v; if (p.Values.TryGetValue(o[0], out v) && !v.ContainsKey(o[1])) v[o[1]] = o[2]; }
            if (age < 2) foreach (var o in Store.Before) { Dictionary<string, string> v; if (o[1] != "enabled" && p.Values.TryGetValue(o[0], out v) && !v.ContainsKey(o[1])) v[o[1]] = o[2]; }
            if (p.Name.En == null) p.Name.En = System.IO.Path.GetFileNameWithoutExtension(path);
            return p;
        }

        public void Write(string path)
        {
            var sb = new StringBuilder("; Vitra\r\n"); sb.AppendLine("defaults=3");
            sb.AppendLine("name=" + Name.En);
            if (Name.Pt != null) sb.AppendLine("name:pt-BR=" + Name.Pt);
            foreach (var m in Values)
            {
                sb.AppendLine().AppendLine("[" + m.Key + "]");
                foreach (var v in m.Value) sb.AppendLine(v.Key + "=" + v.Value.Replace("\r", " ").Replace("\n", " "));
            }
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }
    }

    public static class Store
    {
        public static readonly List<Module> Modules = new List<Module>();
        public static string Home { get { return Environment.GetEnvironmentVariable("VITRA_HOME") ?? AppDomain.CurrentDomain.BaseDirectory; } }
        public static string Folder { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Vitra\Profiles"); } }
        static string UndoPath { get { return Path.Combine(Folder, "undo.last"); } }

        public static void Load()
        {
            if (Modules.Count > 0) return;
            Modules.Add(new Module { Id = "Dock", ModId = "vitra-dock", Name = new Words("Taskbar", "Barra de tarefas"),
                Hint = new Words("Its shape, material, icons and animation: a floating dock, a whole bar, liquid glass…", "O formato, o material, os ícones e a animação dela: dock flutuante, barra inteira, vidro líquido…") });
            Modules.Add(new Module { Id = "Island", ModId = "vitra-island", Name = new Words("Dynamic island", "Ilha dinâmica"),
                Hint = new Words("Clock, control center, brightness, volume, media and notifications at the top of the screen", "Relógio, central de controle, brilho, volume, mídia e notificações no topo da tela") });
            Modules.Add(new Module { Id = "Start", ModId = "vitra-start", Name = new Words("Start menu", "Menu Iniciar"),
                Hint = new Words("Ready themes, and the color, glass, corners and border as you like", "Temas prontos, e a cor, o vidro, os cantos e a borda do seu jeito") });
            Modules.Add(new Module { Id = "Center", ModId = "vitra-center", Name = new Words("Notification center", "Central de notificações"),
                Hint = new Words("The notifications, the calendar and the quick settings, with ready themes or as you like", "As notificações, o calendário e os ajustes rápidos, com temas prontos ou do seu jeito") });
            Modules.Add(new Module { Id = "Animations", ModId = "vitra-animations", Name = new Words("Window animations", "Animações das janelas"),
                Hint = new Words("Opening, closing, minimizing, restoring and maximizing", "Abrir, fechar, minimizar, restaurar e maximizar") });
            Modules.Add(new Module { Id = "Glass", ModId = "vitra-glass", Name = new Words("Window material", "Material das janelas"),
                Hint = new Words("Blur, acrylic, Mica and transparency for each app", "Desfoque, acrílico, Mica e transparência por aplicativo") });
            Modules.Add(new Module { Id = "Capture", ModId = "vitra-capture", Name = new Words("Screen capture", "Captura de tela"),
                Hint = new Words("Windows' own Snipping Tool, with printing, image search and drawing while it records", "A própria Ferramenta de Captura do Windows, com impressão, pesquisa por imagem e anotações durante a gravação") });
            Modules.Add(Pointers.Engine.Describe());
            foreach (var m in Modules)
            {
                if (m.BuiltIn) { Born(m); continue; }
                string p = Path.Combine(Home, @"schema\" + m.Id + ".yml");
                try { if (File.Exists(p)) m.Groups = SchemaReader.Read(p, m.Id); } catch (Exception ex) { MuteFlow.Log.Error("Schema " + m.Id, ex); }
                Born(m);
            }
        }

        static void Born(Module m) { foreach (var x in Factory) if (x[0] == m.Id) { var f = m.Find(x[1]); if (f != null) f.Default = x[3]; } }

        /// <summary>
        /// How Vitra is born: the look it was made for. What is written here wins over the modules' own defaults, that are
        /// what an option is without the app: module, option, the module's default and Vitra's.
        /// </summary>
        public static readonly string[][] Factory =
        {
            new[] { "Dock", "behavior.hiding", "windows", "auto" }, new[] { "Dock", "monitors.show", "windows", "all" }, new[] { "Dock", "behavior.alignment", "windows", "center" },
            new[] { "Dock", "line.length", "10", "30" }, new[] { "Dock", "elements.search", "windows", "icon" }, new[] { "Dock", "elements.clock", "0", "1" },
            new[] { "Dock", "elements.taskView", "windows", "hide" }, new[] { "Dock", "elements.widgets", "windows", "hide" }, new[] { "Dock", "elements.resume", "windows", "hide" },
            // (Windows' own options, all of them: whatever Windows had, the look is the same.)
            new[] { "Dock", "behavior.position", "windows", "bottom" }, new[] { "Dock", "windows.badges", "windows", "show" }, new[] { "Dock", "windows.flashing", "windows", "on" }, new[] { "Dock", "windows.showDesktop", "windows", "show" }, new[] { "Dock", "windows.combine", "windows", "always" }, new[] { "Dock", "windows.combineOthers", "windows", "always" }, new[] { "Dock", "monitors.buttons", "windows", "all" },
            new[] { "Start", "menu.theme", "", "LiquidGlass" }, new[] { "Center", "panels.theme", "", "FrostyGlass" },
            new[] { "Glass", "effect.opacity", "35", "45" }, new[] { "Cursors", "cursors.family", "liquid", "ink-pebble" }, new[] { "Cursors", "cursors.size", "32", "30" },
        };

        /// <summary>The other mod that does the same as this module, when it is on: both would paint the same windows.</summary>
        public static string Rival(string module)
        {
            string id = module == "Start" ? "windows-11-start-menu-styler" : module == "Center" ? "windows-11-notification-center-styler" : null;
            if (id == null) return null;
            using (var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)) using (var k = root.OpenSubKey(@"SOFTWARE\Windhawk\Engine\Mods\" + id))
                return k != null && Convert.ToInt32(k.GetValue("Disabled", 0)) == 0 ? id : null;
        }

        /// <summary>
        /// Once for each person, as the app opens: who arrives now has everything as Vitra is born; who already had it keeps
        /// what they see, and what is new comes without changing anything.
        /// </summary>
        public static void Begin(bool had)
        {
            const string Now = "3.5";
            if (App("born") == Now) return;
            foreach (var x in Factory)
            {
                var m = Get(x[0]); if (m.Find(x[1]) == null) continue;
                if (had || Rival(x[0]) != null) m.Hold(x[1], x[2]); else m.Hold(x[1], x[3], x[2]);
            }
            if (!had)
            {
                if (App("player.pinned") == null) SetApp("player.pinned", "0");
                if (!MuteFlow.Config.Exists) { var c = MuteFlow.Config.Load(); c.Style = "clean"; c.Save(); }
                WindowsSetting.Official();
            }
            SetApp("born", Now);
        }

        /// <summary>Everything as Vitra is born, for who asks for it.</summary>
        public static void Official(MuteFlow.AppHost host)
        {
            KeepForUndo(); SetApp("undo.windows", WindowsSetting.Now());
            foreach (var m in Modules) m.ResetAll();
            WindowsSetting.Official();
            SetApp("player.pinned", "0");
            if (host != null) { host.Config.SetLook(new MuteFlow.Config { Style = "clean" }.Look()); host.ApplyLook(); }
        }

        /// <summary>Whether this person already had Vitra: the app itself wrote something. (The installer writes only what it turned off.)</summary>
        public static bool Known { get { using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Vitra\App")) return k != null && k.ValueCount > 0; } }

        /// <summary>What 3.0.2 changed in how options are born: module, option and the value until then.</summary>
        public static readonly string[][] Before =
        {
            new[] { "Dock", "appearance.background", "glass" },
            new[] { "Island", "islandExpand", "0" }, new[] { "Island", "islandAutoHide", "0" }, new[] { "Island", "islandAllMonitors", "0" }, new[] { "Island", "islandMediaPanelPillSwitches", "1" },
            new[] { "Animations", "minimize.duration", "360" }, new[] { "Animations", "restore.style", "same" }, new[] { "Animations", "open.style", "swell" },
            new[] { "Glass", "effect.opacity", "45" },
            new[] { "Cursors", "enabled", "0" }, new[] { "Cursors", "cursors.size", "40" }, new[] { "Cursors", "trail.enabled", "0" }, new[] { "Cursors", "trail.length", "100" }, new[] { "Cursors", "trail.intensity", "100" },
        };

        /// <summary>For who comes from before 3.0.2: everything stays as they see it.</summary>
        public static void KeepBefore()
        {
            foreach (var o in Before) Get(o[0]).Hold(o[1], o[2]);
            if (App("player.pinned") == null) SetApp("player.pinned", "0");
            if (!MuteFlow.Config.Exists) { var c = MuteFlow.Config.Load(); c.Style = "clean"; c.Save(); }
        }

        public static Module Get(string id) { return Modules.First(m => m.Id == id); }

        // ------------------------------------------------------------------ the app's own values

        public static string App(string name)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Vitra\App")) return k == null ? null : k.GetValue(name) as string;
        }

        public static void SetApp(string name, string value)
        {
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Vitra\App"))
                if (value == null) k.DeleteValue(name, false); else k.SetValue(name, value, RegistryValueKind.String);
        }

        // ------------------------------------------------------------------ profiles

        public static List<Profile> Profiles(bool ready)
        {
            var all = new List<Profile>();
            string dir = ready ? Path.Combine(Home, "presets") : Folder;
            if (!Directory.Exists(dir)) return all;
            foreach (var f in Directory.GetFiles(dir, "*.vitra").OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase))
                try { var p = Profile.Read(f); p.Ready = ready; all.Add(p); } catch (Exception ex) { MuteFlow.Log.Error("Profile " + f, ex); }
            return all;
        }

        /// <summary>Everything that differs from the defaults now.</summary>
        public static Profile Capture(string name)
        {
            var p = new Profile { Name = new Words(name, null) };
            foreach (var m in Modules)
            {
                var v = p.Values[m.Id] = new Dictionary<string, string>();
                if (m.BuiltIn || !m.Enabled) v["enabled"] = m.Enabled ? "1" : "0";
                foreach (var f in m.Fields)
                {
                    if (!m.IsChanged(f.Key)) continue;
                    if (f.Kind != FieldKind.List) { v[f.Key] = m.Get(f.Key); continue; }
                    var items = m.List(f);
                    for (int i = 0; i < items.Count; i++)
                        foreach (var part in items[i]) v[f.Key + "[" + i + "]" + (part.Key == "" ? "" : "." + part.Key)] = part.Value;
                }
            }
            var c = MuteFlow.Config.Load();
            p.Values["MuteFlow"] = c.Look();
            return p;
        }

        public static string Save(string name)
        {
            string file = string.Concat(name.Split(Path.GetInvalidFileNameChars())).Trim();
            if (file.Length == 0) return null;
            string path = Path.Combine(Folder, file + ".vitra");
            Capture(name).Write(path);
            return path;
        }

        /// <summary>
        /// A ready preset leaves rules, exceptions and what each part shows alone; a saved profile
        /// puts everything back. Values that the module doesn't have are left out.
        /// </summary>
        public static void Apply(Profile p, MuteFlow.AppHost host)
        {
            bool official = p.Ready && p.Path != null && System.IO.Path.GetFileName(p.Path) == "0-vitra.vitra";
            KeepForUndo(); if (official) SetApp("undo.windows", WindowsSetting.Now());
            foreach (var m in Modules)
            {
                Dictionary<string, string> v;
                if (!p.Values.TryGetValue(m.Id, out v)) continue;
                foreach (var f in m.Fields)
                {
                    if (f.Kind == FieldKind.List)
                    {
                        if (p.Ready) continue;
                        var items = new List<Dictionary<string, string>>();
                        for (int i = 0; i < 100; i++)
                        {
                            string at = f.Key + "[" + i + "]", x;
                            var item = new Dictionary<string, string>();
                            if (f.Children.Count == 0) { if (v.TryGetValue(at, out x)) item[""] = x; }
                            else foreach (var c in f.Children) if (v.TryGetValue(at + "." + c.Key, out x)) item[c.Key] = x;
                            if (item.Count == 0) break;
                            items.Add(item);
                        }
                        m.SetList(f, items);
                        continue;
                    }
                    string value;
                    if (v.TryGetValue(f.Key, out value)) { if (m.Get(f.Key) != value) m.Set(f.Key, value); }
                    else if (m.IsChanged(f.Key) && !(p.Ready && (m.Id == "Island" || Personal(f.Key)))) m.Reset(f.Key);
                }
                string on;
                if (v.TryGetValue("enabled", out on)) m.Enabled = on != "0"; else if (!p.Ready) m.Enabled = !m.BuiltIn;
            }
            Dictionary<string, string> look;
            if (host != null && p.Values.TryGetValue("MuteFlow", out look) && look.Count > 0) { host.Config.SetLook(look); host.ApplyLook(); }
            if (official) WindowsSetting.Official();
        }

        static bool Personal(string key) { return key.StartsWith("elements.") || key.StartsWith("behavior.") || key.StartsWith("monitors.") || key.StartsWith("windows.") || key.StartsWith("advanced.") || key.StartsWith("roles.") || key.StartsWith("comfort.") || key == "cursors.size"; }

        public static void KeepForUndo() { Capture("undo").Write(UndoPath); SetApp("undo.windows", null); }
        public static bool CanUndo { get { return File.Exists(UndoPath); } }
        public static void Undo(MuteFlow.AppHost host) { var p = Profile.Read(UndoPath); string w = App("undo.windows"), now = WindowsSetting.Now(); Apply(p, host); if (w != null) { SetApp("undo.windows", now); WindowsSetting.Put(w); } }
    }
}
