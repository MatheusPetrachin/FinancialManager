$ErrorActionPreference = 'Stop'

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$outputDirectory = Join-Path $repositoryRoot 'artifacts\FinancialManager'

dotnet tool restore
dotnet test (Join-Path $repositoryRoot 'FinancialManager.slnx') -c Release
dotnet publish (Join-Path $repositoryRoot 'src\FinancialManager.Desktop\FinancialManager.Desktop.csproj') `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $outputDirectory

Write-Host "Aplicação publicada em $outputDirectory"
