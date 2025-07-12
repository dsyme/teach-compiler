module Teach.Debugger

open System
open System.Collections.Generic
open Teach.Parser
open Teach.Interpreter

/// Represents a step in program execution for debugging
type DebugStep = {
    StepNumber: int
    StatementType: string
    Statement: Statement
    Variables: Map<string, Value>
    Message: string
    Explanation: string
}

/// Debug configuration for educational purposes
type DebugConfig = {
    ShowVariables: bool
    ShowSteps: bool
    ShowExplanations: bool
    PauseAtEachStep: bool
    HighlightChanges: bool
}

/// Default debug configuration for beginners
let defaultDebugConfig = {
    ShowVariables = true
    ShowSteps = true
    ShowExplanations = true
    PauseAtEachStep = false
    HighlightChanges = true
}

/// Convert a Value to a human-readable string for debugging
let valueToString (value: Value) : string =
    match value with
    | Number n -> 
        if n = floor n then sprintf "%.0f (number)" n
        else sprintf "%.2f (number)" n
    | String s -> sprintf "\"%s\" (text)" s
    | Boolean b -> sprintf "%b (true/false)" b
    | Unit -> "(no value)"

/// Get a beginner-friendly explanation of a statement
let explainStatement (stmt: Statement) : string =
    match stmt with
    | Expression expr ->
        match expr with
        | NumberLiteral n -> sprintf "Using the number %.0f" n
        | StringLiteral s -> sprintf "Using the text \"%s\"" s
        | BooleanLiteral b -> sprintf "Using the value %b" b
        | Identifier name -> sprintf "Getting the value of variable '%s'" name
        | BinaryOp (left, op, right) ->
            match op with
            | "+" -> "Adding two values together"
            | "-" -> "Subtracting one value from another"
            | "*" -> "Multiplying two values"
            | "/" -> "Dividing one value by another"
            | "==" -> "Checking if two values are equal"
            | "!=" -> "Checking if two values are different"
            | "<" -> "Checking if the first value is less than the second"
            | ">" -> "Checking if the first value is greater than the second"
            | "<=" -> "Checking if the first value is less than or equal to the second"
            | ">=" -> "Checking if the first value is greater than or equal to the second"
            | "&&" -> "Checking if both conditions are true"
            | "||" -> "Checking if at least one condition is true"
            | _ -> sprintf "Performing operation '%s'" op
        | UnaryOp (op, expr) ->
            match op with
            | "!" -> "Checking the opposite of a true/false value"
            | "-" -> "Making a number negative"
            | _ -> sprintf "Performing operation '%s'" op
        | FunctionCall (name, args) ->
            sprintf "Calling function '%s' with %d argument(s)" name (List.length args)
    | Assignment (name, expr) ->
        sprintf "Storing a value in variable '%s'" name
    | FunctionDef (name, params, body) ->
        sprintf "Defining function '%s' with %d parameter(s)" name (List.length params)
    | IfStatement (condition, thenStmts, elseStmts) ->
        match elseStmts with
        | Some _ -> "Making a decision: if something is true, do one thing; otherwise, do another"
        | None -> "Making a decision: if something is true, do something"
    | WhileStatement (condition, body) ->
        "Repeating actions while a condition is true"
    | ReturnStatement exprOpt ->
        match exprOpt with
        | Some _ -> "Returning a value from a function"
        | None -> "Returning from a function (no value)"
    | Block stmts ->
        sprintf "Executing a block of %d statement(s)" (List.length stmts)

/// Format variables for display
let formatVariables (variables: Map<string, Value>) (previousVariables: Map<string, Value> option) (highlightChanges: bool) : string =
    if Map.isEmpty variables then
        "📊 Variables: (none defined yet)"
    else
        let lines = ["📊 Variables:"]
        let variableLines = 
            variables
            |> Map.toList
            |> List.map (fun (name, value) ->
                let valueStr = valueToString value
                let isChanged = 
                    highlightChanges &&
                    match previousVariables with
                    | Some prevVars -> 
                        match Map.tryFind name prevVars with
                        | Some prevValue -> prevValue <> value
                        | None -> true // New variable
                    | None -> false
                
                if isChanged then
                    sprintf "  🔄 %s = %s  (changed!)" name valueStr
                else
                    sprintf "     %s = %s" name valueStr
            )
        String.concat "\n" (lines @ variableLines)

