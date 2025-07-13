# Teach Programming Language - End-User Installation Guide

**A comprehensive guide for educators, students, administrators, and anyone wanting to use Teach in educational environments.**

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

> **⚠️ Pre-Release Notice:** Teach is currently in pre-release development. The v1.0.0 release with package manager support is coming soon. For now, please use the build-from-source method below.

**👩‍🏫 For Teachers and Students:**

The current way to get started with Teach is by building from source:

**Prerequisites:**
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

**Quick Build and Run:**
```bash
# Clone the repository
git clone https://github.com/githubnext/dsyme-swarm2.git
cd dsyme-swarm2

# Build the project
dotnet build src/Teach.fsproj

# Run your first program
dotnet run --project src/Teach.fsproj -- examples/hello.teach

# Try interactive mode
dotnet run --project src/Teach.fsproj -- --interactive
```

**🛠️ For IT Administrators:**

> **Coming Soon:** Package manager support for Windows (Chocolatey), macOS (Homebrew), and Linux (APT/YUM) will be available with the v1.0.0 release.

---

## Installation Methods

### Method 1: Build from Source (Current Method)

Since Teach is in pre-release development, the recommended installation method is building from source.

#### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Git (for cloning the repository)
- Basic familiarity with command line/terminal

#### Step-by-Step Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   ```

2. **Build the project:**
   ```bash
   dotnet build src/Teach.fsproj
   ```

3. **Test the installation:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --help
   ```

4. **Run your first program:**
   ```bash
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   ```

5. **Try interactive mode:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --interactive
   ```

#### Optional: Create a Global Command

To make `teach` available globally on your system:

**Windows:**
```powershell
# Publish self-contained executable
dotnet publish -c Release -r win-x64 --self-contained src/Teach.fsproj

# Copy to a directory in your PATH
copy bin\Release\net8.0\win-x64\publish\Teach.exe "C:\Program Files\Teach\teach.exe"

# Add C:\Program Files\Teach to your PATH environment variable
```

**macOS/Linux:**
```bash
# Publish self-contained executable
dotnet publish -c Release -r linux-x64 --self-contained src/Teach.fsproj  # or osx-x64 for macOS

# Copy to global location
sudo cp bin/Release/net8.0/linux-x64/publish/Teach /usr/local/bin/teach
sudo chmod +x /usr/local/bin/teach

# Now you can use 'teach' globally
teach --help
```

### Method 2: Package Managers (Coming Soon)

> **📦 Package Manager Support:** The following installation methods will be available with the v1.0.0 release:

#### Windows - Chocolatey (Planned)
```powershell
# Will be available in v1.0.0
choco install teach
```

#### macOS - Homebrew (Planned)
```bash
# Will be available in v1.0.0
brew tap githubnext/dsyme-swarm2
brew install teach
```

#### Linux - APT/YUM (Planned)
```bash
# Will be available in v1.0.0
sudo apt install teach  # Ubuntu/Debian
sudo dnf install teach  # Fedora/RHEL
```

### Method 3: Direct Download (Coming Soon)

