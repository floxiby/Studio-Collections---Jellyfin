param([string]$Repository = 'https://github.com/floxiby/Studio-Collections---Jellyfin.git')
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$work = Join-Path $env:TEMP ('StudioCollections-push-' + [guid]::NewGuid().ToString('N'))
try {
  git clone $Repository $work
  if ($LASTEXITCODE -ne 0) { throw 'git clone failed' }
  $files = @('Plugin.cs','Integration.cs','Maintenance.cs','StudiosController.cs','studio.js','injector.js','config.html','StudioCollections.csproj','meta.json','icon.png','thumb.png','README.md','README.fr.md','CHANGELOG.md','LICENSE','SECURITY-REVIEW.md','Get-Presets.ps1','Publish-Repository.ps1','RELEASING.md','.gitignore')
  foreach($file in $files){ Copy-Item (Join-Path $root $file) (Join-Path $work $file) -Force }
  $wf = Join-Path $work '.github/workflows'; New-Item -Path $wf -ItemType Directory -Force | Out-Null
  Copy-Item (Join-Path $root '.github/workflows/build.yml') $wf -Force
  Push-Location $work
  try {
    git add .
    git commit -m 'Prepare Studio Collections 1.0.0 source and documentation'
    if ($LASTEXITCODE -ne 0) { throw 'git commit failed: configure git user.name and user.email' }
    git push origin main
    if ($LASTEXITCODE -ne 0) { throw 'git push failed: verify GitHub credentials and main permissions' }
  } finally { Pop-Location }
  Write-Host 'Source code successfully pushed to GitHub.'
} finally { if (Test-Path $work) { Remove-Item $work -Recurse -Force } }