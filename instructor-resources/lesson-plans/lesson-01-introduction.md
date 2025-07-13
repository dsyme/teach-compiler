# Lesson Plan 1: Introduction to Programming and Teach

## Lesson Overview

**Subject:** Computer Science / Programming  
**Grade Level:** 6-12 (adaptable)  
**Duration:** 50 minutes  
**Prerequisites:** Basic computer literacy, elementary algebra concepts  

## Learning Objectives

By the end of this lesson, students will be able to:
- **Define** what programming is and explain its purpose
- **Identify** three real-world applications of programming
- **Install** and run the Teach programming language
- **Execute** their first "Hello, World!" program
- **Use** the interactive REPL for basic experimentation

## Standards Alignment

### CSTA K-12 Computer Science Standards
- **1A-AP-10**: Develop programs with sequences and simple loops
- **1A-AP-15**: Using correct terminology, describe steps taken and choices made during iterative process of program development

### Common Core Mathematics
- **MP1**: Make sense of problems and persevere in solving them
- **MP6**: Attend to precision

## Materials Needed

### Technology
- [ ] Computers/laptops for each student (or pairs)
- [ ] Internet access for installation
- [ ] Projector/smartboard for demonstrations
- [ ] Backup: Pre-installed Teach on classroom computers

### Materials
- [ ] Lesson handout (provided below)
- [ ] "My First Program" worksheet
- [ ] Exit ticket forms

## Lesson Structure

### Opening Hook (10 minutes)

#### **Warm-Up Activity: "Programming in Daily Life"**
1. **Ask students:** "What do you do when you follow a recipe?"
2. **Discussion:** Connect recipe steps to programming instructions
3. **Examples of programmed devices:** 
   - Washing machines follow programs
   - Video games are programs
   - Apps on phones are programs
   - Traffic lights follow programs

#### **Learning Objectives Preview**
- Share what students will accomplish today
- Build excitement: "You'll create your first computer program!"

### Direct Instruction (15 minutes)

#### **What is Programming? (5 minutes)**
- **Definition**: Programming is giving step-by-step instructions to a computer
- **Analogy**: Like being a director giving instructions to actors
- **Key Points**:
  - Computers are very literal - they do exactly what you tell them
  - Programs solve problems or create entertainment
  - Programming is creative problem-solving

#### **Introduction to Teach Language (5 minutes)**
- **Why Teach?**: Designed specifically for learning
  - Simple, clear syntax
  - Helpful error messages
  - Interactive mode for experimentation
- **What makes it special**: Built for education, not production software

#### **Program Structure Preview (5 minutes)**
Show the "Hello, World!" program:
```teach
// My first program!
function main() {
    print("Hello, World!");
}

main();
```

**Explain each part**:
- Comments (`//`) explain code to humans
- Functions group instructions together
- `print` displays text on screen
- Semicolons end instructions

### Guided Practice (20 minutes)

#### **Installation and Setup (10 minutes)**
**Teacher Demonstrates** while students follow along:

1. **Check if Teach is already installed**:
   ```bash
   teach --help
   ```

2. **If needed, install Teach**:
   - **Windows**: Use provided installer or PowerShell script
   - **macOS/Linux**: Use Terminal command or installer
   - **Troubleshooting**: Have backup pre-installed computers

3. **Verify installation**:
   ```bash
   teach --version
   ```

#### **First Program Creation (10 minutes)**
**Step-by-step coding session**:

1. **Create new file**: `hello.teach`
2. **Type the program together**:
   ```teach
   // [Student's name]'s first program!
   function main() {
       print("Hello, World!");
   }
   
   main();
   ```
3. **Save the file**
4. **Run the program**:
   ```bash
   teach hello.teach
   ```
5. **Celebrate success!** 🎉

### Independent Practice (15 minutes)

#### **Personalization Activity**
Students modify their program to:
1. **Change the message** to include their name
2. **Add a second print statement** with their favorite hobby
3. **Add helpful comments** explaining what each line does

**Example**:
```teach
// Maria's introduction program
function main() {
    print("Hello! My name is Maria.");
    print("I love playing soccer!");
}

main();
```

#### **Interactive Mode Exploration**
Students try the REPL:
```bash
teach --interactive
```

**Experiment with**:
- `print("Any message they want");`
- `print("I can do math: " + toString(5 + 3));`
- Different messages and simple expressions

### Closure (5 minutes)

#### **Share and Celebrate**
- 2-3 students demonstrate their personalized programs
- Class celebrates each working program
- Emphasize: "You are now programmers!"

#### **Exit Ticket**
Students complete on paper or digital form:
1. One thing they learned about programming today
2. One thing they found surprising
3. One question they still have

