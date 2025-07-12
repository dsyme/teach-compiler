# Teach Language - Windows PowerShell Uninstall Script
# Removes Teach programming language from Windows systems

param(
    [string]$InstallDir = "$env:USERPROFILE\.local\bin",
    [switch]$Help
)

# Configuration
$ProgramName = "teach"
$DocDir = "$env:USERPROFILE\.local\share\teach"

# Colors for output
$Red = "Red"
$Green = "Green"
$Yellow = "Yellow"
$Blue = "Blue"

# Functions
function Write-Error-Message {
    param([string]$Message)
    Write-Host "Error: $Message" -ForegroundColor $Red
    exit 1
}

function Write-Info {
    param([string]$Message)
    Write-Host "Info: $Message" -ForegroundColor $Blue
}

function Write-Success {
    param([string]$Message)
    Write-Host "Success: $Message" -ForegroundColor $Green
}

function Write-Warning {
    param([string]$Message)
    Write-Host "Warning: $Message" -ForegroundColor $Yellow
}

# Show help
if ($Help) {
    Write-Host "Teach Language Uninstaller for Windows"
    Write-Host "======================================"
    Write-Host ""
    Write-Host "Usage: .\uninstall.ps1 [OPTIONS]"
    Write-Host ""
    Write-Host "Options:"
    Write-Host "  -InstallDir DIR       Remove from specific directory (default: $env:USERPROFILE\.local\bin)"
    Write-Host "  -Help                 Show this help message"
    Write-Host ""
    Write-Host "This script will remove:"
    Write-Host "  - The teach binary from $InstallDir"
    Write-Host "  - Documentation from $DocDir"
    Write-Host "  - PATH modifications from user environment"
    Write-Host "  - Empty directories (if applicable)"
    Write-Host ""
    Write-Host "The script will create backups of modified configurations."
    exit 0
}

# Remove binary
function Remove-Binary {
    $binaryPath = "$InstallDir\$ProgramName.exe"
    
    if (Test-Path $binaryPath) {
        Write-Info "Removing binary: $binaryPath"
        Remove-Item $binaryPath -Force
        Write-Success "Binary removed successfully"
    } else {
        Write-Info "Binary not found at $binaryPath"
    }
}

# Remove documentation
function Remove-Documentation {
    if (Test-Path $DocDir) {
        Write-Info "Removing documentation: $DocDir"
        Remove-Item $DocDir -Recurse -Force
        Write-Success "Documentation removed successfully"
    } else {
        Write-Info "Documentation directory not found at $DocDir"
    }
}

# Remove from PATH
function Remove-FromPath {
    $currentPath = [Environment]::GetEnvironmentVariable("PATH", "User")
    
    if ($currentPath -like "*$InstallDir*") {
        Write-Info "Removing PATH modification from user environment"
        
        # Create backup
        $backupPath = "$env:TEMP\teach-path-backup.txt"
        $currentPath | Out-File -FilePath $backupPath -Encoding UTF8
        Write-Warning "PATH backup created: $backupPath"
        
        # Remove the install directory from PATH
        $pathItems = $currentPath -split ";"
        $newPath = ($pathItems | Where-Object { $_ -ne $InstallDir }) -join ";"
        
        [Environment]::SetEnvironmentVariable("PATH", $newPath, "User")
        Write-Success "PATH modification removed from user environment"
    } else {
        Write-Info "No PATH modifications found in user environment"
    }
}

# Clean up empty directories
function Remove-EmptyDirectories {
    # Remove .local\bin if it's empty
    if ((Test-Path $InstallDir) -and ((Get-ChildItem $InstallDir).Count -eq 0)) {
        Write-Info "Removing empty directory: $InstallDir"
        Remove-Item $InstallDir
    }
    
    # Remove .local\share if it's empty
    $shareDir = "$env:USERPROFILE\.local\share"
    if ((Test-Path $shareDir) -and ((Get-ChildItem $shareDir).Count -eq 0)) {
        Write-Info "Removing empty directory: $shareDir"
        Remove-Item $shareDir
    }
    
    # Remove .local if it's empty
    $localDir = "$env:USERPROFILE\.local"
    if ((Test-Path $localDir) -and ((Get-ChildItem $localDir).Count -eq 0)) {
        Write-Info "Removing empty directory: $localDir"
        Remove-Item $localDir
    }
}

# Verify removal
function Test-Removal {
    $binaryPath = "$InstallDir\$ProgramName.exe"
    
    if (Test-Path $binaryPath) {
        Write-Error-Message "Uninstall verification failed: $binaryPath still exists"
    }
    
    if (Test-Path $DocDir) {
        Write-Error-Message "Uninstall verification failed: $DocDir still exists"
    }
    
    Write-Success "Uninstall verification passed"
}

# Main uninstall function
function Main {
    Write-Host "Teach Language Uninstaller for Windows" -ForegroundColor $Blue
    Write-Host "======================================"
    
    # Confirm uninstall
    Write-Host "This will remove Teach language from your system." -ForegroundColor $Yellow
    Write-Host "Files to be removed:"
    Write-Host "  - Binary: $InstallDir\$ProgramName.exe"
    Write-Host "  - Documentation: $DocDir"
    Write-Host "  - PATH modifications from user environment"
    Write-Host ""
    
    $confirmation = Read-Host "Are you sure you want to continue? (y/N)"
    
    if ($confirmation -ne "y" -and $confirmation -ne "Y") {
        Write-Info "Uninstall cancelled by user"
        exit 0
    }
    
    # Perform uninstall
    Remove-Binary
    Remove-Documentation
    Remove-FromPath
    Remove-EmptyDirectories
    Test-Removal
    
    Write-Host ""
    Write-Success "Teach language has been successfully uninstalled!"
    Write-Host "Next steps:"
    Write-Host "1. Restart your PowerShell session"
    Write-Host "2. PATH backup is available at: $env:TEMP\teach-path-backup.txt"
    Write-Host "3. You can remove the backup file manually if desired"
}

# Run main function
Main