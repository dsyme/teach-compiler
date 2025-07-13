# Tutorial 6: Repetition with Loops

## Overview
Welcome to Tutorial 6! In this tutorial, you'll learn about loops - a fundamental programming concept that allows you to repeat code multiple times. Loops are essential for many programming tasks, from counting to processing data to creating patterns.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand the concept of loops and why they're useful
- Write while loops with proper syntax
- Use loop conditions and counter variables
- Avoid infinite loops and write safe loop code
- Apply loops to solve real-world programming problems
- Debug and troubleshoot loop-related issues

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Tutorial 4: Making Decisions with If/Else
- Tutorial 5: User Input and Interaction
- Understanding of variables, functions, and conditional statements

## What Are Loops?

Loops are programming constructs that allow you to repeat a block of code multiple times. Instead of writing the same code over and over, you can use a loop to automate the repetition.

### Real-World Analogies
Think of loops like:
- **Washing dishes**: You repeat the same process (wash, rinse, dry) for each dish
- **Counting**: You increment a number repeatedly until you reach a target
- **Reading a book**: You read one page at a time until you finish the book
- **Exercising**: You do 10 push-ups by repeating the same motion 10 times

### Why Are Loops Important?
Loops help you:
- **Eliminate repetitive code** and make programs more efficient
- **Process collections of data** item by item
- **Create patterns** and generate sequences
- **Implement algorithms** that require repeated operations
- **Handle user input** until certain conditions are met

## While Loops

A while loop is the most basic type of loop. It repeats a block of code as long as a condition remains true.

### Basic While Loop Syntax
```teach
while (condition) {
    // code to repeat
    // make sure to update the condition eventually!
}
```

### Your First While Loop
Here's a simple example that counts from 1 to 5:

```teach
let count = 1;
while (count <= 5) {
    print("Count is: " + toString(count));
    count = count + 1;
}
print("Loop finished!");
```

**How it works:**
1. `count` starts at 1
2. Check if `count <= 5` (true, so enter the loop)
3. Print the current count
4. Increment count by 1
5. Go back to step 2
6. When count becomes 6, the condition is false, so exit the loop

## Loop Components

Every while loop has three essential components:

### 1. Initialization
Set up your loop variable before the loop starts:
```teach
let count = 1;  // Initialize the counter
```

### 2. Condition
The condition that determines when to continue looping:
```teach
while (count <= 5) {  // Continue while count is 5 or less
```

### 3. Update
Change the loop variable inside the loop:
```teach
count = count + 1;  // Increment count each time
```

**Important:** Forgetting the update step creates an infinite loop!

## Common Loop Patterns

### 1. Counting Up
```teach
let i = 1;
while (i <= 10) {
    print("Number: " + toString(i));
    i = i + 1;
}
```

### 2. Counting Down
```teach
let i = 10;
while (i >= 1) {
    print("Countdown: " + toString(i));
    i = i - 1;
}
print("Blast off!");
```

### 3. Accumulating Values
```teach
let sum = 0;
let i = 1;
while (i <= 5) {
    sum = sum + i;
    i = i + 1;
}
print("Sum of 1 to 5 is: " + toString(sum));
```

### 4. User Input Loop
```teach
let userInput = "";
while (userInput != "quit") {
    userInput = input("Enter 'quit' to exit: ");
    if (userInput != "quit") {
        print("You entered: " + userInput);
    }
}
print("Goodbye!");
```

## Avoiding Infinite Loops

An infinite loop runs forever because the condition never becomes false. This can crash your program!

### Common Causes of Infinite Loops:

1. **Forgetting to update the loop variable:**
```teach
let i = 1;
while (i <= 5) {
    print("Number: " + toString(i));
    // Forgot: i = i + 1;  <-- This causes infinite loop!
}
```

2. **Updating in the wrong direction:**
```teach
let i = 1;
while (i <= 5) {
    print("Number: " + toString(i));
    i = i - 1;  // Going down when we should go up!
}
```

