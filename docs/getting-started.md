---
layout: default
title: "Getting Started"
description: "Learn how to install and start using the Teach programming language"
---

# Getting Started with Teach

Welcome to your programming journey! This guide will help you install Teach and write your first program.

<div class="callout info">
<strong>🚀 Quick Start:</strong> Want to jump right in? Follow the installation steps below, then run your first program in less than 5 minutes!
</div>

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

<div class="interactive-example">
<h4>🎯 Try This Example</h4>

```teach
// This is a simple program that prints "Hello, World!" to the console
function main() {
    print("Hello, World!");
}
main(); // Call the main function to execute the program
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>Hello, World!</pre>
</div>

<button class="try-it-button" onclick="alert('💡 To run this code: 1) Save it as hello.teach 2) Run: teach hello.teach')">
    🚀 How to Run This Code
</button>
</div>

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

<div class="next-steps">
  <a href="tutorials/getting-started/" class="btn btn-primary">📚 Start Tutorial 1</a>
  <a href="examples/" class="btn btn-secondary">🎯 Explore Examples</a>
  <a href="reference/" class="btn btn-tertiary">📖 Language Reference</a>
</div>

<div class="callout warning">
<strong>⚡ Learning Tip:</strong> The best way to learn programming is by doing! Start with Tutorial 1 and work through the exercises. Don't worry about making mistakes - that's how we learn!
</div>

## Getting Help

If you run into problems:

- Check the [installation guide](installation/) for troubleshooting
- Visit the [GitHub repository](https://github.com/githubnext/dsyme-swarm2) for support
- Use `teach --help` for command-line help

---

Ready to dive deeper? Start with [Tutorial 1: Getting Started](tutorials/getting-started/) to learn the fundamentals of programming with Teach!