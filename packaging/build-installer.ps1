$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $repoRoot 'publish\win-x64'
$issFile = Join-Path $PSScriptRoot 'NotchX.iss'
$outputDir = Join-Path $repoRoot 'installer-out'

if (-not (Test-Path (Join-Path $publishDir 'NotchX.exe'))) {
    throw "Self-contained x64 publish output not found at $publishDir. Run dotnet publish first."
}

$compilerCandidates = @(
    (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
)
$compiler = $compilerCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $compiler) {
    throw 'Inno Setup 6 compiler (ISCC.exe) is not installed on this runner.'
}

New-Item -ItemType Directory -Force -Path $outputDir | Out-Null
& $compiler "/O$outputDir" $issFile
if ($LASTEXITCODE -ne 0) {
    throw "Inno Setup failed with exit code $LASTEXITCODE."
}

$coreSetup = Join-Path $outputDir 'NotchX-CoreSetup.exe'
if (-not (Test-Path $coreSetup)) {
    throw "Inno Setup did not create the core installer at $coreSetup."
}

$bootstrapper = Join-Path $PSScriptRoot 'bootstrapper\NotchX.Setup.csproj'
& dotnet publish $bootstrapper -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    "-p:CoreSetupExe=$coreSetup" -o $outputDir
if ($LASTEXITCODE -ne 0) {
    throw "Silent setup launcher publish failed with exit code $LASTEXITCODE."
}
