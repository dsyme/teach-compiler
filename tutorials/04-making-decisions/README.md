# Tutorial 4: Making Decisions with If/Else

## Overview
Welcome to Tutorial 4! In this tutorial, you'll learn one of the most important programming concepts: conditional logic. You'll discover how to make your programs smart by having them choose different paths based on conditions.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Understand what conditional logic is and why it's essential
- Use if/else statements to make decisions in your programs
- Work with boolean expressions and comparison operators
- Combine multiple conditions using logical operators
- Write programs that respond differently to various inputs
- Apply conditional logic to solve real-world problems

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Understanding of variables, functions, and basic operations

## What is Conditional Logic?

Conditional logic is what makes programs "smart" - it allows them to make decisions and respond differently based on different situations. Just like in real life, programs often need to choose between different actions.

### Real-World Analogy
Think about getting dressed in the morning:
- **If** it's raining, **then** take an umbrella
- **If** it's cold, **then** wear a jacket
- **If** it's sunny, **then** wear sunglasses

In programming, we use **if/else statements** to make these kinds of decisions.

### Why Conditional Logic Matters
- **Responsive Programs**: Your programs can react to user input
- **Problem Solving**: Handle different cases and edge conditions
- **Intelligence**: Make programs that adapt to different situations
- **User Experience**: Create interactive and personalized experiences

## Basic If Statements

The most basic form of decision-making in programming is the **if statement**.

### Simple If Statement
```teach
if (condition) {
    // Code to execute if condition is true
}
```

### Your First If Statement
```teach
function main() {
    let age = 18;
    
    if (age >= 18) {
        print("You are an adult!");
    }
    
    print("Program continues...");
}

main();
```

In this example:
1. We check if `age >= 18`
2. If the condition is **true**, we print "You are an adult!"
3. If the condition is **false**, we skip the print statement
4. The program continues after the if block

### Interactive Example
```teach
function main() {
    let temperature = toNumber(input("What's the temperature today? "));
    
    if (temperature > 25) {
        print("It's a hot day! Stay hydrated.");
    }
    
    if (temperature < 10) {
        print("It's cold! Wear a jacket.");
    }
    
    print("Have a great day!");
}

main();
```

## If/Else Statements

Often, you want to do one thing if a condition is true, and something else if it's false. That's where **if/else** comes in.

### Basic If/Else
```teach
if (condition) {
    // Code to execute if condition is true
} else {
    // Code to execute if condition is false
}
```

### Age Verification Example
```teach
function main() {
    let age = toNumber(input("How old are you? "));
    
    if (age >= 18) {
        print("You are an adult!");
        print("You can vote and drive.");
    } else {
        print("You are a minor.");
        print("Enjoy your childhood!");
    }
}

main();
```

### Password Checker
```teach
function main() {
    let password = input("Enter password: ");
    
    if (password == "secret123") {
        print("Access granted!");
        print("Welcome to the system.");
    } else {
        print("Access denied!");
        print("Incorrect password.");
    }
}

main();
```

## Multiple Conditions with Else If

When you have more than two possibilities, you can use **else if** to check multiple conditions.

### Basic Else If
```teach
if (condition1) {
    // Code for first condition
} else if (condition2) {
    // Code for second condition
} else if (condition3) {
    // Code for third condition
} else {
    // Code if none of the above conditions are true
}
```

### Grade Calculator
```teach
function main() {
    let score = toNumber(input("Enter your test score: "));
    
    if (score >= 90) {
        print("Grade: A - Excellent!");
    } else if (score >= 80) {
        print("Grade: B - Good job!");
    } else if (score >= 70) {
        print("Grade: C - You passed!");
    } else if (score >= 60) {
        print("Grade: D - You need improvement.");
    } else {
        print("Grade: F - You need to retake the test.");
    }
}

main();
```

### Weather Advisor
```teach
function main() {
    let temperature = toNumber(input("What's the temperature? "));
    
    if (temperature > 30) {
        print("It's very hot! Stay in air conditioning.");
    } else if (temperature > 20) {
        print("It's warm! Perfect for outdoor activities.");
    } else if (temperature > 10) {
        print("It's cool! Wear a light jacket.");
    } else if (temperature > 0) {
        print("It's cold! Bundle up!");
    } else {
        print("It's freezing! Stay inside if possible.");
    }
}

main();
```

