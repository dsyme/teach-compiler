# Control Flow Tutorial

This folder contains examples that teach you how to control the flow of your program using conditional statements and loops.

## conditionals.teach

Introduction to if/else statements and conditional logic.

**What you'll learn:**
- How to use if statements
- How to use else statements
- How to chain conditions with else if
- How to make decisions in your program
- Comparison operators

**How to run:**
```bash
teach conditionals.teach
```

## loops.teach

Introduction to loops for repeating code.

**What you'll learn:**
- How to use while loops
- How to control loop execution
- How to use loops for counting
- How to use loops for calculations
- How to avoid infinite loops

**How to run:**
```bash
teach loops.teach
```

## Key Concepts

### If Statements
Make decisions in your program:
```teach
if (condition) {
    // code to execute if condition is true
}
```

### If-Else Statements
Handle both true and false cases:
```teach
if (condition) {
    // code for true case
} else {
    // code for false case
}
```

### Else If Chains
Handle multiple conditions:
```teach
if (condition1) {
    // code for condition1
} else if (condition2) {
    // code for condition2
} else {
    // code for all other cases
}
```

### Comparison Operators
Compare values in conditions:
- `==` equals
- `!=` not equals
- `<` less than
- `>` greater than
- `<=` less than or equal
- `>=` greater than or equal

### While Loops
Repeat code while a condition is true:
```teach
while (condition) {
    // code to repeat
    // make sure to update condition!
}
```

### Loop Variables
Use variables to control loops:
```teach
var i = 1;
while (i <= 10) {
    print(i);
    i = i + 1;  // increment counter
}
```

### Important Loop Tips
1. **Always update the loop variable** to avoid infinite loops
2. **Use meaningful variable names** for loop counters
3. **Check your conditions** to ensure they eventually become false
4. **Test with small values** before using large ranges