# Teach Language Test Suite

This directory contains comprehensive tests for the Teach programming language implementation.

## Test Categories

### Core Tests
- **LexerTests.fs**: Tests for the lexical analyzer (tokenization)
- **ParserTests.fs**: Tests for the parser (AST generation)
- **InterpreterTests.fs**: Tests for the interpreter (code execution)

### Example Tests
- **ExampleTests.fs**: Automated testing and validation of example programs

## Example Testing

The `ExampleTests.fs` file provides comprehensive automated testing of all example programs in the `examples/` directory. This ensures that:

1. **Compilation Testing**: All `.teach` files parse successfully
2. **Execution Testing**: All examples run without runtime errors
3. **Output Validation**: Examples with expected output are verified
4. **Feature Coverage**: Examples demonstrate all implemented features
5. **Educational Progression**: Examples build on each other logically

### Expected Output Files

The `expected-outputs/` directory contains expected output files for examples that produce specific output:

- `hello.teach.expected` - Expected output for hello.teach
- `01-hello-world.teach.expected` - Expected output for 01-hello-world.teach
- `calculator.teach.expected` - Expected output for calculator.teach
- `02-variables.teach.expected` - Expected output for 02-variables.teach
- `03-arithmetic.teach.expected` - Expected output for 03-arithmetic.teach

### Test Types

#### Compilation Tests
- Verify all examples parse without syntax errors
- Check that examples use valid language constructs

#### Execution Tests
- Run all examples and verify they complete without runtime errors
- Validate that examples produce expected output when applicable

#### Feature Coverage Tests
- Ensure examples demonstrate all major language features:
  - Functions
  - Variables
  - Conditionals
  - Arithmetic operations
  - Print statements

#### Educational Quality Tests
- Verify examples follow a logical learning progression
- Check that examples are well-commented and educational
- Ensure basic examples are simpler than advanced ones

#### Performance Tests
- Validate that examples execute within reasonable time limits
- Ensure examples are suitable for educational use

#### Regression Tests
- Prevent breaking changes to example programs
- Maintain stability across language updates

## Running Tests

To run all tests:
```bash
dotnet test
```

To run only example tests:
```bash
dotnet test --filter "Category=Examples"
```

To run tests with verbose output:
```bash
dotnet test --verbosity normal
```

## Adding New Examples

When adding new example programs:

1. Create the `.teach` file in the appropriate `examples/` subdirectory
2. If the example produces output, create a corresponding `.expected` file in `tests/expected-outputs/`
3. Update the test lists in `ExampleTests.fs` to include the new example
4. Run the tests to ensure the new example works correctly

## CI/CD Integration

These tests are designed to be integrated into a CI/CD pipeline to:
- Automatically test all examples on every commit
- Fail builds if any examples are broken
- Generate reports on example test coverage
- Ensure educational materials maintain high quality

## Test Structure

Each test follows the pattern:
1. **Setup**: Load the example program
2. **Execute**: Run the program through the interpreter
3. **Validate**: Check output against expected results
4. **Cleanup**: Report results and handle errors

## Educational Benefits

This automated testing ensures:
- **Reliability**: Students can trust that examples work correctly
- **Quality**: Educational materials maintain high standards
- **Confidence**: Teachers can rely on examples for classroom use
- **Maintenance**: Automated testing prevents example decay