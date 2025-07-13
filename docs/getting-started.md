---
layout: default
title: "Getting Started"
description: "Learn how to install and start using the Teach programming language"
---

# Getting Started with Teach

Welcome to your programming journey! This guide will help you install Teach and write your first program.

## Installation

### Quick Install (Recommended)

**Linux/macOS:**
```bash
curl -fsSL https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.sh | bash
```

**Windows PowerShell:**
```powershell
iwr https://raw.githubusercontent.com/githubnext/dsyme-swarm2/main/scripts/install.ps1 -useb | iex
```

### Package Managers

**Homebrew (macOS/Linux):**
```bash
brew install teach
```

**Chocolatey (Windows):**
```powershell
choco install teach
```

For more installation options, see the [complete installation guide](installation/).

## Verify Installation

After installation, verify that Teach is working:

```bash
teach --help
```

You should see output showing the available commands and options.

## Your First Program

Let's write your first Teach program! Create a file called `hello.teach`:

```teach
// This is a simple program that prints "Hello, World!" to the console
function main() {
    print("Hello, World!");
}
main(); // Call the main function to execute the program
```

Run your program:

```bash
teach hello.teach
```

You should see:
```
Hello, World!
```

Congratulations! You've just written and run your first Teach program.

## Interactive Mode

Teach includes an interactive REPL (Read-Eval-Print Loop) where you can experiment with code immediately:

```bash
teach --interactive
```

This opens an interactive prompt where you can type Teach code and see results immediately:

```
Teach Interactive Mode
Type 'exit' to quit
> print("Hello from REPL!")
Hello from REPL!
> let x = 42
> print(x)
42
> exit
```

## Basic Program Structure

A Teach program consists of:

1. **Comments** - Lines starting with `//` are ignored
2. **Functions** - Blocks of code that perform specific tasks
3. **Function calls** - Instructions to execute functions
4. **Statements** - Individual instructions that end with `;`

Here's a simple example:

```teach
// This function calculates the area of a rectangle
function calculateArea(length, width) {
    return length * width;
}

// This is the main function that runs our program
function main() {
    let length = 10;
    let width = 5;
    let area = calculateArea(length, width);
    print("The area is: " + toString(area));
}

main(); // Start the program
```

## Common Commands

- `teach filename.teach` - Run a program file
- `teach --interactive` - Start interactive mode
- `teach --help` - Show help information
- `teach --version` - Show version information

## Next Steps

Now that you have Teach installed and running, you're ready to start learning! Here are some suggested next steps:

1. **[Complete Tutorial 1](tutorials/getting-started/)** - Learn the basics of programming
2. **[Explore Examples](examples/)** - See what you can build with Teach
3. **[Language Reference](reference/)** - Understand all language features

## Getting Help

If you run into problems:

- Check the [installation guide](installation/) for troubleshooting
- Visit the [GitHub repository](https://github.com/githubnext/dsyme-swarm2) for support
- Use `teach --help` for command-line help

---

Ready to dive deeper? Start with [Tutorial 1: Getting Started](tutorials/getting-started/) to learn the fundamentals of programming with Teach!