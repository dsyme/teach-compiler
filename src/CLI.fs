module Teach.CLI

open Argu
open System.IO
open Teach.Lexer
open Teach.Parser  
open Teach.Interpreter

type Arguments =
    | [<MainCommand; ExactlyOnce; Last>] File of string
    | [<AltCommandLine("-i"); AltCommandLine("--interactive")>] Interactive
    | [<AltCommandLine("-v"); AltCommandLine("--verbose")>] Verbose
    | [<AltCommandLine("-h"); AltCommandLine("--help")>] Help
    
    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | File _ -> "specify a Teach program file to execute"
            | Interactive -> "run in interactive REPL mode"
            | Verbose -> "enable verbose output"
            | Help -> "show this help message"

let printError (error: string) =
    eprintfn "Error: %s" error

let printLexerError (error: LexerError) =
    match error with
    | UnexpectedCharacter (c, line, col) ->
        eprintfn "Lexer Error: Unexpected character '%c' at line %d, column %d" c line col
    | UnterminatedString (line, col) ->
        eprintfn "Lexer Error: Unterminated string at line %d, column %d" line col

let printParseError (error: ParseError) =
    match error with
    | UnexpectedToken (token, pos) ->
        eprintfn "Parse Error: Unexpected token %A at position %d" token pos
    | UnexpectedEndOfFile ->
        eprintfn "Parse Error: Unexpected end of file"
    | InvalidExpression msg ->
        eprintfn "Parse Error: Invalid expression - %s" msg

let printRuntimeError (error: RuntimeError) =
    match error with
    | UndefinedVariable name ->
        eprintfn "Runtime Error: Undefined variable '%s'" name
    | UndefinedFunction name ->
        eprintfn "Runtime Error: Undefined function '%s'" name
    | InvalidOperation op ->
        eprintfn "Runtime Error: Invalid operation '%s'" op
    | TypeError msg ->
        eprintfn "Runtime Error: Type error - %s" msg
    | DivisionByZero ->
        eprintfn "Runtime Error: Division by zero"

let executeFile (filename: string) (verbose: bool) =
    try
        let content = File.ReadAllText(filename)
        if verbose then
            printfn "Reading file: %s" filename
            printfn "Content: %s" content
        
        match tokenize content with
        | Ok tokens ->
            if verbose then
                printfn "Tokens: %A" tokens
            
            match parse tokens with
            | Ok program ->
                if verbose then
                    printfn "AST: %A" program
                
                match interpret program with
                | Ok result ->
                    if verbose then
                        match result with
                        | Some value -> printfn "Result: %A" value
                        | None -> printfn "Program completed successfully"
                    0
                | Error err ->
                    printRuntimeError err
                    1
            | Error err ->
                printParseError err
                1
        | Error err ->
            printLexerError err
            1
    with
    | :? FileNotFoundException ->
        printError (sprintf "File not found: %s" filename)
        1
    | ex ->
        printError (sprintf "Error reading file: %s" ex.Message)
        1

let repl () =
    printfn "Teach REPL v1.0"
    printfn "Type 'exit' to quit"
    printfn ""
    
    let rec loop () =
        printf "teach> "
        let input = System.Console.ReadLine()
        
        match input with
        | "exit" | "quit" -> 
            printfn "Goodbye!"
            0
        | "" -> loop ()
        | _ ->
            match tokenize input with
            | Ok tokens ->
                match parse tokens with
                | Ok program ->
                    match interpret program with
                    | Ok result ->
                        match result with
                        | Some (Number n) -> printfn "%g" n
                        | Some (String s) -> printfn "%s" s
                        | Some (Boolean b) -> printfn "%b" b
                        | Some Unit -> ()
                        | None -> ()
                        loop ()
                    | Error err ->
                        printRuntimeError err
                        loop ()
                | Error err ->
                    printParseError err
                    loop ()
            | Error err ->
                printLexerError err
                loop ()
    
    loop ()

let run (args: string array) =
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    
    try
        let results = parser.Parse(args)
        
        if results.Contains Help then
            printfn "%s" (parser.PrintUsage())
            0
        elif results.Contains Interactive then
            repl ()
        elif results.Contains File then
            let filename = results.GetResult File
            let verbose = results.Contains Verbose
            executeFile filename verbose
        else
            printfn "%s" (parser.PrintUsage())
            0
    with
    | :? ArguParseException as ex ->
        printError ex.Message
        printfn "%s" (parser.PrintUsage())
        1
    | ex ->
        printError ex.Message
        1