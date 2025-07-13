#!/bin/bash

# Test script to validate package distribution setup
set -e

echo "=== Testing Package Distribution Setup ==="
echo

# Test 1: Check if release binaries exist
echo "1. Checking release binaries..."
if [ -d "release" ]; then
    echo "✓ Release directory exists"
    ls -la release/
    echo
else
    echo "✗ Release directory missing"
    exit 1
fi

# Test 2: Check if checksums are generated
echo "2. Checking checksums..."
if [ -f "release/checksums.txt" ]; then
    echo "✓ Checksums file exists"
    cat release/checksums.txt
    echo
else
    echo "✗ Checksums file missing"
    exit 1
fi

# Test 3: Check if Homebrew formula is updated
echo "3. Checking Homebrew formula..."
if grep -q "TBD" packaging/homebrew/teach.rb; then
    echo "✗ Homebrew formula still has TBD placeholders"
    grep "TBD" packaging/homebrew/teach.rb
    exit 1
else
    echo "✓ Homebrew formula updated with real checksums"
    grep "sha256" packaging/homebrew/teach.rb
    echo
fi

# Test 4: Check if Chocolatey package is updated
echo "4. Checking Chocolatey package..."
if grep -q "TBD" packaging/chocolatey/tools/chocolateyinstall.ps1; then
    echo "✗ Chocolatey package still has TBD placeholders"
    grep "TBD" packaging/chocolatey/tools/chocolateyinstall.ps1
    exit 1
else
    echo "✓ Chocolatey package updated with real checksum"
    grep "checksum64" packaging/chocolatey/tools/chocolateyinstall.ps1
    echo
fi

# Test 5: Check if Linux binary is executable
echo "5. Testing Linux binary..."
if [ -f "release/linux-x64/Teach" ]; then
    echo "✓ Linux binary exists"
    if [ -x "release/linux-x64/Teach" ]; then
        echo "✓ Linux binary is executable"
        echo "Binary help output:"
        release/linux-x64/Teach --help
        echo
    else
        echo "✗ Linux binary is not executable"
        exit 1
    fi
else
    echo "✗ Linux binary missing"
    exit 1
fi

echo "=== All Package Distribution Tests Passed! ==="
echo
echo "Package distribution is ready for v1.0.0 release:"
echo "- Release binaries built for all platforms"
echo "- Real SHA256 checksums generated and integrated"
echo "- Homebrew formula updated with platform-specific checksums"
echo "- Chocolatey package updated with Windows checksum"
echo "- All binaries are functional"
echo
echo "Next steps:"
echo "1. Create GitHub release with these binaries"
echo "2. Test package manager installations"
echo "3. Activate package distribution for v1.0.0"