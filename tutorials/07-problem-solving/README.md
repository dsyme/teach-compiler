# Tutorial 7: Problem Solving and Integration

## Overview
Welcome to Tutorial 7! This is where everything comes together. You've learned the fundamental building blocks of programming - variables, functions, conditionals, input, and loops. Now you'll learn how to combine these concepts to solve real-world problems and develop algorithmic thinking skills.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Break down complex problems into smaller, manageable parts
- Plan and design solutions using algorithmic thinking
- Combine all programming concepts to create complete programs
- Apply problem-solving methodologies to programming challenges
- Debug and test complex programs effectively
- Create functional programs that solve real-world problems
- Develop good programming practices and code organization

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Tutorial 4: Making Decisions with If/Else
- Tutorial 5: User Input and Interaction
- Tutorial 6: Repetition with Loops
- Solid understanding of all previous programming concepts

## The Problem-Solving Process

Programming is essentially problem-solving. Every program you write is a solution to some problem. The key to becoming a good programmer is learning how to approach problems systematically.

### The 5-Step Problem-Solving Method

#### 1. **Understand the Problem**
- Read the problem carefully
- Identify what information you have (inputs)
- Identify what you need to produce (outputs)
- Clarify any unclear requirements

#### 2. **Plan Your Solution**
- Break the problem into smaller sub-problems
- Choose the appropriate programming concepts
- Design the overall structure of your program
- Consider edge cases and error handling

#### 3. **Write the Code**
- Start with the main structure
- Implement each sub-problem step by step
- Test small pieces as you go
- Use descriptive variable names and comments

#### 4. **Test and Debug**
- Run your program with different inputs
- Check for errors and unexpected behavior
- Fix bugs systematically
- Ensure your solution handles edge cases

#### 5. **Refine and Improve**
- Review your code for clarity and efficiency
- Add comments and documentation
- Consider alternative approaches
- Make improvements where needed

## Problem-Solving Strategies

### Strategy 1: Decomposition
Break large problems into smaller, manageable pieces.

```teach
// Problem: Create a student grade management system
// Decomposition:
// 1. Store student grades
// 2. Calculate average grade
// 3. Determine letter grade
// 4. Display results
// 5. Handle multiple students

function main() {
    // We'll implement each piece separately
    let studentName = input("Enter student name: ");
    let grades = getGrades(studentName);
    let average = calculateAverage(grades);
    let letterGrade = getLetterGrade(average);
    displayResults(studentName, grades, average, letterGrade);
}
```

### Strategy 2: Pattern Recognition
Look for patterns and reuse solutions you've seen before.

```teach
// Many problems follow common patterns:
// - Input validation (keep asking until valid)
// - Counting/accumulating (sum, count, find max/min)
// - Menu-driven programs (loop until quit)
// - Processing multiple items (for each item...)

function getValidNumber(prompt) {
    let number = 0;
    let valid = false;
    
    while (!valid) {
        number = toNumber(input(prompt));
        if (number > 0) {
            valid = true;
        } else {
            print("Please enter a positive number.");
        }
    }
    
    return number;
}
```

### Strategy 3: Incremental Development
Build your solution step by step, testing each part.

```teach
// Start simple and gradually add complexity
// Version 1: Basic calculator (just addition)
// Version 2: Add subtraction, multiplication, division
// Version 3: Add error handling
// Version 4: Add memory features
// Version 5: Add advanced functions

function basicCalculator() {
    let a = toNumber(input("Enter first number: "));
    let b = toNumber(input("Enter second number: "));
    let result = a + b;
    print("Result: " + toString(result));
}
```

## Complete Problem-Solving Examples

### Example 1: Simple Banking System
Let's solve a complete problem step by step.

**Problem**: Create a banking system that allows deposits, withdrawals, and balance inquiries.

**Step 1: Understand the Problem**
- Inputs: User choices (deposit, withdraw, check balance, quit) and amounts
- Outputs: Updated balance, transaction confirmations, error messages
- Requirements: Track balance, validate transactions, handle errors

**Step 2: Plan the Solution**
```teach
// Main program structure:
// 1. Initialize balance
// 2. Show menu in a loop
// 3. Process user choice
// 4. Update balance or show error
// 5. Repeat until quit

// Functions needed:
// - displayMenu()
// - processDeposit(balance)
// - processWithdrawal(balance)
// - displayBalance(balance)
```

