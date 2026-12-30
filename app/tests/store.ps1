# Checks the options' files, the store and the profiles. It writes in HKCU\Software\Vitra and puts it back.
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = Join-Path (Split-Path $PSScriptRoot) 'bin'
[void][Reflection.Assembly]::LoadWithPartialName('PresentationFramework')
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$env:VITRA_HOME\Vitra.dll"))
$S = $asm.GetType('Vitra.Store'); $P = $asm.GetType('Vitra.Profile'); $S::Load()
$bad = 0
function Check($what, $ok) { if (-not $ok) { $script:bad++ }; '{0} {1}' -f $(if ($ok) { 'ok  ' } else { 'FAIL' }), $what }
function Text($p) { ($p.Values.Keys | ? { $_ -ne 'MuteFlow' } | sort | % { $m = $_; $p.Values[$m].Keys | sort | % { "$m/$_=" + $p.Values[$m][$_] } }) -join "`n" }
foreach ($m in $S::Modules) {
    $f = @($m.Fields)
    '{0}: {1} groups, {2} options ({3})' -f $m.Id, $m.Groups.Count, $f.Count, (($f | group Kind | % { "$($_.Name) $($_.Count)" }) -join ', ')
    Check "$($m.Id): every option has both names" (-not ($f | ? { -not $_.Name.En -or -not $_.Name.Pt }))
    Check "$($m.Id): every choice has both names, and the default is one of them" (-not ($f | ? { "$($_.Kind)" -eq 'Choice' } | ? { $d = $_.Default; ($_.Choices | ? { -not $_.Name.En -or -not $_.Name.Pt }) -or -not ($_.Choices | ? { $_.Value -eq $d }) }))
    Check "$($m.Id): defaults within their ranges" (-not ($f | ? { "$($_.Kind)" -eq 'Number' } | ? { [double]$_.Default -lt $_.Min -or [double]$_.Default -gt $_.Max }))
    Check "$($m.Id): no option repeated" (@($f | group Key | ? Count -gt 1).Count -eq 0)
}
foreach ($p in $S::Profiles($true)) {
    $lost = foreach ($m in $S::Modules) { if ($p.Values.ContainsKey($m.Id)) { foreach ($k in $p.Values[$m.Id].Keys) { if ($k -ne 'enabled') { $f = $m.Find($k); $v = $p.Values[$m.Id][$k]
        if (-not $f -or ("$($f.Kind)" -eq 'Choice' -and -not ($f.Choices | ? { $_.Value -eq $v }))) { "$($m.Id)/$k=$v" } } } } }
    Check "preset $($p.Name.En): known options and values $lost" (-not $lost)
}
# Removing everything: Windows' options as they were, but for what the person changed since.
$k = 'HKCU:\Software\VitraTest'; Remove-Item $k -Recurse -ErrorAction SilentlyContinue
New-Item "$k\There" -Force | Out-Null
foreach ($x in @(@('had', 3, 0, 0), @('changedSince', 1, 0, 2), @('neverSet', $null, 1, 1))) {
    New-Item "$k\Windows\$($x[0])" -Force | Out-Null; $w = "$k\Windows\$($x[0])"; Set-ItemProperty $w Key 'Software\VitraTest\There'; Set-ItemProperty $w Now $x[2] -Type DWord
    if ($null -ne $x[1]) { Set-ItemProperty $w Was $x[1] -Type DWord }; Set-ItemProperty "$k\There" $x[0] $x[3] -Type DWord }
$asm.GetType('Vitra.WindowsSetting')::GiveBack('Software\VitraTest\Windows'); $t = Get-ItemProperty "$k\There"
Check "Windows' options given back" ($t.had -eq 3 -and $null -eq $t.neverSet); Check 'what the person changed since stays' ($t.changedSince -eq 2)
Remove-Item $k -Recurse
$before = $S::Capture('before'); $file = Join-Path $env:TEMP 'vitra-test.vitra'
try {
    $dock = $S::Get('Dock'); $glass = $S::Get('Glass'); $an = $S::Get('Animations')
    $dock.Set('icons.size', '31'); Check 'set and read' ($dock.Get('icons.size') -eq '31' -and $dock.IsChanged('icons.size'))
    $dock.Reset('icons.size'); Check 'reset' ($dock.Get('icons.size') -eq '24' -and -not $dock.IsChanged('icons.size'))
    $D = 'System.Collections.Generic.Dictionary[string,string]'; $list = New-Object "System.Collections.Generic.List[$D]"
    foreach ($a in 'one.exe', 'two.exe') { $i = New-Object $D; $i['app'] = $a; $i['type'] = 'mica'; $i['coverage'] = 'auto'; $i['color'] = ''; $i['opacity'] = '-1'; $i['windowOpacity'] = '-1'; $list.Add($i) }
    $glass.SetList($glass.Find('rules'), $list); Check 'rules per app' ($glass.List($glass.Find('rules')).Count -eq 2)
    $list2 = New-Object "System.Collections.Generic.List[$D]"; $i = New-Object $D; $i[''] = 'game.exe'; $list2.Add($i)
    $an.SetList($an.Find('exceptions'), $list2); Check 'exceptions' ($an.List($an.Find('exceptions'))[0][''] -eq 'game.exe')
    $full = $S::Capture('full'); $full.Write($file)
    $presets = @($S::Profiles($true))
    $S::Apply(($presets | Where-Object { $_.Path -like '*discreet*' }), $null); Check 'a preset is applied' ($dock.Get('icons.size') -eq '20')
    Check 'a preset leaves the rules alone' ($glass.List($glass.Find('rules')).Count -eq 2)
    $S::Undo($null); Check 'undo' ((Text ($S::Capture('x'))) -eq (Text $full))
    $S::Apply(($presets | Where-Object { $_.Path -like '*6-windows*' }), $null); Check 'the native preset turns the dock off' (-not $dock.Enabled)
    $S::Apply($P::Read($file), $null); Check 'a saved profile puts everything back' ((Text ($S::Capture('x'))) -eq (Text $full))
} finally {
    $S::Apply($before, $null); Remove-Item $file -ErrorAction SilentlyContinue
    Check 'as it was before the test' ((Text ($S::Capture('x'))) -eq (Text $before))
}
"$bad failure(s)"; exit $bad
