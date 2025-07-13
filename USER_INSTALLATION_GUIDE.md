# Teach Programming Language - End-User Installation Guide

**A comprehensive guide for educators, students, administrators, and anyone wanting to use Teach in educational environments.**

> **⚠️ Current Status**: Teach is in active development. Currently, users must build from source as official releases and package manager distributions are not yet available. This guide describes both current installation methods and upcoming features.

## Table of Contents

1. [Quick Start](#quick-start)
2. [Current Installation (Build from Source)](#current-installation-build-from-source)
3. [Platform-Specific Instructions](#platform-specific-instructions)
4. [Educational Environment Deployment](#educational-environment-deployment)
5. [Verification and Testing](#verification-and-testing)
6. [Troubleshooting](#troubleshooting)
7. [Getting Started](#getting-started)
8. [Future Package Manager Support](#future-package-manager-support)
9. [Support and Resources](#support-and-resources)

---

## Quick Start

**👩‍🏫 For Teachers and Students:**

Currently, Teach must be built from source. The fastest way to get started:

**Prerequisites:**
- .NET 8.0 SDK
- Git

**Installation:**
```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Build the project
dotnet build

# Run Teach
dotnet run --project src/Teach.CLI -- --help
```

**🛠️ For IT Administrators:**

For educational environments, consider:
- Building once and deploying binaries to multiple machines
- Using Docker for consistent environments
- Setting up shared build environments
- Monitoring the repository for release announcements

---

## Current Installation (Build from Source)

### Prerequisites

Before installing Teach, ensure you have:

1. **.NET 8.0 SDK** - [Download from Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **Git** - [Download from git-scm.com](https://git-scm.com/downloads)
3. **Terminal/Command Prompt** access

### Step 1: Clone the Repository

```bash
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2
```

### Step 2: Build the Project

```bash
# Build the project
dotnet build

# Build in release mode (recommended)
dotnet build --configuration Release
```

### Step 3: Run Teach

**Option A: Using dotnet run (recommended for development)**
```bash
# Run with arguments
dotnet run --project src/Teach.CLI -- --help
dotnet run --project src/Teach.CLI -- examples/hello.teach

# Start interactive mode
dotnet run --project src/Teach.CLI -- --interactive
```

**Option B: Build and install globally**
```bash
# Build and publish
dotnet publish src/Teach.CLI --configuration Release --output ./publish

# Copy to system path (Linux/macOS)
sudo cp ./publish/Teach.CLI /usr/local/bin/teach
sudo chmod +x /usr/local/bin/teach

# Copy to system path (Windows)
# Copy ./publish/Teach.CLI.exe to C:\Program Files\Teach\teach.exe
# Add C:\Program Files\Teach to your PATH environment variable
```

### Step 4: Verify Installation

```bash
# If using dotnet run
dotnet run --project src/Teach.CLI -- --version

# If installed globally
teach --version
```

---

## Platform-Specific Instructions

### Windows

**System Requirements:**
- Windows 10 or later
- .NET 8.0 SDK
- PowerShell 5.1 or later
- Git for Windows

**Installation Steps:**

1. **Install Prerequisites:**
   ```powershell
   # Install .NET 8.0 SDK
   winget install Microsoft.DotNet.SDK.8
   
   # Install Git
   winget install Git.Git
   ```

2. **Clone and Build:**
   ```powershell
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build --configuration Release
   ```

3. **Testing:**
   ```powershell
   dotnet run --project src/Teach.CLI -- --version
   dotnet run --project src/Teach.CLI -- examples/hello.teach
   ```

### macOS

**System Requirements:**
- macOS 10.15 (Catalina) or later
- .NET 8.0 SDK
- Git (included with Xcode Command Line Tools)

**Installation Steps:**

1. **Install Prerequisites:**
   ```bash
   # Install .NET 8.0 SDK
   brew install dotnet

   # Install Git (if not already installed)
   xcode-select --install
   ```

2. **Clone and Build:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build --configuration Release
   ```

3. **Testing:**
   ```bash
   dotnet run --project src/Teach.CLI -- --version
   dotnet run --project src/Teach.CLI -- examples/hello.teach
   ```

### Linux

**System Requirements:**
- Ubuntu 18.04+, RHEL 8+, or equivalent
- .NET 8.0 SDK
- Git

**Installation Steps:**

1. **Install Prerequisites:**
   ```bash
   # Ubuntu/Debian
   sudo apt update
   sudo apt install dotnet-sdk-8.0 git

   # Fedora/RHEL
   sudo dnf install dotnet-sdk-8.0 git

   # Or install from Microsoft's repositories
   wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
   sudo dpkg -i packages-microsoft-prod.deb
   sudo apt update
   sudo apt install dotnet-sdk-8.0
   ```

2. **Clone and Build:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build --configuration Release
   ```

3. **Testing:**
   ```bash
   dotnet run --project src/Teach.CLI -- --version
   dotnet run --project src/Teach.CLI -- examples/hello.teach
   ```

---

## Educational Environment Deployment

### For IT Administrators

#### Large-Scale Deployment

**Centralized Build Approach:**
1. Build Teach once on a central machine
2. Create installation packages for your environment
3. Deploy to all classroom computers
4. Set up shared examples and resources

**Build Script for Multiple Platforms:**
```bash
# Use the provided build script
./scripts/build-release.sh

# This creates binaries for:
# - Windows x64
# - Linux x64
# - macOS x64
# - macOS ARM64
```

**Docker Approach:**
```bash
# Build Docker image
docker build -t teach-lang .

# Run in container
docker run -it teach-lang teach --help
```

#### Multi-User Environment Setup

**Shared Installation (Linux/macOS):**
```bash
# Build and install system-wide
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2
dotnet publish src/Teach.CLI --configuration Release --output /tmp/teach-build

# Install system-wide
sudo cp /tmp/teach-build/Teach.CLI /usr/local/bin/teach
sudo chmod +x /usr/local/bin/teach

# Create shared examples directory
sudo mkdir -p /usr/local/share/teach/examples
sudo cp -r examples/* /usr/local/share/teach/examples/
sudo chmod -R 755 /usr/local/share/teach/

# Set up environment
echo 'export TEACH_EXAMPLES_DIR="/usr/local/share/teach/examples"' | sudo tee -a /etc/profile
```

**Network Security Considerations:**
- Building requires internet access for .NET package downloads
- Runtime doesn't require network access
- All processing is local
- Safe for air-gapped environments after building

#### Classroom Computer Lab Setup

**Standard Configuration:**
1. Build Teach on a central machine
2. Copy binaries to all lab computers
3. Set up shared example directories
4. Create user profile templates
5. Test all installations

**Automated Deployment Script:**
```bash
#!/bin/bash
# deploy-teach.sh - Deploy Teach to multiple machines

BUILD_DIR="/tmp/teach-build"
INSTALL_DIR="/usr/local/bin"
EXAMPLES_DIR="/usr/local/share/teach/examples"

# Build Teach
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2
dotnet publish src/Teach.CLI --configuration Release --output $BUILD_DIR

# Deploy to each machine
for machine in $(cat machines.txt); do
    echo "Deploying to $machine..."
    scp $BUILD_DIR/Teach.CLI $machine:$INSTALL_DIR/teach
    ssh $machine "chmod +x $INSTALL_DIR/teach"
    scp -r examples/* $machine:$EXAMPLES_DIR/
done
```

### For Teachers

#### Classroom Setup

**Before Class:**
1. Verify Teach is built and working on all computers
2. Test with: `teach --version` or `dotnet run --project src/Teach.CLI -- --version`
3. Prepare example programs for the lesson
4. Have build troubleshooting steps ready

**During Class:**
1. Start with basic commands: `teach --help`
2. Use interactive mode: `teach --interactive`
3. Show examples from the `examples/` directory
4. Encourage students to save work in a consistent location

**Student Workspace Setup:**
```bash
# Create student workspace
mkdir -p ~/teach-projects
cd ~/teach-projects

# Copy examples for practice
cp -r /path/to/dsyme-swarm2/examples/* ./

# Create first program
echo 'print("Hello, [Student Name]!");' > my-first-program.teach
```

---

## Verification and Testing

### Quick Verification

After building, run these commands to verify everything is working:

```bash
# Check build success
dotnet build --configuration Release

# Check version
dotnet run --project src/Teach.CLI -- --version

# Run help
dotnet run --project src/Teach.CLI -- --help

# Test interactive mode
dotnet run --project src/Teach.CLI -- --interactive
```

### Comprehensive Testing

**Test 1: Basic Program Execution**
```bash
# Test with provided examples
dotnet run --project src/Teach.CLI -- examples/hello.teach

# Create and test custom program
echo 'print("Installation successful!");' > test.teach
dotnet run --project src/Teach.CLI -- test.teach

# Expected output: "Installation successful!"
```

**Test 2: Interactive Mode**
```bash
# Start interactive mode
dotnet run --project src/Teach.CLI -- --interactive

# In the interactive prompt, type:
# > print("Interactive mode works!")
# > exit
```

**Test 3: Run Test Suite**
```bash
# Run all tests to verify build quality
dotnet test
```

### Performance Testing

**Basic Performance Check:**
```bash
# Time a simple program
time dotnet run --project src/Teach.CLI -- examples/hello.teach

# Should complete in under 2 seconds
```

**Build Performance:**
```bash
# Time a clean build
time dotnet build --configuration Release

# Should complete in under 30 seconds on modern hardware
```

---

## Troubleshooting

### Common Issues and Solutions

#### ".NET SDK not found"

**Cause:** .NET 8.0 SDK not installed or not in PATH.

**Solutions:**
1. **Install .NET 8.0 SDK:**
   - Visit [Microsoft's .NET download page](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Download and install the SDK (not just runtime)
   - Restart your terminal

2. **Verify installation:**
   ```bash
   dotnet --version
   dotnet --list-sdks
   ```

#### "Git not found" or "Git command not recognized"

**Cause:** Git not installed or not in PATH.

**Solutions:**
1. **Install Git:**
   - Windows: Download from [git-scm.com](https://git-scm.com/downloads)
   - macOS: `brew install git` or install Xcode Command Line Tools
   - Linux: `sudo apt install git` or equivalent

2. **Verify installation:**
   ```bash
   git --version
   ```

#### "Build failed" or "Restore failed"

**Cause:** Network issues or missing dependencies.

**Solutions:**
1. **Check network connectivity:**
   ```bash
   ping nuget.org
   ```

2. **Clear NuGet cache:**
   ```bash
   dotnet nuget locals all --clear
   ```

3. **Retry build:**
   ```bash
   dotnet restore
   dotnet build
   ```

#### "Examples don't work"

**Cause:** Running from wrong directory or missing examples.

**Solutions:**
1. **Verify you're in the correct directory:**
   ```bash
   pwd
   ls examples/
   ```

2. **Check example file exists:**
   ```bash
   ls -la examples/hello.teach
   ```

3. **Run with full path:**
   ```bash
   dotnet run --project src/Teach.CLI -- ./examples/hello.teach
   ```

### Educational Environment Issues

#### Network Restrictions

**Issue:** Cannot clone repository in school network.

**Solutions:**
1. Contact IT administrator for GitHub access
2. Download repository as ZIP file instead of cloning
3. Use HTTP instead of HTTPS for Git operations
4. Set up proxy configuration for Git

#### Shared Computer Issues

**Issue:** Cannot install .NET SDK without administrator privileges.

**Solutions:**
1. Request IT administrator to install .NET SDK system-wide
2. Use portable .NET SDK if available
3. Use Docker containers if allowed
4. Work with pre-built binaries if available

#### Performance Issues

**Issue:** Slow build or execution on older hardware.

**Solutions:**
1. Use `dotnet build --configuration Release` for optimized builds
2. Close unnecessary applications during build
3. Consider using pre-built binaries instead of building
4. Use `dotnet publish -c Release --self-contained` for standalone executables

### Getting Help

**Self-Service Resources:**
1. Built-in help: `dotnet run --project src/Teach.CLI -- --help`
2. This guide and documentation
3. Example programs in `examples/` directory
4. Build instructions in `BUILD.md`

**Community Support:**
1. GitHub Issues: [Report problems](https://github.com/githubnext/dsyme-swarm2/issues)
2. GitHub Discussions: [Ask questions](https://github.com/githubnext/dsyme-swarm2/discussions)
3. Documentation: [Full documentation](https://github.com/githubnext/dsyme-swarm2/blob/main/README.md)

---

## Getting Started

### Your First Program

Once Teach is built, create your first program:

```bash
# Create a new file
echo 'print("Hello, World!");' > hello.teach

# Run your program
dotnet run --project src/Teach.CLI -- hello.teach
```

### Interactive Learning

Start the interactive mode to experiment:

```bash
dotnet run --project src/Teach.CLI -- --interactive
```

Try these commands in interactive mode:
```teach
> print("Hello!")
> let x = 10
> print(x)
> let y = x + 5
> print("x + 5 = " + toString(y))
> exit
```

### Next Steps

1. **Explore Examples:** Run programs in the `examples/` directory
2. **Try Tutorials:** Work through the tutorial series in `tutorials/`
3. **Join Community:** Participate in discussions and ask questions
4. **Contribute:** Help improve Teach by reporting issues or contributing code

---

## Future Package Manager Support

> **📦 Coming Soon**: Official package manager support is planned for future releases.

### Planned Package Manager Integration

Once official releases are available, Teach will support:

**Windows - Chocolatey:**
```powershell
# Future installation (not yet available)
choco install teach
```

**macOS - Homebrew:**
```bash
# Future installation (not yet available)
brew tap githubnext/dsyme-swarm2
brew install teach
```

**Linux - APT/YUM:**
```bash
# Future installation (not yet available)
sudo apt install teach
```

### One-Line Installers

Future releases will support convenient one-line installers:

**Windows (PowerShell):**
```powershell
# Future installer (not yet available)
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

**macOS/Linux (Terminal):**
```bash
# Future installer (not yet available)
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

### Release Timeline

Package manager support will be available:
- After CI/CD pipeline stabilization
- Once comprehensive testing is complete
- Following the creation of official releases

To stay updated on release availability:
1. Watch the [GitHub repository](https://github.com/githubnext/dsyme-swarm2)
2. Check the [releases page](https://github.com/githubnext/dsyme-swarm2/releases)
3. Follow project announcements in [discussions](https://github.com/githubnext/dsyme-swarm2/discussions)

---

## Support and Resources

### Documentation

- **[Main Documentation](README.md)** - Complete language reference
- **[Language Specification](SPECIFICATION.md)** - Technical details
- **[Build Instructions](BUILD.md)** - Detailed build information
- **[Tutorial Series](tutorials/)** - Step-by-step learning

### Community

- **[GitHub Repository](https://github.com/githubnext/dsyme-swarm2)** - Source code and issues
- **[Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)** - Community support
- **[Issue Tracker](https://github.com/githubnext/dsyme-swarm2/issues)** - Report bugs and request features

### Educational Resources

- **[Tutorial Series](tutorials/)** - Comprehensive learning path
- **[Examples Directory](examples/)** - Sample programs
- **[Technical Installation Guide](INSTALLATION.md)** - Advanced installation topics

### Development and Building

**Building from Source:**
```bash
# Standard build
dotnet build

# Release build
dotnet build --configuration Release

# Run tests
dotnet test

# Publish for distribution
dotnet publish src/Teach.CLI --configuration Release --output ./publish
```

**Updating:**
```bash
# Update to latest version
git pull origin main
dotnet build --configuration Release
```

---

## Appendix

### System Requirements Summary

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| **OS** | Windows 10, macOS 10.15, Ubuntu 18.04+ | Latest stable versions |
| **Memory** | 2 GB RAM | 4 GB RAM |
| **Storage** | 500 MB | 1 GB |
| **Processor** | x64 compatible | Any modern processor |
| **Runtime** | .NET 8.0 SDK | .NET 8.0 SDK or later |

### Installation Checklist

**Pre-Installation:**
- [ ] Verify system requirements
- [ ] Install .NET 8.0 SDK
- [ ] Install Git
- [ ] Check network connectivity

**Installation:**
- [ ] Clone repository
- [ ] Navigate to project directory
- [ ] Run `dotnet build`
- [ ] Test with `dotnet run --project src/Teach.CLI -- --help`

**Post-Installation:**
- [ ] Verify with `dotnet run --project src/Teach.CLI -- --version`
- [ ] Test with example program
- [ ] Set up user workspace
- [ ] Configure development environment

**For Educational Environments:**
- [ ] Test on representative hardware
- [ ] Verify network requirements for building
- [ ] Train relevant staff on build process
- [ ] Prepare troubleshooting procedures
- [ ] Document local configuration

---

*This guide reflects the current state of the Teach programming language project. For the latest updates and release information, please check the [GitHub repository](https://github.com/githubnext/dsyme-swarm2).*

**Version:** Pre-release (Build from Source)  
**Last Updated:** July 13, 2025  
**Maintained by:** Teach Language Project Team