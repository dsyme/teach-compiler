module Teach.EnhancedCLI

open Argu
open System.IO
open System
open Teach.Lexer
open Teach.Parser  
open Teach.Interpreter

type Arguments =
    | [<MainCommand; ExactlyOnce; Last>] File of string
    | [<AltCommandLine("-i"); AltCommandLine("--interactive")>] Interactive
    | [<AltCommandLine("-v"); AltCommandLine("--verbose")>] Verbose
    | [<AltCommandLine("-h"); AltCommandLine("--help")>] Help
    | [<AltCommandLine("--version")>] Version
    | [<AltCommandLine("--debug")>] Debug
    | [<AltCommandLine("-t"); AltCommandLine("--time")>] Time
    | [<AltCommandLine("--ast")>] ShowAST
    | [<AltCommandLine("--tokens")>] ShowTokens
    
    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | File _ -> "specify a Teach program file to execute"
            | Interactive -> "run in interactive REPL mode"
            | Verbose -> "enable verbose output"
            | Help -> "show this help message"
            | Version -> "show version information"
            | Debug -> "enable debug mode with detailed error information"
            | Time -> "show execution time"
            | ShowAST -> "show the Abstract Syntax Tree"
            | ShowTokens -> "show the token stream"

let version = "1.0.0"

let printBanner () =
    printfn "Teach Programming Language v%s" version
    printfn "An educational programming language for learning"
    printfn "Copyright (c) 2025 Teach Language Team"
    printfn ""

let printError (error: string) =
    Console.ForegroundColor <- ConsoleColor.Red
    eprintfn "Error: %s" error
    Console.ResetColor()

let printWarning (warning: string) =
    Console.ForegroundColor <- ConsoleColor.Yellow
    eprintfn "Warning: %s" warning
    Console.ResetColor()

let printSuccess (message: string) =
    Console.ForegroundColor <- ConsoleColor.Green
    eprintfn "Success: %s" message
    Console.ResetColor()

let printDebug (message: string) =
    Console.ForegroundColor <- ConsoleColor.Cyan
    eprintfn "Debug: %s" message
    Console.ResetColor()

let printLexerError (error: LexerError) (debug: bool) =
    match error with
    | UnexpectedCharacter (c, line, col) ->
        printError (sprintf "Unexpected character '%c' at line %d, column %d" c line col)
        if debug then
            printDebug (sprintf "Character code: %d" (int c))
    | UnterminatedString (line, col) ->
        printError (sprintf "Unterminated string at line %d, column %d" line col)
        if debug then
            printDebug "Make sure all strings are properly closed with quotes"

let printParseError (error: ParseError) (debug: bool) =
    match error with
    | UnexpectedToken (token, pos) ->
        printError (sprintf "Unexpected token %A at position %d" token pos)
        if debug then
            printDebug (sprintf "Token type: %s" (token.GetType().Name))
    | UnexpectedEndOfFile ->
        printError "Unexpected end of file"
        if debug then
            printDebug "The program ended unexpectedly. Check for missing closing braces or parentheses."
    | InvalidExpression msg ->
        printError (sprintf "Invalid expression - %s" msg)
        if debug then
            printDebug "Check the syntax of your expressions"

let printRuntimeError (error: RuntimeError) (debug: bool) =
    match error with
    | UndefinedVariable name ->
        printError (sprintf "Undefined variable '%s'" name)
        if debug then
            printDebug (sprintf "Variable '%s' was used before being defined" name)
    | UndefinedFunction name ->
        printError (sprintf "Undefined function '%s'" name)
        if debug then
            printDebug (sprintf "Function '%s' was called but not defined" name)
    | InvalidOperation op ->
        printError (sprintf "Invalid operation '%s'" op)
        if debug then
            printDebug (sprintf "Operation '%s' is not supported for the given types" op)
    | TypeError msg ->
        printError (sprintf "Type error - %s" msg)
        if debug then
            printDebug "Check that you're using compatible types in operations"
    | DivisionByZero ->
        printError "Division by zero"
        if debug then
            printDebug "Cannot divide by zero. Check your divisor values."

