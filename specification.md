# Teach Language Specification

## Overview

This document provides the formal specification for the Teach programming language, including grammar, syntax, semantics, and standard library interfaces. This specification serves as the authoritative guide for interpreter implementation and educational material development.

## Language Grammar

### Lexical Elements

#### Comments
```
SingleLineComment: '//' any_character* newline
```

#### Keywords
```
Keywords: 'var' | 'function' | 'return' | 'if' | 'else' | 'for' | 'while' | 'true' | 'false'
```

#### Identifiers
```
Identifier: letter (letter | digit | '_')*
letter: 'a'..'z' | 'A'..'Z'
digit: '0'..'9'
```

#### Literals
```
NumberLiteral: digit+ ('.' digit+)?
StringLiteral: '"' (any_character - '"')* '"'
BooleanLiteral: 'true' | 'false'
ArrayLiteral: '[' (Expression (',' Expression)*)? ']'
```

#### Operators
```
ArithmeticOperators: '+' | '-' | '*' | '/' | '%'
ComparisonOperators: '==' | '!=' | '<' | '>' | '<=' | '>='
LogicalOperators: '&&' | '||' | '!'
AssignmentOperator: '='
```

#### Punctuation
```
Punctuation: '(' | ')' | '{' | '}' | '[' | ']' | ',' | ';'
```

### Syntax Grammar

#### Program Structure
```
Program: Statement*

Statement: 
    | VariableDeclaration
    | FunctionDeclaration
    | ExpressionStatement
    | IfStatement
    | ForStatement
    | WhileStatement
    | ReturnStatement
    | BlockStatement
```

#### Variable Declaration
```
VariableDeclaration: 'var' Identifier ('=' Expression)? ';'
```

#### Function Declaration
```
FunctionDeclaration: 'function' Identifier '(' ParameterList? ')' BlockStatement

ParameterList: Identifier (',' Identifier)*
```

#### Statements
```
ExpressionStatement: Expression ';'

IfStatement: 'if' '(' Expression ')' Statement ('else' Statement)?

ForStatement: 'for' '(' VariableDeclaration Expression ';' Expression ')' Statement

WhileStatement: 'while' '(' Expression ')' Statement

ReturnStatement: 'return' Expression? ';'

BlockStatement: '{' Statement* '}'
```

#### Expressions
```
Expression: 
    | AssignmentExpression
    | LogicalOrExpression

AssignmentExpression: 
    | Identifier '=' Expression
    | LogicalOrExpression

LogicalOrExpression: 
    | LogicalOrExpression '||' LogicalAndExpression
    | LogicalAndExpression

LogicalAndExpression: 
    | LogicalAndExpression '&&' EqualityExpression
    | EqualityExpression

EqualityExpression: 
    | EqualityExpression ('==' | '!=') RelationalExpression
    | RelationalExpression

RelationalExpression: 
    | RelationalExpression ('<' | '>' | '<=' | '>=') AdditiveExpression
    | AdditiveExpression

AdditiveExpression: 
    | AdditiveExpression ('+' | '-') MultiplicativeExpression
    | MultiplicativeExpression

MultiplicativeExpression: 
    | MultiplicativeExpression ('*' | '/' | '%') UnaryExpression
    | UnaryExpression

UnaryExpression: 
    | ('!' | '-') UnaryExpression
    | PostfixExpression

PostfixExpression: 
    | PostfixExpression '[' Expression ']'
    | PostfixExpression '(' ArgumentList? ')'
    | PrimaryExpression

PrimaryExpression: 
    | Identifier
    | NumberLiteral
    | StringLiteral
    | BooleanLiteral
    | ArrayLiteral
    | '(' Expression ')'

ArgumentList: Expression (',' Expression)*
```

## Data Types

### Primitive Types

#### Number
- **Description:** Represents both integers and floating-point numbers
- **Range:** IEEE 754 double-precision floating-point
- **Examples:** `42`, `3.14159`, `-17`, `0.5`
- **Operations:** Arithmetic operators (+, -, *, /, %), comparison operators

#### String
- **Description:** Sequence of Unicode characters
- **Representation:** UTF-8 encoded
- **Examples:** `"Hello, World!"`, `"Alice"`, `""`
- **Operations:** String concatenation (+), comparison operators, indexing

