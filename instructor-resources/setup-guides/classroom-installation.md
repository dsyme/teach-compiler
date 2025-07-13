# Classroom Installation Guide for Teach Programming Language

## Overview

This guide provides step-by-step instructions for installing the Teach programming language in classroom environments. It covers installation for multiple operating systems, bulk deployment strategies, and common troubleshooting scenarios.

## Quick Start Checklist

- [ ] **Verify system requirements** for all classroom computers
- [ ] **Test installation** on one computer first
- [ ] **Document network requirements** with IT department
- [ ] **Prepare backup plan** for installation failures
- [ ] **Create standard user accounts** if needed
- [ ] **Test with sample program** to verify installation
- [ ] **Prepare student quick-reference** for accessing Teach

## System Requirements

### Minimum Requirements
- **Operating System**: Windows 10/11, macOS 10.14+, or Linux (Ubuntu 18.04+)
- **RAM**: 2 GB available memory
- **Storage**: 500 MB free disk space
- **Network**: Internet connection for initial installation
- **Permissions**: Administrator/sudo access for installation

### Recommended for Classroom Use
- **RAM**: 4 GB+ for smoother performance
- **Storage**: 1 GB+ for student project files
- **Network**: Stable broadband connection
- **Backup Storage**: Network drive or cloud storage for student work

## Installation Methods

### Method 1: Automated Script Installation (Recommended)

This is the fastest method for most classroom computers.

#### **Windows Installation**
**Prerequisites**: Administrator access, PowerShell enabled

1. **Open PowerShell as Administrator**
   - Press `Windows + X`
   - Select "Windows PowerShell (Admin)"

2. **Run installation script**:
   ```powershell
   iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
   ```

3. **Verify installation**:
   ```powershell
   teach --version
   ```

#### **macOS Installation**
**Prerequisites**: Administrator access, Terminal app

1. **Open Terminal**
   - Press `Cmd + Space`, type "Terminal", press Enter

2. **Run installation script**:
   ```bash
   curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
   ```

3. **Verify installation**:
   ```bash
   teach --version
   ```

#### **Linux Installation**
**Prerequisites**: sudo access, internet connection

1. **Open Terminal**
   - Use Ctrl+Alt+T or find Terminal in applications

2. **Run installation script**:
   ```bash
   curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
   ```

3. **Verify installation**:
   ```bash
   teach --version
   ```

### Method 2: Package Manager Installation

For schools that prefer using established package managers.

#### **Windows - Chocolatey**
**Prerequisites**: Chocolatey package manager installed

```powershell
choco install teach
```

#### **macOS - Homebrew**
**Prerequisites**: Homebrew package manager installed

```bash
brew install teach
```

#### **Linux - APT (Debian/Ubuntu)**
**Note**: May require adding custom repository

```bash
sudo apt update
sudo apt install teach
```

### Method 3: Manual Installation

For environments with restricted internet access or special requirements.

