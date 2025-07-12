# Teach Language Distribution Guide

This document describes the various ways to install and distribute the Teach programming language.

## Installation Methods

### 1. Quick Install (Recommended)

#### Unix/Linux/macOS
```bash
curl -fsSL https://github.com/githubnext/dsyme-swarm2/raw/main/scripts/install.sh | bash
```

#### Windows (PowerShell)
```powershell
iwr https://github.com/githubnext/dsyme-swarm2/raw/main/scripts/install.ps1 | iex
```

### 2. Package Managers

#### Homebrew (macOS/Linux)
```bash
brew tap githubnext/tap
brew install teach
```

#### Chocolatey (Windows)
```powershell
choco install teach
```

#### Snap (Linux)
```bash
sudo snap install teach
```

### 3. Docker

#### Run directly
```bash
docker run -it --rm teach-lang/teach --help
```

#### Run with file
```bash
docker run -it --rm -v $(pwd):/workspace teach-lang/teach /workspace/program.teach
```

#### Interactive mode
```bash
docker run -it --rm teach-lang/teach --interactive
```

### 4. Binary Downloads

Download pre-built binaries from the [releases page](https://github.com/githubnext/dsyme-swarm2/releases):

- **Windows**: `teach-windows-x64.zip`
- **macOS**: `teach-macos-x64.tar.gz` or `teach-macos-arm64.tar.gz`
- **Linux**: `teach-linux-x64.tar.gz` or `teach-linux-arm64.tar.gz`

### 5. Build from Source

Requirements:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- Git

```bash
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2
dotnet build -c Release
dotnet publish -c Release -o publish
```

## Platform Support

| Platform | Architecture | Status |
|----------|-------------|---------|
| Windows  | x64         | ✅ Supported |
| Windows  | ARM64       | 🔄 Coming Soon |
| macOS    | x64         | ✅ Supported |
| macOS    | ARM64       | ✅ Supported |
| Linux    | x64         | ✅ Supported |
| Linux    | ARM64       | ✅ Supported |

## Distribution Channels

### Official Releases
- **GitHub Releases**: Primary distribution channel
- **Docker Hub**: `teach-lang/teach`
- **Package Registries**: Homebrew, Chocolatey, Snap Store

## System Requirements

### Minimum Requirements
- **OS**: Windows 10, macOS 10.14, Ubuntu 18.04 (or equivalent)
- **Memory**: 512 MB RAM
- **Storage**: 100 MB available space
- **Network**: Internet connection for installation

### Recommended Requirements
- **OS**: Latest version of supported OS
- **Memory**: 1 GB RAM
- **Storage**: 1 GB available space
- **Network**: Broadband connection

## Installation Verification

After installation, verify Teach is working:

```bash
# Check version
teach --version

# Run help
teach --help

# Test with sample program
echo 'print("Hello, World!");' > hello.teach
teach hello.teach

# Try interactive mode
teach --interactive
```

## License

The Teach programming language is distributed under the [MIT License](LICENSE).