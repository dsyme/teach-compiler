# Teach Programming Language API Documentation

This document provides comprehensive API documentation for the internal modules of the Teach programming language implementation. This is intended for developers who want to understand or contribute to the interpreter implementation.

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Lexer Module](#lexer-module)
3. [Parser Module](#parser-module)
4. [Interpreter Module](#interpreter-module)
5. [CLI Module](#cli-module)
6. [Program Module](#program-module)
7. [Data Flow](#data-flow)
8. [Error Handling](#error-handling)
9. [Extension Points](#extension-points)
10. [Testing APIs](#testing-apis)

## Architecture Overview

The Teach interpreter follows a traditional interpreter architecture:

```
Source Code → Lexer → Parser → Interpreter → Output
     ↓          ↓        ↓          ↓
   String    Tokens    AST     Execution
```

### Module Dependencies

```
Program.fs
    ↓
CLI.fs
    ↓ ↓ ↓
Lexer.fs → Parser.fs → Interpreter.fs
```

### Key Design Principles

- **Immutable Data Structures**: AST and tokens are immutable
- **Functional Programming**: Pure functions where possible
- **Error Handling**: Result types for error propagation
- **Extensibility**: Easy to add new language features
- **Educational Focus**: Clear error messages and structure

## Lexer Module

**File**: `src/Lexer.fs`
**Namespace**: `Teach.Lexer`

The lexer converts source code strings into a sequence of tokens for parsing.

### Types

#### Token

```fsharp
type Token =
    | Identifier of string       // Variable and function names
    | Number of float           // Numeric literals
    | String of string          // String literals
    | Keyword of string         // Language keywords
    | Operator of string        // Operators
    | LeftParen                 // (
    | RightParen               // )
    | LeftBrace                // {
    | RightBrace               // }
    | Semicolon                // ;
    | Comma                    // ,
    | EOF                      // End of file
    | Newline                  // Line breaks
    | Comment of string        // Comments
```

#### LexerError

```fsharp
type LexerError =
    | UnexpectedCharacter of char * int * int  // char, line, column
    | UnterminatedString of int * int          // line, column
```

### Constants

#### Keywords

```fsharp
let keywords = 
    ["function"; "if"; "else"; "while"; "for"; "return"; "true"; "false"; "let"; "var"]
```

#### Operators

```fsharp
let operators = 
    ["+"; "-"; "*"; "/"; "="; "=="; "!="; "<"; ">"; "<="; ">="; "&&"; "||"; "!"]
```

### Functions

#### tokenize

```fsharp
val tokenize : string -> Result<Token list, LexerError>
```

**Description**: Converts source code string into a list of tokens.

**Parameters**:
- `input`: Source code string to tokenize

**Returns**: `Result<Token list, LexerError>`
- `Ok tokens`: List of tokens on success
- `Error error`: Lexer error on failure

**Example**:
```fsharp
let source = "let x = 42;"
match tokenize source with
| Ok tokens -> // Process tokens
| Error (UnexpectedCharacter (c, line, col)) -> // Handle error
```

**Implementation Details**:
- Uses recursive descent tokenization
- Maintains line and column information for error reporting
- Handles string escape sequences
- Supports single-line comments with `//`
- Distinguishes keywords from identifiers

## Parser Module

**File**: `src/Parser.fs`
**Namespace**: `Teach.Parser`

The parser converts tokens into an Abstract Syntax Tree (AST) representing the program structure.

### Types

#### Expression

```fsharp
type Expression =
    | NumberLiteral of float
    | StringLiteral of string
    | BooleanLiteral of bool
    | Identifier of string
    | BinaryOp of Expression * string * Expression
    | UnaryOp of string * Expression
    | FunctionCall of string * Expression list
```

#### Statement

```fsharp
type Statement =
    | Expression of Expression
    | Assignment of string * Expression
    | LetDeclaration of string * Expression
    | VarDeclaration of string * Expression
    | FunctionDef of string * string list * Statement list
    | IfStatement of Expression * Statement list * Statement list option
    | WhileStatement of Expression * Statement list
    | ForStatement of string * Expression * Expression * Statement list
    | ReturnStatement of Expression option
    | Block of Statement list
```

#### Program

```fsharp
type Program = Statement list
```

#### ParseError

```fsharp
type ParseError =
    | UnexpectedToken of Token * int
    | UnexpectedEndOfFile
    | InvalidExpression of string
```

### Functions

#### parse

```fsharp
val parse : Token list -> Result<Program, ParseError>
```

**Description**: Converts a list of tokens into an AST.

**Parameters**:
- `tokens`: List of tokens from the lexer

**Returns**: `Result<Program, ParseError>`
- `Ok program`: AST on success
- `Error error`: Parse error on failure

**Example**:
```fsharp
let tokens = [Keyword "let"; Identifier "x"; Operator "="; Number 42.0; Semicolon; EOF]
match parse tokens with
| Ok program -> // Process AST
| Error (UnexpectedToken (token, pos)) -> // Handle error
```

**Implementation Details**:
- Uses recursive descent parsing
- Handles operator precedence and associativity
- Supports nested expressions and statements
- Provides contextual error messages
- Builds immutable AST structures

### Operator Precedence

The parser handles operator precedence in the following order (highest to lowest):

1. `!`, `-` (unary)
2. `*`, `/`
3. `+`, `-`
4. `<`, `>`, `<=`, `>=`
5. `==`, `!=`
6. `&&`
7. `||`
8. `=`

## Interpreter Module

**File**: `src/Interpreter.fs`
**Namespace**: `Teach.Interpreter`

The interpreter executes the AST and manages program state.

### Types

#### Value

```fsharp
type Value =
    | Number of float
    | String of string
    | Boolean of bool
    | Unit
    | Function of string list * Statement list * Environment
```

#### Environment

```fsharp
type Environment = Dictionary<string, Value>
```

#### RuntimeError

```fsharp
type RuntimeError =
    | UndefinedVariable of string * string option
    | UndefinedFunction of string * string option
    | InvalidOperation of string
    | TypeError of string
    | DivisionByZero
    | InvalidArguments of string * string
    | IndexOutOfRange of string
    | InvalidNumberFormat of string
```

### Built-in Functions

The interpreter provides several built-in functions:

#### I/O Functions

- `print(value)`: Display a value
- `input()`: Read user input
- `input(prompt)`: Read user input with prompt

#### Math Functions

- `abs(number)`: Absolute value
- `min(a, b)`: Minimum of two numbers
- `max(a, b)`: Maximum of two numbers
- `sqrt(number)`: Square root
- `pow(base, exponent)`: Power function

#### String Functions

- `length(string)`: Length of string
- `substring(string, start, length)`: Extract substring
- `concat(string1, string2)`: Concatenate strings

#### Type Conversion

- `toString(value)`: Convert to string
- `toNumber(string)`: Convert string to number

### Functions

#### interpret

```fsharp
val interpret : Program -> Result<Value, RuntimeError>
```

**Description**: Executes an AST program.

**Parameters**:
- `program`: AST to execute

**Returns**: `Result<Value, RuntimeError>`
- `Ok value`: Result value on success
- `Error error`: Runtime error on failure

**Example**:
```fsharp
match interpret program with
| Ok value -> // Program executed successfully
| Error (UndefinedVariable (name, suggestion)) -> // Handle error
```

#### setupBuiltins

```fsharp
val setupBuiltins : unit -> unit
```

**Description**: Initializes built-in functions in the global environment.

**Implementation Details**:
- Sets up global function dictionary
- Provides helpful error messages
- Handles type checking for arguments
- Supports variable argument counts where appropriate

### Scoping Rules

The interpreter implements lexical scoping:

1. **Global Scope**: Functions and global variables
2. **Function Scope**: Function parameters and local variables
3. **Block Scope**: Variables declared with `let`
4. **Variable Shadowing**: Inner scopes can shadow outer variables

### Memory Management

- **Immutable Values**: All values are immutable
- **Environment Copying**: Function calls create new environments
- **Garbage Collection**: Relies on .NET garbage collection
- **No Memory Leaks**: Functional design prevents most memory issues

## CLI Module

**File**: `src/CLI.fs`
**Namespace**: `Teach.CLI`

The CLI module provides command-line interface functionality.

### Types

#### Arguments

```fsharp
type Arguments =
    | File of string
    | Interactive
    | Verbose
    | Help
```

### Functions

#### run

```fsharp
val run : string[] -> int
```

**Description**: Main entry point for the CLI.

**Parameters**:
- `args`: Command-line arguments

**Returns**: Exit code (0 for success)

#### Error Reporting Functions

```fsharp
val printError : string -> unit
val printLexerError : LexerError -> unit
val printParseError : ParseError -> unit
val printRuntimeError : RuntimeError -> unit
```

**Description**: Format and display various error types with helpful messages.

### Interactive Mode (REPL)

The CLI supports an interactive Read-Eval-Print Loop:

- **Read**: Accept user input
- **Eval**: Parse and execute the input
- **Print**: Display results
- **Loop**: Repeat the process

**Features**:
- Multi-line input support
- Error recovery
- Command history
- Helpful error messages

## Program Module

**File**: `src/Program.fs`
**Namespace**: `Teach.Program`

The main entry point for the application.

### Functions

#### main

```fsharp
val main : string[] -> int
```

**Description**: Application entry point.

**Parameters**:
- `args`: Command-line arguments

**Returns**: Exit code

## Data Flow

### Complete Execution Flow

1. **Input**: Source code string or file
2. **Lexing**: String → Token list
3. **Parsing**: Token list → AST
4. **Interpretation**: AST → Value
5. **Output**: Display result or error

### Error Propagation

```fsharp
Source Code
    ↓
Lexer (Result<Token list, LexerError>)
    ↓
Parser (Result<Program, ParseError>)
    ↓
Interpreter (Result<Value, RuntimeError>)
    ↓
CLI (formatted error output)
```

### State Management

- **Lexer**: Stateless (position tracking during tokenization)
- **Parser**: Stateless (recursive descent)
- **Interpreter**: Stateful (environment stack)
- **CLI**: Stateful (REPL state)

## Error Handling

### Error Design Philosophy

- **Helpful Messages**: Errors explain what went wrong and how to fix it
- **Educational Focus**: Error messages teach programming concepts
- **Contextual Information**: Include line numbers and suggestions
- **Recovery**: Allow continued execution when possible

### Error Message Format

```
🚫 Error description
💡 Helpful suggestion or explanation
```

### Error Categories

1. **Lexical Errors**: Invalid characters, unterminated strings
2. **Syntax Errors**: Malformed expressions, missing punctuation
3. **Runtime Errors**: Undefined variables, type mismatches
4. **Logic Errors**: Division by zero, invalid operations

## Extension Points

### Adding New Language Features

#### 1. Add New Tokens (Lexer)

```fsharp
// Add to Token type
| NewToken of string

// Add to tokenize function
| "new_keyword" -> NewToken "new_keyword"
```

#### 2. Add New AST Nodes (Parser)

```fsharp
// Add to Expression or Statement
| NewExpression of ...

// Add parsing logic
| NewToken _ -> parseNewExpression rest
```

#### 3. Add Interpretation Logic (Interpreter)

```fsharp
// Add to interpret function
| NewExpression (...) -> interpretNewExpression ...
```

### Adding Built-in Functions

```fsharp
// In setupBuiltins function
builtinFunctions.["newFunction"] <- fun args ->
    match args with
    | [expectedArg] -> Ok (result)
    | _ -> Error (InvalidArguments ("newFunction", "description"))
```

### Adding New Data Types

1. Add to `Value` type
2. Add conversion functions
3. Add operation support
4. Update error messages

## Testing APIs

### Test Structure

Tests are organized by module:

- `LexerTests.fs`: Lexer functionality
- `ParserTests.fs`: Parser functionality  
- `InterpreterTests.fs`: Interpreter functionality
- `ExampleTests.fs`: End-to-end example tests

### Testing Utilities

```fsharp
// Test a complete program
let testProgram source expectedOutput =
    match tokenize source with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok value -> assertEqual expectedOutput (valueToString value)
            | Error err -> failwith (sprintf "Runtime error: %A" err)
        | Error err -> failwith (sprintf "Parse error: %A" err)
    | Error err -> failwith (sprintf "Lexer error: %A" err)
```

### Test Categories

1. **Unit Tests**: Individual function testing
2. **Integration Tests**: Module interaction testing
3. **Example Tests**: Complete program validation
4. **Error Tests**: Error handling validation
5. **Performance Tests**: Performance characteristics

## Development Workflow

### Making Changes

1. **Identify the module** that needs changes
2. **Update the types** if necessary
3. **Implement the functionality**
4. **Add tests** for the new functionality
5. **Update documentation**

### Debugging

1. **Add debug prints** to trace execution
2. **Use the interactive mode** to test components
3. **Write unit tests** to isolate issues
4. **Check error messages** for clarity

### Performance Considerations

- **Immutable data structures**: Good for correctness, may impact performance
- **Recursive functions**: May cause stack overflow on large inputs
- **String operations**: Can be expensive for large strings
- **Environment copying**: Function calls create new environments

## Conclusion

This API documentation provides a comprehensive overview of the Teach programming language implementation. The modular architecture makes it easy to understand, extend, and maintain the interpreter.

For more information:
- See [CONTRIBUTING.md](CONTRIBUTING.md) for contribution guidelines
- Check [SPECIFICATION.md](SPECIFICATION.md) for language specification
- Review the test files for usage examples
- Examine the source code for implementation details

The Teach interpreter is designed to be educational, maintainable, and extensible. Each module has a clear responsibility and well-defined interfaces, making it an excellent codebase for learning about interpreter implementation.