# Tutorial 3: Functions

## Overview
Welcome to Tutorial 3! Functions are one of the most important concepts in programming. They allow you to organize your code into reusable pieces, making your programs more organized, easier to understand, and less repetitive.

Think of functions as recipes in a cookbook. Each recipe (function) has a name, ingredients (parameters), and produces a result. You can use the same recipe multiple times with different ingredients to create different dishes.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand what functions are and why they're useful
- Create functions with parameters and return values
- Call functions with arguments
- Use functions to organize and reuse code
- Understand the difference between parameters and arguments
- Write functions that solve specific problems

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Understanding of variables, data types, and basic operations

## What Are Functions?

Functions are named blocks of code that perform specific tasks. They help you:
- **Organize code**: Group related instructions together
- **Reuse code**: Write once, use many times
- **Reduce repetition**: Avoid copying the same code multiple times
- **Make debugging easier**: Fix problems in one place
- **Improve readability**: Give meaningful names to complex operations

### Real-World Analogy
Think of functions like tools in a toolbox:
- A hammer (function) performs a specific task (driving nails)
- You can use the same hammer multiple times
- You don't need to know how the hammer was made to use it
- Each tool has a specific purpose and produces a result

## Function Syntax

Here's the basic structure of a function in Teach:

```teach
function functionName(parameter1, parameter2) {
    // Code that does something
    return result;
}
```

Let's break this down:
- `function` - The keyword that tells Teach you're creating a function
- `functionName` - The name you give to your function
- `(parameter1, parameter2)` - Input values the function expects (parameters)
- `{` and `}` - Curly braces that contain the function's code
- `return result;` - Optional statement that sends a value back to the caller

## Your First Function

Let's start with a simple function that greets someone:

```teach
function greet(name) {
    return "Hello, " + name + "!";
}

function main() {
    let message = greet("Alice");
    print(message);
}

main();
```

This function:
1. Takes a parameter called `name`
2. Creates a greeting message
3. Returns the message to whoever called the function

## Parameters and Arguments

It's important to understand the difference between parameters and arguments:

- **Parameters**: The variables listed in the function definition
- **Arguments**: The actual values passed to the function when calling it

```teach
function add(a, b) {    // a and b are parameters
    return a + b;
}

function main() {
    let result = add(5, 3);  // 5 and 3 are arguments
    print(toString(result));
}

main();
```

## Functions with Return Values

Functions can return values using the `return` statement:

```teach
function multiply(x, y) {
    let result = x * y;
    return result;
}

function main() {
    let product = multiply(4, 7);
    print("4 × 7 = " + toString(product));
}

main();
```

## Functions without Return Values

Not all functions need to return values. Some functions just perform actions:

```teach
function displayWelcome() {
    print("Welcome to the Teach Programming Language!");
    print("Let's learn about functions together.");
}

function main() {
    displayWelcome();
    print("Ready to start coding!");
}

main();
```

## Why Use Functions?

### 1. Code Reusability
Instead of writing the same code multiple times:

```teach
// Without functions (repetitive)
function main() {
    print("Circle 1 area: " + toString(3.14159 * 5 * 5));
    print("Circle 2 area: " + toString(3.14159 * 3 * 3));
    print("Circle 3 area: " + toString(3.14159 * 7 * 7));
}

main();
```

Use a function:

```teach
// With functions (reusable)
function calculateCircleArea(radius) {
    let pi = 3.14159;
    return pi * radius * radius;
}

function main() {
    print("Circle 1 area: " + toString(calculateCircleArea(5)));
    print("Circle 2 area: " + toString(calculateCircleArea(3)));
    print("Circle 3 area: " + toString(calculateCircleArea(7)));
}

main();
```

### 2. Better Organization
Functions help organize code into logical sections:

```teach
function calculateTax(price) {
    return price * 0.08;
}

function calculateTotal(price) {
    let tax = calculateTax(price);
    return price + tax;
}

function displayReceipt(item, price) {
    let tax = calculateTax(price);
    let total = calculateTotal(price);
    
    print("Item: " + item);
    print("Price: $" + toString(price));
    print("Tax: $" + toString(tax));
    print("Total: $" + toString(total));
}

function main() {
    displayReceipt("Book", 15.99);
}

main();
```

## Multiple Parameters

Functions can take multiple parameters:

```teach
function calculateRectangleArea(width, height) {
    return width * height;
}

function greetPerson(firstName, lastName, age) {
    return "Hello, " + firstName + " " + lastName + "! You are " + toString(age) + " years old.";
}

function main() {
    let area = calculateRectangleArea(10, 5);
    print("Rectangle area: " + toString(area));
    
    let greeting = greetPerson("John", "Smith", 25);
    print(greeting);
}

main();
```

## Function Examples