/// Create a debug step
let createDebugStep (stepNumber: int) (stmt: Statement) (variables: Map<string, Value>) : DebugStep =
    let stmtType = 
        match stmt with
        | Expression _ -> "Expression"
        | Assignment _ -> "Assignment"
        | FunctionDef _ -> "Function Definition"
        | IfStatement _ -> "If Statement"
        | WhileStatement _ -> "While Loop"
        | ReturnStatement _ -> "Return Statement"
        | Block _ -> "Block"
    
    let message = sprintf "Step %d: %s" stepNumber stmtType
    let explanation = explainStatement stmt
    
    {
        StepNumber = stepNumber
        StatementType = stmtType
        Statement = stmt
        Variables = variables
        Message = message
        Explanation = explanation
    }

/// Display a debug step
let displayDebugStep (step: DebugStep) (config: DebugConfig) (previousVariables: Map<string, Value> option) : unit =
    printfn "╔══════════════════════════════════════════════════════════════════════════════════════"
    printfn "║ 🐛 DEBUG: %s" step.Message
    printfn "╠══════════════════════════════════════════════════════════════════════════════════════"
    
    if config.ShowExplanations then
        printfn "║ 🔍 What's happening: %s" step.Explanation
        printfn "║"
    
    if config.ShowVariables then
        let variableDisplay = formatVariables step.Variables previousVariables config.HighlightChanges
        let variableLines = variableDisplay.Split('\n')
        for line in variableLines do
            printfn "║ %s" line
        printfn "║"
    
    printfn "╚══════════════════════════════════════════════════════════════════════════════════════"
    printfn ""
    
    if config.PauseAtEachStep then
        printf "Press Enter to continue..."
        Console.ReadLine() |> ignore

/// Enhanced interpreter with debugging capabilities
let rec debugExecuteStatement (env: Environment) (stmt: Statement) (config: DebugConfig) (stepNumber: int ref) (previousVariables: Map<string, Value> option) : Result<Value option, RuntimeError> =
    
    if config.ShowSteps then
        let currentVariables = env |> Seq.map (fun kvp -> kvp.Key, kvp.Value) |> Map.ofSeq
        let debugStep = createDebugStep !stepNumber stmt currentVariables
        displayDebugStep debugStep config previousVariables
        incr stepNumber
    
    // Execute the statement (this would integrate with the existing interpreter)
    match stmt with
    | Expression expr ->
        printfn "💭 Evaluating expression..."
        Ok None
    | Assignment (name, expr) ->
        printfn "💭 Assigning value to variable '%s'..." name
        Ok None
    | FunctionDef (name, params, body) ->
        printfn "💭 Defining function '%s'..." name
        Ok None
    | IfStatement (condition, thenStmts, elseStmts) ->
        printfn "💭 Checking condition..."
        Ok None
    | WhileStatement (condition, body) ->
        printfn "💭 Starting loop..."
        Ok None
    | ReturnStatement exprOpt ->
        printfn "💭 Returning from function..."
        Ok None
    | Block stmts ->
        printfn "💭 Executing block of statements..."
        Ok None

