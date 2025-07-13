#!/bin/bash

# Script to validate all example programs
# This can be run manually to check that examples work

echo "🔍 Validating Teach Language Examples"
echo "====================================="

# Find all .teach files in examples directory
find examples/ -name "*.teach" -type f | sort | while read -r file; do
    echo -n "Testing $file... "
    
    # Try to run the example
    output=$(dotnet run --project src/Teach.fsproj -- "$file" 2>&1)
    exit_code=$?
    
    if [ $exit_code -eq 0 ]; then
        echo "✅ OK"
    else
        echo "❌ FAILED"
        echo "Error output:"
        echo "$output"
        echo "---"
    fi
done

echo "✅ Example validation complete!"