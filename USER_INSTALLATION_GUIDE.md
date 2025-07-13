# Teach Programming Language - End-User Installation Guide

**A comprehensive guide for educators, students, administrators, and anyone wanting to use Teach in educational environments.**

> **⚠️ Current Status (July 2025):** This project is in active development. The primary installation method is building from source. Pre-built releases and package manager support are planned for future versions.

## Table of Contents

1. [Quick Start](#quick-start)
2. [Installation Methods](#installation-methods)
3. [Platform-Specific Instructions](#platform-specific-instructions)
4. [Educational Environment Deployment](#educational-environment-deployment)
5. [Verification and Testing](#verification-and-testing)
6. [Troubleshooting](#troubleshooting)
7. [Getting Started](#getting-started)
8. [Support and Resources](#support-and-resources)

---

## Quick Start

**👩‍🏫 For Teachers and Students:**

The fastest way to get started with Teach is by building from source:

**Prerequisites:**
- .NET 8.0 SDK or later
- Git

**All Platforms:**
```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Build the project
dotnet build src/Teach.fsproj

# Run your first program
dotnet run --project src/Teach.fsproj examples/hello.teach
```

**🛠️ For IT Administrators:**

> **Note:** Package manager support is planned for future releases. Currently, building from source is the only supported installation method.

**Alternative Installation Scripts:**
- **Windows:** `scripts/install.ps1` (requires manual execution)
- **macOS/Linux:** `scripts/install.sh` (requires manual execution)

> **⚠️ Important:** These scripts are available but require a pre-built release. See [Building from Source](#building-from-source) for current installation.

---

## Installation Methods

### Method 1: Building from Source (Current Method)

Building from source is currently the only supported installation method.

#### Prerequisites

**Required Software:**
- .NET 8.0 SDK or later ([Download here](https://dotnet.microsoft.com/download/dotnet/8.0))
- Git ([Download here](https://git-scm.com/downloads))

**System Requirements:**
- Windows 10+, macOS 10.15+, or Linux (Ubuntu 18.04+)
- At least 1GB RAM
- 500MB disk space

#### Step 1: Clone the Repository

```bash
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2
```

#### Step 2: Build the Project

```bash
# Build the main project
dotnet build src/Teach.fsproj

# Optional: Build the entire solution (includes tests)
dotnet build Teach.sln
```

#### Step 3: Run Tests (Optional but Recommended)

```bash
dotnet test
```

#### Step 4: Run Teach

**Development Mode:**
```bash
# Run a specific file
dotnet run --project src/Teach.fsproj examples/hello.teach

# Start interactive mode
dotnet run --project src/Teach.fsproj --interactive
```

**Create a Release Build:**
```bash
# Create a release build
dotnet publish src/Teach.fsproj -c Release -o ./release

# Run the release version
./release/Teach examples/hello.teach
```

### Method 2: Package Managers (Planned - Not Yet Available)

> **⚠️ Note:** Package manager support is planned for future releases but is not currently available.

The following package managers are planned for future releases:

- **Windows:** Chocolatey (`choco install teach`) - *Coming soon*
- **macOS:** Homebrew (`brew install teach`) - *Coming soon*
- **Linux:** APT/YUM packages - *Coming soon*

### Method 3: Installation Scripts (Requires Build)

The repository includes installation scripts, but they require pre-built binaries:

**Windows (PowerShell):**
```powershell
# First, create a release build
dotnet publish src/Teach.fsproj -c Release -o ./release

# Then run the installation script
.\scripts\install.ps1
```

**macOS/Linux (Bash):**
```bash
# First, create a release build
dotnet publish src/Teach.fsproj -c Release -o ./release

# Then run the installation script
./scripts/install.sh
```

---

## Platform-Specific Instructions

### Windows

**System Requirements:**
- Windows 10 or later
- PowerShell 5.1 or later
- .NET 8.0 SDK (required for building from source)

**Installation Steps:**

1. **Install Prerequisites:**
   - Download and install .NET 8.0 SDK from [Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Install Git from [git-scm.com](https://git-scm.com/downloads)

2. **Build from Source:**
   ```powershell
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **For School Networks:**
   - Contact your IT administrator for proxy settings
   - May require administrator privileges for installation

4. **Testing:**
   ```powershell
   # Test the build
   dotnet run --project src/Teach.fsproj examples/hello.teach
   ```

### macOS

**System Requirements:**
- macOS 10.15 (Catalina) or later
- Intel or Apple Silicon processor
- Terminal access

**Installation Steps:**

1. **Install Prerequisites:**
   - Download and install .NET 8.0 SDK from [Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Install Git (use Homebrew: `brew install git` or download from [git-scm.com](https://git-scm.com/downloads))

2. **Build from Source:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **Security Settings:**
   - .NET applications should run without security warnings
   - If you see warnings, go to System Preferences → Security & Privacy → General
   - Click "Allow Anyway" next to the application

4. **Testing:**
   ```bash
   # Test the build
   dotnet run --project src/Teach.fsproj examples/hello.teach
   ```

### Linux

**System Requirements:**
- Ubuntu 18.04+, RHEL 8+, or equivalent
- x64 processor
- Terminal access

**Installation Steps:**

1. **Install Prerequisites:**
   ```bash
   # Ubuntu/Debian
   sudo apt update
   sudo apt install dotnet-sdk-8.0 git

   # Fedora/RHEL
   sudo dnf install dotnet-sdk-8.0 git

   # Arch Linux
   sudo pacman -S dotnet-sdk git
   ```

2. **Build from Source:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **Additional Dependencies:**
   Most distributions include required dependencies, but you may need:
   ```bash
   sudo apt install curl wget tar  # Ubuntu/Debian
   sudo dnf install curl wget tar  # Fedora/RHEL
   ```

4. **Testing:**
   ```bash
   # Test the build
   dotnet run --project src/Teach.fsproj examples/hello.teach
   ```

---

## Educational Environment Deployment

### For IT Administrators

#### Large-Scale Deployment

**Windows Active Directory:**
1. Download the MSI installer from the releases page
2. Deploy via Group Policy or SCCM
3. Configure environment variables centrally
4. Test on a subset of machines first

**macOS - Jamf Pro:**
1. Create a deployment package with the Teach installer
2. Deploy to computer groups
3. Configure via Configuration Profiles
4. Monitor deployment status

**Linux - Configuration Management:**
1. Use Ansible, Puppet, or Chef for automated deployment
2. Install via package managers for easier management
3. Configure shared resources and permissions
4. Set up monitoring and logging

#### Multi-User Environment Setup

**Shared Installation:**
```bash
# Install system-wide
sudo install teach /usr/local/bin/
sudo chmod +x /usr/local/bin/teach

# Create shared examples directory
sudo mkdir -p /usr/local/share/teach/examples
sudo cp -r examples/* /usr/local/share/teach/examples/
sudo chmod -R 755 /usr/local/share/teach/

# Set up user directories
echo 'export TEACH_EXAMPLES_DIR="/usr/local/share/teach/examples"' >> /etc/profile
```

**Network Security Considerations:**
- Teach doesn't require network access for basic operation
- Files are processed locally
- No data is transmitted to external servers
- Safe for air-gapped environments

#### Classroom Computer Lab Setup

**Standard Configuration:**
1. Install Teach on all lab computers
2. Create shared example directories
3. Set up user profile templates
4. Configure consistent PATH variables
5. Test all installations

**User Profile Configuration:**
```bash
# Add to user profile templates
echo 'alias teach-examples="cd /usr/local/share/teach/examples"' >> ~/.bashrc
echo 'export TEACH_WORKSPACE="$HOME/teach-projects"' >> ~/.bashrc
mkdir -p "$HOME/teach-projects"
```

### For Teachers

#### Classroom Setup

**Before Class:**
1. Verify Teach is installed on all computers
2. Test with a simple program: `teach examples/hello.teach`
3. Prepare example programs for the lesson
4. Have troubleshooting contacts ready

**During Class:**
1. Start with basic commands: `teach --help`
2. Use interactive mode for demonstrations: `teach --interactive`
3. Encourage students to save their work in a consistent location
4. Use examples from `/usr/local/share/teach/examples/`

**Student Account Setup:**
```bash
# Create student workspace
mkdir -p ~/teach-projects
cd ~/teach-projects

# Copy examples for practice
cp -r /usr/local/share/teach/examples/* ./

# Set up first program
echo 'print("Hello, [Student Name]!");' > my-first-program.teach
```

---

## Verification and Testing

### Quick Verification

After building from source, run these commands to verify everything is working:

```bash
# Check if the build was successful
dotnet run --project src/Teach.fsproj --help

# Test with a simple example
dotnet run --project src/Teach.fsproj examples/hello.teach

# Test interactive mode
dotnet run --project src/Teach.fsproj --interactive
```

### Comprehensive Testing

**Test 1: Basic Program Execution**
```bash
# Create a test file
echo 'print("Installation successful!");' > test.teach

# Run the program
dotnet run --project src/Teach.fsproj test.teach

# Expected output: "Installation successful!"
```

**Test 2: Interactive Mode**
```bash
# Start interactive mode
dotnet run --project src/Teach.fsproj --interactive

# In the interactive prompt, type:
# > print("Interactive mode works!")
# > exit
```

**Test 3: Example Programs**
```bash
# Run provided examples
dotnet run --project src/Teach.fsproj examples/hello.teach
dotnet run --project src/Teach.fsproj examples/calculator.teach

# Expected: Programs run without errors
```

### Performance Testing

**Basic Performance Check:**
```bash
# Time a simple program
time dotnet run --project src/Teach.fsproj examples/hello.teach

# Should complete in under 2 seconds (includes .NET startup time)
```

**Memory Usage Check:**
```bash
# Monitor memory usage (Linux/macOS)
/usr/bin/time -v dotnet run --project src/Teach.fsproj examples/hello.teach

# Should use less than 100MB of memory (includes .NET runtime)
```

---

## Troubleshooting

### Common Issues and Solutions

#### "dotnet: command not found"

**Cause:** .NET SDK is not installed or not in your system PATH.

**Solutions:**
1. **Install .NET SDK:**
   - Download from [Microsoft's .NET download page](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Follow platform-specific installation instructions
   - Restart your terminal after installation

2. **Check installation:**
   ```bash
   dotnet --version
   # Should show version 8.0.x or later
   ```

3. **Manually add to PATH (Linux/macOS):**
   ```bash
   export PATH="/usr/local/share/dotnet:$PATH"
   echo 'export PATH="/usr/local/share/dotnet:$PATH"' >> ~/.bashrc
   ```

#### "Build failed" or "Restore failed"

**Cause:** Missing dependencies or network issues.

**Solutions:**
1. **Clear NuGet cache:**
   ```bash
   dotnet nuget locals all --clear
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Check network connectivity:**
   - Ensure you can access nuget.org
   - Configure proxy settings if needed
   - Contact IT administrator for corporate networks

4. **Verify .NET installation:**
   ```bash
   dotnet --version
   # Should show version 8.0.x or later
   ```

#### "Permission denied" or "Access denied"

**Cause:** Insufficient permissions to write to directories or execute files.

**Solutions:**
1. **Run with appropriate permissions:**
   ```bash
   # For Linux/macOS if needed
   sudo dotnet run --project src/Teach.fsproj examples/hello.teach
   ```

2. **Check directory permissions:**
   ```bash
   ls -la src/
   ```

3. **Use a different directory:**
   ```bash
   # Clone to your home directory instead
   cd ~
   git clone https://github.com/githubnext/dsyme-swarm2.git
   ```

#### Programs don't run correctly

**Cause:** Syntax errors or missing files.

**Solutions:**
1. **Check syntax:**
   ```bash
   dotnet run --project src/Teach.fsproj --help
   dotnet run --project src/Teach.fsproj --interactive
   ```

2. **Verify file exists:**
   ```bash
   ls -la yourprogram.teach
   ```

3. **Check file contents:**
   ```bash
   cat yourprogram.teach
   ```

4. **Run tests to verify build:**
   ```bash
   dotnet test
   ```

### Educational Environment Issues

#### Network Restrictions

**Issue:** Cannot download installer in school network.

**Solutions:**
1. Contact IT administrator for proxy settings
2. Download on personal computer and transfer via USB
3. Request IT to whitelist GitHub.com

#### Shared Computer Issues

**Issue:** Installation requires administrator privileges.

**Solutions:**
1. Request IT administrator to install system-wide
2. Use portable version if available
3. Install in user directory if permissions allow

#### Performance Issues

**Issue:** Slow performance on older hardware.

**Solutions:**
1. Close unnecessary applications
2. Increase available memory
3. Use smaller example programs
4. Contact IT for hardware assessment

### Getting Help

**Self-Service Resources:**
1. Built-in help: `teach --help`
2. This guide and documentation
3. Example programs in `/usr/local/share/teach/examples/`

**Community Support:**
1. GitHub Issues: [Report problems](https://github.com/githubnext/dsyme-swarm2/issues)
2. GitHub Discussions: [Ask questions](https://github.com/githubnext/dsyme-swarm2/discussions)
3. Documentation: [Full documentation](https://github.com/githubnext/dsyme-swarm2/blob/main/README.md)

---

## Getting Started

### Your First Program

Once you've built Teach from source, create your first program:

```bash
# Create a new file
echo 'print("Hello, World!");' > hello.teach

# Run your program
dotnet run --project src/Teach.fsproj hello.teach
```

### Interactive Learning

Start the interactive mode to experiment:

```bash
dotnet run --project src/Teach.fsproj --interactive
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
2. **Try Tutorials:** Work through the tutorial series
3. **Join Community:** Participate in discussions and ask questions
4. **Contribute:** Help improve Teach by reporting issues or contributing code

---

## Support and Resources

### Documentation

- **[Main Documentation](README.md)** - Complete language reference
- **[Language Specification](SPECIFICATION.md)** - Technical details
- **[Build Instructions](BUILD.md)** - For developers
- **[Tutorial Series](tutorials/)** - Step-by-step learning

### Community

- **[GitHub Repository](https://github.com/githubnext/dsyme-swarm2)** - Source code and issues
- **[Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)** - Community support
- **[Issue Tracker](https://github.com/githubnext/dsyme-swarm2/issues)** - Report bugs and request features

### Educational Resources

- **[Getting Started Guide](docs/getting-started.md)** - Quick start for new users
- **[Examples Directory](examples/)** - Sample programs
- **[Tutorial Series](tutorials/)** - Comprehensive learning path

### Updates and Maintenance

**Checking for Updates:**
```bash
# Update your local repository
cd dsyme-swarm2
git pull origin main

# Rebuild with latest changes
dotnet build src/Teach.fsproj

# Or rebuild everything
dotnet clean && dotnet build Teach.sln
```

**Uninstalling:**
```bash
# Simply remove the cloned directory
rm -rf dsyme-swarm2

# If you created a published build, remove it too
rm -rf /path/to/your/published/build
```

---

## Appendix

### System Requirements Summary

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| **OS** | Windows 10, macOS 10.15, Ubuntu 18.04+ | Latest stable versions |
| **Memory** | 1 GB RAM | 2 GB RAM |
| **Storage** | 500 MB | 1 GB |
| **Processor** | x64 compatible | Any modern processor |
| **SDK** | .NET 8.0 SDK | .NET 8.0 SDK or later |
| **Git** | Git 2.20+ | Latest version |

### Installation Checklist

**Pre-Installation:**
- [ ] Verify system requirements
- [ ] Check network connectivity (for downloading dependencies)
- [ ] Install .NET 8.0 SDK
- [ ] Install Git
- [ ] Obtain necessary permissions

**Installation:**
- [ ] Clone the repository
- [ ] Run dotnet restore (if needed)
- [ ] Build the project with dotnet build
- [ ] Run tests with dotnet test

**Post-Installation:**
- [ ] Verify build with `dotnet run --project src/Teach.fsproj --help`
- [ ] Test with example program
- [ ] Set up user workspace
- [ ] Bookmark repository for updates

**For Educational Environments:**
- [ ] Test on representative hardware
- [ ] Verify network security requirements
- [ ] Train relevant staff
- [ ] Prepare troubleshooting procedures
- [ ] Document local configuration

---

*This guide was created to help educators, students, and administrators successfully install and deploy the Teach programming language. For technical details or advanced configuration, refer to the [technical installation guide](INSTALLATION.md).*

**Version:** 1.0.0  
**Last Updated:** July 13, 2025  
**Maintained by:** Teach Language Project Team