**Step 3: Implementation**
```teach
function main() {
    let balance = 100.0;  // Starting balance
    let choice = "";
    
    print("=== Welcome to Simple Bank ===");
    print("Starting balance: $" + toString(balance));
    print("");
    
    while (choice != "quit") {
        displayMenu();
        choice = input("Enter your choice: ");
        
        if (choice == "deposit") {
            balance = processDeposit(balance);
        } else if (choice == "withdraw") {
            balance = processWithdrawal(balance);
        } else if (choice == "balance") {
            displayBalance(balance);
        } else if (choice == "quit") {
            print("Thank you for using Simple Bank!");
        } else {
            print("Invalid choice. Please try again.");
        }
        
        print("");
    }
}

function displayMenu() {
    print("=== Simple Bank Menu ===");
    print("1. deposit - Add money to account");
    print("2. withdraw - Remove money from account");
    print("3. balance - Check current balance");
    print("4. quit - Exit the program");
}

function processDeposit(currentBalance) {
    let amount = toNumber(input("Enter deposit amount: $"));
    
    if (amount > 0) {
        let newBalance = currentBalance + amount;
        print("Deposited $" + toString(amount));
        print("New balance: $" + toString(newBalance));
        return newBalance;
    } else {
        print("Invalid deposit amount. Must be positive.");
        return currentBalance;
    }
}

function processWithdrawal(currentBalance) {
    let amount = toNumber(input("Enter withdrawal amount: $"));
    
    if (amount > 0 && amount <= currentBalance) {
        let newBalance = currentBalance - amount;
        print("Withdrew $" + toString(amount));
        print("New balance: $" + toString(newBalance));
        return newBalance;
    } else if (amount > currentBalance) {
        print("Insufficient funds. Current balance: $" + toString(currentBalance));
        return currentBalance;
    } else {
        print("Invalid withdrawal amount. Must be positive.");
        return currentBalance;
    }
}

function displayBalance(balance) {
    print("Current balance: $" + toString(balance));
}

main();
```

### Example 2: Text Adventure Game
A more complex problem involving multiple systems.

**Problem**: Create a simple text adventure game with rooms, items, and player actions.

```teach
function main() {
    let playerLocation = "forest";
    let playerHealth = 100;
    let hasKey = false;
    let gameRunning = true;
    
    print("=== Adventure Game ===");
    print("You wake up in a dark forest...");
    print("Type 'help' for commands.");
    print("");
    
    while (gameRunning && playerHealth > 0) {
        describeLocation(playerLocation);
        let command = input("What do you want to do? ");
        
        if (command == "help") {
            showHelp();
        } else if (command == "look") {
            lookAround(playerLocation);
        } else if (command == "north" || command == "south" || command == "east" || command == "west") {
            playerLocation = movePlayer(playerLocation, command);
        } else if (command == "take key") {
            hasKey = takeKey(playerLocation, hasKey);
        } else if (command == "open door") {
            gameRunning = openDoor(hasKey);
        } else if (command == "quit") {
            gameRunning = false;
            print("Thanks for playing!");
        } else {
            print("I don't understand that command.");
        }
        
        print("");
    }
    
    if (playerHealth <= 0) {
        print("Game Over! You ran out of health.");
    }
}

function describeLocation(location) {
    if (location == "forest") {
        print("You are in a dark forest. There are paths to the north and east.");
    } else if (location == "clearing") {
        print("You are in a sunny clearing. There are paths to the south and east.");
    } else if (location == "cave") {
        print("You are in a mysterious cave. There's a path to the west.");
    } else if (location == "castle") {
        print("You are at a grand castle. There are paths to the west and south.");
    }
}

function lookAround(location) {
    if (location == "forest") {
        print("You see tall trees and hear mysterious sounds.");
    } else if (location == "clearing") {
        print("You see a golden key glinting in the sunlight!");
    } else if (location == "cave") {
        print("The cave walls are covered in strange symbols.");
    } else if (location == "castle") {
        print("There's a large wooden door with a keyhole.");
    }
}

function movePlayer(currentLocation, direction) {
    if (currentLocation == "forest") {
        if (direction == "north") {
            print("You walk north to a clearing.");
            return "clearing";
        } else if (direction == "east") {
            print("You walk east to a cave.");
            return "cave";
        } else {
            print("You can't go that way.");
            return currentLocation;
        }
    } else if (currentLocation == "clearing") {
        if (direction == "south") {
            print("You walk south back to the forest.");
            return "forest";
        } else if (direction == "east") {
            print("You walk east to a castle.");
            return "castle";
        } else {
            print("You can't go that way.");
            return currentLocation;
        }
    } else if (currentLocation == "cave") {
        if (direction == "west") {
            print("You walk west back to the forest.");
            return "forest";
        } else {
            print("You can't go that way.");
            return currentLocation;
        }
    } else if (currentLocation == "castle") {
        if (direction == "west") {
            print("You walk west back to the clearing.");
            return "clearing";
        } else if (direction == "south") {
            print("You walk south to the cave.");
            return "cave";
        } else {
            print("You can't go that way.");
            return currentLocation;
        }
    }
    
    return currentLocation;
}

function takeKey(location, hasKey) {
    if (location == "clearing" && !hasKey) {
        print("You pick up the golden key!");
        return true;
    } else if (hasKey) {
        print("You already have the key.");
        return hasKey;
    } else {
        print("There's no key here.");
        return hasKey;
    }
}

function openDoor(hasKey) {
    if (hasKey) {
        print("You unlock the door and enter the castle!");
        print("Congratulations! You've won the game!");
        return false;  // End the game
    } else {
        print("The door is locked. You need a key.");
        return true;   // Continue the game
    }
}

function showHelp() {
    print("Available commands:");
    print("- look: Examine your surroundings");
    print("- north, south, east, west: Move in that direction");
    print("- take key: Pick up the key (if present)");
    print("- open door: Try to open a door (if present)");
    print("- help: Show this help message");
    print("- quit: Exit the game");
}

main();
```

