module Teach.ErrorHandling

open System
open Teach.Lexer
open Teach.Parser

/// Context information for errors
type ErrorContext = {
    Line: int
    Column: int
    SourceCode: string option
    SurroundingCode: string option
}

/// Enhanced error information with educational context
type EnhancedError = {
    ErrorType: string
    Message: string
    Explanation: string
    Suggestion: string option
    Context: ErrorContext option
    Example: string option
}

/// Common beginner mistakes and their explanations
let commonMistakes = [
    ("forgot_semicolon", "You might have forgotten a semicolon (;) at the end of a statement")
    ("mismatched_parentheses", "Check if you have matching opening and closing parentheses")
    ("undefined_variable", "Make sure you've declared and assigned a value to this variable first")
    ("wrong_function_name", "Check if you spelled the function name correctly")
    ("division_by_zero", "You cannot divide by zero - this would cause a mathematical error")
    ("type_mismatch", "You're trying to use incompatible types together")
    ("missing_quotes", "Text values (strings) need to be surrounded by quotes")
    ("case_sensitive", "Variable and function names are case-sensitive")
]

/// Get explanation for common mistakes
let getExplanation (errorType: string) : string =
    match List.tryFind (fun (key, _) -> key = errorType) commonMistakes with
    | Some (_, explanation) -> explanation
    | None -> "This is a programming error that needs to be fixed."

/// Create enhanced lexer error with educational context
let enhanceLexerError (error: LexerError) (sourceCode: string option) : EnhancedError =
    match error with
    | UnexpectedCharacter (c, line, col) ->
        let context = {
            Line = line
            Column = col
            SourceCode = sourceCode
            SurroundingCode = None
        }
        
        let suggestion = 
            match c with
            | '"' -> Some "If you're trying to write text, make sure to close your string with another quote (\")."
            | '(' | ')' -> Some "Check if you have matching parentheses in your code."
            | '{' | '}' -> Some "Check if you have matching braces in your code."
            | _ -> Some (sprintf "The character '%c' is not recognized. Check if you meant to use a different character." c)
        
        {
            ErrorType = "UnexpectedCharacter"
            Message = sprintf "Unexpected character '%c' at line %d, column %d" c line col
            Explanation = "The computer found a character it doesn't understand in your code."
            Suggestion = suggestion
            Context = Some context
            Example = Some "// Good example:\nprint(\"Hello World\");\n\n// Bad example:\nprint(\"Hello World\")@; // @ is not a valid character"
        }
    
    | UnterminatedString (line, col) ->
        let context = {
            Line = line
            Column = col
            SourceCode = sourceCode
            SurroundingCode = None
        }
        
        {
            ErrorType = "UnterminatedString"
            Message = sprintf "Unterminated string at line %d, column %d" line col
            Explanation = "You started a text string with a quote (\") but didn't finish it with another quote."
            Suggestion = Some "Add a closing quote (\") at the end of your text."
            Context = Some context
            Example = Some "// Good example:\nprint(\"Hello World\");\n\n// Bad example:\nprint(\"Hello World); // Missing closing quote"
        }

