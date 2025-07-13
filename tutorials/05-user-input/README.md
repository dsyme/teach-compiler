# Tutorial 5: User Input and Interaction

## Overview
Welcome to Tutorial 5! This is where your programs come alive! In this tutorial, you'll learn how to create truly interactive programs that can talk with users, ask questions, and respond based on what users tell them.

## Learning Objectives
By the end of this tutorial, you will be able to:
- Use the `input()` function to get information from users
- Create interactive programs that respond to user choices
- Combine user input with variables, functions, and conditional logic
- Handle different types of input (text and numbers)
- Create engaging, personalized experiences for users
- Validate user input to make your programs more robust

## Prerequisites
- Tutorial 1: Getting Started with Teach
- Tutorial 2: Variables and Data
- Tutorial 3: Functions
- Tutorial 4: Making Decisions with If/Else
- Understanding of variables, functions, and conditional logic

## What is User Input?

User input is how programs get information from the people using them. Instead of having all the data hard-coded in your program, you can ask users to provide it when the program runs.

### Real-World Analogy
Think about using an ATM:
- The ATM **asks** for your PIN (input)
- You **type** your PIN (user provides input)
- The ATM **responds** based on what you entered (program processes input)
- If correct, it shows your account; if wrong, it asks again

In programming, user input makes your programs dynamic and personalized!

### Why User Input Matters
- **Personalization**: Programs can adapt to each user
- **Interactivity**: Users feel engaged and involved
- **Flexibility**: Same program can handle different scenarios
- **Real-World Relevance**: Most useful programs interact with users

## The input() Function

The `input()` function is your gateway to interactive programming. It pauses your program, waits for the user to type something, and then returns what they typed as text.

### Basic Syntax
```teach
let userResponse = input("Your prompt message here: ");
```

### Your First Interactive Program
```teach
function main() {
    let name = input("What is your name? ");
    print("Hello, " + name + "!");
}

main();
```

When you run this:
1. The program displays "What is your name? "
2. It waits for you to type something and press Enter
3. Whatever you type gets stored in the `name` variable
4. The program continues and greets you personally

### Interactive Example
```teach
function main() {
    let favoriteColor = input("What's your favorite color? ");
    let favoriteFood = input("What's your favorite food? ");
    
    print("Wow! " + favoriteColor + " is a beautiful color!");
    print("And " + favoriteFood + " sounds delicious!");
    print("Thanks for sharing, it's nice to get to know you!");
}

main();
```

## Input With and Without Prompts

You can use `input()` in two ways:

### With a Prompt (Recommended)
```teach
function main() {
    // The prompt helps users understand what to enter
    let city = input("Which city do you live in? ");
    print("You live in " + city + ". That's awesome!");
}

main();
```

### Without a Prompt
```teach
function main() {
    print("Please enter your age:");
    let age = input("");  // Empty string means no prompt
    print("You are " + age + " years old.");
}

main();
```

**Best Practice**: Always use clear prompts to help users understand what you're asking for!

## Getting Numbers from Users

The `input()` function always returns text (a string), even if the user types numbers. To use numbers in calculations, you need to convert them using `toNumber()`.

### Converting Text to Numbers
```teach
function main() {
    let ageText = input("How old are you? ");
    let age = toNumber(ageText);
    
    let nextYear = age + 1;
    
    print("You are " + toString(age) + " years old.");
    print("Next year you'll be " + toString(nextYear) + "!");
}

main();
```

### Shortcut: Convert in One Line
```teach
function main() {
    let age = toNumber(input("How old are you? "));
    let yearsUntil21 = 21 - age;
    
    if (yearsUntil21 > 0) {
        print("You have " + toString(yearsUntil21) + " years until you turn 21!");
    } else {
        print("You're already 21 or older!");
    }
}

main();
```

### Simple Calculator
```teach
function main() {
    let num1 = toNumber(input("Enter the first number: "));
    let num2 = toNumber(input("Enter the second number: "));
    
    let sum = num1 + num2;
    let difference = num1 - num2;
    let product = num1 * num2;
    
    print("Sum: " + toString(sum));
    print("Difference: " + toString(difference));
    print("Product: " + toString(product));
    
    if (num2 != 0) {
        let quotient = num1 / num2;
        print("Quotient: " + toString(quotient));
    } else {
        print("Cannot divide by zero!");
    }
}

main();
```

## Combining Input with Conditional Logic

The real magic happens when you combine user input with if/else statements to create programs that respond differently based on what users tell you.

