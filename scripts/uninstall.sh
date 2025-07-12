#!/bin/bash

# Teach Language - Uninstall Script
# Removes Teach programming language from the system

set -e

# Configuration
INSTALL_DIR="$HOME/.local/bin"
PROGRAM_NAME="teach"
DOC_DIR="$HOME/.local/share/teach"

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

# Remove binary
remove_binary() {
    local binary_path="$INSTALL_DIR/$PROGRAM_NAME"
    
    if [[ -f "$binary_path" ]]; then
        info "Removing binary: $binary_path"
        rm -f "$binary_path"
        success "Binary removed successfully"
    else
        info "Binary not found at $binary_path"
    fi
}

# Remove documentation
remove_documentation() {
    if [[ -d "$DOC_DIR" ]]; then
        info "Removing documentation: $DOC_DIR"
        rm -rf "$DOC_DIR"
        success "Documentation removed successfully"
    else
        info "Documentation directory not found at $DOC_DIR"
    fi
}

# Remove from PATH
remove_from_path() {
    local shell_configs=(
        "$HOME/.bashrc"
        "$HOME/.zshrc"
        "$HOME/.profile"
        "$HOME/.bash_profile"
    )
    
    local found=false
    
    for config in "${shell_configs[@]}"; do
        if [[ -f "$config" ]]; then
            # Check if the config contains our PATH modification
            if grep -q "export PATH=\"$INSTALL_DIR:\$PATH\"" "$config" 2>/dev/null; then
                info "Removing PATH modification from $config"
                
                # Create a backup
                cp "$config" "$config.teach-backup"
                
                # Remove the line
                grep -v "export PATH=\"$INSTALL_DIR:\$PATH\"" "$config.teach-backup" > "$config"
                
                success "PATH modification removed from $config"
                warn "Backup created: $config.teach-backup"
                found=true
            fi
        fi
    done
    
    if [[ "$found" == false ]]; then
        info "No PATH modifications found in shell configuration files"
    fi
}

# Clean up empty directories
cleanup_directories() {
    # Remove .local/bin if it's empty
    if [[ -d "$INSTALL_DIR" ]] && [[ -z "$(ls -A "$INSTALL_DIR")" ]]; then
        info "Removing empty directory: $INSTALL_DIR"
        rmdir "$INSTALL_DIR"
    fi
    
    # Remove .local/share if it's empty
    local share_dir="$HOME/.local/share"
    if [[ -d "$share_dir" ]] && [[ -z "$(ls -A "$share_dir")" ]]; then
        info "Removing empty directory: $share_dir"
        rmdir "$share_dir"
    fi
    
    # Remove .local if it's empty
    local local_dir="$HOME/.local"
    if [[ -d "$local_dir" ]] && [[ -z "$(ls -A "$local_dir")" ]]; then
        info "Removing empty directory: $local_dir"
        rmdir "$local_dir"
    fi
}

# Verify removal
verify_removal() {
    local binary_path="$INSTALL_DIR/$PROGRAM_NAME"
    
    if [[ -f "$binary_path" ]]; then
        error "Uninstall verification failed: $binary_path still exists"
    fi
    
    if [[ -d "$DOC_DIR" ]]; then
        error "Uninstall verification failed: $DOC_DIR still exists"
    fi
    
    success "Uninstall verification passed"
}

# Main uninstall function
main() {
    echo -e "${BLUE}Teach Language Uninstaller${NC}"
    echo "=========================="
    
    # Parse command line arguments
    while [[ $# -gt 0 ]]; do
        case $1 in
            --install-dir)
                INSTALL_DIR="$2"
                shift 2
                ;;
            --help)
                cat << EOF
Teach Language Uninstaller

Usage: $0 [OPTIONS]

Options:
  --install-dir DIR      Remove from specific directory (default: $HOME/.local/bin)
  --help                 Show this help message

This script will remove:
  - The teach binary from $INSTALL_DIR
  - Documentation from $DOC_DIR
  - PATH modifications from shell configuration files
  - Empty directories (if applicable)

The script will create backups of modified shell configuration files.
EOF
                exit 0
                ;;
            *)
                error "Unknown option: $1"
                ;;
        esac
    done
    
    # Confirm uninstall
    echo -e "${YELLOW}This will remove Teach language from your system.${NC}"
    echo "Files to be removed:"
    echo "  - Binary: $INSTALL_DIR/$PROGRAM_NAME"
    echo "  - Documentation: $DOC_DIR"
    echo "  - PATH modifications from shell configs"
    echo ""
    read -p "Are you sure you want to continue? (y/N): " -r
    
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        info "Uninstall cancelled by user"
        exit 0
    fi
    
    # Perform uninstall
    remove_binary
    remove_documentation
    remove_from_path
    cleanup_directories
    verify_removal
    
    echo ""
    success "Teach language has been successfully uninstalled!"
    echo "Next steps:"
    echo "1. Restart your terminal or run: source ~/.bashrc (or ~/.zshrc)"
    echo "2. Shell configuration backups are available with .teach-backup extension"
    echo "3. You can remove the backup files manually if desired"
}

# Run main function
main "$@"