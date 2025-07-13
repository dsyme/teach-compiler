# Tutorial 7: Problem Solving and Integration

## Overview
Welcome to Tutorial 7! This tutorial focuses on the most important programming skill: problem-solving. You'll learn how to combine all the concepts you've learned (variables, functions, conditionals, user input, and loops) to solve real-world problems and create complete, functional programs.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Break down complex problems into smaller, manageable parts
- Plan and design solutions using algorithmic thinking
- Combine multiple programming concepts effectively
- Create complete, functional programs that solve real problems
- Debug and test your solutions systematically
- Apply problem-solving strategies to new challenges

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Tutorial 4: Making Decisions with If/Else
- Tutorial 5: User Input and Interaction
- Tutorial 6: Repetition with Loops
- Solid understanding of all programming concepts covered in previous tutorials

## The Problem-Solving Process

### Step 1: Understand the Problem
Before you write any code, make sure you completely understand what you're trying to solve:

- **Read the problem carefully** - Don't rush into coding
- **Identify the inputs** - What information do you need?
- **Identify the outputs** - What should your program produce?
- **Understand the constraints** - What rules or limitations exist?
- **Ask clarifying questions** - If something is unclear, ask!

### Step 2: Plan Your Solution
Good programmers plan before they code:

- **Break the problem into smaller steps**
- **Identify which programming concepts you'll need**
- **Design the overall structure of your program**
- **Plan your functions and their responsibilities**
- **Think about edge cases and error handling**

### Step 3: Write Pseudocode
Pseudocode is a way to plan your program using plain language:

```
1. Get user input for account balance
2. Show menu of options (deposit, withdraw, check balance, quit)
3. While user doesn't choose quit:
   a. Get user's choice
   b. If choice is deposit:
      - Get deposit amount
      - Add to balance
      - Show new balance
   c. If choice is withdraw:
      - Get withdrawal amount
      - Check if amount <= balance
      - If yes, subtract from balance
      - If no, show error message
   d. If choice is check balance:
      - Show current balance
   e. Show menu again
4. Say goodbye
```

### Step 4: Implement Your Solution
Now write the actual code, following your plan:

- **Start with the main structure**
- **Implement one function at a time**
- **Test each part as you go**
- **Don't try to write everything at once**

### Step 5: Test and Debug
Testing is crucial for reliable programs:

- **Test with typical inputs**
- **Test with edge cases** (empty input, zero, negative numbers)
- **Test error conditions**
- **Fix bugs one at a time**
- **Test again after each fix**

## Problem-Solving Strategies

### 1. Divide and Conquer
Break complex problems into smaller, simpler problems:

**Example: Grade Calculator**
- Main problem: Calculate final grade for a student
- Sub-problems:
  - Get individual assignment scores
  - Calculate average of assignments
  - Apply grading scale
  - Display results

### 2. Pattern Recognition
Look for patterns in similar problems you've solved:

**Example: Menu Systems**
Most menu-driven programs follow this pattern:
1. Display menu options
2. Get user choice
3. Process choice
4. Repeat until user quits

### 3. Start Simple, Add Complexity
Begin with a basic version, then add features:

**Example: Calculator**
- Version 1: Add two numbers
- Version 2: Add all four operations
- Version 3: Add input validation
- Version 4: Add memory functions

### 4. Use Real-World Analogies
Think about how you'd solve the problem in real life:

**Example: Library System**
- Real life: Books have cards, people check them out
- Programming: Books are objects, checkout is a function

## Common Problem-Solving Patterns

### 1. Input Validation Pattern
```teach
function getValidNumber(prompt) {
    while (true) {
        print(prompt);
        let input = readLine();
        let number = parseNumber(input);
        
        if (number != null && number >= 0) {
            return number;
        }
        
        print("Please enter a valid positive number.");
    }
}
```