### Simple Decision Making
```teach
function main() {
    let weather = input("Is it sunny today? (yes/no) ");
    
    if (weather == "yes") {
        print("Great! It's a perfect day for outdoor activities.");
        
        let activity = input("Would you like to go for a walk or have a picnic? ");
        
        if (activity == "walk") {
            print("A walk sounds wonderful! Don't forget sunscreen.");
        } else if (activity == "picnic") {
            print("A picnic is a great idea! Pack some snacks.");
        } else {
            print("Whatever you choose, enjoy the sunshine!");
        }
    } else {
        print("That's okay! There are lots of fun indoor activities.");
        
        let indoorActivity = input("Would you like to read, play games, or cook? ");
        
        if (indoorActivity == "read") {
            print("Reading is a great way to spend time! Enjoy your book.");
        } else if (indoorActivity == "play games") {
            print("Games are fun! Have a great time playing.");
        } else if (indoorActivity == "cook") {
            print("Cooking is creative and delicious! What will you make?");
        } else {
            print("Whatever you choose, have a wonderful day!");
        }
    }
}

main();
```

### Age-Based Recommendations
```teach
function main() {
    let name = input("What's your name? ");
    let age = toNumber(input("How old are you? "));
    
    print("Nice to meet you, " + name + "!");
    
    if (age < 13) {
        print("You're still young! Here are some fun activities:");
        print("- Play with toys or games");
        print("- Draw pictures or color");
        print("- Go to the playground");
    } else if (age < 18) {
        print("You're a teenager! Here are some great activities:");
        print("- Hang out with friends");
        print("- Learn a new hobby");
        print("- Start thinking about your future");
    } else if (age < 65) {
        print("You're an adult! Here are some suggestions:");
        print("- Focus on your career");
        print("- Travel and explore");
        print("- Build meaningful relationships");
    } else {
        print("You have lots of life experience! Consider:");
        print("- Sharing your wisdom with others");
        print("- Enjoying your hobbies");
        print("- Spending time with family");
    }
}

main();
```

## Interactive Quiz Programs

Quizzes are a fun way to practice user input and conditional logic!

### Simple Knowledge Quiz
```teach
function main() {
    print("Welcome to the Geography Quiz!");
    print("Let's see how much you know about world capitals.");
    print("");
    
    let score = 0;
    
    // Question 1
    let answer1 = input("What is the capital of France? ");
    if (answer1 == "Paris" || answer1 == "paris") {
        print("Correct! Paris is indeed the capital of France.");
        score = score + 1;
    } else {
        print("Sorry, the correct answer is Paris.");
    }
    print("");
    
    // Question 2
    let answer2 = input("What is the capital of Japan? ");
    if (answer2 == "Tokyo" || answer2 == "tokyo") {
        print("Excellent! Tokyo is the capital of Japan.");
        score = score + 1;
    } else {
        print("Not quite. The correct answer is Tokyo.");
    }
    print("");
    
    // Question 3
    let answer3 = input("What is the capital of Australia? ");
    if (answer3 == "Canberra" || answer3 == "canberra") {
        print("Great job! Many people think it's Sydney, but it's Canberra.");
        score = score + 1;
    } else {
        print("The correct answer is Canberra (not Sydney!).");
    }
    print("");
    
    // Show final score
    print("Quiz complete! You scored " + toString(score) + " out of 3.");
    
    if (score == 3) {
        print("Perfect score! You're a geography expert!");
    } else if (score == 2) {
        print("Great job! You know your capitals well.");
    } else if (score == 1) {
        print("Good effort! Keep studying geography.");
    } else {
        print("No worries! Geography is tricky. Keep learning!");
    }
}

main();
```

### Personality Quiz
```teach
function main() {
    print("Welcome to the 'What's Your Ideal Pet?' Quiz!");
    print("Answer these questions to find your perfect pet match.");
    print("");
    
    let points = 0;
    
    // Question 1
    let q1 = input("Do you prefer quiet (1) or active (2) pets? Enter 1 or 2: ");
    if (q1 == "1") {
        points = points + 1;
    } else if (q1 == "2") {
        points = points + 3;
    }
    
    // Question 2
    let q2 = input("How much space do you have? Small (1) or Large (2)? Enter 1 or 2: ");
    if (q2 == "1") {
        points = points + 1;
    } else if (q2 == "2") {
        points = points + 2;
    }
    
    // Question 3
    let q3 = input("Do you want a cuddly pet? Yes (1) or No (2)? Enter 1 or 2: ");
    if (q3 == "1") {
        points = points + 2;
    } else if (q3 == "2") {
        points = points + 1;
    }
    
    print("");
    print("Calculating your results...");
    print("");
    
    // Determine result based on points
    if (points <= 3) {
        print("Your ideal pet is: A FISH!");
        print("Fish are quiet, don't need much space, and are peaceful to watch.");
    } else if (points <= 5) {
        print("Your ideal pet is: A CAT!");
        print("Cats are independent, cuddly when they want to be, and perfect for smaller spaces.");
    } else {
        print("Your ideal pet is: A DOG!");
        print("Dogs are active, loving, and great companions for people with space and energy!");
    }
}

main();
```

