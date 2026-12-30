using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Vitra.Setup
{
    /// <summary>
    /// Whether what is on is really working. "On" in the settings isn't enough: Explorer has to have it. What isn't is
    /// put right by the "Update" task, that is the system's, so nobody has to accept anything.
    /// </summary>
    public static class Health
    {
        public const string Ask = "repair.txt";
        public static string Title = "", Text = ""; public static volatile bool Mending;
        static int looking; static DateTime last, since; static volatile bool tried;

        static string Name(string id) { return id.EndsWith("dock") ? Lang.T("the taskbar", "a barra de tarefas") : id.EndsWith("island") ? Lang.T("the dynamic island", "a ilha dinâmica") : id.EndsWith("animations") ? Lang.T("the window animations", "as animações das janelas") : Lang.T("the window material", "o material das janelas"); }

        /// <summary>Null when all is well (or there is no Explorer to look at); otherwise what is missing, and why.</summary>
        public static string[] Problem()
        {
            string all = Lang.T("Vitra's effects aren't working", "Os efeitos do Vitra não estão funcionando");
            if (Windhawk.Folder == null) return new[] { all, Lang.T("Windhawk, the engine that runs them, isn't on this computer anymore.", "O Windhawk, o motor que os faz funcionar, não está mais neste computador.") };
            var on = Windhawk.On(); bool gone = Mods.Ids.Except(Windhawk.Installed(), StringComparer.OrdinalIgnoreCase).Any();
            if (gone) return new[] { Lang.T("A part of Vitra is missing", "Falta uma parte do Vitra"), Lang.T("It was removed from Windhawk.", "Ela foi removida do Windhawk.") };
            if (on.Count == 0) return null;
            var got = Windhawk.Loaded(); if (got == null) return null;
            var missing = on.Except(got).ToList(); if (missing.Count == 0) return null;
            string names = string.Join(", ", missing.Select(Name)), title = missing.Count == 4 ? all : Lang.T("Not working: ", "Não está funcionando: ") + names;
            return new[] { title, Windhawk.SafeMode ? Lang.T("Windhawk, the engine that runs them, is in safe mode.", "O Windhawk, o motor que os faz funcionar, está em modo de segurança.")
                : !Windhawk.Running ? Lang.T("Windhawk, the engine that runs them, is stopped.", "O Windhawk, o motor que os faz funcionar, está parado.")
                : missing.Any(id => !Mods.There(id)) ? Lang.T("Files are missing, or something removed them.", "Faltam arquivos, ou algo os removeu.")
                : Lang.T("It is installed, but Windows didn't start it.", "Está instalado, mas o Windows não iniciou.") };
        }

        /// <summary>
        /// Something that should be working isn't. Windhawk removed, stopped or in safe mode, or a mod taken out of it, may
        /// be what somebody wants: that is told, and only put right when asked.
        /// </summary>
        public static bool Broken { get { return Windhawk.Folder != null && !Windhawk.SafeMode && Windhawk.Running && !Mods.Ids.Except(Windhawk.Installed(), StringComparer.OrdinalIgnoreCase).Any() && Problem() != null; } }

        /// <summary>From the center's clock: a look every few seconds, out of the window's thread. Only what lasts is told.</summary>
        public static void Look()
        {
            if (Mending || !Updates.Can || (DateTime.UtcNow - last).TotalSeconds < (Text == "" ? 15 : 4) || Interlocked.Exchange(ref looking, 1) == 1) return;
            last = DateTime.UtcNow;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    var p = Problem();
                    if (p == null) { since = DateTime.MinValue; Title = Text = ""; }
                    else if (since == DateTime.MinValue) since = DateTime.UtcNow;
                    else if ((DateTime.UtcNow - since).TotalSeconds > 25) { if (!tried) Heal(); p = Problem(); if (p == null) return; Title = p[0]; Text = p[1]; }
                }
                catch (Exception ex) { MuteFlow.Log.Error("Health", ex); }
                finally { Interlocked.Exchange(ref looking, 0); }
            });
        }

        /// <summary>By itself: once in each run of the app, and once in each look for updates.</summary>
        public static void Heal()
        {
            tried = true;
            if (!Updates.Can || !Broken) return;
            for (int i = 0; i < 30; i++) { Thread.Sleep(1000); if (!Broken) return; } // Explorer may be starting
            if (Directory.GetFiles(Where.Inbox).Length > 0) return; // an update is coming
            MuteFlow.Log.Info("Health: " + string.Join(" ", Problem() ?? new[] { "well" }));
            string bad = Updates.Install(); if (bad != null) MuteFlow.Log.Info("Health: " + bad);
        }

        /// <summary>The button. `say`: how it goes; null when it is well.</summary>
        public static void Repair(Action<string> say)
        {
            if (Mending) return; Mending = true; say(Lang.T("Starting…", "Iniciando…"));
            ThreadPool.QueueUserWorkItem(delegate
            {
                string bad;
                try { File.WriteAllText(Path.Combine(Where.Inbox, Ask), "1"); bad = Updates.Install(p => say(p.Text)); }
                catch (Exception ex) { MuteFlow.Log.Error("Repair", ex); bad = ex.Message; }
                Mending = false; if (bad == null) { Title = Text = ""; since = DateTime.MinValue; }
                say(bad);
            });
        }
    }
}
