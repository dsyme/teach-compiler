module Teach.Tests.CLITests

open Xunit
open FsUnit.Xunit
open System.IO
open Teach.CLI

[<Fact>]
let ``CLI help command works`` () =
    let args = [| "--help" |]
    let result = run args
    result |> should equal 0

[<Fact>]
let ``CLI short help command works`` () =
    let args = [| "-h" |]
    let result = run args
    result |> should equal 0

[<Fact>]
let ``CLI with no arguments shows usage`` () =
    let args = [||]
    let result = run args
    result |> should equal 0

[<Fact>]
let ``CLI with non-existent file returns error`` () =
    let args = [| "nonexistent.teach" |]
    let result = run args
    result |> should equal 1

[<Fact>]
let ``CLI executes valid hello world file`` () =
    // Create a temporary test file
    let testFile = Path.GetTempFileName()

    let testContent =
        """
function main() {
    print("Hello, World!");
}

main();
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile |]
        let result = run args
        result |> should equal 0
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI executes file with verbose output`` () =
    // Create a temporary test file
    let testFile = Path.GetTempFileName()

    let testContent =
        """
function main() {
    print("Hello, World!");
}

main();
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile; "--verbose" |]
        let result = run args
        result |> should equal 0
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI executes file with short verbose flag`` () =
    // Create a temporary test file
    let testFile = Path.GetTempFileName()

    let testContent =
        """
function main() {
    print("Hello, World!");
}

main();
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile; "-v" |]
        let result = run args
        result |> should equal 0
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI handles syntax error in file`` () =
    // Create a temporary test file with syntax error
    let testFile = Path.GetTempFileName()

    let testContent =
        """
function main() {
    print("Hello, World!"
    // Missing closing parenthesis
}

main();
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile |]
        let result = run args
        result |> should equal 1
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI handles runtime error in file`` () =
    // Create a temporary test file with runtime error
    let testFile = Path.GetTempFileName()

    let testContent =
        """
function main() {
    // This will cause a division by zero error
    result = 10 / 0;
}

main();
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile |]
        let result = run args
        result |> should equal 1
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI handles invalid arguments`` () =
    let args = [| "--invalid-flag" |]
    let result = run args
    result |> should equal 1

[<Fact>]
let ``CLI handles empty file`` () =
    // Create a temporary empty file
    let testFile = Path.GetTempFileName()
    let testContent = ""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile |]
        let result = run args
        result |> should equal 0
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)

[<Fact>]
let ``CLI handles file with only comments`` () =
    // Create a temporary file with only comments
    let testFile = Path.GetTempFileName()

    let testContent =
        """
// This is a comment
// Another comment
"""

    try
        File.WriteAllText(testFile, testContent)
        let args = [| testFile |]
        let result = run args
        result |> should equal 0
    finally
        if File.Exists(testFile) then
            File.Delete(testFile)