#### **Download and Install**
1. **Download** appropriate installer from [GitHub Releases](https://github.com/githubnext/dsyme-swarm2/releases)
2. **Choose the right version**:
   - Windows: `teach-windows-x64.msi`
   - macOS: `teach-macos.pkg`
   - Linux: `teach-linux-x64.deb` or `teach-linux-x64.tar.gz`
3. **Install** using your operating system's standard method
4. **Verify** installation with `teach --version`

## Bulk Deployment Strategies

### For IT Administrators

#### **Windows Domain Networks**
**Using Group Policy and MSI packages**:

1. **Download MSI installer** from releases page
2. **Test installation** on representative machines
3. **Deploy via Group Policy** software installation
4. **Create logon script** to verify installation
5. **Monitor deployment** through administrative tools

**Sample PowerShell deployment script**:
```powershell
# Check if Teach is already installed
if (Get-Command teach -ErrorAction SilentlyContinue) {
    Write-Host "Teach is already installed"
    exit 0
}

# Download and install Teach
$url = "https://github.com/githubnext/dsyme-swarm2/releases/latest/download/teach-windows-x64.msi"
$output = "$env:TEMP\teach-installer.msi"
Invoke-WebRequest -Uri $url -OutFile $output
Start-Process msiexec.exe -Wait -ArgumentList '/I', $output, '/quiet'
Remove-Item $output

# Verify installation
teach --version
```

#### **macOS Networks**
**Using Apple Remote Desktop or Jamf**:

1. **Package the installer** using your MDM solution
2. **Test deployment** on pilot machines
3. **Deploy to computer groups** in phases
4. **Verify installation** remotely

#### **Linux Networks**
**Using configuration management tools**:

**Ansible playbook example**:
```yaml
- name: Install Teach Programming Language
  hosts: classroom_computers
  become: yes
  tasks:
    - name: Download Teach installer
      get_url:
        url: https://github.com/githubnext/dsyme-swarm2/releases/latest/download/teach-linux-x64.deb
        dest: /tmp/teach.deb
    
    - name: Install Teach
      apt:
        deb: /tmp/teach.deb
        
    - name: Verify installation
      command: teach --version
      register: teach_version
      
    - name: Display version
      debug:
        var: teach_version.stdout
```

## Network Configuration

### Firewall Requirements

**Outbound connections needed**:
- **HTTPS (443)**: For downloading packages and updates
- **HTTP (80)**: For some package repositories
- **DNS (53)**: For resolving download URLs

**No inbound connections required** for basic Teach operation.

### Proxy Configuration

For schools behind web proxies:

#### **Configure proxy settings**:
```bash
# Set environment variables (Linux/macOS)
export HTTP_PROXY=http://proxy.school.edu:8080
export HTTPS_PROXY=http://proxy.school.edu:8080

# Or configure in PowerShell (Windows)
$env:HTTP_PROXY="http://proxy.school.edu:8080"
$env:HTTPS_PROXY="http://proxy.school.edu:8080"
```

#### **Alternative: Download offline installer**
For restrictive networks, download installers on unrestricted computer and transfer via USB/network share.

## Classroom Setup Verification

### Installation Test Program

Create this test file on each computer to verify installation:

**File: `test-installation.teach`**
```teach
// Installation test program
function testInstallation() {
    print("Teach Programming Language");
    print("Installation successful!");
    print("Computer: " + getComputerName());
    print("Ready for students!");
}

testInstallation();
```

**Run the test**:
```bash
teach test-installation.teach
```

**Expected output**:
```
Teach Programming Language
Installation successful!
Computer: [computer name]
Ready for students!
```

### Batch Testing Script

**Windows PowerShell script for testing multiple computers**:
```powershell
# Test Teach installation on classroom computers
$computers = @("PC-01", "PC-02", "PC-03", "PC-04", "PC-05")
$testResults = @()

foreach ($computer in $computers) {
    try {
        $result = Invoke-Command -ComputerName $computer -ScriptBlock {
            teach --version
        }
        $testResults += [PSCustomObject]@{
            Computer = $computer
            Status = "Success"
            Version = $result
        }
    }
    catch {
        $testResults += [PSCustomObject]@{
            Computer = $computer
            Status = "Failed"
            Error = $_.Exception.Message
        }
    }
}

$testResults | Format-Table -AutoSize
```

## User Account Configuration

### Student Account Setup

#### **Standard User Permissions**
Students need:
- **Read/Execute** access to Teach installation directory
- **Read/Write** access to their document folders
- **No administrator** privileges required for normal use

#### **Recommended Folder Structure**
```
Student Documents/
├── Programming/
│   ├── Lesson01/
│   ├── Lesson02/
│   ├── Projects/
│   └── Examples/
└── [Other school folders]
```

#### **Template Account Creation**
1. **Create master student account** with proper folder structure
2. **Install and test Teach** on the template account
3. **Copy profile to all student accounts** using your school's standard method

### Teacher Account Setup

#### **Enhanced Permissions**
Teachers may need:
- **Administrator access** for installing updates
- **Network access** to all student computers for assistance
- **Shared folder access** for distributing assignments

#### **Recommended Tools**
- **Remote desktop software** for helping students
- **File sharing system** for distributing code examples
- **Screen sharing software** for demonstrations

## Common Installation Issues

### Issue 1: Permission Denied Errors

**Symptoms**: Installation fails with "Access denied" or "Permission denied"

**Solutions**:
- **Run installer as administrator** (Windows) or with sudo (Linux/macOS)
- **Check user account permissions** in domain environments
- **Temporarily disable antivirus** during installation (if approved by IT)
- **Use alternative installation method** (package manager vs. script)

### Issue 2: Network Connectivity Problems

**Symptoms**: Download fails or times out

**Solutions**:
- **Verify internet connection** on the target computer
- **Check proxy settings** and configure if necessary
- **Download installer manually** and install offline
- **Contact IT department** about firewall restrictions

### Issue 3: Antivirus/Security Software Interference

**Symptoms**: Installation completes but Teach won't run

**Solutions**:
- **Add Teach to antivirus exceptions** (coordinate with IT)
- **Check Windows Defender** or other security software logs
- **Verify executable permissions** haven't been restricted
- **Test with security software temporarily disabled** (with IT approval)

### Issue 4: PATH Environment Variable Issues

**Symptoms**: "teach: command not found" after installation

**Solutions**:
- **Check PATH variable** includes Teach installation directory
- **Restart terminal/command prompt** to reload environment
- **Log out and back in** to refresh user environment
- **Manually add to PATH** if automatic addition failed

**Manual PATH configuration**:

**Windows**:
1. Open System Properties → Advanced → Environment Variables
2. Add Teach installation directory to System PATH
3. Typical path: `C:\Program Files\Teach\bin`

**macOS/Linux**:
```bash
# Add to ~/.bashrc or ~/.zshrc
export PATH="/usr/local/bin/teach:$PATH"
```

## Maintenance and Updates

### Regular Maintenance Tasks

#### **Monthly Checks**
- [ ] **Verify Teach still works** on all classroom computers
- [ ] **Check for updates** to Teach language
- [ ] **Clean temporary files** and student project folders
- [ ] **Test network connectivity** and download speeds

#### **Semester/Annual Tasks**
- [ ] **Update to latest Teach version** during breaks
- [ ] **Refresh student account templates** with new tools
- [ ] **Update installation documentation** with lessons learned
- [ ] **Train new staff** on Teach classroom management

### Update Procedures

#### **Testing Updates**
1. **Test new version** on instructor computer first
2. **Verify compatibility** with existing lesson plans
3. **Check all features** used in curriculum
4. **Document any changes** needed for instruction

#### **Deploying Updates**
1. **Schedule update** during non-class time
2. **Update computers in batches** to minimize disruption
3. **Test each batch** before moving to next group
4. **Maintain rollback plan** in case of issues

## Emergency Procedures

### Backup Plans for Class Time

#### **If Installation Fails During Class**
1. **Use pre-installed backup computers** if available
2. **Pair students** to share working computers
3. **Switch to unplugged activities** (paper coding exercises)
4. **Use online Teach simulator** if available
5. **Demonstrate on teacher computer** with screen sharing

#### **Quick Installation Recovery**
```bash
# Emergency reinstall script (Windows PowerShell)
Remove-Item -Force "C:\Program Files\Teach" -Recurse -ErrorAction SilentlyContinue
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
teach --version
```

### Contact Information for Support

#### **Internal Support**
- **IT Help Desk**: [Your school's IT contact]
- **Computer Lab Manager**: [Lab manager contact]
- **Department Chair**: [Department contact]

#### **External Support**
- **Teach Documentation**: [Link to official docs]
- **Community Forums**: [Link to support forums]
- **GitHub Issues**: [Link to issue tracker]

## Appendix

### Installation Command Reference

| Operating System | Quick Install Command |
|------------------|----------------------|
| Windows PowerShell | `iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb \| iex` |
| macOS Terminal | `curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh \| bash` |
| Linux Terminal | `curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh \| bash` |
| Windows Chocolatey | `choco install teach` |
| macOS Homebrew | `brew install teach` |

### File Permissions Checklist

| Component | Required Permission | Notes |
|-----------|-------------------|-------|
| Teach executable | Read, Execute | All users |
| Installation directory | Read | All users |
| Student documents | Read, Write | Per student |
| Temporary files | Read, Write, Delete | All users |
| System PATH | Read | All users |

### Network Requirements Summary

| Protocol | Port | Purpose | Required |
|----------|------|---------|----------|
| HTTPS | 443 | Package downloads | Yes (initial install) |
| HTTP | 80 | Some repositories | Optional |
| DNS | 53 | Name resolution | Yes |

---

**Questions or Issues?**
- Check the [Troubleshooting Guide](./troubleshooting.md) for common problems
- Contact your IT department for network and permission issues
- Refer to the [Instructor Guide](../instructor-guide.md) for teaching strategies

> This installation guide is part of the comprehensive instructor resources for the Teach Programming Language.