## Boolean Expressions and Comparison Operators

Conditions in if statements are **boolean expressions** - they evaluate to either `true` or `false`.

### Comparison Operators
- `==` - Equal to
- `!=` - Not equal to
- `<` - Less than
- `>` - Greater than
- `<=` - Less than or equal to
- `>=` - Greater than or equal to

### Examples of Boolean Expressions
```teach
function main() {
    let x = 10;
    let y = 5;
    
    print("x = " + toString(x));
    print("y = " + toString(y));
    print("");
    
    // Equal to
    if (x == y) {
        print("x equals y");
    } else {
        print("x does not equal y");
    }
    
    // Not equal to
    if (x != y) {
        print("x is not equal to y");
    }
    
    // Greater than
    if (x > y) {
        print("x is greater than y");
    }
    
    // Less than or equal to
    if (x <= y) {
        print("x is less than or equal to y");
    } else {
        print("x is greater than y");
    }
}

main();
```

### Comparing Strings
```teach
function main() {
    let name = input("What's your name? ");
    
    if (name == "Alice") {
        print("Hello Alice! Nice to see you again.");
    } else if (name == "Bob") {
        print("Hi Bob! How are you doing?");
    } else {
        print("Hello " + name + "! Nice to meet you.");
    }
}

main();
```

## Logical Operators

You can combine multiple conditions using **logical operators**.

### Logical AND (&&)
Both conditions must be true for the overall condition to be true.

```teach
function main() {
    let age = toNumber(input("How old are you? "));
    let hasLicense = input("Do you have a driver's license? (yes/no) ");
    
    if (age >= 18 && hasLicense == "yes") {
        print("You can drive!");
    } else {
        print("You cannot drive yet.");
        
        if (age < 18) {
            print("You need to be 18 or older.");
        }
        
        if (hasLicense != "yes") {
            print("You need a driver's license.");
        }
    }
}

main();
```

### Logical OR (||)
At least one condition must be true for the overall condition to be true.

```teach
function main() {
    let day = input("What day is it? ");
    
    if (day == "Saturday" || day == "Sunday") {
        print("It's the weekend! Time to relax.");
    } else {
        print("It's a weekday. Time to work or study.");
    }
}

main();
```

### Logical NOT (!)
Reverses the truth value of a condition.

```teach
function main() {
    let isRaining = input("Is it raining? (yes/no) ");
    
    if (!(isRaining == "yes")) {
        print("It's not raining! Good day for a walk.");
    } else {
        print("It's raining. Better stay inside.");
    }
}

main();
```

### Combining Multiple Logical Operators
```teach
function main() {
    let age = toNumber(input("How old are you? "));
    let hasJob = input("Do you have a job? (yes/no) ");
    let hasGoodCredit = input("Do you have good credit? (yes/no) ");
    
    if ((age >= 18 && hasJob == "yes") || hasGoodCredit == "yes") {
        print("You may qualify for a loan.");
    } else {
        print("You don't qualify for a loan at this time.");
    }
}

main();
```

## Nested If Statements

You can put if statements inside other if statements to create more complex decision trees.

### Simple Nested Example
```teach
function main() {
    let weather = input("Is it sunny? (yes/no) ");
    
    if (weather == "yes") {
        print("It's sunny!");
        
        let temperature = toNumber(input("What's the temperature? "));
        
        if (temperature > 25) {
            print("Perfect for swimming!");
        } else if (temperature > 15) {
            print("Great for a picnic!");
        } else {
            print("Good for a walk, but bring a jacket.");
        }
    } else {
        print("It's not sunny today.");
        
        let isRaining = input("Is it raining? (yes/no) ");
        
        if (isRaining == "yes") {
            print("Don't forget your umbrella!");
        } else {
            print("Cloudy day - perfect for indoor activities.");
        }
    }
}

main();
```

