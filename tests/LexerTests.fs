module Teach.Tests.LexerTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer

[<Fact>]
let ``tokenize simple expression`` () =
    let input = "x = 5"
    let result = tokenize input
    
    result |> should equal (Ok [Identifier "x"; Operator "="; Number 5.0; EOF])

[<Fact>]
let ``tokenize function call`` () =
    let input = "print(\"Hello\")"
    let result = tokenize input
    
    result |> should equal (Ok [Identifier "print"; LeftParen; String "Hello"; RightParen; EOF])

[<Fact>]
let ``tokenize with comments`` () =
    let input = "x = 5 // this is a comment"
    let result = tokenize input
    
    result |> should equal (Ok [Identifier "x"; Operator "="; Number 5.0; Comment " this is a comment"; EOF])

[<Fact>]
let ``tokenize keywords`` () =
    let input = "function if else while"
    let result = tokenize input
    
    result |> should equal (Ok [Keyword "function"; Keyword "if"; Keyword "else"; Keyword "while"; EOF])

[<Fact>]
let ``tokenize numbers`` () =
    let input = "123 45.67"
    let result = tokenize input
    
    result |> should equal (Ok [Number 123.0; Number 45.67; EOF])

[<Fact>]
let ``tokenize strings`` () =
    let input = "\"Hello World\""
    let result = tokenize input
    
    result |> should equal (Ok [String "Hello World"; EOF])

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
    
    result |> should equal (Ok [String "Hello\nWorld\t!\\\"quote\""; EOF])

[<Fact>]
let ``tokenize string with carriage return escape`` () =
    let input = "\"Line1\\rLine2\""
    let result = tokenize input
    
    result |> should equal (Ok [String "Line1\rLine2"; EOF])

[<Fact>]
let ``tokenize string with all escape sequences`` () =
    let input = "\"\\n\\t\\r\\\\\\\"\""
    let result = tokenize input
    
    result |> should equal (Ok [String "\n\t\r\\\""; EOF])

[<Fact>]
let ``tokenize string with invalid escape sequence`` () =
    let input = "\"\\x\""
    let result = tokenize input
    
    result |> should equal (Ok [String "\\x"; EOF])