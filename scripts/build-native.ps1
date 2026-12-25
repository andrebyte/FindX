# Builds the native C# / WPF FindX.exe with the .NET Framework 4.x compiler.
# Usage:  powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-native.ps1
param(
    [string]$OutputPath = ""
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $root "FindX.exe"
}

$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $csc)) {
    $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path -LiteralPath $csc)) {
    throw ".NET Framework 4.x compiler (csc.exe) was not found. Install .NET Framework 4.8 and try again."
}

$fxDir = Split-Path -Parent $csc
$gacRoot = Join-Path $env:WINDIR "Microsoft.NET\assembly\GAC_MSIL"

function Resolve-FrameworkAssembly {
    param([Parameter(Mandatory = $true)][string]$FileName)

    $candidates = @(
        (Join-Path $fxDir "WPF\$FileName"),
        (Join-Path $fxDir $FileName)
    )
    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate) { return $candidate }
    }
    if (Test-Path -LiteralPath $gacRoot) {
        $hit = Get-ChildItem -LiteralPath $gacRoot -Recurse -Filter $FileName -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($hit) { return $hit.FullName }
    }
    throw "Required .NET Framework assembly not found: $FileName"
}

$presentationFramework = Resolve-FrameworkAssembly "PresentationFramework.dll"
$presentationCore = Resolve-FrameworkAssembly "PresentationCore.dll"
$windowsBase = Resolve-FrameworkAssembly "WindowsBase.dll"
$systemXaml = Resolve-FrameworkAssembly "System.Xaml.dll"

$brandDir = Join-Path $root "assets\brand"
$iconIco = Join-Path $brandDir "icon.ico"
$iconPng = Join-Path $brandDir "icon.png"
$logoMark = Join-Path $brandDir "logo-mark.png"
$manifest = Join-Path $root "native\FindX.manifest"

foreach ($asset in @($iconIco, $iconPng, $logoMark, $manifest)) {
    if (-not (Test-Path -LiteralPath $asset)) {
        throw "Missing build input: $asset"
    }
}

$nativeSources = Get-ChildItem -LiteralPath (Join-Path $root "native") -Filter "*.cs" -File |
    Sort-Object Name |
    ForEach-Object { $_.FullName }
if ($nativeSources.Count -eq 0) {
    throw "No native C# sources found under native/"
}
$sources = @($nativeSources)

Write-Host "Building FindX.exe (native WPF)..." -ForegroundColor Cyan

$compilerArgs = @(
    "/nologo",
    "/target:winexe",
    "/optimize+",
    "/platform:anycpu",
    "/out:$OutputPath",
    "/win32icon:$iconIco",
    "/win32manifest:$manifest",
    "/resource:$iconPng,icon.png",
    "/resource:$logoMark,logo-mark.png",
    "/r:$presentationFramework",
    "/r:$presentationCore",
    "/r:$windowsBase",
    "/r:$systemXaml",
    "/r:System.dll",
    "/r:System.Core.dll"
) + $sources

& $csc @compilerArgs
if ($LASTEXITCODE -ne 0) {
    throw "Native build failed with exit code $LASTEXITCODE"
}

$item = Get-Item -LiteralPath $OutputPath
Write-Host ("Built {0} ({1:N0} bytes)" -f $item.FullName, $item.Length) -ForegroundColor Green
