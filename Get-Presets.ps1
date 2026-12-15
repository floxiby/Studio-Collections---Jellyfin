# Optional personal use only: verify rights to media before downloading or redistributing.
$ErrorActionPreference = 'Stop'
$dir = Join-Path $PSScriptRoot 'presets'
New-Item -ItemType Directory -Force $dir | Out-Null
$base = 'https://raw.githubusercontent.com/hebolysouza/ParticularFlix-JMSFusion/main/Resources/slider/src/images/studios'
foreach ($name in @('columbia-pictures','dc','disney','dreamworks-animation','lucasfilm-ltd','marvel-studios','netflix','paramount-pictures','pixar','universal','walt-disney-pictures','warner-bros-pictures')) { foreach ($ext in @('webp','mp4')) { $file = "$name.$ext"; $dest = Join-Path $dir $file; if (!(Test-Path $dest) -or (Get-Item $dest).Length -lt 100) { Invoke-WebRequest -Uri "$base/$file" -OutFile "$dest.tmp"; Move-Item "$dest.tmp" $dest -Force }; if ((Get-Item $dest).Length -lt 100) { throw "Invalid preset: $file" } } }