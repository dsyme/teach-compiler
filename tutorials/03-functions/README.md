# Functions Tutorial

This folder contains examples that teach you how to create and use functions in the Teach programming language.

## function-basics.teach

Introduction to functions, parameters, and return values.

**What you'll learn:**
- How to define functions
- How to call functions
- How to pass parameters to functions
- How to return values from functions
- How to use functions within other functions

**How to run:**
```bash
teach function-basics.teach
```

## calculator.teach

A practical example that creates a simple calculator using functions.

**What you'll learn:**
- How to organize code using functions
- How to create reusable code modules
- How to handle error conditions (division by zero)
- How to create helper functions for output formatting

**How to run:**
```bash
teach calculator.teach
```

## Key Concepts

### Function Definition
Functions are defined using the `function` keyword:
```teach
function functionName() {
    // code goes here
}
```

### Parameters
Functions can accept parameters (inputs):
```teach
function greet(name) {
    print("Hello, " + name + "!");
}
```

### Multiple Parameters
Functions can accept multiple parameters:
```teach
function add(a, b) {
    return a + b;
}
```

### Return Values
Functions can return values using the `return` keyword:
```teach
function multiply(x, y) {
    return x * y;
}
```

### Function Calls
Call functions by using their name followed by parentheses:
```teach
sayHello();           // no parameters
greet("Alice");       // one parameter
add(5, 3);           // two parameters
```

### Benefits of Functions
1. **Reusability**: Write once, use many times
2. **Organization**: Break complex problems into smaller parts
3. **Readability**: Make code easier to understand
4. **Testing**: Test individual parts separately
5. **Maintenance**: Fix bugs in one place