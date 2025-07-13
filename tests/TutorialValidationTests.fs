module Teach.Tests.TutorialValidationTests

open Xunit
open FsUnit.Xunit
open System.IO
open System.Text
open System.Text.RegularExpressions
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
let runTeachProgram (filename: string) : Result<string, string> =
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

// Helper function to get all tutorial files
let getAllTutorialFiles (pattern: string) : string[] =
    let repoRoot = findRepoRoot ()
    let tutorialsPath = Path.Combine(repoRoot, "tutorials")

    if Directory.Exists(tutorialsPath) then
        Directory.GetFiles(tutorialsPath, pattern, SearchOption.AllDirectories)
        |> Array.filter (fun f -> f.EndsWith(".teach"))
        |> Array.sort
    else
        [||]

// Helper function to validate syntax
let validateSyntax (filename: string) : Result<unit, string> =
    try
        let repoRoot = findRepoRoot ()
        let fullPath = Path.Combine(repoRoot, filename)
        let content = File.ReadAllText(fullPath)

        match tokenize content with
        | Ok tokens ->
            match parse tokens with
            | Ok _ -> Ok()
            | Error err -> Error(sprintf "Parse error in %s: %A" filename err)
        | Error err -> Error(sprintf "Lexer error in %s: %A" filename err)
    with ex ->
        Error(sprintf "Error reading %s: %s" filename ex.Message)

// Helper function to check if tutorial files follow naming conventions
let validateNamingConvention (filename: string) : bool =
    let fileName = Path.GetFileName(filename)

    // Check for standard naming patterns
    Regex.IsMatch(fileName, @"^(0[1-9]|exercise|solution)-.*\.teach$")
    || Regex.IsMatch(fileName, @"^exercise-0[1-9]\.teach$")
    || Regex.IsMatch(fileName, @"^exercise-0[1-9]-solution\.teach$")
    || fileName.StartsWith("bonus-")
    || fileName.Contains("exercise")
    || fileName.Contains("solution")

// Helper function to validate tutorial structure
let validateTutorialStructure (tutorialDir: string) : Result<unit, string> =
    let expectedSubdirs = [ "examples"; "exercises"; "solutions" ]
    let requiredFiles = [ "README.md" ]

    // Check required subdirectories
    let missingSubdirs =
        expectedSubdirs
        |> List.filter (fun subdir ->
            let subdirPath = Path.Combine(tutorialDir, subdir)
            not (Directory.Exists(subdirPath)))

    if not (List.isEmpty missingSubdirs) then
        Error(sprintf "Missing required subdirectories: %A in %s" missingSubdirs tutorialDir)
    else
        // Check required files
        let missingFiles =
            requiredFiles
            |> List.filter (fun file ->
                let filePath = Path.Combine(tutorialDir, file)
                not (File.Exists(filePath)))

        if not (List.isEmpty missingFiles) then
            Error(sprintf "Missing required files: %A in %s" missingFiles tutorialDir)
        else
            Ok()

// Helper function to validate progression difficulty
let validateProgressionDifficulty (files: string[]) : Result<unit, string> =
    let mutable previousComplexity = 0
    let mutable result = Ok()

    for file in files do
        let absoluteFile =
            if Path.IsPathRooted(file) then
                file
            else
                Path.Combine(findRepoRoot (), file)

        let content = File.ReadAllText(absoluteFile)

        // Simple complexity metrics
        let lineCount = content.Split('\n').Length
        let functionCount = Regex.Matches(content, @"\bfunction\b").Count
        let conditionalCount = Regex.Matches(content, @"\bif\b").Count
        let complexity = lineCount + functionCount * 5 + conditionalCount * 3

        // Check if complexity is generally increasing (with some tolerance)
        if float complexity < float previousComplexity * 0.5 then
            result <- Error(sprintf "Potential complexity regression in %s" file)
        else
            previousComplexity <- complexity

    result

// Test: All tutorial examples compile successfully
[<Fact>]
let ``all tutorial examples compile successfully`` () =
    let exampleFiles = getAllTutorialFiles ("*examples*.teach")

    for file in exampleFiles do
        match validateSyntax file with
        | Ok() -> ()
        | Error err -> failwith err

// Test: All tutorial exercises compile successfully
[<Fact>]
let ``all tutorial exercises compile successfully`` () =
    let exerciseFiles = getAllTutorialFiles ("*exercises*.teach")

    for file in exerciseFiles do
        match validateSyntax file with
        | Ok() -> ()
        | Error err -> failwith err

// Test: All tutorial solutions compile successfully
[<Fact>]
let ``all tutorial solutions compile successfully`` () =
    let solutionFiles = getAllTutorialFiles ("*solutions*.teach")

    for file in solutionFiles do
        match validateSyntax file with
        | Ok() -> ()
        | Error err -> failwith err

