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

**👩‍🏫 For Teachers and Students:**

The fastest way to get started with Teach is through our one-line installers:

**Windows (PowerShell):**
```powershell
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

**macOS/Linux (Terminal):**
```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

**🛠️ For IT Administrators:**

Choose package managers for easier deployment and management:
- **Windows:** Chocolatey (`choco install teach`)
- **macOS:** Homebrew (`brew install teach`)
- **Linux:** APT/YUM packages (see [deployment section](#educational-environment-deployment))

---

## Installation Methods

### Method 1: Package Managers (Recommended)

Package managers provide the easiest installation and automatic updates.

#### Windows - Chocolatey

1. **Install Chocolatey** (if not already installed):
   - Open PowerShell as Administrator
   - Run: `Set-ExecutionPolicy Bypass -Scope Process -Force; [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))`

2. **Install Teach:**
   ```powershell
   choco install teach
   ```

3. **Verify installation:**
   ```powershell
   teach --help
   ```

#### macOS - Homebrew

1. **Install Homebrew** (if not already installed):
   ```bash
   /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
   ```

2. **Install Teach:**
   ```bash
   brew tap githubnext/dsyme-swarm2
   brew install teach
   ```

3. **Verify installation:**
   ```bash
   teach --help
   ```

#### Linux - APT (Ubuntu/Debian)

1. **Add repository:**
   ```bash
   # Download and install repository key
   wget -qO - https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/teach-repo-key.gpg | sudo apt-key add -
   
   # Add repository
   echo "deb [arch=amd64] https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/apt stable main" | sudo tee /etc/apt/sources.list.d/teach.list
   ```

2. **Install Teach:**
   ```bash
   sudo apt update
   sudo apt install teach
   ```

3. **Verify installation:**
   ```bash
   teach --help
   ```

### Method 2: Direct Download

For environments without package managers or when you need specific versions.

#### Step 1: Download

Visit the [releases page](https://github.com/githubnext/dsyme-swarm2/releases) and download the appropriate file for your system:

- **Windows:** `Teach-1.0.0-windows-x64.zip`
- **macOS (Intel):** `Teach-1.0.0-macos-x64.tar.gz`
- **macOS (Apple Silicon):** `Teach-1.0.0-macos-arm64.tar.gz`
- **Linux:** `Teach-1.0.0-linux-x64.tar.gz`

#### Step 2: Extract and Install

**Windows:**
1. Right-click the downloaded ZIP file and select "Extract All"
2. Choose `C:\Program Files\Teach` as the destination
3. Add `C:\Program Files\Teach` to your PATH environment variable:
   - Press `Windows + X` and select "System"
   - Click "Advanced system settings"
   - Click "Environment Variables"
   - Under "System variables," find "Path" and click "Edit"
   - Click "New" and add `C:\Program Files\Teach`
   - Click "OK" to save

**macOS:**
1. Open Terminal and navigate to your Downloads folder
2. Extract the file: `tar -xzf Teach-1.0.0-macos-x64.tar.gz`
3. Move to applications: `sudo mv macos-x64/Teach /usr/local/bin/teach`
4. Make executable: `sudo chmod +x /usr/local/bin/teach`

**Linux:**
1. Open Terminal and navigate to your Downloads folder
2. Extract the file: `tar -xzf Teach-1.0.0-linux-x64.tar.gz`
3. Move to system path: `sudo mv linux-x64/Teach /usr/local/bin/teach`
4. Make executable: `sudo chmod +x /usr/local/bin/teach`

---

## Platform-Specific Instructions

### Windows

**System Requirements:**
- Windows 10 or later
- PowerShell 5.1 or later
- .NET 8.0 Runtime (automatically installed with package managers)

**Installation Steps:**

1. **Choose your method:**
   - **Easy:** Use Chocolatey (recommended for most users)
   - **Advanced:** Direct download and manual installation

2. **For School Networks:**
   - Contact your IT administrator for proxy settings
   - May require administrator privileges for installation

3. **Testing:**
   ```powershell
   teach --version
   teach examples/hello.teach
   ```

### macOS

**System Requirements:**
- macOS 10.15 (Catalina) or later
- Intel or Apple Silicon processor
- Terminal access

**Installation Steps:**

1. **Choose your method:**
   - **Easy:** Use Homebrew (recommended)
   - **Advanced:** Direct download and manual installation

2. **Security Settings:**
   - On first run, you may see a security warning
   - Go to System Preferences → Security & Privacy → General
   - Click "Allow Anyway" next to the Teach application

3. **Testing:**
   ```bash
   teach --version
   teach examples/hello.teach
   ```

### Linux

**System Requirements:**
- Ubuntu 18.04+, RHEL 8+, or equivalent
- x64 processor
- Terminal access

**Installation Steps:**

1. **Choose your method:**
   - **Easy:** Use APT/YUM packages (recommended)
   - **Advanced:** Direct download and manual installation

2. **Dependencies:**
   Most distributions include required dependencies, but you may need:
   ```bash
   sudo apt install curl wget tar  # Ubuntu/Debian
   sudo dnf install curl wget tar  # Fedora/RHEL
   ```

3. **Testing:**
   ```bash
   teach --version
   teach examples/hello.teach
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

After installation, run these commands to verify everything is working:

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

# Run the program
teach test.teach

# Expected output: "Installation successful!"
```

**Test 2: Interactive Mode**
```bash
# Start interactive mode
teach --interactive

# In the interactive prompt, type:
# > print("Interactive mode works!")
# > exit
```

**Test 3: Example Programs**
```bash
# Run provided examples
teach examples/hello.teach
teach examples/calculator.teach

# Expected: Programs run without errors
```

### Performance Testing

**Basic Performance Check:**
```bash
# Time a simple program
time teach examples/hello.teach

# Should complete in under 1 second
```

**Memory Usage Check:**
```bash
# Monitor memory usage (Linux/macOS)
/usr/bin/time -v teach examples/hello.teach

# Should use less than 50MB of memory
```

---

## Troubleshooting

### Common Issues and Solutions

#### "teach: command not found"

**Cause:** Teach is not in your system PATH.

**Solutions:**
1. **Restart your terminal** - PATH changes may require a restart
2. **Check installation location:**
   ```bash
   which teach
   ls -la /usr/local/bin/teach
   ```
3. **Manually add to PATH:**
   ```bash
   export PATH="/usr/local/bin:$PATH"
   echo 'export PATH="/usr/local/bin:$PATH"' >> ~/.bashrc
   ```

#### ".NET Runtime not found"

**Cause:** Missing .NET 8.0 Runtime.

**Solutions:**
1. **Install .NET Runtime:**
   - Visit [Microsoft's .NET download page](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Download and install the .NET 8.0 Runtime (not SDK)
   - Restart your terminal

2. **Verify .NET installation:**
   ```bash
   dotnet --version
   ```

#### "Permission denied"

**Cause:** Binary doesn't have execute permissions.

**Solutions:**
1. **Make executable:**
   ```bash
   chmod +x /usr/local/bin/teach
   ```

2. **Check file permissions:**
   ```bash
   ls -la /usr/local/bin/teach
   ```

#### Programs don't run correctly

**Cause:** Syntax errors or missing files.

**Solutions:**
1. **Check syntax:**
   ```bash
   teach --help
   teach --interactive
   ```

2. **Verify file exists:**
   ```bash
   ls -la yourprogram.teach
   ```

3. **Check file contents:**
   ```bash
   cat yourprogram.teach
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

Once Teach is installed, create your first program:

```bash
# Create a new file
echo 'print("Hello, World!");' > hello.teach

# Run your program
teach hello.teach
```

### Interactive Learning

Start the interactive mode to experiment:

```bash
teach --interactive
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
# With package managers
brew upgrade teach          # macOS
choco upgrade teach         # Windows
sudo apt update && sudo apt upgrade teach  # Linux

# Manual updates
# Download latest version from releases page
```

**Uninstalling:**
```bash
# With package managers
brew uninstall teach        # macOS
choco uninstall teach       # Windows
sudo apt remove teach       # Linux

# Manual uninstall
sudo rm /usr/local/bin/teach
rm -rf ~/.local/share/teach
```

---

## Appendix

### System Requirements Summary

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| **OS** | Windows 10, macOS 10.15, Ubuntu 18.04+ | Latest stable versions |
| **Memory** | 512 MB RAM | 1 GB RAM |
| **Storage** | 50 MB | 100 MB |
| **Processor** | x64 compatible | Any modern processor |
| **Runtime** | .NET 8.0 | .NET 8.0 or later |

### Installation Checklist

**Pre-Installation:**
- [ ] Verify system requirements
- [ ] Check network connectivity (if downloading)
- [ ] Obtain necessary permissions
- [ ] Backup important data (if required)

**Installation:**
- [ ] Choose appropriate installation method
- [ ] Follow platform-specific instructions
- [ ] Install required dependencies
- [ ] Add to system PATH

**Post-Installation:**
- [ ] Verify installation with `teach --version`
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

**Version:** 1.0.0  
**Last Updated:** July 13, 2025  
**Maintained by:** Teach Language Project Team