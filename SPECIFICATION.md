# Teach Programming Language Specification

Version 1.0.0

## Introduction

Teach is a simple, educational programming language designed to help students learn fundamental programming concepts. It features a clean, beginner-friendly syntax while maintaining the core constructs found in modern programming languages.

## Language Overview

### Design Philosophy

Teach is built around several key principles:

1. **Simplicity**: Clean, readable syntax that doesn't overwhelm beginners
2. **Familiarity**: Syntax patterns that prepare students for mainstream languages
3. **Safety**: Built-in protections against common beginner mistakes
4. **Expressiveness**: Sufficient features to write meaningful programs
5. **Educational Focus**: Designed specifically for learning, not production use

### Core Features

- **Dynamic Typing**: Variables don't need explicit type declarations
- **Garbage Collection**: Automatic memory management
- **First-class Functions**: Functions are values that can be passed around
- **Lexical Scoping**: Variables are scoped to the block where they're defined
- **Interactive REPL**: Real-time code evaluation for learning

## Syntax Overview

### Basic Structure

Teach programs consist of a series of statements. Statements can be:
- Variable declarations and assignments
- Function definitions
- Control flow statements (if/else, loops)
- Expression statements
- Return statements

### Comments

Teach supports single-line comments using `//`:

```teach
// This is a comment
let x = 42;  // This is also a comment
```

### Semicolons

Semicolons are optional in most contexts but recommended for clarity:

```teach
let x = 42      // Valid
let y = 43;     // Also valid (preferred)
```

## Lexical Elements

### Keywords

Teach has a small set of reserved keywords:

- `function` - Define functions
- `if` - Conditional statements
- `else` - Alternative branch in conditionals
- `while` - Loop statements
- `for` - Loop statements
- `return` - Return values from functions
- `true` - Boolean literal
- `false` - Boolean literal
- `let` - Block-scoped variable declarations
- `var` - Function-scoped variable declarations

## Data Types

Teach supports three primary data types:

### Number
- Represents both integers and floating-point numbers
- Examples: `42`, `3.14`, `-17`, `0.001`
- Supports standard arithmetic operations

### String
- Sequences of characters enclosed in double quotes
- Examples: `"Hello, World!"`, `"123"`, `""`
- Supports escape sequences: `\n` (newline), `\t` (tab), `\\` (backslash), `\"` (quote)

### Boolean
- Represents true/false values
- Literals: `true`, `false`
- Result of comparison and logical operations

### Unit
- Represents the absence of a meaningful value
- Returned by functions that don't explicitly return a value
- Not directly expressible in code

## Variables and Declarations

### Variable Declaration

Teach supports two types of variable declarations:

#### `let` Declarations (Block-scoped)

```teach
let x = 42;
let name = "Alice";
let isActive = true;
```

#### `var` Declarations (Function-scoped)

```teach
var counter = 0;
var message = "Hello";
var flag = false;
```

#### Assignment

Variables can be reassigned after declaration:

```teach
let x = 10;
x = 20;  // Valid reassignment
```

### Scoping Rules

- `let` variables are scoped to the block where they're declared
- `var` variables are scoped to the function where they're declared
- Variables must be declared before use
- Inner scopes can shadow outer scopes

## Operators

### Arithmetic Operators

- `+` - Addition
- `-` - Subtraction
- `*` - Multiplication
- `/` - Division
- `-` - Unary negation

### Comparison Operators

- `==` - Equality
- `!=` - Inequality
- `<` - Less than
- `>` - Greater than
- `<=` - Less than or equal
- `>=` - Greater than or equal

### Logical Operators

- `&&` - Logical AND
- `||` - Logical OR
- `!` - Logical NOT

### Operator Precedence

1. Unary operators (`!`, `-`)
2. Multiplicative (`*`, `/`)
3. Additive (`+`, `-`)
4. Relational (`<`, `>`, `<=`, `>=`)
5. Equality (`==`, `!=`)
6. Logical AND (`&&`)
7. Logical OR (`||`)

## Control Flow

### Conditional Statements

#### If Statement

```teach
if (condition) {
    // statements
}
```

#### If-Else Statement

```teach
if (condition) {
    // statements
} else {
    // alternative statements
}
```

### Loops

#### While Loop

```teach
while (condition) {
    // statements
}
```

#### For Loop

```teach
for (initialization; condition; increment) {
    // statements
}
```

Example:
```teach
for (let i = 0; i < 10; i = i + 1) {
    print(i);
}
```

## Functions

### Function Declaration

```teach
function functionName(param1, param2) {
    // function body
    return value;  // optional
}
```

### Function Calls

```teach
let result = functionName(arg1, arg2);
```

### Return Values

- Functions can return values using the `return` statement
- Functions without explicit return statements return `unit`
- Early returns are supported

### Examples

```teach
// Function with parameters and return value
function add(a, b) {
    return a + b;
}

// Function without return value
function greet(name) {
    print("Hello, " + name + "!");
}

// Function with conditional return
function max(a, b) {
    if (a > b) {
        return a;
    } else {
        return b;
    }
}
```

