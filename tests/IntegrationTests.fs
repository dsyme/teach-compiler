module Teach.Tests.IntegrationTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter
open System.IO

[<Fact>]
let ``end-to-end hello world program`` () =
    let sourceCode = "print(\"Hello, World!\")"
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end arithmetic calculation`` () =
    let sourceCode = """
    x = 10
    y = 5
    result = x + y * 2
    print(result)
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end function definition and call`` () =
    let sourceCode = """
    function add(a, b) {
        return a + b
    }
    
    result = add(5, 3)
    print(result)
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end conditional logic`` () =
    let sourceCode = """
    x = 10
    if (x > 5) {
        print("x is greater than 5")
    } else {
        print("x is not greater than 5")
    }
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end while loop`` () =
    let sourceCode = """
    i = 0
    while (i < 3) {
        print(i)
        i = i + 1
    }
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end for loop`` () =
    let sourceCode = """
    for (i = 0; i < 5; i = i + 1) {
        print(i)
    }
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end nested functions`` () =
    let sourceCode = """
    function multiply(a, b) {
        return a * b
    }
    
    function square(x) {
        return multiply(x, x)
    }
    
    result = square(5)
    print(result)
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end error handling - division by zero`` () =
    let sourceCode = "result = 10 / 0"
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Error @>)

[<Fact>]
let ``end-to-end error handling - undefined variable`` () =
    let sourceCode = "print(undefinedVariable)"
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Error @>)

[<Fact>]
let ``end-to-end error handling - syntax error`` () =
    let sourceCode = "if (x > 5 { print(\"missing closing parenthesis\") }"
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Error @>)

[<Fact>]
let ``end-to-end error handling - invalid token`` () =
    let sourceCode = "x = 5 @invalid"
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Error @>)

[<Fact>]
let ``end-to-end complex program`` () =
    let sourceCode = """
    function fibonacci(n) {
        if (n <= 1) {
            return n
        } else {
            return fibonacci(n - 1) + fibonacci(n - 2)
        }
    }
    
    for (i = 0; i < 10; i = i + 1) {
        result = fibonacci(i)
        print(result)
    }
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end string operations`` () =
    let sourceCode = """
    greeting = "Hello"
    name = "World"
    message = greeting + ", " + name + "!"
    print(message)
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end boolean logic`` () =
    let sourceCode = """
    x = 5
    y = 10
    result = (x > 0) && (y > 0) && (x < y)
    print(result)
    """
    
    let tokenizeResult = tokenize sourceCode
    tokenizeResult |> should be (ofCase <@ Ok @>)
    
    let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith "Tokenization failed"
    
    let parseResult = parse tokens
    parseResult |> should be (ofCase <@ Ok @>)
    
    let ast = match parseResult with Ok a -> a | Error _ -> failwith "Parsing failed"
    
    let interpretResult = interpret ast
    interpretResult |> should be (ofCase <@ Ok @>)

[<Fact>]
let ``end-to-end example programs`` () =
    let exampleFiles = [
        "examples/hello.teach"
        "examples/calculator.teach"
    ]
    
    for filePath in exampleFiles do
        if File.Exists filePath then
            let sourceCode = File.ReadAllText filePath
            
            let tokenizeResult = tokenize sourceCode
            tokenizeResult |> should be (ofCase <@ Ok @>)
            
            let tokens = match tokenizeResult with Ok t -> t | Error _ -> failwith $"Tokenization failed for {filePath}"
            
            let parseResult = parse tokens
            parseResult |> should be (ofCase <@ Ok @>)
            
            let ast = match parseResult with Ok a -> a | Error _ -> failwith $"Parsing failed for {filePath}"
            
            let interpretResult = interpret ast
            interpretResult |> should be (ofCase <@ Ok @>)