module Tests.ComprehensiveLexerTests

open System
open Xunit
open FsUnit.Xunit

open TeachLanguage.Lexer
open TeachLanguage.Tokens

[<Fact>]
let ``tokenize simple identifier`` () =
    let input = "variable"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Identifier "variable"]
    | Error err -> failwithf "Failed to tokenize identifier: %A" err

[<Fact>]
let ``tokenize number`` () =
    let input = "42"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Number 42.0]
    | Error err -> failwithf "Failed to tokenize number: %A" err

[<Fact>]
let ``tokenize string literal`` () =
    let input = "\"Hello, World!\""
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [String "Hello, World!"]
    | Error err -> failwithf "Failed to tokenize string: %A" err

[<Fact>]
let ``tokenize boolean true`` () =
    let input = "true"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Boolean true]
    | Error err -> failwithf "Failed to tokenize boolean: %A" err

[<Fact>]
let ``tokenize boolean false`` () =
    let input = "false"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Boolean false]
    | Error err -> failwithf "Failed to tokenize boolean: %A" err

[<Fact>]
let ``tokenize arithmetic operators`` () =
    let input = "+ - * / %"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Plus; Minus; Star; Slash; Percent]
    | Error err -> failwithf "Failed to tokenize arithmetic operators: %A" err

[<Fact>]
let ``tokenize comparison operators`` () =
    let input = "== != < <= > >="
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Equal; NotEqual; Less; LessEqual; Greater; GreaterEqual]
    | Error err -> failwithf "Failed to tokenize comparison operators: %A" err

[<Fact>]
let ``tokenize logical operators`` () =
    let input = "&& || !"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [And; Or; Not]
    | Error err -> failwithf "Failed to tokenize logical operators: %A" err

[<Fact>]
let ``tokenize assignment operator`` () =
    let input = "="
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Assign]
    | Error err -> failwithf "Failed to tokenize assignment operator: %A" err

[<Fact>]
let ``tokenize delimiters`` () =
    let input = "( ) { } [ ] ; ,"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [LeftParen; RightParen; LeftBrace; RightBrace; LeftBracket; RightBracket; Semicolon; Comma]
    | Error err -> failwithf "Failed to tokenize delimiters: %A" err

[<Fact>]
let ``tokenize keywords`` () =
    let input = "function if else while for return let"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Function; If; Else; While; For; Return; Let]
    | Error err -> failwithf "Failed to tokenize keywords: %A" err

[<Fact>]
let ``tokenize simple assignment`` () =
    let input = "x = 5;"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Identifier "x"; Assign; Number 5.0; Semicolon]
    | Error err -> failwithf "Failed to tokenize assignment: %A" err

[<Fact>]
let ``tokenize function declaration`` () =
    let input = "function add(a, b) { return a + b; }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize function declaration: %A" err

[<Fact>]
let ``tokenize if statement`` () =
    let input = "if (x > 0) { print(x); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize if statement: %A" err

[<Fact>]
let ``tokenize for loop`` () =
    let input = "for (let i = 0; i <= 10; i = i + 1) { print(i); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize for loop: %A" err

[<Fact>]
let ``tokenize multiline program`` () =
    let input = """
function main() {
    x = 10;
    y = 20;
    sum = x + y;
    print(sum);
}

main();
"""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize multiline program: %A" err

[<Fact>]
let ``tokenize empty input`` () =
    let input = ""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal []
    | Error err -> failwithf "Failed to tokenize empty input: %A" err

[<Fact>]
let ``tokenize whitespace only`` () =
    let input = "   \t\n  "
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal []
    | Error err -> failwithf "Failed to tokenize whitespace: %A" err

[<Fact>]
let ``tokenize comment`` () =
    let input = "// This is a comment\nx = 5;"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Identifier "x"; Assign; Number 5.0; Semicolon]
    | Error err -> failwithf "Failed to tokenize comment: %A" err

[<Fact>]
let ``tokenize block comment`` () =
    let input = "/* This is a\nblock comment */\ny = 10;"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Identifier "y"; Assign; Number 10.0; Semicolon]
    | Error err -> failwithf "Failed to tokenize block comment: %A" err

[<Fact>]
let ``tokenize decimal number`` () =
    let input = "3.14"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Number 3.14]
    | Error err -> failwithf "Failed to tokenize decimal number: %A" err

[<Fact>]
let ``tokenize negative number`` () =
    let input = "-42"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [Minus; Number 42.0]
    | Error err -> failwithf "Failed to tokenize negative number: %A" err

[<Fact>]
let ``tokenize string with escape sequences`` () =
    let input = "\"Hello\\nWorld\""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize string with escape sequences: %A" err

[<Fact>]
let ``tokenize array literal`` () =
    let input = "[1, 2, 3, 4, 5]"
    let result = tokenize input

    match result with
    | Ok tokens -> 
        tokens |> should equal [LeftBracket; Number 1.0; Comma; Number 2.0; Comma; Number 3.0; Comma; Number 4.0; Comma; Number 5.0; RightBracket]
    | Error err -> failwithf "Failed to tokenize array literal: %A" err

[<Fact>]
let ``tokenize complex expression`` () =
    let input = "(a + b) * (c - d) / e"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize complex expression: %A" err

[<Fact>]
let ``tokenize function call`` () =
    let input = "print(\"Hello, World!\")"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize function call: %A" err

[<Fact>]
let ``tokenize nested structures`` () =
    let input = "{ x: [1, 2, { y: 3 }] }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize nested structures: %A" err

[<Fact>]
let ``tokenize mixed content`` () =
    let input = """
// Function to calculate factorial
function factorial(n) {
    if (n <= 1) {
        return 1;
    }
    return n * factorial(n - 1);
}

/* Calculate factorial of 5 */
result = factorial(5);
print("Factorial of 5 is: " + toString(result));
"""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize mixed content: %A" err

[<Fact>]
let ``tokenize error handling`` () =
    let input = "@#$%^&*"
    let result = tokenize input

    match result with
    | Ok tokens -> failwithf "Should have failed to tokenize invalid characters, but got: %A" tokens
    | Error err -> () // Expected to fail

[<Fact>]
let ``tokenize unterminated string`` () =
    let input = "\"This string is not terminated"
    let result = tokenize input

    match result with
    | Ok tokens -> failwithf "Should have failed to tokenize unterminated string, but got: %A" tokens
    | Error err -> () // Expected to fail

[<Fact>]
let ``tokenize unterminated comment`` () =
    let input = "/* This comment is not terminated"
    let result = tokenize input

    match result with
    | Ok tokens -> failwithf "Should have failed to tokenize unterminated comment, but got: %A" tokens
    | Error err -> () // Expected to fail

[<Fact>]
let ``tokenize invalid number`` () =
    let input = "123.45.67"
    let result = tokenize input

    match result with
    | Ok tokens -> failwithf "Should have failed to tokenize invalid number, but got: %A" tokens
    | Error err -> () // Expected to fail

[<Fact>]
let ``tokenize performance test`` () =
    let largeInput = String.replicate 1000 "x = 5; "
    let result = tokenize largeInput

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize large input: %A" err
