#!/usr/bin/env pwsh
# Build and pack LoLHelperCS into a single executable

$ErrorActionPreference = "Stop"

Write-Host "=== Building AOT Release ===" -ForegroundColor Cyan
dotnet publish -c Release -r win-x64

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

$publishDir = ".\bin\Release\net10.0\win-x64\publish"
$outputExe = ".\bin\Release\LoLHelper.exe"

Write-Host "`n=== Packing into single executable ===" -ForegroundColor Cyan
warp-packer --arch windows-x64 --input_dir $publishDir --exec LoLHelperCS.exe --output $outputExe

if ($LASTEXITCODE -ne 0) {
    Write-Host "Packing failed!" -ForegroundColor Red
    exit 1
}

$fileInfo = Get-Item $outputExe
Write-Host "`n=== Done ===" -ForegroundColor Green
Write-Host "Output: $outputExe"
Write-Host "Size: $([math]::Round($fileInfo.Length/1MB, 2)) MB"
