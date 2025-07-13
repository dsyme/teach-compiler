# Tutorial 6: Repetition with Loops

## Overview
Welcome to Tutorial 6! In this tutorial, you'll learn one of the most powerful programming concepts: loops. Loops allow you to repeat actions, process collections of data, and create programs that work with varying amounts of information.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand what loops are and why they're essential for programming
- Use while loops to repeat actions based on conditions
- Write loop conditions that control when loops start and stop
- Use counter variables to track loop iterations
- Avoid infinite loops and write safe, reliable loops
- Apply loops to solve real-world problems
- Combine loops with previous concepts (variables, functions, conditionals)

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Tutorial 4: Making Decisions with If/Else
- Tutorial 5: User Input and Interaction
- Understanding of variables, functions, conditionals, and user input

## What are Loops?

Loops are programming constructs that allow you to repeat a block of code multiple times. Instead of writing the same code over and over, you can use a loop to execute it repeatedly until a certain condition is met.

### Real-World Analogy
Think about everyday activities that involve repetition:
- **Washing dishes**: Keep washing **while** there are dirty dishes
- **Counting sheep**: Count **while** you're not asleep
- **Reading a book**: Read pages **while** there are more pages to read
- **Exercise routine**: Do push-ups **while** you haven't reached your target

In programming, we use **while loops** to repeat actions based on conditions.

### Why Loops Matter
- **Efficiency**: Write code once, execute it many times
- **Flexibility**: Handle varying amounts of data
- **Automation**: Automate repetitive tasks
- **Problem Solving**: Process lists, count items, search through data
- **User Experience**: Create interactive programs that keep running

## Introduction to While Loops

A **while loop** repeats a block of code as long as a condition remains true.

### Basic While Loop Structure
```teach
while (condition) {
    // Code to repeat
    // This code runs while the condition is true
}
```

### Your First While Loop
```teach
function main() {
    let count = 1;
    
    while (count <= 3) {
        print("Count: " + toString(count));
        count = count + 1;
    }
    
    print("Loop finished!");
}

main();
```

**Output:**
```
Count: 1
Count: 2
Count: 3
Loop finished!
```

**How it works:**
1. We start with `count = 1`
2. Check: Is `count <= 3`? Yes (1 <= 3)
3. Execute the loop body: print the count, then increment it
4. Check: Is `count <= 3`? Yes (2 <= 3)
5. Execute the loop body: print the count, then increment it
6. Check: Is `count <= 3`? Yes (3 <= 3)
7. Execute the loop body: print the count, then increment it
8. Check: Is `count <= 3`? No (4 <= 3 is false)
9. Exit the loop and continue with the rest of the program

## Loop Components

Every loop has three essential components:

### 1. Initialization
Set up variables before the loop starts.
```teach
let count = 1;  // Initialize the counter
```

### 2. Condition
The boolean expression that determines whether the loop continues.
```teach
while (count <= 3) {  // Condition: count <= 3
    // Loop body
}
```

### 3. Update
Change the variables to eventually make the condition false.
```teach
while (count <= 3) {
    print("Count: " + toString(count));
    count = count + 1;  // Update: increment count
}
```

## Basic Loop Examples

### Example 1: Counting Up
```teach
function main() {
    print("=== Counting from 1 to 5 ===");
    
    let i = 1;
    while (i <= 5) {
        print("Number: " + toString(i));
        i = i + 1;
    }
    
    print("Done counting!");
}

main();
```

### Example 2: Counting Down
```teach
function main() {
    print("=== Countdown from 5 to 1 ===");
    
    let countdown = 5;
    while (countdown >= 1) {
        print("T-minus " + toString(countdown));
        countdown = countdown - 1;
    }
    
    print("Blast off! 🚀");
}

main();
```

### Example 3: Counting by Different Amounts
```teach
function main() {
    print("=== Counting by 2s ===");
    
    let even = 2;
    while (even <= 10) {
        print("Even number: " + toString(even));
        even = even + 2;
    }
    
    print("");
    print("=== Counting by 5s ===");
    
    let fives = 5;
    while (fives <= 25) {
        print("Multiple of 5: " + toString(fives));
        fives = fives + 5;
    }
}

main();
```

## Using Loops with User Input

Loops become very powerful when combined with user input, allowing you to create interactive programs that keep running until the user decides to stop.

