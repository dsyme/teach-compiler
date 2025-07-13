# Lesson Plan 2: Variables and Data Storage

## Lesson Overview

**Subject:** Computer Science / Programming  
**Grade Level:** 6-12  
**Duration:** 50 minutes  
**Prerequisites:** Completed Lesson 1, understands functions and print statements  

## Learning Objectives

By the end of this lesson, students will be able to:
- **Define** what a variable is and explain its purpose in programming
- **Create** variables using `let` and `var` declarations
- **Store** different types of data (numbers, text, true/false values)
- **Use** variables in print statements and simple calculations
- **Explain** the difference between variable declaration and assignment

## Standards Alignment

### CSTA K-12 Computer Science Standards
- **1A-AP-11**: Decompose tasks into a sequence of steps
- **1A-DA-06**: Organize and present collected data visually to highlight relationships

### Common Core Mathematics
- **6.EE.A.2**: Write, read, and evaluate expressions in which letters stand for numbers
- **MP2**: Reason abstractly and quantitatively

## Materials Needed

### Technology
- [ ] Computers with Teach installed
- [ ] Projector for live coding demonstrations
- [ ] Access to previous lesson's hello.teach files

### Materials
- [ ] Variable analogy props (boxes, labels, sticky notes)
- [ ] "Variable Practice" worksheet
- [ ] Index cards for exit tickets

## Lesson Structure

### Opening Hook (8 minutes)

#### **Physical Variable Demonstration**
1. **Setup**: 3 labeled boxes on desk ("age", "name", "favorite_color")
2. **Activity**: 
   - Place "16" card in "age" box
   - Place "Alex" card in "name" box
   - Place "blue" card in "favorite_color" box
3. **Discussion**: "What if Alex has a birthday?" (Change "16" to "17")
4. **Connection**: "In programming, variables work just like these boxes"

#### **Review and Connect**
- **Quick Review**: "What did we learn to do with functions and print statements?"
- **Bridge**: "Today we'll learn to store information so our programs can be more interesting"

### Direct Instruction (12 minutes)

#### **What are Variables? (4 minutes)**
**Definition**: Variables are containers that store information

**Key Concepts**:
- Variables have **names** (like labels on our boxes)
- Variables hold **values** (the information inside)
- Values can **change** (that's why they're called "variable")

**Real-world Analogy**: 
- Your age is a variable - it changes every year
- Your locker number is a variable - it might change each semester
- The temperature outside is a variable - it changes throughout the day

#### **Creating Variables in Teach (4 minutes)**
**Two ways to create variables:**

1. **Using `let`** (preferred for beginners):
   ```teach
   let age = 15;
   let name = "Sam";
   let isStudent = true;
   ```

2. **Using `var`** (alternative):
   ```teach
   var age = 15;
   var name = "Sam";
   ```

**Syntax Rules**:
- Variable names start with letters (a-z, A-Z)
- Can contain numbers and underscores
- No spaces in names
- Use descriptive names

#### **Types of Data (4 minutes)**
**Three main types students need to know:**

1. **Numbers**: `42`, `3.14`, `-5`
   ```teach
   let score = 95;
   let temperature = 98.6;
   ```

2. **Text (Strings)**: Must be in quotes
   ```teach
   let message = "Hello there!";
   let color = "red";
   ```

3. **True/False (Boolean)**: Only two values
   ```teach
   let isRaining = true;
   let isFinished = false;
   ```

### Guided Practice (18 minutes)

#### **Live Coding Session: Student Information Program (10 minutes)**
**Teacher and students code together:**

```teach
// Student information program
function showStudentInfo() {
    let studentName = "Maria";
    let grade = 8;
    let favoriteSubject = "Math";
    let likesProgram = true;
    
    print("Student Name: " + studentName);
    print("Grade: " + toString(grade));
    print("Favorite Subject: " + favoriteSubject);
    print("Likes Programming: " + toString(likesProgram));
}

showStudentInfo();
```

**Teaching Points During Coding**:
- Explain each variable declaration
- Show how `toString()` converts numbers to text for printing
- Demonstrate what happens if you forget quotes around strings
- Point out the difference between variable names and values

#### **Modification Practice (8 minutes)**
**Students modify the program**:
1. Change variables to their own information
2. Add a new variable for their age
3. Add a variable for their favorite hobby
4. Print the new information

**Teacher circulates** to help with:
- Syntax errors (missing quotes, semicolons)
- Naming conventions
- Understanding error messages

### Independent Practice (10 minutes)

#### **Creative Variable Challenge**
Students create a program that uses variables to describe:
- Their dream vacation destination
- The cost of the trip
- How many days they'd stay
- Whether they've been there before

**Example template provided**:
```teach
function dreamVacation() {
    let destination = "Your destination here";
    let cost = 1000;
    let days = 7;
    let beenThereBefore = false;
    
    // Add print statements to display this information
}

dreamVacation();
```

