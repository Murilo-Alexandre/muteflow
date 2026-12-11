# Compila o MuteFlow com o compilador C# que já acompanha o Windows (.NET Framework 4.8).
# Não precisa de SDK, Visual Studio nem privilégios de administrador.
#   .\build.ps1                    -> bin\MuteFlow.exe
#   .\build.ps1 -Package 2.0.0     -> também dist\MuteFlow-2.0.0-win-x64.zip (exe + instalador + leia-me)
param([string]$Package)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fx   = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc  = Join-Path $fx 'csc.exe'
$wpf  = Join-Path $fx 'WPF'
$bin  = Join-Path $root 'bin'
New-Item -ItemType Directory -Force $bin | Out-Null

$refs = @(
    "$wpf\PresentationCore.dll", "$wpf\PresentationFramework.dll", "$wpf\WindowsBase.dll",
    "$fx\System.Xaml.dll", "$fx\System.dll", "$fx\System.Core.dll"
) | ForEach-Object { "/r:$_" }
$sources = Get-ChildItem (Join-Path $root 'src') -Filter *.cs | ForEach-Object { $_.FullName }
$exe = Join-Path $bin 'MuteFlow.exe'
& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /warn:4 /nowarn:0108 `
    "/out:$exe" "/win32manifest:$(Join-Path $root 'app.manifest')" "/win32icon:$(Join-Path $root 'assets\MuteFlow.ico')" @refs @sources
if ($LASTEXITCODE -ne 0) { throw "csc falhou ($LASTEXITCODE)" }
Write-Host "OK -> $exe"

if ($Package) {
    $dist = Join-Path $root 'dist'
    $stage = Join-Path $dist "MuteFlow-$Package"
    Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
    New-Item -ItemType Directory -Force $stage | Out-Null
    Copy-Item $exe, (Join-Path $root 'install.ps1'), (Join-Path $root 'uninstall.ps1') $stage
    Copy-Item (Join-Path $root 'docs\LEIA-ME.txt') $stage
    $zip = Join-Path $dist "MuteFlow-$Package-win-x64.zip"
    Remove-Item $zip -ErrorAction SilentlyContinue
    Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip
    Write-Host "OK -> $zip"
}