### Example 1: Simple Menu System
```teach
function main() {
    let choice = "";
    
    while (choice != "quit") {
        print("");
        print("=== Simple Calculator ===");
        print("Options: add, subtract, multiply, divide, quit");
        choice = input("Enter your choice: ");
        
        if (choice == "add") {
            let a = toNumber(input("Enter first number: "));
            let b = toNumber(input("Enter second number: "));
            print("Result: " + toString(a + b));
        } else if (choice == "subtract") {
            let a = toNumber(input("Enter first number: "));
            let b = toNumber(input("Enter second number: "));
            print("Result: " + toString(a - b));
        } else if (choice == "multiply") {
            let a = toNumber(input("Enter first number: "));
            let b = toNumber(input("Enter second number: "));
            print("Result: " + toString(a * b));
        } else if (choice == "divide") {
            let a = toNumber(input("Enter first number: "));
            let b = toNumber(input("Enter second number: "));
            if (b != 0) {
                print("Result: " + toString(a / b));
            } else {
                print("Error: Cannot divide by zero!");
            }
        } else if (choice == "quit") {
            print("Goodbye!");
        } else {
            print("Invalid choice! Please try again.");
        }
    }
}

main();
```

### Example 2: Number Guessing Game
```teach
function main() {
    let secretNumber = 42;
    let guess = 0;
    let attempts = 0;
    
    print("=== Number Guessing Game ===");
    print("I'm thinking of a number between 1 and 100.");
    print("Can you guess it?");
    
    while (guess != secretNumber) {
        guess = toNumber(input("Enter your guess: "));
        attempts = attempts + 1;
        
        if (guess < secretNumber) {
            print("Too low! Try again.");
        } else if (guess > secretNumber) {
            print("Too high! Try again.");
        } else {
            print("Congratulations! You guessed it!");
            print("It took you " + toString(attempts) + " attempts.");
        }
    }
}

main();
```

### Example 3: Password Validation
```teach
function main() {
    let correctPassword = "teach123";
    let enteredPassword = "";
    let attempts = 0;
    let maxAttempts = 3;
    
    print("=== Secure Login ===");
    
    while (enteredPassword != correctPassword && attempts < maxAttempts) {
        enteredPassword = input("Enter password: ");
        attempts = attempts + 1;
        
        if (enteredPassword == correctPassword) {
            print("Access granted! Welcome!");
        } else {
            let remaining = maxAttempts - attempts;
            if (remaining > 0) {
                print("Incorrect password. You have " + toString(remaining) + " attempts left.");
            } else {
                print("Access denied. Too many failed attempts.");
            }
        }
    }
}

main();
```

## Loop Patterns and Techniques

### 1. Accumulator Pattern
Use loops to build up a result over time.

```teach
function main() {
    print("=== Sum Calculator ===");
    let sum = 0;
    let number = 1;
    
    while (number <= 10) {
        sum = sum + number;
        print("Adding " + toString(number) + ", running total: " + toString(sum));
        number = number + 1;
    }
    
    print("Final sum of 1 to 10: " + toString(sum));
}

main();
```

### 2. Counter Pattern
Keep track of how many times something happens.

```teach
function main() {
    print("=== Vowel Counter ===");
    let text = "Hello World";
    let position = 0;
    let vowelCount = 0;
    let length = 11; // Length of "Hello World"
    
    while (position < length) {
        let char = text; // In a real implementation, you'd get character at position
        print("Checking character at position " + toString(position));
        
        // For demonstration, let's count specific positions as vowels
        if (position == 1 || position == 4 || position == 7) { // e, o, o
            vowelCount = vowelCount + 1;
            print("Found vowel! Count: " + toString(vowelCount));
        }
        
        position = position + 1;
    }
    
    print("Total vowels found: " + toString(vowelCount));
}

main();
```

### 3. Search Pattern
Use loops to find something specific.

```teach
function main() {
    print("=== Number Search ===");
    let numbers = 5; // Simulating a list of 5 numbers
    let position = 1;
    let target = 3;
    let found = false;
    
    while (position <= numbers && !found) {
        // In a real implementation, you'd check the actual number at this position
        // For demonstration, let's say position 3 contains our target
        if (position == target) {
            print("Found target at position " + toString(position) + "!");
            found = true;
        } else {
            print("Position " + toString(position) + " is not the target.");
        }
        
        position = position + 1;
    }
    
    if (!found) {
        print("Target not found in the list.");
    }
}

main();
```

## Common Loop Mistakes and How to Avoid Them

### 1. Infinite Loops
The most common mistake is creating a loop that never stops.

```teach
// WRONG - This loop will run forever!
let count = 1;
while (count <= 10) {
    print("Count: " + toString(count));
    // Missing: count = count + 1;
}

// CORRECT - Always update the loop variable
let count = 1;
while (count <= 10) {
    print("Count: " + toString(count));
    count = count + 1;
}
```

### 2. Off-by-One Errors
Be careful with your loop conditions.

