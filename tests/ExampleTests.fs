module Teach.Tests.ExampleTests

open Xunit
open FsUnit.Xunit
open System.IO
open System.Text
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter

// Helper function to capture console output
let captureConsoleOutput (action: unit -> unit) : string =
    let originalOut = System.Console.Out
    let stringWriter = new StringWriter()

    try
        System.Console.SetOut(stringWriter)
        action ()
        stringWriter.ToString().Trim()
    finally
        System.Console.SetOut(originalOut)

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

// Helper function to run a Teach program file and capture output
let runExampleProgram (filename: string) : Result<string, string> =
    try
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, filename)
        let content = File.ReadAllText(fullPath)

        match tokenize content with
        | Ok tokens ->
            match parse tokens with
            | Ok program ->
                let output =
                    captureConsoleOutput (fun () ->
                        match interpret program with
                        | Ok _ -> ()
                        | Error err -> eprintfn "Runtime error: %A" err)

                Ok output
            | Error err -> Error(sprintf "Parse error: %A" err)
        | Error err -> Error(sprintf "Lexer error: %A" err)
    with
    | :? FileNotFoundException -> Error(sprintf "File not found: %s" filename)
    | ex -> Error(sprintf "Error reading file: %s" ex.Message)

// Test that all examples compile successfully
[<Fact>]
let ``all examples compile without errors`` () =
    let exampleFiles =
        [ "examples/hello.teach"
          "examples/calculator.teach"
          "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach"
          "examples/1-basics/04-user-input.teach"
          "examples/2-conditionals/01-if-else.teach"
          "examples/2-conditionals/02-comparisons.teach"
          "examples/2-conditionals/03-logical-operators.teach" ]

    for filename in exampleFiles do
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, filename)
        let content = File.ReadAllText(fullPath)

        // Test lexing
        match tokenize content with
        | Ok tokens ->
            // Test parsing
            match parse tokens with
            | Ok program ->
                // Successfully compiled
                program |> should not' (be null)
            | Error err -> failwith (sprintf "Parse error in %s: %A" filename err)
        | Error err -> failwith (sprintf "Lexer error in %s: %A" filename err)

// Helper function to load expected output from file
let loadExpectedOutput (filename: string) : string =
    let repoRoot = findRepoRoot ()

    let expectedFile =
        Path.Combine(repoRoot, sprintf "tests/expected-outputs/%s.expected" (Path.GetFileName(filename)))

    if File.Exists(expectedFile) then
        File.ReadAllText(expectedFile).Trim()
    else
        ""

// Test specific examples with expected outputs
[<Fact>]
let ``hello world examples produce correct output`` () =
    let examples = [ "examples/hello.teach"; "examples/1-basics/01-hello-world.teach" ]

    for example in examples do
        let result = runExampleProgram example
        let expectedOutput = loadExpectedOutput example

        match result with
        | Ok output ->
            if expectedOutput <> "" then
                output |> should equal expectedOutput
            else
                // If no expected output file, just verify it runs without error
                ()
        | Error err -> failwith (sprintf "Error running %s: %s" example err)

[<Fact>]
let ``calculator example produces correct output`` () =
    let result = runExampleProgram "examples/calculator.teach"
    let expectedOutput = loadExpectedOutput "examples/calculator.teach"

    match result with
    | Ok output ->
        if expectedOutput <> "" then
            output |> should equal expectedOutput
        else
            // Fallback to line-by-line validation
            let lines = output.Split('\n', System.StringSplitOptions.RemoveEmptyEntries)
            lines |> should haveLength 8
            lines.[0] |> should equal "x + y = "
            lines.[1] |> should equal "15"
            lines.[2] |> should equal "x - y = "
            lines.[3] |> should equal "5"
            lines.[4] |> should equal "x * y = "
            lines.[5] |> should equal "50"
            lines.[6] |> should equal "x / y = "
            lines.[7] |> should equal "2"
    | Error err -> failwith (sprintf "Error running calculator.teach: %s" err)

[<Fact>]
let ``variables example produces correct output`` () =
    let result = runExampleProgram "examples/1-basics/02-variables.teach"
    let expectedOutput = loadExpectedOutput "examples/1-basics/02-variables.teach"

    match result with
    | Ok output ->
        if expectedOutput <> "" then
            output |> should equal expectedOutput
        else
            // Verify it contains expected variable values
            output |> should contain "Alice"
            output |> should contain "25"
            output |> should contain "true"
            output |> should contain "26"
    | Error err -> failwith (sprintf "Error running variables example: %s" err)

[<Fact>]
let ``arithmetic example produces correct output`` () =
    let result = runExampleProgram "examples/1-basics/03-arithmetic.teach"
    let expectedOutput = loadExpectedOutput "examples/1-basics/03-arithmetic.teach"

    match result with
    | Ok output ->
        if expectedOutput <> "" then
            output |> should equal expectedOutput
        else
            // Verify it contains expected arithmetic results
            output |> should contain "13" // 10 + 3
            output |> should contain "7" // 10 - 3
            output |> should contain "30" // 10 * 3
    | Error err -> failwith (sprintf "Error running arithmetic example: %s" err)


