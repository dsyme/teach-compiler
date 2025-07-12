#!/bin/bash

# Teach Language - Installation Script
# Cross-platform installer for Teach programming language

set -e

# Configuration
GITHUB_REPO="githubnext/dsyme-swarm2"
INSTALL_DIR="$HOME/.local/bin"
PROGRAM_NAME="teach"
VERSION="latest"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Functions
error() {
    echo -e "${RED}Error: $1${NC}" >&2
    exit 1
}

info() {
    echo -e "${BLUE}Info: $1${NC}"
}

success() {
    echo -e "${GREEN}Success: $1${NC}"
}

warn() {
    echo -e "${YELLOW}Warning: $1${NC}"
}

# Detect platform
detect_platform() {
    local os=$(uname -s)
    local arch=$(uname -m)
    
    case "$os" in
        Linux*)
            case "$arch" in
                x86_64) echo "linux-x64" ;;
                *) error "Unsupported Linux architecture: $arch" ;;
            esac
            ;;
        Darwin*)
            case "$arch" in
                x86_64) echo "macos-x64" ;;
                arm64) echo "macos-arm64" ;;
                *) error "Unsupported macOS architecture: $arch" ;;
            esac
            ;;
        CYGWIN*|MINGW*|MSYS*)
            echo "windows-x64"
            ;;
        *)
            error "Unsupported operating system: $os"
            ;;
    esac
}

# Check dependencies
check_dependencies() {
    local deps=("curl" "tar")
    
    for dep in "${deps[@]}"; do
        if ! command -v "$dep" &> /dev/null; then
            error "Required dependency '$dep' is not installed"
        fi
    done
    
    # Check if unzip is available for Windows
    if [[ "$platform" == "windows-x64" ]] && ! command -v "unzip" &> /dev/null; then
        error "Required dependency 'unzip' is not installed"
    fi
}

# Download and extract
download_and_extract() {
    local download_url
    local filename
    local temp_dir=$(mktemp -d)
    
    # Construct download URL (this would need to be updated when releases are available)
    if [[ "$platform" == "windows-x64" ]]; then
        filename="Teach-${VERSION}-${platform}.zip"
        download_url="https://github.com/${GITHUB_REPO}/releases/download/v${VERSION}/${filename}"
    else
        filename="Teach-${VERSION}-${platform}.tar.gz"
        download_url="https://github.com/${GITHUB_REPO}/releases/download/v${VERSION}/${filename}"
    fi
    
    info "Downloading $filename..."
    
    # For now, since releases aren't available, we'll provide instructions
    warn "Automated download not available yet. Please build from source:"
    echo "1. Clone the repository: git clone https://github.com/${GITHUB_REPO}.git"
    echo "2. Build the project: dotnet build"
    echo "3. Run: dotnet run --project Teach.fsproj"
    echo ""
    echo "Or use the build script:"
    echo "  ./scripts/build-release.sh"
    echo ""
    echo "For manual installation, extract the built binary to: $INSTALL_DIR"
    
    # Uncomment when releases are available:
    # curl -L -o "$temp_dir/$filename" "$download_url" || error "Failed to download $filename"
    # 
    # info "Extracting $filename..."
    # cd "$temp_dir"
    # 
    # if [[ "$platform" == "windows-x64" ]]; then
    #     unzip -q "$filename" || error "Failed to extract $filename"
    # else
    #     tar -xzf "$filename" || error "Failed to extract $filename"
    # fi
    # 
    # # Find the extracted directory
    # local extracted_dir=$(find . -type d -name "*$platform*" | head -1)
    # [[ -z "$extracted_dir" ]] && error "Could not find extracted directory"
    # 
    # info "Installing to $INSTALL_DIR..."
    # mkdir -p "$INSTALL_DIR"
    # 
    # # Copy binary
    # if [[ "$platform" == "windows-x64" ]]; then
    #     cp "$extracted_dir/Teach.exe" "$INSTALL_DIR/teach.exe"
    # else
    #     cp "$extracted_dir/Teach" "$INSTALL_DIR/teach"
    #     chmod +x "$INSTALL_DIR/teach"
    # fi
    # 
    # # Copy documentation
    # local doc_dir="$HOME/.local/share/teach"
    # mkdir -p "$doc_dir"
    # cp -r "$extracted_dir/examples" "$doc_dir/"
    # cp "$extracted_dir"/*.md "$doc_dir/"
    # 
    # # Clean up
    # rm -rf "$temp_dir"
}

# Update PATH
update_path() {
    local shell_config=""
    
    # Determine shell configuration file
    if [[ -n "$BASH_VERSION" ]]; then
        shell_config="$HOME/.bashrc"
    elif [[ -n "$ZSH_VERSION" ]]; then
        shell_config="$HOME/.zshrc"
    else
        shell_config="$HOME/.profile"
    fi
    
    # Check if PATH already contains install directory
    if [[ ":$PATH:" == *":$INSTALL_DIR:"* ]]; then
        info "PATH already contains $INSTALL_DIR"
        return
    fi
    
    # Add to PATH
    echo "export PATH=\"$INSTALL_DIR:\$PATH\"" >> "$shell_config"
    success "Added $INSTALL_DIR to PATH in $shell_config"
    warn "Please restart your terminal or run: source $shell_config"
}

# Verify installation
verify_installation() {
    if [[ "$platform" == "windows-x64" ]]; then
        local teach_cmd="$INSTALL_DIR/teach.exe"
    else
        local teach_cmd="$INSTALL_DIR/teach"
    fi
    
    if [[ -x "$teach_cmd" ]]; then
        success "Installation verified: $teach_cmd"
        info "Run 'teach --help' for usage information"
    else
        error "Installation verification failed"
    fi
}

# Main installation
main() {
    echo -e "${BLUE}Teach Language Installer${NC}"
    echo "========================="
    
    # Parse command line arguments
    while [[ $# -gt 0 ]]; do
        case $1 in
            --version)
                VERSION="$2"
                shift 2
                ;;
            --install-dir)
                INSTALL_DIR="$2"
                shift 2
                ;;
            --help)
                cat << EOF
Teach Language Installer

Usage: $0 [OPTIONS]

Options:
  --version VERSION      Install specific version (default: latest)
  --install-dir DIR      Install to specific directory (default: $HOME/.local/bin)
  --help                 Show this help message

Examples:
  $0                     # Install latest version
  $0 --version 1.0.0     # Install version 1.0.0
  $0 --install-dir /usr/local/bin  # Install to /usr/local/bin
EOF
                exit 0
                ;;
            *)
                error "Unknown option: $1"
                ;;
        esac
    done
    
    # Detect platform
    platform=$(detect_platform)
    info "Detected platform: $platform"
    
    # Check dependencies
    check_dependencies
    
    # Download and extract
    download_and_extract
    
    # Update PATH
    update_path
    
    # Verify installation
    # verify_installation  # Uncomment when releases are available
    
    echo ""
    success "Installation process completed!"
    echo "Next steps:"
    echo "1. Restart your terminal or run: source ~/.bashrc (or ~/.zshrc)"
    echo "2. Run: teach --help"
    echo "3. Try an example: teach examples/hello.teach"
}

# Run main function
main "$@"