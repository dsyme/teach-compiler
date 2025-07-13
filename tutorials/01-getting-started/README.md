# Tutorial 1: Getting Started with Teach

## Overview

Welcome to the Teach programming language! This tutorial will introduce you to programming and help you write your first programs using Teach. By the end of this tutorial, you'll understand what programming is, know how to use the Teach language, and be able to write and run simple programs.

Programming is like giving instructions to a computer. Just like following a recipe to bake a cake or directions to reach a destination, programming involves writing step-by-step instructions that a computer can follow to solve problems or perform tasks.

## Learning Objectives

By completing this tutorial, you will be able to:

- Understand what programming is and why it's useful
- Install and run the Teach programming language on your computer
- Understand the basic structure of a Teach program
- Write and run your first "Hello, World!" program
- Use the interactive REPL (Read-Eval-Print Loop) for experimenting
- Understand basic Teach syntax including functions and print statements
- Create simple programs that display text

## What is Programming?

Programming is the process of creating a set of instructions to tell a computer how to perform a task. Think of it like:

- **Writing a recipe**: You list ingredients and step-by-step instructions
- **Giving directions**: You tell someone how to get from point A to point B
- **Creating a manual**: You explain how to assemble furniture

When you program, you're essentially communicating with a computer using a special language that both you and the computer can understand.

### Why Learn Programming?

Programming helps you:
- **Solve problems** systematically and logically
- **Automate repetitive tasks** to save time
- **Create useful tools** and applications
- **Think analytically** and break down complex problems
- **Express creativity** through code

## About the Teach Language

Teach is designed specifically for learning programming. It has several features that make it perfect for beginners:

- **Simple syntax**: Easy to read and write
- **Clear error messages**: When something goes wrong, Teach tells you what happened and how to fix it
- **Interactive mode**: You can try out code immediately without writing full programs
- **Educational focus**: Every feature is designed to help you learn programming concepts

### What Makes Teach Special?

1. **Beginner-friendly**: No complex setup or configuration needed
2. **Immediate feedback**: See results instantly when you run your code
3. **Helpful errors**: Error messages guide you toward solutions
4. **Real programming**: Despite being simple, Teach teaches real programming concepts

## Installation and Setup

Before we can start programming, we need to install Teach on your computer.

### Quick Installation

**For Windows:**
1. Open PowerShell as Administrator
2. Run: `iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex`

**For macOS/Linux:**
1. Open Terminal
2. Run: `curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash`

### Alternative Installation Methods

**Using Package Managers:**

- **Homebrew (macOS/Linux)**: `brew install teach`
- **Chocolatey (Windows)**: `choco install teach`

