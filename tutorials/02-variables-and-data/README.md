# Tutorial 2: Variables and Data

## Overview
Welcome to Tutorial 2! In this tutorial, you'll learn how to store and work with different types of data using variables. Variables are like containers that hold information your programs can use and modify.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand what variables are and why they're useful
- Create variables using `let` and `var` declarations
- Work with different data types (numbers, strings, booleans)
- Assign and reassign values to variables
- Perform basic operations with variables

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Basic understanding of running Teach programs

## What Are Variables?

Think of variables as labeled boxes where you can store information. Just like you might label a box "Books" and put books inside it, you can create a variable called `bookCount` and store the number 5 in it.

Variables help you:
- Store information that your program needs to remember
- Give meaningful names to values (like `age` instead of just `25`)
- Reuse values throughout your program
- Make your code easier to read and understand

## Data Types in Teach

Teach works with three main types of data:

### Numbers
Numbers can be whole numbers (integers) or decimal numbers (floating-point):
```teach
let age = 16;           // Whole number
let height = 5.5;       // Decimal number
let temperature = -10;  // Negative number
```

### Strings
Strings are sequences of characters (letters, numbers, symbols) enclosed in double quotes:
```teach
let name = "Alice";
let message = "Hello, World!";
let empty = "";         // Empty string
```

### Booleans
Booleans represent true or false values:
```teach
let isStudent = true;
let isFinished = false;
```

## Creating Variables

There are three ways to create variables in Teach:

### Method 1: Direct Assignment (Legacy Style)
```teach
x = 42;
name = "Bob";
```

### Method 2: Using `let` (Recommended)
```teach
let x = 42;
let name = "Bob";
```

### Method 3: Using `var`
```teach
var x = 42;
var name = "Bob";
```

**Recommendation**: Use `let` for most variable declarations as it follows modern programming practices.

## Variable Names

When naming variables, follow these rules:
- Start with a letter (a-z, A-Z) or underscore (_)
- Can contain letters, numbers, and underscores
- Cannot use reserved words like `if`, `while`, `function`
- Use descriptive names that explain what the variable contains

**Good variable names:**
```teach
let studentAge = 16;
let firstName = "Maria";
let isComplete = true;
let score_total = 95;
```

**Poor variable names:**
```teach
let x = 16;        // What does x represent?
let a = "Maria";   // What does a mean?
let flag = true;   // What kind of flag?
```

## Using Variables

Once you create a variable, you can use it in your programs:

```teach
function main() {
    // Create variables
    let name = "Alex";
    let age = 17;
    let isStudent = true;
    
    // Use variables in print statements
    print("Name: " + name);
    print("Age: " + toString(age));
    print("Is student: " + toString(isStudent));
}

main();
```

## Changing Variable Values

You can change the value stored in a variable after creating it:

```teach
function main() {
    let score = 85;
    print("Initial score: " + toString(score));
    
    // Change the score
    score = 92;
    print("New score: " + toString(score));
    
    // Change it again
    score = score + 5;  // Add 5 to current score
    print("Final score: " + toString(score));
}

main();
```

## Basic Operations with Variables

### Arithmetic Operations
You can perform math with number variables:

```teach
function main() {
    let a = 10;
    let b = 3;
    
    let sum = a + b;        // Addition
    let difference = a - b;  // Subtraction
    let product = a * b;     // Multiplication
    let quotient = a / b;    // Division
    
    print("Sum: " + toString(sum));
    print("Difference: " + toString(difference));
    print("Product: " + toString(product));
    print("Quotient: " + toString(quotient));
}

main();
```

### String Operations
You can combine (concatenate) strings:

```teach
function main() {
    let firstName = "John";
    let lastName = "Smith";
    let fullName = firstName + " " + lastName;
    
    print("Full name: " + fullName);
}

main();
```

## Practical Examples

### Example 1: Personal Information Display
```teach
function main() {
    let name = "Sarah";
    let age = 15;
    let grade = 10;
    let favoriteSubject = "Mathematics";
    
    print("Student Information:");
    print("Name: " + name);
    print("Age: " + toString(age));
    print("Grade: " + toString(grade));
    print("Favorite Subject: " + favoriteSubject);
}

main();
```

### Example 2: Simple Calculator
```teach
function main() {
    let firstNumber = 12;
    let secondNumber = 8;
    
    print("First number: " + toString(firstNumber));
    print("Second number: " + toString(secondNumber));
    print("");
    
    print("Addition: " + toString(firstNumber + secondNumber));
    print("Subtraction: " + toString(firstNumber - secondNumber));
    print("Multiplication: " + toString(firstNumber * secondNumber));
    print("Division: " + toString(firstNumber / secondNumber));
}

main();
```

### Example 3: Circle Area Calculator
```teach
function main() {
    let radius = 5.0;
    let pi = 3.14159;
    
    // Calculate area using formula: π × r²
    let area = pi * radius * radius;
    
    print("Circle with radius: " + toString(radius));
    print("Area: " + toString(area));
}

main();
```

## Common Mistakes to Avoid

1. **Forgetting to declare variables:**
   ```teach
   // Wrong - x is not declared
   x = 10;
   
   // Correct
   let x = 10;
   ```

2. **Using variables before declaring them:**
   ```teach
   // Wrong - name is used before being declared
   print(name);
   let name = "Alice";
   
   // Correct
   let name = "Alice";
   print(name);
   ```

3. **Mixing up data types without conversion:**
   ```teach
   // This works - string concatenation
   let message = "Age: " + toString(25);
   
   // This might not work as expected
   let result = "5" + 3;  // Results in "53", not 8
   ```

## Examples

For practical examples of the concepts covered in this tutorial, check out the `examples/` directory:

- **`01-variable-declarations.teach`** - Basic variable creation with `let`
- **`02-data-types.teach`** - Working with numbers, strings, and booleans
- **`03-variable-reassignment.teach`** - Changing variable values
- **`04-basic-operations.teach`** - Mathematical and string operations
- **`05-practical-examples.teach`** - Real-world variable usage

Each example includes comments explaining the concepts and demonstrates best practices for working with variables in Teach.

## Exercises

### Exercise 1: Basic Variable Creation
Create variables to store your personal information:
- Your name (string)
- Your age (number)
- Whether you like programming (boolean)
- Print all three variables

### Exercise 2: Mathematical Operations
Create a program that:
- Stores two numbers in variables
- Calculates their sum, difference, product, and quotient
- Displays the results using meaningful messages

### Exercise 3: String Manipulation
Create variables for:
- Your first name
- Your last name
- Combine them into a full name
- Create a greeting message using the full name

### Exercise 4: Data Type Conversion
Practice converting between data types:
- Create a number variable
- Convert it to a string and print it
- Create a string that represents a number
- Experiment with what happens when you add them

### Exercise 5: Variable Reassignment
Create a program that:
- Declares a variable with an initial value
- Changes its value several times
- Prints the variable after each change
- Demonstrates how variables can evolve during program execution

## Key Takeaways

- Variables are containers that store data
- Use `let` to declare variables (recommended)
- Teach has three main data types: numbers, strings, and booleans
- Give variables descriptive names
- You can change variable values after creating them
- Use `toString()` to convert numbers to strings for printing
- Variables make your programs more flexible and easier to understand

## What's Next?

In Tutorial 3, you'll learn about functions - a powerful way to organize your code and make it reusable. Functions will allow you to create your own custom operations that work with the variables you've learned about here.

## Practice Time!

Try modifying the examples above and create your own programs using variables. Experiment with different data types and operations to get comfortable with these concepts before moving on to the next tutorial.