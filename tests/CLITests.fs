module Teach.Tests.CLITests

open Xunit
open FsUnit.Xunit
open Teach.CLI
open Argu
open System.IO

[<Fact>]
let ``parse file argument`` () =
    let args = [| "test.teach" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(File "test.teach") |> should equal true

[<Fact>]
let ``parse interactive flag`` () =
    let args = [| "--interactive" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(Interactive) |> should equal true

[<Fact>]
let ``parse verbose flag`` () =
    let args = [| "--verbose" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(Verbose) |> should equal true

[<Fact>]
let ``parse help flag`` () =
    let args = [| "--help" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(Help) |> should equal true

[<Fact>]
let ``parse short flags`` () =
    let testCases = [
        ([| "-i" |], Interactive)
        ([| "-v" |], Verbose)
        ([| "-h" |], Help)
    ]
    
    for (args, expected) in testCases do
        let parser = ArgumentParser.Create<Arguments>(programName = "teach")
        let result = parser.Parse args
        result.Contains(expected) |> should equal true

[<Fact>]
let ``parse multiple flags`` () =
    let args = [| "--interactive"; "--verbose" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(Interactive) |> should equal true
    result.Contains(Verbose) |> should equal true

[<Fact>]
let ``parse file with flags`` () =
    let args = [| "--verbose"; "program.teach" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let result = parser.Parse args
    
    result.Contains(Verbose) |> should equal true
    result.Contains(File "program.teach") |> should equal true

[<Fact>]
let ``handle invalid arguments`` () =
    let args = [| "--unknown-flag" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    
    Assert.Throws<ArguParseException>(fun () -> parser.Parse args |> ignore)

[<Fact>]
let ``handle multiple files`` () =
    let args = [| "file1.teach"; "file2.teach" |]
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    
    Assert.Throws<ArguParseException>(fun () -> parser.Parse args |> ignore)

[<Fact>]
let ``execute file validation`` () =
    let nonExistentFile = "nonexistent.teach"
    let fileExists = File.Exists nonExistentFile
    
    fileExists |> should equal false

[<Fact>]
let ``validate teach file extension`` () =
    let testCases = [
        ("program.teach", true)
        ("program.txt", false)
        ("program", false)
        ("program.TEACH", false)
    ]
    
    for (filename, expected) in testCases do
        let hasTeachExtension = filename.EndsWith(".teach")
        hasTeachExtension |> should equal expected

[<Fact>]
let ``test usage messages`` () =
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    let usage = parser.PrintUsage()
    
    usage.Contains("teach") |> should equal true
    usage.Contains("File") |> should equal true
    usage.Contains("Interactive") |> should equal true
    usage.Contains("Verbose") |> should equal true
    usage.Contains("Help") |> should equal true