```teach
// Be careful with <= vs <
let i = 1;
while (i <= 5) {  // This runs 5 times: 1, 2, 3, 4, 5
    print("i = " + toString(i));
    i = i + 1;
}

let j = 1;
while (j < 5) {   // This runs 4 times: 1, 2, 3, 4
    print("j = " + toString(j));
    j = j + 1;
}
```

### 3. Forgetting to Initialize
Always initialize your loop variables.

```teach
// WRONG - count is not initialized
while (count <= 10) {
    print("Count: " + toString(count));
    count = count + 1;
}

// CORRECT - Initialize before the loop
let count = 1;
while (count <= 10) {
    print("Count: " + toString(count));
    count = count + 1;
}
```

## Practical Loop Applications

### Example 1: Multiplication Table
```teach
function main() {
    let number = toNumber(input("Enter a number for multiplication table: "));
    let multiplier = 1;
    
    print("=== Multiplication Table for " + toString(number) + " ===");
    
    while (multiplier <= 10) {
        let result = number * multiplier;
        print(toString(number) + " × " + toString(multiplier) + " = " + toString(result));
        multiplier = multiplier + 1;
    }
}

main();
```

### Example 2: Factorial Calculator
```teach
function main() {
    let n = toNumber(input("Enter a number to calculate factorial: "));
    let factorial = 1;
    let current = 1;
    
    if (n < 0) {
        print("Factorial is not defined for negative numbers.");
        return;
    }
    
    print("Calculating " + toString(n) + "! step by step:");
    
    while (current <= n) {
        factorial = factorial * current;
        print(toString(current) + "! = " + toString(factorial));
        current = current + 1;
    }
    
    print("Final result: " + toString(n) + "! = " + toString(factorial));
}

main();
```

### Example 3: Simple Banking System
```teach
function main() {
    let balance = 100.0;
    let choice = "";
    
    print("=== Simple Banking System ===");
    print("Starting balance: $" + toString(balance));
    
    while (choice != "quit") {
        print("");
        print("Current balance: $" + toString(balance));
        print("Options: deposit, withdraw, balance, quit");
        choice = input("Enter your choice: ");
        
        if (choice == "deposit") {
            let amount = toNumber(input("Enter deposit amount: $"));
            if (amount > 0) {
                balance = balance + amount;
                print("Deposited $" + toString(amount));
            } else {
                print("Invalid deposit amount!");
            }
        } else if (choice == "withdraw") {
            let amount = toNumber(input("Enter withdrawal amount: $"));
            if (amount > 0 && amount <= balance) {
                balance = balance - amount;
                print("Withdrew $" + toString(amount));
            } else if (amount > balance) {
                print("Insufficient funds!");
            } else {
                print("Invalid withdrawal amount!");
            }
        } else if (choice == "balance") {
            print("Current balance: $" + toString(balance));
        } else if (choice == "quit") {
            print("Thank you for using our banking system!");
        } else {
            print("Invalid choice! Please try again.");
        }
    }
}

main();
```

## Loop Best Practices

### 1. Use Descriptive Variable Names
```teach
// Good - descriptive names
let studentCount = 1;
while (studentCount <= 30) {
    print("Processing student " + toString(studentCount));
    studentCount = studentCount + 1;
}

// Avoid - unclear names
let i = 1;
while (i <= 30) {
    print("Processing student " + toString(i));
    i = i + 1;
}
```

### 2. Keep Loop Bodies Simple
```teach
// Good - simple loop body
let number = 1;
while (number <= 10) {
    processNumber(number);
    number = number + 1;
}

function processNumber(n) {
    // Complex logic goes in a separate function
    let square = n * n;
    let cube = n * n * n;
    print("Number: " + toString(n) + ", Square: " + toString(square) + ", Cube: " + toString(cube));
}
```

### 3. Add Comments for Complex Loops
```teach
function main() {
    let sum = 0;
    let number = 1;
    
    // Calculate sum of first 10 positive integers
    while (number <= 10) {
        sum = sum + number;    // Add current number to sum
        number = number + 1;   // Move to next number
    }
    
    print("Sum: " + toString(sum));
}

main();
```

### 4. Use Break Conditions Wisely
```teach
function main() {
    let input = "";
    let validInput = false;
    
    while (!validInput) {
        input = input("Enter a number between 1 and 100: ");
        let number = toNumber(input);
        
        if (number >= 1 && number <= 100) {
            print("Valid input: " + toString(number));
            validInput = true;  // Exit the loop
        } else {
            print("Invalid input! Please try again.");
        }
    }
}

main();
```

## Advanced Loop Techniques

