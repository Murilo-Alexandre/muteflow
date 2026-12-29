# Makes dist\Vitra-<version>.zip: the built app with its installer, the mods' files and the licenses.
param([Parameter(Mandatory)][string]$Version)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot; $dir = Join-Path $repo "dist\Vitra-$Version"; $zip = "$dir.zip"
& "$repo\app\build.ps1"
if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }; if (Test-Path $zip) { Remove-Item $zip -Force }
New-Item -ItemType Directory "$dir\mods" -Force | Out-Null
Copy-Item "$repo\app\bin" $dir -Recurse
Copy-Item "$repo\app\install.ps1", "$repo\app\uninstall.ps1", "$repo\LICENSE", "$repo\CREDITS.md", "$repo\README.md", "$repo\README.pt-BR.md" $dir
Copy-Item "$repo\mods\*.wh.cpp" "$dir\mods"
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($dir, $zip, 'Optimal', $true)
"$zip  $([Math]::Round((Get-Item $zip).Length / 1MB, 1)) MB  SHA256 $((Get-FileHash $zip).Hash)"