> **📥 Binary Downloads:** Pre-built binaries will be available on the [releases page](https://github.com/githubnext/dsyme-swarm2/releases) with the v1.0.0 release.

---

## Platform-Specific Instructions

### Windows

**System Requirements:**
- Windows 10 or later
- PowerShell 5.1 or later
- .NET 8.0 SDK (required for building from source)
- Git (for cloning the repository)

**Installation Steps:**

1. **Install Prerequisites:**
   - Download and install [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Install [Git for Windows](https://git-scm.com/download/win)

2. **Build from Source:**
   ```powershell
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **For School Networks:**
   - Contact your IT administrator for proxy settings
   - May require administrator privileges for git clone and .NET installation

4. **Testing:**
   ```powershell
   dotnet run --project src/Teach.fsproj -- --version
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   ```

### macOS

**System Requirements:**
- macOS 10.15 (Catalina) or later
- Intel or Apple Silicon processor
- Terminal access
- Xcode Command Line Tools (for git)

**Installation Steps:**

1. **Install Prerequisites:**
   - Download and install [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Install Xcode Command Line Tools: `xcode-select --install`

2. **Build from Source:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **Security Settings:**
   - No additional security configuration needed for building from source
   - If you create a global command, you may need to allow it in System Preferences

4. **Testing:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --version
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   ```

### Linux

**System Requirements:**
- Ubuntu 18.04+, RHEL 8+, or equivalent
- x64 or ARM64 processor
- Terminal access

**Installation Steps:**

1. **Install Prerequisites:**
   ```bash
   # Ubuntu/Debian
   wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
   sudo dpkg -i packages-microsoft-prod.deb
   sudo apt update
   sudo apt install -y dotnet-sdk-8.0 git
   
   # Fedora/RHEL
   sudo dnf install -y dotnet-sdk-8.0 git
   ```

2. **Build from Source:**
   ```bash
   git clone https://github.com/githubnext/dsyme-swarm2.git
   cd dsyme-swarm2
   dotnet build src/Teach.fsproj
   ```

3. **Dependencies:**
   Most dependencies are handled by the .NET SDK, but you may need:
   ```bash
   sudo apt install curl wget tar  # Ubuntu/Debian
   sudo dnf install curl wget tar  # Fedora/RHEL
   ```

4. **Testing:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --version
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   ```

---

## Educational Environment Deployment

### For IT Administrators

#### Large-Scale Deployment

> **Note:** Until v1.0.0 release, large-scale deployment requires building from source on each machine or creating custom packages.

**Windows Active Directory:**
1. Pre-install .NET 8.0 SDK on all machines via Group Policy
2. Clone repository to shared location or use deployment scripts
3. Build and deploy using PowerShell scripts
4. Test on a subset of machines first

**macOS - Jamf Pro:**
1. Create deployment package with .NET 8.0 SDK and build scripts
2. Deploy to computer groups
3. Configure via Configuration Profiles
4. Monitor deployment status

**Linux - Configuration Management:**
1. Use Ansible, Puppet, or Chef for automated deployment
2. Install .NET 8.0 SDK and build dependencies
3. Configure shared resources and permissions
4. Set up monitoring and logging

#### Multi-User Environment Setup

**Shared Installation:**
```bash
# Build and install system-wide
cd dsyme-swarm2
dotnet publish -c Release -r linux-x64 --self-contained src/Teach.fsproj
sudo cp bin/Release/net8.0/linux-x64/publish/Teach /usr/local/bin/teach
sudo chmod +x /usr/local/bin/teach

# Create shared examples directory
sudo mkdir -p /usr/local/share/teach/examples
sudo cp -r examples/* /usr/local/share/teach/examples/
sudo chmod -R 755 /usr/local/share/teach/

# Set up user directories
echo 'export TEACH_EXAMPLES_DIR="/usr/local/share/teach/examples"' | sudo tee -a /etc/profile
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
1. Verify Teach is built and working on all computers
2. Test with a simple program: `dotnet run --project src/Teach.fsproj -- examples/hello.teach`
3. Prepare example programs for the lesson
4. Have troubleshooting contacts ready

**During Class:**
1. Start with basic commands: `dotnet run --project src/Teach.fsproj -- --help`
2. Use interactive mode for demonstrations: `dotnet run --project src/Teach.fsproj -- --interactive`
3. Encourage students to save their work in a consistent location
4. Use examples from the `examples/` directory in the repository

**Student Account Setup:**
```bash
# Create student workspace
mkdir -p ~/teach-projects
cd ~/teach-projects

# Copy examples for practice (adjust path as needed)
cp -r /path/to/dsyme-swarm2/examples/* ./

# Set up first program
echo 'print("Hello, [Student Name]!");' > my-first-program.teach

# Run the program
dotnet run --project /path/to/dsyme-swarm2/src/Teach.fsproj -- my-first-program.teach
```

---

## Verification and Testing

### Quick Verification

After building from source, run these commands to verify everything is working:

```bash
# Check version
dotnet run --project src/Teach.fsproj -- --version

# Run help
dotnet run --project src/Teach.fsproj -- --help

# Test interactive mode
dotnet run --project src/Teach.fsproj -- --interactive
```

**If you created a global command:**
```bash
# Check version
teach --version

# Run help
teach --help

# Test interactive mode
teach --interactive
```

### Comprehensive Testing

**Test 1: Basic Program Execution**
```bash
# Create a test file
echo 'print("Installation successful!");' > test.teach

# Run the program (using dotnet run method)
dotnet run --project src/Teach.fsproj -- test.teach

# Or if you created a global command:
# teach test.teach

# Expected output: "Installation successful!"
```

**Test 2: Interactive Mode**
```bash
# Start interactive mode
dotnet run --project src/Teach.fsproj -- --interactive

# In the interactive prompt, type:
# > print("Interactive mode works!")
# > exit
```

**Test 3: Example Programs**
```bash
# Run provided examples
dotnet run --project src/Teach.fsproj -- examples/hello.teach
dotnet run --project src/Teach.fsproj -- examples/calculator.teach

# Expected: Programs run without errors
```

### Performance Testing

**Basic Performance Check:**
```bash
# Time a simple program
time dotnet run --project src/Teach.fsproj -- examples/hello.teach

# Should complete in under 5 seconds (including build time)
```

**Memory Usage Check:**
```bash
# Monitor memory usage (Linux/macOS)
/usr/bin/time -v dotnet run --project src/Teach.fsproj -- examples/hello.teach

# Build from source may use more memory than final release
```

---

## Troubleshooting

### Common Issues and Solutions

#### "teach: command not found"

**Cause:** You haven't created a global `teach` command or it's not in your system PATH.

**Solutions:**
1. **Use the full dotnet command:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --help
   ```

2. **Create a global command** (see installation instructions above)

3. **If you created a global command, check installation location:**
   ```bash
   which teach
   ls -la /usr/local/bin/teach
   ```

4. **Manually add to PATH (if you created a global command):**
   ```bash
   export PATH="/usr/local/bin:$PATH"
   echo 'export PATH="/usr/local/bin:$PATH"' >> ~/.bashrc
   ```

#### ".NET SDK not found" or "dotnet: command not found"

**Cause:** Missing .NET 8.0 SDK.

**Solutions:**
1. **Install .NET SDK:**
   - Visit [Microsoft's .NET download page](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Download and install the .NET 8.0 SDK (not just Runtime)
   - Restart your terminal

2. **Verify .NET installation:**
   ```bash
   dotnet --version
   ```

3. **Make sure you have the SDK, not just Runtime:**
   ```bash
   dotnet --list-sdks
   ```

#### "Permission denied" or build failures

**Cause:** File permissions or build environment issues.

**Solutions:**
1. **For global command creation, make executable:**
   ```bash
   chmod +x /usr/local/bin/teach
   ```

2. **For build issues, clean and rebuild:**
   ```bash
   dotnet clean
   dotnet restore
   dotnet build src/Teach.fsproj
   ```

3. **Check file permissions:**
   ```bash
   ls -la /usr/local/bin/teach  # If you created a global command
   ls -la src/  # Check source directory permissions
   ```

#### Programs don't run correctly

**Cause:** Syntax errors, missing files, or incorrect command usage.

**Solutions:**
1. **Check syntax and help:**
   ```bash
   dotnet run --project src/Teach.fsproj -- --help
   dotnet run --project src/Teach.fsproj -- --interactive
   ```

2. **Verify file exists:**
   ```bash
   ls -la yourprogram.teach
   ```

3. **Check file contents:**
   ```bash
   cat yourprogram.teach
   ```

4. **Make sure you're in the correct directory:**
   ```bash
   pwd  # Should show the dsyme-swarm2 directory
   ls src/Teach.fsproj  # Should exist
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
1. Built-in help: `dotnet run --project src/Teach.fsproj -- --help`
2. This guide and documentation
3. Example programs in `examples/` directory

**Community Support:**
1. GitHub Issues: [Report problems](https://github.com/githubnext/dsyme-swarm2/issues)
2. GitHub Discussions: [Ask questions](https://github.com/githubnext/dsyme-swarm2/discussions)
3. Documentation: [Full documentation](https://github.com/githubnext/dsyme-swarm2/blob/main/README.md)

---

## Getting Started

### Your First Program

Once you have built Teach from source, create your first program:

```bash
# Create a new file
echo 'print("Hello, World!");' > hello.teach

# Run your program
dotnet run --project src/Teach.fsproj -- hello.teach

# Or if you created a global command:
# teach hello.teach
```

### Interactive Learning

Start the interactive mode to experiment:

```bash
dotnet run --project src/Teach.fsproj -- --interactive

# Or if you created a global command:
# teach --interactive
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

1. **Explore Examples:** Run programs in the `examples/` directory:
   ```bash
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   dotnet run --project src/Teach.fsproj -- examples/calculator.teach
   ```
2. **Try Tutorials:** Work through the tutorial series in the `tutorials/` directory
3. **Join Community:** Participate in discussions and ask questions
4. **Contribute:** Help improve Teach by reporting issues or contributing code
5. **Stay Updated:** Watch for the v1.0.0 release for easier installation options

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
# Pull latest changes from repository
cd dsyme-swarm2
git pull origin main

# Rebuild the project
dotnet build src/Teach.fsproj

# Package managers (available with v1.0.0 release)
# brew upgrade teach          # macOS
# choco upgrade teach         # Windows
# sudo apt update && sudo apt upgrade teach  # Linux
```

**Uninstalling:**
```bash
# Remove the repository
rm -rf dsyme-swarm2

# If you created a global command, remove it
sudo rm /usr/local/bin/teach

# Package managers (available with v1.0.0 release)
# brew uninstall teach        # macOS
# choco uninstall teach       # Windows
# sudo apt remove teach       # Linux
```

---

## Appendix

### System Requirements Summary

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| **OS** | Windows 10, macOS 10.15, Ubuntu 18.04+ | Latest stable versions |
| **Memory** | 512 MB RAM | 1 GB RAM |
| **Storage** | 200 MB | 500 MB |
| **Processor** | x64 compatible | Any modern processor |
| **Runtime** | .NET 8.0 SDK | .NET 8.0 or later |

### Installation Checklist

**Pre-Installation:**
- [ ] Verify system requirements
- [ ] Check network connectivity (if downloading)
- [ ] Obtain necessary permissions
- [ ] Backup important data (if required)

**Installation:**
- [ ] Install .NET 8.0 SDK
- [ ] Clone repository from GitHub
- [ ] Build project with dotnet
- [ ] Test installation

**Post-Installation:**
- [ ] Verify installation with `dotnet run --project src/Teach.fsproj -- --version`
- [ ] Test with example program
- [ ] Set up user workspace
- [ ] Configure environment variables (if needed)

**For Educational Environments:**
- [ ] Test on representative hardware
- [ ] Verify network security requirements
- [ ] Train relevant staff
- [ ] Prepare troubleshooting procedures
- [ ] Document local configuration

---

*This guide was created to help educators, students, and administrators successfully install and deploy the Teach programming language. For technical details or advanced configuration, refer to the [technical installation guide](INSTALLATION.md).*

**Version:** Pre-release (v1.0.0 coming soon)  
**Last Updated:** July 13, 2025  
**Maintained by:** Teach Language Project Team

---

> **🚀 Looking forward to v1.0.0?** The official v1.0.0 release will include pre-built binaries, package manager support, and streamlined installation. Until then, building from source ensures you have the latest features and improvements. Watch our [GitHub repository](https://github.com/githubnext/dsyme-swarm2) for release announcements!