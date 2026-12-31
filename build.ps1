[CmdletBinding()]
param([string]$SptPath)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$project = Join-Path $root 'QuickMeds.csproj'
$dist = Join-Path $root 'dist'
$stage = Join-Path $dist '_stage'
$zip = Join-Path $dist 'BlackHawk-QuickMeds-SPT-5.0.1-v2.0.0.zip'
$standaloneDll = Join-Path $dist 'QuickMeds.dll'

Write-Host 'BlackHawk QuickMeds - SPT 5.0.1 v2.0.0' -ForegroundColor Cyan
Write-Host 'This script compiles against your own SPT 5 interop files; it does not install into SPT.'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK 10 was not found. Install the .NET 10 SDK to build QuickMeds.'
}
$sdkVersion = (& dotnet --version).Trim()
if ($LASTEXITCODE -ne 0 -or $sdkVersion -notmatch '^10\.') {
    throw "QuickMeds SPT 5 requires .NET SDK 10. Detected: $sdkVersion"
}

while ([string]::IsNullOrWhiteSpace($SptPath)) {
    $SptPath = Read-Host 'Enter the SPT 5.0.1 folder (contains EscapeFromTarkov.exe)'
}
$SptPath = [IO.Path]::GetFullPath($SptPath.Trim().Trim('"'))
$be = Join-Path $SptPath 'BepInEx'
$interop = Join-Path $be 'interop'

$required = @(
    (Join-Path $SptPath 'EscapeFromTarkov.exe'),
    (Join-Path $be 'core\BepInEx.Core.dll'),
    (Join-Path $be 'core\BepInEx.Unity.IL2CPP.dll'),
    (Join-Path $be 'core\BepInEx.Unity.Common.dll'),
    (Join-Path $be 'core\Il2CppInterop.Runtime.dll'),
    (Join-Path $be 'core\Il2CppInterop.Common.dll'),
    (Join-Path $be 'core\0Harmony.dll'),
    (Join-Path $be 'plugins\sptushonka\SPTushonka.Reflection.dll'),
    (Join-Path $interop 'Assembly-CSharp.dll')
)
$missing = @($required | Where-Object { -not (Test-Path $_) })
if ($missing.Count -gt 0) {
    $missing | ForEach-Object { Write-Host "Missing: $_" -ForegroundColor Red }
    throw 'Build stopped. Launch SPT 5.0.1 once so BepInEx can generate its interop assemblies.'
}

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Force -Path $dist | Out-Null
& dotnet build $project -c Release "-p:SPTPath=$SptPath"
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed ($LASTEXITCODE). Do not install this build." }

$dll = Join-Path $root 'bin\Release\QuickMeds.dll'
if (-not (Test-Path $dll)) { throw "Build output not found: $dll" }
Copy-Item $dll $standaloneDll -Force

$packageDir = Join-Path $stage 'BepInEx\plugins\QuickMeds'
New-Item -ItemType Directory -Force -Path $packageDir | Out-Null
Copy-Item $dll (Join-Path $packageDir 'QuickMeds.dll') -Force

$gameVersion = (Get-Item (Join-Path $SptPath 'EscapeFromTarkov.exe')).VersionInfo.FileVersion
$dllHash = (Get-FileHash $dll -Algorithm SHA256).Hash
$assemblyHash = (Get-FileHash (Join-Path $interop 'Assembly-CSharp.dll') -Algorithm SHA256).Hash
$info = @(
    'BlackHawk QuickMeds v2.0.0 - SPT 5.0.1',
    "Built UTC: $([DateTime]::UtcNow.ToString('yyyy-MM-ddTHH:mm:ssZ'))",
    "dotnet SDK: $sdkVersion",
    "EscapeFromTarkov.exe FileVersion: $gameVersion",
    "QuickMeds.dll SHA256: $dllHash",
    "Assembly-CSharp.dll SHA256: $assemblyHash"
)
$info | Set-Content -Path (Join-Path $dist 'BUILD-INFO.txt') -Encoding UTF8

# Windows PowerShell 5.1 does not always load the base compression assembly
# automatically when only the FileSystem assembly is requested.
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip,[System.IO.Compression.ZipArchiveMode]::Create)
try {
    $entry = $archive.CreateEntry('BepInEx/plugins/QuickMeds/QuickMeds.dll',[System.IO.Compression.CompressionLevel]::Optimal)
    $input = [IO.File]::OpenRead((Join-Path $packageDir 'QuickMeds.dll'))
    $output = $entry.Open()
    try { $input.CopyTo($output) }
    finally { $output.Dispose(); $input.Dispose() }
}
finally { $archive.Dispose() }

Remove-Item $stage -Recurse -Force
Write-Host ''
Write-Host 'Build/package created:' -ForegroundColor Green
Write-Host "  $standaloneDll"
Write-Host "  $zip"
Write-Host "  $(Join-Path $dist 'BUILD-INFO.txt')"
Write-Host "SHA256: $dllHash"
Write-Host 'Nothing was copied into your SPT installation.'