## Validating User Input

Real-world programs need to handle unexpected input gracefully. Here are some techniques for validating what users enter.

### Basic Input Validation
```teach
function getValidAge() {
    let age = toNumber(input("Please enter your age (0-120): "));
    
    if (age < 0) {
        print("Age cannot be negative! Please try again.");
        return -1; // Invalid age marker
    } else if (age > 120) {
        print("That seems unlikely! Please enter a realistic age.");
        return -1; // Invalid age marker
    } else {
        return age;
    }
}

function main() {
    let age = getValidAge();
    
    if (age >= 0) {
        print("Thank you! You are " + toString(age) + " years old.");
        
        if (age >= 18) {
            print("You are an adult.");
        } else {
            print("You are a minor.");
        }
    } else {
        print("Unable to process age. Please run the program again.");
    }
}

main();
```

### Yes/No Validation
```teach
function getYesOrNo(question) {
    let answer = input(question + " (yes/no): ");
    
    if (answer == "yes" || answer == "y" || answer == "Yes" || answer == "Y") {
        return "yes";
    } else if (answer == "no" || answer == "n" || answer == "No" || answer == "N") {
        return "no";
    } else {
        print("Please answer 'yes' or 'no'.");
        return "invalid";
    }
}

function main() {
    let likes_pizza = getYesOrNo("Do you like pizza?");
    
    if (likes_pizza == "yes") {
        print("Great! Pizza is delicious!");
        
        let favorite_topping = input("What's your favorite topping? ");
        print(favorite_topping + " pizza sounds amazing!");
        
    } else if (likes_pizza == "no") {
        print("That's okay! Everyone has different tastes.");
        
        let favorite_food = input("What's your favorite food instead? ");
        print(favorite_food + " is a great choice!");
        
    } else {
        print("I didn't understand your answer, but that's okay!");
    }
}

main();
```

### Menu-Based Input
```teach
function showMenu() {
    print("=== Pizza Order System ===");
    print("1. Order a small pizza");
    print("2. Order a medium pizza");
    print("3. Order a large pizza");
    print("4. Exit");
    print("");
}

function main() {
    print("Welcome to Tony's Pizza!");
    print("");
    
    showMenu();
    let choice = input("Please enter your choice (1-4): ");
    
    if (choice == "1") {
        print("You chose a small pizza!");
        let topping = input("What topping would you like? ");
        print("One small " + topping + " pizza coming right up!");
        print("Total cost: $8.99");
        
    } else if (choice == "2") {
        print("You chose a medium pizza!");
        let topping = input("What topping would you like? ");
        print("One medium " + topping + " pizza coming right up!");
        print("Total cost: $12.99");
        
    } else if (choice == "3") {
        print("You chose a large pizza!");
        let topping = input("What topping would you like? ");
        print("One large " + topping + " pizza coming right up!");
        print("Total cost: $16.99");
        
    } else if (choice == "4") {
        print("Thanks for visiting Tony's Pizza! Come back soon!");
        
    } else {
        print("Sorry, that's not a valid choice.");
        print("Please run the program again and choose 1, 2, 3, or 4.");
    }
}

main();
```

## Mad Libs: Fun with Text Input

Mad Libs are a great way to practice string input and concatenation while having fun!

### Simple Mad Lib
```teach
function main() {
    print("Let's create a funny story together!");
    print("I'll ask you for some words, then we'll make a story.");
    print("");
    
    let adjective1 = input("Give me an adjective (describing word): ");
    let noun1 = input("Give me a noun (person, place, or thing): ");
    let verb1 = input("Give me a verb (action word): ");
    let adjective2 = input("Give me another adjective: ");
    let noun2 = input("Give me another noun: ");
    let number = input("Give me a number: ");
    
    print("");
    print("Here's your story:");
    print("");
    print("Once upon a time, there was a " + adjective1 + " " + noun1 + ".");
    print("Every day, it would " + verb1 + " around the " + adjective2 + " " + noun2 + ".");
    print("One day, it found " + number + " magical coins!");
    print("And they all lived " + adjective1 + "ly ever after.");
    print("");
    print("The end! That was a great story!");
}

main();
```

