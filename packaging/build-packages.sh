#!/bin/bash

# Teach Language - Package Build Script
# Builds distribution packages for various package managers

set -e

# Configuration
PROJECT_NAME="Teach"
VERSION=${1:-"1.0.0"}
BUILD_DIR="$(pwd)/packaging/build"
DIST_DIR="$(pwd)/release"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}Building packages for ${PROJECT_NAME} v${VERSION}${NC}"

# Clean previous builds
rm -rf "$BUILD_DIR"
mkdir -p "$BUILD_DIR"

# Ensure we have the release binaries
if [ ! -d "$DIST_DIR" ]; then
    echo -e "${YELLOW}Release binaries not found. Building them first...${NC}"
    ./scripts/build-release.sh "$VERSION"
fi

# Build Debian package
build_debian_package() {
    echo -e "${YELLOW}Building Debian package...${NC}"
    
    local deb_dir="$BUILD_DIR/debian"
    local deb_root="$deb_dir/teach_${VERSION}_amd64"
    
    mkdir -p "$deb_root/DEBIAN"
    mkdir -p "$deb_root/usr/local/bin"
    mkdir -p "$deb_root/usr/share/doc/teach"
    mkdir -p "$deb_root/usr/share/teach/examples"
    
    # Copy control files
    cp packaging/debian/control "$deb_root/DEBIAN/"
    cp packaging/debian/postinst "$deb_root/DEBIAN/"
    cp packaging/debian/prerm "$deb_root/DEBIAN/"
    
    # Make scripts executable
    chmod 755 "$deb_root/DEBIAN/postinst"
    chmod 755 "$deb_root/DEBIAN/prerm"
    
    # Extract and copy binary
    cd "$DIST_DIR"
    tar -xzf "Teach-${VERSION}-linux-x64.tar.gz"
    cp "linux-x64/Teach" "$deb_root/usr/local/bin/teach"
    cp "linux-x64/README.md" "$deb_root/usr/share/doc/teach/"
    cp "linux-x64/SPECIFICATION.md" "$deb_root/usr/share/doc/teach/"
    cp "linux-x64/BUILD.md" "$deb_root/usr/share/doc/teach/"
    cp -r "linux-x64/examples"/* "$deb_root/usr/share/teach/examples/"
    cd - > /dev/null
    
    # Build the package
    dpkg-deb --build "$deb_root" "$BUILD_DIR/teach_${VERSION}_amd64.deb"
    
    echo -e "${GREEN}✓ Debian package built: $BUILD_DIR/teach_${VERSION}_amd64.deb${NC}"
}

# Build RPM package
build_rpm_package() {
    echo -e "${YELLOW}Building RPM package...${NC}"
    
    if ! command -v rpmbuild &> /dev/null; then
        echo -e "${RED}rpmbuild not found. Skipping RPM package build.${NC}"
        return
    fi
    
    local rpm_dir="$BUILD_DIR/rpm"
    mkdir -p "$rpm_dir"/{BUILD,RPMS,SOURCES,SPECS,SRPMS}
    
    # Create spec file
    cat > "$rpm_dir/SPECS/teach.spec" << EOF
Name:           teach
Version:        ${VERSION}
Release:        1%{?dist}
Summary:        Simple programming language designed for educational purposes

License:        MIT
URL:            https://github.com/githubnext/dsyme-swarm2
Source0:        Teach-${VERSION}-linux-x64.tar.gz

BuildArch:      x86_64
Requires:       dotnet-runtime-8.0

%description
Teach is a simple programming language designed for educational purposes.
It aims to introduce programming concepts in an easy-to-understand manner,
making it suitable for beginners.

%prep
%setup -q -n linux-x64

%build
# Nothing to build

%install
rm -rf %{buildroot}
mkdir -p %{buildroot}/usr/local/bin
mkdir -p %{buildroot}/usr/share/doc/teach
mkdir -p %{buildroot}/usr/share/teach/examples

install -m 755 Teach %{buildroot}/usr/local/bin/teach
install -m 644 README.md %{buildroot}/usr/share/doc/teach/
install -m 644 SPECIFICATION.md %{buildroot}/usr/share/doc/teach/
install -m 644 BUILD.md %{buildroot}/usr/share/doc/teach/
cp -r examples/* %{buildroot}/usr/share/teach/examples/

%files
/usr/local/bin/teach
/usr/share/doc/teach/
/usr/share/teach/examples/

%post
echo "Teach programming language has been installed successfully!"
echo "Run 'teach --help' for usage information."

%changelog
* $(date +'%a %b %d %Y') Teach Language Project - ${VERSION}-1
- Initial RPM package
EOF
    
    # Copy source
    cp "$DIST_DIR/Teach-${VERSION}-linux-x64.tar.gz" "$rpm_dir/SOURCES/"
    
    # Build the package
    rpmbuild --define "_topdir $rpm_dir" -ba "$rpm_dir/SPECS/teach.spec"
    
    # Copy the built RPM
    cp "$rpm_dir/RPMS/x86_64/teach-${VERSION}-1."*.rpm "$BUILD_DIR/"
    
    echo -e "${GREEN}✓ RPM package built${NC}"
}

# Build Homebrew formula
build_homebrew_formula() {
    echo -e "${YELLOW}Updating Homebrew formula...${NC}"
    
    # Calculate checksums
    local macos_x64_sha256=$(sha256sum "$DIST_DIR/Teach-${VERSION}-macos-x64.tar.gz" | cut -d' ' -f1)
    local macos_arm64_sha256=$(sha256sum "$DIST_DIR/Teach-${VERSION}-macos-arm64.tar.gz" | cut -d' ' -f1)
    local linux_x64_sha256=$(sha256sum "$DIST_DIR/Teach-${VERSION}-linux-x64.tar.gz" | cut -d' ' -f1)
    
    # Update the formula with actual checksums
    sed -i "s/version \".*\"/version \"${VERSION}\"/" packaging/homebrew/teach.rb
    sed -i "s/sha256 \"TBD\" # Update with actual SHA256/sha256 \"${macos_x64_sha256}\"/" packaging/homebrew/teach.rb
    
    # Copy to build directory
    cp packaging/homebrew/teach.rb "$BUILD_DIR/"
    
    echo -e "${GREEN}✓ Homebrew formula updated: $BUILD_DIR/teach.rb${NC}"
}

# Build Chocolatey package
build_chocolatey_package() {
    echo -e "${YELLOW}Building Chocolatey package...${NC}"
    
    if ! command -v choco &> /dev/null; then
        echo -e "${RED}Chocolatey not found. Skipping Chocolatey package build.${NC}"
        return
    fi
    
    local choco_dir="$BUILD_DIR/chocolatey"
    mkdir -p "$choco_dir"
    
    # Copy package files
    cp -r packaging/chocolatey/* "$choco_dir/"
    
    # Update checksums
    local windows_sha256=$(sha256sum "$DIST_DIR/Teach-${VERSION}-windows-x64.zip" | cut -d' ' -f1)
    sed -i "s/\$checksum64 = 'TBD'/\$checksum64 = '${windows_sha256}'/" "$choco_dir/tools/chocolateyinstall.ps1"
    sed -i "s/<version>.*<\/version>/<version>${VERSION}<\/version>/" "$choco_dir/teach.nuspec"
    
    # Build the package
    cd "$choco_dir"
    choco pack teach.nuspec
    cd - > /dev/null
    
    # Copy to build directory
    cp "$choco_dir/teach.${VERSION}.nupkg" "$BUILD_DIR/"
    
    echo -e "${GREEN}✓ Chocolatey package built: $BUILD_DIR/teach.${VERSION}.nupkg${NC}"
}

# Build all packages
main() {
    echo "Building packages for version: $VERSION"
    echo "Build directory: $BUILD_DIR"
    echo "Distribution directory: $DIST_DIR"
    echo ""
    
    # Build packages based on available tools
    if command -v dpkg-deb &> /dev/null; then
        build_debian_package
    else
        echo -e "${YELLOW}dpkg-deb not found. Skipping Debian package build.${NC}"
    fi
    
    build_rpm_package
    build_homebrew_formula
    build_chocolatey_package
    
    echo ""
    echo -e "${GREEN}Package build complete!${NC}"
    echo -e "${GREEN}Built packages:${NC}"
    ls -la "$BUILD_DIR"
    
    echo ""
    echo -e "${GREEN}Package installation instructions:${NC}"
    echo "Debian/Ubuntu: sudo dpkg -i $BUILD_DIR/teach_${VERSION}_amd64.deb"
    echo "macOS: brew install $BUILD_DIR/teach.rb"
    echo "Windows: choco install $BUILD_DIR/teach.${VERSION}.nupkg"
}

# Run main function
main