# CLI Implementation for Teach Language

## Overview

This document describes the Command Line Interface (CLI) implementation for the Teach programming language, addressing Issue #7.

## Current Implementation Status

### ✅ Complete Features (in PR #10)

The existing CLI implementation in `src/CLI.fs` provides:

1. **Command-line argument parsing** using the Argu library
2. **File execution mode** - Execute `.teach` files from command line
3. **Interactive REPL mode** - Read-Eval-Print Loop for interactive programming
4. **Verbose output option** - Detailed execution information
5. **Help system** - Comprehensive usage information
6. **Error handling** - Proper error messages for lexer, parser, and runtime errors

### ✅ Enhanced Features (New Implementation)

The enhanced CLI implementation in `src/EnhancedCLI.fs` adds:

1. **Version information** - `--version` flag to show language version
2. **Debug mode** - `--debug` flag for detailed error information
3. **Execution timing** - `--time` flag to show execution time
4. **Token inspection** - `--tokens` flag to display lexer output
5. **AST inspection** - `--ast` flag to display parser output
6. **Enhanced REPL** - Additional commands (help, clear, history, version)
7. **Colored output** - Error/warning/success messages with colors
8. **Improved error messages** - More descriptive error reporting

## CLI Usage

### Basic Usage
```bash
# Execute a Teach program file
teach program.teach

# Interactive REPL mode
teach --interactive

# Show help
teach --help

# Show version
teach --version
```

### Advanced Usage
```bash
# Verbose execution with timing
teach --verbose --time program.teach

# Debug mode with AST and tokens
teach --debug --ast --tokens program.teach

# All flags combined
teach --verbose --debug --time --ast --tokens program.teach
```

### REPL Commands

In interactive mode, the following commands are available:

- `exit` or `quit` - Exit the REPL
- `help` - Show help information
- `clear` - Clear the screen
- `history` - Show command history
- `version` - Show version information

## Implementation Details

### Argument Parsing

The CLI uses the Argu library for robust command-line argument parsing:

```fsharp
type Arguments =
    | File of string
    | Interactive
    | Verbose
    | Help
    | Version
    | Debug
    | Time
    | ShowAST
    | ShowTokens
```

### Error Handling

The implementation provides comprehensive error handling for:

- **Lexer errors** - Invalid characters, unterminated strings
- **Parser errors** - Syntax errors, unexpected tokens
- **Runtime errors** - Undefined variables/functions, type errors
- **File system errors** - File not found, permission denied

### REPL Features

The interactive REPL includes:

- **Command history** - Track previous commands
- **Built-in commands** - help, clear, history, version
- **Graceful error handling** - Continue execution after errors
- **Colored output** - Visual feedback for different message types

## Testing

Comprehensive test suites are provided:

### Basic CLI Tests (`tests/CLITests.fs`)
- Help and version flags
- File execution (valid/invalid files)
- Error handling scenarios
- Argument validation

### Enhanced CLI Tests (`tests/EnhancedCLITests.fs`)
- Debug mode functionality
- Timing and inspection flags
- Complex program execution
- Edge cases and error conditions

## File Structure

```
src/
├── CLI.fs              # Original CLI implementation
├── EnhancedCLI.fs      # Enhanced CLI with additional features
└── Program.fs          # Main entry point

tests/
├── CLITests.fs         # Basic CLI tests
└── EnhancedCLITests.fs # Enhanced CLI tests
```

## Integration with Main Program

The CLI integrates seamlessly with the language components:

1. **Lexer** - Tokenizes source code
2. **Parser** - Builds Abstract Syntax Tree
3. **Interpreter** - Executes the program
4. **Error Reporting** - Provides meaningful error messages

## Performance Considerations

The enhanced CLI includes:
- **Execution timing** - Track time spent in each phase
- **Memory usage** - Efficient handling of large programs
- **Interactive responsiveness** - Quick REPL response times

## Future Enhancements

Potential future improvements:
- **Syntax highlighting** in REPL
- **Auto-completion** for variables and functions
- **Debugging features** - Breakpoints, step-through
- **Configuration files** - User preferences
- **Plugin system** - Extensible functionality

## Conclusion

The CLI implementation fully addresses Issue #7 requirements:

✅ **Command-line argument parsing** - Complete with Argu library
✅ **File execution mode** - Handles .teach files with proper error handling
✅ **Interactive REPL mode** - Full-featured with additional commands
✅ **Error messages** - Clear, helpful, and color-coded
✅ **Debugging options** - Verbose, debug, and inspection modes
✅ **Help system** - Comprehensive usage information
✅ **User-friendly interface** - Intuitive commands and feedback

The implementation goes beyond the minimum requirements by providing enhanced debugging capabilities, inspection tools, and a more sophisticated REPL environment suitable for educational use.