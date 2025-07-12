module Teach.Tests.ErrorHandlingTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser
open Teach.Interpreter
open Teach.ErrorHandling

[<Fact>]
let ``enhance lexer error for unexpected character`` () =
    let error = UnexpectedCharacter ('@', 1, 5)
    let sourceCode = Some "print(\"hello\")@"
    
    let enhanced = enhanceLexerError error sourceCode
    
    enhanced.ErrorType |> should equal "UnexpectedCharacter"
    enhanced.Message |> should contain "Unexpected character '@'"
    enhanced.Explanation |> should contain "computer found a character it doesn't understand"
    enhanced.Suggestion |> should not' (be None)

[<Fact>]
let ``enhance lexer error for unterminated string`` () =
    let error = UnterminatedString (1, 7)
    let sourceCode = Some "print(\"hello"
    
    let enhanced = enhanceLexerError error sourceCode
    
    enhanced.ErrorType |> should equal "UnterminatedString"
    enhanced.Message |> should contain "Unterminated string"
    enhanced.Explanation |> should contain "started a text string with a quote"
    enhanced.Suggestion |> should not' (be None)
    enhanced.Example |> should not' (be None)

[<Fact>]
let ``enhance parser error for unexpected token`` () =
    let error = UnexpectedToken (LeftParen, 5)
    let sourceCode = Some "x = 5 ("
    
    let enhanced = enhanceParseError error sourceCode
    
    enhanced.ErrorType |> should equal "UnexpectedToken"
    enhanced.Message |> should contain "Unexpected token"
    enhanced.Explanation |> should contain "symbol or word in a place where it didn't expect it"
    enhanced.Suggestion |> should not' (be None)

[<Fact>]
let ``enhance parser error for unexpected end of file`` () =
    let error = UnexpectedEndOfFile
    let sourceCode = Some "function test() {"
    
    let enhanced = enhanceParseError error sourceCode
    
    enhanced.ErrorType |> should equal "UnexpectedEndOfFile"
    enhanced.Message |> should contain "Unexpected end of file"
    enhanced.Explanation |> should contain "code ended before the computer expected"
    enhanced.Suggestion |> should not' (be None)

[<Fact>]
let ``enhance runtime error for undefined variable`` () =
    let error = UndefinedVariable "x"
    let sourceCode = Some "print(x)"
    
    let enhanced = enhanceRuntimeError error sourceCode
    
    enhanced.ErrorType |> should equal "UndefinedVariable"
    enhanced.Message |> should contain "Undefined variable 'x'"
    enhanced.Explanation |> should contain "trying to use a variable named 'x' but you haven't created it"
    enhanced.Suggestion |> should not' (be None)
    enhanced.Example |> should not' (be None)

[<Fact>]
let ``enhance runtime error for undefined function`` () =
    let error = UndefinedFunction "foo"
    let sourceCode = Some "foo()"
    
    let enhanced = enhanceRuntimeError error sourceCode
    
    enhanced.ErrorType |> should equal "UndefinedFunction"
    enhanced.Message |> should contain "Undefined function 'foo'"
    enhanced.Explanation |> should contain "trying to call a function named 'foo' but it doesn't exist"
    enhanced.Suggestion |> should not' (be None)

[<Fact>]
let ``enhance runtime error for division by zero`` () =
    let error = DivisionByZero
    let sourceCode = Some "result = 5 / 0"
    
    let enhanced = enhanceRuntimeError error sourceCode
    
    enhanced.ErrorType |> should equal "DivisionByZero"
    enhanced.Message |> should contain "Division by zero"
    enhanced.Explanation |> should contain "trying to divide a number by zero"
    enhanced.Suggestion |> should not' (be None)
    enhanced.Example |> should not' (be None)

