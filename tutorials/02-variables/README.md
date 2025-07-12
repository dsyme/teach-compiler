# Variables Tutorial

This folder contains examples that teach you how to work with variables in the Teach programming language.

## variables-intro.teach

Introduction to variables and basic data types.

**What you'll learn:**
- How to declare variables using `var`
- Different data types (strings, numbers, booleans)
- How to assign values to variables
- How to change variable values
- How to use variables in print statements

**How to run:**
```bash
teach variables-intro.teach
```

## math-operations.teach

Mathematical operations with variables.

**What you'll learn:**
- How to perform arithmetic operations (+, -, *, /)
- How to store results in variables
- How to create complex expressions
- How to use parentheses for order of operations

**How to run:**
```bash
teach math-operations.teach
```

## Key Concepts

### Variable Declaration
Variables are declared using the `var` keyword:
```teach
var variableName = value;
```

### Data Types
Teach supports several basic data types:
- **Numbers**: `var age = 25;` (integers and decimals)
- **Strings**: `var name = "Alice";` (text in quotes)
- **Booleans**: `var isActive = true;` (true or false)

### Variable Assignment
You can change a variable's value after declaring it:
```teach
var count = 5;
count = 10;  // count is now 10
```

### Arithmetic Operations
Basic math operations are supported:
- Addition: `+`
- Subtraction: `-`
- Multiplication: `*`
- Division: `/`

### String Concatenation
Use the `+` operator to combine strings:
```teach
var greeting = "Hello, " + name + "!";
```