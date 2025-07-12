# Teach Programming Language Specification

## Overview

Teach is a simple programming language designed specifically for educational purposes. It aims to introduce programming concepts in an easy-to-understand manner, making it suitable for beginners learning their first programming language.

## Language Goals

- **Simplicity**: Minimal syntax that focuses on core programming concepts
- **Educational**: Clear error messages and intuitive behavior
- **Safety**: Prevent common programming errors through design
- **Readability**: Code should be self-documenting and easy to understand

## Language Features

### Core Concepts

- **Variables**: Store and manipulate data
- **Functions**: Organize code into reusable blocks
- **Control Structures**: Conditional statements and loops
- **Input/Output**: Interact with users and files

### Data Types

1. **Number**: Integer and floating-point numbers
   - Examples: `42`, `3.14`, `-17`

2. **String**: Text enclosed in double quotes
   - Examples: `"Hello, World!"`, `""`

3. **Boolean**: True/false values
   - Examples: `true`, `false`

4. **Array**: Ordered collection of values
   - Examples: `[1, 2, 3]`, `["a", "b", "c"]`

## Syntax Specification

### Comments

```teach
// Single-line comment
/* Multi-line comment */
```

### Variables

```teach
let name = "Alice";
let age = 25;
let isStudent = true;
let scores = [85, 92, 78];
```

### Functions

```teach
function greet(name) {
    print("Hello, " + name + "!");
}

function add(a, b) {
    return a + b;
}
```

### Control Structures

#### Conditional Statements

```teach
if (age >= 18) {
    print("You are an adult");
} else if (age >= 13) {
    print("You are a teenager");
} else {
    print("You are a child");
}
```

#### Loops

```teach
// For loop
for (let i = 0; i < 5; i = i + 1) {
    print(i);
}

// While loop
let count = 0;
while (count < 3) {
    print("Count: " + count);
    count = count + 1;
}
```

### Operators

#### Arithmetic Operators
- `+` Addition
- `-` Subtraction
- `*` Multiplication
- `/` Division
- `%` Modulo

#### Comparison Operators
- `==` Equal to
- `!=` Not equal to
- `<` Less than
- `>` Greater than
- `<=` Less than or equal to
- `>=` Greater than or equal to

#### Logical Operators
- `&&` Logical AND
- `||` Logical OR
- `!` Logical NOT

#### Assignment Operators
- `=` Assignment

### Built-in Functions

#### Input/Output
- `print(value)` - Display output to console
- `input(prompt)` - Get user input

#### Type Conversion
- `str(value)` - Convert to string
- `int(value)` - Convert to integer
- `float(value)` - Convert to floating point
- `len(value)` - Get length of string or array

#### Mathematical Functions
- `abs(number)` - Absolute value
- `max(a, b)` - Maximum value
- `min(a, b)` - Minimum value
- `sqrt(number)` - Square root
- `pow(base, exponent)` - Raise base to power
- `round(number)` - Round to nearest integer
- `floor(number)` - Round down to integer
- `ceil(number)` - Round up to integer

#### String Functions
- `substring(string, start, end)` - Extract substring
- `uppercase(string)` - Convert to uppercase
- `lowercase(string)` - Convert to lowercase
- `split(string, delimiter)` - Split string into array
- `join(array, delimiter)` - Join array elements into string
- `replace(string, old, new)` - Replace substring

#### Array Functions
- `push(array, value)` - Add element to end
- `pop(array)` - Remove and return last element
- `sort(array)` - Sort array elements in-place
- `reverse(array)` - Reverse array order in-place
- `slice(array, start, end)` - Extract subarray

#### Utility Functions
- `type(value)` - Get type of value as string
- `random()` - Generate random number between 0 and 1
- `randomInt(min, max)` - Generate random integer in range
- `sleep(seconds)` - Pause execution for specified seconds
- `clear()` - Clear console screen

## Program Structure

Every Teach program consists of:

1. **Optional variable declarations**
2. **Function definitions**
3. **Main execution block**

### Example Program

```teach
// Variable declarations
let pi = 3.14159;

// Function definitions
function calculateArea(radius) {
    return pi * radius * radius;
}

function main() {
    let radius = input("Enter circle radius: ");
    let area = calculateArea(radius);
    print("Area: " + area);
}

// Program execution
main();
```

## Scoping Rules

1. **Global Scope**: Variables declared outside functions
2. **Function Scope**: Variables declared inside functions
3. **Block Scope**: Variables declared inside control structures

Variables in inner scopes can shadow variables in outer scopes.

## Error Handling

### Syntax Errors

The language provides clear error messages for syntax violations:

```
Error: Unexpected token 'function' at line 5, column 3
Expected: variable declaration or statement
Suggestion: Did you mean to declare a function outside of this block?
```

### Runtime Errors

Runtime errors include helpful context and suggestions:

```
Error: Division by zero at line 12, column 15
In expression: result = x / y
Note: Make sure to check if the divisor is zero before division
```

### Type Errors

Type mismatches are caught and explained:

```
Error: Cannot add string and number at line 8, column 20
In expression: "Hello" + 42
Suggestion: Convert the number to string: "Hello" + string(42)
```

## Reserved Words

The following words are reserved and cannot be used as identifiers:

- `let`
- `function`
- `return`
- `if`
- `else`
- `for`
- `while`
- `true`
- `false`
- `and`
- `or`
- `not`

## Examples

### Basic Calculator

```teach
function add(a, b) {
    return a + b;
}

function subtract(a, b) {
    return a - b;
}

function main() {
    let x = input("Enter first number: ");
    let y = input("Enter second number: ");
    let operation = input("Enter operation (+, -): ");
    
    let result;
    if (operation == "+") {
        result = add(x, y);
    } else if (operation == "-") {
        result = subtract(x, y);
    } else {
        print("Unknown operation");
        return;
    }
    
    print("Result: " + result);
}

main();
```

### Array Processing

```teach
function findMaximum(numbers) {
    let max = numbers[0];
    for (let i = 1; i < length(numbers); i = i + 1) {
        if (numbers[i] > max) {
            max = numbers[i];
        }
    }
    return max;
}

function main() {
    let scores = [85, 92, 78, 96, 88];
    let highest = findMaximum(scores);
    print("Highest score: " + highest);
}

main();
```

## Grammar Summary

See `grammar.bnf` for the complete formal grammar specification.

## Implementation Notes

- The language is designed to be implemented with a simple recursive descent parser
- All values are dynamically typed at runtime
- Garbage collection is handled automatically
- The interpreter should provide educational debugging features

## Future Considerations

- Object-oriented programming features
- Module system for larger programs
- Advanced error recovery mechanisms
- Interactive debugging capabilities
- Integration with educational tools and IDEs
