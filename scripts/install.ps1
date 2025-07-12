# Teach Language - Windows PowerShell Installation Script
# Cross-platform installer for Teach programming language on Windows

param(
    [string]$Version = "latest",
    [string]$InstallDir = "$env:USERPROFILE\.local\bin",
    [switch]$Help
)

# Configuration
$GitHubRepo = "githubnext/dsyme-swarm2"
$ProgramName = "teach"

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
    Write-Host "Teach Language Installer for Windows"
    Write-Host "===================================="
    Write-Host ""
    Write-Host "Usage: .\install.ps1 [OPTIONS]"
    Write-Host ""
    Write-Host "Options:"
    Write-Host "  -Version VERSION      Install specific version (default: latest)"
    Write-Host "  -InstallDir DIR       Install to specific directory (default: $env:USERPROFILE\.local\bin)"
    Write-Host "  -Help                 Show this help message"
    Write-Host ""
    Write-Host "Examples:"
    Write-Host "  .\install.ps1                           # Install latest version"
    Write-Host "  .\install.ps1 -Version 1.0.0            # Install version 1.0.0"
    Write-Host "  .\install.ps1 -InstallDir C:\tools       # Install to C:\tools"
    exit 0
}

# Check dependencies
function Test-Dependencies {
    $dependencies = @("curl", "tar")
    
    foreach ($dep in $dependencies) {
        if (!(Get-Command $dep -ErrorAction SilentlyContinue)) {
            Write-Error-Message "Required dependency '$dep' is not installed"
        }
    }
}

# Download and extract
function Install-Teach {
    $filename = "Teach-$Version-windows-x64.zip"
    $downloadUrl = "https://github.com/$GitHubRepo/releases/download/v$Version/$filename"
    $tempDir = [System.IO.Path]::GetTempPath() + [System.Guid]::NewGuid().ToString()
    
    Write-Info "Creating temporary directory: $tempDir"
    New-Item -ItemType Directory -Path $tempDir | Out-Null
    
    try {
        Write-Info "Downloading $filename..."
        
        # For now, since releases aren't available, we'll provide instructions
        Write-Warning "Automated download not available yet. Please build from source:"
        Write-Host "1. Clone the repository: git clone https://github.com/$GitHubRepo.git"
        Write-Host "2. Build the project: dotnet build"
        Write-Host "3. Run: dotnet run --project Teach.fsproj"
        Write-Host ""
        Write-Host "Or use the build script:"
        Write-Host "  .\scripts\build-release.sh"
        Write-Host ""
        Write-Host "For manual installation, extract the built binary to: $InstallDir"
        
        # Uncomment when releases are available:
        # $webclient = New-Object System.Net.WebClient
        # $webclient.DownloadFile($downloadUrl, "$tempDir\$filename")
        # 
        # Write-Info "Extracting $filename..."
        # Expand-Archive -Path "$tempDir\$filename" -DestinationPath $tempDir
        # 
        # # Find the extracted directory
        # $extractedDir = Get-ChildItem -Path $tempDir -Directory | Where-Object { $_.Name -like "*windows-x64*" } | Select-Object -First 1
        # 
        # if (-not $extractedDir) {
        #     Write-Error-Message "Could not find extracted directory"
        # }
        # 
        # Write-Info "Installing to $InstallDir..."
        # if (!(Test-Path $InstallDir)) {
        #     New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null
        # }
        # 
        # # Copy binary
        # Copy-Item "$extractedDir\Teach.exe" "$InstallDir\teach.exe"
        # 
        # # Copy documentation
        # $docDir = "$env:USERPROFILE\.local\share\teach"
        # if (!(Test-Path $docDir)) {
        #     New-Item -ItemType Directory -Path $docDir -Force | Out-Null
        # }
        # 
        # Copy-Item "$extractedDir\examples" "$docDir\" -Recurse
        # Copy-Item "$extractedDir\*.md" "$docDir"
        
    } finally {
        # Clean up
        if (Test-Path $tempDir) {
            Remove-Item -Path $tempDir -Recurse -Force
        }
    }
}

# Update PATH
function Update-Path {
    $currentPath = [Environment]::GetEnvironmentVariable("PATH", "User")
    
    if ($currentPath -like "*$InstallDir*") {
        Write-Info "PATH already contains $InstallDir"
        return
    }
    
    $newPath = "$InstallDir;$currentPath"
    [Environment]::SetEnvironmentVariable("PATH", $newPath, "User")
    
    Write-Success "Added $InstallDir to PATH"
    Write-Warning "Please restart your PowerShell session or run: `$env:PATH = [Environment]::GetEnvironmentVariable('PATH', 'User')"
}

# Verify installation
function Test-Installation {
    $teachCmd = "$InstallDir\teach.exe"
    
    if (Test-Path $teachCmd) {
        Write-Success "Installation verified: $teachCmd"
        Write-Info "Run 'teach --help' for usage information"
    } else {
        Write-Error-Message "Installation verification failed"
    }
}

# Main installation
function Main {
    Write-Host "Teach Language Installer for Windows" -ForegroundColor $Blue
    Write-Host "====================================="
    
    Write-Info "Detected platform: Windows x64"
    Write-Info "Version: $Version"
    Write-Info "Install directory: $InstallDir"
    
    # Check dependencies
    Test-Dependencies
    
    # Download and extract
    Install-Teach
    
    # Update PATH
    Update-Path
    
    # Verify installation
    # Test-Installation  # Uncomment when releases are available
    
    Write-Host ""
    Write-Success "Installation process completed!"
    Write-Host "Next steps:"
    Write-Host "1. Restart your PowerShell session"
    Write-Host "2. Run: teach --help"
    Write-Host "3. Try an example: teach examples/hello.teach"
}

# Run main function
Main