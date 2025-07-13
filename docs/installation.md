---
layout: default
title: "Installation Guide"
description: "Complete installation instructions for the Teach programming language"
---

# Installation Guide

This guide will help you install the Teach programming language on your system. Choose the installation method that works best for you!

<div class="callout info">
<strong>🚀 Quick Start:</strong> For most users, we recommend the quick install script. It's the fastest way to get Teach up and running!
</div>

## System Requirements

Before installing, make sure your system meets these requirements:

- **Operating System**: Windows 10+, macOS 10.14+, or Linux (Ubuntu 18.04+, CentOS 7+)
- **Memory**: 256MB RAM minimum
- **Storage**: 50MB available disk space
- **Network**: Internet connection for download

## Installation Methods

### 🚀 Quick Install (Recommended)

The quickest way to install Teach is using our installation scripts:

<div class="interactive-example">
<h4>🎯 Linux/macOS Quick Install</h4>

```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

<div class="callout success">
<strong>✅ What this does:</strong>
<ul>
<li>Downloads the latest Teach release</li>
<li>Installs to /usr/local/bin (may require sudo)</li>
<li>Adds Teach to your PATH</li>
<li>Verifies installation</li>
</ul>
</div>

<button class="try-it-button" onclick="alert('💡 Copy the command and run it in your terminal')">
    🚀 Copy Command
</button>
</div>

<div class="interactive-example">
<h4>🎯 Windows Quick Install</h4>

```powershell
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

<div class="callout success">
<strong>✅ What this does:</strong>
<ul>
<li>Downloads the latest Teach release</li>
<li>Installs to %PROGRAMFILES%\Teach</li>
<li>Adds Teach to your PATH</li>
<li>Verifies installation</li>
</ul>
</div>

<button class="try-it-button" onclick="alert('💡 Open PowerShell as Administrator and run the command')">
    🚀 Copy Command
</button>
</div>

### 📦 Package Managers

For users who prefer package managers:

#### Homebrew (macOS/Linux)
```bash
brew tap githubnext/teach
brew install teach
```

#### Chocolatey (Windows)
```powershell
choco install teach
```

#### APT (Ubuntu/Debian)
```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/packaging/debian/install.sh | bash
sudo apt update
sudo apt install teach
```

<div class="callout warning">
<strong>⚠️ Note:</strong> Package manager installations may not have the latest version immediately. For the newest features, use the quick install method.
</div>

### 💾 Manual Installation

For advanced users or if automatic installation fails:

