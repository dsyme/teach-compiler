# Project Template: Student Information Program

## Project Overview

**Project Name**: Personal Information Display Program  
**Difficulty Level**: Beginner (Lessons 1-3)  
**Estimated Time**: 30-45 minutes  
**Concepts Covered**: Variables, functions, data types, print statements  

## Learning Objectives

Students will demonstrate their ability to:
- Create and use variables with appropriate data types
- Write functions that organize code logically
- Use print statements to display formatted information
- Apply proper syntax and code organization
- Write meaningful comments to document their code

## Project Description

Students will create a program that displays personal information about themselves using variables and functions. The program should be well-organized, properly commented, and demonstrate understanding of basic programming concepts.

## Requirements

### Minimum Requirements (All students must include)

1. **Variables for Personal Information**:
   - Student's name (string)
   - Student's age (number)
   - Student's grade level (number)
   - Student's favorite subject (string)
   - Whether they like programming (boolean)

2. **Function Organization**:
   - Create a function called `displayStudentInfo()`
   - Call the function to run the program

3. **Output Format**:
   - Display each piece of information with a descriptive label
   - Use proper formatting for readability

4. **Code Quality**:
   - Include comments explaining the program's purpose
   - Use meaningful variable names
   - Follow proper syntax rules

### Extended Requirements (For advanced students)

5. **Additional Information**:
   - Add 2-3 more personal details (hobby, favorite color, etc.)
   - Include mathematical calculations (years until graduation, etc.)

6. **Multiple Functions**:
   - Create separate functions for different types of information
   - Use function calls to organize the program flow

7. **Enhanced Output**:
   - Create formatted output that looks like an ID card or report
   - Use creative text formatting

## Starter Template

Students can begin with this template and modify it to create their own version:

```teach
// Student Information Program
// Created by: [Student Name]
// Date: [Date]
// Purpose: Display personal information using variables and functions

function displayStudentInfo() {
    // Create variables for personal information
    let studentName = "Your Name Here";
    let studentAge = 0;  // Replace with your age
    let gradeLevel = 0;  // Replace with your grade
    let favoriteSubject = "Your favorite subject";
    let likesProgram = true;  // Change to false if you don't like programming yet
    
    // Display the information
    print("=== Student Information ===");
    print("Name: " + studentName);
    print("Age: " + toString(studentAge));
    print("Grade: " + toString(gradeLevel));
    print("Favorite Subject: " + favoriteSubject);
    print("Likes Programming: " + toString(likesProgram));
    print("==========================");
}

// Run the program
displayStudentInfo();
```

## Step-by-Step Instructions

### Step 1: Setup (5 minutes)
1. Create a new file called `student-info.teach`
2. Copy the starter template into your file
3. Add your name and the date in the comments

### Step 2: Personalize Variables (10 minutes)
1. Change `"Your Name Here"` to your actual name
2. Update the age variable with your real age
3. Change the grade level to your current grade
4. Replace the favorite subject with your actual favorite subject
5. Set the programming preference to your honest opinion

### Step 3: Test Basic Program (5 minutes)
1. Save your file
2. Run the program: `teach student-info.teach`
3. Verify that all information displays correctly
4. Fix any syntax errors if the program doesn't run

### Step 4: Enhance Your Program (10-15 minutes)
Choose from these enhancement options:

**Option A: Add More Information**
```teach
let favoriteHobby = "Your hobby here";
let favoriteColor = "Your favorite color";
let petName = "Your pet's name or 'No pets'";

// Add these to your print statements
print("Favorite Hobby: " + favoriteHobby);
print("Favorite Color: " + favoriteColor);
print("Pet: " + petName);
```

**Option B: Add Calculations**
```teach
let graduationYear = 2025;  // Change to your graduation year
let currentYear = 2024;     // Change to current year
let yearsUntilGrad = graduationYear - currentYear;

print("Years until graduation: " + toString(yearsUntilGrad));
```

**Option C: Multiple Functions**
```teach
function displayBasicInfo() {
    print("=== Basic Information ===");
    print("Name: " + studentName);
    print("Age: " + toString(studentAge));
}

function displaySchoolInfo() {
    print("=== School Information ===");
    print("Grade: " + toString(gradeLevel));
    print("Favorite Subject: " + favoriteSubject);
}

function displayPersonalInfo() {
    print("=== Personal Information ===");
    print("Likes Programming: " + toString(likesProgram));
}
```

