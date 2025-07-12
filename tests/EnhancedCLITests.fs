module Teach.Tests.EnhancedCLITests

open Xunit
open FsUnit.Xunit
open Teach.EnhancedCLI
open System.IO

[<Fact>]
let ``Enhanced CLI should handle version argument`` () =
    let args = [| "--version" |]
    let result = run args
    
    result |> should equal 0

[<Fact>]
let ``Enhanced CLI should handle debug flag`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = undefined_var; // should cause error"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--debug"; tempFile |]
        let result = run args
        
        result |> should equal 1
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle time flag`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 5 + 3;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--time"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle show tokens flag`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 5;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--tokens"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle show AST flag`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 5;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--ast"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle multiple flags`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "print(\"Hello, Enhanced CLI!\");"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--verbose"; "--debug"; "--time"; "--tokens"; "--ast"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle complex program`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = """
function factorial(n) {
    if (n <= 1) {
        return 1;
    } else {
        return n * factorial(n - 1);
    }
}

result = factorial(5);
print(result);
"""
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--verbose"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle file permission errors`` () =
    let args = [| "/root/nonexistent/file.teach" |]
    let result = run args
    
    result |> should equal 1

[<Fact>]
let ``Enhanced CLI should handle invalid command combinations`` () =
    let args = [| "--interactive"; "--version" |]
    let result = run args
    
    // Should handle gracefully, prioritizing the first valid option
    result |> should equal 0

[<Fact>]
let ``Enhanced CLI should handle debug mode with syntax error`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = ; // syntax error"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--debug"; tempFile |]
        let result = run args
        
        result |> should equal 1
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle debug mode with runtime error`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = y; // undefined variable"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--debug"; tempFile |]
        let result = run args
        
        result |> should equal 1
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle empty file`` () =
    let tempFile = Path.GetTempFileName()
    File.WriteAllText(tempFile, "")
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle file with only comments`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "// This is just a comment"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle file with whitespace only`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "   \n  \t  \n  "
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``Enhanced CLI should handle short flags`` () =
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 42;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "-v"; "-t"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)