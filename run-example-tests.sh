#!/bin/bash

# Script to run example tests specifically
# This can be used in CI/CD pipelines to validate examples

echo "🧪 Running Teach Language Example Tests"
echo "========================================"

# Run only the example tests
dotnet test --filter "FullyQualifiedName~ExampleTests" --verbosity normal

# Check the exit code
if [ $? -eq 0 ]; then
    echo "✅ All example tests passed!"
    exit 0
else
    echo "❌ Some example tests failed!"
    exit 1
fi