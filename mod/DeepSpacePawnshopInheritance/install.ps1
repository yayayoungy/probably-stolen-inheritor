# Builds the mod (Release) and installs it as a local mod in the game's Mods folder.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen',
    [string]$Dotnet = 'E:\opencode\tools\dotnet\dotnet.exe',
    [switch]$SkipBuild
)
$ErrorActionPreference = 'Stop'
$proj = $PSScriptRoot
$pkg = Join-Path $proj 'package'
$dll = Join-Path $proj 'bin\Release\netstandard2.1\DeepSpacePawnshopInheritance.dll'
$dst = Join-Path $GameDir 'Mods\DeepSpacePawnshopInheritance'

if (-not $SkipBuild) {
    $env:DOTNET_ROOT = Split-Path -Parent $Dotnet
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    $env:DOTNET_NOLOGO = '1'
    & $Dotnet build (Join-Path $proj 'DeepSpacePawnshopInheritance.csproj') -c Release "-p:GameDir=$GameDir" | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed ($LASTEXITCODE)" }
}
if (-not (Test-Path $dll)) { throw "Built DLL not found: $dll" }

if (Test-Path $dst) { Remove-Item -Recurse -Force $dst }
New-Item -ItemType Directory -Force -Path $dst | Out-Null
Copy-Item -Path (Join-Path $pkg '*') -Destination $dst -Recurse -Force
Copy-Item -Path $dll -Destination (Join-Path $dst 'DeepSpacePawnshopInheritance.dll') -Force

Write-Output "Installed to: $dst"
Get-ChildItem $dst -Recurse -File | ForEach-Object { "  {0,8}  {1}" -f $_.Length, $_.FullName.Substring($dst.Length + 1) }
