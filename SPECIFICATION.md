# Teach Programming Language Specification

## Table of Contents
1. [Language Vision and Philosophy](#language-vision-and-philosophy)
2. [Educational Goals](#educational-goals)
3. [Target Audience](#target-audience)
4. [Language Overview](#language-overview)
5. [Syntax and Semantics](#syntax-and-semantics)
6. [Data Types](#data-types)
7. [Variables and Assignment](#variables-and-assignment)
8. [Functions](#functions)
9. [Control Structures](#control-structures)
10. [Built-in Functions](#built-in-functions)
11. [Operators](#operators)
12. [Comments](#comments)
13. [Example Programs](#example-programs)
14. [Error Handling](#error-handling)
15. [Learning Progression](#learning-progression)

## Language Vision and Philosophy

### Core Vision
Teach is a simple, approachable programming language specifically designed for educational purposes. It aims to introduce programming concepts in a clear, intuitive manner while maintaining the fundamental principles that make programming powerful and elegant.

### Educational Philosophy
The design of Teach is guided by several key educational principles:

1. **Simplicity First**: The language syntax is clean and minimal, removing unnecessary complexity that can confuse beginners
2. **Immediate Feedback**: Programs can be run immediately with clear, helpful error messages
3. **Gradual Complexity**: Language features are designed to be introduced progressively, from basic concepts to more advanced ones
4. **Real-World Relevance**: Despite its simplicity, Teach teaches concepts that transfer directly to professional programming languages
5. **Encouraging Experimentation**: The REPL environment and forgiving error handling encourage students to experiment and learn through exploration

### Design Principles
- **Explicit over Implicit**: Code should be clear and readable, with minimal "magic" behavior
- **Consistent Syntax**: Similar concepts use similar syntax patterns
- **Helpful Error Messages**: Errors should guide students toward solutions rather than frustrate them
- **Minimal Cognitive Load**: Students should focus on learning programming concepts, not language quirks

## Educational Goals

Teach is designed to introduce students to the following fundamental programming concepts:

### Primary Learning Objectives
1. **Sequential Execution**: Understanding how programs execute step by step
2. **Variables and Data**: Learning to store and manipulate data
3. **Functions**: Understanding code organization and reusability
4. **Control Flow**: Making decisions and repeating actions
5. **Problem Decomposition**: Breaking complex problems into smaller, manageable pieces
6. **Debugging**: Identifying and fixing errors in code

### Secondary Learning Objectives
1. **Input/Output**: Interacting with users and displaying results
2. **Expressions and Operators**: Performing calculations and comparisons
3. **Boolean Logic**: Understanding true/false conditions
4. **Program Structure**: Organizing code in a logical, readable manner
5. **Best Practices**: Writing clean, maintainable code

## Target Audience

### Primary Audience
- **Complete Programming Beginners**: Students with no prior programming experience
- **Age Range**: 12+ years old (adaptable based on mathematical maturity)
- **Educational Settings**: Schools, coding bootcamps, self-directed learners

### Secondary Audience
- **Educators**: Teachers looking for a simple language to introduce programming concepts
- **Parents**: Supporting children learning programming at home
- **Experienced Programmers**: Those wanting to understand language design or teach others

## Language Overview

Teach is a dynamically typed, interpreted language with the following characteristics:

- **Dynamically Typed**: Variables don't require explicit type declarations
- **Interpreted**: Programs are executed directly without compilation
- **Imperative**: Programs are sequences of statements that change program state
- **Functional Elements**: Functions are first-class citizens
- **Interactive**: Includes a REPL (Read-Eval-Print Loop) for immediate feedback

## Syntax and Semantics

### General Syntax Rules
1. **Case Sensitive**: `myVariable` and `myvariable` are different identifiers
2. **Statements**: Most statements end with a semicolon (`;`)
3. **Blocks**: Code blocks are enclosed in curly braces (`{` and `}`)
4. **Whitespace**: Spaces and tabs are generally ignored except for readability
5. **Comments**: Single-line comments start with `//`

### Identifiers
- Must start with a letter (a-z, A-Z) or underscore (_)
- Can contain letters, digits (0-9), and underscores
- Cannot be reserved keywords
- Examples: `x`, `myVariable`, `calculate_sum`, `player1`

### Keywords
The following words are reserved and cannot be used as identifiers:
- `function` - Define functions
- `if` - Conditional statements
- `else` - Alternative branch in conditionals
- `while` - Loop statements
- `for` - Loop statements (reserved for future use)
- `return` - Return values from functions
- `true` - Boolean literal
- `false` - Boolean literal
- `let` - Variable declarations (reserved for future use)
- `var` - Variable declarations (reserved for future use)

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
- Not directly expressible in code (internal type)

## Variables and Assignment

### Variable Assignment
Variables are created through assignment and don't require explicit declaration:

```teach
x = 42;
name = "Alice";
isReady = true;
```

### Variable Usage
Once assigned, variables can be used in expressions:

```teach
x = 10;
y = 20;
sum = x + y;
print(sum);  // Outputs: 30
```

### Variable Scope
- Variables are scoped to their enclosing function
- Global variables are accessible throughout the program
- Function parameters are local to the function

## Functions

Functions are the primary way to organize and reuse code in Teach.

### Function Definition
```teach
function functionName(parameter1, parameter2) {
    // function body
    return value;  // optional
}
```

### Function Examples
```teach
// Function with no parameters
function greet() {
    print("Hello, World!");
}

// Function with parameters
function add(a, b) {
    return a + b;
}

// Function with conditional logic
function max(a, b) {
    if (a > b) {
        return a;
    } else {
        return b;
    }
}
```

### Function Calls
```teach
greet();              // Calls function with no parameters
result = add(5, 3);   // Calls function with parameters
print(result);        // Outputs: 8
```

### Return Values
- Functions can return values using the `return` statement
- If no `return` is specified, the function returns `Unit`
- `return` immediately exits the function

## Control Structures

### If Statements
```teach
if (condition) {
    // code to execute if condition is true
}

if (condition) {
    // code for true condition
} else {
    // code for false condition
}
```

### While Loops
```teach
while (condition) {
    // code to repeat while condition is true
}
```

### Example Control Structures
```teach
// Conditional execution
score = 85;
if (score >= 90) {
    print("Excellent!");
} else if (score >= 80) {
    print("Good job!");
} else {
    print("Keep trying!");
}

// Loop example
count = 1;
while (count <= 5) {
    print(count);
    count = count + 1;
}
```

## Built-in Functions

### print(value)
Outputs a value to the console followed by a newline.

```teach
print("Hello, World!");    // Outputs: Hello, World!
print(42);                 // Outputs: 42
print(true);               // Outputs: true
```

### input(prompt)
Reads a line of text from the user.

```teach
name = input("What is your name? ");
print("Hello, " + name + "!");
```

## Operators

### Arithmetic Operators
- `+` Addition
- `-` Subtraction
- `*` Multiplication
- `/` Division

### Comparison Operators
- `==` Equal to
- `!=` Not equal to
- `<` Less than
- `>` Greater than
- `<=` Less than or equal to
- `>=` Greater than or equal to

### Logical Operators
- `&&` Logical AND
- `||` Logical OR
- `!` Logical NOT

### Assignment Operator
- `=` Assignment

### Operator Precedence (highest to lowest)
1. `!` (unary NOT), `-` (unary minus)
2. `*`, `/`
3. `+`, `-`
4. `<`, `>`, `<=`, `>=`
5. `==`, `!=`
6. `&&`
7. `||`
8. `=`

## Comments

Single-line comments start with `//` and continue to the end of the line:

```teach
// This is a comment
x = 42;  // This is also a comment
```

Comments are ignored by the interpreter and are used for documentation and explanation.

## Example Programs

### Hello World
```teach
// A simple Hello World program
function main() {
    print("Hello, World!");
}

main();
```

### Calculator
```teach
// A simple calculator with basic operations
function add(a, b) {
    return a + b;
}

function subtract(a, b) {
    return a - b;
}

function multiply(a, b) {
    return a * b;
}

function divide(a, b) {
    if (b == 0) {
        print("Error: Division by zero!");
        return 0;
    }
    return a / b;
}

function main() {
    x = 10;
    y = 5;
    
    print("x + y = ");
    print(add(x, y));
    
    print("x - y = ");
    print(subtract(x, y));
    
    print("x * y = ");
    print(multiply(x, y));
    
    print("x / y = ");
    print(divide(x, y));
}

main();
```

### Interactive Number Guessing Game
```teach
// Number guessing game
function main() {
    target = 7;  // Secret number
    guess = 0;
    attempts = 0;
    
    print("Welcome to the Number Guessing Game!");
    print("I'm thinking of a number between 1 and 10.");
    
    while (guess != target) {
        guess = input("Enter your guess: ");
        attempts = attempts + 1;
        
        if (guess < target) {
            print("Too low! Try again.");
        } else if (guess > target) {
            print("Too high! Try again.");
        } else {
            print("Congratulations! You guessed it!");
            print("It took you " + attempts + " attempts.");
        }
    }
}

main();
```

## Error Handling

Teach provides clear, educational error messages for common programming mistakes:

### Lexical Errors
- **Unexpected Character**: When an invalid character is encountered
- **Unterminated String**: When a string is not properly closed

### Syntax Errors
- **Unexpected Token**: When the parser encounters an unexpected token
- **Unexpected End of File**: When the program ends unexpectedly
- **Invalid Expression**: When an expression is malformed

### Runtime Errors
- **Undefined Variable**: When trying to use a variable that hasn't been defined
- **Undefined Function**: When trying to call a function that doesn't exist
- **Invalid Operation**: When performing an unsupported operation
- **Type Error**: When operations are performed on incompatible types
- **Division by Zero**: When dividing by zero

### Example Error Messages
```
Lexer Error: Unexpected character '@' at line 1, column 5
Parse Error: Unexpected token 'Identifier("x")' at position 3
Runtime Error: Undefined variable 'myVar'
Runtime Error: Division by zero
```

## Learning Progression

### Beginner Level (Lessons 1-3)
1. **Basic Output**: Using `print()` to display messages
2. **Variables**: Storing and using simple values
3. **Basic Arithmetic**: Performing calculations

### Intermediate Level (Lessons 4-6)
4. **Input**: Getting data from users with `input()`
5. **Conditionals**: Making decisions with `if/else`
6. **Functions**: Creating reusable code blocks

### Advanced Level (Lessons 7-9)
7. **Loops**: Repeating actions with `while`
8. **Problem Solving**: Combining concepts to solve complex problems
9. **Best Practices**: Writing clean, maintainable code

### Mastery Level (Lessons 10+)
10. **Advanced Functions**: Complex function design and usage
11. **Algorithm Design**: Implementing common algorithms
12. **Project Work**: Building complete programs

## Implementation Notes

This specification describes the Teach language as implemented in F#. The implementation includes:

- **Lexer**: Tokenizes source code into meaningful symbols
- **Parser**: Builds an Abstract Syntax Tree (AST) from tokens
- **Interpreter**: Executes the AST with runtime environment management
- **CLI**: Provides both file execution and interactive REPL modes
- **Error Handling**: Comprehensive error reporting at all levels

The language is designed to be extended with additional features as students progress, such as:
- Arrays and lists
- More built-in functions
- File I/O operations
- Advanced control structures (for loops, switch statements)
- Object-oriented features (if appropriate for the curriculum)

---

*This specification serves as both a reference for the language implementation and a guide for educators using Teach in their programming courses.*