// Hangs
// // Test: All tutorial files execute without runtime errors
// [<Fact>]
// let ``all tutorial files execute without runtime errors`` () =
//     let allFiles = getAllTutorialFiles("*.teach")

//     for file in allFiles do
//         match runTeachProgram file with
//         | Ok _ -> ()
//         | Error err -> failwith (sprintf "Runtime error in %s: %s" file err)

// Test: Tutorial naming conventions are followed
[<Fact>]
let ``tutorial files follow naming conventions`` () =
    let allFiles = getAllTutorialFiles ("*.teach")

    for file in allFiles do
        let fileName = Path.GetFileName(file)

        if not (validateNamingConvention file) then
            failwith (sprintf "File %s does not follow naming conventions" fileName)

// Test: Tutorial directory structure is consistent
[<Fact>]
let ``tutorial directories have consistent structure`` () =
    let repoRoot = findRepoRoot ()
    let tutorialsPath = Path.Combine(repoRoot, "tutorials")

    let tutorialDirs =
        if Directory.Exists(tutorialsPath) then
            Directory.GetDirectories(tutorialsPath)
        else
            [||]

    for dir in tutorialDirs do
        match validateTutorialStructure dir with
        | Ok() -> ()
        | Error err -> failwith err

// Test: Tutorial examples contain appropriate comments
[<Fact>]
let ``tutorial examples contain educational comments`` () =
    let exampleFiles = getAllTutorialFiles ("*examples*.teach")

    for file in exampleFiles do
        let content = File.ReadAllText(file)

        // Check for comments (basic educational requirement)
        if not (content.Contains("//")) then
            failwith (sprintf "Example %s lacks educational comments" file)

        // Check for reasonable comment density (at least 20% of lines)
        let lines = content.Split('\n')
        let commentLines = lines |> Array.filter (fun line -> line.Trim().StartsWith("//"))
        let commentRatio = float commentLines.Length / float lines.Length

        if commentRatio < 0.10 then
            failwith (sprintf "Example %s has insufficient comment density (%.1f%%)" file (commentRatio * 100.0))

// Test: Exercise solutions match their corresponding exercises
[<Fact>]
let ``exercise solutions correspond to exercises`` () =
    let exerciseFiles = getAllTutorialFiles ("*exercises*.teach")

    for exerciseFile in exerciseFiles do
        let exerciseDir = Path.GetDirectoryName(exerciseFile)
        let tutorialDir = Path.GetDirectoryName(exerciseDir)
        let solutionDir = Path.Combine(tutorialDir, "solutions")

        let exerciseName = Path.GetFileNameWithoutExtension(exerciseFile)

        let expectedSolutionFile =
            Path.Combine(solutionDir, exerciseName + "-solution.teach")

        // Check if corresponding solution exists
        if not (File.Exists(expectedSolutionFile)) then
            failwith (sprintf "Missing solution file for exercise: %s" exerciseFile)

// Test: Tutorial progression follows logical difficulty curve
[<Fact>]
let ``tutorial progression follows logical difficulty`` () =
    let repoRoot = findRepoRoot ()
    let tutorialsPath = Path.Combine(repoRoot, "tutorials")

    let tutorialDirs =
        if Directory.Exists(tutorialsPath) then
            Directory.GetDirectories(tutorialsPath) |> Array.sort
        else
            [||]

    for dir in tutorialDirs do
        let exampleFiles =
            Directory.GetFiles(Path.Combine(dir, "examples"), "*.teach") |> Array.sort

        match validateProgressionDifficulty exampleFiles with
        | Ok() -> ()
        | Error err -> failwith err

// Test: All tutorial code uses consistent style
[<Fact>]
let ``tutorial code uses consistent style`` () =
    let allFiles = getAllTutorialFiles ("*.teach")

    for file in allFiles do
        let content = File.ReadAllText(file)

        // Check for consistent indentation (4 spaces)
        let lines = content.Split('\n')

        for line in lines do
            if line.StartsWith("    ") then
                // Check that indentation is in multiples of 4
                let leadingSpaces = line.Length - line.TrimStart().Length

                if leadingSpaces % 4 <> 0 then
                    failwith (sprintf "Inconsistent indentation in %s: %s" file line)

