# Checks the importer of cursors with files made here: .cur, .ani with its own rates, .png, .inf and .zip.
# Nothing in Windows or in the user's collections changes. Run it after build.ps1, with -STA.
param([string]$Photo)
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = (Resolve-Path (Join-Path $PSScriptRoot '..\bin')).Path
$dir = Join-Path $env:TEMP "vitra-import-test-$PID"; $env:VITRA_MYCURSORS = Join-Path $dir 'mine'; New-Item -ItemType Directory "$dir\pack" -Force | Out-Null
$asm = [Reflection.Assembly]::LoadFrom((Join-Path $env:VITRA_HOME 'Vitra.dll')); Add-Type -AssemblyName PresentationFramework, System.IO.Compression.FileSystem
$bad = 0; function Check($name, $ok) { if ($ok) { "ok    $name" } else { "FAIL  $name"; $script:bad++ } }
$P = 'Vitra.Pointers.'; $R = [Vitra.Pointers.Role]; $look = New-Object Vitra.Pointers.Look; $look.Family = [Vitra.Pointers.Collection]::Find('realms')
$n0 = [Vitra.Pointers.Collection]::All.Count
foreach ($x in 'Arrow', 'Hand', 'Wait', 'IBeam', 'SizeNWSE') { [void][Vitra.Pointers.Files]::Write("$dir\pack", $look, $R::$x, [int[]](32, 48), [int[]](32, 48)) }
Move-Item "$dir\pack\Arrow.cur" "$dir\pack\a1.cur"; Move-Item "$dir\pack\Hand.cur" "$dir\pack\zz9.cur"; Move-Item "$dir\pack\Wait.ani" "$dir\pack\Ocupado.ani"; Move-Item "$dir\pack\IBeam.cur" "$dir\pack\Texto.cur"; Move-Item "$dir\pack\SizeNWSE.cur" "$dir\pack\dgn1.cur"
[IO.File]::WriteAllText("$dir\pack\install.inf", "[Scheme.Reg]`r`nHKCU,`"Control Panel\Cursors\Schemes`",`"%SCHEME_NAME%`",,`"%10%\%CUR_DIR%\%pointer%,,,,,,,,,,,,,,%10%\%CUR_DIR%\%link%`"`r`n[Strings]`r`nCUR_DIR = `"Cursors\Test`"`r`nSCHEME_NAME = `"My knights`"`r`npointer = `"a1.cur`"`r`nlink = `"zz9.cur`"`r`n")
[IO.File]::WriteAllText("$dir\pack\broken.cur", 'this is not a cursor, only text with that name')
[IO.Compression.ZipFile]::CreateFromDirectory("$dir\pack", "$dir\pack.zip")
$title = ''; $items = [Vitra.Pointers.Imported]::Offer([string[]]@("$dir\pack.zip"), [ref]$title)
$by = @{}; foreach ($i in $items) { $by[$i.Name] = "$($i.Role)" }
Check 'the scheme gives its name' ($title -eq 'My knights')
Check 'the .inf says which file is which' ($by['a1.cur'] -eq 'Arrow' -and $by['zz9.cur'] -eq 'Hand')
Check 'names in Portuguese and English' ($by['Ocupado.ani'] -eq 'Wait' -and $by['Texto.cur'] -eq 'IBeam' -and $by['dgn1.cur'] -eq 'SizeNWSE')
Check 'a broken file is left out' (-not $by.ContainsKey('broken.cur') -and $items.Count -eq 5)
if ($Photo) {
    [void][Vitra.Lang]
    $w = [Vitra.CentralWindow].GetMethod('CursorSheet', [Reflection.BindingFlags]'NonPublic,Static').Invoke($null, @($items, $title, $null)); $c = $w.Content; $w.Content = $null
    $b = New-Object Windows.Controls.Border; $b.Background = [Windows.Media.Brushes]::DarkSlateBlue; $b.Child = $c; $b.Resources = $w.Resources
    $b.Measure((New-Object Windows.Size 720, 900)); $b.Arrange((New-Object Windows.Rect 0, 0, 720, $b.DesiredSize.Height)); $b.UpdateLayout()
    $t = New-Object Windows.Media.Imaging.RenderTargetBitmap 720, ([int]$b.DesiredSize.Height), 96, 96, ([Windows.Media.PixelFormats]::Pbgra32); $t.Render($b)
    $e = New-Object Windows.Media.Imaging.PngBitmapEncoder; $e.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($t)); $s = [IO.File]::Create($Photo); $e.Save($s); $s.Close()
}
$f = [Vitra.Pointers.Imported]::Save('My knights', $items)
Check 'it becomes a collection' ($f.Key -eq 'my-my-knights' -and [Vitra.Pointers.Collection]::All.Count -eq $n0 + 1)
Check 'only the states it has' ($f.Has($R::Hand) -and -not $f.Has($R::No))
Check 'every frame, at its pace' ($f.Frames($R::Wait) -eq 36 -and $f.Pace($R::Wait) -eq 3)
$l2 = New-Object Vitra.Pointers.Look; $l2.Family = $f
foreach ($x in 'Arrow', 'Hand') { $a = [Vitra.Pointers.Files]::Draw($look, $R::$x, 48, 0, -1, $false); [Vitra.Pointers.Files]::Aim($look, $R::$x, $a); $b = [Vitra.Pointers.Files]::Draw($l2, $R::$x, 48, 0, -1, $false); [Vitra.Pointers.Files]::Aim($l2, $R::$x, $b)
    $d = 0; for ($i = 3; $i -lt $a.Bgra.Length; $i += 4) { if ([Math]::Abs($a.Bgra[$i] - $b.Bgra[$i]) -gt 3) { $d++ } }
    if ($d -or $a.HotX -ne $b.HotX -or $a.HotY -ne $b.HotY) { "      $d pixels; $($a.HotX),$($a.HotY) / $($b.HotX),$($b.HotY)" }
    Check "$x comes out as it was, with the same hotspot" ($d -eq 0 -and $a.HotX -eq $b.HotX -and $a.HotY -eq $b.HotY) }
$p = [Vitra.Pointers.Files]::Write($dir, $l2, $R::Wait, [int[]](32, 64), [int[]](32, 64)); Check 'the animation is written again' ((Get-Item $p).Extension -eq '.ani')
$v = New-Object Windows.Media.DrawingVisual; $c = $v.RenderOpen(); $c.DrawRectangle([Windows.Media.Brushes]::Red, $null, (New-Object Windows.Rect 10, 20, 60, 60)); $c.Close()
$t = New-Object Windows.Media.Imaging.RenderTargetBitmap 100, 90, 96, 96, ([Windows.Media.PixelFormats]::Pbgra32); $t.Render($v)
foreach ($n in 'x-cursor', 'x-pointer') { $e = New-Object Windows.Media.Imaging.PngBitmapEncoder; $e.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($t)); $s = [IO.File]::Create("$dir\$n.png"); $e.Save($s); $s.Close() }
$items = [Vitra.Pointers.Imported]::Offer([string[]]@("$dir\x-cursor.png", "$dir\x-pointer.png"), [ref]$title); $g = [Vitra.Pointers.Imported]::Save('..\..\Olá: png', $items); $q = $g.Aim($R::Arrow)
Check 'pictures: cursor and pointer, by the tip' ("$($items[0].Role) $($items[1].Role)" -match 'Arrow' -and $g.Has($R::Hand) -and [Math]::Abs($q.X - 6.4) -lt 0.1 -and [Math]::Abs($q.Y - 12.8) -lt 0.1)
Check 'a name never leaves the folder' ([IO.Path]::GetFullPath($g.Folder).StartsWith([IO.Path]::GetFullPath($env:VITRA_MYCURSORS)))
Check 'they are there next time' ([Vitra.Pointers.Imported]::Load().Count -eq 2)
[Vitra.Pointers.Imported]::Remove($f); Check 'deleting takes only that one' (-not (Test-Path $f.Folder) -and (Test-Path $g.Folder) -and [Vitra.Pointers.Collection]::All.Count -eq $n0 + 1)
# A collection of the community: the same files, named after each state, and about.txt.
$c = "$dir\community\cursors\test-pack"; New-Item -ItemType Directory $c | Out-Null; Copy-Item "$dir\pack\a1.cur" "$c\Arrow.cur"; Copy-Item "$dir\pack\zz9.cur" "$c\Hand.cur"
Set-Content "$c\about.txt" 'name=Test pack', 'name:pt-BR=Pacote de teste', 'author=Somebody', 'license=CC0-1.0' -Encoding UTF8
$l = [Vitra.Pointers.Imported]::Shipped('community', "$dir\community\cursors")
Check 'a collection of the community' ($l.Count -eq 1 -and $l[0].Key -eq 'by-test-pack' -and $l[0].Name.En -eq 'Test pack' -and $l[0].Group -eq 'community' -and $l[0].Has($R::Hand))
[Vitra.Pointers.Imported]::Remove($l[0]); Check 'which nobody deletes from the app' (Test-Path $c)
python "$PSScriptRoot\..\..\tools\check-community.py" $dir | Out-Null; Check 'its files are checked' ($LASTEXITCODE -eq 0)
Copy-Item "$dir\x-cursor.png" "$c\Wait.png"; $said = python "$PSScriptRoot\..\..\tools\check-community.py" $dir; Check 'and what is wrong is said' ($LASTEXITCODE -eq 1 -and "$said" -match '100 x 90')
Remove-Item $dir -Recurse -Force
"failures: $bad"; exit $bad
