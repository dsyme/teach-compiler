# Release Process Guide

This document provides a comprehensive guide for managing releases of the Teach programming language.

## Quick Reference

### Common Commands

```bash
# Check current version
./scripts/version-management.sh current

# Set new version
./scripts/version-management.sh set 1.0.0

# Bump version
./scripts/version-management.sh bump minor

# Prepare release
./scripts/version-management.sh prepare-release 1.0.0

# Create and push tag
./scripts/version-management.sh create-tag 1.0.0

# Build release artifacts
./scripts/build-release.sh 1.0.0

# Build packages
./packaging/build-packages.sh 1.0.0
```

### Release Schedule

- **Major Releases**: Annually (summer, before academic year)
- **Minor Releases**: Quarterly
- **Patch Releases**: As needed for critical fixes
- **LTS Releases**: Every 2 years

## Pre-Release Preparation

### 1. Planning Phase (2-3 weeks before)

1. **Create Release Milestone**
   - Set target date
   - Identify features and fixes
   - Assign release manager

2. **Feature Freeze**
   - Set feature freeze date (2 weeks before release)
   - Complete all planned features
   - Focus on bug fixes and testing

3. **Documentation Review**
   - Update README.md
   - Review tutorial content
   - Update instructor resources
   - Check example programs

### 2. Version Management

1. **Update Version Numbers**
   ```bash
   # Set the target version
   ./scripts/version-management.sh set 1.0.0
   
   # Verify consistency
   ./scripts/version-management.sh validate
   ```

2. **Update Changelog**
   - Add release notes to CHANGELOG.md
   - Include breaking changes
   - Highlight educational improvements

3. **Create Release Branch**
   ```bash
   git checkout -b release/v1.0.0
   git push origin release/v1.0.0
   ```

### 3. Testing and Validation

1. **Automated Testing**
   - All CI/CD tests must pass
   - Cross-platform compatibility
   - Performance benchmarks

2. **Educational Testing**
   - Validate all tutorials
   - Test example programs
   - Verify installation process

3. **Security Review**
   - Security scan completion
   - Vulnerability assessment
   - Code review

## Release Execution

### 1. Automated Release (Recommended)

1. **Via GitHub UI**
   - Go to Actions tab
   - Select "Enhanced Release" workflow
   - Click "Run workflow"
   - Enter version (e.g., 1.0.0)
   - Check "Create and push git tag" if needed
   - Click "Run workflow"

2. **Via Git Tag**
   ```bash
   # Create and push tag to trigger release
   git tag -a v1.0.0 -m "Release v1.0.0"
   git push origin v1.0.0
   ```

### 2. Manual Release Process

1. **Prepare Release Files**
   ```bash
   # Set version in all files
   ./scripts/version-management.sh prepare-release 1.0.0
   
   # Build release artifacts
   ./scripts/build-release.sh 1.0.0
   
   # Build packages
   ./packaging/build-packages.sh 1.0.0
   ```

2. **Create Git Tag**
   ```bash
   ./scripts/version-management.sh create-tag 1.0.0
   ```

3. **Create GitHub Release**
   - Go to GitHub Releases page
   - Click "Draft a new release"
   - Select the tag
   - Fill in release notes
   - Upload artifacts
   - Publish release

## Post-Release Tasks

### 1. Monitoring

1. **Check Release Success**
   - Verify all artifacts uploaded
   - Test download links
   - Validate checksums

2. **Monitor Issues**
   - Watch for bug reports
   - Monitor community feedback
   - Track download metrics

### 2. Communication

1. **Update Documentation**
   - Update website with new version
   - Refresh installation guides
   - Update educational resources

2. **Community Announcement**
   - Post release announcement
   - Update social media
   - Notify educational partners

### 3. Package Manager Updates

1. **Homebrew**
   ```bash
   # Formula is automatically updated by build process
   # Verify brew install teach works
   ```

2. **Chocolatey**
   ```bash
   # Package is built by release process
   # Submit to community repository if needed
   ```

3. **Debian/Ubuntu**
   ```bash
   # Package is built by release process
   # Submit to appropriate repositories
   ```

## Hotfix Process

### 1. Identify Critical Issue

