# Teach Programming Language

[![Python 3.8+](https://img.shields.io/badge/python-3.8+-blue.svg)](https://www.python.org/downloads/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Development Status](https://img.shields.io/badge/status-alpha-orange.svg)](https://github.com/githubnext/continuous-ai-swarm)

Teach is a simple programming language designed specifically for educational purposes. It aims to introduce programming concepts in an easy-to-understand manner, making it perfect for beginners taking their first steps into programming.

## 🎯 Project Purpose

Teach serves as an educational bridge between visual programming tools and traditional programming languages. It provides:

- **Beginner-Friendly Syntax**: Clean, readable code that focuses on concepts rather than complex syntax
- **Educational Error Messages**: Clear, helpful error messages that guide learning
- **Interactive Learning**: REPL environment for experimentation and immediate feedback
- **Comprehensive Documentation**: Step-by-step guides and examples for learners

## ✨ Key Features

### Core Language Features
- **Variables**: Store and manipulate data with simple syntax
- **Functions**: Organize code into reusable, testable blocks
- **Control Structures**: Conditional statements and loops for program flow
- **Data Types**: Numbers, strings, booleans, and arrays
- **Input/Output**: Interactive programs that communicate with users

### Educational Tools
- **Interactive REPL**: Experiment with code in real-time
- **Debug Mode**: Visualize tokens and AST for learning language internals
- **Clear Error Messages**: Helpful guidance when things go wrong
- **Comprehensive Examples**: Learn through practical, well-commented programs

## 🚀 Installation

### Quick Start
```bash
# Clone the repository
git clone https://github.com/githubnext/continuous-ai-swarm.git
cd continuous-ai-swarm

# Install in development mode
pip install -e .
```

### For Development
```bash
# Install with development dependencies
pip install -e ".[dev]"

# Run code quality checks
black teach/ tests/
ruff check teach/ tests/
mypy teach/
```

## 📖 Usage

### Interactive REPL
Start the interactive interpreter:
```bash
teach
```

### Run a Program
Execute a Teach program file:
```bash
teach examples/hello.teach
```

### Debug Mode
See tokens and AST during execution:
```bash
teach --debug examples/calculator.teach
```

## 💡 Example Programs

### Hello World
```teach
// Simple greeting program
function main() {
    print("Hello, World!");
    print("Welcome to Teach!");
}
main();
```

### Interactive Calculator
```teach
// Basic calculator with user input
function add(a, b) {
    return a + b;
}

function main() {
    let x = input("Enter first number: ");
    let y = input("Enter second number: ");
    let result = add(x, y);
    print("Result: " + result);
}
main();
```

### Array Processing
```teach
// Find the maximum value in an array
function findMax(numbers) {
    let max = numbers[0];
    for (let i = 1; i < len(numbers); i = i + 1) {
        if (numbers[i] > max) {
            max = numbers[i];
        }
    }
    return max;
}

function main() {
    let scores = [85, 92, 78, 96, 88];
    let highest = findMax(scores);
    print("Highest score: " + highest);
}
main();
```

## 📚 Learning Resources

- **[Language Specification](docs/language-specification.md)** - Complete language reference
- **[Examples](examples/)** - Sample programs demonstrating key concepts
- **[Contributing Guide](CONTRIBUTING.md)** - Development setup and guidelines

## 🏗️ Project Structure

```
teach/
├── teach/              # Main interpreter package
│   ├── lexer.py        # Tokenizes source code
│   ├── parser.py       # Builds Abstract Syntax Tree
│   ├── interpreter.py  # Executes the program
│   └── cli.py          # Command-line interface
├── examples/           # Sample programs
├── tests/              # Test suite
├── docs/               # Documentation
└── benchmarks/         # Performance tests
```

## 🎯 Educational Focus

Teach is designed with education in mind:

- **Age-Appropriate**: Suitable for middle school through high school students
- **Scaffolded Learning**: Progressive complexity from basic concepts to advanced topics
- **Error Learning**: Mistakes become learning opportunities with helpful error messages
- **Real-World Relevance**: Examples connect to students' interests and experiences

## 🔧 Development Status

### ✅ **Completed Features**
- Complete interpreter with lexer, parser, and evaluation engine
- Interactive REPL with debugging capabilities
- Comprehensive language specification
- Command-line interface with multiple execution modes
- Core language features: variables, functions, control flow, arrays
- Built-in functions: print, input, len, str, int, float
- Educational error handling and reporting
- Development tooling: testing, linting, type checking

### 🔄 **In Progress**
- Enhanced standard library functions (mathematical, string, array operations)
- Comprehensive test coverage expansion
- Educational documentation and tutorial creation
- Improved error handling with educational messages

### 📋 **Planned Features**
- Package distribution via PyPI
- Advanced educational features for classroom use
- Performance optimizations
- Community contribution framework
- IDE integration and syntax highlighting

## 🤝 Contributing

We welcome contributions! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for:

- Development environment setup
- Code style guidelines
- Testing procedures
- Pull request process

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🌟 Educational Philosophy

Teach embodies these educational principles:

- **Constructivist Learning**: Students build knowledge through hands-on coding
- **Scaffolded Support**: Gradual complexity increase with proper foundation
- **Growth Mindset**: Errors are learning opportunities, not failures
- **Authentic Assessment**: Real programs that solve meaningful problems

## Natural Language Actions

This repo uses GitHub Natural Language Actions.

```bash
gh extension install githubnext/gh-nlact
gh nlact compile
```

Or with parallel checkout of `gh-nlact`:

```bash
../gh-nlact/gh-nlact compile && git add .github/ && git commit -a -m "update files" && git push origin main
```

After you push your swarm will start running.