### Example 1: Temperature Converter
```teach
function celsiusToFahrenheit(celsius) {
    return (celsius * 9.0 / 5.0) + 32.0;
}

function fahrenheitToCelsius(fahrenheit) {
    return (fahrenheit - 32.0) * 5.0 / 9.0;
}

function main() {
    let tempC = 25.0;
    let tempF = celsiusToFahrenheit(tempC);
    print(toString(tempC) + "°C = " + toString(tempF) + "°F");
    
    let backToC = fahrenheitToCelsius(tempF);
    print(toString(tempF) + "°F = " + toString(backToC) + "°C");
}

main();
```

### Example 2: Simple Math Operations
```teach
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
    return a / b;
}

function main() {
    let x = 10;
    let y = 3;
    
    print("x = " + toString(x));
    print("y = " + toString(y));
    print("x + y = " + toString(add(x, y)));
    print("x - y = " + toString(subtract(x, y)));
    print("x * y = " + toString(multiply(x, y)));
    print("x / y = " + toString(divide(x, y)));
}

main();
```

### Example 3: String Manipulation
```teach
function makeUpperCase(text) {
    // Note: This is a simple example
    // Real implementation would convert to uppercase
    return "[" + text + " IN UPPERCASE]";
}

function repeatText(text, times) {
    let result = "";
    let counter = 0;
    
    while (counter < times) {
        result = result + text;
        counter = counter + 1;
    }
    
    return result;
}

function main() {
    let name = "Alice";
    let upperName = makeUpperCase(name);
    print("Original: " + name);
    print("Upper: " + upperName);
    
    let repeated = repeatText("Hello! ", 3);
    print("Repeated: " + repeated);
}

main();
```

## Best Practices for Functions

### 1. Use Descriptive Names
```teach
// Poor function names
function calc(x, y) {
    return x * y;
}

// Good function names
function calculateArea(width, height) {
    return width * height;
}
```

### 2. Keep Functions Small and Focused
Each function should do one thing well:

```teach
// Good: Each function has one clear purpose
function calculateTax(price) {
    return price * 0.08;
}

function calculateTotal(price) {
    let tax = calculateTax(price);
    return price + tax;
}

function displayPrice(price) {
    print("Total: $" + toString(calculateTotal(price)));
}
```

### 3. Use Parameters Instead of Global Variables
```teach
// Less ideal: Using global variables
let globalRadius = 5;

function calculateArea() {
    return 3.14159 * globalRadius * globalRadius;
}

// Better: Using parameters
function calculateCircleArea(radius) {
    return 3.14159 * radius * radius;
}
```

## Common Mistakes to Avoid

### 1. Forgetting to Return Values
```teach
// Wrong: Function doesn't return anything
function add(a, b) {
    let sum = a + b;
    // Missing return statement
}

// Correct: Function returns the result
function add(a, b) {
    let sum = a + b;
    return sum;
}
```

### 2. Not Calling Functions
```teach
// Wrong: Function is defined but never called
function sayHello() {
    print("Hello!");
}

// Correct: Function is defined and called
function sayHello() {
    print("Hello!");
}

function main() {
    sayHello();  // Function is called here
}

main();
```

### 3. Mixing Up Parameters and Arguments
```teach
function greet(name, age) {  // name and age are parameters
    return "Hello, " + name + "! You are " + toString(age);
}

function main() {
    // Wrong: Arguments in wrong order
    let message = greet(25, "Alice");
    
    // Correct: Arguments match parameter order
    let message = greet("Alice", 25);
    print(message);
}

main();
```

## What You've Learned

Congratulations! You now understand:

✅ **What functions are** and why they're useful  
✅ **How to define functions** with parameters  
✅ **How to call functions** with arguments  
✅ **The difference** between parameters and arguments  
✅ **How to return values** from functions  
✅ **How to organize code** using functions  
✅ **Best practices** for writing functions  

## Practice Exercises

Try these exercises to reinforce your understanding:

1. **Personal Greeting**: Write a function that takes a name and age, and returns a personalized greeting
2. **Calculator Functions**: Create functions for basic math operations (add, subtract, multiply, divide)
3. **Area Calculators**: Write functions to calculate areas of different shapes (rectangle, circle, triangle)
4. **Text Processors**: Create functions that work with strings (count characters, reverse text, etc.)

## Next Steps

In Tutorial 4, you'll learn about making decisions in your programs using if/else statements. You'll see how to combine functions with conditional logic to create more intelligent programs that can respond to different situations.

## Key Terms

- **Function**: A named block of code that performs a specific task
- **Parameter**: A variable in a function definition that receives a value
- **Argument**: The actual value passed to a function when calling it
- **Return Value**: The result that a function sends back to the caller
- **Function Call**: Using a function by writing its name followed by parentheses
- **Code Reusability**: The ability to use the same code multiple times
- **Scope**: The area of a program where a variable can be accessed

Remember: Functions are building blocks that help you create more complex and organized programs. Practice writing functions for different tasks, and you'll soon see how they make programming more enjoyable and efficient!

Happy coding! 🚀