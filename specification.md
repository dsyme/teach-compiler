# Teach Programming Language - Specification

## Overview

This document provides the formal specification for the Teach programming language, including grammar, syntax, semantics, and standard library interfaces.

## Language Design Goals

- **Readability**: Code should be self-documenting and easy to understand
- **Simplicity**: Minimal syntax with maximum expressive power
- **Educational Value**: Every feature serves a clear pedagogical purpose
- **Error Clarity**: Meaningful error messages that guide learning

## Lexical Analysis

### Keywords
```
function    if        else      while     for       return
true        false     null      and       or        not
print       input     let       const     break     continue
```

### Operators
```
Arithmetic: +, -, *, /, %
Comparison: ==, !=, <, <=, >, >=
Logical: and, or, not
Assignment: =, +=, -=, *=, /=, %=
```

### Literals
```
Numbers: 42, 3.14, -7
Strings: "hello", 'world', "multi\nline"
Booleans: true, false
Null: null
```

### Identifiers
- Start with letter or underscore
- Followed by letters, digits, or underscores
- Case-sensitive
- Cannot be keywords

### Comments
```
// Single-line comment
/* Multi-line
   comment */
```

## Grammar

### Program Structure
```
program ::= statement*

statement ::= expression_statement
           | declaration_statement
           | if_statement
           | while_statement
           | for_statement
           | return_statement
           | break_statement
           | continue_statement
           | block_statement

block_statement ::= "{" statement* "}"
```

### Declarations
```
declaration_statement ::= function_declaration
                       | variable_declaration

function_declaration ::= "function" IDENTIFIER "(" parameter_list? ")" block_statement

parameter_list ::= IDENTIFIER ("," IDENTIFIER)*

variable_declaration ::= ("let" | "const") IDENTIFIER ("=" expression)? ";"
```

### Expressions
```
expression ::= assignment_expression

assignment_expression ::= logical_or_expression
                       | IDENTIFIER assignment_operator assignment_expression

assignment_operator ::= "=" | "+=" | "-=" | "*=" | "/=" | "%="

logical_or_expression ::= logical_and_expression ("or" logical_and_expression)*

logical_and_expression ::= equality_expression ("and" equality_expression)*

equality_expression ::= relational_expression (("==" | "!=") relational_expression)*

relational_expression ::= additive_expression (("<" | "<=" | ">" | ">=") additive_expression)*

additive_expression ::= multiplicative_expression (("+" | "-") multiplicative_expression)*

multiplicative_expression ::= unary_expression (("*" | "/" | "%") unary_expression)*

unary_expression ::= ("not" | "-" | "+") unary_expression
                  | call_expression

call_expression ::= primary_expression ("(" argument_list? ")")*

argument_list ::= expression ("," expression)*

primary_expression ::= IDENTIFIER
                    | literal
                    | "(" expression ")"
                    | array_literal

literal ::= NUMBER | STRING | BOOLEAN | NULL

array_literal ::= "[" (expression ("," expression)*)? "]"
```

### Control Flow
```
if_statement ::= "if" "(" expression ")" statement ("else" statement)?

while_statement ::= "while" "(" expression ")" statement

for_statement ::= "for" "(" (variable_declaration | expression_statement | ";")
                          expression? ";"
                          expression? ")" statement

return_statement ::= "return" expression? ";"

break_statement ::= "break" ";"

continue_statement ::= "continue" ";"
```

## Data Types

### Primitive Types

#### Number
- 64-bit floating point
- Supports integers and decimals
- Special values: `Infinity`, `-Infinity`, `NaN`

#### String
- Unicode text sequences
- Immutable
- Escape sequences: `\n`, `\t`, `\"`, `\'`, `\\`

#### Boolean
- Values: `true`, `false`
- Truthy/falsy conversion rules

#### Null
- Represents absence of value
- Single value: `null`

### Composite Types

#### Array
- Ordered collection of values
- Dynamic size
- Mixed types allowed
- Zero-indexed

#### Function
- First-class values
- Can be assigned to variables
- Can be passed as arguments
- Support closures

## Semantic Rules

### Variable Declaration and Scoping
- `let` creates mutable variables
- `const` creates immutable variables
- Block scoping rules
- Variables must be declared before use
- No hoisting

### Function Semantics
- Functions are first-class values
- Support lexical scoping (closures)
- Parameters are passed by value
- Return `null` if no explicit return