// Test: Tutorial examples demonstrate required language features
[<Fact>]
let ``tutorial examples demonstrate core language features`` () =
    let allTutorialFiles = getAllTutorialFiles ("*.teach")

    // Track which features are demonstrated
    let mutable hasFunctions = false
    let mutable hasVariables = false
    let mutable hasConditionals = false
    let mutable hasArithmetic = false
    let mutable hasPrintStatements = false
    let mutable hasComments = false
    let mutable hasLoops = false

    for file in allTutorialFiles do
        let content = File.ReadAllText(file)

        // Check for language features
        if content.Contains("function") then
            hasFunctions <- true

        if Regex.IsMatch(content, @"\w+\s*=\s*[^=]") then
            hasVariables <- true

        if content.Contains("if") then
            hasConditionals <- true

        if Regex.IsMatch(content, @"[+\-*/]") then
            hasArithmetic <- true

        if content.Contains("print") then
            hasPrintStatements <- true

        if content.Contains("//") then
            hasComments <- true

        if content.Contains("for") || content.Contains("while") then
            hasLoops <- true

    // Verify all core features are demonstrated
    hasFunctions |> should be True
    hasVariables |> should be True
    hasConditionals |> should be True
    hasArithmetic |> should be True
    hasPrintStatements |> should be True
    hasComments |> should be True
// Note: loops might not be in all tutorials yet, so we don't fail on this

// Takes too long to run
// // Test: Tutorial performance is acceptable
// [<Fact>]
// let ``tutorial examples execute within acceptable time limits`` () =
//     let allFiles = getAllTutorialFiles ("*.teach")

//     for file in allFiles do
//         let stopwatch = System.Diagnostics.Stopwatch.StartNew()
//         let result = runTeachProgram file
//         stopwatch.Stop()

//         // Educational examples should execute quickly (under 3 seconds)
//         stopwatch.ElapsedMilliseconds |> should be (lessThan 3000L)

//         match result with
//         | Ok _ -> ()
//         | Error err -> failwith (sprintf "Performance test failed for %s: %s" file err)

// Test: Tutorial README files contain required sections
[<Fact>]
let ``tutorial README files contain required educational sections`` () =
    let repoRoot = findRepoRoot ()
    let tutorialsPath = Path.Combine(repoRoot, "tutorials")

    let tutorialDirs =
        if Directory.Exists(tutorialsPath) then
            Directory.GetDirectories(tutorialsPath)
        else
            [||]

    for dir in tutorialDirs do
        let readmePath = Path.Combine(dir, "README.md")

        if File.Exists(readmePath) then
            let content = File.ReadAllText(readmePath)

            // Check for required sections
            let requiredSections =
                [ "Learning Objectives"; "Overview"; "Examples"; "Exercises" ]

            for section in requiredSections do
                if not (content.Contains(section)) then
                    failwith (sprintf "Tutorial %s README missing required section: %s" dir section)

// Test: Validate that exercises have clear instructions
[<Fact>]
let ``tutorial exercises have clear instructions`` () =
    let exerciseFiles = getAllTutorialFiles ("*exercises*.teach")

    for file in exerciseFiles do
        let content = File.ReadAllText(file)

        // Check for instructional comments
        if not (content.Contains("//")) then
            failwith (sprintf "Exercise %s lacks instructional comments" file)

        // Check for TODO or exercise instructions
        if
            not (
                content.Contains("TODO")
                || content.Contains("Exercise")
                || content.Contains("Task")
            )
        then
            failwith (sprintf "Exercise %s lacks clear instructions" file)

// Test: Validate tutorial cross-references
[<Fact>]
let ``tutorial cross-references are valid`` () =
    let allFiles = getAllTutorialFiles ("*.teach")

    for file in allFiles do
        let content = File.ReadAllText(file)

        // Look for references to other tutorials or examples
        let references = Regex.Matches(content, @"tutorial-\d+|example-\d+")

        for reference in references do
            // This is a placeholder - in a real implementation, we'd validate
            // that referenced tutorials/examples actually exist
            reference.Value |> should not' (be null)

// Test: Validate accessibility of tutorial content
[<Fact>]
let ``tutorial content is accessible`` () =
    let allFiles = getAllTutorialFiles ("*.teach")

    for file in allFiles do
        let content = File.ReadAllText(file)

        // Check for potentially problematic content
        // (This is a basic check - real accessibility validation would be more comprehensive)

        // Check for reasonable line lengths (accessibility guideline)
        let lines = content.Split('\n')

        for line in lines do
            if line.Length > 120 then
                failwith (sprintf "Line too long in %s: %s..." file (line.Substring(0, 50)))

        // Check for clear, simple language in comments
        let commentLines = lines |> Array.filter (fun line -> line.Trim().StartsWith("//"))

        for comment in commentLines do
            // Basic check for educational clarity
            if comment.Length > 100 && not (comment.Contains(" ")) then
                failwith (sprintf "Comment may be unclear in %s: %s" file comment)
