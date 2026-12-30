# Builds the app with the C# compiler that comes with Windows (.NET Framework 4.8): no SDK needed.
# Output: app\bin. -Test: a build for tools\test-setup.ps1, which signs its own packages and reads them from a folder.
param([switch]$Test, [string]$PublicKey, [string]$Version)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$repo = Split-Path $root
$fx   = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$wpf  = Join-Path $fx 'WPF'
$bin  = Join-Path $root 'bin'
$icon = Join-Path $root 'assets\Vitra.ico'
foreach ($d in $bin, "$bin\schema", "$bin\presets", "$root\assets") { New-Item -ItemType Directory -Force $d | Out-Null }

$refs = @("$wpf\PresentationCore.dll", "$wpf\PresentationFramework.dll", "$wpf\WindowsBase.dll",
    "$fx\System.Xaml.dll", "$fx\System.dll", "$fx\System.Core.dll", "$fx\System.Management.dll", "$fx\System.Drawing.dll",
    "$fx\System.Security.dll", "$fx\System.IO.Compression.dll", "$fx\System.IO.Compression.FileSystem.dll", "$fx\Microsoft.CSharp.dll", "$fx\System.Web.Extensions.dll", "$fx\System.Runtime.dll", "$fx\System.Runtime.WindowsRuntime.dll", "$fx\System.Runtime.InteropServices.WindowsRuntime.dll",
    "$env:WINDIR\System32\WinMetadata\Windows.Media.winmd", "$env:WINDIR\System32\WinMetadata\Windows.Foundation.winmd", "$env:WINDIR\System32\WinMetadata\Windows.Storage.winmd") | ForEach-Object { "/r:$_" }
if (-not $Version) { $Version = (Get-Content "$repo\VERSION" -Raw).Trim() }
if (-not $PublicKey) { $PublicKey = "$root\assets\public-key.xml" }
New-Item -ItemType Directory -Force "$repo\build" | Out-Null
$info = "$repo\build\Version.cs"
[IO.File]::WriteAllText($info, "[assembly: System.Reflection.AssemblyVersion(`"$Version.0`")]`r`n[assembly: System.Reflection.AssemblyFileVersion(`"$Version.0`")]`r`n")
$sources = @($info) + @(Get-ChildItem (Join-Path $root 'src') -Filter *.cs -Recurse | ForEach-Object { $_.FullName })
$common = @('/nologo', '/optimize+', '/codepage:65001', '/warn:4', '/nowarn:0108', "/resource:$PublicKey,public-key.xml") + @(Get-ChildItem "$root\lang" -Filter *.json | ForEach-Object { "/resource:$($_.FullName),lang.$($_.Name)" }) + @(if ($Test) { '/define:VITRA_TEST' })
& (Join-Path $fx 'csc.exe') /target:library /platform:anycpu "/out:$bin\Vitra.dll" @common @refs @sources
if ($LASTEXITCODE -ne 0) { throw "csc: $LASTEXITCODE" }
Copy-Item "$root\launcher\*" $bin -Force
Copy-Item "$root\presets\*.vitra" "$bin\presets" -Force
if (Test-Path "$bin\cursors") { Remove-Item "$bin\cursors" -Recurse -Force }
New-Item -ItemType Directory "$bin\cursors" | Out-Null
Get-ChildItem "$repo\community\cursors" -Directory | Copy-Item -Destination "$bin\cursors" -Recurse
if (Test-Path "$bin\collections") { Remove-Item "$bin\collections" -Recurse -Force }
Copy-Item "$root\cursors" "$bin\collections" -Recurse

# The options that the center shows are the ones in each mod.
$utf8 = New-Object Text.UTF8Encoding $false
foreach ($m in 'Dock', 'Start', 'Center', 'Animations', 'Glass', 'Capture') {
    $code = [IO.File]::ReadAllText("$repo\mods\vitra-$($m.ToLower()).wh.cpp")
    $block = [regex]::Match($code, '(?s)==WindhawkModSettings==\s*/\*\r?\n(.*?)\*/').Groups[1].Value
    if (-not $block) { throw "No settings block: $m" }
    [IO.File]::WriteAllText("$bin\schema\$m.yml", $block, $utf8)
}
Copy-Item "$repo\schema\Island.yml" "$bin\schema" -Force

if (-not (Test-Path $icon)) { & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "$bin\Vitra.ps1" --export-icon $icon }
Copy-Item $icon $bin -Force
Write-Host "OK -> $bin ($Version)"

# For tools\package.ps1, that makes the installer with the same code.
[pscustomobject]@{ Csc = (Join-Path $fx 'csc.exe'); Arguments = $common + $refs + $sources; Icon = $icon; Version = $Version }
