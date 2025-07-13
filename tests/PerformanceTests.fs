module Teach.Tests.PerformanceTests

open Xunit
open FsUnit.Xunit
open System.Diagnostics
open System.IO
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter

let captureConsoleOutput (action: unit -> unit) : string =
    let originalOut = System.Console.Out
    let stringWriter = new StringWriter()
    try
        System.Console.SetOut(stringWriter)
        action ()
        stringWriter.ToString().Trim()
    finally
        System.Console.SetOut(originalOut)

let measureTime (action: unit -> 'a) =
    let stopwatch = Stopwatch.StartNew()
    let result = action ()
    stopwatch.Stop()
    (result, stopwatch.ElapsedMilliseconds)

[<Fact>]
let ``lexer performance - tokenize large program`` () =
    let largeProgram = String.replicate 1000 """
function test() {
    x = 42;
    y = "hello world";
    z = x + 10;
    return z;
}
"""
    
    let (result, timeMs) = measureTime (fun () -> tokenize largeProgram)
    
    match result with
    | Ok tokens -> 
        tokens |> should not' (be Empty)
        timeMs |> should be (lessThan 1000L) // Should complete in under 1 second
    | Error err -> failwithf "Lexer failed on large program: %A" err

[<Fact>]
let ``parser performance - parse large program`` () =
    let largeProgram = String.replicate 100 """
function test() {
    x = 42;
    y = "hello world";
    z = x + 10;
    if (z > 50) {
        print("Large number");
    } else {
        print("Small number");
    }
    return z;
}
"""
    
    match tokenize largeProgram with
    | Ok tokens ->
        let (result, timeMs) = measureTime (fun () -> parse tokens)
        
        match result with
        | Ok program -> 
            program |> should not' (be Empty)
            timeMs |> should be (lessThan 2000L) // Should complete in under 2 seconds
        | Error err -> failwithf "Parser failed on large program: %A" err
    | Error err -> failwithf "Lexer failed on large program: %A" err

[<Fact>]
let ``interpreter performance - execute recursive fibonacci`` () =
    let fibonacciProgram = """
function fibonacci(n) {
    if (n <= 1) {
        return n;
    }
    return fibonacci(n - 1) + fibonacci(n - 2);
}

function main() {
    var result = fibonacci(10);
    print(result);
}

main();
"""
    
    match tokenize fibonacciProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            let (result, timeMs) = measureTime (fun () -> 
                captureConsoleOutput (fun () -> 
                    match interpret program with
                    | Ok _ -> ()
                    | Error err -> failwithf "Interpreter failed on fibonacci: %A" err) |> ignore
                Ok ())
            
            match result with
            | Ok _ -> 
                timeMs |> should be (lessThan 5000L) // Should complete in under 5 seconds
            | Error err -> failwithf "Interpreter failed on fibonacci: %A" err
        | Error err -> failwithf "Parser failed on fibonacci: %A" err
    | Error err -> failwithf "Lexer failed on fibonacci: %A" err

[<Fact>]
let ``interpreter performance - execute large loop`` () =
    let loopProgram = """
function main() {
    var sum = 0;
    for (i = 1; 1000) {
        sum = sum + i;
    }
    print(sum);
}

main();
"""
    
    match tokenize loopProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            let (result, timeMs) = measureTime (fun () -> 
                captureConsoleOutput (fun () -> 
                    match interpret program with
                    | Ok _ -> ()
                    | Error err -> failwithf "Interpreter failed on large loop: %A" err) |> ignore
                Ok ())
            
            match result with
            | Ok _ -> 
                timeMs |> should be (lessThan 3000L) // Should complete in under 3 seconds
            | Error err -> failwithf "Interpreter failed on large loop: %A" err
        | Error err -> failwithf "Parser failed on large loop: %A" err
    | Error err -> failwithf "Lexer failed on large loop: %A" err

[<Fact>]
let ``interpreter performance - string operations`` () =
    let stringProgram = """
function main() {
    var text = "Hello";
    for (i = 1; 100) {
        text = text + " World";
    }
    print(length(text));
}

main();
"""
    
    match tokenize stringProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok program ->
            let (result, timeMs) = measureTime (fun () -> 
                captureConsoleOutput (fun () -> 
                    match interpret program with
                    | Ok _ -> ()
                    | Error err -> failwithf "Interpreter failed on string operations: %A" err) |> ignore
                Ok ())
            
            match result with
            | Ok _ -> 
                timeMs |> should be (lessThan 2000L) // Should complete in under 2 seconds
            | Error err -> failwithf "Interpreter failed on string operations: %A" err
        | Error err -> failwithf "Parser failed on string operations: %A" err
    | Error err -> failwithf "Lexer failed on string operations: %A" err

[<Fact>]
let ``lexer performance - many identifiers`` () =
    let identifierProgram = [1..1000] 
                           |> List.map (fun i -> sprintf "var%d = %d;" i i)
                           |> String.concat "\n"
    
    let (result, timeMs) = measureTime (fun () -> tokenize identifierProgram)
    
    match result with
    | Ok tokens -> 
        tokens |> should not' (be Empty)
        timeMs |> should be (lessThan 1000L) // Should complete in under 1 second
    | Error err -> failwithf "Lexer failed on many identifiers: %A" err

[<Fact>]
let ``parser performance - deep nested expressions`` () =
    let nestedExpression = [1..50] 
                          |> List.fold (fun acc i -> sprintf "(%s + %d)" acc i) "1"
    let nestedProgram = sprintf "x = %s;" nestedExpression
    
    match tokenize nestedProgram with
    | Ok tokens ->
        let (result, timeMs) = measureTime (fun () -> parse tokens)
        
        match result with
        | Ok program -> 
            program |> should not' (be Empty)
            timeMs |> should be (lessThan 1000L) // Should complete in under 1 second
        | Error err -> failwithf "Parser failed on nested expressions: %A" err
    | Error err -> failwithf "Lexer failed on nested expressions: %A" err

[<Fact>]
let ``full pipeline performance - comprehensive program`` () =
    let comprehensiveProgram = """
// Comprehensive test program
function quickSort(arr, low, high) {
    if (low < high) {
        var pi = partition(arr, low, high);
        quickSort(arr, low, pi - 1);
        quickSort(arr, pi + 1, high);
    }
}

function partition(arr, low, high) {
    // This is a simplified version for testing
    return low + 1;
}

function main() {
    // Test various operations
    for (i = 1; 50) {
        var x = i * 2;
        var y = x + 10;
        var z = y / 2;
        
        if (z > 25) {
            print("Large: ");
            print(z);
        } else {
            print("Small: ");
            print(z);
        }
    }
    
    // Test string operations
    var text = "Performance test";
    for (j = 1; 20) {
        text = text + " " + toString(j);
    }
    print(length(text));
}

main();
"""
    
    let (tokenResult, tokenTimeMs) = measureTime (fun () -> tokenize comprehensiveProgram)
    
    match tokenResult with
    | Ok tokens ->
        let (parseResult, parseTimeMs) = measureTime (fun () -> parse tokens)
        
        match parseResult with
        | Ok program ->
            let (interpretResult, interpretTimeMs) = measureTime (fun () -> 
                captureConsoleOutput (fun () -> 
                    match interpret program with
                    | Ok _ -> ()
                    | Error err -> failwithf "Interpreter failed on comprehensive program: %A" err) |> ignore
                Ok ())
            
            match interpretResult with
            | Ok _ -> 
                let totalTime = tokenTimeMs + parseTimeMs + interpretTimeMs
                totalTime |> should be (lessThan 10000L) // Should complete in under 10 seconds
                printfn "Performance breakdown - Lexer: %dms, Parser: %dms, Interpreter: %dms, Total: %dms" 
                        tokenTimeMs parseTimeMs interpretTimeMs totalTime
            | Error err -> failwithf "Interpreter failed on comprehensive program: %A" err
        | Error err -> failwithf "Parser failed on comprehensive program: %A" err
    | Error err -> failwithf "Lexer failed on comprehensive program: %A" err