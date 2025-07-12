# Basics Tutorial

This folder contains the most basic examples to get you started with the Teach programming language.

## hello-world.teach

The traditional "Hello, World!" program. This is usually the first program you write when learning any programming language.

**What you'll learn:**
- Basic program structure
- How to define a function
- How to call a function
- How to print text to the console
- How to use comments

**How to run:**
```bash
teach hello-world.teach
```

**Expected output:**
```
Hello, World!
```

## Key Concepts

### Functions
Functions are blocks of code that perform specific tasks. In Teach, you define a function using the `function` keyword:

```teach
function functionName() {
    // code goes here
}
```

### Comments
Comments are used to explain code and are ignored by the interpreter:
- Single-line comments start with `//`
- Comments help make your code more readable

### Print Statement
The `print()` function displays text to the console. Text must be enclosed in quotes:

```teach
print("Your message here");
```

### Program Entry Point
The `main()` function is where your program starts executing. After defining it, you need to call it to run your program.