### 2. Menu Loop Pattern
```teach
function displayMenu() {
    print("=== Main Menu ===");
    print("1. Option 1");
    print("2. Option 2");
    print("3. Option 3");
    print("4. Quit");
    print("Enter choice (1-4): ");
}

function processChoice(choice) {
    if (choice == 1) {
        // Handle option 1
    } else if (choice == 2) {
        // Handle option 2
    } else if (choice == 3) {
        // Handle option 3
    } else if (choice == 4) {
        return false;  // Signal to quit
    } else {
        print("Invalid choice. Please try again.");
    }
    return true;  // Continue running
}
```

### 3. Counter/Accumulator Pattern
```teach
function processData() {
    let total = 0;
    let count = 0;
    
    while (/* condition */) {
        let value = /* get value */;
        total = total + value;
        count = count + 1;
    }
    
    let average = total / count;
    return average;
}
```

### 4. Search Pattern
```teach
function findInData(searchValue, data) {
    let found = false;
    let position = -1;
    
    let i = 0;
    while (i < length(data) && !found) {
        if (data[i] == searchValue) {
            found = true;
            position = i;
        }
        i = i + 1;
    }
    
    return position;
}
```

## Debugging Strategies

### 1. Use Print Statements
Add temporary print statements to see what's happening:

```teach
function calculateTotal(items) {
    let total = 0;
    let i = 0;
    
    while (i < length(items)) {
        print("Processing item " + toString(i) + ": " + toString(items[i]));
        total = total + items[i];
        print("Running total: " + toString(total));
        i = i + 1;
    }
    
    return total;
}
```

### 2. Test with Simple Data
Start with easy-to-verify inputs:

```teach
// Test with simple numbers first
let testData = [1, 2, 3];  // Expected total: 6
let result = calculateTotal(testData);
print("Result: " + toString(result));
```

### 3. Check One Thing at a Time
Don't try to fix multiple problems simultaneously:

```teach
// First, make sure the loop works
// Then, make sure the calculation is correct
// Then, make sure the output is formatted properly
```

## Real-World Example: Simple Banking System

Let's build a complete banking system step by step:

### Step 1: Understanding the Problem
- **Goal**: Create a simple banking system
- **Features**: Deposit, withdraw, check balance, transaction history
- **Rules**: Can't withdraw more than balance, all amounts must be positive

### Step 2: Planning the Solution
- **Functions needed**:
  - `displayMenu()` - Show options
  - `deposit(amount, balance)` - Add money
  - `withdraw(amount, balance)` - Remove money
  - `checkBalance(balance)` - Display balance
  - `getValidAmount()` - Get valid monetary input
  - `main()` - Control the program flow

### Step 3: Implementation
We'll implement this in the examples section, but here's the structure:

```teach
function main() {
    let balance = 0;
    let keepRunning = true;
    
    print("=== Welcome to Simple Bank ===");
    
    while (keepRunning) {
        displayMenu();
        let choice = getChoice();
        
        if (choice == 1) {
            balance = handleDeposit(balance);
        } else if (choice == 2) {
            balance = handleWithdraw(balance);
        } else if (choice == 3) {
            checkBalance(balance);
        } else if (choice == 4) {
            keepRunning = false;
        }
    }
    
    print("Thank you for banking with us!");
}
```

## Best Practices for Problem Solving

### 1. Start with the Main Function
Begin by writing your main function to outline the program flow:

```teach
function main() {
    // Step 1: Initialize
    // Step 2: Get input
    // Step 3: Process
    // Step 4: Output results
}
```

### 2. Use Meaningful Function Names
Functions should clearly describe what they do:

```teach
// Good
function calculateMonthlyPayment(principal, rate, years) { }
function validateEmailAddress(email) { }
function formatCurrency(amount) { }

// Poor
function calc(p, r, y) { }
function check(e) { }
function fix(a) { }
```

### 3. Handle Edge Cases
Always consider what could go wrong:

```teach
function divide(a, b) {
    if (b == 0) {
        print("Error: Cannot divide by zero");
        return null;
    }
    return a / b;
}
```

### 4. Use Comments for Complex Logic
Explain the "why" behind complex code:

```teach
// Calculate compound interest using the formula A = P(1 + r/n)^(nt)
// P = principal, r = annual rate, n = compounds per year, t = time in years
function calculateCompoundInterest(principal, rate, compounds, years) {
    let result = principal;
    let i = 0;
    let totalPeriods = compounds * years;
    
    while (i < totalPeriods) {
        result = result * (1 + rate / compounds);
        i = i + 1;
    }
    
    return result;
}
```