### Adventure Mad Lib
```teach
function main() {
    print("=== Create Your Adventure Story ===");
    print("");
    
    let hero = input("What's the hero's name? ");
    let superpower = input("What superpower do they have? ");
    let villain = input("Who is the villain? ");
    let place = input("Where does the adventure take place? ");
    let weapon = input("What magical weapon does the hero find? ");
    let emotion = input("Give me an emotion: ");
    
    print("");
    print("🌟 THE ADVENTURE OF " + hero + " 🌟");
    print("");
    print(hero + " was an ordinary person until they discovered they could " + superpower + "!");
    print("When the evil " + villain + " threatened " + place + ", " + hero + " knew they had to act.");
    print("");
    print("Armed with the legendary " + weapon + ", " + hero + " felt " + emotion + ".");
    print("After an epic battle, " + hero + " defeated " + villain + " and saved " + place + "!");
    print("");
    print("The people cheered, and " + hero + " became a legend!");
    print("What an amazing adventure!");
}

main();
```

## Common Patterns and Best Practices

### 1. Clear and Helpful Prompts
```teach
// Good - Clear and specific
let email = input("Enter your email address: ");

// Better - Even more helpful
let email = input("Enter your email address (example: user@email.com): ");

// Best - Includes format and purpose
let email = input("Please enter your email for the newsletter (format: user@domain.com): ");
```

### 2. Confirming Important Input
```teach
function main() {
    let name = input("Enter your full name: ");
    let email = input("Enter your email address: ");
    
    print("");
    print("Please confirm your information:");
    print("Name: " + name);
    print("Email: " + email);
    print("");
    
    let confirm = input("Is this correct? (yes/no): ");
    
    if (confirm == "yes") {
        print("Great! Your information has been saved.");
    } else {
        print("No problem! Please run the program again to re-enter your information.");
    }
}

main();
```

### 3. Providing Default Values
```teach
function main() {
    let name = input("Enter your name (or press Enter for 'Guest'): ");
    
    if (name == "") {
        name = "Guest";
    }
    
    print("Welcome, " + name + "!");
}

main();
```

### 4. Multiple-Step Input with Context
```teach
function createProfile() {
    print("=== Create Your Profile ===");
    print("Let's set up your account in just a few steps.");
    print("");
    
    print("Step 1 of 3: Basic Information");
    let name = input("Your name: ");
    let age = toNumber(input("Your age: "));
    
    print("");
    print("Step 2 of 3: Preferences");
    let favoriteColor = input("Your favorite color: ");
    let hobby = input("Your main hobby: ");
    
    print("");
    print("Step 3 of 3: Contact");
    let email = input("Your email: ");
    
    print("");
    print("=== Profile Complete! ===");
    print("Name: " + name);
    print("Age: " + toString(age));
    print("Favorite Color: " + favoriteColor);
    print("Hobby: " + hobby);
    print("Email: " + email);
    print("");
    print("Welcome to our community, " + name + "!");
}

function main() {
    createProfile();
}

main();
```

## Common Mistakes to Avoid

### 1. Not Converting Numbers
```teach
// Wrong - this will concatenate strings, not add numbers
let age = input("How old are you? ");
let nextYear = age + 1;  // This adds "1" to the end of the text!

// Correct - convert to number first
let age = toNumber(input("How old are you? "));
let nextYear = age + 1;  // This actually adds the numbers
```

### 2. Not Handling Case Sensitivity
```teach
// Fragile - only works if user types exactly "yes"
if (answer == "yes") {
    print("Great!");
}

// Better - handle multiple cases
if (answer == "yes" || answer == "Yes" || answer == "YES" || answer == "y") {
    print("Great!");
}
```

### 3. Forgetting Empty Input
```teach
// Dangerous - what if user just presses Enter?
let name = input("Enter your name: ");
print("Hello, " + name + "!");  // Prints "Hello, !"

// Better - check for empty input
let name = input("Enter your name: ");
if (name == "") {
    print("You didn't enter a name!");
} else {
    print("Hello, " + name + "!");
}
```

### 4. Not Providing Feedback
```teach
// Confusing - user doesn't know what happened
let password = input("Enter password: ");
// Program continues silently...

// Better - acknowledge the input
let password = input("Enter password: ");
print("Password received. Checking...");
if (password == "secret") {
    print("Access granted!");
} else {
    print("Access denied.");
}
```

