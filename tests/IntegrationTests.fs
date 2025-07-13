module Tests.IntegrationTests

open System
open Xunit
open FsUnit.Xunit

open TeachLanguage.Lexer
open TeachLanguage.Parser
open TeachLanguage.Interpreter
open TeachLanguage.AST

[<Fact>]
let ``integration test - simple function call`` () =
    let program = """
function greet(name) {
    print("Hello, " + name + "!");
}

greet("World");
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - mathematical operations`` () =
    let mathProgram = """
function calculateSum(a, b) {
    return a + b;
}

function calculateProduct(a, b) {
    return a * b;
}

function main() {
    x = 10;
    y = 20;
    sum = calculateSum(x, y);
    product = calculateProduct(x, y);
    print("Sum: " + toString(sum));
    print("Product: " + toString(product));
}

main();
"""
    
    match tokenize mathProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - conditional statements`` () =
    let conditionalProgram = """
function checkNumber(n) {
    if (n > 0) {
        print("Positive");
    } else {
        if (n < 0) {
            print("Negative");
        } else {
            print("Zero");
        }
    }
}

checkNumber(5);
checkNumber(-3);
checkNumber(0);
"""
    
    match tokenize conditionalProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - while loops`` () =
    let whileProgram = """
function countdown(n) {
    while (n > 0) {
        print(n);
        n = n - 1;
    }
    print("Blast off!");
}

countdown(5);
"""
    
    match tokenize whileProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - for loop example`` () =
    let forLoopProgram = """
function main() {
    sum = 0;
    for (let i = 1; i <= 10; i = i + 1) {
        sum = sum + i;
    }
    print("Sum of numbers 1 to 10: ");
    print(sum);
}

main();
"""
    
    match tokenize forLoopProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - nested functions`` () =
    let nestedProgram = """
function outer() {
    function inner(x) {
        return x * 2;
    }
    
    result = inner(5);
    print("Result: " + toString(result));
}

outer();
"""
    
    match tokenize nestedProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - string operations`` () =
    let stringProgram = """
function processString(str) {
    len = length(str);
    upper = toUpperCase(str);
    lower = toLowerCase(str);
    
    print("Original: " + str);
    print("Length: " + toString(len));
    print("Upper: " + upper);
    print("Lower: " + lower);
}

processString("Hello World");
"""
    
    match tokenize stringProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - array operations`` () =
    let arrayProgram = """
function processArray() {
    arr = [1, 2, 3, 4, 5];
    len = length(arr);
    
    print("Array length: " + toString(len));
    
    i = 0;
    while (i < len) {
        print("Element " + toString(i) + ": " + toString(arr[i]));
        i = i + 1;
    }
}

processArray();
"""
    
    match tokenize arrayProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - complex program`` () =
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
    for (let i = 0; i <= 10; i = i + 1) {
        print(fibonacci(i));
    }
}

main();
"""
    
    match tokenize complexProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - error handling`` () =
    let errorProgram = """
function divide(a, b) {
    if (b == 0) {
        print("Error: Division by zero");
        return 0;
    }
    return a / b;
}

function main() {
    result1 = divide(10, 2);
    result2 = divide(10, 0);
    
    print("Result 1: " + toString(result1));
    print("Result 2: " + toString(result2));
}

main();
"""
    
    match tokenize errorProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - variable scoping`` () =
    let scopeProgram = """
function testScoping() {
    global_var = "global";
    
    function inner() {
        local_var = "local";
        print("Inside inner: " + local_var);
        print("Global from inner: " + global_var);
    }
    
    inner();
    print("Outside inner: " + global_var);
}

testScoping();
"""
    
    match tokenize scopeProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err

[<Fact>]
let ``integration test - built-in functions`` () =
    let builtinProgram = """
function testBuiltins() {
    // Math functions
    print("Max of 5 and 3: " + toString(max(5, 3)));
    print("Min of 5 and 3: " + toString(min(5, 3)));
    print("Absolute value of -42: " + toString(abs(-42)));
    print("Square root of 16: " + toString(sqrt(16)));
    print("2 to the power of 3: " + toString(pow(2, 3)));
    
    // String functions
    str = "Hello World";
    print("Length of '" + str + "': " + toString(length(str)));
    print("Substring (1, 5): " + substring(str, 1, 5));
    print("Concatenation: " + concat(str, "!"));
    
    // Type conversion
    num = 42;
    str_num = toString(num);
    back_num = toNumber(str_num);
    print("Number to string to number: " + toString(back_num));
}

testBuiltins();
"""
    
    match tokenize builtinProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> () // Test passes if no exception
            | Error err -> failwithf "Integration test failed with execution error: %A" err
        | Error err -> failwithf "Integration test failed with parse error: %A" err
    | Error err -> failwithf "Integration test failed with lexer error: %A" err
