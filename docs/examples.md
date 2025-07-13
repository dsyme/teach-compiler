---
layout: default
title: "Examples"
description: "Explore practical examples of Teach programming language in action"
---

# Code Examples

Welcome to the Teach programming language examples gallery! These examples demonstrate practical applications and help you understand how to use Teach features in real-world scenarios.

<div class="callout info">
<strong>🎯 How to Use:</strong> Each example includes the complete code, explanation, and expected output. Click the copy button to copy code to your clipboard, then run it locally to see the results!
</div>

## 🚀 Quick Start Examples

### Hello World
The classic first program - simple but essential!

<div class="interactive-example">
<h4>🎯 Hello World Program</h4>

```teach
// A simple greeting program
function main() {
    print("Hello, World!");
    print("Welcome to Teach programming!");
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>Hello, World!
Welcome to Teach programming!</pre>
</div>

<button class="try-it-button" onclick="alert('💡 Save as hello.teach and run: teach hello.teach')">
    🚀 How to Run
</button>
</div>

### Personal Greeting
A more interactive version that shows variable usage.

<div class="interactive-example">
<h4>🎯 Personal Greeting</h4>

```teach
// Personal greeting with variables
function main() {
    let name = "Alice";
    let age = 25;
    
    print("Hello, " + name + "!");
    print("You are " + toString(age) + " years old.");
    print("Nice to meet you!");
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>Hello, Alice!
You are 25 years old.
Nice to meet you!</pre>
</div>

<button class="try-it-button" onclick="alert('💡 Save as greeting.teach and run: teach greeting.teach')">
    🚀 How to Run
</button>
</div>

## 🔢 Mathematical Examples

### Simple Calculator
Basic arithmetic operations in Teach.

<div class="interactive-example">
<h4>🎯 Simple Calculator</h4>

```teach
// Simple calculator demonstration
function calculate() {
    let num1 = 15;
    let num2 = 7;
    
    print("First number: " + toString(num1));
    print("Second number: " + toString(num2));
    print("");
    
    print("Addition: " + toString(num1 + num2));
    print("Subtraction: " + toString(num1 - num2));
    print("Multiplication: " + toString(num1 * num2));
    print("Division: " + toString(num1 / num2));
}

function main() {
    print("=== Simple Calculator ===");
    calculate();
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Simple Calculator ===
First number: 15
Second number: 7

Addition: 22
Subtraction: 8
Multiplication: 105
Division: 2.14285714285714</pre>
</div>
</div>

### Circle Area Calculator
Demonstrates functions with parameters and return values.

<div class="interactive-example">
<h4>🎯 Circle Area Calculator</h4>

```teach
// Calculate circle area with functions
function calculateCircleArea(radius) {
    let pi = 3.14159;
    return pi * radius * radius;
}

function main() {
    print("=== Circle Area Calculator ===");
    
    let radius1 = 5;
    let radius2 = 10;
    
    let area1 = calculateCircleArea(radius1);
    let area2 = calculateCircleArea(radius2);
    
    print("Circle with radius " + toString(radius1) + " has area: " + toString(area1));
    print("Circle with radius " + toString(radius2) + " has area: " + toString(area2));
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Circle Area Calculator ===
Circle with radius 5 has area: 78.5395
Circle with radius 10 has area: 314.158</pre>
</div>
</div>

## 🔄 Control Flow Examples

### Grade Evaluator
Shows conditional logic and decision making.

<div class="interactive-example">
<h4>🎯 Grade Evaluator</h4>

```teach
// Grade evaluation with conditional logic
function evaluateGrade(score) {
    if (score >= 90) {
        return "A";
    } else if (score >= 80) {
        return "B";
    } else if (score >= 70) {
        return "C";
    } else if (score >= 60) {
        return "D";
    } else {
        return "F";
    }
}

function main() {
    print("=== Grade Evaluator ===");
    
    let scores = [95, 87, 73, 65, 45];
    let i = 0;
    
    while (i < 5) {
        let score = scores[i];
        let grade = evaluateGrade(score);
        print("Score " + toString(score) + " gets grade: " + grade);
        i = i + 1;
    }
}
main();
```

<div class="callout warning">
<strong>⚠️ Note:</strong> This example demonstrates arrays and loops, which are advanced concepts. Don't worry if you don't understand everything yet - you'll learn these in later tutorials!
</div>
</div>

### Number Guessing Game
Interactive program demonstrating loops and user input.

<div class="interactive-example">
<h4>🎯 Number Guessing Game</h4>

```teach
// Simple number guessing game
function playGuessingGame() {
    let secretNumber = 7;
    let guess = 0;
    let attempts = 0;
    
    print("I'm thinking of a number between 1 and 10!");
    print("Can you guess it?");
    
    while (guess != secretNumber) {
        // In a real implementation, you'd get input from user
        // For this demo, we'll simulate some guesses
        if (attempts == 0) {
            guess = 5;
        } else if (attempts == 1) {
            guess = 8;
        } else {
            guess = 7;
        }
        
        attempts = attempts + 1;
        
        print("Attempt " + toString(attempts) + ": You guessed " + toString(guess));
        
        if (guess < secretNumber) {
            print("Too low! Try again.");
        } else if (guess > secretNumber) {
            print("Too high! Try again.");
        } else {
            print("Congratulations! You guessed it in " + toString(attempts) + " attempts!");
        }
    }
}

function main() {
    print("=== Number Guessing Game ===");
    playGuessingGame();
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Number Guessing Game ===
I'm thinking of a number between 1 and 10!
Can you guess it?
Attempt 1: You guessed 5
Too low! Try again.
Attempt 2: You guessed 8
Too high! Try again.
Attempt 3: You guessed 7
Congratulations! You guessed it in 3 attempts!</pre>
</div>
</div>

## 📊 Data Processing Examples

### Student Grade Analyzer
Demonstrates working with multiple data points.

<div class="interactive-example">
<h4>🎯 Student Grade Analyzer</h4>

```teach
// Analyze student grades
function analyzeGrades() {
    let grades = [85, 92, 78, 96, 88];
    let total = 0;
    let count = 5;
    let i = 0;
    
    print("Student Grades: ");
    while (i < count) {
        print("Grade " + toString(i + 1) + ": " + toString(grades[i]));
        total = total + grades[i];
        i = i + 1;
    }
    
    let average = total / count;
    print("");
    print("Total points: " + toString(total));
    print("Average grade: " + toString(average));
    
    if (average >= 90) {
        print("Overall performance: Excellent (A)");
    } else if (average >= 80) {
        print("Overall performance: Good (B)");
    } else if (average >= 70) {
        print("Overall performance: Satisfactory (C)");
    } else {
        print("Overall performance: Needs improvement");
    }
}

function main() {
    print("=== Student Grade Analyzer ===");
    analyzeGrades();
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Student Grade Analyzer ===
Student Grades: 
Grade 1: 85
Grade 2: 92
Grade 3: 78
Grade 4: 96
Grade 5: 88

Total points: 439
Average grade: 87.8
Overall performance: Good (B)</pre>
</div>
</div>

## 🎮 Fun Examples

### Countdown Timer
Shows loops and string manipulation.

<div class="interactive-example">
<h4>🎯 Countdown Timer</h4>

```teach
// Countdown timer demonstration
function countdown(start) {
    let current = start;
    
    print("Starting countdown from " + toString(start) + "...");
    
    while (current > 0) {
        print(toString(current) + "...");
        current = current - 1;
    }
    
    print("🚀 Blast off!");
}

function main() {
    print("=== Countdown Timer ===");
    countdown(5);
    print("");
    print("Mission accomplished!");
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Countdown Timer ===
Starting countdown from 5...
5...
4...
3...
2...
1...
🚀 Blast off!

Mission accomplished!</pre>
</div>
</div>

### Pattern Generator
Creative use of loops for visual patterns.

<div class="interactive-example">
<h4>🎯 Pattern Generator</h4>

```teach
// Generate star patterns
function generateStarPattern(rows) {
    let currentRow = 1;
    
    while (currentRow <= rows) {
        let stars = "";
        let starCount = 1;
        
        while (starCount <= currentRow) {
            stars = stars + "* ";
            starCount = starCount + 1;
        }
        
        print(stars);
        currentRow = currentRow + 1;
    }
}

function main() {
    print("=== Pattern Generator ===");
    print("Creating a star pattern:");
    generateStarPattern(5);
    print("");
    print("Pattern complete!");
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Pattern Generator ===
Creating a star pattern:
* 
* * 
* * * 
* * * * 
* * * * * 

Pattern complete!</pre>
</div>
</div>

## 🔧 Utility Examples

### Temperature Converter
Practical utility function example.

<div class="interactive-example">
<h4>🎯 Temperature Converter</h4>

```teach
// Temperature conversion utilities
function celsiusToFahrenheit(celsius) {
    return (celsius * 9 / 5) + 32;
}

function fahrenheitToCelsius(fahrenheit) {
    return (fahrenheit - 32) * 5 / 9;
}

function main() {
    print("=== Temperature Converter ===");
    
    let tempC = 25;
    let tempF = 77;
    
    print("Converting " + toString(tempC) + "°C to Fahrenheit:");
    print(toString(celsiusToFahrenheit(tempC)) + "°F");
    print("");
    
    print("Converting " + toString(tempF) + "°F to Celsius:");
    print(toString(fahrenheitToCelsius(tempF)) + "°C");
    print("");
    
    print("Common temperatures:");
    print("Water freezes: " + toString(celsiusToFahrenheit(0)) + "°F");
    print("Water boils: " + toString(celsiusToFahrenheit(100)) + "°F");
    print("Room temperature: " + toString(celsiusToFahrenheit(20)) + "°F");
}
main();
```

<div class="callout success">
<strong>✅ Expected Output:</strong>
<pre>=== Temperature Converter ===
Converting 25°C to Fahrenheit:
77°F

Converting 77°F to Celsius:
25°C

Common temperatures:
Water freezes: 32°F
Water boils: 212°F
Room temperature: 68°F</pre>
</div>
</div>

## 📚 Learning Resources

### Next Steps
Ready to dive deeper? Here are some recommended next steps:

<div class="next-steps">
  <a href="tutorials/01-getting-started/" class="btn btn-primary">📚 Start Tutorials</a>
  <a href="reference/" class="btn btn-secondary">📖 Language Reference</a>
  <a href="https://github.com/githubnext/dsyme-swarm2" class="btn btn-tertiary">🔗 GitHub Repository</a>
</div>

### Tips for Learning
<div class="callout info">
<strong>💡 Pro Tips:</strong>
<ul>
<li><strong>Type the code yourself</strong> - Don't just read, practice!</li>
<li><strong>Experiment</strong> - Try changing values and see what happens</li>
<li><strong>Break things</strong> - Making mistakes is part of learning</li>
<li><strong>Ask questions</strong> - Use GitHub issues for help</li>
</ul>
</div>

## 🤝 Contributing Examples

Found a bug in an example? Have a great example to share? We'd love your contributions!

- **[Report Issues](https://github.com/githubnext/dsyme-swarm2/issues)** - Let us know about problems
- **[Submit Examples](https://github.com/githubnext/dsyme-swarm2/pulls)** - Share your code
- **[Suggest Improvements](https://github.com/githubnext/dsyme-swarm2/discussions)** - Help us make things better

---

<div class="callout success">
<strong>🎯 Ready to Code?</strong> These examples show what's possible with Teach. Start with the tutorials to learn the fundamentals, then come back here for inspiration and practical applications!
</div>

**Happy coding!** 🚀