module Teach.EnhancedCLI

open Argu
open System.IO
open Teach.Lexer
open Teach.Parser  
open Teach.Interpreter
open Teach.ErrorHandling
open Teach.Debugger

type Arguments =
    | [<MainCommand; ExactlyOnce; Last>] File of string
    | [<AltCommandLine("-i"); AltCommandLine("--interactive")>] Interactive
    | [<AltCommandLine("-v"); AltCommandLine("--verbose")>] Verbose
    | [<AltCommandLine("-d"); AltCommandLine("--debug")>] Debug
    | [<AltCommandLine("-s"); AltCommandLine("--step")>] StepByStep
    | [<AltCommandLine("-a"); AltCommandLine("--analyze")>] Analyze
    | [<AltCommandLine("-h"); AltCommandLine("--help")>] Help
    | [<AltCommandLine("-e"); AltCommandLine("--explain")>] ExplainErrors
    
    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | File _ -> "specify a Teach program file to execute"
            | Interactive -> "run in interactive REPL mode"
            | Verbose -> "enable verbose output"
            | Debug -> "enable debugging mode with step-by-step execution"
            | StepByStep -> "enable step-by-step interactive debugging"
            | Analyze -> "analyze code for potential issues and provide tips"
            | Help -> "show this help message"
            | ExplainErrors -> "provide detailed educational explanations for errors"

let printWelcome () =
    printfn "🎓 Welcome to the Teach Programming Language!"
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    printfn "This is an educational programming language designed to help you learn programming concepts."
    printfn "Try running your programs with different options to see how they work!"
    printfn ""
    printfn "💡 Helpful options:"
    printfn "  --debug     : See how your program runs step by step"
    printfn "  --analyze   : Get tips and warnings about your code"
    printfn "  --explain   : Get detailed explanations when errors occur"
    printfn "  --verbose   : See detailed information about what's happening"
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    printfn ""

let printEnhancedError (error: LexerError) (sourceCode: string option) (explainErrors: bool) =
    if explainErrors then
        let enhancedError = enhanceLexerError error sourceCode
        printfn "%s" (formatEnhancedError enhancedError)
    else
        match error with
        | UnexpectedCharacter (c, line, col) ->
            eprintfn "❌ Lexer Error: Unexpected character '%c' at line %d, column %d" c line col
        | UnterminatedString (line, col) ->
            eprintfn "❌ Lexer Error: Unterminated string at line %d, column %d" line col

let printEnhancedParseError (error: ParseError) (sourceCode: string option) (explainErrors: bool) =
    if explainErrors then
        let enhancedError = enhanceParseError error sourceCode
        printfn "%s" (formatEnhancedError enhancedError)
    else
        match error with
        | UnexpectedToken (token, pos) ->
            eprintfn "❌ Parse Error: Unexpected token %A at position %d" token pos
        | UnexpectedEndOfFile ->
            eprintfn "❌ Parse Error: Unexpected end of file"
        | InvalidExpression msg ->
            eprintfn "❌ Parse Error: Invalid expression - %s" msg

let printEnhancedRuntimeError (error: RuntimeError) (sourceCode: string option) (explainErrors: bool) =
    if explainErrors then
        let enhancedError = enhanceRuntimeError error sourceCode
        printfn "%s" (formatEnhancedError enhancedError)
    else
        match error with
        | UndefinedVariable name ->
            eprintfn "❌ Runtime Error: Undefined variable '%s'" name
        | UndefinedFunction name ->
            eprintfn "❌ Runtime Error: Undefined function '%s'" name
        | InvalidOperation op ->
            eprintfn "❌ Runtime Error: Invalid operation '%s'" op
        | TypeError msg ->
            eprintfn "❌ Runtime Error: Type error - %s" msg
        | DivisionByZero ->
            eprintfn "❌ Runtime Error: Division by zero"

let analyzeAndShowTips (program: Program) (sourceCode: string) =
    printfn "🔍 Code Analysis Results:"
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    
    // Check for common mistakes in source code
    let codeWarnings = analyzeCodeForCommonMistakes sourceCode
    if not (List.isEmpty codeWarnings) then
        printfn "⚠️  Common Issues Found:"
        for warning in codeWarnings do
            printfn "  %s" warning
        printfn ""
    
    // Analyze the program structure
    let programWarnings = analyzeProgram program
    if not (List.isEmpty programWarnings) then
        printfn "⚠️  Potential Issues:"
        for warning in programWarnings do
            printfn "  %s" warning
        printfn ""
    
    // Get educational tips
    let tips = getEducationalTips program
    if not (List.isEmpty tips) then
        printfn "💡 Educational Tips:"
        for tip in tips do
            printfn "  %s" tip
        printfn ""
    
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    printfn ""