**Manual Installation:**
1. Go to [GitHub Releases](https://github.com/githubnext/dsyme-swarm2/releases)
2. Download the appropriate file for your operating system
3. Extract and follow the installation instructions

### Verify Installation

After installation, open your terminal or command prompt and type:

```bash
teach --help
```

You should see information about how to use Teach. If you get an error, revisit the installation steps or check the troubleshooting section.

## Your First Teach Program

Let's start with the traditional "Hello, World!" program. This is often the first program people write when learning a new programming language.

### Understanding the Program Structure

Here's your first Teach program:

```teach
// Your first program in Teach!
// This program prints "Hello, World!" to the screen

function main() {
    print("Hello, World!");
}

main();
```

Let's break this down line by line:

1. `// Your first program in Teach!` - This is a **comment**. Comments are notes for humans reading the code. The computer ignores everything after `//`
2. `function main() {` - This creates a **function** named `main`. Functions are blocks of code that perform specific tasks
3. `print("Hello, World!");` - This tells the computer to display the text "Hello, World!" on the screen
4. `}` - This closes the function
5. `main();` - This **calls** (runs) the function we just created

### Key Programming Concepts

**Comments**: Use `//` to add explanations to your code. Good programmers write comments to help others (and their future selves) understand what the code does.

**Functions**: Think of functions as mini-programs within your program. They group related instructions together and can be reused.

**Strings**: Text in programming is called a "string." Strings are always enclosed in double quotes (`"like this"`).

**Statements**: Each instruction ends with a semicolon (`;`). This tells Teach where one instruction ends and the next begins.

### Running Your Program

1. Create a new file called `hello.teach`
2. Copy the program above into the file
3. Save the file
4. Open your terminal/command prompt
5. Navigate to where you saved the file
6. Run: `teach hello.teach`

You should see `Hello, World!` printed to your screen. Congratulations! You've just run your first program!

## Interactive Mode (REPL)

Teach has an interactive mode called a REPL (Read-Eval-Print Loop). This lets you try out code immediately without creating files.

### Starting Interactive Mode

Type this in your terminal:

```bash
teach --interactive
```

You'll see a prompt that looks like this:
```
Teach> 
```

### Trying It Out

Now you can type Teach code and see results immediately:

```teach
Teach> print("Hello from REPL!")
Hello from REPL!
Teach> print("I can do math too: " + toString(2 + 3))
I can do math too: 5
Teach> 
```

### When to Use Interactive Mode

- **Experimenting**: Try out new ideas quickly
- **Learning**: Test code snippets from tutorials
- **Debugging**: Figure out why something isn't working
- **Calculator**: Perform quick calculations

To exit interactive mode, type `exit` or press Ctrl+C.

## Basic Syntax Rules

Every programming language has rules about how to write code. Here are Teach's basic rules:

### 1. Case Sensitivity
Teach cares about capital and lowercase letters:
- `print` is different from `Print`
- `myVariable` is different from `myvariable`
- Always use lowercase for built-in functions like `print`

### 2. Semicolons
Most statements end with a semicolon:
```teach
print("This statement ends with a semicolon");
```

### 3. Quotes for Text
Text (strings) must be in double quotes:
```teach
print("Correct");
print(Incorrect);  // This will cause an error
```

### 4. Curly Braces for Blocks
Code blocks (like function bodies) use curly braces:
```teach
function myFunction() {
    // Code goes here
}
```

### 5. Comments
Use `//` for comments:
```teach
// This is a comment
print("This is code");  // This is also a comment
```

## Examples

Here are some basic examples to help you get started with Teach:

### Example 1: Hello, World!
```teach
// Your first program in Teach!
function main() {
    print("Hello, World!");
}

main();
```

### Example 2: Multiple Print Statements
```teach
// A program that prints multiple lines
function showMessages() {
    print("Welcome to Teach!");
    print("This is your second line.");
    print("Programming is fun!");
}

showMessages();
```

### Example 3: Simple Comments
```teach
// This is a comment - it helps explain your code
function example() {
    print("This line will be executed");  // This is also a comment
    // print("This line is commented out and won't run");
}

example();
```

## Your Second Program: Personalized Greeting

Let's create a slightly more complex program:

```teach
// A program that greets someone by name
function greetPerson() {
    print("Hello, Alice!");
    print("Welcome to programming!");
    print("I hope you enjoy learning Teach.");
}

greetPerson();
```

This program:
1. Defines a function called `greetPerson`
2. Has three print statements inside the function
3. Calls the function to run the code

Try changing "Alice" to your own name and run the program!

## Exercises

Now it's time to practice what you've learned. Try these exercises:

### Exercise 1: Modify the Greeting
Take the "Hello, World!" program and change it to print your name instead.

### Exercise 2: Multiple Messages
Create a program that prints three different messages. Each message should be on its own line.

### Exercise 3: Create Your Own Function
Write a program with a function called `introduction` that prints information about yourself (name, age, favorite hobby, etc.).

### Exercise 4: Use Interactive Mode
Open interactive mode and try printing different messages. Experiment with printing numbers and text.

### Exercise 5: Comments Practice
Take any program from the examples and add helpful comments explaining what each line does.

## Examples

This tutorial includes several example programs to help you practice:

### Basic Examples
- **hello-world.teach**: The classic first program that prints "Hello, World!"
- **personalized-greeting.teach**: A program that greets someone by name
- **multiple-messages.teach**: Demonstrates printing multiple lines of text

### Exercise Solutions
Complete solutions to all exercises are provided in the `solutions/` directory:
- **exercise-01-solution.teach**: Modified greeting program with your name
- **exercise-02-solution.teach**: Program that prints three different messages
- **exercise-03-solution.teach**: Function that prints information about yourself
- **exercise-05-solution.teach**: Example with helpful comments
- **exercise-06-solution.teach**: Practice fixing common syntax errors
- **exercise-07-solution.teach**: Creative writing with code

### Interactive Examples
These examples work great in interactive mode:
- Try different print statements
- Experiment with creating your own functions
- Test out syntax rules and see what happens

You can find all example files in the `examples/` directory and run them with:
```bash
teach examples/hello-world.teach
```

## Common Beginner Mistakes

Here are some mistakes new programmers often make and how to avoid them:

### 1. Forgetting Semicolons
```teach
// Wrong:
print("Hello")

// Correct:
print("Hello");
```

### 2. Wrong Quote Types
```teach
// Wrong:
print('Hello');

// Correct:
print("Hello");
```

### 3. Mismatched Braces
```teach
// Wrong:
function test() {
    print("Hello");
// Missing closing brace

// Correct:
function test() {
    print("Hello");
}
```

### 4. Case Sensitivity Issues
```teach
// Wrong:
Print("Hello");

// Correct:
print("Hello");
```

### 5. Forgetting to Call Functions
```teach
// Wrong (defines function but doesn't run it):
function sayHello() {
    print("Hello");
}

// Correct (defines AND calls the function):
function sayHello() {
    print("Hello");
}
sayHello();
```

## What You've Learned

Congratulations! You've completed your first programming tutorial. Here's what you now know:

✅ **What programming is** and why it's useful  
✅ **How to install** and run Teach  
✅ **Basic program structure** with functions  
✅ **How to use** the `print` function  
✅ **How to write comments** to document your code  
✅ **How to use interactive mode** for experimentation  
✅ **Basic syntax rules** of the Teach language  

## Next Steps

You're now ready to move on to Tutorial 2: Variables and Data, where you'll learn how to:
- Store information in variables
- Work with different types of data (numbers, text, true/false values)
- Perform basic calculations
- Make your programs more dynamic and interesting

## Getting Help

If you run into problems:

1. **Read error messages carefully** - Teach provides helpful error messages that often tell you exactly what's wrong
2. **Check the examples** - Look at the working programs in the `examples/` directory
3. **Try interactive mode** - Use the REPL to test small pieces of code
4. **Review this tutorial** - Sometimes a second reading helps things click
5. **Ask for help** - Don't be afraid to ask teachers, friends, or online communities

## Key Terms

- **Program**: A set of instructions for a computer
- **Function**: A named block of code that performs a specific task
- **Statement**: A single instruction in a program
- **Comment**: Text in code that explains what the code does (ignored by computer)
- **String**: Text data enclosed in double quotes
- **REPL**: Interactive mode where you can try code immediately
- **Syntax**: The rules for how to write code in a programming language

Remember: Programming is a skill that improves with practice. Don't worry if everything doesn't make perfect sense immediately. Keep experimenting, and you'll get more comfortable with each program you write!

Happy programming! 🎉