### Example 3: Student Grade Calculator
A problem involving data processing and calculations.

```teach
function main() {
    print("=== Student Grade Calculator ===");
    print("Enter grades for multiple students.");
    print("Type 'done' when finished.");
    print("");
    
    let totalStudents = 0;
    let allGradesSum = 0;
    let allGradesCount = 0;
    
    while (true) {
        let studentName = input("Enter student name (or 'done' to finish): ");
        
        if (studentName == "done") {
            break;
        }
        
        let studentGrades = getStudentGrades(studentName);
        let average = calculateAverage(studentGrades);
        let letterGrade = getLetterGrade(average);
        
        displayStudentReport(studentName, studentGrades, average, letterGrade);
        
        totalStudents = totalStudents + 1;
        allGradesSum = allGradesSum + average;
        allGradesCount = allGradesCount + 1;
        
        print("");
    }
    
    if (totalStudents > 0) {
        displayClassReport(totalStudents, allGradesSum / allGradesCount);
    }
}

function getStudentGrades(studentName) {
    print("Enter grades for " + studentName + " (enter 0 to finish):");
    
    let grades = 0;
    let gradeCount = 0;
    let gradeSum = 0;
    
    while (true) {
        let grade = toNumber(input("Grade " + toString(gradeCount + 1) + ": "));
        
        if (grade == 0) {
            break;
        }
        
        if (grade >= 0 && grade <= 100) {
            gradeSum = gradeSum + grade;
            gradeCount = gradeCount + 1;
            print("Added grade: " + toString(grade));
        } else {
            print("Invalid grade. Please enter a number between 0 and 100.");
        }
    }
    
    return gradeSum;  // Return sum for simplicity
}

function calculateAverage(gradeSum) {
    // For simplicity, assume each student has 3 grades
    return gradeSum / 3;
}

function getLetterGrade(average) {
    if (average >= 90) {
        return "A";
    } else if (average >= 80) {
        return "B";
    } else if (average >= 70) {
        return "C";
    } else if (average >= 60) {
        return "D";
    } else {
        return "F";
    }
}

function displayStudentReport(name, gradeSum, average, letterGrade) {
    print("=== Report for " + name + " ===");
    print("Average: " + toString(average));
    print("Letter Grade: " + letterGrade);
    
    if (letterGrade == "A") {
        print("Excellent work!");
    } else if (letterGrade == "B") {
        print("Good job!");
    } else if (letterGrade == "C") {
        print("Satisfactory.");
    } else if (letterGrade == "D") {
        print("Needs improvement.");
    } else {
        print("Please see the instructor.");
    }
}

function displayClassReport(totalStudents, classAverage) {
    print("=== Class Report ===");
    print("Total students: " + toString(totalStudents));
    print("Class average: " + toString(classAverage));
    
    if (classAverage >= 85) {
        print("Excellent class performance!");
    } else if (classAverage >= 75) {
        print("Good class performance.");
    } else if (classAverage >= 65) {
        print("Average class performance.");
    } else {
        print("Class needs additional support.");
    }
}

main();
```

## Debugging and Testing Strategies

### Common Debugging Techniques

