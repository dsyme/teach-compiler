#!/bin/bash

# Teach Language - Release Build Script
# This script builds cross-platform binaries for distribution

set -e

# Configuration
PROJECT_NAME="Teach"
PROJECT_FILE="src/Teach.fsproj"
OUTPUT_DIR="release"
VERSION=${1:-"1.0.0"}

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}Building ${PROJECT_NAME} v${VERSION} for multiple platforms${NC}"

# Clean previous builds
echo -e "${YELLOW}Cleaning previous builds...${NC}"
rm -rf "$OUTPUT_DIR"
mkdir -p "$OUTPUT_DIR"

# Build configurations
declare -A PLATFORMS=(
    ["win-x64"]="windows-x64"
    ["linux-x64"]="linux-x64"
    ["osx-x64"]="macos-x64"
    ["osx-arm64"]="macos-arm64"
)

# Function to build for a platform
build_platform() {
    local runtime=$1
    local platform_name=$2
    
    echo -e "${YELLOW}Building for ${platform_name}...${NC}"
    
    # Create platform-specific output directory
    local platform_dir="$OUTPUT_DIR/$platform_name"
    mkdir -p "$platform_dir"
    
    # Build the project
    dotnet publish "$PROJECT_FILE" \
        -c Release \
        -r "$runtime" \
        --self-contained true \
        -p:PublishSingleFile=true \
        -p:PublishTrimmed=true \
        -p:Version="$VERSION" \
        -o "$platform_dir"
    
    # Copy examples and documentation
    cp -r examples "$platform_dir/"
    cp README.md "$platform_dir/"
    cp BUILD.md "$platform_dir/"
    cp SPECIFICATION.md "$platform_dir/"
    
    # Create platform-specific README
    cat > "$platform_dir/README-INSTALL.md" << EOF
# ${PROJECT_NAME} v${VERSION} - ${platform_name}

## Installation

1. Extract this archive to a directory of your choice
2. Add the directory to your PATH environment variable
3. Run 'teach --help' to verify installation

## Quick Start

Run an example program:
\`\`\`
./teach examples/hello.teach
\`\`\`

Start interactive mode:
\`\`\`
./teach --interactive
\`\`\`

For complete documentation, see README.md and BUILD.md.
EOF
    
    # Create archive
    echo -e "${YELLOW}Creating archive for ${platform_name}...${NC}"
    cd "$OUTPUT_DIR"
    
    if [[ "$runtime" == "win-x64" ]]; then
        zip -r "${PROJECT_NAME}-${VERSION}-${platform_name}.zip" "$platform_name"
    else
        tar -czf "${PROJECT_NAME}-${VERSION}-${platform_name}.tar.gz" "$platform_name"
    fi
    
    cd ..
    
    echo -e "${GREEN}✓ Built ${platform_name}${NC}"
}

# Build for all platforms
for runtime in "${!PLATFORMS[@]}"; do
    build_platform "$runtime" "${PLATFORMS[$runtime]}"
done

# Create checksums
echo -e "${YELLOW}Creating checksums...${NC}"
cd "$OUTPUT_DIR"
sha256sum *.zip *.tar.gz > checksums.txt
cd ..

echo -e "${GREEN}✓ Release build complete!${NC}"
echo -e "${GREEN}Files created in ${OUTPUT_DIR}/:${NC}"
ls -la "$OUTPUT_DIR"

echo -e "${GREEN}Build summary:${NC}"
echo "- Version: $VERSION"
echo "- Platforms: ${PLATFORMS[*]}"
echo "- Output: $OUTPUT_DIR"