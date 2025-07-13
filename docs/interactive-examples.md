---
layout: default
title: "Interactive Examples"
description: "Hands-on interactive examples for learning the Teach programming language"
---

# Interactive Examples

Learn Teach programming through hands-on examples you can run and modify directly in your browser.

## Basic Examples

### Hello World
Your first program in Teach:

<div class="teach-interactive-example" data-description="The classic 'Hello, World!' program demonstrates basic output." data-expected-output="Hello, World!">
print("Hello, World!")
</div>

### Variables and Math
Learn about variables and mathematical operations:

<div class="teach-interactive-example" data-description="Variables store values that can be used in calculations." data-expected-output="The answer is 42">
let x = 20
let y = 22
let result = x + y
print("The answer is " + toString(result))
</div>

### User Input
Create interactive programs that respond to user input:

<div class="teach-interactive-example" data-description="Programs can interact with users through input and output." data-expected-output="Hello, Alice! (if 'Alice' is entered)">
let name = input("What's your name? ")
print("Hello, " + name + "!")
</div>

## Functions

### Basic Functions
Learn to create and use functions:

<div class="teach-interactive-example" data-description="Functions allow you to organize code into reusable blocks." data-expected-output="25">
function square(x) {
    return x * x
}

let result = square(5)
print(result)
</div>

### Functions with Multiple Parameters
Functions can take multiple inputs:

<div class="teach-interactive-example" data-description="Functions can accept multiple parameters for more complex operations." data-expected-output="The area of a 5x3 rectangle is 15">
function calculateArea(width, height) {
    return width * height
}

let area = calculateArea(5, 3)
print("The area of a 5x3 rectangle is " + toString(area))
</div>

## Control Flow

### Conditional Statements
Make decisions in your programs:

<div class="teach-interactive-example" data-description="If statements allow programs to make decisions based on conditions." data-expected-output="18 is an adult">
let age = 18

if (age >= 18) {
    print(toString(age) + " is an adult")
} else {
    print(toString(age) + " is a minor")
}
</div>

### Loops
Repeat actions with for loops:

<div class="teach-interactive-example" data-description="For loops repeat actions a specific number of times." data-expected-output="1\n2\n3\n4\n5">
for (i = 1; 6) {
    print(i)
}
</div>

### While Loops
Repeat actions while a condition is true:

<div class="teach-interactive-example" data-description="While loops continue until a condition becomes false." data-expected-output="5\n4\n3\n2\n1\nBlastoff!">
let countdown = 5

while (countdown > 0) {
    print(countdown)
    countdown = countdown - 1
}
print("Blastoff!")
</div>

## Arrays

### Working with Arrays
Store and manipulate collections of data:

<div class="teach-interactive-example" data-description="Arrays store multiple values in a single variable." data-expected-output="apple\nbanana\ncherry">
let fruits = ["apple", "banana", "cherry"]

for (i = 0; length(fruits)) {
    print(fruits[i])
}
</div>

### Array Operations
Perform operations on arrays:

<div class="teach-interactive-example" data-description="Arrays can be processed to calculate results from their data." data-expected-output="Sum: 15\nAverage: 3">
let numbers = [1, 2, 3, 4, 5]
let sum = 0

for (i = 0; length(numbers)) {
    sum = sum + numbers[i]
}

let average = sum / length(numbers)
print("Sum: " + toString(sum))
print("Average: " + toString(average))
</div>

## Math Functions

### Built-in Math Functions
Use built-in mathematical functions:

<div class="teach-interactive-example" data-description="Teach provides built-in math functions for common operations." data-expected-output="abs(-5) = 5\nmin(10, 3) = 3\nmax(10, 3) = 10\nsqrt(16) = 4\npow(2, 3) = 8">
print("abs(-5) = " + toString(abs(-5)))
print("min(10, 3) = " + toString(min(10, 3)))
print("max(10, 3) = " + toString(max(10, 3)))
print("sqrt(16) = " + toString(sqrt(16)))
print("pow(2, 3) = " + toString(pow(2, 3)))
</div>

## String Functions

### String Manipulation
Work with text data:

<div class="teach-interactive-example" data-description="String functions help you manipulate text data." data-expected-output="Length of 'Hello': 5\nSubstring: 'ell'\nConcatenated: 'Hello World'">
let text = "Hello"
print("Length of '" + text + "': " + toString(length(text)))
print("Substring: '" + substring(text, 1, 3) + "'")
print("Concatenated: '" + concat(text, " World") + "'")
</div>

## Problem-Solving Examples

### Number Guessing Game
A simple game that demonstrates multiple concepts:

<div class="teach-interactive-example" data-description="This example combines variables, functions, loops, and conditionals." data-expected-output="Varies based on random number">
function generateRandomNumber() {
    return 1 + (toNumber(toString(pow(2, 3))) % 10)
}

let target = generateRandomNumber()
let guess = 5
let attempts = 0

while (guess != target) {
    attempts = attempts + 1
    if (guess < target) {
        print("Too low! Try " + toString(guess + 1))
        guess = guess + 1
    } else {
        print("Too high! Try " + toString(guess - 1))
        guess = guess - 1
    }
}

print("Correct! The number was " + toString(target))
print("It took " + toString(attempts) + " attempts")
</div>

### Fibonacci Sequence
Generate the famous Fibonacci sequence:

<div class="teach-interactive-example" data-description="The Fibonacci sequence demonstrates recursion and mathematical patterns." data-expected-output="0\n1\n1\n2\n3\n5\n8\n13">
function fibonacci(n) {
    if (n <= 1) {
        return n
    } else {
        return fibonacci(n - 1) + fibonacci(n - 2)
    }
}

for (i = 0; 8) {
    print(fibonacci(i))
}
</div>

### Simple Calculator
A basic calculator that performs arithmetic:

<div class="teach-interactive-example" data-description="This calculator demonstrates function organization and user interaction." data-expected-output="10 + 5 = 15\n10 - 5 = 5\n10 * 5 = 50\n10 / 5 = 2">
function calculate(a, b, operation) {
    if (operation == "+") {
        return a + b
    } else if (operation == "-") {
        return a - b
    } else if (operation == "*") {
        return a * b
    } else if (operation == "/") {
        return a / b
    } else {
        return 0
    }
}

let x = 10
let y = 5

print(toString(x) + " + " + toString(y) + " = " + toString(calculate(x, y, "+")))
print(toString(x) + " - " + toString(y) + " = " + toString(calculate(x, y, "-")))
print(toString(x) + " * " + toString(y) + " = " + toString(calculate(x, y, "*")))
print(toString(x) + " / " + toString(y) + " = " + toString(calculate(x, y, "/")))
</div>

## Tips for Learning

1. **Experiment**: Modify the examples to see how changes affect the output
2. **Combine Concepts**: Try mixing different programming concepts together
3. **Debug**: If something doesn't work, read the error message carefully
4. **Practice**: The more you code, the more comfortable you'll become

## Next Steps

Ready to learn more? Check out:

- [Complete Tutorial Series]({{ '/tutorials/' | relative_url }})
- [Try the Online REPL]({{ '/repl/' | relative_url }})
- [Language Reference]({{ '/reference/' | relative_url }})
- [Installation Guide]({{ '/installation/' | relative_url }})

---

*All examples run entirely in your browser. Feel free to experiment and modify them!*