**Extension for fast finishers**:
- Add variables for travel method, activities, who they'd bring
- Try doing simple math with number variables

### Closure (7 minutes)

#### **Variable Vocabulary Check (3 minutes)**
**Quick verbal quiz**:
- "What do we call the containers that store information?" (Variables)
- "What are the three types of data we learned?" (Numbers, strings, booleans)
- "Which keyword do we use to create a new variable?" (let or var)

#### **Student Sharing (3 minutes)**
- 2-3 students quickly demonstrate their dream vacation programs
- Class notices different variable values and creativity

#### **Preview Next Lesson (1 minute)**
- "Next time we'll learn about functions that can use variables"
- "We'll make our programs more interactive and reusable"

## Assessment

### Formative Assessment
- [ ] **Code Review**: Students successfully create and use variables
- [ ] **Error Recognition**: Students can identify and fix basic syntax errors
- [ ] **Participation**: Students contribute to discussions and live coding
- [ ] **Modification Success**: Students can change variables to personalize programs

### Exit Ticket Questions
1. In your own words, what is a variable?
2. Write the code to create a variable that stores your favorite movie.
3. What's one thing you found challenging about variables today?

## Differentiation Strategies

### For Struggling Learners
- **Physical Manipulation**: Use actual boxes and cards throughout lesson
- **Pair Programming**: Partner with stronger students
- **Simplified Examples**: Start with just one variable type (strings)
- **Template Support**: Provide more complete code templates
- **Visual Aids**: Create poster with variable syntax rules

### For Advanced Learners
- **Mathematical Operations**: Introduce basic arithmetic with variables
- **Complex Programs**: Create programs with multiple related variables
- **Error Detective**: Debug intentionally broken variable programs
- **Helper Role**: Assist classmates with variable concepts
- **Research Extension**: Explore variable scope concepts

### For English Language Learners
- **Visual Variable Names**: Use pictures to represent variable concepts
- **Bilingual Examples**: Allow variable names in native language (where appropriate)
- **Simplified Vocabulary**: Focus on essential terms only
- **Peer Support**: Pair with bilingual classmates
- **Gesture-Based Learning**: Use hand motions for variable operations

## Common Student Challenges

### Syntax Errors
**Problem**: Forgetting quotes around strings
```teach
let name = Maria;  // Wrong - missing quotes
let name = "Maria";  // Correct
```
**Solution**: Practice identifying strings vs. other data types

**Problem**: Confusing variable names with values
```teach
print(studentName);  // Prints the value stored in studentName
print("studentName");  // Prints the word "studentName"
```
**Solution**: Show side-by-side examples of each

### Conceptual Difficulties
**Problem**: Not understanding why variables are useful
**Solution**: Show before/after examples where variables make code easier to change

**Problem**: Confusion about when to use let vs var
**Solution**: For beginners, stick with `let` and explain `var` as an alternative

## Extension Activities

### Homework Options
- **Family Interview**: Create variables to store information about family members
- **Favorite Things**: Make a program with variables for favorite food, color, movie, etc.
- **Simple Calculator**: Create variables for two numbers and show their sum

### Cross-Curricular Connections
- **Math**: Use variables to store geometric measurements
- **Science**: Variables for experimental data (temperature, time, results)
- **Social Studies**: Variables for country information (population, capital, area)

## Assessment Rubric

| Criteria | Excellent (4) | Proficient (3) | Developing (2) | Beginning (1) |
|----------|---------------|----------------|----------------|---------------|
| **Variable Creation** | Creates variables independently with appropriate names and types | Creates variables with minor guidance | Creates basic variables with significant help | Cannot create variables without extensive help |
| **Data Types** | Uses all three data types appropriately | Uses numbers and strings correctly | Uses one data type consistently | Confusion about data types |
| **Syntax** | Code runs without syntax errors | Minor syntax errors, easily corrected | Some syntax errors, needs guidance to fix | Major syntax errors, code won't run |
| **Understanding** | Can explain variables and give examples | Shows good understanding of variable concept | Basic understanding, some gaps | Little understanding of variables |

## Materials for Next Lesson

### Preparation Needed
- Review function concepts from Lesson 1
- Prepare examples of functions that use variables
- Consider students who struggled with variables today
- Plan additional support for challenging concepts

### Student Preparation
- Save today's variable programs
- Think about what functions they might want to create
- Review how to call functions from Lesson 1

---

**Teacher Reminders:**
- **Use physical props** - The box analogy really helps students understand variables
- **Practice variable naming** - Good habits start early
- **Encourage experimentation** - Let students try different values in their variables
- **Connect to math** - Most students already understand variables from algebra
- **Normalize errors** - Variable syntax takes practice to master

> This lesson plan is part of the comprehensive instructor resources for the Teach Programming Language.