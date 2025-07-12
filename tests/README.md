# Teach Language Test Suite

This directory contains a comprehensive test suite for the Teach programming language. The test suite is designed to ensure code quality, catch regressions, and validate all language features.

## Test Structure

### Unit Tests
- **LexerTests.fs** - Basic lexer functionality tests
- **ComprehensiveLexerTests.fs** - Comprehensive lexer tests covering all token types, edge cases, and error conditions
- **ParserTests.fs** - Basic parser functionality tests  
- **ComprehensiveParserTests.fs** - Comprehensive parser tests covering all language constructs, complex expressions, and error handling
- **InterpreterTests.fs** - Basic interpreter functionality tests
- **ComprehensiveInterpreterTests.fs** - Comprehensive interpreter tests covering all language features, built-in functions, and error conditions

### Integration Tests
- **IntegrationTests.fs** - End-to-end tests that execute complete programs and validate the full pipeline from lexing to interpretation

### CLI Tests
- **CLITests.fs** - Tests for the command-line interface including argument parsing, file execution, and error handling

### Performance Tests
- **PerformanceTests.fs** - Performance benchmarks and timing tests to ensure the interpreter maintains acceptable performance

### Regression Tests
- **RegressionTests.fs** - Tests for previously fixed bugs to prevent regressions

## Test Categories

### 1. Lexer Tests
- **Token Recognition**: All operators, keywords, identifiers, literals
- **String Handling**: Escape sequences, unterminated strings, special characters
- **Number Parsing**: Integers, floats, scientific notation
- **Comment Handling**: Single-line comments, comments in various positions
- **Error Handling**: Invalid characters, malformed tokens
- **Edge Cases**: Empty input, whitespace-only input, very long tokens

### 2. Parser Tests
- **Expression Parsing**: Arithmetic, boolean, string, function calls
- **Statement Parsing**: Assignments, if/else, loops, function definitions
- **Operator Precedence**: Correct parsing of complex expressions
- **Control Flow**: Nested structures, complex conditionals
- **Function Definitions**: Parameters, return statements, nested functions
- **Error Handling**: Syntax errors, unexpected tokens, malformed structures

### 3. Interpreter Tests
- **Expression Evaluation**: All operators, type conversions, precedence
- **Variable Management**: Scoping, assignments, undefined variables
- **Function Execution**: User-defined and built-in functions, recursion
- **Control Flow**: Conditional execution, loops, early returns
- **Built-in Functions**: Math, string, type conversion functions
- **Error Handling**: Runtime errors, type mismatches, division by zero

### 4. Integration Tests
- **Complete Programs**: Full programs from examples directory
- **Real-world Scenarios**: Calculator, recursive algorithms, complex logic
- **File-based Tests**: Testing programs loaded from .teach files
- **Error Scenarios**: Programs that should fail with specific errors

### 5. CLI Tests
- **Argument Parsing**: Help, verbose, file execution, interactive mode
- **File Operations**: Valid files, missing files, syntax errors
- **Error Reporting**: Proper error messages and exit codes
- **Interactive Mode**: REPL functionality (where applicable)

### 6. Performance Tests
- **Lexer Performance**: Large programs, many tokens, complex strings
- **Parser Performance**: Deep nesting, complex expressions, large ASTs
- **Interpreter Performance**: Recursive functions, large loops, string operations
- **Memory Usage**: Efficient memory management, no leaks
- **Benchmarking**: Performance baselines and regression detection

### 7. Regression Tests
- **Bug Fixes**: Tests for previously fixed issues
- **Edge Cases**: Unusual combinations that previously caused problems
- **Scoping Issues**: Variable and function scoping correctness
- **Type Handling**: Proper type conversions and error detection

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

### Prerequisites
- .NET 8.0 SDK
- F# development environment

### Commands
```bash
# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --logger "console;verbosity=detailed"

# Run tests with coverage (if coverage tools are installed)
dotnet test --collect:"XPlat Code Coverage"

# Run specific test categories
dotnet test --filter "FullyQualifiedName~LexerTests"
dotnet test --filter "FullyQualifiedName~IntegrationTests"
dotnet test --filter "FullyQualifiedName~PerformanceTests"
```

## Test Guidelines

### Writing New Tests
1. **Descriptive Names**: Test names should clearly describe what is being tested
2. **Arrange-Act-Assert**: Follow the AAA pattern in test structure
3. **Single Responsibility**: Each test should verify one specific behavior
4. **Error Testing**: Include tests for error conditions and edge cases
5. **Performance Considerations**: Performance tests should have realistic expectations

### Test Data
- Use meaningful test data that reflects real-world usage
- Include edge cases (empty strings, zero values, boundary conditions)
- Test both valid and invalid inputs
- Use a variety of data types and structures

### Error Handling
- Test all error paths and ensure proper error types are returned
- Verify error messages are helpful and accurate
- Test error recovery where applicable

## Coverage Goals

The test suite aims for:
- **>90% Code Coverage**: Comprehensive coverage of all code paths
- **100% Feature Coverage**: Every language feature should be tested
- **Error Path Coverage**: All error conditions should be tested
- **Performance Baselines**: Established performance expectations

## Continuous Integration

These tests are designed to run in CI/CD pipelines and should:
- Complete within reasonable time limits (< 5 minutes total)
- Be deterministic and not flaky
- Provide clear failure reporting
- Support parallel execution where possible

## Test Maintenance

- **Regular Review**: Tests should be reviewed and updated as the language evolves
- **Refactoring**: Test code should be kept clean and maintainable
- **Documentation**: Complex tests should be documented
- **Performance Monitoring**: Performance tests should be monitored for regressions

## Contributing

When adding new features to the Teach language:
1. Add corresponding unit tests for the new functionality
2. Update integration tests if the feature affects end-to-end behavior
3. Add performance tests if the feature could impact performance
4. Update this documentation as needed

## Test Results

The test suite provides comprehensive validation of:
- ✅ All lexer functionality including error handling
- ✅ Complete parser coverage with complex expressions
- ✅ Full interpreter features including built-ins and control flow
- ✅ End-to-end program execution
- ✅ CLI argument handling and file processing
- ✅ Performance benchmarks and regression detection
- ✅ Error handling and edge case coverage

This comprehensive test suite ensures the reliability and quality of the Teach programming language implementation.