/// Create enhanced parser error with educational context
let enhanceParseError (error: ParseError) (sourceCode: string option) : EnhancedError =
    match error with
    | UnexpectedToken (token, pos) ->
        let context = {
            Line = 0
            Column = pos
            SourceCode = sourceCode
            SurroundingCode = None
        }
        
        let (suggestion, example) = 
            match token with
            | LeftParen -> 
                (Some "You might be missing a closing parenthesis ')' somewhere in your code.",
                 Some "// Good example:\nprint(\"Hello\");\n\n// Bad example:\nprint(\"Hello\"; // Missing closing parenthesis")
            | RightParen ->
                (Some "You might have an extra closing parenthesis ')' or be missing an opening parenthesis '('.",
                 Some "// Good example:\nprint(\"Hello\");\n\n// Bad example:\nprint\"Hello\"); // Missing opening parenthesis")
            | Semicolon ->
                (Some "You might have put a semicolon in the wrong place or be missing other punctuation.",
                 Some "// Good example:\nx = 5;\n\n// Bad example:\nx = ; 5; // Semicolon in wrong place")
            | _ ->
                (Some "Check the syntax around this area of your code.",
                 Some "Review the basic syntax rules for the Teach language.")
        
        {
            ErrorType = "UnexpectedToken"
            Message = sprintf "Unexpected token %A at position %d" token pos
            Explanation = "The computer found a symbol or word in a place where it didn't expect it."
            Suggestion = suggestion
            Context = Some context
            Example = example
        }
    
    | UnexpectedEndOfFile ->
        {
            ErrorType = "UnexpectedEndOfFile"
            Message = "Unexpected end of file"
            Explanation = "Your code ended before the computer expected it to. You might be missing some closing brackets or parentheses."
            Suggestion = Some "Check if you have matching opening and closing brackets/parentheses throughout your code."
            Context = None
            Example = Some "// Good example:\nfunction main() {\n    print(\"Hello\");\n} // Don't forget the closing brace!\n\n// Bad example:\nfunction main() {\n    print(\"Hello\");\n// Missing closing brace"
        }
    
    | InvalidExpression msg ->
        {
            ErrorType = "InvalidExpression"
            Message = sprintf "Invalid expression: %s" msg
            Explanation = "There's something wrong with how you've written an expression (like a calculation or assignment)."
            Suggestion = Some "Check the syntax of your expressions and make sure they follow the correct format."
            Context = None
            Example = Some "// Good example:\nx = 5 + 3;\n\n// Bad example:\nx = 5 + + 3; // Double plus signs"
        }

/// Create enhanced runtime error with educational context
let enhanceRuntimeError (error: RuntimeError) (sourceCode: string option) : EnhancedError =
    match error with
    | UndefinedVariable name ->
        {
            ErrorType = "UndefinedVariable"
            Message = sprintf "Undefined variable '%s'" name
            Explanation = sprintf "You're trying to use a variable named '%s' but you haven't created it yet." name
            Suggestion = Some (sprintf "Before using '%s', you need to assign it a value like: %s = someValue;" name name)
            Context = None
            Example = Some (sprintf "// Good example:\nx = 5;\nprint(x); // x is defined\n\n// Bad example:\nprint(%s); // %s is not defined yet" name name)
        }
    
    | UndefinedFunction name ->
        {
            ErrorType = "UndefinedFunction"
            Message = sprintf "Undefined function '%s'" name
            Explanation = sprintf "You're trying to call a function named '%s' but it doesn't exist." name
            Suggestion = Some (sprintf "Check if you spelled '%s' correctly, or define the function first." name)
            Context = None
            Example = Some (sprintf "// Good example:\nfunction %s() {\n    return 42;\n}\n%s(); // Now you can call it\n\n// Bad example:\n%s(); // Function doesn't exist" name name name)
        }
    
    | InvalidOperation op ->
        {
            ErrorType = "InvalidOperation"
            Message = sprintf "Invalid operation: %s" op
            Explanation = "You're trying to perform an operation that doesn't make sense with the values you're using."
            Suggestion = Some "Check that you're using the right types of values for this operation."
            Context = None
            Example = Some "// Good example:\nresult = 5 + 3; // Numbers can be added\n\n// Bad example:\nresult = \"hello\" * true; // Can't multiply text by true/false"
        }
    
    | TypeError msg ->
        {
            ErrorType = "TypeError"
            Message = sprintf "Type error: %s" msg
            Explanation = "You're trying to use different types of values together in a way that doesn't work."
            Suggestion = Some "Make sure you're using compatible types (like numbers with numbers, text with text)."
            Context = None
            Example = Some "// Good example:\nname = \"John\";\nage = 25;\n\n// Bad example:\nresult = \"John\" + 25; // Can't add text and number directly"
        }
    
    | DivisionByZero ->
        {
            ErrorType = "DivisionByZero"
            Message = "Division by zero"
            Explanation = "You're trying to divide a number by zero, which is impossible in mathematics."
            Suggestion = Some "Check your code to make sure you're not dividing by zero. Add a check like: if (denominator != 0) { ... }"
            Context = None
            Example = Some "// Good example:\nif (b != 0) {\n    result = a / b;\n} else {\n    print(\"Cannot divide by zero!\");\n}\n\n// Bad example:\nresult = a / 0; // This will cause an error"
        }