let executeFile (filename: string) (verbose: bool) (debug: bool) (showTokens: bool) (showAST: bool) (showTime: bool) =
    let stopwatch = System.Diagnostics.Stopwatch.StartNew()
    
    try
        if verbose then
            printfn "Reading file: %s" filename
        
        let content = File.ReadAllText(filename)
        
        if verbose then
            printfn "File content (%d characters):" content.Length
            printfn "%s" content
            printfn "---"
        
        // Tokenization
        let tokenizeStart = stopwatch.ElapsedMilliseconds
        match tokenize content with
        | Ok tokens ->
            let tokenizeEnd = stopwatch.ElapsedMilliseconds
            
            if showTokens then
                printfn "Tokens:"
                tokens |> List.iter (printfn "  %A")
                printfn "---"
            
            if verbose then
                printfn "Tokenization completed in %d ms" (tokenizeEnd - tokenizeStart)
                printfn "Token count: %d" tokens.Length
            
            // Parsing
            let parseStart = stopwatch.ElapsedMilliseconds
            match parse tokens with
            | Ok program ->
                let parseEnd = stopwatch.ElapsedMilliseconds
                
                if showAST then
                    printfn "Abstract Syntax Tree:"
                    program |> List.iter (printfn "  %A")
                    printfn "---"
                
                if verbose then
                    printfn "Parsing completed in %d ms" (parseEnd - parseStart)
                    printfn "AST nodes: %d" program.Length
                
                // Interpretation
                let interpretStart = stopwatch.ElapsedMilliseconds
                match interpret program with
                | Ok result ->
                    let interpretEnd = stopwatch.ElapsedMilliseconds
                    
                    if verbose then
                        printfn "Interpretation completed in %d ms" (interpretEnd - interpretStart)
                        match result with
                        | Some value -> printfn "Final result: %A" value
                        | None -> printfn "Program completed successfully"
                    
                    if showTime then
                        stopwatch.Stop()
                        printfn "Total execution time: %d ms" stopwatch.ElapsedMilliseconds
                    
                    0
                | Error err ->
                    printRuntimeError err debug
                    1
            | Error err ->
                printParseError err debug
                1
        | Error err ->
            printLexerError err debug
            1
    with
    | :? FileNotFoundException ->
        printError (sprintf "File not found: %s" filename)
        if debug then
            printDebug (sprintf "Current directory: %s" (Directory.GetCurrentDirectory()))
            printDebug (sprintf "Full path would be: %s" (Path.GetFullPath(filename)))
        1
    | :? UnauthorizedAccessException ->
        printError (sprintf "Permission denied: %s" filename)
        1
    | ex ->
        printError (sprintf "Error reading file: %s" ex.Message)
        if debug then
            printDebug (sprintf "Exception type: %s" (ex.GetType().Name))
            printDebug (sprintf "Stack trace: %s" ex.StackTrace)
        1

let enhancedRepl (debug: bool) =
    printBanner()
    printfn "Type 'help' for help, 'exit' or 'quit' to quit"
    printfn ""
    
    let rec loop (history: string list) =
        printf "teach> "
        let input = Console.ReadLine()
        
        match input with
        | null | "exit" | "quit" -> 
            printSuccess "Goodbye!"
            0
        | "help" ->
            printfn "Available commands:"
            printfn "  exit, quit    - Exit the REPL"
            printfn "  help          - Show this help message"
            printfn "  clear         - Clear the screen"
            printfn "  history       - Show command history"
            printfn "  version       - Show version information"
            printfn ""
            printfn "Language features:"
            printfn "  Variables:    x = 5"
            printfn "  Functions:    function add(a, b) { return a + b; }"
            printfn "  Conditionals: if (x > 0) { print(\"positive\"); }"
            printfn "  Loops:        while (x > 0) { x = x - 1; }"
            printfn "  Built-ins:    print(\"hello\"), input(\"prompt\")"
            printfn ""
            loop history
        | "clear" ->
            Console.Clear()
            loop history
        | "history" ->
            printfn "Command history:"
            history |> List.rev |> List.iteri (fun i cmd -> printfn "%d: %s" (i+1) cmd)
            printfn ""
            loop history
        | "version" ->
            printfn "Teach Programming Language v%s" version
            printfn ""
            loop history
        | "" ->
            loop history
        | _ ->
            let newHistory = input :: history
            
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
                        loop newHistory
                    | Error err ->
                        printRuntimeError err debug
                        loop newHistory
                | Error err ->
                    printParseError err debug
                    loop newHistory
            | Error err ->
                printLexerError err debug
                loop newHistory
    
    loop []

let run (args: string array) =
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    
    try
        let results = parser.Parse(args)
        
        if results.Contains Help then
            printfn "%s" (parser.PrintUsage())
            0
        elif results.Contains Version then
            printBanner()
            0
        elif results.Contains Interactive then
            let debug = results.Contains Debug
            enhancedRepl debug
        elif results.Contains File then
            let filename = results.GetResult File
            let verbose = results.Contains Verbose
            let debug = results.Contains Debug
            let showTokens = results.Contains ShowTokens
            let showAST = results.Contains ShowAST
            let showTime = results.Contains Time
            executeFile filename verbose debug showTokens showAST showTime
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
        if args |> Array.contains "--debug" then
            printDebug (sprintf "Exception type: %s" (ex.GetType().Name))
            printDebug (sprintf "Stack trace: %s" ex.StackTrace)
        1