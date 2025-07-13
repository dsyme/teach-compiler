module Teach.Tests.ComprehensiveLexerTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer

[<Fact>]
let ``tokenize all operators`` () =
    let input = "+ - * / = == != < > <= >= && || !"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Operator "+"; Operator "-"; Operator "*"; Operator "/"; Operator "="; Operator "=="; Operator "!="; Operator "<"; Operator ">"; Operator "<="; Operator ">="; Operator "&&"; Operator "||"; Operator "!"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize all symbols`` () =
    let input = "(){}[],;:"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ LeftParen; RightParen; LeftBrace; RightBrace; LeftBracket; RightBracket; Comma; Semicolon; Colon; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize boolean literals`` () =
    let input = "true false"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "true"; Keyword "false"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize mixed number formats`` () =
    let input = "42 3.14 0.5 100.0 0"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Number 42.0; Number 3.14; Number 0.5; Number 100.0; Number 0.0; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize string with escape sequences`` () =
    let input = "\"Hello\\nWorld\\t!\\\\\\\"quote\\\"\""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ String "Hello\nWorld\t!\\\"quote\""; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize all keywords`` () =
    let input = "function if else while for return let var true false"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "function"; Keyword "if"; Keyword "else"; Keyword "while"; Keyword "for"; Keyword "return"; Keyword "let"; Keyword "var"; Keyword "true"; Keyword "false"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize complex expression`` () =
    let input = "x = (a + b) * c - d / e"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "x"; Operator "="; LeftParen; Identifier "a"; Operator "+"; Identifier "b"; RightParen; Operator "*"; Identifier "c"; Operator "-"; Identifier "d"; Operator "/"; Identifier "e"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize function definition`` () =
    let input = "function myFunc(x, y) { return x + y; }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "function"; Identifier "myFunc"; LeftParen; Identifier "x"; Comma; Identifier "y"; RightParen; LeftBrace; Keyword "return"; Identifier "x"; Operator "+"; Identifier "y"; Semicolon; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize if statement`` () =
    let input = "if (x > 0) { print(\"positive\"); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "if"; LeftParen; Identifier "x"; Operator ">"; Number 0.0; RightParen; LeftBrace; Identifier "print"; LeftParen; String "positive"; RightParen; Semicolon; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize while loop`` () =
    let input = "while (i < 10) { i = i + 1; }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "while"; LeftParen; Identifier "i"; Operator "<"; Number 10.0; RightParen; LeftBrace; Identifier "i"; Operator "="; Identifier "i"; Operator "+"; Number 1.0; Semicolon; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize for loop`` () =
    let input = "for (i = 0; i < 10) { print(i); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "for"; LeftParen; Identifier "i"; Operator "="; Number 0.0; Semicolon; Identifier "i"; Operator "<"; Number 10.0; RightParen; LeftBrace; Identifier "print"; LeftParen; Identifier "i"; RightParen; Semicolon; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize comments`` () =
    let input = "// This is a comment\nx = 5; // Another comment"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Comment " This is a comment"; Newline; Identifier "x"; Operator "="; Number 5.0; Semicolon; Comment " Another comment"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize variable declarations`` () =
    let input = "let x = 10; var y = 20;"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "let"; Identifier "x"; Operator "="; Number 10.0; Semicolon; Keyword "var"; Identifier "y"; Operator "="; Number 20.0; Semicolon; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize function call with arguments`` () =
    let input = "myFunc(x, y, z)"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "myFunc"; LeftParen; Identifier "x"; Comma; Identifier "y"; Comma; Identifier "z"; RightParen; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize logical expressions`` () =
    let input = "a && b || c && !d"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "a"; Operator "&&"; Identifier "b"; Operator "||"; Identifier "c"; Operator "&&"; Operator "!"; Identifier "d"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize comparison expressions`` () =
    let input = "a == b != c < d > e <= f >= g"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "a"; Operator "=="; Identifier "b"; Operator "!="; Identifier "c"; Operator "<"; Identifier "d"; Operator ">"; Identifier "e"; Operator "<="; Identifier "f"; Operator ">="; Identifier "g"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize nested parentheses`` () =
    let input = "((a + b) * (c - d))"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ LeftParen; LeftParen; Identifier "a"; Operator "+"; Identifier "b"; RightParen; Operator "*"; LeftParen; Identifier "c"; Operator "-"; Identifier "d"; RightParen; RightParen; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize multiline code`` () =
    let input = "function test() {\n    x = 1;\n    return x;\n}"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "function"; Identifier "test"; LeftParen; RightParen; LeftBrace; Newline; Identifier "x"; Operator "="; Number 1.0; Semicolon; Newline; Keyword "return"; Identifier "x"; Semicolon; Newline; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize return statement`` () =
    let input = "return value;"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "return"; Identifier "value"; Semicolon; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize empty return`` () =
    let input = "return;"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "return"; Semicolon; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize complex function`` () =
    let input = "function factorial(n) { if (n <= 1) { return 1; } else { return n * factorial(n - 1); } }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "function"; Identifier "factorial"; LeftParen; Identifier "n"; RightParen; LeftBrace; Keyword "if"; LeftParen; Identifier "n"; Operator "<="; Number 1.0; RightParen; LeftBrace; Keyword "return"; Number 1.0; Semicolon; RightBrace; Keyword "else"; LeftBrace; Keyword "return"; Identifier "n"; Operator "*"; Identifier "factorial"; LeftParen; Identifier "n"; Operator "-"; Number 1.0; RightParen; Semicolon; RightBrace; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize error handling - unexpected character`` () =
    let input = "@invalid"
    let result = tokenize input

    match result with
    | Error (UnexpectedCharacter ('@', 1, 0)) -> ()
    | _ -> failwith "Expected unexpected character error"