## Practice Examples

### Example 1: Personal Information Collector
```teach
function main() {
    print("=== Personal Information Form ===");
    print("");
    
    let firstName = input("First name: ");
    let lastName = input("Last name: ");
    let age = toNumber(input("Age: "));
    let city = input("City where you live: ");
    let favoriteFood = input("Favorite food: ");
    
    print("");
    print("=== Your Information ===");
    print("Full name: " + firstName + " " + lastName);
    print("Age: " + toString(age) + " years old");
    print("Location: " + city);
    print("Favorite food: " + favoriteFood);
    
    if (age >= 18) {
        print("Status: Adult");
    } else {
        print("Status: Minor");
        let yearsTo18 = 18 - age;
        print("Years until 18: " + toString(yearsTo18));
    }
}

main();
```

### Example 2: Simple Restaurant Ordering System
```teach
function main() {
    print("🍔 Welcome to Bob's Burger Joint! 🍔");
    print("");
    
    let customerName = input("May I have your name for the order? ");
    print("Nice to meet you, " + customerName + "!");
    print("");
    
    print("Here's our menu:");
    print("1. Hamburger - $8.99");
    print("2. Cheeseburger - $9.99");
    print("3. Veggie Burger - $7.99");
    print("4. Chicken Burger - $10.99");
    print("");
    
    let choice = input("What would you like to order? (1-4): ");
    let burger = "";
    let price = "";
    
    if (choice == "1") {
        burger = "Hamburger";
        price = "$8.99";
    } else if (choice == "2") {
        burger = "Cheeseburger";
        price = "$9.99";
    } else if (choice == "3") {
        burger = "Veggie Burger";
        price = "$7.99";
    } else if (choice == "4") {
        burger = "Chicken Burger";
        price = "$10.99";
    } else {
        print("Sorry, that's not a valid menu item.");
        return;
    }
    
    print("Great choice! You ordered: " + burger);
    print("");
    
    let wantFries = input("Would you like to add fries for $2.99? (yes/no): ");
    if (wantFries == "yes") {
        print("Adding fries to your order!");
    }
    
    let drinkChoice = input("What drink would you like? (Coke, Sprite, Water): ");
    
    print("");
    print("=== ORDER SUMMARY ===");
    print("Customer: " + customerName);
    print("Burger: " + burger + " - " + price);
    
    if (wantFries == "yes") {
        print("Fries: $2.99");
    }
    
    print("Drink: " + drinkChoice);
    print("");
    print("Thank you for your order! It will be ready in 10 minutes.");
}

main();
```

## What You've Learned

Congratulations! You now understand:

✅ **How to use the input() function** to get information from users  
✅ **How to create interactive programs** that respond to user choices  
✅ **How to convert text input to numbers** using toNumber()  
✅ **How to combine user input with conditional logic** for dynamic behavior  
✅ **How to validate user input** to make programs more robust  
✅ **How to create quizzes and interactive experiences** that engage users  
✅ **Best practices for clear prompts** and helpful user interfaces  
✅ **Common mistakes to avoid** when working with user input  

## Next Steps

You're now ready to move on to Tutorial 6: Repetition with Loops, where you'll learn how to:
- Use while loops to repeat actions multiple times
- Create programs that keep asking for input until conditions are met
- Build more sophisticated interactive programs that don't end after one interaction
- Combine loops with user input for powerful, flexible programs

## Key Terms

- **User Input**: Information that users provide to a program while it's running
- **input() Function**: The function that gets text from users
- **Prompt**: The message shown to users to explain what input is expected
- **toNumber() Function**: Converts text containing numbers into actual numbers
- **Input Validation**: Checking that user input is correct and handling errors gracefully
- **Interactive Program**: A program that responds to and engages with user input
- **Default Value**: A value used when the user doesn't provide input
- **Menu System**: A structured way to present choices to users

## Practice Exercises

Try these exercises to reinforce your understanding:

1. **Personal Quiz**: Create a quiz about the user (favorite things, family, hobbies) and provide personalized responses
2. **Calculator**: Build a calculator that asks for two numbers and an operation, then shows the result
3. **Story Generator**: Create a program that asks for various words and builds a complete story
4. **Grade Calculator**: Ask for test scores and calculate the average grade with letter grade
5. **Restaurant Menu**: Create a full restaurant ordering system with multiple courses and options

Remember: User input is what transforms simple programs into interactive experiences. The key is clear communication, helpful prompts, and graceful handling of unexpected input.

Happy coding! 🚀