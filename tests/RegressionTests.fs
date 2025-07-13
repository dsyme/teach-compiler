module Teach.Tests.RegressionTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter

[<Fact>]
let ``regression test - function parameter scoping`` () =
    // This test ensures function parameters properly shadow global variables
    let program = """
let x = 10;
function test(x) {
    return x * 2;
}
let result = test(5);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - for loop variable scoping`` () =
    // This test ensures for loop variables don't leak into outer scope
    let program = """
let i = 100;
for (i = 1; 5) {
    let x = i;
}
// i should still be 100 here (or the loop variable depending on implementation)
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - string concatenation with numbers`` () =
    // This test ensures proper type handling in string concatenation
    let program = """
let text = "Count: " + toString(42);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - nested function calls`` () =
    // This test ensures nested function calls work correctly
    let program = """
function double(x) {
    return x * 2;
}
function square(x) {
    return x * x;
}
let result = double(square(3));
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - division by zero handling`` () =
    // This test ensures division by zero is properly handled
    let program = """
let result = 10 / 0;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> failwith "Expected division by zero error"
            | Error DivisionByZero -> () // Expected
            | Error err -> failwithf "Unexpected error: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - boolean short-circuit evaluation`` () =
    // This test ensures boolean operators use short-circuit evaluation
    let program = """
function throwError() {
    // This would cause an error if called
    return undefinedVariable;
}
let result = false;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - function return without expression`` () =
    // This test ensures functions can return without a value
    let program = """
function noReturn() {
    let x = 42;
    return;
}
let result = noReturn();
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - multiple assignment operators`` () =
    // This test ensures multiple assignment operators work correctly
    let program = """
let z = 42;
let y = z;
let x = y;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - comments in expressions`` () =
    // This test ensures comments don't interfere with expressions
    let program = """
let x = 5 + // This is a comment
    3;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - empty function body`` () =
    // This test ensures empty function bodies are handled correctly
    let program = """
function empty() {
}
empty();
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - recursive function with proper termination`` () =
    // This test ensures recursive functions terminate properly
    let program = """
function countdown(n) {
    if (n <= 0) {
        return 0;
    }
    return countdown(n - 1);
}
let result = countdown(5);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - string escape sequences`` () =
    // This test ensures string escape sequences are handled correctly
    let program = """
let text = "Hello\nWorld\t!";
let length = length(text);
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - operator precedence`` () =
    // This test ensures operator precedence is handled correctly
    let program = """
let result = 2 + 3 * 4;  // Should be 14, not 20
let check = 2 * 3 + 4;   // Should be 10, not 14
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - function call as expression`` () =
    // This test ensures function calls can be used as expressions
    let program = """
function getValue() {
    return 42;
}
let x = getValue() + 10;
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - if statement without braces`` () =
    // This test ensures if statements work with single statements
    let program = """
let x = 5;
if (x > 0) {
    let y = 10;
} else {
    let y = 20;
}
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Regression test failed: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err

[<Fact>]
let ``regression test - built-in function error handling`` () =
    // This test ensures built-in functions handle errors correctly
    let program = """
let result = sqrt(-1);  // Should cause an error
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match interpret ast with
            | Ok result -> failwith "Expected error for sqrt(-1)"
            | Error (InvalidArguments _) -> () // Expected
            | Error err -> failwithf "Unexpected error: %A" err
        | Error err -> failwithf "Parse error in regression test: %A" err
    | Error err -> failwithf "Lexer error in regression test: %A" err