#### 1. Print Debugging
Add print statements to see what's happening:

```teach
function calculateTotal(price, quantity) {
    print("DEBUG: price = " + toString(price) + ", quantity = " + toString(quantity));
    let total = price * quantity;
    print("DEBUG: total = " + toString(total));
    return total;
}
```

#### 2. Check Your Logic
Walk through your code step by step:

```teach
function isValidGrade(grade) {
    // Check each condition separately
    print("Checking if " + toString(grade) + " is valid:");
    
    if (grade < 0) {
        print("Grade is negative - INVALID");
        return false;
    }
    
    if (grade > 100) {
        print("Grade is over 100 - INVALID");
        return false;
    }
    
    print("Grade is valid");
    return true;
}
```

#### 3. Test Edge Cases
Test your program with unusual inputs:

```teach
function testDivision() {
    // Test normal case
    print("10 / 2 = " + toString(10 / 2));
    
    // Test edge case - division by zero
    let divisor = 0;
    if (divisor == 0) {
        print("Cannot divide by zero!");
    } else {
        print("10 / 0 = " + toString(10 / divisor));
    }
    
    // Test negative numbers
    print("-10 / 2 = " + toString(-10 / 2));
}
```

### Testing Your Programs

#### 1. Unit Testing
Test each function separately:

```teach
function testCalculateAverage() {
    // Test with known values
    let testSum = 240;  // 80 + 85 + 75
    let testCount = 3;
    let expected = 80;
    let actual = calculateAverage(testSum, testCount);
    
    if (actual == expected) {
        print("✓ calculateAverage test passed");
    } else {
        print("✗ calculateAverage test failed");
        print("Expected: " + toString(expected));
        print("Actual: " + toString(actual));
    }
}
```

#### 2. Integration Testing
Test how functions work together:

```teach
function testGradeSystem() {
    print("Testing complete grade system...");
    
    // Test a complete workflow
    let grades = getTestGrades();
    let average = calculateAverage(grades);
    let letter = getLetterGrade(average);
    
    print("Test completed successfully!");
}
```

## Best Practices for Problem-Solving

### 1. Start Small
Begin with the simplest version of your program:

```teach
// Version 1: Basic calculator
function calculator() {
    let a = toNumber(input("Enter first number: "));
    let b = toNumber(input("Enter second number: "));
    print("Sum: " + toString(a + b));
}

// Version 2: Add more operations
// Version 3: Add error handling
// Version 4: Add memory features
```

### 2. Use Functions Effectively
Break your program into logical functions:

```teach
function main() {
    let choice = getMenuChoice();
    processChoice(choice);
}

function getMenuChoice() {
    displayMenu();
    return input("Enter choice: ");
}

function processChoice(choice) {
    if (choice == "1") {
        processAddition();
    } else if (choice == "2") {
        processSubtraction();
    }
    // ... etc
}
```

### 3. Handle Errors Gracefully
Always validate input and handle errors:

```teach
function getPositiveNumber(prompt) {
    while (true) {
        let number = toNumber(input(prompt));
        if (number > 0) {
            return number;
        } else {
            print("Please enter a positive number.");
        }
    }
}
```

### 4. Write Clear Code
Use descriptive names and add comments:

```teach
function calculateMonthlyPayment(principal, annualRate, years) {
    // Convert annual rate to monthly rate
    let monthlyRate = annualRate / 12;
    
    // Convert years to months
    let totalMonths = years * 12;
    
    // Calculate monthly payment using formula
    let payment = principal * (monthlyRate * (1 + monthlyRate)^totalMonths) / 
                  ((1 + monthlyRate)^totalMonths - 1);
    
    return payment;
}
```

## Common Problem-Solving Patterns

### Pattern 1: Input Validation Loop
```teach
function getValidInput(prompt, validator) {
    while (true) {
        let input = input(prompt);
        if (validator(input)) {
            return input;
        } else {
            print("Invalid input. Please try again.");
        }
    }
}
```

### Pattern 2: Menu-Driven Program
```teach
function menuProgram() {
    let choice = "";
    
    while (choice != "quit") {
        displayMenu();
        choice = input("Enter choice: ");
        processMenuChoice(choice);
    }
}
```

### Pattern 3: Data Processing
```teach
function processData() {
    let data = collectData();
    let results = analyzeData(data);
    displayResults(results);
}
```

### Pattern 4: Game Loop
```teach
function gameLoop() {
    let gameRunning = true;
    
    while (gameRunning) {
        displayGameState();
        let playerAction = getPlayerAction();
        gameRunning = processAction(playerAction);
    }
}
```

