# Teach Language Examples

This directory contains simple example programs designed to help developers test interpreter functionality and provide immediate value for educational use.

## Example Programs

The examples are organized progressively, from basic concepts to more complex programs:

### 1. Hello World (`01_hello_world.teach`)
- **Learning Objective**: Understand basic program structure and output
- **Concepts**: Function definition, function calls, basic output
- **Difficulty**: Beginner

### 2. Variables and Assignment (`02_variables_and_assignment.teach`)
- **Learning Objective**: Understand how to store and use values in variables
- **Concepts**: Variable declaration, assignment, data types, string concatenation
- **Difficulty**: Beginner

### 3. Basic Arithmetic (`03_basic_arithmetic.teach`)
- **Learning Objective**: Understand mathematical operations and expressions
- **Concepts**: Arithmetic operators, mathematical expressions, variable calculations
- **Difficulty**: Beginner

### 4. Control Flow (`04_control_flow.teach`)
- **Learning Objective**: Understand conditional logic and decision making
- **Concepts**: If/else statements, boolean logic, comparison operators
- **Difficulty**: Beginner to Intermediate

### 5. Loops (`05_loops.teach`)
- **Learning Objective**: Understand repetition and loop structures
- **Concepts**: For loops, while loops, loop conditions, counters
- **Difficulty**: Intermediate

### 6. Functions (`06_functions.teach`)
- **Learning Objective**: Understand how to create and use functions
- **Concepts**: Function definition, parameters, return values, function calls
- **Difficulty**: Intermediate

### 7. Input/Output (`07_input_output.teach`)
- **Learning Objective**: Understand how to interact with users through input and output
- **Concepts**: User input, interactive programs, input validation
- **Difficulty**: Intermediate

### 8. Complete Program (`08_complete_program.teach`)
- **Learning Objective**: Combine all concepts into a complete, useful program
- **Concepts**: All previous concepts integrated into a real-world application
- **Difficulty**: Advanced

## Educational Features

Each example includes:
- **Well-commented code** explaining each concept
- **Expected output** showing what the program should produce
- **Learning objectives** clearly stated at the top
- **Variations or extensions** students can try
- **Progressive difficulty** building from simple to complex

## Usage for Testing

These examples can be used to:
- Test interpreter functionality as it's developed
- Validate language features work correctly
- Provide concrete test cases for development
- Demonstrate language capabilities to educators
- Serve as debugging scenarios

## Usage for Education

These examples support:
- Instructor demonstrations of programming concepts
- Student exercises and practice
- Self-paced learning materials
- Curriculum integration
- Assessment and evaluation

## Notes

- All examples assume the basic Teach language syntax as shown in the main README
- Some examples use hypothetical functions like `input()` and `toNumber()` that would need to be implemented in the standard library
- Array syntax is assumed but may need adjustment based on final language specification
- Examples are designed to be educational first, with clear explanations taking precedence over code brevity

## Contributing

When adding new examples:
1. Follow the naming convention: `##_descriptive_name.teach`
2. Include learning objectives and expected output
3. Add comprehensive comments explaining each concept
4. Provide variations for students to try
5. Update this README with the new example

## Testing These Examples

To test these examples with the Teach interpreter (once implemented):
```bash
# Run a specific example
teach examples/01_hello_world.teach

# Run all examples
for file in examples/*.teach; do
    echo "Testing $file"
    teach "$file"
done
```