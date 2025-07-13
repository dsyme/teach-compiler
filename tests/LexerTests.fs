module Teach.Tests.LexerTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer

[<Fact>]
let ``tokenize simple expression`` () =
    let input = "x = 5"
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [Identifier "x"; Operator "="; Number 5.0; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize function call`` () =
    let input = "print(\"Hello\")"
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [Identifier "print"; LeftParen; String "Hello"; RightParen; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize with comments`` () =
    let input = "x = 5 // this is a comment"
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [Identifier "x"; Operator "="; Number 5.0; Comment " this is a comment"; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize keywords`` () =
    let input = "function if else while"
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [Keyword "function"; Keyword "if"; Keyword "else"; Keyword "while"; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize numbers`` () =
    let input = "123 45.67"
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [Number 123.0; Number 45.67; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize strings`` () =
    let input = "\"Hello World\""
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [String "Hello World"; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``handle unterminated string`` () =
    let input = "\"Hello World"
    let result = tokenize input
    
    match result with
    | Error (UnterminatedString _) -> ()
    | _ -> failwith "Expected UnterminatedString error"

[<Fact>]
let ``tokenize string with escape sequences`` () =
    let input = "\"Hello\\nWorld\\t!\\\\\\\"quote\\\"\""
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [String "Hello\nWorld\t!\\\"quote\""; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize string with carriage return escape`` () =
    let input = "\"Line1\\rLine2\""
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [String "Line1\rLine2"; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize string with all escape sequences`` () =
    let input = "\"\\n\\t\\r\\\\\\\"\""
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [String "\n\t\r\\\""; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err

[<Fact>]
let ``tokenize string with invalid escape sequence`` () =
    let input = "\"\\x\""
    let result = tokenize input
    
    match result with
    | Ok tokens -> tokens |> should equal [String "\\x"; EOF]
    | Error err -> failwithf "Lexer test failed: %A" err