[<Fact>]
let ``format enhanced error includes all sections`` () =
    let error = {
        ErrorType = "TestError"
        Message = "Test message"
        Explanation = "Test explanation"
        Suggestion = Some "Test suggestion"
        Context = Some { Line = 1; Column = 5; SourceCode = Some "test"; SurroundingCode = None }
        Example = Some "Test example"
    }
    
    let formatted = formatEnhancedError error
    
    formatted |> should contain "❌ Error Found!"
    formatted |> should contain "Test message"
    formatted |> should contain "Test explanation"
    formatted |> should contain "Test suggestion"
    formatted |> should contain "Line 1, Column 5"
    formatted |> should contain "Test example"
    formatted |> should contain "Don't worry"

[<Fact>]
let ``analyze code for common mistakes detects assignment vs comparison`` () =
    let code = "if (x = 5) print(\"test\")"
    
    let warnings = analyzeCodeForCommonMistakes code
    
    warnings |> should not' (be Empty)
    warnings |> should contain "💡 Tip: Remember that = is for assignment, == is for comparison"

[<Fact>]
let ``analyze code for common mistakes detects missing parentheses`` () =
    let code = "print \"hello\""
    
    let warnings = analyzeCodeForCommonMistakes code
    
    warnings |> should not' (be Empty)
    warnings |> should contain "💡 Tip: Don't forget parentheses when calling functions like print()"

[<Fact>]
let ``analyze code for common mistakes detects unclosed braces`` () =
    let code = "function test() {\n    print(\"hello\");\n"
    
    let warnings = analyzeCodeForCommonMistakes code
    
    warnings |> should not' (be Empty)
    warnings |> should contain "💡 Tip: Remember to close your braces { } properly"

[<Fact>]
let ``get helpful hints for different error types`` () =
    let unexpectedCharHints = getHelpfulHints "UnexpectedCharacter"
    let unterminatedStringHints = getHelpfulHints "UnterminatedString"
    let undefinedVariableHints = getHelpfulHints "UndefinedVariable"
    let divisionByZeroHints = getHelpfulHints "DivisionByZero"
    
    unexpectedCharHints |> should not' (be Empty)
    unterminatedStringHints |> should not' (be Empty)
    undefinedVariableHints |> should not' (be Empty)
    divisionByZeroHints |> should not' (be Empty)
    
    unexpectedCharHints |> should contain "🔤 Check for typos in your code"
    unterminatedStringHints |> should contain "📝 Always close your strings with matching quotes"
    undefinedVariableHints |> should contain "📝 Declare your variables before using them"
    divisionByZeroHints |> should contain "🔢 Always check if denominator is zero before dividing"

[<Fact>]
let ``get explanation for common mistakes`` () =
    let explanation1 = getExplanation "forgot_semicolon"
    let explanation2 = getExplanation "undefined_variable"
    let explanation3 = getExplanation "nonexistent_mistake"
    
    explanation1 |> should contain "semicolon"
    explanation2 |> should contain "declared and assigned"
    explanation3 |> should equal "This is a programming error that needs to be fixed."

[<Fact>]
let ``error context preserves line and column information`` () =
    let context = {
        Line = 42
        Column = 15
        SourceCode = Some "test code"
        SurroundingCode = None
    }
    
    context.Line |> should equal 42
    context.Column |> should equal 15
    context.SourceCode |> should equal (Some "test code")
    
[<Fact>]
let ``enhanced error preserves all information`` () =
    let error = {
        ErrorType = "TestError"
        Message = "Test message"
        Explanation = "Test explanation"
        Suggestion = Some "Test suggestion"
        Context = Some { Line = 1; Column = 5; SourceCode = Some "test"; SurroundingCode = None }
        Example = Some "Test example"
    }
    
    error.ErrorType |> should equal "TestError"
    error.Message |> should equal "Test message"
    error.Explanation |> should equal "Test explanation"
    error.Suggestion |> should equal (Some "Test suggestion")
    error.Context |> should not' (be None)
    error.Example |> should equal (Some "Test example")