# Contributing to Teach Programming Language

Thank you for your interest in contributing to the Teach programming language! This document provides guidelines for setting up the development environment and contributing to the project.

## Development Environment Setup

### Prerequisites

- Python 3.8 or higher
- Git for version control

### Setting Up the Development Environment

1. **Clone the repository:**
   ```bash
   git clone https://github.com/githubnext/continuous-ai-swarm.git
   cd continuous-ai-swarm
   ```

2. **Create a virtual environment:**
   ```bash
   python -m venv venv
   source venv/bin/activate  # On Windows: venv\Scripts\activate
   ```

3. **Install dependencies:**
   ```bash
   pip install -e .
   ```

4. **Install development dependencies:**
   ```bash
   pip install -e ".[dev]"
   ```

### Running the Interpreter

After installation, you can run the Teach interpreter in several ways:

1. **Interactive REPL:**
   ```bash
   teach
   ```

2. **Run a file:**
   ```bash
   teach examples/hello.teach
   ```

3. **Debug mode:**
   ```bash
   teach --debug examples/hello.teach
   ```

## Project Structure

```
teach-language/
├── teach/              # Main package
│   ├── __init__.py     # Package initialization
│   ├── lexer.py        # Lexical analyzer
│   ├── parser.py       # Syntax analyzer
│   ├── interpreter.py  # Interpreter engine
│   └── cli.py          # Command-line interface
├── examples/           # Example programs
├── tests/              # Test suite
├── docs/               # Documentation
├── pyproject.toml      # Build configuration
└── CONTRIBUTING.md     # This file
```

## Code Style Guidelines

### Python Code Style

- Follow PEP 8 style guidelines
- Use type hints for all function signatures
- Use meaningful variable and function names
- Write docstrings for all public functions and classes
- Keep lines under 88 characters (Black formatter default)

### Running Code Quality Tools

1. **Format code with Black:**
   ```bash
   black teach/ tests/
   ```

2. **Lint with Ruff:**
   ```bash
   ruff check teach/ tests/
   ```

3. **Type checking with MyPy:**
   ```bash
   mypy teach/
   ```

4. **Run all quality checks:**
   ```bash
   black teach/ tests/
   ruff check teach/ tests/
   mypy teach/
   ```

## Testing

### Running Tests

1. **Run all tests:**
   ```bash
   pytest
   ```

2. **Run tests with coverage:**
   ```bash
   pytest --cov=teach
   ```

3. **Run specific test files:**
   ```bash
   pytest tests/test_lexer.py
   ```

### Writing Tests

- Write tests for all new functionality
- Use descriptive test names
- Include both positive and negative test cases
- Test edge cases and error conditions
- Aim for high test coverage (>90%)

## Language Implementation Guidelines

### Lexer (lexer.py)

- Add new token types to the `TokenType` enum
- Update token patterns in `TOKEN_PATTERNS`
- Maintain position tracking for error reporting
- Handle edge cases gracefully

### Parser (parser.py)

- Follow recursive descent parsing principles
- Add new AST node types as needed
- Implement proper error recovery
- Maintain operator precedence rules

### Interpreter (interpreter.py)

- Implement new AST node evaluation
- Handle runtime errors gracefully
- Maintain environment scoping rules
- Add built-in functions carefully

## Development Scripts

Common development tasks can be automated:

1. **Setup development environment:**
   ```bash
   ./scripts/setup-dev.sh
   ```

2. **Run full test suite:**
   ```bash
   ./scripts/test.sh
   ```

3. **Build package:**
   ```bash
   ./scripts/build.sh
   ```

## Contribution Workflow

1. **Fork the repository** on GitHub
2. **Create a feature branch** from `main`
3. **Make your changes** following the guidelines above
4. **Write tests** for your changes
5. **Run the quality checks** and ensure they pass
6. **Submit a pull request** with a clear description

### Pull Request Guidelines

- Provide a clear description of the changes
- Include relevant tests
- Update documentation if needed
- Ensure all CI checks pass
- Link to any related issues

## Educational Focus

Remember that Teach is designed for educational purposes:

- **Clear Error Messages**: Error messages should be helpful and educational
- **Simple Syntax**: Keep the language syntax simple and beginner-friendly
- **Good Examples**: Include clear, well-commented examples
- **Documentation**: Write documentation that helps students learn

## Architecture Decisions

### Implementation Language: Python

**Rationale**: Python was chosen for its:
- Educational accessibility and readability
- Rich ecosystem of libraries
- Strong typing support with type hints
- Excellent debugging and development tools
- Cross-platform compatibility

### Parser Design: Recursive Descent

**Rationale**: Recursive descent parsing was chosen for its:
- Simplicity and readability
- Direct correspondence to grammar rules
- Easy debugging and modification
- Educational value for students learning parsing

### Error Handling Strategy

- **Lexer**: Report position-accurate syntax errors
- **Parser**: Implement error recovery and synchronization
- **Interpreter**: Provide helpful runtime error messages
- **Educational Focus**: All errors should help students learn

## Getting Help

If you have questions or need help:

1. Check the documentation in the `docs/` directory
2. Look at existing examples in the `examples/` directory
3. Review the test suite in `tests/` for usage patterns
4. Open an issue on GitHub for bugs or feature requests
5. Start a discussion for questions or ideas

## Code of Conduct

Please be respectful and constructive in all interactions. We're building an educational tool that should be welcoming to learners of all levels.

## License

By contributing to this project, you agree that your contributions will be licensed under the MIT License.