### Type Coercion
- Minimal implicit type conversion
- Explicit conversion functions provided
- String concatenation with `+` operator
- Arithmetic operations require numbers

### Error Handling
- Runtime errors halt execution
- Clear error messages with location information
- Built-in error types: `SyntaxError`, `TypeError`, `ReferenceError`

## Standard Library

### Core Functions

#### Input/Output
```
print(value) -> null
    Outputs value to console

input(prompt?) -> string
    Reads line from user input
    Optional prompt message

println(value) -> null
    Outputs value followed by newline
```

#### Type Checking
```
typeof(value) -> string
    Returns type name: "number", "string", "boolean", "null", "array", "function"

isNumber(value) -> boolean
    Tests if value is a number

isString(value) -> boolean
    Tests if value is a string

isBoolean(value) -> boolean
    Tests if value is a boolean

isNull(value) -> boolean
    Tests if value is null

isArray(value) -> boolean
    Tests if value is an array

isFunction(value) -> boolean
    Tests if value is a function
```

#### Type Conversion
```
toNumber(value) -> number
    Converts value to number, throws error if impossible

toString(value) -> string
    Converts value to string representation

toBoolean(value) -> boolean
    Converts value to boolean using truthiness rules
```

#### String Functions
```
length(string) -> number
    Returns length of string

substring(string, start, end?) -> string
    Returns substring from start to end (exclusive)

indexOf(string, search) -> number
    Returns index of first occurrence of search string, -1 if not found

toUpperCase(string) -> string
    Returns string in uppercase

toLowerCase(string) -> string
    Returns string in lowercase

trim(string) -> string
    Returns string with leading and trailing whitespace removed
```

#### Array Functions
```
length(array) -> number
    Returns length of array

push(array, value) -> null
    Adds value to end of array

pop(array) -> value
    Removes and returns last element

insert(array, index, value) -> null
    Inserts value at specified index

remove(array, index) -> value
    Removes and returns element at index

indexOf(array, value) -> number
    Returns index of first occurrence of value, -1 if not found

join(array, separator?) -> string
    Joins array elements into string with separator
```

#### Mathematical Functions
```
abs(number) -> number
    Returns absolute value

max(number...) -> number
    Returns maximum of arguments

min(number...) -> number
    Returns minimum of arguments

round(number) -> number
    Rounds to nearest integer

floor(number) -> number
    Rounds down to integer

ceil(number) -> number
    Rounds up to integer

sqrt(number) -> number
    Returns square root

pow(base, exponent) -> number
    Returns base raised to exponent

random() -> number
    Returns random number between 0 and 1

randomInt(min, max) -> number
    Returns random integer between min and max (inclusive)
```

## Error Handling

### Error Types
- **SyntaxError**: Malformed code
- **TypeError**: Type mismatch
- **ReferenceError**: Undefined variable
- **RangeError**: Index out of bounds
- **ArgumentError**: Wrong number of arguments

### Error Messages
Error messages follow the format:
```
ErrorType: Description
  at line X, column Y
```

Examples:
```
SyntaxError: Unexpected token '}'
  at line 5, column 12

TypeError: Cannot call non-function value
  at line 8, column 3

ReferenceError: Variable 'x' is not defined
  at line 10, column 5
```

## Implementation Guidelines

### Interpreter Requirements
- Single-pass compilation to bytecode
- Stack-based virtual machine
- Garbage collection for memory management
- Source location tracking for error reporting

### Performance Considerations
- Optimize for readability over performance
- Acceptable performance for educational use cases
- Memory usage appropriate for typical classroom computers

### Platform Support
- Windows, macOS, Linux
- Web browsers (via WebAssembly or JavaScript transpilation)
- Mobile platforms (future consideration)

## Language Evolution

### Version Numbering
- Semantic versioning: MAJOR.MINOR.PATCH
- Backward compatibility within major versions
- Clear migration guides for breaking changes

### Feature Addition Process
1. Educational value assessment
2. Community feedback period
3. Prototype implementation
4. Classroom testing
5. Formal specification update

## Conclusion

This specification provides the foundation for implementing the Teach programming language. The design prioritizes clarity, simplicity, and educational value while maintaining the power needed for meaningful programming instruction.

All implementation decisions should be evaluated against the core educational goals and the principle that learning comes first.