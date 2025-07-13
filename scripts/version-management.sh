#!/bin/bash

# Teach Language - Version Management Script
# This script manages version updates across all project files

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
VERSION_FILE="VERSION"
PROJECT_FILE="src/Teach.fsproj"
CHANGELOG_FILE="CHANGELOG.md"
HOMEBREW_FILE="packaging/homebrew/teach.rb"
CHOCOLATEY_NUSPEC="packaging/chocolatey/teach.nuspec"
DEBIAN_CONTROL="packaging/debian/control"

# Help function
show_help() {
    echo -e "${BLUE}Teach Language Version Management${NC}"
    echo ""
    echo "Usage: $0 <command> [options]"
    echo ""
    echo "Commands:"
    echo "  current                    Show current version"
    echo "  set <version>              Set version across all files"
    echo "  bump <major|minor|patch>   Bump version component"
    echo "  validate                   Validate version consistency"
    echo "  prepare-release <version>  Prepare files for release"
    echo "  create-tag <version>       Create and push git tag"
    echo ""
    echo "Options:"
    echo "  -h, --help                 Show this help message"
    echo "  -v, --verbose              Verbose output"
    echo "  -n, --dry-run             Show what would be done"
    echo ""
    echo "Examples:"
    echo "  $0 current"
    echo "  $0 set 1.0.0"
    echo "  $0 bump minor"
    echo "  $0 prepare-release 1.0.0"
    echo "  $0 create-tag 1.0.0"
}

# Verbose and dry-run flags
VERBOSE=false
DRY_RUN=false

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -h|--help)
            show_help
            exit 0
            ;;
        -v|--verbose)
            VERBOSE=true
            shift
            ;;
        -n|--dry-run)
            DRY_RUN=true
            shift
            ;;
        *)
            break
            ;;
    esac
done

# Logging functions
log_info() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

log_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

log_verbose() {
    if [[ "$VERBOSE" == true ]]; then
        echo -e "${BLUE}[VERBOSE]${NC} $1"
    fi
}

# Check if file exists
check_file() {
    if [[ ! -f "$1" ]]; then
        log_error "File not found: $1"
        exit 1
    fi
}

# Get current version
get_current_version() {
    if [[ -f "$VERSION_FILE" ]]; then
        cat "$VERSION_FILE"
    else
        echo "0.0.0"
    fi
}

# Validate version format
validate_version() {
    local version="$1"
    if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[a-zA-Z0-9.-]+)?$ ]]; then
        log_error "Invalid version format: $version"
        log_error "Expected format: X.Y.Z or X.Y.Z-suffix"
        exit 1
    fi
}

# Parse version components
parse_version() {
    local version="$1"
    local main_version="${version%%-*}"
    
    IFS='.' read -r -a components <<< "$main_version"
    MAJOR="${components[0]}"
    MINOR="${components[1]}"
    PATCH="${components[2]}"
    
    if [[ "$version" == *"-"* ]]; then
        SUFFIX="${version#*-}"
    else
        SUFFIX=""
    fi
}

# Bump version component
bump_version() {
    local component="$1"
    local current_version=$(get_current_version)
    
    parse_version "$current_version"
    
    case "$component" in
        major)
            MAJOR=$((MAJOR + 1))
            MINOR=0
            PATCH=0
            SUFFIX=""
            ;;
        minor)
            MINOR=$((MINOR + 1))
            PATCH=0
            SUFFIX=""
            ;;
        patch)
            PATCH=$((PATCH + 1))
            SUFFIX=""
            ;;
        *)
            log_error "Invalid component: $component"
            log_error "Valid components: major, minor, patch"
            exit 1
            ;;
    esac
    
    echo "$MAJOR.$MINOR.$PATCH"
}

# Update VERSION file
update_version_file() {
    local version="$1"
    
    log_verbose "Updating VERSION file"
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would update VERSION file to: $version"
        return
    fi
    
    echo "$version" > "$VERSION_FILE"
    log_info "Updated VERSION file to: $version"
}

# Update .NET project file
update_project_file() {
    local version="$1"
    
    log_verbose "Updating .NET project file"
    
    if [[ ! -f "$PROJECT_FILE" ]]; then
        log_warn "Project file not found: $PROJECT_FILE"
        return
    fi
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would update $PROJECT_FILE version to: $version"
        return
    fi
    
    # Add version to project file if it doesn't exist
    if ! grep -q "<Version>" "$PROJECT_FILE"; then
        # Find the PropertyGroup and add version
        sed -i '/<PropertyGroup>/a\    <Version>'"$version"'</Version>' "$PROJECT_FILE"
    else
        # Update existing version
        sed -i 's/<Version>.*<\/Version>/<Version>'"$version"'<\/Version>/' "$PROJECT_FILE"
    fi
    
    log_info "Updated $PROJECT_FILE version to: $version"
}

# Update Homebrew formula
update_homebrew_formula() {
    local version="$1"
    
    log_verbose "Updating Homebrew formula"
    
    if [[ ! -f "$HOMEBREW_FILE" ]]; then
        log_warn "Homebrew file not found: $HOMEBREW_FILE"
        return
    fi
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would update $HOMEBREW_FILE version to: $version"
        return
    fi
    
    sed -i 's/version ".*"/version "'"$version"'"/' "$HOMEBREW_FILE"
    log_info "Updated Homebrew formula version to: $version"
}