/// Format an enhanced error for display to beginners
let formatEnhancedError (error: EnhancedError) : string =
    let builder = Text.StringBuilder()
    
    // Header
    builder.AppendLine("❌ Error Found!") |> ignore
    builder.AppendLine("================") |> ignore
    builder.AppendLine() |> ignore
    
    // Error message
    builder.AppendLine(sprintf "📍 What happened: %s" error.Message) |> ignore
    builder.AppendLine() |> ignore
    
    // Explanation
    builder.AppendLine(sprintf "🔍 What this means: %s" error.Explanation) |> ignore
    builder.AppendLine() |> ignore
    
    // Suggestion
    match error.Suggestion with
    | Some suggestion ->
        builder.AppendLine(sprintf "💡 How to fix it: %s" suggestion) |> ignore
        builder.AppendLine() |> ignore
    | None -> ()
    
    // Context
    match error.Context with
    | Some context ->
        builder.AppendLine(sprintf "📍 Location: Line %d, Column %d" context.Line context.Column) |> ignore
        builder.AppendLine() |> ignore
    | None -> ()
    
    // Example
    match error.Example with
    | Some example ->
        builder.AppendLine("📚 Example:") |> ignore
        builder.AppendLine(example) |> ignore
        builder.AppendLine() |> ignore
    | None -> ()
    
    // Encouragement
    builder.AppendLine("💪 Don't worry! Everyone makes mistakes when learning to code.") |> ignore
    builder.AppendLine("   Fix this error and try again!") |> ignore
    
    builder.ToString()

/// Check for common beginner patterns that might cause issues
let analyzeCodeForCommonMistakes (code: string) : string list =
    let warnings = []
    
    // Check for common patterns
    let warnings = 
        if code.Contains("=") && not (code.Contains("==") || code.Contains("!=")) then
            "💡 Tip: Remember that = is for assignment, == is for comparison" :: warnings
        else warnings
    
    let warnings = 
        if code.Contains("print") && not (code.Contains("print(")) then
            "💡 Tip: Don't forget parentheses when calling functions like print()" :: warnings
        else warnings
    
    let warnings = 
        if code.Split('\n') |> Array.exists (fun line -> line.Trim().EndsWith("{") && not (line.Trim().EndsWith("}"))) then
            "💡 Tip: Remember to close your braces { } properly" :: warnings
        else warnings
    
    warnings

/// Get helpful hints based on the error type
let getHelpfulHints (errorType: string) : string list =
    match errorType with
    | "UnexpectedCharacter" ->
        [
            "🔤 Check for typos in your code"
            "🔍 Look for special characters that might be in the wrong place"
            "📝 Make sure you're using the correct syntax"
        ]
    | "UnterminatedString" ->
        [
            "📝 Always close your strings with matching quotes"
            "🔍 Check if you have any quotes inside your string that need to be escaped"
            "💡 Example: print(\"Hello \\\"world\\\"\");"
        ]
    | "UnexpectedToken" ->
        [
            "🔍 Check the syntax around the error location"
            "📝 Make sure you have matching brackets and parentheses"
            "💡 Look for missing or extra punctuation"
        ]
    | "UndefinedVariable" ->
        [
            "📝 Declare your variables before using them"
            "🔤 Check spelling and capitalization"
            "💡 Example: x = 5; // Declare first, then use"
        ]
    | "DivisionByZero" ->
        [
            "🔢 Always check if denominator is zero before dividing"
            "💡 Add a condition: if (b != 0) { result = a / b; }"
            "🛡️ This prevents crashes and makes your code more robust"
        ]
    | _ ->
        [
            "📚 Review the language syntax rules"
            "🔍 Check your code carefully for typos"
            "💪 Keep practicing - coding takes time to master!"
        ]