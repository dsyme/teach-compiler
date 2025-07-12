# Teach Language Interpreter

This is the core interpreter for the Teach programming language, a simple educational programming language designed to introduce programming concepts to beginners.

## Features

The interpreter supports the following language features:

### Core Language Features
- **Variables**: Store and manipulate data values
- **Functions**: Define reusable code blocks with parameters and return values
- **Control Structures**: If/else statements and while loops
- **Data Types**: Numbers (integers and floats), strings, and booleans
- **Operators**: Arithmetic (+, -, *, /), comparison (==, !=, <, >), and logical (and, or)
- **Built-in Functions**: `print()` for output, `input()` for user input
- **Comments**: Single-line comments with `//`

### Language Syntax

#### Function Definition
```teach
function functionName(param1, param2) {
    // function body
    return value;
}
```

#### Variable Assignment
```teach
variableName = value;
```

#### Function Call
```teach
functionName(arg1, arg2);
```

#### If Statement
```teach
if (condition) {
    // statements
} else {
    // statements
}
```

#### While Loop
```teach
while (condition) {
    // statements
}
```

#### Comments
```teach
// This is a comment
```

## Usage

### Running a Teach Program

```bash
python teach.py program.teach
```

### Example Program

```teach
// Hello World program
function main() {
    print("Hello, World!");
}
main();
```

### More Examples

See `examples.teach` for more comprehensive examples including:
- Functions with parameters and return values
- Variable assignments and arithmetic
- Control flow with if/else and while loops
- Built-in function usage

## Testing

### Running Unit Tests

```bash
python test_teach.py
```

### Running Integration Tests

```bash
python test_interpreter.py
```

## Error Handling

The interpreter provides clear error messages for common programming mistakes:

- **Syntax Errors**: Reported during parsing with line and column information
- **Runtime Errors**: Reported during execution with descriptive messages
- **Undefined Variables/Functions**: Clear error messages when accessing undefined entities
- **Division by Zero**: Proper error handling for mathematical errors
- **Type Errors**: Appropriate error messages for type mismatches

## Architecture

The interpreter consists of three main components:

1. **Lexer** (`Lexer` class): Tokenizes the source code into tokens
2. **Parser** (`Parser` class): Builds an Abstract Syntax Tree (AST) from tokens
3. **Interpreter** (`Interpreter` class): Executes the AST

### Key Classes

- `Token`: Represents a single token with type, value, and position
- `ASTNode`: Base class for all AST nodes
- `Environment`: Manages variable and function scopes
- `TeachError`: Custom exception for Teach-specific errors

## Educational Design

The interpreter is designed with educational goals in mind:

- **Clear Error Messages**: Errors include line numbers and helpful descriptions
- **Simple Syntax**: Easy-to-understand syntax that maps to programming concepts
- **Incremental Learning**: Features can be introduced gradually
- **Familiar Concepts**: Syntax similar to popular programming languages

## Implementation Details

- **Language**: Python 3.6+
- **Dependencies**: No external dependencies (uses only Python standard library)
- **Architecture**: Tree-walking interpreter
- **Error Handling**: Comprehensive error reporting with line/column information
- **Testing**: Unit tests and integration tests included

## Limitations

Current limitations (planned for future versions):
- No arrays or lists
- No string manipulation functions
- No file I/O operations
- No advanced data structures
- No object-oriented features
- No exception handling in the language itself

## Future Enhancements

Planned features for future versions:
- Standard library with common functions
- More control structures (for loops, switch statements)
- Arrays and basic data structures
- String manipulation functions
- File I/O operations
- Better error recovery and reporting
- Interactive REPL mode
- Debugging support