# Lesson 1: Introduction to Programming with Teach

## Lesson Overview
**Grade Level**: 6th-12th Grade (Ages 12+)  
**Duration**: 50 minutes  
**Prerequisites**: None (first programming lesson)  
**Lesson Type**: Introduction and hands-on practice

## Learning Objectives

By the end of this lesson, students will be able to:
1. Explain what programming is and why it's useful
2. Start the Teach programming environment
3. Write and run their first "Hello, World!" program
4. Identify the basic structure of a Teach program
5. Use the interactive REPL to experiment with simple commands

## Standards Alignment

**CSTA K-12 Computer Science Standards**:
- 1A-AP-10: Develop programs with sequences of events, that include multiple ways to respond to user input
- 1A-AP-15: Create programs incorporating previously learned concepts and previously written code

## Materials Needed

- Computers with Teach programming language installed
- Projector/screen for demonstrations
- Student worksheet (provided below)
- "Hello, World!" reference cards

## Lesson Structure

### Opening Hook (5 minutes)
**"Programming is Like Giving Directions"**

1. Ask students: "How would you give directions to a robot to make a peanut butter sandwich?"
2. Have students give step-by-step instructions
3. Point out how specific and detailed the instructions need to be
4. Introduce: "Programming is giving very specific instructions to a computer"

### Introduction to Programming (10 minutes)

#### What is Programming?
- **Programming**: Writing instructions for computers to follow
- **Program**: A set of instructions that tells a computer what to do
- **Programming Language**: A special language computers can understand

#### Examples of Programs Students Use:
- Video games
- Mobile apps
- Web browsers
- Calculator apps

#### Why Learn Programming?
- **Problem Solving**: Break big problems into smaller pieces
- **Creativity**: Build apps, games, and websites
- **Career Opportunities**: Many jobs use programming
- **Understanding Technology**: Know how devices work

### Introduction to Teach Language (10 minutes)

#### What Makes Teach Special?
- **Simple**: Easy to learn and read
- **Educational**: Designed specifically for learning
- **Immediate**: See results right away
- **Safe**: Can't harm your computer

#### Basic Program Structure
Show on projector:
```teach
function main() {
    print("Hello, World!");
}

main();
```

**Explain Each Part**:
- `function main()` - This is where our program starts
- `{` and `}` - Curly braces group instructions together
- `print("Hello, World!");` - This instruction displays text
- `main();` - This runs our main function

### Hands-On Activity 1: Hello, World! (15 minutes)

#### Step 1: Start Teach (2 minutes)
1. Open terminal/command prompt
2. Type `teach` and press Enter
3. You should see the Teach prompt: `teach>`

#### Step 2: Interactive Mode (5 minutes)
Have students try these commands in the REPL:
```teach
teach> print("Hello, World!");
teach> print("My name is [Your Name]");
teach> print(2 + 3);
teach> print("I am learning programming!");
```

#### Step 3: Write First Program (8 minutes)
1. Exit REPL with `exit`
2. Open text editor
3. Type the Hello World program:
```teach
function main() {
    print("Hello, World!");
    print("My name is [Student Name]");
    print("This is my first program!");
}

main();
```
4. Save as `my_first_program.teach`
5. Run with: `teach my_first_program.teach`

### Hands-On Activity 2: Experiments (8 minutes)

Have students modify their program to try:

#### Experiment 1: Multiple Messages
```teach
function main() {
    print("Hello, World!");
    print("Programming is fun!");
    print("I can make computers talk!");
}

main();
```

#### Experiment 2: Simple Math
```teach
function main() {
    print("Let me do some math:");
    print(5 + 3);
    print(10 - 4);
    print(3 * 7);
}

main();
```

#### Experiment 3: Personal Message
```teach
function main() {
    print("Hello from [Student Name]!");
    print("I am [age] years old");
    print("My favorite subject is [subject]");
}

main();
```

### Wrap-Up and Reflection (2 minutes)

#### Exit Ticket Questions:
1. What is programming?
2. What does the `print()` function do?
3. What do you want to learn to program next?

## Assessment

### Formative Assessment (During Class)
- ✅ Student successfully starts Teach environment
- ✅ Student can run commands in REPL
- ✅ Student creates and runs first program
- ✅ Student modifies program successfully

### Summative Assessment (End of Class)
**Quick Check**: Students demonstrate their modified "Hello, World!" program to a partner or instructor.

## Differentiation Strategies

### For Advanced Students
- Add more complex math operations
- Try nested parentheses: `print((2 + 3) * 4);`
- Experiment with different text combinations

### For Struggling Students
- Provide pre-typed code to modify
- Use pair programming with stronger partner
- Focus on getting one simple program working

### For Students with Special Needs
- Larger font size on screen
- Extra time for typing
- Partner support for reading instructions

## Common Student Mistakes

### Syntax Errors
| **Mistake** | **Correct** | **Explanation** |
|-------------|-------------|------------------|
| `print(Hello World)` | `print("Hello World");` | Need quotes around text |
| `Print("Hello");` | `print("Hello");` | Lowercase 'p' in print |
| `print("Hello")` | `print("Hello");` | Need semicolon at end |
| Missing `main();` | Include `main();` | Function must be called |

### Logic Errors
- Forgetting to call `main()` function
- Spelling mistakes in text messages
- Missing closing braces `}`

## Extension Activities

### Homework Assignment
Create a program that introduces yourself with at least 5 `print()` statements including:
- Your name
- Your age or grade
- Your favorite hobby
- Your favorite food
- One thing you want to learn in this class

### Challenge for Next Class
Try to create a program that prints a simple picture using text characters:
```teach
function main() {
    print("   *   ");
    print("  ***  ");
    print(" ***** ");
    print("   |   ");
    print("   |   ");
}

main();
```

## Materials for Students

### Student Reference Card
```
TEACH QUICK REFERENCE

Starting Teach:
• Open terminal and type: teach

Basic Program:
function main() {
    print("Your message here");
}
main();

Useful Commands:
• print("text") - Display text
• print(number) - Display number
• exit - Leave REPL mode

Remember:
• Use quotes around text
• End statements with semicolon ;
• Call main() to run your program
```

### Student Worksheet

**Name: _________________ Date: _________**

**Part 1: Understanding Programming**
1. Programming is: ________________________________
2. A program is: __________________________________
3. Name three programs you use every day:
   - _________________________________________
   - _________________________________________
   - _________________________________________

**Part 2: Your First Program**
Write your modified Hello World program here:
```
function main() {
    ________________________________
    ________________________________
    ________________________________
}

main();
```

**Part 3: Reflection**
1. What was easy about programming today?
2. What was challenging?
3. What do you want to learn next?

## Teacher Notes

### Preparation Checklist
- [ ] Test Teach installation on all computers
- [ ] Prepare backup activities for technical difficulties
- [ ] Print reference cards and worksheets
- [ ] Set up projector with sample code

### Time Management Tips
- Start with shorter REPL activities if students are struggling
- Use timer for hands-on activities
- Have extension activities ready for fast finishers

### Troubleshooting Guide
- **Teach won't start**: Check installation, restart computer
- **Syntax errors**: Review quotes and semicolons
- **Students typing too slowly**: Use pair programming

### Next Lesson Preview
Lesson 2 will cover:
- Variables and storing information
- Getting input from users
- Simple calculations with stored data

---

**Assessment Rubric**: See [Programming Basics Rubric](../assessment/rubrics/programming-basics-rubric.md)  
**Additional Resources**: [Common Error Guide](../solutions/common-errors.md)