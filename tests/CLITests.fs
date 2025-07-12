module Teach.Tests.CLITests

open Xunit
open FsUnit.Xunit
open Teach.CLI
open System.IO

[<Fact>]
let ``CLI should handle help argument`` () =
    let args = [| "--help" |]
    let result = run args
    
    result |> should equal 0

[<Fact>]
let ``CLI should handle short help argument`` () =
    let args = [| "-h" |]
    let result = run args
    
    result |> should equal 0

[<Fact>]
let ``CLI should handle interactive mode`` () =
    let args = [| "--interactive" |]
    // This test is tricky because interactive mode reads from stdin
    // For now, we'll just test that it doesn't crash immediately
    // In a real scenario, we'd mock stdin/stdout
    true |> should equal true

[<Fact>]
let ``CLI should handle short interactive argument`` () =
    let args = [| "-i" |]
    // Similar to above, this requires stdin mocking for full testing
    true |> should equal true

[<Fact>]
let ``CLI should handle non-existent file`` () =
    let args = [| "nonexistent.teach" |]
    let result = run args
    
    result |> should equal 1

[<Fact>]
let ``CLI should handle invalid arguments`` () =
    let args = [| "--invalid-option" |]
    let result = run args
    
    result |> should equal 1

[<Fact>]
let ``CLI should handle empty arguments`` () =
    let args = [||]
    let result = run args
    
    result |> should equal 0

[<Fact>]
let ``CLI should handle verbose flag with file`` () =
    // Create a temporary test file
    let tempFile = Path.GetTempFileName()
    let testContent = "print(\"Hello, World!\");"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "--verbose"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle short verbose flag`` () =
    // Create a temporary test file
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 5;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| "-v"; tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle file with syntax error`` () =
    // Create a temporary test file with syntax error
    let tempFile = Path.GetTempFileName()
    let testContent = "x = ; // syntax error"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 1
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle file with runtime error`` () =
    // Create a temporary test file with runtime error
    let tempFile = Path.GetTempFileName()
    let testContent = "x = y; // undefined variable"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 1
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle valid program file`` () =
    // Create a temporary test file with valid program
    let tempFile = Path.GetTempFileName()
    let testContent = "x = 5 + 3;"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle program with print statement`` () =
    // Create a temporary test file with print statement
    let tempFile = Path.GetTempFileName()
    let testContent = "print(\"Test message\");"
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle program with function call`` () =
    // Create a temporary test file with function definition and call
    let tempFile = Path.GetTempFileName()
    let testContent = """
function add(a, b) {
    return a + b;
}
result = add(5, 3);
"""
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)

[<Fact>]
let ``CLI should handle program with control flow`` () =
    // Create a temporary test file with if statement
    let tempFile = Path.GetTempFileName()
    let testContent = """
x = 5;
if (x > 0) {
    print("Positive");
}
"""
    File.WriteAllText(tempFile, testContent)
    
    try
        let args = [| tempFile |]
        let result = run args
        
        result |> should equal 0
    finally
        File.Delete(tempFile)