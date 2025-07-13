# Tutorial 3: Functions

## Overview
Welcome to Tutorial 3! In this tutorial, you'll learn about functions - one of the most important concepts in programming. Functions help you organize your code into reusable blocks that perform specific tasks.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand what functions are and why they're useful
- Define your own functions with parameters
- Use return statements to get values from functions
- Call functions with arguments
- Organize your code using functions for better readability and reusability

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Understanding of variables and basic operations

## What Are Functions?

Think of functions as mini-programs within your program. Just like a recipe tells you how to make a specific dish, a function tells the computer how to perform a specific task.

Functions help you:
- **Organize code** into logical, manageable pieces
- **Reuse code** instead of writing the same thing multiple times
- **Make programs easier to read** and understand
- **Fix bugs easier** by isolating problems to specific functions
- **Work as a team** by dividing work into functions

### Real-World Analogy
Imagine you're organizing a party:
- **Function 1**: `sendInvitations()` - handles sending invites to guests
- **Function 2**: `orderFood()` - handles ordering food for the party
- **Function 3**: `setupDecorations()` - handles decorating the venue

Each function has a specific job, and you can call them in any order you need.

## Basic Function Syntax

Here's the basic structure of a function in Teach:

```teach
function functionName() {
    // Code that the function will execute
    // when it's called
}
```

### Your First Function

Let's create a simple function that says hello:

```teach
function sayHello() {
    print("Hello from my function!");
}

function main() {
    sayHello();  // This calls the function
}

main();
```

When you run this program:
1. The `main()` function is called
2. Inside `main()`, we call `sayHello()`
3. The `sayHello()` function executes and prints the message
4. Control returns to `main()` and the program ends

## Functions with Parameters

Parameters allow you to pass information to functions, making them more flexible and useful.

### Single Parameter

```teach
function greetPerson(name) {
    print("Hello, " + name + "!");
}

function main() {
    greetPerson("Alice");
    greetPerson("Bob");
    greetPerson("Charlie");
}

main();
```

### Multiple Parameters

```teach
function addNumbers(a, b) {
    let result = a + b;
    print(toString(a) + " + " + toString(b) + " = " + toString(result));
}

function main() {
    addNumbers(5, 3);
    addNumbers(10, 25);
    addNumbers(7, 8);
}

main();
```

### Parameters vs Arguments
- **Parameters**: The names listed in the function definition (`name`, `a`, `b`)
- **Arguments**: The actual values passed when calling the function (`"Alice"`, `5`, `3`)

## Return Values

Functions can send information back to the code that called them using the `return` statement.

### Simple Return

```teach
function calculateSquare(number) {
    let result = number * number;
    return result;
}

function main() {
    let myNumber = 5;
    let squared = calculateSquare(myNumber);
    print(toString(myNumber) + " squared is " + toString(squared));
}

main();
```

### Using Return Values in Calculations

```teach
function add(a, b) {
    return a + b;
}

function multiply(a, b) {
    return a * b;
}

function main() {
    let x = 4;
    let y = 6;
    
    let sum = add(x, y);
    let product = multiply(x, y);
    let combined = add(sum, product);
    
    print("Sum: " + toString(sum));
    print("Product: " + toString(product));
    print("Combined: " + toString(combined));
}

main();
```

## Function Organization Patterns

### Helper Functions

Use small functions to break down complex tasks:

```teach
function calculateCircleArea(radius) {
    return 3.14159 * radius * radius;
}

function calculateCircleCircumference(radius) {
    return 2 * 3.14159 * radius;
}

function displayCircleInfo(radius) {
    let area = calculateCircleArea(radius);
    let circumference = calculateCircleCircumference(radius);
    
    print("Circle with radius " + toString(radius) + ":");
    print("  Area: " + toString(area));
    print("  Circumference: " + toString(circumference));
}

function main() {
    displayCircleInfo(5);
    displayCircleInfo(10);
}

main();
```

### Validation Functions

Create functions that check if data is valid:

```teach
function isPositive(number) {
    return number > 0;
}

function calculateSquareRoot(number) {
    if (isPositive(number)) {
        return sqrt(number);
    } else {
        print("Error: Cannot calculate square root of negative number");
        return 0;
    }
}

function main() {
    let result1 = calculateSquareRoot(16);
    let result2 = calculateSquareRoot(-4);
    
    print("Square root of 16: " + toString(result1));
    print("Square root of -4: " + toString(result2));
}

main();
```

## Function Best Practices

### 1. Use Descriptive Names
```teach
// Good
function calculateTotalPrice(price, tax) {
    return price + (price * tax);
}

// Poor
function calc(p, t) {
    return p + (p * t);
}
```

### 2. Keep Functions Small and Focused
Each function should do one thing well:

```teach
// Good - separate concerns
function convertToFahrenheit(celsius) {
    return (celsius * 9/5) + 32;
}

function displayTemperature(celsius) {
    let fahrenheit = convertToFahrenheit(celsius);
    print(toString(celsius) + "°C = " + toString(fahrenheit) + "°F");
}

// Poor - doing too many things
function processTemperature(celsius) {
    let fahrenheit = (celsius * 9/5) + 32;
    print(toString(celsius) + "°C = " + toString(fahrenheit) + "°F");
    print("Water freezes at 0°C");
    print("Water boils at 100°C");
}
```

