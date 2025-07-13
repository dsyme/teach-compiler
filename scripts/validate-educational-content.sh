#!/bin/bash

# Comprehensive Educational Content Validation Script
# This script validates all educational content for quality and consistency

echo "📚 Validating Educational Content for Teach Language"
echo "===================================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Counters
TOTAL_TESTS=0
PASSED_TESTS=0
FAILED_TESTS=0

# Function to run a test and track results
run_test() {
    local test_name="$1"
    local test_command="$2"
    
    echo -e "${BLUE}[TEST]${NC} $test_name"
    TOTAL_TESTS=$((TOTAL_TESTS + 1))
    
    if eval "$test_command"; then
        echo -e "${GREEN}✅ PASSED${NC}"
        PASSED_TESTS=$((PASSED_TESTS + 1))
    else
        echo -e "${RED}❌ FAILED${NC}"
        FAILED_TESTS=$((FAILED_TESTS + 1))
    fi
    echo
}

# Function to validate .teach file syntax
validate_teach_syntax() {
    local file="$1"
    dotnet run --project src/Teach.fsproj -- "$file" > /dev/null 2>&1
    return $?
}

# Function to check file naming convention
check_naming_convention() {
    local file="$1"
    local filename=$(basename "$file")
    
    # Check for standard naming patterns
    if [[ "$filename" =~ ^(0[1-9]|exercise|solution)-.*\.teach$ ]] || 
       [[ "$filename" =~ ^exercise-0[1-9]\.teach$ ]] || 
       [[ "$filename" =~ ^exercise-0[1-9]-solution\.teach$ ]] || 
       [[ "$filename" =~ ^bonus-.*\.teach$ ]]; then
        return 0
    else
        return 1
    fi
}

# Function to validate tutorial structure
validate_tutorial_structure() {
    local tutorial_dir="$1"
    local tutorial_name=$(basename "$tutorial_dir")
    
    # Check required subdirectories
    for subdir in "examples" "exercises" "solutions"; do
        if [[ ! -d "$tutorial_dir/$subdir" ]]; then
            echo "❌ Missing $subdir directory in $tutorial_name"
            return 1
        fi
    done
    
    # Check required files
    if [[ ! -f "$tutorial_dir/README.md" ]]; then
        echo "❌ Missing README.md in $tutorial_name"
        return 1
    fi
    
    return 0
}

# Function to validate README content
validate_readme_content() {
    local readme_file="$1"
    local tutorial_name=$(basename $(dirname "$readme_file"))
    
    if [[ ! -f "$readme_file" ]]; then
        echo "❌ README.md not found in $tutorial_name"
        return 1
    fi
    
    local content=$(cat "$readme_file")
    
    # Check for required sections
    local required_sections=("Learning Objectives" "Overview" "Examples" "Exercises")
    
    for section in "${required_sections[@]}"; do
        if [[ ! "$content" =~ "$section" ]]; then
            echo "❌ Missing '$section' section in $tutorial_name README"
            return 1
        fi
    done
    
    return 0
}

# Function to validate comment density
validate_comment_density() {
    local file="$1"
    local total_lines=$(wc -l < "$file")
    local comment_lines=$(grep -c "^[[:space:]]*//\|//[[:space:]]" "$file" || echo 0)
    
    if [[ $total_lines -eq 0 ]]; then
        return 1
    fi
    
    local comment_ratio=$(echo "scale=2; $comment_lines / $total_lines" | bc -l)
    local min_ratio="0.10"
    
    if (( $(echo "$comment_ratio >= $min_ratio" | bc -l) )); then
        return 0
    else
        return 1
    fi
}

