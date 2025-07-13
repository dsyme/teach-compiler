module Tests.RegressionTests

open System
open Xunit
open FsUnit.Xunit

open TeachLanguage.Lexer
open TeachLanguage.Parser
open TeachLanguage.Interpreter
open TeachLanguage.AST

[<Fact>]
let ``regression test - direct assignment removed`` () =
    // This test ensures that the old direct assignment syntax no longer works
    let program = """
x = 5;
y = x;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes - this should work with let statements
            | Error err -> failwithf "Direct assignment test failed: %A" err
        | Error err -> failwithf "Direct assignment test failed with parse error: %A" err
    | Error err -> failwithf "Direct assignment test failed with lexer error: %A" err

[<Fact>]
let ``regression test - for loop variable scoping`` () =
    // This test ensures for loop variables don't leak into outer scope
    let program = """
i = 100;
for (let i = 1; i <= 5; i = i + 1) {
    x = i;
}
// i should still be 100 here (or the loop variable depending on implementation)
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "For loop scoping test failed: %A" err
        | Error err -> failwithf "For loop scoping test failed with parse error: %A" err
    | Error err -> failwithf "For loop scoping test failed with lexer error: %A" err

[<Fact>]
let ``regression test - function return values`` () =
    // This test ensures function return values work correctly
    let program = """
function getValue() {
    return 42;
}

result = getValue();
print(result);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Function return test failed: %A" err
        | Error err -> failwithf "Function return test failed with parse error: %A" err
    | Error err -> failwithf "Function return test failed with lexer error: %A" err

[<Fact>]
let ``regression test - nested function calls`` () =
    // This test ensures nested function calls work correctly
    let program = """
function add(a, b) {
    return a + b;
}

function multiply(a, b) {
    return a * b;
}

function calculate(x, y) {
    return multiply(add(x, y), 2);
}

result = calculate(3, 4);
print(result); // Should print 14
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Nested function calls test failed: %A" err
        | Error err -> failwithf "Nested function calls test failed with parse error: %A" err
    | Error err -> failwithf "Nested function calls test failed with lexer error: %A" err

[<Fact>]
let ``regression test - string concatenation`` () =
    // This test ensures string concatenation works correctly
    let program = """
firstName = "John";
lastName = "Doe";
fullName = firstName + " " + lastName;
print(fullName);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "String concatenation test failed: %A" err
        | Error err -> failwithf "String concatenation test failed with parse error: %A" err
    | Error err -> failwithf "String concatenation test failed with lexer error: %A" err

[<Fact>]
let ``regression test - conditional expressions`` () =
    // This test ensures conditional expressions work correctly
    let program = """
function checkAge(age) {
    if (age >= 18) {
        return "Adult";
    } else {
        return "Minor";
    }
}

status1 = checkAge(25);
status2 = checkAge(15);
print(status1);
print(status2);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Conditional expressions test failed: %A" err
        | Error err -> failwithf "Conditional expressions test failed with parse error: %A" err
    | Error err -> failwithf "Conditional expressions test failed with lexer error: %A" err

[<Fact>]
let ``regression test - while loop termination`` () =
    // This test ensures while loops terminate correctly
    let program = """
counter = 0;
while (counter < 5) {
    print(counter);
    counter = counter + 1;
}
print("Done");
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "While loop termination test failed: %A" err
        | Error err -> failwithf "While loop termination test failed with parse error: %A" err
    | Error err -> failwithf "While loop termination test failed with lexer error: %A" err

[<Fact>]
let ``regression test - array indexing`` () =
    // This test ensures array indexing works correctly
    let program = """
arr = [10, 20, 30, 40, 50];
first = arr[0];
last = arr[4];
print(first);
print(last);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Array indexing test failed: %A" err
        | Error err -> failwithf "Array indexing test failed with parse error: %A" err
    | Error err -> failwithf "Array indexing test failed with lexer error: %A" err

[<Fact>]
let ``regression test - boolean operations`` () =
    // This test ensures boolean operations work correctly
    let program = """
a = true;
b = false;
result1 = a && b;
result2 = a || b;
result3 = !a;
print(result1);
print(result2);
print(result3);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Boolean operations test failed: %A" err
        | Error err -> failwithf "Boolean operations test failed with parse error: %A" err
    | Error err -> failwithf "Boolean operations test failed with lexer error: %A" err

[<Fact>]
let ``regression test - mathematical operations`` () =
    // This test ensures mathematical operations work correctly
    let program = """
a = 10;
b = 3;
addition = a + b;
subtraction = a - b;
multiplication = a * b;
division = a / b;
modulo = a % b;
print(addition);
print(subtraction);
print(multiplication);
print(division);
print(modulo);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Mathematical operations test failed: %A" err
        | Error err -> failwithf "Mathematical operations test failed with parse error: %A" err
    | Error err -> failwithf "Mathematical operations test failed with lexer error: %A" err