# Update Chocolatey package
update_chocolatey_package() {
    local version="$1"
    
    log_verbose "Updating Chocolatey package"
    
    if [[ ! -f "$CHOCOLATEY_NUSPEC" ]]; then
        log_warn "Chocolatey nuspec not found: $CHOCOLATEY_NUSPEC"
        return
    fi
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would update $CHOCOLATEY_NUSPEC version to: $version"
        return
    fi
    
    sed -i 's/<version>.*<\/version>/<version>'"$version"'<\/version>/' "$CHOCOLATEY_NUSPEC"
    log_info "Updated Chocolatey package version to: $version"
}

# Update Debian control file
update_debian_control() {
    local version="$1"
    
    log_verbose "Updating Debian control file"
    
    if [[ ! -f "$DEBIAN_CONTROL" ]]; then
        log_warn "Debian control not found: $DEBIAN_CONTROL"
        return
    fi
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would update $DEBIAN_CONTROL version to: $version"
        return
    fi
    
    sed -i 's/Version: .*/Version: '"$version"'/' "$DEBIAN_CONTROL"
    log_info "Updated Debian control version to: $version"
}

# Update all version files
update_all_versions() {
    local version="$1"
    
    log_info "Updating all version files to: $version"
    
    update_version_file "$version"
    update_project_file "$version"
    update_homebrew_formula "$version"
    update_chocolatey_package "$version"
    update_debian_control "$version"
    
    log_info "All version files updated successfully"
}

# Validate version consistency
validate_consistency() {
    local version_file_version=$(get_current_version)
    local inconsistent=false
    
    log_info "Validating version consistency"
    log_info "VERSION file: $version_file_version"
    
    # Check project file
    if [[ -f "$PROJECT_FILE" ]]; then
        local project_version=$(grep -o '<Version>.*</Version>' "$PROJECT_FILE" | sed 's/<Version>\(.*\)<\/Version>/\1/')
        if [[ -n "$project_version" ]]; then
            echo "Project file: $project_version"
            if [[ "$project_version" != "$version_file_version" ]]; then
                log_warn "Version mismatch in project file"
                inconsistent=true
            fi
        fi
    fi
    
    # Check Homebrew formula
    if [[ -f "$HOMEBREW_FILE" ]]; then
        local homebrew_version=$(grep -o 'version ".*"' "$HOMEBREW_FILE" | sed 's/version "\(.*\)"/\1/')
        if [[ -n "$homebrew_version" ]]; then
            echo "Homebrew formula: $homebrew_version"
            if [[ "$homebrew_version" != "$version_file_version" ]]; then
                log_warn "Version mismatch in Homebrew formula"
                inconsistent=true
            fi
        fi
    fi
    
    if [[ "$inconsistent" == true ]]; then
        log_error "Version inconsistencies found"
        exit 1
    else
        log_info "All versions are consistent"
    fi
}

# Prepare release
prepare_release() {
    local version="$1"
    
    log_info "Preparing release for version: $version"
    
    # Validate version
    validate_version "$version"
    
    # Update all version files
    update_all_versions "$version"
    
    # Update changelog
    local date=$(date +"%Y-%m-%d")
    if [[ -f "$CHANGELOG_FILE" ]]; then
        if [[ "$DRY_RUN" == true ]]; then
            echo "Would update changelog for version: $version"
        else
            sed -i 's/## \[Unreleased\]/## [Unreleased]\n\n## ['"$version"'] - '"$date"'/' "$CHANGELOG_FILE"
            log_info "Updated changelog for release: $version"
        fi
    fi
    
    log_info "Release preparation complete"
}

# Create git tag
create_tag() {
    local version="$1"
    
    log_info "Creating git tag for version: $version"
    
    # Validate version
    validate_version "$version"
    
    # Check if tag already exists
    if git tag -l | grep -q "^v$version$"; then
        log_error "Tag v$version already exists"
        exit 1
    fi
    
    if [[ "$DRY_RUN" == true ]]; then
        echo "Would create and push tag: v$version"
        return
    fi
    
    # Create annotated tag
    git tag -a "v$version" -m "Release v$version"
    
    # Push tag
    git push origin "v$version"
    
    log_info "Created and pushed tag: v$version"
}

# Main command processing
case "$1" in
    current)
        echo "Current version: $(get_current_version)"
        ;;
    set)
        if [[ -z "$2" ]]; then
            log_error "Version required for set command"
            exit 1
        fi
        validate_version "$2"
        update_all_versions "$2"
        ;;
    bump)
        if [[ -z "$2" ]]; then
            log_error "Component required for bump command (major, minor, patch)"
            exit 1
        fi
        new_version=$(bump_version "$2")
        log_info "Bumping $2 version: $(get_current_version) -> $new_version"
        update_all_versions "$new_version"
        ;;
    validate)
        validate_consistency
        ;;
    prepare-release)
        if [[ -z "$2" ]]; then
            log_error "Version required for prepare-release command"
            exit 1
        fi
        prepare_release "$2"
        ;;
    create-tag)
        if [[ -z "$2" ]]; then
            log_error "Version required for create-tag command"
            exit 1
        fi
        create_tag "$2"
        ;;
    *)
        log_error "Unknown command: $1"
        show_help
        exit 1
        ;;
esac