#### Boolean
- **Description:** Logical true/false values
- **Values:** `true`, `false`
- **Operations:** Logical operators (&&, ||, !), comparison operators

#### Array
- **Description:** Ordered collection of values
- **Indexing:** Zero-based indexing
- **Examples:** `[1, 2, 3]`, `["apple", "banana", "cherry"]`, `[]`
- **Operations:** Indexing ([]), assignment, length property

### Type Conversion

#### Implicit Conversions
- **Number to String:** Automatic in string concatenation contexts
- **Boolean to String:** `true` becomes `"true"`, `false` becomes `"false"`

#### Explicit Conversions
- **String to Number:** `toNumber(string)` function
- **Number to String:** Automatic in string contexts
- **Any to Boolean:** Falsy values: `false`, `0`, `""`, empty array; all others are truthy

## Variables and Scope

### Variable Declaration
```teach
var name = "Alice";
var age = 25;
var isStudent = true;
var scores = [85, 92, 78];
```

### Scope Rules
- **Global Scope:** Variables declared outside functions
- **Function Scope:** Variables declared inside functions
- **Block Scope:** Variables declared inside blocks (for, while, if)
- **Parameter Scope:** Function parameters are local to the function

### Variable Lifetime
- **Global Variables:** Live for the entire program execution
- **Local Variables:** Live from declaration to end of scope
- **Parameters:** Live during function execution

## Functions

### Function Declaration
```teach
function functionName(param1, param2) {
    // function body
    return value; // optional
}
```

### Function Calls
```teach
functionName(arg1, arg2);
var result = functionName(arg1, arg2);
```

### Return Values
- Functions can return a value using the `return` statement
- Functions without explicit return statements return `undefined`
- Multiple return statements are allowed

### Parameter Passing
- **Pass by Value:** Primitive types are passed by value
- **Pass by Reference:** Arrays are passed by reference

## Control Flow

### Conditional Statements

#### If Statement
```teach
if (condition) {
    // statements
}
```

#### If-Else Statement
```teach
if (condition) {
    // statements
} else {
    // alternative statements
}
```

#### If-Else-If Chain
```teach
if (condition1) {
    // statements
} else if (condition2) {
    // statements
} else {
    // default statements
}
```

### Loop Statements

#### For Loop
```teach
for (var i = 0; i < 10; i = i + 1) {
    // loop body
}
```

#### While Loop
```teach
while (condition) {
    // loop body
}
```

### Loop Control
- **Break:** Exit loop early (if supported)
- **Continue:** Skip to next iteration (if supported)

## Operators

### Arithmetic Operators
- **Addition:** `+` (also used for string concatenation)
- **Subtraction:** `-`
- **Multiplication:** `*`
- **Division:** `/`
- **Modulo:** `%`

### Comparison Operators
- **Equality:** `==`
- **Inequality:** `!=`
- **Less Than:** `<`
- **Greater Than:** `>`
- **Less Than or Equal:** `<=`
- **Greater Than or Equal:** `>=`

### Logical Operators
- **Logical AND:** `&&`
- **Logical OR:** `||`
- **Logical NOT:** `!`

### Assignment Operators
- **Assignment:** `=`

### Operator Precedence (highest to lowest)
1. `()` - Parentheses
2. `[]` - Array indexing
3. `!`, `-` - Unary operators
4. `*`, `/`, `%` - Multiplicative
5. `+`, `-` - Additive
6. `<`, `>`, `<=`, `>=` - Relational
7. `==`, `!=` - Equality
8. `&&` - Logical AND
9. `||` - Logical OR
10. `=` - Assignment

## Standard Library

### Input/Output Functions

#### print(value)
- **Description:** Outputs a value to the console
- **Parameters:** `value` - any type to be printed
- **Return Value:** `undefined`
- **Examples:**
  ```teach
  print("Hello, World!");
  print(42);
  print(true);
  ```

#### input()
- **Description:** Reads a line of text from user input
- **Parameters:** None
- **Return Value:** String containing user input
- **Examples:**
  ```teach
  var name = input();
  print("Hello, " + name + "!");
  ```

