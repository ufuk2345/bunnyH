$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = Join-Path $env:USERPROFILE 'AppData\Local\Programs\Inno Setup 6\ISCC.exe'
if (!(Test-Path $compiler)) {$compiler = 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'}
& ./Desktop/Icon.ps1
node Desktop/export.js
if ($LASTEXITCODE) {throw 'Asset build failed'}
dotnet publish Desktop -c Release -o .\build\app
if ($LASTEXITCODE) {throw 'Publish failed'}
Copy-Item OYNA.txt build/app/OYNA.txt -Force
& $compiler /Q BunnyH.iss
if ($LASTEXITCODE) {throw 'Setup failed'}

