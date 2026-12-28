# Compila o MuteFlow com o compilador C# que já acompanha o Windows (.NET Framework 4.8).
# Não precisa de SDK, Visual Studio nem privilégios de administrador.
#
# Execução local com o Smart App Control ativo: o app é uma DLL carregada em memória pelo
# PowerShell do Windows (assinado pela Microsoft) via MuteFlow.ps1, aberto sem console por MuteFlow.vbs.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fx   = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc  = Join-Path $fx 'csc.exe'
$wpf  = Join-Path $fx 'WPF'
$bin  = Join-Path $root 'bin'
$icon = Join-Path $root 'assets\MuteFlow.ico'
New-Item -ItemType Directory -Force $bin, (Join-Path $root 'assets') | Out-Null

$refs = @(
    "$wpf\PresentationCore.dll", "$wpf\PresentationFramework.dll", "$wpf\WindowsBase.dll",
    "$fx\System.Xaml.dll", "$fx\System.dll", "$fx\System.Core.dll"
) | ForEach-Object { "/r:$_" }
$sources = Get-ChildItem (Join-Path $root 'src') -Filter *.cs | ForEach-Object { $_.FullName }
& $csc /nologo /target:library /platform:anycpu /optimize+ /codepage:65001 /warn:4 /nowarn:0108 `
    "/out:$(Join-Path $bin 'MuteFlow.dll')" @refs @sources
if ($LASTEXITCODE -ne 0) { throw "csc falhou ($LASTEXITCODE)" }
Copy-Item (Join-Path $root 'launcher\MuteFlow.ps1') $bin -Force
Copy-Item (Join-Path $root 'launcher\MuteFlow.vbs') $bin -Force

# Ícone (atalho e "Aplicativos instalados"): gerado pelo próprio app a partir do mesmo desenho.
if (-not (Test-Path $icon)) {
    & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path $bin 'MuteFlow.ps1') --export-icon $icon
}
Write-Host "OK -> $bin"
