module Tests.PerformanceTests

open System
open System.Diagnostics
open Xunit
open FsUnit.Xunit

open TeachLanguage.Lexer
open TeachLanguage.Parser
open TeachLanguage.Interpreter
open TeachLanguage.AST

[<Fact>]
let ``lexer performance - tokenize large program`` () =
    let largeProgram = String.replicate 100 """
function test() {
    x = 5;
    y = 10;
    z = x + y;
    print(z);
}

test();
"""
    
    let stopwatch = Stopwatch.StartNew()
    let result = tokenize largeProgram
    stopwatch.Stop()
    
    printfn "Tokenization time: %d ms" stopwatch.ElapsedMilliseconds
    
    match result with
    | Ok tokens -> 
        tokens |> should not' (be Empty)
        stopwatch.ElapsedMilliseconds |> should be (lessThan 1000L) // Should complete in under 1 second
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``parser performance - parse large program`` () =
    let largeProgram = String.replicate 50 """
function test() {
    x = 5;
    y = 10;
    z = x + y;
    if (z > 10) {
        print("Large");
    } else {
        print("Small");
    }
}

test();
"""
    
    match tokenize largeProgram with
    | Ok tokens ->
        let stopwatch = Stopwatch.StartNew()
        let result = parse tokens
        stopwatch.Stop()
        
        printfn "Parsing time: %d ms" stopwatch.ElapsedMilliseconds
        
        match result with
        | Ok ast -> 
            ast |> should not' (be Null)
            stopwatch.ElapsedMilliseconds |> should be (lessThan 2000L) // Should complete in under 2 seconds
        | Error err -> failwithf "Performance test failed with parser error: %A" err
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``interpreter performance - execute loops`` () =
    let loopProgram = """
function main() {
    sum = 0;
    for (let i = 1; i <= 1000; i = i + 1) {
        sum = sum + i;
    }
    print(sum);
}

main();
"""
    
    match tokenize loopProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            let stopwatch = Stopwatch.StartNew()
            let result = execute ast
            stopwatch.Stop()
            
            printfn "Execution time: %d ms" stopwatch.ElapsedMilliseconds
            
            match result with
            | Ok _ -> 
                stopwatch.ElapsedMilliseconds |> should be (lessThan 5000L) // Should complete in under 5 seconds
            | Error err -> failwithf "Performance test failed with execution error: %A" err
        | Error err -> failwithf "Performance test failed with parser error: %A" err
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``interpreter performance - string operations`` () =
    let stringProgram = """
function main() {
    text = "Hello";
    for (let i = 1; i <= 100; i = i + 1) {
        text = text + " World";
    }
    print(length(text));
}

main();
"""
    
    match tokenize stringProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            let stopwatch = Stopwatch.StartNew()
            let result = execute ast
            stopwatch.Stop()
            
            printfn "String operations time: %d ms" stopwatch.ElapsedMilliseconds
            
            match result with
            | Ok _ -> 
                stopwatch.ElapsedMilliseconds |> should be (lessThan 3000L) // Should complete in under 3 seconds
            | Error err -> failwithf "Performance test failed with execution error: %A" err
        | Error err -> failwithf "Performance test failed with parser error: %A" err
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``interpreter performance - recursive functions`` () =
    let recursiveProgram = """
function fibonacci(n) {
    if (n <= 1) {
        return n;
    }
    return fibonacci(n - 1) + fibonacci(n - 2);
}

function main() {
    result = fibonacci(20);
    print(result);
}

main();
"""
    
    match tokenize recursiveProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            let stopwatch = Stopwatch.StartNew()
            let result = execute ast
            stopwatch.Stop()
            
            printfn "Recursive functions time: %d ms" stopwatch.ElapsedMilliseconds
            
            match result with
            | Ok _ -> 
                stopwatch.ElapsedMilliseconds |> should be (lessThan 10000L) // Should complete in under 10 seconds
            | Error err -> failwithf "Performance test failed with execution error: %A" err
        | Error err -> failwithf "Performance test failed with parser error: %A" err
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``end-to-end performance - complex program`` () =
    let complexProgram = """
function main() {
    // Test various operations
    for (let i = 1; i <= 50; i = i + 1) {
        x = i * 2;
        y = x + 10;
        z = y / 2;
        
        if (z > 25) {
            print("Large: ");
            print(z);
        }
    }
    
    // Test string operations
    text = "Performance test";
    for (let j = 1; j <= 20; j = j + 1) {
        text = text + " " + toNumber(j);
    }
    print(length(text));
}

main();
"""
    
    let totalStopwatch = Stopwatch.StartNew()
    
    match tokenize complexProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> 
                totalStopwatch.Stop()
                printfn "Total end-to-end time: %d ms" totalStopwatch.ElapsedMilliseconds
                totalStopwatch.ElapsedMilliseconds |> should be (lessThan 15000L) // Should complete in under 15 seconds
            | Error err -> failwithf "Performance test failed with execution error: %A" err
        | Error err -> failwithf "Performance test failed with parser error: %A" err
    | Error err -> failwithf "Performance test failed with lexer error: %A" err

[<Fact>]
let ``memory usage test`` () =
    let beforeMemory = GC.GetTotalMemory(false)
    
    let largeProgram = String.replicate 1000 "x = 5; "
    
    match tokenize largeProgram with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            let afterMemory = GC.GetTotalMemory(false)
            let memoryUsed = afterMemory - beforeMemory
            
            printfn "Memory used: %d bytes" memoryUsed
            
            // Memory usage should be reasonable (less than 100MB for this test)
            memoryUsed |> should be (lessThan 100000000L)
        | Error err -> failwithf "Memory test failed with parser error: %A" err
    | Error err -> failwithf "Memory test failed with lexer error: %A" err

[<Fact>]
let ``garbage collection test`` () =
    let beforeGC = GC.CollectionCount(0)
    
    // Run a program that should generate some garbage
    let program = """
function test() {
    arr = [1, 2, 3, 4, 5];
    text = "Hello";
    result = text + " World";
    return result;
}

for (let i = 0; i < 100; i = i + 1) {
    test();
}
"""
    
    match tokenize program with
    | Ok tokens ->
        match parse tokens with
        | Ok ast ->
            match execute ast with
            | Ok _ -> 
                let afterGC = GC.CollectionCount(0)
                let gcCount = afterGC - beforeGC
                
                printfn "GC collections: %d" gcCount
                
                // Should not trigger excessive garbage collection
                gcCount |> should be (lessThan 50)
            | Error err -> failwithf "GC test failed with execution error: %A" err
        | Error err -> failwithf "GC test failed with parser error: %A" err
    | Error err -> failwithf "GC test failed with lexer error: %A" err

[<Fact>]
let ``concurrent execution test`` () =
    let program = """
function calculate(n) {
    sum = 0;
    for (let i = 1; i <= n; i = i + 1) {
        sum = sum + i;
    }
    return sum;
}

result = calculate(100);
print(result);
"""
    
    let tasks = 
        [1..10]
        |> List.map (fun _ -> 
            async {
                match tokenize program with
                | Ok tokens ->
                    match parse tokens with
                    | Ok ast ->
                        match execute ast with
                        | Ok _ -> return true
                        | Error _ -> return false
                    | Error _ -> return false
                | Error _ -> return false
            })
    
    let results = tasks |> Async.Parallel |> Async.RunSynchronously
    
    results |> Array.forall id |> should be True