### Step 5: Final Testing and Documentation (5 minutes)
1. Run your complete program to ensure it works
2. Add comments explaining any new features you added
3. Check that your variable names are descriptive and clear
4. Make sure your output is well-formatted and easy to read

## Assessment Criteria

Your project will be evaluated on:

### Functionality (25 points)
- ✓ Program runs without errors (10 points)
- ✓ All required information is displayed (10 points)
- ✓ Output is formatted correctly (5 points)

### Programming Concepts (25 points)
- ✓ Variables are used correctly (10 points)
- ✓ Appropriate data types are used (8 points)
- ✓ Functions are implemented properly (7 points)

### Code Quality (25 points)
- ✓ Syntax is correct throughout (10 points)
- ✓ Variable names are meaningful (8 points)
- ✓ Code is well-organized (7 points)

### Documentation (25 points)
- ✓ Comments explain the program's purpose (10 points)
- ✓ Comments are helpful and appropriate (10 points)
- ✓ Student name and date are included (5 points)

**Total: 100 points**

## Common Mistakes to Avoid

### Syntax Errors
- **Forgetting quotes around strings**: `let name = John;` should be `let name = "John";`
- **Missing semicolons**: Each statement should end with `;`
- **Mismatched braces**: Every `{` needs a matching `}`

### Logic Errors
- **Wrong data types**: Don't put quotes around numbers: `let age = "15";` should be `let age = 15;`
- **Forgetting to call functions**: Define the function AND call it

### Style Issues
- **Poor variable names**: `let x = "John";` should be `let studentName = "John";`
- **Missing comments**: Explain what your program does
- **Inconsistent formatting**: Keep your indentation and spacing consistent

## Extension Challenges (Optional)

For students who finish early or want extra challenge:

### Challenge 1: Family Information
Create additional functions to display information about family members using similar variable and function structures.

### Challenge 2: Future Goals
Add variables and displays for future career goals, colleges you're interested in, or places you want to visit.

### Challenge 3: Interactive Elements
Research how to use the `input()` function (if covered) to ask the user questions and store their responses in variables.

### Challenge 4: Creative Formatting
Use print statements to create ASCII art or special formatting for your information display.

## Sample Expected Output

```
=== Student Information ===
Name: Alex Johnson
Age: 14
Grade: 9
Favorite Subject: Mathematics
Likes Programming: true
Favorite Hobby: Basketball
Pet: Max (Golden Retriever)
Years until graduation: 4
==========================
```

## Support Resources

### Getting Help
1. **Check your syntax**: Look for missing quotes, semicolons, or braces
2. **Read error messages**: They often tell you exactly what's wrong
3. **Ask a partner**: Pair programming can help catch mistakes
4. **Refer to examples**: Look at the code examples from previous lessons
5. **Ask your teacher**: Don't struggle for more than 5 minutes on a single error

### Reference Materials
- [Lesson 1: Introduction to Programming](../../tutorials/01-getting-started/)
- [Lesson 2: Variables and Data](../../tutorials/02-variables-and-data/)
- [Lesson 3: Functions](../../tutorials/03-functions/)

## Submission Instructions

### File Requirements
- Save your file as `student-info.teach`
- Make sure your file runs without errors
- Include your name in the comments

### What to Submit
1. Your completed `.teach` file
2. A screenshot of your program's output
3. A short written reflection (2-3 sentences) about what you learned

### Submission Checklist
- [ ] Program runs without errors
- [ ] All required information is included
- [ ] Variables use appropriate data types
- [ ] Functions are implemented correctly
- [ ] Code includes helpful comments
- [ ] Variable names are meaningful
- [ ] Output is well-formatted
- [ ] File is properly named

---

**Remember**: This project is about demonstrating your understanding of basic programming concepts. Focus on making your code work correctly first, then worry about enhancements and styling.

**Have fun with it!** This is your chance to express your personality through code while showing what you've learned about programming.

> This project template is part of the comprehensive instructor resources for the Teach Programming Language.