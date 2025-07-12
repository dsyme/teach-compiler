# Teach Language - Chocolatey Uninstall Script

$ErrorActionPreference = 'Stop'

$packageName = 'teach'
$toolsDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"

# Remove the shim
Uninstall-BinFile -Name "teach"

# Remove the executable
$shimPath = Join-Path $toolsDir "teach.exe"
if (Test-Path $shimPath) {
    Remove-Item $shimPath -Force
}

# Ask user if they want to remove documentation and examples
$docPath = Join-Path $env:USERPROFILE "Documents\Teach"
if (Test-Path $docPath) {
    $response = Read-Host "Do you want to remove documentation and examples from $docPath? (y/N)"
    if ($response -eq 'y' -or $response -eq 'Y') {
        Remove-Item $docPath -Recurse -Force
        Write-Host "Documentation and examples removed from $docPath" -ForegroundColor Green
    } else {
        Write-Host "Documentation and examples preserved at $docPath" -ForegroundColor Yellow
    }
}

Write-Host "Teach programming language has been uninstalled successfully!" -ForegroundColor Green