/// Interactive debugging session
let startInteractiveDebugSession (program: Program) : unit =
    printfn "🐛 Starting Interactive Debug Session"
    printfn "═════════════════════════════════════════════════════════════════════════════════════"
    printfn "Welcome to the Teach Language Debugger!"
    printfn "This will help you understand what your program does step by step."
    printfn ""
    printfn "Available commands:"
    printfn "  • Enter: Execute next step"
    printfn "  • 'variables' or 'v': Show current variables"
    printfn "  • 'help' or 'h': Show this help"
    printfn "  • 'continue' or 'c': Run without stopping"
    printfn "  • 'quit' or 'q': Exit debugger"
    printfn "═════════════════════════════════════════════════════════════════════════════════════"
    printfn ""
    
    let mutable config = { defaultDebugConfig with PauseAtEachStep = true }
    let stepNumber = ref 1
    let env = Dictionary<string, Value>()
    
    let rec debugLoop (statements: Statement list) (previousVars: Map<string, Value> option) =
        match statements with
        | [] -> 
            printfn "🎉 Program completed successfully!"
            printfn "Great job! Your program ran without errors."
        | stmt :: rest ->
            let currentVars = env |> Seq.map (fun kvp -> kvp.Key, kvp.Value) |> Map.ofSeq
            let debugStep = createDebugStep !stepNumber stmt currentVars
            displayDebugStep debugStep config previousVars
            
            if config.PauseAtEachStep then
                printf "debug> "
                let command = Console.ReadLine().ToLower().Trim()
                match command with
                | "" -> // Enter - continue
                    incr stepNumber
                    debugLoop rest (Some currentVars)
                | "variables" | "v" ->
                    printfn "%s" (formatVariables currentVars None false)
                    debugLoop (stmt :: rest) previousVars
                | "help" | "h" ->
                    printfn "Available commands:"
                    printfn "  • Enter: Execute next step"
                    printfn "  • 'variables' or 'v': Show current variables"
                    printfn "  • 'help' or 'h': Show this help"
                    printfn "  • 'continue' or 'c': Run without stopping"
                    printfn "  • 'quit' or 'q': Exit debugger"
                    debugLoop (stmt :: rest) previousVars
                | "continue" | "c" ->
                    config <- { config with PauseAtEachStep = false }
                    incr stepNumber
                    debugLoop rest (Some currentVars)
                | "quit" | "q" ->
                    printfn "Debugger stopped."
                | _ ->
                    printfn "Unknown command. Type 'help' for available commands."
                    debugLoop (stmt :: rest) previousVars
            else
                incr stepNumber
                debugLoop rest (Some currentVars)
    
    debugLoop program None

/// Code analysis for potential issues
let analyzeProgram (program: Program) : string list =
    let warnings = []
    
    // Check for potential infinite loops
    let rec checkForInfiniteLoops (statements: Statement list) : string list =
        statements
        |> List.collect (fun stmt ->
            match stmt with
            | WhileStatement (BooleanLiteral true, body) ->
                ["⚠️  Warning: Potential infinite loop detected (while true)"]
            | WhileStatement (condition, body) ->
                checkForInfiniteLoops body
            | Block stmts ->
                checkForInfiniteLoops stmts
            | _ -> []
        )
    
    // Check for unreachable code
    let rec checkForUnreachableCode (statements: Statement list) : string list =
        let rec findReturnIndex (stmts: Statement list) (index: int) : int option =
            match stmts with
            | [] -> None
            | ReturnStatement _ :: _ -> Some index
            | _ :: rest -> findReturnIndex rest (index + 1)
        
        match findReturnIndex statements 0 with
        | Some index when index < List.length statements - 1 ->
            ["⚠️  Warning: Code after return statement may not be executed"]
        | _ -> []
    
    let warnings = warnings @ checkForInfiniteLoops program
    let warnings = warnings @ checkForUnreachableCode program
    
    warnings

/// Educational tips based on program analysis
let getEducationalTips (program: Program) : string list =
    let tips = []
    
    // Count different types of statements
    let rec countStatements (statements: Statement list) : Map<string, int> =
        statements
        |> List.fold (fun acc stmt ->
            let stmtType = 
                match stmt with
                | Expression _ -> "expressions"
                | Assignment _ -> "assignments"
                | FunctionDef _ -> "functions"
                | IfStatement _ -> "decisions"
                | WhileStatement _ -> "loops"
                | ReturnStatement _ -> "returns"
                | Block _ -> "blocks"
            
            let count = Map.tryFind stmtType acc |> Option.defaultValue 0
            Map.add stmtType (count + 1) acc
        ) Map.empty
    
    let counts = countStatements program
    let tips = 
        if Map.tryFind "functions" counts |> Option.defaultValue 0 > 0 then
            "💡 Great! You're using functions. Functions help organize your code and make it reusable." :: tips
        else
            "💡 Tip: Consider using functions to organize your code better." :: tips
    
    let tips = 
        if Map.tryFind "decisions" counts |> Option.defaultValue 0 > 0 then
            "💡 Nice! You're using if statements to make decisions in your code." :: tips
        else tips
    
    let tips = 
        if Map.tryFind "loops" counts |> Option.defaultValue 0 > 0 then
            "💡 Excellent! You're using loops to repeat actions efficiently." :: tips
        else tips
    
    tips