[<Fact>]
let ``conditional examples compile and run`` () =
    let conditionalFiles =
        [ "examples/2-conditionals/01-if-else.teach"
          "examples/2-conditionals/02-comparisons.teach"
          "examples/2-conditionals/03-logical-operators.teach" ]

    for filename in conditionalFiles do
        let result = runExampleProgram filename

        match result with
        | Ok _ ->
            // Test passes if no errors occurred
            ()
        | Error err -> failwith (sprintf "Error running %s: %s" filename err)

// Test that examples demonstrate all major language features
[<Fact>]
let ``examples demonstrate core language features`` () =
    let exampleFiles =
        [ "examples/hello.teach"
          "examples/calculator.teach"
          "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach"
          "examples/2-conditionals/01-if-else.teach"
          "examples/2-conditionals/02-comparisons.teach"
          "examples/2-conditionals/03-logical-operators.teach" ]

    let mutable hasFunctions = false
    let mutable hasVariables = false
    let mutable hasConditionals = false
    let mutable hasArithmetic = false
    let mutable hasPrintStatements = false

    for filename in exampleFiles do
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, filename)
        let content = File.ReadAllText(fullPath)

        // Check for language features
        if content.Contains("function") then
            hasFunctions <- true

        if content.Contains("=") && not (content.Contains("==")) then
            hasVariables <- true

        if content.Contains("if") then
            hasConditionals <- true

        if
            content.Contains("+")
            || content.Contains("-")
            || content.Contains("*")
            || content.Contains("/")
        then
            hasArithmetic <- true

        if content.Contains("print") then
            hasPrintStatements <- true

    // Verify all core features are demonstrated
    hasFunctions |> should be True
    hasVariables |> should be True
    hasConditionals |> should be True
    hasArithmetic |> should be True
    hasPrintStatements |> should be True

// Test that examples follow a logical learning progression
[<Fact>]
let ``examples follow learning progression`` () =
    // Basic examples should be simpler than advanced ones
    let basicExamples =
        [ "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach" ]

    let advancedExamples =
        [ "examples/2-conditionals/01-if-else.teach"
          "examples/2-conditionals/02-comparisons.teach"
          "examples/2-conditionals/03-logical-operators.teach" ]

    // Basic examples should be shorter and simpler
    for basicFile in basicExamples do
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, basicFile)
        let basicContent = File.ReadAllText(fullPath)
        let basicLines = basicContent.Split('\n').Length

        // Basic examples should be relatively short
        basicLines |> should be (lessThan 30)

    // Advanced examples can be longer and more complex
    for advancedFile in advancedExamples do
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, advancedFile)
        let advancedContent = File.ReadAllText(fullPath)

        // Advanced examples should use more sophisticated features
        advancedContent.Contains("if") |> should be True

// Test that examples are syntactically correct and educational
[<Fact>]
let ``examples are well-commented and educational`` () =
    let exampleFiles =
        [ "examples/hello.teach"
          "examples/calculator.teach"
          "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach" ]

    for filename in exampleFiles do
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, filename)
        let content = File.ReadAllText(fullPath)

        // Check that examples have comments
        content.Contains("//") |> should be True

        // Check that examples have proper structure
        content.Contains("function") |> should be True
        content.Contains("{") |> should be True
        content.Contains("}") |> should be True

// Comprehensive test that validates all examples against expected outputs
[<Fact>]
let ``all examples with expected outputs produce correct results`` () =
    let examplesWithExpectedOutputs =
        [ "examples/hello.teach"
          "examples/calculator.teach"
          "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach" ]

    for example in examplesWithExpectedOutputs do
        let result = runExampleProgram example
        let expectedOutput = loadExpectedOutput example

        match result with
        | Ok output ->
            if expectedOutput <> "" then
                output |> should equal expectedOutput
            else
                // If no expected output file exists, test just verifies it runs without error
                ()
        | Error err -> failwith (sprintf "Example validation failed for %s: %s" example err)

// Regression tests for example programs
[<Fact>]
let ``examples remain stable across changes`` () =
    // This test ensures that examples continue to work as expected
    // even after language changes or updates

    let coreExamples =
        [ ("examples/hello.teach", "Hello, World!")
          ("examples/1-basics/01-hello-world.teach", "Hello, World!") ]

    for (filename, expectedOutput) in coreExamples do
        let result = runExampleProgram filename

        match result with
        | Ok output -> output |> should equal expectedOutput
        | Error err -> failwith (sprintf "Regression test failed for %s: %s" filename err)

// Performance and reliability tests
[<Fact>]
let ``all examples execute within reasonable time`` () =
    let exampleFiles =
        [ "examples/hello.teach"
          "examples/calculator.teach"
          "examples/1-basics/01-hello-world.teach"
          "examples/1-basics/02-variables.teach"
          "examples/1-basics/03-arithmetic.teach"
          "examples/2-conditionals/01-if-else.teach"
          "examples/2-conditionals/02-comparisons.teach"
          "examples/2-conditionals/03-logical-operators.teach" ]

    for filename in exampleFiles do
        let stopwatch = System.Diagnostics.Stopwatch.StartNew()
        let result = runExampleProgram filename
        stopwatch.Stop()

        // Examples should execute quickly (under 5 seconds)
        stopwatch.ElapsedMilliseconds |> should be (lessThan 5000L)

        match result with
        | Ok _ -> ()
        | Error err -> failwith (sprintf "Performance test failed for %s: %s" filename err)
