# Publishes the version that VERSION says: checks what is needed, puts main on this commit and sends the tag.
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
    git merge-base --is-ancestor origin/main HEAD; if ($LASTEXITCODE) { throw 'main has something that is not here: bring it first.' }
    git push origin HEAD:main; if ($LASTEXITCODE) { throw 'git push' }
    git tag "v$v"; git push origin "v$v"; if ($LASTEXITCODE) { throw 'git push' }
    "v$v is on its way: gh run watch"
}
finally { Pop-Location }