### Type Conversion Functions

#### toNumber(value)
- **Description:** Converts a string to a number
- **Parameters:** `value` - string to convert
- **Return Value:** Number representation of the string
- **Error Handling:** Returns `NaN` for invalid inputs
- **Examples:**
  ```teach
  var num = toNumber("42");
  var pi = toNumber("3.14159");
  ```

### Array Functions

#### length property
- **Description:** Returns the number of elements in an array
- **Access:** `arrayName.length`
- **Examples:**
  ```teach
  var arr = [1, 2, 3, 4, 5];
  var size = arr.length; // 5
  ```

## Error Handling

### Syntax Errors
- **Detection:** Compile-time
- **Reporting:** Line number and description of error
- **Recovery:** Program does not execute

### Runtime Errors
- **Array Index Out of Bounds:** Accessing invalid array indices
- **Type Errors:** Invalid operations on incompatible types
- **Function Call Errors:** Calling undefined functions or wrong number of arguments

### Error Messages
Error messages should be educational and helpful:
```
Error: Undefined variable 'userName' at line 15
Suggestion: Check if the variable is declared or if there's a typo in the name.

Error: Cannot divide by zero at line 23
Suggestion: Add a check to ensure the denominator is not zero before division.
```

## Language Semantics

### Program Execution
1. **Lexical Analysis:** Source code is tokenized
2. **Syntax Analysis:** Tokens are parsed into an Abstract Syntax Tree (AST)
3. **Semantic Analysis:** Type checking and scope resolution
4. **Execution:** AST is interpreted or compiled to target language

### Variable Initialization
- Variables declared without initialization have value `undefined`
- Variables must be declared before use
- Redeclaration of variables in the same scope is an error

### Function Semantics
- Functions are first-class values
- Functions can be called before their declaration (hoisting)
- Recursive function calls are supported
- Function parameters shadow global variables of the same name

### Type System
- **Dynamic Typing:** Variable types are determined at runtime
- **Type Coercion:** Automatic conversion in specific contexts
- **Type Checking:** Runtime type checking for operations

## Implementation Notes

### Interpreter Architecture
- **Lexer:** Tokenizes source code
- **Parser:** Builds Abstract Syntax Tree
- **Evaluator:** Executes AST nodes
- **Environment:** Manages variable scopes
- **Standard Library:** Implements built-in functions

### Memory Management
- **Garbage Collection:** Automatic memory management
- **Reference Counting:** For array and object management
- **Scope Management:** Automatic cleanup of local variables

### Performance Considerations
- **Optimization:** Focus on educational clarity over performance
- **Debugging Support:** Maintain source line information
- **Error Recovery:** Graceful handling of runtime errors

## Extension Points

### Future Language Features
- **Object-Oriented Programming:** Classes and objects
- **Advanced Data Structures:** Maps, sets, etc.
- **File I/O:** Reading and writing files
- **Graphics:** Simple drawing capabilities
- **Networking:** Basic HTTP requests

### Standard Library Extensions
- **Math Library:** Advanced mathematical functions
- **String Library:** String manipulation utilities
- **Date/Time Library:** Date and time operations
- **Utility Functions:** Common programming utilities

## Compliance and Testing

### Language Compliance
- Implementations must support all features defined in this specification
- Error messages should be educational and helpful
- Performance is secondary to educational value

### Test Suite
- **Syntax Tests:** Valid and invalid syntax examples
- **Semantic Tests:** Type checking and scope resolution
- **Runtime Tests:** Execution behavior verification
- **Error Tests:** Proper error handling and reporting

### Validation
- **Parser Validation:** Ensure grammar is correctly implemented
- **Interpreter Validation:** Verify semantic correctness
- **Educational Validation:** Test with actual students and educators

## Conclusion

This specification provides a comprehensive foundation for implementing the Teach programming language. The focus on educational value, clear syntax, and helpful error messages makes Teach an ideal tool for learning programming concepts while building real-world problem-solving skills.

Implementers should prioritize educational effectiveness over performance optimization, ensuring that the language serves its primary purpose as a teaching tool that prepares students for success in their programming journey.