## What You've Learned

Congratulations! You now have the skills to solve complex programming problems:

✅ **Problem-solving methodology** - systematic approach to tackling problems  
✅ **Decomposition** - breaking large problems into smaller pieces  
✅ **Integration** - combining all programming concepts effectively  
✅ **Code organization** - structuring programs with functions and clear logic  
✅ **Debugging techniques** - finding and fixing errors in your code  
✅ **Testing strategies** - ensuring your programs work correctly  
✅ **Best practices** - writing clean, maintainable code  
✅ **Common patterns** - recognizing and applying standard solutions  

## Next Steps

You've completed the core programming tutorials! You now have the foundation to:

- Build your own programs from scratch
- Continue learning advanced programming concepts
- Explore specific application areas (web development, data analysis, etc.)
- Contribute to open-source projects
- Start building a portfolio of programming projects

Consider exploring:
- **Tutorial 8: Best Practices** - Advanced techniques for professional development
- **Building larger projects** - Combining multiple concepts into substantial programs
- **Learning other programming languages** - Applying these concepts elsewhere
- **Joining programming communities** - Connecting with other developers

## Key Terms

- **Algorithm**: A step-by-step procedure for solving a problem
- **Decomposition**: Breaking a complex problem into smaller, manageable parts
- **Integration**: Combining multiple programming concepts to solve problems
- **Debugging**: The process of finding and fixing errors in code
- **Testing**: Verifying that code works correctly with different inputs
- **Edge Case**: Unusual or extreme input that might cause problems
- **Refactoring**: Improving code structure without changing its behavior
- **Code Review**: Examining code for improvements and errors
- **Documentation**: Comments and explanations that help others understand code
- **Best Practice**: Commonly accepted good techniques for writing code

## Exercises

Now it's time to apply what you've learned with these problem-solving exercises:

### Exercise 1: Number Guessing Game
Create a program that:
- Generates a random number between 1 and 100
- Asks the user to guess the number
- Provides hints ("too high" or "too low")
- Counts the number of guesses
- Congratulates the user when they guess correctly

### Exercise 2: Simple Calculator
Build a calculator that:
- Displays a menu of operations (+, -, *, /)
- Takes two numbers as input
- Performs the selected operation
- Displays the result
- Handles division by zero errors
- Allows the user to perform multiple calculations

### Exercise 3: Word Counter
Create a program that:
- Asks the user to enter a sentence
- Counts the number of words in the sentence
- Counts the number of characters (including spaces)
- Counts the number of characters (excluding spaces)
- Finds the longest word in the sentence

### Exercise 4: Shopping List Manager
Develop a program that:
- Allows users to add items to a shopping list
- Displays the current shopping list
- Allows users to remove items from the list
- Calculates the total number of items
- Provides a menu system for easy navigation

### Exercise 5: Grade Calculator
Create a program that:
- Asks for the number of students
- For each student, collects their name and test scores
- Calculates the average score for each student
- Determines the letter grade based on the average
- Displays a summary report of all students

## Practice Projects

Try these increasingly complex projects to reinforce your learning:

### Beginner Projects
1. **Personal Budget Tracker**: Track income and expenses
2. **Quiz Game**: Create a multiple-choice quiz with scoring
3. **Simple Calculator**: Full-featured calculator with memory
4. **Password Generator**: Generate secure passwords with options

### Intermediate Projects
1. **Library Management System**: Check out books, manage inventory
2. **Simple Drawing Program**: Create ASCII art with user input
3. **Weather Station**: Track and analyze weather data
4. **Inventory Management**: Track products, sales, and restocking

### Advanced Projects
1. **Text-Based RPG**: Complete role-playing game with multiple systems
2. **Restaurant Ordering System**: Handle orders, inventory, and billing
3. **Student Information System**: Manage student records and grades
4. **Personal Finance Manager**: Comprehensive financial tracking and analysis

## Problem-Solving Checklist

Before you start coding, ask yourself:

- [ ] Do I understand what the problem is asking?
- [ ] What are the inputs and outputs?
- [ ] Can I break this into smaller problems?
- [ ] What programming concepts do I need?
- [ ] How will I test my solution?
- [ ] What could go wrong (edge cases)?
- [ ] How can I make my code clear and organized?

Remember: Programming is problem-solving. The more problems you solve, the better you become at recognizing patterns and choosing the right approach. Don't be afraid to start small and build up to more complex solutions!

Happy coding! 🚀