[<Fact>]
let ``tokenize error handling - unterminated string`` () =
    let input = "\"unterminated string"
    let result = tokenize input

    match result with
    | Error (UnterminatedString (1, 0)) -> ()
    | _ -> failwith "Expected unterminated string error"

[<Fact>]
let ``tokenize with whitespace and tabs`` () =
    let input = "  x\t=\t  5  ;  "
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "x"; Operator "="; Number 5.0; Semicolon; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize identifiers with underscores`` () =
    let input = "_var var_name _123 var_123_name"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "_var"; Identifier "var_name"; Identifier "_123"; Identifier "var_123_name"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize decimal numbers`` () =
    let input = "1.5 42.0 0.123 999.999"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Number 1.5; Number 42.0; Number 0.123; Number 999.999; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize edge case - empty input`` () =
    let input = ""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize edge case - only whitespace`` () =
    let input = "   \t\n  "
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Newline; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize mixed quotes and escapes`` () =
    let input = "\"He said \\\"Hello\\\" to me\""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ String "He said \"Hello\" to me"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize complex boolean expression`` () =
    let input = "(x > 0) && (y < 10) || !z"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ LeftParen; Identifier "x"; Operator ">"; Number 0.0; RightParen; Operator "&&"; LeftParen; Identifier "y"; Operator "<"; Number 10.0; RightParen; Operator "||"; Operator "!"; Identifier "z"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize compound assignment patterns`` () =
    let input = "x = y = z = 5"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "x"; Operator "="; Identifier "y"; Operator "="; Identifier "z"; Operator "="; Number 5.0; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize different line endings`` () =
    let input = "line1\nline2\r\nline3\rline4"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "line1"; Newline; Identifier "line2"; Newline; Identifier "line3"; Newline; Identifier "line4"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize special string characters`` () =
    let input = "\"\\n\\t\\\\test\""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ String "\n\t\\test"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize consecutive operators`` () =
    let input = "a==b!=c<=d>=e<f>g"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "a"; Operator "=="; Identifier "b"; Operator "!="; Identifier "c"; Operator "<="; Identifier "d"; Operator ">="; Identifier "e"; Operator "<"; Identifier "f"; Operator ">"; Identifier "g"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize function with default parameters`` () =
    let input = "function greet(name, greeting) { print(greeting + name); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "function"; Identifier "greet"; LeftParen; Identifier "name"; Comma; Identifier "greeting"; RightParen; LeftBrace; Identifier "print"; LeftParen; Identifier "greeting"; Operator "+"; Identifier "name"; RightParen; Semicolon; RightBrace; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize nested function calls`` () =
    let input = "outer(inner(x, y), z)"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "outer"; LeftParen; Identifier "inner"; LeftParen; Identifier "x"; Comma; Identifier "y"; RightParen; Comma; Identifier "z"; RightParen; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize mathematical expression`` () =
    let input = "result = (a + b) * (c - d) / (e + f)"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Identifier "result"; Operator "="; LeftParen; Identifier "a"; Operator "+"; Identifier "b"; RightParen; Operator "*"; LeftParen; Identifier "c"; Operator "-"; Identifier "d"; RightParen; Operator "/"; LeftParen; Identifier "e"; Operator "+"; Identifier "f"; RightParen; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize control flow keywords`` () =
    let input = "if else while for function return"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "if"; Keyword "else"; Keyword "while"; Keyword "for"; Keyword "function"; Keyword "return"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize variable declaration keywords`` () =
    let input = "let var"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Keyword "let"; Keyword "var"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize all basic data types`` () =
    let input = "42 3.14 \"hello\" true false myVar"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should equal [ Number 42.0; Number 3.14; String "hello"; Keyword "true"; Keyword "false"; Identifier "myVar"; EOF ]
    | Error err -> failwithf "Lexer test failed: %A" err