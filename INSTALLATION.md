# Installation Guide - Teach Programming Language

This guide provides multiple ways to install the Teach programming language on your system.

## Quick Installation

### One-Line Install (Linux/macOS)
```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

### One-Line Install (Windows PowerShell)
```powershell
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

## Package Managers

### Homebrew (macOS/Linux)
```bash
brew tap githubnext/dsyme-swarm2
brew install teach
```

### Chocolatey (Windows)
```powershell
choco install teach
```

### APT (Ubuntu/Debian)
```bash
# Add repository (when available)
sudo apt update
sudo apt install teach
```

### DNF/YUM (Fedora/RHEL/CentOS)
```bash
# Add repository (when available)
sudo dnf install teach
```

## Manual Installation

### Prerequisites
- [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) or later

### Download Pre-built Binaries

1. Go to the [releases page](https://github.com/githubnext/dsyme-swarm2/releases)
2. Download the appropriate package for your platform:
   - **Windows**: `Teach-1.0.0-windows-x64.zip`
   - **macOS (Intel)**: `Teach-1.0.0-macos-x64.tar.gz`
   - **macOS (Apple Silicon)**: `Teach-1.0.0-macos-arm64.tar.gz`
   - **Linux**: `Teach-1.0.0-linux-x64.tar.gz`

### Extract and Install

#### Linux/macOS
```bash
# Extract the archive
tar -xzf Teach-1.0.0-linux-x64.tar.gz

# Move to installation directory
sudo mv linux-x64/Teach /usr/local/bin/teach

# Make executable
sudo chmod +x /usr/local/bin/teach

# Copy examples and documentation
mkdir -p ~/.local/share/teach
cp -r linux-x64/examples ~/.local/share/teach/
cp linux-x64/*.md ~/.local/share/teach/
```

#### Windows
```powershell
# Extract the archive (using Windows Explorer or PowerShell)
Expand-Archive -Path "Teach-1.0.0-windows-x64.zip" -DestinationPath "C:\Program Files\Teach"

# Add to PATH
$env:PATH += ";C:\Program Files\Teach\windows-x64"

# Make permanent (optional)
[Environment]::SetEnvironmentVariable("PATH", $env:PATH, "User")
```

## Build from Source

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Git

### Build Steps
```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Build the project
# Note: Test project configuration is currently being updated (see issue #78)
dotnet build src/Teach.fsproj

# Run tests (optional, once test project is configured)
# dotnet test

# Create release binaries
./scripts/build-release.sh

# Install globally (optional)
sudo cp release/linux-x64/Teach /usr/local/bin/teach
```

## Docker Installation

### Run with Docker
```bash
# Pull the image
docker pull teach-lang:latest

# Run interactively
docker run -it --rm teach-lang:latest --interactive

# Run a program
docker run -it --rm -v $(pwd):/workspace teach-lang:latest /workspace/myprogram.teach
```

### Build Docker Image
```bash
# Build the image
docker build -t teach-lang:latest .

# Run with docker-compose
docker-compose up teach
```

## Verification

After installation, verify that Teach is working correctly:

```bash
# Check version
teach --help

# Run an example program
teach examples/hello.teach

# Start interactive mode
teach --interactive
```

You should see output similar to:
```
Teach Programming Language v1.0.0
Usage: teach [OPTIONS] [FILE]
...
```

## Troubleshooting

### Common Issues

#### "teach: command not found"
- Make sure the installation directory is in your PATH
- Restart your terminal or run `source ~/.bashrc` (Linux/macOS)
- Run `refreshenv` (Windows with Chocolatey)

#### ".NET runtime not found"
- Install .NET 8.0 Runtime from [Microsoft's website](https://dotnet.microsoft.com/download/dotnet/8.0)
- Ensure the runtime is in your PATH

#### Permission denied errors
- Make sure the binary is executable: `chmod +x /path/to/teach`
- Check that you have write permissions to the installation directory

### Getting Help

1. Check the [documentation](README.md)
2. View built-in help: `teach --help`
3. Report issues on [GitHub](https://github.com/githubnext/dsyme-swarm2/issues)

## Uninstallation

### Using Package Managers
```bash
# Homebrew
brew uninstall teach

# Chocolatey
choco uninstall teach

# APT
sudo apt remove teach

# DNF/YUM
sudo dnf remove teach
```

### Manual Uninstallation
```bash
# Linux/macOS
./scripts/uninstall.sh

# Windows
.\scripts\uninstall.ps1
```

### Docker
```bash
# Remove the image
docker rmi teach-lang:latest

# Remove all containers
docker container prune
```

## Update

### Using Package Managers
```bash
# Homebrew
brew update && brew upgrade teach

# Chocolatey
choco upgrade teach

# APT
sudo apt update && sudo apt upgrade teach
```

### Manual Update
1. Download the latest release
2. Follow the installation steps above
3. The new version will replace the old one

## System Requirements

### Minimum Requirements
- **OS**: Windows 10, macOS 10.15, or Linux (Ubuntu 18.04+, RHEL 8+, etc.)
- **Architecture**: x64 (Intel/AMD), ARM64 (Apple Silicon)
- **Memory**: 512 MB RAM
- **Storage**: 50 MB available space
- **Runtime**: .NET 8.0 Runtime

### Recommended Requirements
- **Memory**: 1 GB RAM
- **Storage**: 100 MB available space
- **Terminal**: Modern terminal with Unicode support

## Platform-Specific Notes

### macOS
- On macOS Catalina and later, you may need to allow the app in Security & Privacy settings
- Use Homebrew for the easiest installation experience

### Windows
- Windows PowerShell 5.1 or later is recommended
- Windows Terminal provides the best experience
- Use Chocolatey for the easiest installation experience

### Linux
- Most distributions are supported
- Ensure you have the latest .NET 8.0 runtime
- Some distributions may require additional packages

## Development Installation

If you're planning to contribute to the project or need the latest development version:

```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Install development dependencies
dotnet restore

# Build in development mode
dotnet build

# Run tests
dotnet test

# Run the interpreter
dotnet run --project src/Teach.fsproj -- --help
```

For more development information, see [BUILD.md](BUILD.md).