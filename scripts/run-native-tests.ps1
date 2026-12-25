# Compiles and runs the dependency-free tests for the native search engine and helpers.
# Usage:  powershell -NoProfile -ExecutionPolicy Bypass -File scripts\run-native-tests.ps1
param()

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $csc)) {
    $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path -LiteralPath $csc)) {
    throw ".NET Framework 4.x compiler (csc.exe) was not found. Install .NET Framework 4.8 and try again."
}

$testDir = Join-Path $root "tests\native"
$binDir = Join-Path $testDir "bin"
$testExe = Join-Path $binDir "SearchEngineTests.exe"
New-Item -ItemType Directory -Force -Path $binDir | Out-Null

$sources = @(
    (Join-Path $root "native\Models.cs"),
    (Join-Path $root "native\SearchEngine.cs"),
    (Join-Path $root "native\Localization.cs"),
    (Join-Path $testDir "SearchEngineTests.cs")
)
foreach ($src in $sources) {
    if (-not (Test-Path -LiteralPath $src)) {
        throw "Missing test source: $src"
    }
}

Write-Host "Building native tests..." -ForegroundColor Cyan
& $csc /nologo /target:exe /optimize+ "/out:$testExe" /r:System.dll /r:System.Core.dll @sources
if ($LASTEXITCODE -ne 0) {
    throw "Test build failed with exit code $LASTEXITCODE"
}

Write-Host "Running native tests..." -ForegroundColor Cyan
& $testExe
if ($LASTEXITCODE -ne 0) {
    throw "Native tests failed with exit code $LASTEXITCODE"
}
Write-Host "Native tests passed." -ForegroundColor Green
