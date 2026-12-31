# The center's language: changed in the window that is open, every page says the same as a window opened in that language.
# The window is out of the screen, and nothing is saved.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll", [string]$From, [string]$To)
$Dll = (Resolve-Path $Dll).Path
if (-not $From) {
    $said = @{}; $bad = 0
    foreach ($c in 'pt-BR pt-BR', 'en pt-BR', 'en en', 'pt-BR en') { $a, $b = $c -split ' '; $said[$c] = @(& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath -Dll $Dll -From $a -To $b) }
    foreach ($l in 'pt-BR', 'en') {
        $other = if ($l -eq 'pt-BR') { 'en' } else { 'pt-BR' }; $right = $said["$l $l"]; $now = $said["$other $l"]
        $diff = @(if ($right.Count -and $now.Count) { Compare-Object $right $now })
        if ($right.Count -gt 200 -and $now.Count -eq $right.Count -and -not $diff) { "ok   changed to ${l}: $($now.Count) texts, the same" } else { $bad++; "FAIL changed to ${l}: $($now.Count) texts of $($right.Count), $($diff.Count) different"; $diff | Select-Object -First 8 | ForEach-Object { "     $($_.SideIndicator) $($_.InputObject)" } }
    }
    if (-not (Compare-Object $said['pt-BR pt-BR'] $said['en en'])) { $bad++; 'FAIL both languages say the same' }
    "$bad failure(s)"; exit $bad
}
[Console]::OutputEncoding = [Text.Encoding]::UTF8; $env:VITRA_HOME = Split-Path $Dll; $a = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($Dll))
Add-Type -ReferencedAssemblies PresentationFramework,PresentationCore,WindowsBase,System.Xaml -TypeDefinition @'
using System;using System.Collections.Generic;using System.Reflection;using System.Windows;using System.Windows.Controls;using System.Windows.Media;using System.Windows.Threading;using System.Threading;
public static class T { const BindingFlags F=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static void All(DependencyObject e,List<string> o,string p){var t=e as TextBlock;if(t!=null&&!string.IsNullOrEmpty(t.Text))o.Add(p+" | "+t.Text.Replace("\r"," ").Replace("\n"," "));for(int i=0;i<VisualTreeHelper.GetChildrenCount(e);i++)All(VisualTreeHelper.GetChild(e,i),o,p);}
 static void Rest(Window w,int ms){var u=DateTime.Now.AddMilliseconds(ms);while(DateTime.Now<u)w.Dispatcher.Invoke(new Action(()=>Thread.Sleep(5)),DispatcherPriority.ApplicationIdle);}
 public static string[] Run(Assembly a,string from,string to){ var L=a.GetType("Vitra.Lang").GetProperty("Code",F);L.SetValue(null,from,null);var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};a.GetType("MuteFlow.Theme").GetMethod("Install",F).Invoke(null,new object[]{app});
  var hub=Activator.CreateInstance(a.GetType("MuteFlow.AudioHub"),true);var cfg=a.GetType("MuteFlow.Config").GetMethod("Load",F).Invoke(null,null);var host=a.GetType("MuteFlow.AppHost").GetConstructors(F)[0].Invoke(new object[]{app,cfg,hub});
  var w=(Window)a.GetType("Vitra.CentralWindow").GetConstructors(F)[0].Invoke(new object[]{host});w.WindowStartupLocation=WindowStartupLocation.Manual;w.Left=-9000;w.Top=-9000;w.ShowActivated=false;w.ShowInTaskbar=false;w.Show();
  var go=w.GetType().GetMethod("Go",F);var P=new[]{"home","profiles","Dock","Island","Start","Center","Animations","Glass","Capture","Cursors","widgets","windows","updates","about"};
  if(from!=to){foreach(var p in P){go.Invoke(w,new object[]{p});Rest(w,80);}L.SetValue(null,to,null);w.GetType().GetMethod("Build",F,null,Type.EmptyTypes,null).Invoke(w,null);Rest(w,300);}
  var o=new List<string>();foreach(var p in P){go.Invoke(w,new object[]{p});Rest(w,350);All((DependencyObject)w.Content,o,p);}w.Close();return o.ToArray();} }
'@
[T]::Run($a, $From, $To)