let executeFile (filename: string) (verbose: bool) (debug: bool) (stepByStep: bool) (analyze: bool) (explainErrors: bool) =
    try
        let content = File.ReadAllText(filename)
        printfn "📁 Reading file: %s" filename
        
        if verbose then
            printfn "📄 File content:"
            printfn "────────────────────────────────────────────────────────────────────────────────────"
            printfn "%s" content
            printfn "────────────────────────────────────────────────────────────────────────────────────"
            printfn ""
        
        match tokenize content with
        | Ok tokens ->
            if verbose then
                printfn "🔤 Tokens: %A" tokens
                printfn ""
            
            match parse tokens with
            | Ok program ->
                if verbose then
                    printfn "🌳 Abstract Syntax Tree:"
                    printfn "%A" program
                    printfn ""
                
                if analyze then
                    analyzeAndShowTips program content
                
                if stepByStep then
                    startInteractiveDebugSession program
                    0
                elif debug then
                    printfn "🐛 Running in debug mode..."
                    printfn ""
                    // For now, just run normally but with debug output
                    match interpret program with
                    | Ok result ->
                        printfn "✅ Program completed successfully!"
                        if verbose then
                            match result with
                            | Some value -> printfn "🎯 Final result: %A" value
                            | None -> printfn "🎯 Program completed with no return value"
                        0
                    | Error err ->
                        printEnhancedRuntimeError err (Some content) explainErrors
                        1
                else
                    printfn "🚀 Running program..."
                    printfn ""
                    match interpret program with
                    | Ok result ->
                        printfn ""
                        printfn "✅ Program completed successfully!"
                        if verbose then
                            match result with
                            | Some value -> printfn "🎯 Final result: %A" value
                            | None -> printfn "🎯 Program completed with no return value"
                        0
                    | Error err ->
                        printEnhancedRuntimeError err (Some content) explainErrors
                        1
            | Error err ->
                printEnhancedParseError err (Some content) explainErrors
                1
        | Error err ->
            printEnhancedError err (Some content) explainErrors
            1
    with
    | :? FileNotFoundException ->
        printfn "❌ File not found: %s" filename
        printfn "💡 Make sure the file exists and you've typed the path correctly."
        1
    | ex ->
        printfn "❌ Error reading file: %s" ex.Message
        1

let enhancedRepl (explainErrors: bool) =
    printfn "🎓 Teach Language Interactive Mode (REPL)"
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    printfn "Welcome to the interactive Teach programming environment!"
    printfn "Here you can type and run code one line at a time."
    printfn ""
    printfn "💡 Helpful commands:"
    printfn "  'exit' or 'quit' : Exit the REPL"
    printfn "  'help'           : Show this help message"
    printfn "  'clear'          : Clear the screen"
    printfn "  'vars'           : Show current variables"
    printfn ""
    printfn "Try typing something like: x = 5"
    printfn "Then try: print(x)"
    printfn "════════════════════════════════════════════════════════════════════════════════════════"
    printfn ""
    
    let rec loop () =
        printf "teach> "
        let input = System.Console.ReadLine()
        
        match input.ToLower().Trim() with
        | "exit" | "quit" -> 
            printfn "👋 Goodbye! Thanks for using Teach!"
            0
        | "help" ->
            printfn "💡 Available commands:"
            printfn "  'exit' or 'quit' : Exit the REPL"
            printfn "  'help'           : Show this help message"
            printfn "  'clear'          : Clear the screen"
            printfn "  'vars'           : Show current variables"
            printfn ""
            printfn "💡 You can also type any Teach code to run it immediately!"
            printfn "Examples:"
            printfn "  x = 10"
            printfn "  print(x)"
            printfn "  print(\"Hello World\")"
            printfn "  if (x > 5) print(\"x is big\")"
            loop ()
        | "clear" ->
            System.Console.Clear()
            printfn "🎓 Teach Language Interactive Mode (REPL)"
            printfn "Type 'help' for available commands."
            printfn ""
            loop ()
        | "vars" ->
            printfn "📊 Current variables: (feature coming soon)"
            loop ()
        | "" -> 
            loop ()
        | _ ->
            match tokenize input with
            | Ok tokens ->
                match parse tokens with
                | Ok program ->
                    match interpret program with
                    | Ok result ->
                        match result with
                        | Some (Number n) -> printfn "➡️  %g" n
                        | Some (String s) -> printfn "➡️  %s" s
                        | Some (Boolean b) -> printfn "➡️  %b" b
                        | Some Unit -> printfn "✅ Done"
                        | None -> printfn "✅ Done"
                        loop ()
                    | Error err ->
                        printEnhancedRuntimeError err (Some input) explainErrors
                        loop ()
                | Error err ->
                    printEnhancedParseError err (Some input) explainErrors
                    loop ()
            | Error err ->
                printEnhancedError err (Some input) explainErrors
                loop ()
    
    loop ()

let run (args: string array) =
    let parser = ArgumentParser.Create<Arguments>(programName = "teach")
    
    try
        if args.Length = 0 then
            printWelcome ()
            printfn "Usage: teach [options] <file>"
            printfn "   or: teach --interactive"
            printfn ""
            printfn "%s" (parser.PrintUsage())
            0
        else
            let results = parser.Parse(args)
            
            let explainErrors = results.Contains ExplainErrors
            let verbose = results.Contains Verbose
            let debug = results.Contains Debug
            let stepByStep = results.Contains StepByStep
            let analyze = results.Contains Analyze
            
            if results.Contains Help then
                printWelcome ()
                printfn "%s" (parser.PrintUsage())
                0
            elif results.Contains Interactive then
                enhancedRepl explainErrors
            elif results.Contains File then
                let filename = results.GetResult File
                executeFile filename verbose debug stepByStep analyze explainErrors
            else
                printWelcome ()
                printfn "%s" (parser.PrintUsage())
                0
    with
    | :? ArguParseException as ex ->
        printfn "❌ Command line error: %s" ex.Message
        printfn ""
        printfn "💡 Try: teach --help"
        1
    | ex ->
        printfn "❌ Unexpected error: %s" ex.Message
        1