### 3. Use Comments for Complex Functions
```teach
// Calculates the factorial of a number (n!)
// Factorial of 5 = 5 × 4 × 3 × 2 × 1 = 120
function calculateFactorial(n) {
    if (n <= 1) {
        return 1;
    }
    
    let result = 1;
    let i = 2;
    while (i <= n) {
        result = result * i;
        i = i + 1;
    }
    return result;
}
```

## Common Function Patterns

### 1. Calculator Functions
```teach
function add(a, b) { return a + b; }
function subtract(a, b) { return a - b; }
function multiply(a, b) { return a * b; }
function divide(a, b) { return a / b; }
```

### 2. Formatting Functions
```teach
function formatCurrency(amount) {
    return "$" + toString(amount);
}

function formatPercentage(decimal) {
    return toString(decimal * 100) + "%";
}
```

### 3. Validation Functions
```teach
function isEven(number) {
    return (number % 2) == 0;
}

function isInRange(value, min, max) {
    return value >= min && value <= max;
}
```

## Examples

For practical examples of the concepts covered in this tutorial, check out the `examples/` directory:

- **`01-basic-function-creation.teach`** - Simple function definition and calling
- **`02-functions-with-parameters.teach`** - Functions that accept parameters
- **`03-functions-with-return-values.teach`** - Functions that return values
- **`04-multiple-parameters.teach`** - Functions with multiple parameters
- **`05-helper-functions.teach`** - Using functions to organize code

Each example includes comments explaining the concepts and demonstrates best practices for writing functions in Teach.

## Exercises

### Exercise 1: Basic Function Creation
Create a function called `introduceSelf` that takes a name and age as parameters and prints a personalized introduction.

### Exercise 2: Mathematical Functions
Create functions for:
- `calculateRectangleArea(length, width)`
- `calculateTriangleArea(base, height)`
- `calculateCircleArea(radius)`

### Exercise 3: String Functions
Create functions for:
- `makeUppercase(text)` - returns text in uppercase
- `repeatText(text, times)` - returns text repeated a number of times
- `formatName(firstName, lastName)` - returns "LastName, FirstName"

### Exercise 4: Conversion Functions
Create functions for:
- `celsiusToFahrenheit(celsius)`
- `fahrenheitToCelsius(fahrenheit)`
- `metersToFeet(meters)`
- `feetToMeters(feet)`

### Exercise 5: Validation and Logic
Create functions for:
- `isAdult(age)` - returns true if age >= 18
- `canVote(age, country)` - returns true if person can vote (18+ in most countries)
- `calculateGrade(score)` - returns letter grade based on numeric score

## Common Mistakes to Avoid

### 1. Forgetting to Call Functions
```teach
// Wrong - function is defined but never called
function sayHello() {
    print("Hello!");
}

// Correct - function is defined and called
function sayHello() {
    print("Hello!");
}
sayHello();
```

### 2. Confusing Parameters and Arguments
```teach
// Parameter names are placeholders
function greet(personName) {  // personName is a parameter
    print("Hello, " + personName);
}

// Arguments are the actual values
greet("Alice");  // "Alice" is an argument
```

### 3. Not Using Return Values
```teach
// Wrong - ignoring the return value
function double(x) {
    return x * 2;
}
double(5);  // Result is lost

// Correct - using the return value
function double(x) {
    return x * 2;
}
let result = double(5);
print("Result: " + toString(result));
```

### 4. Returning from the Wrong Place
```teach
// Wrong - return statement unreachable
function badFunction() {
    print("This prints");
    return 42;
    print("This never prints");  // Code after return is unreachable
}

// Correct - return at the end
function goodFunction() {
    print("This prints");
    print("This also prints");
    return 42;
}
```

## What You've Learned

Congratulations! You now understand:

✅ **What functions are** and why they're important  
✅ **How to define functions** with and without parameters  
✅ **How to use return statements** to get values from functions  
✅ **How to call functions** with arguments  
✅ **How to organize code** using functions  
✅ **Best practices** for writing good functions  
✅ **Common patterns** for useful functions  

## Next Steps

You're now ready to move on to Tutorial 4: Making Decisions with If/Else, where you'll learn how to:
- Make your programs respond to different conditions
- Use if/else statements for decision making
- Combine functions with conditional logic
- Create more intelligent and interactive programs

## Key Terms

- **Function**: A named block of code that performs a specific task
- **Parameter**: A variable in a function definition that receives values
- **Argument**: The actual value passed to a function when calling it
- **Return Value**: The result that a function sends back to the code that called it
- **Function Call**: The act of executing a function by using its name
- **Scope**: The area of code where a variable or function can be accessed
- **Code Reusability**: The ability to use the same code in multiple places

Remember: Functions are the building blocks of well-organized programs. Start with simple functions and gradually build more complex ones as you become more comfortable with the concepts.

Happy coding! 🚀