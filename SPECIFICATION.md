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
- Not directly expressible in code (internal type)

## Variables and Assignment

### Variable Assignment
Variables can be created through direct assignment or explicit declaration:

```teach
// Direct assignment (legacy style)
x = 42;
name = "Alice";
isReady = true;

// Explicit declarations (recommended)
let x = 42;
var name = "Alice";
let isReady = true;
```

### Variable Declaration Keywords

#### `let` declarations (Block-scoped)
- Variables declared with `let` are block-scoped
- Cannot be redeclared in the same scope
- Recommended for most variable declarations

```teach
let x = 10;
{
    let x = 20;  // This is a different variable
    print(x);    // Outputs: 20
}
print(x);        // Outputs: 10
```

#### `var` declarations (Function-scoped)
- Variables declared with `var` are function-scoped
- Can be redeclared in the same scope
- Useful for compatibility with other languages

```teach
var x = 10;
function example() {
    var x = 20;  // Function-scoped variable
    print(x);    // Outputs: 20
}
example();
print(x);        // Outputs: 10
```

### Variable Usage
Once assigned, variables can be used in expressions:

```teach
let x = 10;
let y = 20;
let sum = x + y;
print(sum);  // Outputs: 30
```

### Variable Scope
- Variables declared with `let` are block-scoped
- Variables declared with `var` are function-scoped
- Direct assignment creates function-scoped variables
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

### Example Control Flow
```teach
let count = 0;
while (count < 5) {
    print("Count is: " + toString(count));
    count = count + 1;
}

if (count == 5) {
    print("Loop completed!");
}
```

## Built-in Functions

Teach provides several built-in functions for common operations:

### Input/Output
- `print(value)` - Display a value
- `input()` - Read user input
- `input(prompt)` - Read user input with a prompt

### Mathematical Functions
- `abs(number)` - Absolute value
- `min(a, b)` - Minimum of two numbers
- `max(a, b)` - Maximum of two numbers
- `sqrt(number)` - Square root
- `pow(base, exponent)` - Power function

### String Functions
- `length(string)` - Length of a string
- `substring(string, start, length)` - Extract substring
- `concat(string1, string2)` - Concatenate strings

### Type Conversion
- `toString(value)` - Convert to string
- `toNumber(string)` - Convert string to number

### Examples
```teach
print("Hello, World!");
name = input("Enter your name: ");
print("Hello, " + name + "!");

result = sqrt(16);
print("Square root of 16 is: " + toString(result));
```

## Operators

### Arithmetic Operators
- `+` - Addition
- `-` - Subtraction
- `*` - Multiplication
- `/` - Division
- `-` - Unary minus (negation)

### Comparison Operators
- `==` - Equal to
- `!=` - Not equal to
- `<` - Less than
- `>` - Greater than
- `<=` - Less than or equal to
- `>=` - Greater than or equal to

### Logical Operators
- `&&` - Logical AND
- `||` - Logical OR
- `!` - Logical NOT

### Assignment Operator
- `=` - Assignment

### Operator Precedence
1. `!`, `-` (unary)
2. `*`, `/`
3. `+`, `-`
4. `<`, `>`, `<=`, `>=`
5. `==`, `!=`
6. `&&`
7. `||`
8. `=`

## Comments

Comments are used to add explanations and notes to code:

```teach
// This is a single-line comment
let x = 42; // Comments can also go at the end of a line

// Use comments to explain complex logic
function calculateArea(radius) {
    // Area of a circle: π * r²
    return 3.14159 * radius * radius;
}
```

## Example Programs

### Hello World
```teach
print("Hello, World!");
```

### Simple Calculator
```teach
let a = toNumber(input("Enter first number: "));
let b = toNumber(input("Enter second number: "));
let operation = input("Enter operation (+, -, *, /): ");

if (operation == "+") {
    print("Result: " + toString(a + b));
} else if (operation == "-") {
    print("Result: " + toString(a - b));
} else if (operation == "*") {
    print("Result: " + toString(a * b));
} else if (operation == "/") {
    if (b != 0) {
        print("Result: " + toString(a / b));
    } else {
        print("Error: Division by zero!");
    }
} else {
    print("Error: Unknown operation!");
}
```

### Number Guessing Game
```teach
function playGame() {
    let secret = 42; // In a real game, this would be random
    let guess = 0;
    let attempts = 0;
    
    print("Welcome to the Number Guessing Game!");
    print("I'm thinking of a number between 1 and 100.");
    
    while (guess != secret) {
        guess = toNumber(input("Enter your guess: "));
        attempts = attempts + 1;
        
        if (guess < secret) {
            print("Too low! Try again.");
        } else if (guess > secret) {
            print("Too high! Try again.");
        } else {
            print("Congratulations! You guessed it in " + toString(attempts) + " attempts.");
        }
    }
}

playGame();
```

## Error Handling

Teach provides clear, educational error messages:

### Common Error Types
1. **Syntax Errors**: Problems with code structure
2. **Runtime Errors**: Issues that occur during program execution
3. **Type Errors**: Mismatched data types in operations
4. **Undefined Variables**: Using variables that haven't been declared
5. **Division by Zero**: Mathematical errors

### Error Message Examples
```
Error: Undefined variable 'x'
Hint: Did you mean to declare 'x' first? Try: let x = value;

Error: Cannot divide by zero
Hint: Check that your denominator is not zero before dividing

Error: Function 'calculateArea' expects 1 argument but got 2
Hint: Check the function definition and make sure you're passing the correct number of arguments
```

## Learning Progression

The Teach language is designed to support a progressive learning approach:

### Beginner Level (Lessons 1-3)
- Basic syntax and structure
- Variables and simple data types
- Basic input/output with `print()` and `input()`
- Simple arithmetic operations

### Intermediate Level (Lessons 4-6)
- Functions and parameters
- Conditional statements (`if`/`else`)
- Loops (`while`)
- String manipulation

### Advanced Level (Lessons 7-8)
- Complex problem solving
- Program organization and structure
- Error handling and debugging
- Best practices and code style

### Key Learning Milestones
1. **First Program**: Successfully run a "Hello, World!" program
2. **Variables**: Understand how to store and use data
3. **Functions**: Create reusable code blocks
4. **Control Flow**: Make decisions and repeat actions
5. **Problem Solving**: Combine concepts to solve real problems
6. **Debugging**: Identify and fix errors independently
7. **Code Organization**: Write clean, readable programs
8. **Transfer**: Apply concepts to other programming languages

### Assessment Strategies
- **Formative**: Interactive exercises and immediate feedback
- **Summative**: Project-based assessments and portfolio development
- **Peer Review**: Code reading and collaborative problem solving
- **Self-Assessment**: Reflection on learning progress and challenges

## Conclusion

The Teach programming language provides a gentle introduction to programming concepts while maintaining the rigor necessary for students to transfer their knowledge to other programming languages. Its design prioritizes clarity, educational value, and student engagement over advanced features or performance optimization.

By focusing on core programming concepts and providing immediate feedback, Teach creates an environment where students can experiment, make mistakes, and learn from them in a supportive and encouraging context.