### 5. Test Incrementally
Test your program as you build it:

```teach
// Test each function individually first
function testDeposit() {
    let balance = 100;
    let newBalance = deposit(50, balance);
    print("Test: 100 + 50 = " + toString(newBalance));
}
```

## Common Problem Types and Approaches

### 1. Calculation Problems
- **Identify**: Need to compute something
- **Strategy**: Break into steps, use appropriate formulas
- **Example**: Tax calculator, loan payment calculator

### 2. Data Processing Problems
- **Identify**: Need to work with multiple pieces of data
- **Strategy**: Use loops and accumulators
- **Example**: Grade calculator, statistics program

### 3. Interactive Problems
- **Identify**: Need user input and responses
- **Strategy**: Use menus and input validation
- **Example**: Quiz program, simple games

### 4. Simulation Problems
- **Identify**: Model real-world processes
- **Strategy**: Use loops and state variables
- **Example**: Simple game, inventory system

## Exercises

### Exercise 1: Simple Calculator
Create a calculator that:
- Shows a menu of operations (add, subtract, multiply, divide)
- Gets two numbers from the user
- Performs the operation
- Shows the result
- Handles division by zero

### Exercise 2: Grade Book
Create a program that:
- Allows entry of multiple test scores
- Calculates the average
- Determines letter grade
- Shows summary statistics

### Exercise 3: Number Guessing Game
Create a game that:
- Generates a random number (1-100)
- Lets the user guess
- Provides "higher" or "lower" hints
- Counts the number of guesses
- Congratulates when correct

### Exercise 4: Simple Inventory
Create an inventory system that:
- Tracks items and quantities
- Allows adding/removing items
- Shows current inventory
- Calculates total value

### Exercise 5: Text Adventure
Create a simple text adventure that:
- Has multiple rooms/locations
- Allows movement between rooms
- Tracks player status
- Has simple win/lose conditions

## Troubleshooting Common Issues

### Problem: Program Crashes
**Solution**: Add input validation and error checking

### Problem: Infinite Loops
**Solution**: Check loop conditions and ensure they can become false

### Problem: Wrong Results
**Solution**: Use print statements to trace execution

### Problem: Code is Too Complex
**Solution**: Break into smaller functions

### Problem: Hard to Test
**Solution**: Separate input/output from logic

## What You've Learned

Congratulations! You now understand:

✅ **Problem-solving methodology** - How to approach complex problems systematically  
✅ **Planning techniques** - How to design solutions before coding  
✅ **Integration skills** - How to combine multiple programming concepts  
✅ **Debugging strategies** - How to find and fix problems in your code  
✅ **Testing approaches** - How to verify your solutions work correctly  
✅ **Real-world application** - How to build complete, functional programs  

## Next Steps

You're now ready to move on to Tutorial 8: Best Practices and Code Quality, where you'll learn how to:
- Write clean, readable code
- Follow professional coding standards
- Document your programs effectively
- Refactor and improve existing code
- Collaborate with other programmers

## Key Terms

- **Algorithm**: A step-by-step procedure for solving a problem
- **Pseudocode**: A way to plan programs using plain language
- **Debugging**: The process of finding and fixing errors in code
- **Edge Case**: Unusual or extreme inputs that might cause problems
- **Integration**: Combining multiple programming concepts together
- **Refactoring**: Improving code without changing its functionality
- **Validation**: Checking that input is correct and safe to use
- **Iteration**: Repeating a process to gradually improve a solution

## Final Project Challenge

Now that you've completed this tutorial, try building a **Personal Finance Manager** that includes:
- Account balance tracking
- Income and expense recording
- Category-based spending analysis
- Monthly budget planning
- Financial goal tracking

This project will test all the skills you've learned and prepare you for real-world programming challenges!

Remember: The best programmers are problem solvers first, coders second. Focus on understanding the problem clearly, planning your solution carefully, and testing thoroughly. Happy coding! 🚀