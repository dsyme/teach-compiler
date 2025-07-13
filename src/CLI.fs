module Teach.CLI

open Argu
open System.IO
open Teach.Lexer
open Teach.Parser  
open Teach.Interpreter

type Arguments =
    | [<MainCommand; Last>] File of string
    | [<AltCommandLine("-i")>] Interactive
    | [<AltCommandLine("-v")>] Verbose
    
    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | File _ -> "specify a Teach program file to execute"
            | Interactive -> "run in interactive REPL mode"
            | Verbose -> "enable verbose output"

let printError (error: string) =
    eprintfn "Error: %s" error

let printLexerError (error: LexerError) =
    match error with
    | UnexpectedCharacter (c, line, col) ->
        eprintfn "🚫 Unexpected character '%c' at line %d, column %d" c line col
        eprintfn "💡 This character isn't recognized in the Teach language. Check for typos or unsupported symbols."
    | UnterminatedString (line, col) ->
        eprintfn "🚫 Unterminated string at line %d, column %d" line col
        eprintfn "💡 You started a string with \" but forgot to close it. Add a closing \" at the end."

let printParseError (error: ParseError) =
    match error with
    | UnexpectedToken (token, pos) ->
        eprintfn "🚫 Unexpected token %A at position %d" token pos
        eprintfn "💡 The program structure isn't quite right. Check for missing semicolons, parentheses, or braces."
    | UnexpectedEndOfFile ->
        eprintfn "🚫 The program ended unexpectedly"
        eprintfn "💡 You might be missing a closing brace } or parenthesis ) somewhere."
    | InvalidExpression msg ->
        eprintfn "🚫 Invalid expression: %s" msg
        eprintfn "💡 Check your syntax - make sure expressions are properly formed."

let printRuntimeError (error: RuntimeError) =
    match error with
    | UndefinedVariable (name, suggestion) ->
        eprintfn "🚫 Oops! Variable '%s' is not defined yet." name
        eprintfn "💡 You need to create the variable first with: let %s = <value>" name
        match suggestion with
        | Some s -> eprintfn "   Did you mean '%s'?" s
        | None -> ()
    | UndefinedFunction (name, suggestion) ->
        eprintfn "🚫 Oops! Function '%s' doesn't exist." name
        eprintfn "💡 Check if you spelled it correctly or if you need to define it first."
        match suggestion with
        | Some s -> eprintfn "   Did you mean '%s'?" s
        | None -> ()
    | InvalidOperation op ->
        eprintfn "🚫 Invalid operation: %s" op
    | TypeError msg ->
        eprintfn "🚫 Type error: %s" msg
        eprintfn "💡 Make sure you're using the right types of values (numbers, text, true/false)"
    | DivisionByZero ->
        eprintfn "🚫 Math error: You can't divide by zero!"
        eprintfn "💡 Division by zero is undefined in mathematics. Try dividing by a number other than 0."
    | InvalidArguments (funcName, explanation) ->
        eprintfn "🚫 Function '%s' got the wrong arguments." funcName
        eprintfn "💡 %s" explanation
    | IndexOutOfRange explanation ->
        eprintfn "🚫 Index out of range: %s" explanation
        eprintfn "💡 Make sure your start position and length are within the string bounds."
    | InvalidNumberFormat explanation ->
        eprintfn "🚫 Number format error: %s" explanation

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
                        | Some (Array elements) ->
                            let formatValue = function
                                | Number n -> string n
                                | String s -> sprintf "\"%s\"" s
                                | Boolean b -> string b
                                | Unit -> "()"
                                | Function _ -> "<function>"
                                | Array _ -> "<array>"
                            let elementsStr = elements |> List.map formatValue |> String.concat ", "
                            printfn "[%s]" elementsStr
                        | Some (Function _) -> printfn "<function>"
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
    
    // Handle help explicitly
    if args.Length > 0 && (args[0] = "--help" || args[0] = "-h") then
        printfn "%s" (parser.PrintUsage())
        0
    else
        try
            // Reorder arguments to put flags before file arguments for Argu compatibility
            let reorderedArgs = 
                let flags = args |> Array.filter (fun arg -> arg.StartsWith("-"))
                let nonFlags = args |> Array.filter (fun arg -> not (arg.StartsWith("-")))
                Array.append flags nonFlags
            
            let results = parser.ParseCommandLine(reorderedArgs)
            
            if results.Contains Interactive then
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