1. **Download the latest release** from [GitHub Releases](https://github.com/githubnext/dsyme-swarm2/releases)
2. **Extract the archive** to your preferred location
3. **Add to PATH** (optional but recommended)
4. **Verify installation** by running `teach --version`

<div class="callout info">
<strong>💡 PATH Setup:</strong>
<ul>
<li><strong>Linux/macOS:</strong> Add to ~/.bashrc or ~/.zshrc: export PATH="/path/to/teach:$PATH"</li>
<li><strong>Windows:</strong> Add to System Environment Variables through Control Panel</li>
</ul>
</div>

## Verification

After installation, verify that Teach is working correctly:

<div class="interactive-example">
<h4>🎯 Verify Installation</h4>

```bash
# Check version
teach --version

# Show help
teach --help

# Test with a simple program
echo 'function main() { print("Hello, Teach!"); } main();' > test.teach
teach test.teach
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>$ teach --version
Teach Programming Language v1.0.0

$ teach test.teach
Hello, Teach!</pre>
</div>
</div>

## Platform-Specific Instructions

### 🐧 Linux

**Ubuntu/Debian:**
```bash
# Quick install
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash

# Or using package manager
sudo apt update
sudo apt install curl
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/packaging/debian/install.sh | bash
```

**CentOS/RHEL/Fedora:**
```bash
# Quick install
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash

# Or manual installation
sudo yum install curl  # or dnf install curl
# Then follow manual installation steps
```

### 🍎 macOS

**Homebrew (Recommended):**
```bash
brew tap githubnext/teach
brew install teach
```

**Manual Installation:**
```bash
# Quick install
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash

# Or download and install manually
curl -L https://github.com/githubnext/dsyme-swarm2/releases/latest/download/teach-macos.tar.gz | tar -xz
sudo mv teach /usr/local/bin/
```

### 🪟 Windows

**Chocolatey (Recommended):**
```powershell
choco install teach
```

**PowerShell Quick Install:**
```powershell
# Run as Administrator
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

**Manual Installation:**
1. Download `teach-windows.zip` from [releases](https://github.com/githubnext/dsyme-swarm2/releases)
2. Extract to `C:\Program Files\Teach\`
3. Add `C:\Program Files\Teach\` to your PATH

## Development Environment Setup

### Text Editors

Teach works with any text editor, but these have good support:

- **VS Code**: Install the "Teach Language" extension
- **Sublime Text**: Syntax highlighting available
- **Vim/Neovim**: Syntax files included
- **Emacs**: Teach mode available

### IDE Features

For the best development experience:

- **Syntax Highlighting**: Available for most editors
- **Auto-completion**: Coming soon for VS Code
- **Error Checking**: Built into the Teach compiler
- **Debugging**: Use `teach --debug` for verbose output

## Troubleshooting

### Common Issues

<div class="callout danger">
<strong>❌ Command not found: teach</strong>
<ul>
<li>Check that Teach is in your PATH</li>
<li>Restart your terminal/command prompt</li>
<li>On Windows, restart as Administrator</li>
</ul>
</div>

<div class="callout danger">
<strong>❌ Permission denied</strong>
<ul>
<li>On Linux/macOS, try with sudo: sudo bash install.sh</li>
<li>On Windows, run PowerShell as Administrator</li>
<li>Check file permissions: chmod +x teach</li>
</ul>
</div>

<div class="callout danger">
<strong>❌ Network/Download errors</strong>
<ul>
<li>Check your internet connection</li>
<li>Try the manual installation method</li>
<li>Check firewall/proxy settings</li>
</ul>
</div>

### Getting Help

If you encounter issues:

1. **Check the [GitHub Issues](https://github.com/githubnext/dsyme-swarm2/issues)** for known problems
2. **Search existing issues** - your problem might already be solved
3. **Create a new issue** with:
   - Your operating system and version
   - Installation method attempted
   - Complete error messages
   - Steps to reproduce

## Uninstalling

To remove Teach from your system:

**Linux/macOS:**
```bash
# If installed with script
sudo rm /usr/local/bin/teach

# If installed with Homebrew
brew uninstall teach

# If installed with package manager
sudo apt remove teach  # or equivalent for your distro
```

**Windows:**
```powershell
# If installed with Chocolatey
choco uninstall teach

# If installed with script
Remove-Item "C:\Program Files\Teach\" -Recurse
# Then remove from PATH in System Environment Variables
```

## Next Steps

Once you have Teach installed:

<div class="next-steps">
  <a href="getting-started/" class="btn btn-primary">🚀 Getting Started</a>
  <a href="tutorials/" class="btn btn-secondary">📚 Tutorials</a>
  <a href="examples/" class="btn btn-tertiary">🎯 Examples</a>
</div>

<div class="callout success">
<strong>🎉 Congratulations!</strong> You now have Teach installed and ready to use. Start with the [Getting Started guide](getting-started/) to write your first program!
</div>

## Advanced Installation

### Building from Source

For developers who want to build Teach from source:

```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Build with .NET
dotnet build src/Teach.fsproj -c Release

# Test the build
dotnet run --project src/Teach.fsproj -- --help
```

### Docker Installation

Run Teach in a Docker container:

```bash
# Pull the image
docker pull githubnext/teach:latest

# Run interactively
docker run -it githubnext/teach:latest

# Run a file
docker run -v $(pwd):/workspace githubnext/teach:latest teach /workspace/hello.teach
```

---

<div class="callout info">
<strong>💡 Pro Tip:</strong> After installation, bookmark this page and the [Getting Started guide](getting-started/) for quick reference!
</div>

**Ready to start coding?** 🚀