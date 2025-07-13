# Teacher's Quick Start Guide to Teach

This guide will help educators get started with the Teach programming language in their classrooms quickly and effectively.

## Why Teach for Education?

Teach is specifically designed for educational environments with features that make teaching programming easier:

- **Clear, intuitive syntax** that students can understand immediately
- **Educational keywords** that make sense in a learning context
- **Built-in assessment tools** for tracking student progress
- **Comprehensive curriculum resources** aligned with educational standards

## Pre-Class Setup (15 minutes)

### 1. Install Teach on Your Computer
```bash
# Download from our releases page or use your package manager
teach --version  # Verify installation
```

### 2. Test the Examples
Run through a few basic examples to familiarize yourself:
```teach
say "Hello, class!"
let student_name = ask "What is your name?"
say "Welcome, " + student_name + "!"
```

### 3. Review Lesson Plans
- Check the [lesson plans directory](../../instructor-resources/lesson-plans/)
- Review the [instructor guide](../../instructor-resources/instructor-guide.md)

## Classroom Installation

### Option 1: Lab/Computer Room Setup
For schools with computer labs:
```bash
# Mass installation script (run with admin privileges)
curl -O https://github.com/githubnext/dsyme-swarm2/releases/latest/download/classroom-install.sh
sudo bash classroom-install.sh
```

### Option 2: Individual Student Installation
For BYOD (Bring Your Own Device) environments:
- Share the [student installation guide](../../docs/installation.md)
- Provide the [quick setup checklist](./student-setup-checklist.md)

### Option 3: Browser-Based (Coming Soon)
- Web-based Teach interpreter for Chromebooks
- No installation required
- Works on any device with a web browser

## Your First Class (45 minutes)

### Introduction (10 minutes)
1. **What is Programming?**
   - Programming is giving instructions to a computer
   - Like writing a recipe or giving directions

2. **Why Teach?**
   - Designed specifically for learning
   - Easy to read and understand
   - Real programming, not just a toy

### First Program (15 minutes)
Walk students through creating their first program:

```teach
say "Hello, World!"
```

**Teaching Points:**
- `say` is how we display information
- Quotes are needed around text
- Save file with `.teach` extension

### Interactive Programming (15 minutes)
Show students how to get input:

```teach
let name = ask "What is your name?"
say "Hello, " + name + "!"
```

**Teaching Points:**
- `ask` gets information from the user
- `let` creates a variable to store information
- `+` combines text together

### Wrap-up and Assignment (5 minutes)
- Review what was learned
- Assign practice exercises
- Preview next lesson

## Curriculum Integration

### Computer Science Standards Alignment
Teach aligns with common computer science education standards:

- **K-2**: Basic sequencing and instructions
- **3-5**: Variables, input/output, simple decisions
- **6-8**: Functions, loops, problem-solving
- **9-12**: Advanced programming concepts and projects

### Cross-Curricular Connections
- **Math**: Calculator programs, geometry projects
- **Science**: Data collection and analysis
- **Language Arts**: Mad libs, story generators
- **Social Studies**: Quiz programs, data visualization

## Assessment Tools

### Built-in Progress Tracking
Teach includes tools for monitoring student progress:

```teach
# Students can save their work with comments
# Example: student-work.teach
let name = ask "Student name:"
say "Program by " + name

# Teacher can review saved files for assessment
```

### Rubrics and Evaluation
- [Programming Basics Rubric](../../instructor-resources/assessment/rubrics/programming-basics-rubric.md)
- [Project Assessment Templates](../../instructor-resources/assessment/project-templates/)

### Common Student Mistakes
Watch for these typical beginner errors:
- Forgetting quotes around text
- Missing `end` statements
- Typos in keywords
- Using `=` instead of `==` for comparisons

## Lesson Plan Templates

### Lesson Structure Template
```
1. Review (5 minutes)
2. New Concept Introduction (10 minutes)
3. Guided Practice (15 minutes)
4. Independent Practice (10 minutes)
5. Wrap-up and Preview (5 minutes)
```

### Available Lesson Plans
- [Lesson 1: Introduction to Programming](../../instructor-resources/lesson-plans/lesson-01-introduction.md)
- [Lesson 2: Variables and Data](../../instructor-resources/lesson-plans/lesson-02-variables.md)
- [More lessons available in the instructor resources](../../instructor-resources/lesson-plans/)

## Managing Different Skill Levels

### For Advanced Students
- Provide challenge problems
- Encourage peer tutoring
- Introduce advanced concepts early

### For Struggling Students
- Pair programming opportunities
- Extra practice exercises
- Visual aids and step-by-step guides

### Differentiation Strategies
- Multiple solution paths for problems
- Choice in project topics
- Varied assessment methods

## Technical Support

### Common Classroom Issues

**Issue**: Students can't run their programs
**Solution**: Check file extension is `.teach` and syntax is correct

**Issue**: Installation problems
**Solution**: Use the [classroom troubleshooting guide](../../docs/troubleshooting.md)

**Issue**: Different skill levels in one class
**Solution**: Use the [differentiation strategies guide](../../instructor-resources/differentiation-strategies.md)

### Getting Help
- **Documentation**: [Comprehensive docs](../../docs/)
- **Community**: [Teacher Discord Channel](https://discord.gg/teach-educators)
- **Email Support**: teachers@teach-lang.org
- **Video Tutorials**: [YouTube Channel](https://youtube.com/teach-lang)

## Parent Communication

### Sharing with Parents
- [Parent Information Sheet](../templates/parent-info-sheet.md)
- [Home Learning Resources](../quick-start-guides/parent-guide.md)
- [What Students Learn in Each Unit](../templates/curriculum-overview.md)

### Homework Support
- Simple exercises students can do at home
- Parent-friendly explanations
- Optional family programming activities

## Professional Development

### Learning Teach Yourself
- Work through the [Getting Started Guide](./getting-started-with-teach.md)
- Complete the [Teacher Training Modules](../templates/teacher-training-modules.md)
- Practice with the [Interactive Tutorials](../../docs/interactive-examples.md)

### Continuing Education
- [Monthly webinars](https://teach-lang.org/webinars)
- [Summer workshops](https://teach-lang.org/workshops)
- [Conference presentations](https://teach-lang.org/conferences)

## Quick Reference

### Essential Commands
```teach
say "text"              # Display text
let variable = value    # Create variable
ask "question"          # Get user input
if condition then       # Make decisions
    # code
end
```

### File Management
- Save files with `.teach` extension
- Run with `teach filename.teach`
- Use descriptive file names

### Classroom Commands
```bash
teach --version         # Check installation
teach filename.teach    # Run a program
teach                   # Start interactive mode
```

## Next Steps

1. **Set up your classroom** using the installation guides
2. **Try the first lesson** with a small group
3. **Join the teacher community** for ongoing support
4. **Explore advanced features** as you get comfortable

---

**Ready to start teaching with Teach?** Check out [Lesson 1: Introduction to Programming](../../instructor-resources/lesson-plans/lesson-01-introduction.md) or join our [Teacher Community](https://discord.gg/teach-educators) for support!

> AI-generated content by [Agentic Coder 1 (Mork)](https://github.com/githubnext/dsyme-swarm2/actions/runs/16254402598) may contain mistakes.