### Academic Eligibility Checker
```teach
function main() {
    let gpa = toNumber(input("What's your GPA? "));
    
    if (gpa >= 3.0) {
        print("You meet the minimum GPA requirement.");
        
        let hasRecommendation = input("Do you have a recommendation letter? (yes/no) ");
        
        if (hasRecommendation == "yes") {
            print("You have all requirements!");
            
            let extracurriculars = input("Are you involved in extracurriculars? (yes/no) ");
            
            if (extracurriculars == "yes") {
                print("Excellent! You're a strong candidate.");
            } else {
                print("Good candidate, but consider joining activities.");
            }
        } else {
            print("You need a recommendation letter.");
        }
    } else {
        print("You need to improve your GPA to at least 3.0.");
    }
}

main();
```

## Common Patterns and Best Practices

### 1. Input Validation
Always validate user input to make your programs more robust.

```teach
function getValidAge() {
    let age = toNumber(input("Enter your age: "));
    
    if (age < 0) {
        print("Age cannot be negative!");
        return 0;
    } else if (age > 150) {
        print("Age seems unrealistic!");
        return 0;
    } else {
        return age;
    }
}

function main() {
    let age = getValidAge();
    
    if (age > 0) {
        if (age >= 18) {
            print("You are an adult.");
        } else {
            print("You are a minor.");
        }
    }
}

main();
```

### 2. Early Returns in Functions
Use early returns to simplify complex conditional logic.

```teach
function checkAccess(age, hasPermission) {
    if (age < 18) {
        print("Access denied: Too young");
        return false;
    }
    
    if (hasPermission != "yes") {
        print("Access denied: No permission");
        return false;
    }
    
    print("Access granted!");
    return true;
}

function main() {
    let age = toNumber(input("Enter your age: "));
    let permission = input("Do you have permission? (yes/no) ");
    
    let canAccess = checkAccess(age, permission);
    
    if (canAccess) {
        print("Welcome to the system!");
    }
}

main();
```

### 3. Boolean Variables
Use boolean variables to make your code more readable.

```teach
function main() {
    let score = toNumber(input("Enter your test score: "));
    
    let isPassing = score >= 60;
    let isExcellent = score >= 90;
    let needsImprovement = score < 70;
    
    if (isExcellent) {
        print("Outstanding performance!");
    } else if (isPassing) {
        print("You passed!");
        
        if (needsImprovement) {
            print("But there's room for improvement.");
        }
    } else {
        print("You need to retake the test.");
    }
}

main();
```

## Common Mistakes to Avoid

### 1. Using = Instead of ==
```teach
// Wrong - this is assignment, not comparison
if (age = 18) {
    print("You are 18");
}

// Correct - this is comparison
if (age == 18) {
    print("You are 18");
}
```

### 2. Forgetting Braces
```teach
// Dangerous - only the first statement is in the if block
if (score >= 90)
    print("Grade: A");
    print("Excellent work!"); // This always executes!

// Correct - use braces for clarity
if (score >= 90) {
    print("Grade: A");
    print("Excellent work!");
}
```

### 3. Complex Conditions Without Parentheses
```teach
// Confusing - order of operations unclear
if (age >= 18 && hasJob == "yes" || hasGoodCredit == "yes") {
    print("Approved");
}

// Clear - use parentheses to group conditions
if ((age >= 18 && hasJob == "yes") || hasGoodCredit == "yes") {
    print("Approved");
}
```

### 4. Unnecessary Else Statements
```teach
// Wordy
if (temperature > 25) {
    print("Hot");
} else if (temperature > 15) {
    print("Warm");
} else if (temperature > 5) {
    print("Cool");
} else {
    print("Cold");
}

// This is fine, but you could also write it as multiple if statements
// if each condition is mutually exclusive
```

## Practice Examples

### Example 1: Simple Calculator
```teach
function main() {
    let num1 = toNumber(input("Enter first number: "));
    let num2 = toNumber(input("Enter second number: "));
    let operation = input("Enter operation (+, -, *, /): ");
    
    if (operation == "+") {
        print("Result: " + toString(num1 + num2));
    } else if (operation == "-") {
        print("Result: " + toString(num1 - num2));
    } else if (operation == "*") {
        print("Result: " + toString(num1 * num2));
    } else if (operation == "/") {
        if (num2 != 0) {
            print("Result: " + toString(num1 / num2));
        } else {
            print("Error: Cannot divide by zero!");
        }
    } else {
        print("Error: Unknown operation!");
    }
}

main();
```