# Function to check exercise-solution correspondence
validate_exercise_solutions() {
    local tutorial_dir="$1"
    local exercises_dir="$tutorial_dir/exercises"
    local solutions_dir="$tutorial_dir/solutions"
    
    if [[ ! -d "$exercises_dir" ]] || [[ ! -d "$solutions_dir" ]]; then
        return 1
    fi
    
    for exercise_file in "$exercises_dir"/*.teach; do
        if [[ -f "$exercise_file" ]]; then
            local exercise_name=$(basename "$exercise_file" .teach)
            local solution_file="$solutions_dir/${exercise_name}-solution.teach"
            
            if [[ ! -f "$solution_file" ]]; then
                echo "❌ Missing solution for $(basename "$exercise_file")"
                return 1
            fi
        fi
    done
    
    return 0
}

# Main validation logic
echo -e "${BLUE}Phase 1: Syntax Validation${NC}"
echo "=========================="

# Test 1: Validate all .teach files compile
run_test "All tutorial .teach files compile" "
    find tutorials -name '*.teach' -type f | while read -r file; do
        if ! validate_teach_syntax \"\$file\"; then
            echo \"❌ Syntax error in \$file\"
            exit 1
        fi
    done
"

# Test 2: Validate all example files compile
run_test "All example .teach files compile" "
    find examples -name '*.teach' -type f | while read -r file; do
        if ! validate_teach_syntax \"\$file\"; then
            echo \"❌ Syntax error in \$file\"
            exit 1
        fi
    done
"

echo -e "${BLUE}Phase 2: Structure Validation${NC}"
echo "============================="

# Test 3: Validate tutorial directory structure
run_test "Tutorial directories have consistent structure" "
    find tutorials -maxdepth 1 -type d -name '[0-9]*' | while read -r dir; do
        if ! validate_tutorial_structure \"\$dir\"; then
            exit 1
        fi
    done
"

# Test 4: Validate naming conventions
run_test "Files follow naming conventions" "
    find tutorials -name '*.teach' -type f | while read -r file; do
        if ! check_naming_convention \"\$file\"; then
            echo \"❌ Naming convention violation: \$(basename \"\$file\")\"
            exit 1
        fi
    done
"

echo -e "${BLUE}Phase 3: Content Quality Validation${NC}"
echo "===================================="

# Test 5: Validate README content
run_test "README files contain required sections" "
    find tutorials -name 'README.md' -type f | while read -r readme; do
        if ! validate_readme_content \"\$readme\"; then
            exit 1
        fi
    done
"

# Test 6: Validate comment density in examples
run_test "Examples have adequate comment density" "
    find tutorials -path '*/examples/*.teach' -type f | while read -r file; do
        if ! validate_comment_density \"\$file\"; then
            echo \"❌ Insufficient comments in \$(basename \"\$file\")\"
            exit 1
        fi
    done
"

# Test 7: Validate exercise-solution correspondence
run_test "Exercises have corresponding solutions" "
    find tutorials -maxdepth 1 -type d -name '[0-9]*' | while read -r dir; do
        if ! validate_exercise_solutions \"\$dir\"; then
            exit 1
        fi
    done
"

echo -e "${BLUE}Phase 4: Educational Quality Validation${NC}"
echo "========================================"

# Test 8: Check for educational comments in exercises
run_test "Exercises contain instructional comments" "
    find tutorials -path '*/exercises/*.teach' -type f | while read -r file; do
        if ! grep -q 'TODO\\|Exercise\\|Task\\|Instructions' \"\$file\"; then
            echo \"❌ No clear instructions in \$(basename \"\$file\")\"
            exit 1
        fi
    done
"

# Test 9: Validate line length for accessibility
run_test "Code lines are reasonable length" "
    find tutorials -name '*.teach' -type f | while read -r file; do
        if awk 'length > 120' \"\$file\" | head -1 | grep -q .; then
            echo \"❌ Long lines detected in \$(basename \"\$file\")\"
            exit 1
        fi
    done
"

# Test 10: Run comprehensive test suite
run_test "Comprehensive tutorial validation tests pass" "
    dotnet test --filter 'FullyQualifiedName~TutorialValidationTests' --verbosity quiet
"

echo -e "${BLUE}Phase 5: Performance Validation${NC}"
echo "==============================="

# Test 11: Performance validation
run_test "All tutorial files execute within time limits" "
    find tutorials -name '*.teach' -type f | while read -r file; do
        timeout 5s dotnet run --project src/Teach.fsproj -- \"\$file\" > /dev/null 2>&1
        if [[ \$? -eq 124 ]]; then
            echo \"❌ Timeout in \$(basename \"\$file\")\"
            exit 1
        fi
    done
"

# Final summary
echo "=============================================="
echo -e "${BLUE}Educational Content Validation Summary${NC}"
echo "=============================================="
echo "Total Tests: $TOTAL_TESTS"
echo -e "Passed: ${GREEN}$PASSED_TESTS${NC}"
echo -e "Failed: ${RED}$FAILED_TESTS${NC}"

if [[ $FAILED_TESTS -eq 0 ]]; then
    echo -e "${GREEN}🎉 All educational content validation tests passed!${NC}"
    echo "Educational content is ready for v1.0.0 release."
    exit 0
else
    echo -e "${RED}❌ $FAILED_TESTS educational content validation tests failed.${NC}"
    echo "Please fix the issues before proceeding with release."
    exit 1
fi