# Teach Language - Chocolatey Install Script

$ErrorActionPreference = 'Stop'

$packageName = 'teach'
$toolsDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
$url64 = 'https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/Teach-1.0.0-windows-x64.zip'
$checksum64 = 'a4cae2d87cce4f19f7858b308a361c99e223cbee014eb7c9f33323bdcc25ddd9'
$checksumType64 = 'sha256'

$packageArgs = @{
    packageName    = $packageName
    unzipLocation  = $toolsDir
    fileType       = 'zip'
    url64bit       = $url64
    checksum64     = $checksum64
    checksumType64 = $checksumType64
    validExitCodes = @(0)
}

# Download and extract
Install-ChocolateyZipPackage @packageArgs

# Find the extracted directory
$extractedDir = Get-ChildItem -Path $toolsDir -Directory | Where-Object { $_.Name -like "*windows-x64*" } | Select-Object -First 1

if (-not $extractedDir) {
    throw "Could not find extracted directory in $toolsDir"
}

# Create a shim for the executable
$exePath = Join-Path $extractedDir.FullName "Teach.exe"
$shimPath = Join-Path $toolsDir "teach.exe"

# Copy the executable to tools directory for easy access
Copy-Item $exePath $shimPath -Force

# Install the shim
Install-BinFile -Name "teach" -Path $shimPath

# Copy examples and documentation to a user-accessible location
$docPath = Join-Path $env:USERPROFILE "Documents\Teach"
if (-not (Test-Path $docPath)) {
    New-Item -ItemType Directory -Path $docPath -Force | Out-Null
}

$examplesSource = Join-Path $extractedDir.FullName "examples"
$examplesDest = Join-Path $docPath "examples"
if (Test-Path $examplesSource) {
    Copy-Item $examplesSource $examplesDest -Recurse -Force
}

# Copy documentation
$docs = @("README.md", "SPECIFICATION.md", "BUILD.md")
foreach ($doc in $docs) {
    $docSource = Join-Path $extractedDir.FullName $doc
    if (Test-Path $docSource) {
        Copy-Item $docSource $docPath -Force
    }
}

# Success message
Write-Host "Teach programming language has been installed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "To get started:" -ForegroundColor Yellow
Write-Host "  1. Run an example: teach `"$examplesDest\hello.teach`"" -ForegroundColor White
Write-Host "  2. Start interactive mode: teach --interactive" -ForegroundColor White
Write-Host "  3. View help: teach --help" -ForegroundColor White
Write-Host ""
Write-Host "Documentation and examples are available at:" -ForegroundColor Yellow
Write-Host "  $docPath" -ForegroundColor White