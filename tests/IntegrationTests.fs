module Teach.Tests.IntegrationTests

open Xunit
open FsUnit.Xunit
open System.IO
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter

// Helper function to find the repository root
let findRepoRoot () : string =
    let rec findUp (dir: string) =
        if File.Exists(Path.Combine(dir, "Teach.sln")) then
            dir
        else
            let parent = Directory.GetParent(dir)
            if parent = null then
                failwith "Could not find repository root"
            else
                findUp parent.FullName
    findUp (Directory.GetCurrentDirectory())

[<Fact>]
let ``integration test - hello world example`` () =
    let helloWorldProgram = """
// A simple Hello World program in Teach
function main() {
    print("Hello, World!");
}

main();
"""
    
    match tokenize helloWorldProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - calculator example`` () =
    let calculatorProgram = """
// A simple calculator program in Teach
function add(a, b) {
    return a + b;
}

function subtract(a, b) {
    return a - b;
}

function multiply(a, b) {
    return a * b;
}

function divide(a, b) {
    if (b == 0) {
        print("Error: Division by zero!");
        return 0;
    }
    return a / b;
}

function main() {
    var x = 10;
    var y = 5;
    
    var result1 = add(x, y);
    var result2 = subtract(x, y);
    var result3 = multiply(x, y);
    var result4 = divide(x, y);
    
    print("Addition result: ");
    print(result1);
    print("Subtraction result: ");
    print(result2);
    print("Multiplication result: ");
    print(result3);
    print("Division result: ");
    print(result4);
}

main();
"""
    
    match tokenize calculatorProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - variables example`` () =
    let variablesProgram = """
// Learning about variables
function main() {
    // Creating variables with different types
    var name = "Alice";
    var age = 25;
    var isStudent = true;
    
    // Using variables in calculations
    var newAge = age + 1;
    
    // String operations
    var greeting = "Hello, " + name;
    
    print(greeting);
    print("Age next year: ");
    print(newAge);
    print("Is student: ");
    print(isStudent);
}

main();
"""
    
    match tokenize variablesProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - for loop example`` () =
    let forLoopProgram = """
function main() {
    var sum = 0;
    var i = 1;
    while (i <= 10) {
        sum = sum + i;
        i = i + 1;
    }
    print("Sum of numbers 1 to 10: ");
    print(sum);
}

main();
"""
    
    match tokenize forLoopProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - conditional statements`` () =
    let conditionalProgram = """
function main() {
    var x = 10;
    var y = 5;
    
    if (x > y) {
        print("x is greater than y");
    } else {
        print("x is not greater than y");
    }
    
    if (x == 10) {
        print("x equals 10");
    }
    
    if (y < 3) {
        print("y is less than 3");
    } else {
        print("y is not less than 3");
    }
}

main();
"""
    
    match tokenize conditionalProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - built-in functions`` () =
    let builtinProgram = """
function main() {
    // Math functions
    print("Absolute value of -5: ");
    print(abs(-5));
    
    print("Square root of 16: ");
    print(sqrt(16));
    
    print("Power of 2^3: ");
    print(pow(2, 3));
    
    // String functions
    var text = "Hello World";
    print("Length of text: ");
    print(length(text));
    
    print("Uppercase text: ");
    print(toUpper(text));
    
    print("Lowercase text: ");
    print(toLower(text));
    
    // Substring
    print("Substring from index 0 to 5: ");
    print(substring(text, 0, 5));
}

main();
"""
    
    match tokenize builtinProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - complex program with functions and loops`` () =
    let complexProgram = """
function factorial(n) {
    if (n <= 1) {
        return 1;
    }
    return n * factorial(n - 1);
}

function fibonacci(n) {
    if (n <= 1) {
        return n;
    }
    return fibonacci(n - 1) + fibonacci(n - 2);
}

function main() {
    print("Factorial of 5: ");
    print(factorial(5));
    
    print("Fibonacci sequence:");
    for (i = 0; 10) {
        print(fibonacci(i));
    }
}

main();
"""
    
    match tokenize complexProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> result |> should equal None
            | Error err -> failwithf "Integration test failed with runtime error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - error handling`` () =
    let errorProgram = """
function main() {
    // This should cause a division by zero error
    result = 10 / 0;
}

main();
"""
    
    match tokenize errorProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> failwith "Expected division by zero error but got success"
            | Error DivisionByZero -> () // This is expected
            | Error err -> failwithf "Expected division by zero error but got: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - undefined variable error`` () =
    let undefinedVarProgram = """
function main() {
    // This should cause an undefined variable error
    print(undefinedVariable);
}

main();
"""
    
    match tokenize undefinedVarProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            match interpret program with
            | Ok result -> failwith "Expected undefined variable error but got success"
            | Error (UndefinedVariable _) -> () // This is expected
            | Error err -> failwithf "Expected undefined variable error but got: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - file-based examples`` () =
    let testExampleFile (filePath: string) =
        let repoRoot = findRepoRoot()
        let fullPath = Path.Combine(repoRoot, filePath)
        if File.Exists(fullPath) then
            let content = File.ReadAllText(fullPath)
            match tokenize content with
            | Ok tokens ->
                match parse tokens with
                | Ok program ->
                    match interpret program with
                    | Ok result -> result |> should equal None
                    | Error err -> failwithf "File %s failed with runtime error: %A" filePath err
                | Error err -> failwithf "File %s failed with parse error: %A" filePath err
            | Error err -> failwithf "File %s failed with lexer error: %A" filePath err
        else
            failwithf "Example file not found: %s (full path: %s)" filePath fullPath
    
    // Test all example files
    testExampleFile "examples/hello.teach"
    testExampleFile "examples/calculator.teach"
    testExampleFile "examples/1-basics/01-hello-world.teach"
    testExampleFile "examples/1-basics/02-variables.teach"