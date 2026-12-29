# Publishes the version that VERSION says: checks what is needed and tags main, where every change already came by a pull request.
# GitHub Actions does the rest (.github/workflows/vitra.yml), and the installed copies update by themselves.
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot; Push-Location $repo
try {
    $v = (Get-Content VERSION -Raw).Trim()
    if ($v -notmatch '^\d+\.\d+\.\d+$') { throw "VERSION: $v" }
    foreach ($l in 'en', 'pt-BR') { if (-not (Test-Path "notes\$v.$l.md")) { throw "Write what is new in notes\$v.$l.md" } }
    if (git status --porcelain) { throw 'There are changes that were not committed.' }
    git fetch --quiet --tags origin; if ($LASTEXITCODE) { throw 'git fetch' }
    if (git tag --list "v$v") { throw "v$v already exists: change VERSION." }
    if ((git rev-parse HEAD) -ne (git rev-parse origin/main)) { throw 'A version comes out of main, as it is on GitHub: git switch main; git pull' }
    git tag "v$v"; git push origin "v$v"; if ($LASTEXITCODE) { throw 'git push' }
    "v$v is on its way: gh run watch"
}
finally { Pop-Location }
