# Classroom Installation Guide for Teach Programming Language

This guide provides step-by-step instructions for installing and setting up the Teach programming language in educational environments.

## Prerequisites

- **Operating Systems**: Windows 10/11, macOS 10.14+, or Linux (Ubuntu 18.04+)
- **Hardware**: Minimum 2GB RAM, 500MB disk space
- **Network**: Internet access for initial installation (optional for offline use after setup)
- **User Permissions**: Administrator access for initial installation

## Installation Methods

### Method 1: One-Line Installation (Recommended for Labs)

#### Windows (PowerShell as Administrator)
```powershell
iwr -useb https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 | iex
```

#### macOS/Linux (Terminal)
```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

### Method 2: Package Manager Installation

#### Windows (Chocolatey)
```powershell
choco install teach
```

#### macOS (Homebrew)
```bash
brew install teach
```

#### Ubuntu/Debian
```bash
curl -fsSL https://releases.teach-lang.org/install-deb.sh | sudo bash
```

### Method 3: Manual Installation

1. Download the latest release from the [GitHub releases page](https://github.com/githubnext/dsyme-swarm2/releases)
2. Extract to desired location (e.g., `C:\Program Files\Teach` or `/usr/local/teach`)
3. Add to system PATH
4. Verify installation with `teach --version`

## Classroom-Specific Setup

### Lab Environment Configuration

#### 1. Shared Installation Script
Create a batch file for Windows labs:

```batch
@echo off
echo Installing Teach Programming Language...
powershell -Command "iwr -useb https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 | iex"
echo Installation complete!
pause
```

#### 2. Network Drive Setup (Optional)
For schools with network drives:
1. Install Teach to network location
2. Create wrapper scripts that add network path to PATH
3. Test with sample programs

### Student Account Configuration

#### Windows Student Accounts
```batch
# Add to login script
set PATH=%PATH%;C:\Program Files\Teach
teach --version > nul 2>&1 && echo Teach is ready || echo Please contact IT support
```

#### macOS/Linux Student Accounts
```bash
# Add to .bashrc or .zshrc
export PATH="/usr/local/teach:$PATH"
```

## Verification and Testing

### 1. Basic Installation Test
```bash
teach --version
teach --help
```

### 2. Run Hello World Example
```bash
teach examples/hello.teach
```

### 3. Interactive REPL Test
```bash
teach
# In REPL, type:
print("Hello from the classroom!");
exit;
```

## Troubleshooting Common Issues

### Windows-Specific Issues

**Issue**: "teach is not recognized as an internal or external command"
**Solution**: 
1. Check if Teach is in PATH: `echo %PATH%`
2. Manually add Teach installation directory to PATH
3. Restart command prompt

**Issue**: PowerShell execution policy errors
**Solution**: 
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Network/Firewall Issues

**Issue**: Installation fails due to network restrictions
**Solution**:
1. Download offline installer
2. Work with IT to whitelist required domains
3. Use pre-configured disk images

**Issue**: Programs cannot save files
**Solution**: 
1. Configure write permissions for student directories
2. Set up shared project folders with appropriate permissions

### Permission Issues

**Issue**: Students cannot install software
**Solution**:
1. Pre-install on system image
2. Use portable version that doesn't require admin rights
3. Install to user directory instead of system directory

## School IT Integration

### Group Policy (Windows)
- Deploy via MSI package through Group Policy
- Set up automatic PATH configuration
- Configure firewall rules if needed

### System Images
- Include Teach in base system image
- Test all functionality before deployment
- Document version for support purposes

### Student Data Management
- Configure default save locations
- Set up backup procedures for student work
- Implement version control for advanced classes

## Performance Considerations

### Lab Computer Specifications
- **Minimum**: 2GB RAM, dual-core processor
- **Recommended**: 4GB RAM, quad-core processor
- **Storage**: 1GB free space per 30 students

### Concurrent Usage
- Teach is lightweight and supports many concurrent users
- Each student session uses approximately 50-100MB RAM
- Network installations may have slight performance impact

## Security Considerations

### Student Safety
- Teach programs run in sandboxed environment
- No network access capabilities
- File system access limited to project directories

### Data Privacy
- No telemetry or data collection
- Student work stays on local systems
- FERPA compliant when properly configured

## Backup and Maintenance

### Regular Maintenance Tasks
1. **Weekly**: Check for software updates
2. **Monthly**: Clean temporary files and student directories
3. **Semester**: Full backup of student work and configuration

### Update Process
```bash
# Check for updates
teach --check-updates

# Update via package manager
choco upgrade teach  # Windows
brew upgrade teach   # macOS
apt update && apt upgrade teach  # Linux
```

## Getting Help

### For Technical Issues
1. Check this troubleshooting guide
2. Contact your school's IT department
3. Submit issues on the [GitHub repository](https://github.com/githubnext/dsyme-swarm2/issues)

### For Educational Support
1. Review the instructor resources in this directory
2. Join the educator community forums
3. Contact the Teach education team

## Quick Reference Card

Print and laminate this reference for each classroom:

```
TEACH PROGRAMMING LANGUAGE - QUICK REFERENCE

Start Interactive Mode: teach
Run a Program: teach filename.teach
Get Help: teach --help
Check Version: teach --version

Basic Program Structure:
function main() {
    print("Hello, World!");
}
main();

Common Commands in REPL:
help - Show help
exit - Exit REPL
clear - Clear screen
```

---

**Last Updated**: December 2025  
**Version Compatibility**: Teach v1.0+  
**Tested Environments**: Windows 10/11, macOS 12+, Ubuntu 20.04+