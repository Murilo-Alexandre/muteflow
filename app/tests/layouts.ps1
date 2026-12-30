# Every option of every module can be reached in the app: none forgotten by the pages, none shown twice in the same page.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll")
$Dll = (Resolve-Path $Dll).Path; $env:VITRA_HOME = Split-Path $Dll; Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
$a = [Reflection.Assembly]::LoadFrom($Dll); $L = $a.GetType('Vitra.Layouts'); $S = $a.GetType('Vitra.Store'); $S::Load(); $bad = 0; $total = 0
function Fail($t) { $script:bad++; "FAIL $t" }
# What the ready looks and the cards of a page set by themselves, though it has no row of its own.
foreach ($m in $S::Modules) {
    $sheets = $L::For($m); if (-not $sheets) { "ok   $($m.Id): one simple page"; $total += @($m.Fields).Count; continue }
    $places = @{}; $set = @{}; $n = $bad
    foreach ($s in $sheets) { foreach ($p in $s.Places) {
        $keys = @($p.Rows | ForEach-Object { $L::Key($_) }); if ($p.Cards) { $keys += $p.Cards }
        foreach ($k in $keys) { if (-not $m.Find($k)) { Fail "$($m.Id)/$k, in '$($s.Name.En)', doesn't exist" }; $places[$k] = @($places[$k] | Where-Object { $_ }) + "$($s.Key)|$($p.When)" }
        if ($p.Styles) { foreach ($y in $L::Styles[$p.Styles]) { foreach ($k in $y.Values.Keys) { $set[$k] = 1; if (-not $m.Find($k)) { Fail "$($m.Id)/$k, of the look '$($y.Name.En)', doesn't exist" } } } } } }
    foreach ($f in $m.Fields) { $total++
        if ($places[$f.Key]) { $twice = $places[$f.Key] | Group-Object | Where-Object Count -gt 1; if ($twice) { Fail "$($m.Id)/$($f.Key) is twice in the same place: $($twice.Name)" }; continue }
        if ($L::Derived.Contains("$($m.Id)/$($f.Key)")) { if (-not $set[$f.Key]) { "     $($m.Id)/$($f.Key) follows another option" }; continue }
        Fail "$($m.Id)/$($f.Key) has no place in the app" }
    "$(if ($bad -eq $n) { 'ok  ' } else { 'FAIL' }) $($m.Id): $(@($m.Fields).Count) options, $(@($sheets).Count) pages"
}
"$total options, $bad failure(s)"; exit [int]($bad -gt 0)