## Assessment

### Formative Assessment
- [ ] **Observation**: Students successfully install and run Teach
- [ ] **Code Review**: Students can modify the basic program
- [ ] **Participation**: Students engage in discussions and activities
- [ ] **Exit Ticket**: Students demonstrate understanding of key concepts

### Summative Assessment Opportunities
- **Portfolio Entry**: Save first program as portfolio starting point
- **Reflection Journal**: Students write about their first programming experience
- **Peer Teaching**: Advanced students help those still struggling

## Differentiation Strategies

### For Struggling Learners
- **Pair Programming**: Partner with more confident students
- **Template Provided**: Give partially completed programs to modify
- **Visual Aids**: Use flowcharts to show program flow
- **Extended Time**: Allow extra time for installation and typing

### For Advanced Learners
- **Extension Challenge**: Create programs with multiple functions
- **Help Others**: Assist classmates with installation or coding
- **Exploration**: Try more complex print statements or mathematical expressions
- **Research**: Look ahead at upcoming tutorial content

### For English Language Learners
- **Vocabulary Support**: Pre-teach key terms (program, function, print)
- **Visual Examples**: Use diagrams and pictures to explain concepts
- **Peer Translation**: Pair with bilingual students when possible
- **Simplified Language**: Use clear, direct instructions

## Common Challenges and Solutions

### Technical Issues
**Problem**: Installation fails
- **Solution**: Use pre-installed backup computers
- **Prevention**: Test installation on all computers before class

**Problem**: Program won't run
- **Solution**: Check for common typos (missing quotes, semicolons)
- **Teaching Moment**: Show how to read error messages

### Conceptual Difficulties
**Problem**: Students don't understand what programming is
- **Solution**: Use more concrete analogies (recipes, directions, instructions)
- **Extension**: Have students write "programs" for everyday tasks

**Problem**: Students are intimidated by syntax
- **Solution**: Emphasize that syntax can be learned, focus on logic
- **Reassurance**: "Everyone makes syntax errors, even professional programmers"

## Materials and Handouts

### Student Handout: "My First Program Checklist"
```
□ Open terminal/command prompt
□ Check if Teach is installed (teach --help)
□ Create new file called hello.teach
□ Type the Hello World program
□ Save the file
□ Run the program (teach hello.teach)
□ See "Hello, World!" printed
□ Modify program with my name
□ Add comment with my name
□ Try interactive mode
□ Share my program with a partner
```

### Programming Vocabulary Sheet
- **Program**: A set of instructions for a computer
- **Function**: A named group of instructions that perform a task
- **Print**: A command that displays text on the screen
- **Comment**: Notes in code that explain what the code does (starts with //)
- **REPL**: Interactive mode where you can try code immediately
- **Syntax**: The rules for how to write code in a programming language

## Homework/Extension Activities

### Optional Homework
- **Interview Assignment**: Ask a family member about how they use technology and identify 3 examples of programming in their daily life
- **Exploration**: Try creating different print statements in interactive mode
- **Journal Entry**: Write about what they enjoyed most about programming today

### Preparation for Next Lesson
- **Review**: What is a variable? (connect to algebra)
- **Preview**: Next lesson will teach how to store and use information in programs

## Assessment Rubric

| Criteria | Excellent (4) | Proficient (3) | Developing (2) | Beginning (1) |
|----------|---------------|----------------|----------------|---------------|
| **Installation** | Independently installs and runs Teach | Installs Teach with minimal help | Needs significant help installing | Unable to install even with help |
| **First Program** | Types, runs, and modifies program independently | Types and runs program, needs help modifying | Types program but needs help running it | Needs help with all steps |
| **Understanding** | Can explain what programming is and give examples | Can explain what programming is | Has basic understanding of programming | Little understanding of programming concepts |
| **Participation** | Actively engages, helps others, asks good questions | Participates well, stays on task | Some participation, mostly on task | Limited participation, needs redirection |

## Reflection and Notes

### Post-Lesson Teacher Reflection
- What worked well in this lesson?
- What would you change for next time?
- Which students need additional support?
- How can you build on today's success?

### Notes for Next Lesson
- Students who may need extra help with variables
- Technical issues to address before next class
- Enthusiasm level and engagement strategies that worked
- Timing adjustments needed

---

**Teacher Tips:**
- **Energy is contagious**: Your excitement about programming will transfer to students
- **Celebrate small wins**: Every working program is an achievement
- **Normalize errors**: Mistakes are part of learning programming
- **Stay flexible**: Be ready to adapt timing based on technical issues or student needs

> This lesson plan is part of the comprehensive instructor resources for the Teach Programming Language.