3. **Incorrect condition:**
```teach
let i = 1;
while (i != 5) {  // What if i goes from 4 to 6?
    print("Number: " + toString(i));
    i = i + 2;  // i becomes 1, 3, 5, 7, 9... never equals 5!
}
```

### How to Avoid Infinite Loops:
- Always update your loop variable inside the loop
- Make sure the update moves toward the exit condition
- Use conditions like `<=` or `>=` instead of `==` when possible
- Test your loops with small values first

## Loop Debugging Tips

### 1. Add Debug Prints
```teach
let i = 1;
while (i <= 5) {
    print("Debug: i = " + toString(i));  // Debug output
    print("Processing item " + toString(i));
    i = i + 1;
}
```

### 2. Use Descriptive Variable Names
```teach
// Good
let currentScore = 0;
while (currentScore < targetScore) {
    // ...
}

// Better than
let x = 0;
while (x < y) {
    // ...
}
```

### 3. Test with Small Numbers
Always test your loops with small values first:
```teach
// Test with 3 iterations before trying 100
let i = 1;
while (i <= 3) {
    print("Testing: " + toString(i));
    i = i + 1;
}
```

## Advanced Loop Techniques

### Loop with Multiple Conditions
```teach
let attempts = 0;
let maxAttempts = 3;
let userInput = "";

while (attempts < maxAttempts && userInput != "correct") {
    userInput = input("Enter the password (attempt " + toString(attempts + 1) + "): ");
    attempts = attempts + 1;
    
    if (userInput == "correct") {
        print("Access granted!");
    } else if (attempts < maxAttempts) {
        print("Incorrect. Try again.");
    }
}

if (attempts >= maxAttempts && userInput != "correct") {
    print("Too many attempts. Access denied.");
}
```

### Using Loops with Functions
```teach
function printPattern(rows) {
    let i = 1;
    while (i <= rows) {
        let stars = "";
        let j = 1;
        while (j <= i) {
            stars = stars + "*";
            j = j + 1;
        }
        print(stars);
        i = i + 1;
    }
}

function main() {
    printPattern(5);
}

main();
```

## Common Mistakes and How to Fix Them

### 1. Off-by-One Errors
```teach
// Wrong: prints 1, 2, 3, 4 (missing 5)
let i = 1;
while (i < 5) {
    print(toString(i));
    i = i + 1;
}

// Right: prints 1, 2, 3, 4, 5
let i = 1;
while (i <= 5) {
    print(toString(i));
    i = i + 1;
}
```

### 2. Uninitialized Variables
```teach
// Wrong: i is undefined
while (i <= 5) {
    print(toString(i));
    i = i + 1;
}

// Right: initialize i first
let i = 1;
while (i <= 5) {
    print(toString(i));
    i = i + 1;
}
```

### 3. Wrong Data Types
```teach
// Wrong: comparing number to string
let count = 1;
while (count <= "5") {  // "5" is a string, not a number
    print(toString(count));
    count = count + 1;
}

// Right: use numbers for numeric comparisons
let count = 1;
while (count <= 5) {
    print(toString(count));
    count = count + 1;
}
```

## Best Practices

1. **Always initialize your loop variables**
2. **Use clear, descriptive variable names**
3. **Comment your loops to explain what they do**
4. **Test loops with small values first**
5. **Make sure your loop will eventually end**
6. **Use consistent indentation for readability**
7. **Consider using functions to organize complex loops**

## Summary

In this tutorial, you learned:
- What loops are and why they're useful
- How to write while loops with proper syntax
- The three essential components of a loop (initialization, condition, update)
- Common loop patterns and techniques
- How to avoid infinite loops
- Debugging strategies for loop problems
- Best practices for writing clean, readable loops

Loops are a fundamental programming concept that you'll use in almost every program you write. Practice with the examples and exercises to build your confidence with loops!

## Next Steps
- Complete the practice exercises
- Try creating your own loop-based programs
- Move on to Tutorial 7: Problem Solving and Integration
- Practice combining loops with functions and conditionals

Remember: The key to mastering loops is practice. Start with simple examples and gradually work up to more complex scenarios. Don't be afraid to experiment and make mistakes – that's how you learn!