1. **Assess Severity**
   - Security vulnerability
   - Critical functionality broken
   - Educational content issues

2. **Create Hotfix Branch**
   ```bash
   git checkout v1.0.0
   git checkout -b hotfix/v1.0.1
   ```

### 2. Implement Fix

1. **Make Minimal Changes**
   - Fix only the critical issue
   - Avoid unrelated changes
   - Test thoroughly

2. **Update Version**
   ```bash
   ./scripts/version-management.sh set 1.0.1
   ```

### 3. Release Hotfix

1. **Test Fix**
   - Verify fix works
   - Ensure no regression
   - Test on affected platforms

2. **Release Process**
   ```bash
   # Merge to main
   git checkout main
   git merge hotfix/v1.0.1
   
   # Create release
   ./scripts/version-management.sh create-tag 1.0.1
   ```

## Version Management Details

### Semantic Versioning Rules

1. **MAJOR (X.0.0)**
   - Breaking changes to language syntax
   - Incompatible API changes
   - Removal of deprecated features

2. **MINOR (0.X.0)**
   - New features (backward compatible)
   - Educational content additions
   - Performance improvements

3. **PATCH (0.0.X)**
   - Bug fixes
   - Documentation updates
   - Small educational improvements

### Pre-release Versions

1. **Alpha (1.0.0-alpha.1)**
   - Early development
   - Incomplete features
   - Internal testing

2. **Beta (1.0.0-beta.1)**
   - Feature complete
   - Community testing
   - Educational partner feedback

3. **Release Candidate (1.0.0-rc.1)**
   - Final testing
   - Bug fixes only
   - Production ready

## Educational Considerations

### Academic Year Alignment

1. **Summer Releases (Major)**
   - June-July release window
   - Allows setup before fall semester
   - Time for teacher training

2. **Winter Releases (Minor)**
   - December-January release window
   - Spring semester preparation
   - Holiday break setup time

3. **Avoid Mid-Semester**
   - No breaking changes during teaching
   - Maintain stability
   - Focus on bug fixes

### Teacher Communication

1. **Advance Notice**
   - 60 days for major releases
   - 30 days for minor releases
   - Immediate for critical fixes

2. **Migration Support**
   - Detailed upgrade guides
   - Compatibility information
   - Direct support channels

3. **Training Materials**
   - Updated tutorials
   - New feature explanations
   - Classroom integration tips

## Troubleshooting

### Common Issues

1. **Version Inconsistency**
   ```bash
   # Check for mismatched versions
   ./scripts/version-management.sh validate
   
   # Fix inconsistencies
   ./scripts/version-management.sh set 1.0.0
   ```

2. **Build Failures**
   - Check CI/CD logs
   - Verify dependencies
   - Test locally first

3. **Package Issues**
   - Validate checksums
   - Test installation
   - Check platform compatibility

### Recovery Procedures

1. **Failed Release**
   - Delete problematic tag
   - Fix issues
   - Restart release process

2. **Corrupted Artifacts**
   - Rebuild from source
   - Regenerate checksums
   - Re-upload to GitHub

3. **Package Problems**
   - Rebuild packages
   - Test installation
   - Update package managers

## Best Practices

### Quality Assurance

1. **Test Everything**
   - All platforms
   - All installation methods
   - All educational content

2. **Validate Thoroughly**
   - Checksums match
   - Documentation accurate
   - Examples work

3. **Monitor Closely**
   - First 48 hours critical
   - Community feedback
   - Issue tracking

### Communication

1. **Clear Messaging**
   - What's new
   - What's changed
   - How to upgrade

2. **Multiple Channels**
   - GitHub releases
   - Documentation
   - Social media

3. **Educational Focus**
   - Teacher impact
   - Student benefits
   - Classroom implications

### Continuous Improvement

1. **Learn from Each Release**
   - Document lessons learned
   - Improve processes
   - Update documentation

2. **Automate More**
   - Reduce manual steps
   - Increase reliability
   - Save time

3. **Community Feedback**
   - Listen to users
   - Incorporate suggestions
   - Maintain quality

This guide ensures consistent, high-quality releases that support the educational mission of the Teach programming language.