## Built-in Functions

Teach provides several built-in functions:

### I/O Functions

- `print(value)` - Output a value to the console
- `input()` - Read a line of input from the user

### Type Conversion Functions

- `toString(value)` - Convert a value to string
- `toNumber(value)` - Convert a string to number

### Utility Functions

- `length(string)` - Get the length of a string
- `type(value)` - Get the type of a value as a string

### Math Functions

- `abs(number)` - Absolute value
- `sqrt(number)` - Square root
- `round(number)` - Round to nearest integer
- `floor(number)` - Round down to integer
- `ceil(number)` - Round up to integer
- `min(a, b)` - Minimum of two numbers
- `max(a, b)` - Maximum of two numbers

## Error Handling

Teach provides basic error handling:

### Runtime Errors

- **Type Errors**: Invalid operations on incompatible types
- **Undefined Variables**: Accessing variables that haven't been declared
- **Invalid Arguments**: Calling functions with wrong number or type of arguments
- **Division by Zero**: Attempting to divide by zero

### Error Messages

Error messages are designed to be educational and helpful:

```
Error: Undefined variable 'x' at line 5
Error: Cannot add string and number at line 10
Error: Function 'add' expects 2 arguments, got 1 at line 15
```

## Program Structure

### Basic Program

```teach
// Simple program
let message = "Hello, World!";
print(message);
```

### Program with Functions

```teach
// Program with function definition
function factorial(n) {
    if (n <= 1) {
        return 1;
    } else {
        return n * factorial(n - 1);
    }
}

let result = factorial(5);
print("5! = " + toString(result));
```

### Main Function Pattern

```teach
// Common pattern for structured programs
function main() {
    let name = input("Enter your name: ");
    greet(name);
}

function greet(name) {
    print("Hello, " + name + "!");
}

main();
```

## Style Guide

### Naming Conventions

- Use camelCase for variables and functions: `userName`, `calculateTotal`
- Use descriptive names: `studentCount` instead of `sc`
- Use lowercase for keywords: `function`, `let`, `if`

### Code Organization

- Use consistent indentation (2 or 4 spaces)
- Group related functions together
- Add comments for complex logic
- Keep functions small and focused

### Examples

```teach
// Good style
function calculateCircleArea(radius) {
    let pi = 3.14159;
    return pi * radius * radius;
}

// Function with clear purpose
function isEven(number) {
    return number % 2 == 0;
}
```

## Language Limitations

### Intentional Limitations

Teach is designed as an educational language and intentionally lacks some features:

- No object-oriented programming
- No advanced data structures (arrays, objects)
- No modules or imports
- No exception handling
- No concurrency
- No file I/O beyond basic console operations

### Rationale

These limitations help students focus on fundamental programming concepts without getting overwhelmed by advanced features.

## Future Considerations

While maintaining simplicity, future versions might consider:

- Basic array support
- Simple object literals
- More built-in functions
- Better error messages
- Improved development tools

## Appendix

### Grammar Summary

```
program = statement*

statement = function_def | if_statement | while_statement | for_statement |
            return_statement | let_declaration | var_declaration |
            assignment | expression_statement | block

function_def = 'function' IDENTIFIER '(' parameter_list? ')' statement
if_statement = 'if' '(' expression ')' statement ('else' statement)?
while_statement = 'while' '(' expression ')' statement
for_statement = 'for' '(' statement? ';' expression? ';' statement? ')' statement
return_statement = 'return' expression? ';'?
let_declaration = 'let' IDENTIFIER '=' expression ';'?
var_declaration = 'var' IDENTIFIER '=' expression ';'?
assignment = IDENTIFIER '=' expression ';'?
expression_statement = expression ';'?
block = '{' statement* '}'

expression = logical_or
logical_or = logical_and ('||' logical_and)*
logical_and = equality ('&&' equality)*
equality = comparison (('==' | '!=') comparison)*
comparison = addition (('<' | '>' | '<=' | '>=') addition)*
addition = multiplication (('+' | '-') multiplication)*
multiplication = unary (('*' | '/') unary)*
unary = ('!' | '-') unary | primary
primary = NUMBER | STRING | 'true' | 'false' | IDENTIFIER |
          IDENTIFIER '(' argument_list? ')' | '(' expression ')'

parameter_list = IDENTIFIER (',' IDENTIFIER)*
argument_list = expression (',' expression)*
```

### Keywords List

- `function`
- `if`
- `else`
- `while`
- `for`
- `return`
- `true`
- `false`
- `let`
- `var`

### Built-in Functions List

- `print(value)`
- `input()`
- `toString(value)`
- `toNumber(value)`
- `length(string)`
- `type(value)`
- `abs(number)`
- `sqrt(number)`
- `round(number)`
- `floor(number)`
- `ceil(number)`
- `min(a, b)`
- `max(a, b)`