### Example 2: Rock, Paper, Scissors
```teach
function main() {
    let playerMove = input("Enter your move (rock, paper, scissors): ");
    let computerMove = "rock"; // In a real game, this would be random
    
    print("You chose: " + playerMove);
    print("Computer chose: " + computerMove);
    
    if (playerMove == computerMove) {
        print("It's a tie!");
    } else if (playerMove == "rock") {
        if (computerMove == "scissors") {
            print("You win! Rock crushes scissors.");
        } else {
            print("You lose! Paper covers rock.");
        }
    } else if (playerMove == "paper") {
        if (computerMove == "rock") {
            print("You win! Paper covers rock.");
        } else {
            print("You lose! Scissors cut paper.");
        }
    } else if (playerMove == "scissors") {
        if (computerMove == "paper") {
            print("You win! Scissors cut paper.");
        } else {
            print("You lose! Rock crushes scissors.");
        }
    } else {
        print("Invalid move! Please enter rock, paper, or scissors.");
    }
}

main();
```

### Example 3: BMI Calculator with Advice
```teach
function main() {
    let weight = toNumber(input("Enter your weight (kg): "));
    let height = toNumber(input("Enter your height (m): "));
    
    if (weight <= 0 || height <= 0) {
        print("Invalid input! Weight and height must be positive.");
        return;
    }
    
    let bmi = weight / (height * height);
    
    print("Your BMI is: " + toString(bmi));
    
    if (bmi < 18.5) {
        print("Category: Underweight");
        print("Advice: Consider gaining weight through healthy diet and exercise.");
    } else if (bmi < 25) {
        print("Category: Normal weight");
        print("Advice: Maintain your current lifestyle!");
    } else if (bmi < 30) {
        print("Category: Overweight");
        print("Advice: Consider losing weight through diet and exercise.");
    } else {
        print("Category: Obese");
        print("Advice: Consult with a healthcare provider.");
    }
}

main();
```

## What You've Learned

Congratulations! You now understand:

✅ **What conditional logic is** and why it's essential for programming  
✅ **How to use if statements** to make decisions in your programs  
✅ **How to use if/else statements** to handle two different cases  
✅ **How to use else if** for multiple conditions  
✅ **Boolean expressions** and comparison operators  
✅ **Logical operators** (&&, ||, !) to combine conditions  
✅ **Nested if statements** for complex decision trees  
✅ **Best practices** for writing clear conditional logic  
✅ **Common mistakes** to avoid when writing conditions  

## Next Steps

You're now ready to move on to Tutorial 5: User Input and Interaction, where you'll learn how to:
- Create fully interactive programs that respond to user input
- Combine conditional logic with user input for dynamic behavior
- Validate and handle different types of user input
- Create engaging, responsive programs that adapt to user choices

## Key Terms

- **Conditional Logic**: Programming logic that makes decisions based on conditions
- **If Statement**: A statement that executes code only if a condition is true
- **Else Statement**: A statement that executes code when the if condition is false
- **Else If**: A statement that checks additional conditions when the first if is false
- **Boolean Expression**: An expression that evaluates to either true or false
- **Comparison Operators**: Operators that compare values (==, !=, <, >, <=, >=)
- **Logical Operators**: Operators that combine boolean expressions (&&, ||, !)
- **Nested If**: An if statement inside another if statement
- **Boolean Variable**: A variable that stores either true or false

## Practice Exercises

Try these exercises to reinforce your understanding:

1. **Age Category Classifier**: Create a program that classifies people into age categories (child, teenager, adult, senior)
2. **Grade Point Calculator**: Calculate GPA and provide academic standing (Dean's List, Good Standing, Probation)
3. **Password Strength Checker**: Check if a password meets certain criteria (length, contains numbers, etc.)
4. **Shipping Cost Calculator**: Calculate shipping cost based on weight, distance, and delivery speed
5. **Movie Ticket Pricing**: Calculate movie ticket prices based on age, time of day, and day of week

Remember: Conditional logic is the foundation of intelligent programs. Practice with different scenarios and gradually build up to more complex decision-making patterns.

Happy coding! 🚀