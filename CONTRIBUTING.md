# Contributing to Teach Programming Language

Thank you for your interest in contributing to the Teach programming language! This document provides guidelines and information for developers who want to help improve the project.

## Table of Contents

1. [Code of Conduct](#code-of-conduct)
2. [Getting Started](#getting-started)
3. [Development Setup](#development-setup)
4. [Project Structure](#project-structure)
5. [Making Changes](#making-changes)
6. [Testing](#testing)
7. [Submitting Changes](#submitting-changes)
8. [Code Style](#code-style)
9. [Documentation](#documentation)
10. [Issues and Feature Requests](#issues-and-feature-requests)
11. [Community](#community)

## Code of Conduct

We are committed to providing a welcoming and inclusive environment for all contributors. Please read and follow our Code of Conduct:

- **Be respectful**: Treat all contributors with respect and kindness
- **Be collaborative**: Work together to improve the project
- **Be inclusive**: Welcome contributors from all backgrounds
- **Be constructive**: Provide helpful feedback and suggestions
- **Be patient**: Help newcomers learn and grow

## Getting Started

### Prerequisites

Before you begin, ensure you have:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Git](https://git-scm.com/)
- A GitHub account
- A text editor or IDE (VS Code, Visual Studio, Rider, etc.)

### Quick Start

1. **Fork the repository** on GitHub
2. **Clone your fork** locally:
   ```bash
   git clone https://github.com/YOUR_USERNAME/dsyme-swarm2.git
   cd dsyme-swarm2
   ```
3. **Set up the upstream remote**:
   ```bash
   git remote add upstream https://github.com/githubnext/dsyme-swarm2.git
   ```
4. **Build the project**:
   ```bash
   dotnet build Teach.sln
   ```
5. **Run the tests**:
   ```bash
   dotnet test
   ```

## Development Setup

### Building the Project

```bash
# Build the entire solution
dotnet build Teach.sln

# Build just the main project
dotnet build Teach.fsproj

# Build just the tests
dotnet build Teach.Tests.fsproj

# Clean build artifacts
dotnet clean
```

### Running the Interpreter

```bash
# Run the interpreter
dotnet run --project Teach.fsproj

# Run with a specific file
dotnet run --project Teach.fsproj -- examples/hello.teach

# Run in interactive mode
dotnet run --project Teach.fsproj -- --interactive

# Run with verbose output
dotnet run --project Teach.fsproj -- --verbose examples/hello.teach
```

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --verbosity normal

# Run only specific test categories
dotnet test --filter "FullyQualifiedName~LexerTests"
dotnet test --filter "FullyQualifiedName~ParserTests"
dotnet test --filter "FullyQualifiedName~InterpreterTests"

# Run example tests
dotnet test --filter "FullyQualifiedName~ExampleTests"
./run-example-tests.sh
```

## Project Structure

```
dsyme-swarm2/
├── src/                          # Source code
│   ├── Lexer.fs                 # Tokenization and lexical analysis
│   ├── Parser.fs                # Parsing and AST generation
│   ├── Interpreter.fs           # Program execution engine
│   ├── CLI.fs                   # Command-line interface
│   └── Program.fs               # Main entry point
├── tests/                        # Test suite
│   ├── LexerTests.fs            # Lexer unit tests
│   ├── ParserTests.fs           # Parser unit tests
│   ├── InterpreterTests.fs      # Interpreter unit tests
│   ├── ExampleTests.fs          # Example program tests
│   └── Program.fs               # Test runner
├── examples/                     # Example programs
│   ├── hello.teach              # Basic hello world
│   ├── calculator.teach         # Calculator example
│   └── 1-basics/                # Basic concept examples
├── tutorials/                    # Learning materials
│   ├── 01-getting-started/      # Tutorial 1
│   ├── 02-variables-and-data/   # Tutorial 2
│   └── 03-functions/            # Tutorial 3
├── packaging/                    # Package distribution
│   ├── chocolatey/              # Windows Chocolatey package
│   ├── debian/                  # Debian/Ubuntu package
│   └── homebrew/                # macOS Homebrew formula
├── scripts/                      # Build and utility scripts
├── .github/                      # GitHub Actions workflows
├── docs/                         # Documentation
├── README.md                     # Project overview
├── SPECIFICATION.md              # Language specification
├── BUILD.md                      # Build instructions
├── INSTALLATION.md               # Installation guide
├── USER_GUIDE.md                 # User documentation
└── CONTRIBUTING.md               # This file
```

### Key Components

#### Lexer (`src/Lexer.fs`)
- Tokenizes source code into tokens
- Handles keywords, operators, literals, and identifiers
- Provides helpful error messages for lexical errors

#### Parser (`src/Parser.fs`)
- Converts tokens into an Abstract Syntax Tree (AST)
- Handles operator precedence and associativity
- Provides structured error reporting

#### Interpreter (`src/Interpreter.fs`)
- Executes the AST
- Manages variable scoping and function calls
- Implements built-in functions and operations

#### CLI (`src/CLI.fs`)
- Command-line interface and argument parsing
- REPL (Read-Eval-Print Loop) implementation
- Error formatting and user interaction

## Making Changes

### Workflow

1. **Create a new branch** for your feature or bug fix:
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make your changes** following the code style guidelines

3. **Add tests** for your changes

4. **Run the test suite** to ensure nothing breaks:
   ```bash
   dotnet test
   ```

5. **Test your changes** with example programs:
   ```bash
   ./run-example-tests.sh
   ```

6. **Commit your changes** with a clear message:
   ```bash
   git commit -m "Add feature: description of changes"
   ```

7. **Push to your fork**:
   ```bash
   git push origin feature/your-feature-name
   ```

8. **Create a pull request** on GitHub

### Types of Contributions

#### Bug Fixes
- Fix lexer, parser, or interpreter bugs
- Improve error messages and error handling
- Fix documentation errors or typos

#### New Features
- Add new language features (with specification updates)
- Improve built-in functions
- Add new command-line options

#### Documentation
- Improve existing documentation
- Add new tutorials or examples
- Update API documentation

#### Testing
- Add new test cases
- Improve test coverage
- Add performance tests

#### Infrastructure
- Improve build scripts
- Update CI/CD workflows
- Enhance packaging

## Testing

### Test Organization

- **Unit Tests**: Test individual components in isolation
- **Integration Tests**: Test component interactions
- **Example Tests**: Ensure all example programs work correctly
- **Performance Tests**: Monitor performance characteristics

### Writing Tests

#### Unit Tests
```fsharp
// In tests/LexerTests.fs
[<Test>]
let ``Lexer should tokenize simple expression`` () =
    let input = "x + 5"
    let expected = [Identifier "x"; Plus; Number 5.0; EOF]
    let actual = tokenize input
    Assert.AreEqual(expected, actual)
```

#### Integration Tests
```fsharp
// In tests/InterpreterTests.fs
[<Test>]
let ``Should execute simple program`` () =
    let program = "let x = 5; print(x);"
    let output = executeProgram program
    Assert.AreEqual("5", output)
```

### Test Guidelines

- Write tests for all new features
- Include edge cases and error conditions
- Use descriptive test names
- Keep tests focused and simple
- Update tests when changing behavior

## Submitting Changes

### Pull Request Process

1. **Ensure your PR has a clear title** describing the change
2. **Fill out the PR template** with:
   - Description of changes
   - Testing performed
   - Breaking changes (if any)
   - Related issues

3. **Ensure all tests pass** in CI
4. **Request review** from maintainers
5. **Address feedback** and make necessary changes
6. **Squash commits** if requested

### Pull Request Guidelines

- **One change per PR**: Keep PRs focused on a single feature or fix
- **Clear description**: Explain what the change does and why
- **Test coverage**: Include tests for new functionality
- **Documentation**: Update documentation as needed
- **Backward compatibility**: Avoid breaking changes when possible

## Code Style

### F# Style Guidelines

- Use meaningful variable and function names
- Add type annotations for public functions
- Use pattern matching where appropriate
- Keep functions small and focused
- Add comments for complex logic

### Example Code Style

```fsharp
// Good: Clear function name and purpose
let tokenizeExpression (input: string) : Token list =
    let mutable tokens = []
    let mutable position = 0
    
    while position < input.Length do
        match input.[position] with
        | ' ' | '\t' -> 
            position <- position + 1
        | '+' -> 
            tokens <- Plus :: tokens
            position <- position + 1
        | c when System.Char.IsDigit(c) ->
            let (number, newPos) = readNumber input position
            tokens <- Number number :: tokens
            position <- newPos
        | _ -> 
            failwith $"Unexpected character: {input.[position]}"
    
    List.rev tokens
```

### General Guidelines

- Use consistent indentation (4 spaces)
- Add meaningful comments
- Keep lines under 120 characters
- Use clear variable names
- Avoid complex nested structures

## Documentation

### Code Documentation

- Add XML documentation for public functions
- Document complex algorithms
- Include usage examples
- Explain non-obvious design decisions

### User Documentation

- Update user guides for new features
- Add examples for new functionality
- Keep documentation in sync with code
- Use clear, beginner-friendly language

### API Documentation

- Document all public interfaces
- Include parameter descriptions
- Provide return value information
- Add usage examples

## Issues and Feature Requests

### Reporting Bugs

When reporting bugs, please include:

1. **Clear description** of the issue
2. **Steps to reproduce** the problem
3. **Expected behavior** vs actual behavior
4. **Teach version** and system information
5. **Minimal example** that demonstrates the issue

### Feature Requests

When suggesting features:

1. **Explain the use case** and motivation
2. **Provide examples** of how it would be used
3. **Consider backward compatibility**
4. **Discuss implementation approach** if applicable

### Issue Labels

- `bug`: Something isn't working
- `enhancement`: New feature or improvement
- `documentation`: Documentation improvements
- `good first issue`: Good for newcomers
- `help wanted`: Maintainers would like help

## Community

### Communication

- **GitHub Issues**: For bugs and feature requests
- **GitHub Discussions**: For questions and general discussion
- **Pull Requests**: For code reviews and contributions

### Getting Help

- Check existing issues and documentation first
- Ask questions in GitHub Discussions
- Tag maintainers in issues when appropriate
- Be patient and respectful

### Recognition

Contributors are recognized in:
- Release notes
- Contributors section of README
- GitHub contribution graphs
- Special recognition for significant contributions

## Development Tips

### Debugging

1. **Use the interactive mode** to test code snippets
2. **Add print statements** to trace execution
3. **Use the debugger** in your IDE
4. **Write unit tests** to isolate issues

### Performance

- **Profile performance** for large programs
- **Optimize hot paths** in the interpreter
- **Monitor memory usage** during execution
- **Test with various program sizes**

### Architecture

- **Keep components loosely coupled**
- **Use appropriate abstractions**
- **Consider extensibility** for future features
- **Document design decisions**

## Next Steps

1. **Read the codebase** to understand the architecture
2. **Start with small changes** to get familiar
3. **Look for "good first issue" labels**
4. **Ask questions** when you need help
5. **Join the community** and help others

Thank you for contributing to the Teach programming language! Your efforts help make programming education more accessible and effective for learners worldwide.

## Maintainers

Current maintainers:
- Project maintainers (see GitHub repository)

For questions about contributing, please open an issue or start a discussion on GitHub.

---

*This contributing guide is a living document and may be updated as the project evolves. Please check back regularly for updates.*