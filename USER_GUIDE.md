# Teach Programming Language User Guide

Welcome to the Teach programming language! This guide will help you get started with Teach, understand its features, and write your first programs.

## Table of Contents

1. [Getting Started](#getting-started)
2. [Your First Program](#your-first-program)
3. [Working with Variables](#working-with-variables)
4. [Functions and Code Organization](#functions-and-code-organization)
5. [Making Decisions with Conditionals](#making-decisions-with-conditionals)
6. [Repeating Actions with Loops](#repeating-actions-with-loops)
7. [Working with User Input](#working-with-user-input)
8. [Common Patterns and Best Practices](#common-patterns-and-best-practices)
9. [Debugging Your Programs](#debugging-your-programs)
10. [Next Steps](#next-steps)

## Getting Started

### Installation

If you haven't installed Teach yet, please follow the [Installation Guide](INSTALLATION.md).

### Running Programs

You can run Teach programs in two ways:

1. **Execute a file**: Save your program to a `.teach` file and run it:
   ```bash
   teach myprogram.teach
   ```

2. **Interactive mode**: Start the interactive REPL (Read-Eval-Print Loop):
   ```bash
   teach --interactive
   ```

### Getting Help

- Use `teach --help` to see all available options
- For language reference, see [SPECIFICATION.md](SPECIFICATION.md)
- For build instructions, see [BUILD.md](BUILD.md)

## Your First Program

Let's start with the traditional "Hello, World!" program:

```teach
// hello_world.teach
print("Hello, World!");
```

Save this as `hello_world.teach` and run it:

```bash
teach hello_world.teach
```

You should see:
```
Hello, World!
```

### Understanding the Code

- `print()` is a built-in function that displays text
- Text (strings) are enclosed in double quotes
- Comments start with `//` and help explain your code
- Statements end with a semicolon (`;`)

## Working with Variables

Variables store data that your program can use and modify.

### Basic Variable Assignment

```teach
// Basic variable assignment
let name = "Alice";
let age = 25;
let height = 5.6;
let isStudent = true;

print("Name: " + name);
print("Age: " + toString(age));
print("Height: " + toString(height));
print("Is student: " + toString(isStudent));
```

### Variable Types

Teach supports three main data types:

1. **Numbers**: `42`, `3.14`, `-17`
2. **Strings**: `"Hello"`, `"123"`, `""`
3. **Booleans**: `true`, `false`

### Variable Scope

Variables have different scopes depending on how they're declared:

```teach
// Block-scoped with 'let' (recommended)
let x = 10;
{
    let x = 20;  // Different variable
    print(x);    // Prints: 20
}
print(x);        // Prints: 10

// Function-scoped with 'var'
var y = 30;
{
    var y = 40;  // Same variable
    print(y);    // Prints: 40
}
print(y);        // Prints: 40
```

### Working with Numbers

```teach
// Arithmetic operations
let a = 10;
let b = 3;

print("Addition: " + toString(a + b));       // 13
print("Subtraction: " + toString(a - b));    // 7
print("Multiplication: " + toString(a * b)); // 30
print("Division: " + toString(a / b));       // 3.333...

// Math functions
print("Absolute value: " + toString(abs(-5)));    // 5
print("Square root: " + toString(sqrt(16)));       // 4
print("Power: " + toString(pow(2, 3)));            // 8
print("Min: " + toString(min(5, 3)));              // 3
print("Max: " + toString(max(5, 3)));              // 5
```

### Working with Strings

```teach
// String operations
let firstName = "John";
let lastName = "Doe";

// Concatenation
let fullName = firstName + " " + lastName;
print("Full name: " + fullName);

// String functions
print("Length: " + toString(length(fullName)));
print("Substring: " + substring(fullName, 0, 4));
print("Concat: " + concat(firstName, lastName));

// Converting between types
let numberStr = "42";
let number = toNumber(numberStr);
print("Number: " + toString(number + 8));  // 50
```

## Functions and Code Organization

Functions help organize your code into reusable pieces.

### Basic Functions

```teach
// Function without parameters
function greet() {
    print("Hello there!");
}

// Function with parameters
function greetPerson(name) {
    print("Hello, " + name + "!");
}

// Function with return value
function add(a, b) {
    return a + b;
}

// Using functions
greet();
greetPerson("Alice");
let result = add(5, 3);
print("5 + 3 = " + toString(result));
```

### More Complex Functions

```teach
// Function with multiple parameters and logic
function calculateBMI(weight, height) {
    let bmi = weight / (height * height);
    
    if (bmi < 18.5) {
        return "Underweight";
    } else if (bmi < 25) {
        return "Normal weight";
    } else if (bmi < 30) {
        return "Overweight";
    } else {
        return "Obese";
    }
}

// Using the function
let status = calculateBMI(70, 1.75);
print("BMI Status: " + status);
```

## Making Decisions with Conditionals

Conditionals let your program make decisions based on conditions.

### If Statements

```teach
let temperature = 75;

if (temperature > 80) {
    print("It's hot outside!");
} else if (temperature > 60) {
    print("It's nice outside!");
} else {
    print("It's cold outside!");
}
```

### Comparison Operators

```teach
let a = 10;
let b = 5;

print("a == b: " + toString(a == b));  // false
print("a != b: " + toString(a != b));  // true
print("a > b: " + toString(a > b));    // true
print("a < b: " + toString(a < b));    // false
print("a >= b: " + toString(a >= b));  // true
print("a <= b: " + toString(a <= b));  // false
```

### Logical Operators

```teach
let age = 25;
let hasLicense = true;

// AND operator
if (age >= 18 && hasLicense) {
    print("Can drive!");
}

// OR operator
if (age < 18 || !hasLicense) {
    print("Cannot drive!");
}

// NOT operator
if (!hasLicense) {
    print("Need to get a license!");
}
```

## Repeating Actions with Loops

Loops let you repeat code multiple times.

### While Loops

```teach
// Count from 1 to 5
let count = 1;
while (count <= 5) {
    print("Count: " + toString(count));
    count = count + 1;
}
```

### Common Loop Patterns

```teach
// Sum numbers from 1 to 10
let sum = 0;
let i = 1;
while (i <= 10) {
    sum = sum + i;
    i = i + 1;
}
print("Sum of 1 to 10: " + toString(sum));

// Print multiplication table
let number = 5;
let multiplier = 1;
while (multiplier <= 10) {
    let result = number * multiplier;
    print(toString(number) + " x " + toString(multiplier) + " = " + toString(result));
    multiplier = multiplier + 1;
}
```

## Working with User Input

Make your programs interactive with user input.

### Basic Input

```teach
// Get user input
let name = input("What's your name? ");
print("Hello, " + name + "!");

// Get number input
let ageStr = input("How old are you? ");
let age = toNumber(ageStr);
print("You are " + toString(age) + " years old!");
```

### Input Validation

```teach
function getPositiveNumber(prompt) {
    let number = 0;
    while (number <= 0) {
        let input = input(prompt);
        number = toNumber(input);
        if (number <= 0) {
            print("Please enter a positive number!");
        }
    }
    return number;
}

let radius = getPositiveNumber("Enter circle radius: ");
let area = 3.14159 * radius * radius;
print("Area: " + toString(area));
```

## Common Patterns and Best Practices

### Naming Conventions

```teach
// Good variable names
let userName = "Alice";
let maxScore = 100;
let isGameOver = false;

// Good function names
function calculateTotalPrice(price, taxRate) {
    return price * (1 + taxRate);
}

function checkIfValidEmail(email) {
    return length(email) > 0;  // Simplified check
}
```

### Code Organization

```teach
// Organize related functions together
function convertTemperature(celsius) {
    return celsius * 9 / 5 + 32;
}

function displayTemperature(celsius) {
    let fahrenheit = convertTemperature(celsius);
    print(toString(celsius) + "°C = " + toString(fahrenheit) + "°F");
}

// Main program logic
function main() {
    let temp = toNumber(input("Enter temperature in Celsius: "));
    displayTemperature(temp);
}

main();
```

### Error Prevention

```teach
function safeDivide(a, b) {
    if (b == 0) {
        print("Error: Cannot divide by zero!");
        return 0;
    }
    return a / b;
}

let result = safeDivide(10, 0);
print("Result: " + toString(result));
```

## Debugging Your Programs

### Common Errors and Solutions

1. **Syntax Errors**
   ```teach
   // Error: Missing semicolon
   let x = 5
   
   // Fix: Add semicolon
   let x = 5;
   ```

2. **Undefined Variables**
   ```teach
   // Error: Variable not defined
   print(myName);
   
   // Fix: Define variable first
   let myName = "Alice";
   print(myName);
   ```

3. **Type Errors**
   ```teach
   // Error: Can't add string and number directly
   let result = "Age: " + 25;
   
   // Fix: Convert number to string
   let result = "Age: " + toString(25);
   ```

### Debugging Techniques

1. **Add print statements**
   ```teach
   function debugExample(x) {
       print("DEBUG: x = " + toString(x));
       let result = x * 2;
       print("DEBUG: result = " + toString(result));
       return result;
   }
   ```

2. **Use the interactive mode**
   ```bash
   teach --interactive
   ```
   Then test expressions and functions step by step.

3. **Check your logic**
   ```teach
   // Use boolean expressions to check conditions
   let x = 10;
   print("x > 5: " + toString(x > 5));
   print("x < 5: " + toString(x < 5));
   ```

## Next Steps

### Continue Learning

1. **Work through the tutorials** in the `tutorials/` directory
2. **Study the examples** in the `examples/` directory
3. **Read the language specification** in [SPECIFICATION.md](SPECIFICATION.md)

### Practice Projects

1. **Calculator**: Create a calculator that performs basic arithmetic
2. **Number Guessing Game**: Computer picks a number, user guesses
3. **To-Do List**: Simple task management program
4. **Quiz Game**: Ask questions and keep score

### Advanced Topics

1. **Complex algorithms**: Sorting, searching
2. **Data structures**: Arrays (when implemented)
3. **File handling**: Reading and writing files (when implemented)
4. **Modules**: Organizing code across files (when implemented)

### Getting Help

- **Documentation**: Check [SPECIFICATION.md](SPECIFICATION.md) for language details
- **Examples**: Look at programs in the `examples/` directory
- **Community**: Report issues or ask questions on GitHub
- **Interactive Mode**: Use `teach --interactive` to experiment

### Contributing

If you find bugs or want to contribute improvements:

1. Check the [Contributing Guide](CONTRIBUTING.md)
2. Look at open issues on GitHub
3. Submit bug reports or feature requests
4. Contribute code improvements

## Summary

You've learned the basics of the Teach programming language:

- **Variables**: Store and manipulate data
- **Functions**: Organize code into reusable pieces
- **Conditionals**: Make decisions in your programs
- **Loops**: Repeat actions efficiently
- **Input/Output**: Interact with users
- **Debugging**: Find and fix problems

The Teach language is designed to be simple and educational, helping you learn programming fundamentals that transfer to other languages. Keep practicing, experiment with the interactive mode, and don't be afraid to make mistakes – that's how you learn!

Happy coding! 🚀