### 1. Nested Loops
You can put loops inside other loops for more complex patterns.

```teach
function main() {
    print("=== Multiplication Table Grid ===");
    
    let row = 1;
    while (row <= 5) {
        let col = 1;
        let rowResult = "";
        
        while (col <= 5) {
            let product = row * col;
            rowResult = rowResult + toString(product) + "\t";
            col = col + 1;
        }
        
        print("Row " + toString(row) + ": " + rowResult);
        row = row + 1;
    }
}

main();
```

### 2. Early Exit with Flags
Use boolean flags to exit loops early when conditions are met.

```teach
function main() {
    let attempts = 0;
    let maxAttempts = 5;
    let success = false;
    
    while (attempts < maxAttempts && !success) {
        let answer = input("What is 5 + 3? ");
        attempts = attempts + 1;
        
        if (answer == "8") {
            print("Correct! Well done!");
            success = true;
        } else {
            let remaining = maxAttempts - attempts;
            if (remaining > 0) {
                print("Wrong answer. " + toString(remaining) + " attempts left.");
            } else {
                print("No more attempts! The answer was 8.");
            }
        }
    }
}

main();
```

### 3. Loop with Multiple Exit Conditions
```teach
function main() {
    let balance = 100;
    let transactions = 0;
    let maxTransactions = 10;
    let choice = "";
    
    // Continue while: user hasn't quit AND balance > 0 AND transactions < max
    while (choice != "quit" && balance > 0 && transactions < maxTransactions) {
        print("Balance: $" + toString(balance) + ", Transactions: " + toString(transactions));
        print("Options: spend, quit");
        choice = input("Enter choice: ");
        
        if (choice == "spend") {
            let amount = toNumber(input("Enter amount to spend: $"));
            if (amount <= balance) {
                balance = balance - amount;
                transactions = transactions + 1;
                print("Spent $" + toString(amount));
            } else {
                print("Insufficient funds!");
            }
        } else if (choice != "quit") {
            print("Invalid choice!");
        }
    }
    
    // Explain why the loop ended
    if (choice == "quit") {
        print("You chose to quit.");
    } else if (balance <= 0) {
        print("You're out of money!");
    } else if (transactions >= maxTransactions) {
        print("You've reached the maximum number of transactions.");
    }
}

main();
```

## What You've Learned

Congratulations! You now understand:

✅ **What loops are** and why they're essential for programming  
✅ **While loop syntax** and structure  
✅ **Loop components**: initialization, condition, and update  
✅ **How to use loops with user input** for interactive programs  
✅ **Common loop patterns**: accumulator, counter, search  
✅ **How to avoid infinite loops** and other common mistakes  
✅ **Practical applications** of loops in real programs  
✅ **Best practices** for writing clear, maintainable loops  
✅ **Advanced techniques** like nested loops and early exits  

## Next Steps

You're now ready to move on to Tutorial 7: Problem Solving and Integration, where you'll learn how to:
- Combine all concepts (variables, functions, conditionals, input, loops) to solve complex problems
- Break down large problems into smaller, manageable pieces
- Create complete, functional programs that demonstrate real-world applications
- Develop algorithmic thinking and problem-solving skills

## Key Terms

- **Loop**: A programming construct that repeats a block of code
- **While Loop**: A loop that continues while a condition is true
- **Loop Body**: The code that gets repeated inside the loop
- **Initialization**: Setting up variables before the loop starts
- **Condition**: The boolean expression that controls whether the loop continues
- **Update**: Changing variables to eventually make the condition false
- **Infinite Loop**: A loop that never stops (usually a bug)
- **Counter Variable**: A variable used to track loop iterations
- **Accumulator Pattern**: Using a loop to build up a result over time
- **Nested Loop**: A loop inside another loop
- **Early Exit**: Stopping a loop before the main condition becomes false

## Practice Exercises

Try these exercises to reinforce your understanding:

1. **Number Printer**: Write a program that prints numbers from 1 to N (where N is entered by the user)
2. **Sum Calculator**: Create a program that calculates the sum of numbers from 1 to N
3. **Even Number Finder**: Print all even numbers between 1 and 50
4. **Countdown Timer**: Create a countdown from any starting number to 0
5. **Interactive Quiz**: Make a quiz program that asks multiple questions and keeps score
6. **Shopping List**: Create a program that lets users add items to a shopping list until they type "done"
7. **Password Generator**: Generate simple passwords by repeating a pattern
8. **Statistics Calculator**: Read numbers from the user until they enter 0, then calculate average

Remember: Loops are powerful tools that make your programs much more flexible and useful. Start with simple examples and gradually work your way up to more complex applications.

Happy coding! 🚀