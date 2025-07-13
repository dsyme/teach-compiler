# Getting Started with Teach

Welcome to Teach - the programming language designed specifically for education! This guide will help you get up and running with Teach in just a few minutes.

## What is Teach?

Teach is a beginner-friendly programming language created specifically for educational environments. It features:

- **Clear, readable syntax** that focuses on concepts over complexity
- **Educational keywords** like `say`, `ask`, and `if/then/else`
- **Immediate feedback** through an interactive environment
- **Built-in educational features** designed for learning

## Installation

### Quick Installation

**Windows:**
```cmd
# Download and run the installer
curl -O https://github.com/githubnext/dsyme-swarm2/releases/latest/download/teach-installer.exe
teach-installer.exe
```

**macOS:**
```bash
# Install via Homebrew
brew install teach-lang
```

**Linux:**
```bash
# Install via package manager
sudo apt install teach-lang
```

### Verify Installation

After installation, verify Teach is working:

```bash
teach --version
```

You should see output like:
```
Teach Programming Language v1.0.0
```

## Your First Program

Let's start with the traditional "Hello, World!" program:

### 1. Create a new file
Create a file called `hello.teach`:

```teach
say "Hello, World!"
```

### 2. Run the program
```bash
teach hello.teach
```

**Output:**
```
Hello, World!
```

Congratulations! You've just run your first Teach program.

## Interactive Mode (REPL)

Teach includes an interactive mode perfect for experimentation:

```bash
teach
```

This starts the Teach REPL where you can type commands and see immediate results:

```
Teach> say "Hello!"
Hello!

Teach> let name = "Alice"
Teach> say "Hello, " + name + "!"
Hello, Alice!
```

Type `exit` to leave the REPL.

## Core Concepts

### Variables

Variables store information that can be used later:

```teach
let name = "Alice"
let age = 12
let height = 5.2
```

### Output

Use `say` to display information:

```teach
say "Welcome to Teach!"
say "Your name is " + name
say "You are " + age + " years old"
```

### Input

Use `ask` to get information from the user:

```teach
let username = ask "What is your name?"
say "Nice to meet you, " + username + "!"
```

### Making Decisions

Use `if/then/else` to make decisions:

```teach
let age = ask "How old are you?"

if age >= 13 then
    say "You are a teenager!"
else if age >= 6 then
    say "You are a kid!"
else
    say "You are very young!"
end
```

### Functions

Create reusable code with functions:

```teach
function greet(name)
    say "Hello, " + name + "!"
end

greet("Alice")
greet("Bob")
```

## Examples to Try

### Example 1: Personal Information
```teach
let name = ask "What is your name?"
let age = ask "How old are you?"
let favorite_color = ask "What is your favorite color?"

say "Hi " + name + "!"
say "You are " + age + " years old."
say "Your favorite color is " + favorite_color + "."
```

### Example 2: Simple Calculator
```teach
let num1 = ask "Enter first number:"
let num2 = ask "Enter second number:"
let operation = ask "Enter operation (+, -, *, /):"

if operation == "+" then
    say "Result: " + (num1 + num2)
else if operation == "-" then
    say "Result: " + (num1 - num2)
else if operation == "*" then
    say "Result: " + (num1 * num2)
else if operation == "/" then
    say "Result: " + (num1 / num2)
else
    say "Unknown operation!"
end
```

### Example 3: Number Guessing Game
```teach
let secret_number = 7
let guess = ask "Guess a number between 1 and 10:"

if guess == secret_number then
    say "Congratulations! You guessed it!"
else if guess < secret_number then
    say "Too low! The number was " + secret_number
else
    say "Too high! The number was " + secret_number
end
```

## Next Steps

Now that you're familiar with Teach basics, here are some great next steps:

### 1. Explore the Tutorial Series
- [Tutorial 1: Getting Started](../../tutorials/01-getting-started/README.md)
- [Tutorial 2: Variables and Data](../../tutorials/02-variables-and-data/README.md)
- [Tutorial 3: Functions](../../tutorials/03-functions/README.md)

### 2. Try More Examples
- Check out the [examples directory](../../examples/)
- Work through the [interactive tutorials](../../docs/interactive-examples.md)

### 3. Join the Community
- [GitHub Repository](https://github.com/githubnext/dsyme-swarm2)
- [Discord Community](https://discord.gg/teach-lang)
- [Educational Resources](../../instructor-resources/)

### 4. For Educators
- [Instructor Guide](../../instructor-resources/instructor-guide.md)
- [Lesson Plans](../../instructor-resources/lesson-plans/)
- [Assessment Tools](../../instructor-resources/assessment/)

## Common Issues and Solutions

### Problem: "teach: command not found"
**Solution**: Make sure Teach is properly installed and in your PATH. Try reinstalling or check your system's PATH environment variable.

### Problem: Syntax errors in programs
**Solution**: Check for common issues like:
- Missing `end` statements after `if` blocks
- Incorrect quotation marks around strings
- Typos in keywords (`say` not `print`)

### Problem: Programs not running
**Solution**: 
- Make sure your file has a `.teach` extension
- Check that you're running `teach filename.teach`
- Verify the file exists in the current directory

## Getting Help

- **Documentation**: Check the [docs directory](../../docs/) for comprehensive guides
- **Examples**: Look at working examples in the [examples directory](../../examples/)
- **Community**: Ask questions in our [Discord community](https://discord.gg/teach-lang)
- **Issues**: Report bugs or issues on [GitHub](https://github.com/githubnext/dsyme-swarm2/issues)

---

**Ready to learn more?** Check out our [Tutorial Series](../../tutorials/) or explore the [Interactive Examples](../../docs/interactive-examples.md) to deepen your understanding of Teach!

> AI-generated content by [Agentic Coder 1 (Mork)](https://github.com/githubnext/dsyme-swarm2/actions/runs/16254402598) may contain mistakes.