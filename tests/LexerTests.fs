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
let ``tokenize empty string`` () =
    let input = ""
    let result = tokenize input
    
    result |> should equal (Ok [EOF])

[<Fact>]
let ``tokenize whitespace only`` () =
    let input = "   \t\n  "
    let result = tokenize input
    
    result |> should equal (Ok [EOF])

[<Fact>]
let ``tokenize operators`` () =
    let input = "+ - * / % == != < > <= >= && || !"
    let result = tokenize input
    
    result |> should equal (Ok [
        Operator "+"
        Operator "-"
        Operator "*"
        Operator "/"
        Operator "%"
        Operator "=="
        Operator "!="
        Operator "<"
        Operator ">"
        Operator "<="
        Operator ">="
        Operator "&&"
        Operator "||"
        Operator "!"
        EOF
    ])

[<Fact>]
let ``tokenize parentheses and braces`` () =
    let input = "( ) { } [ ]"
    let result = tokenize input
    
    result |> should equal (Ok [
        LeftParen
        RightParen
        LeftBrace
        RightBrace
        LeftBracket
        RightBracket
        EOF
    ])

[<Fact>]
let ``tokenize semicolon and comma`` () =
    let input = "; ,"
    let result = tokenize input
    
    result |> should equal (Ok [
        Semicolon
        Comma
        EOF
    ])

[<Fact>]
let ``tokenize negative numbers`` () =
    let input = "-42 -3.14"
    let result = tokenize input
    
    result |> should equal (Ok [
        Operator "-"
        Number 42.0
        Operator "-"
        Number 3.14
        EOF
    ])

[<Fact>]
let ``tokenize floating point numbers`` () =
    let input = "0.5 123.456 .789"
    let result = tokenize input
    
    result |> should equal (Ok [
        Number 0.5
        Number 123.456
        Number 0.789
        EOF
    ])

[<Fact>]
let ``tokenize boolean literals`` () =
    let input = "true false"
    let result = tokenize input
    
    result |> should equal (Ok [
        Keyword "true"
        Keyword "false"
        EOF
    ])

[<Fact>]
let ``tokenize all keywords`` () =
    let input = "function if else while for return true false"
    let result = tokenize input
    
    result |> should equal (Ok [
        Keyword "function"
        Keyword "if"
        Keyword "else"
        Keyword "while"
        Keyword "for"
        Keyword "return"
        Keyword "true"
        Keyword "false"
        EOF
    ])

[<Fact>]
let ``tokenize escaped strings`` () =
    let input = "\"Hello\\nWorld\" \"Tab\\tSeparated\" \"Quote\\\"Inside\""
    let result = tokenize input
    
    result |> should equal (Ok [
        String "Hello\nWorld"
        String "Tab\tSeparated"
        String "Quote\"Inside"
        EOF
    ])

[<Fact>]
let ``tokenize complex expression`` () =
    let input = "function add(a, b) { return a + b; }"
    let result = tokenize input
    
    result |> should equal (Ok [
        Keyword "function"
        Identifier "add"
        LeftParen
        Identifier "a"
        Comma
        Identifier "b"
        RightParen
        LeftBrace
        Keyword "return"
        Identifier "a"
        Operator "+"
        Identifier "b"
        Semicolon
        RightBrace
        EOF
    ])

[<Fact>]
let ``tokenize multiline input`` () =
    let input = """x = 5
y = 10
result = x + y"""
    let result = tokenize input
    
    result |> should equal (Ok [
        Identifier "x"
        Operator "="
        Number 5.0
        Identifier "y"
        Operator "="
        Number 10.0
        Identifier "result"
        Operator "="
        Identifier "x"
        Operator "+"
        Identifier "y"
        EOF
    ])

[<Fact>]
let ``handle invalid number format`` () =
    let input = "123.456.789"
    let result = tokenize input
    
    match result with
    | Error (InvalidNumber _) -> ()
    | _ -> failwith "Expected InvalidNumber error"

[<Fact>]
let ``handle invalid character`` () =
    let input = "x = 5 @"
    let result = tokenize input
    
    match result with
    | Error (InvalidCharacter _) -> ()
    | _ -> failwith "Expected InvalidCharacter error"

[<Fact>]
let ``tokenize empty comment`` () =
    let input = "x = 5 //"
    let result = tokenize input
    
    result |> should equal (Ok [
        Identifier "x"
        Operator "="
        Number 5.0
        Comment ""
        EOF
    ])

[<Fact>]
let ``tokenize nested expressions`` () =
    let input = "((x + y) * (a - b))"
    let result = tokenize input
    
    result |> should equal (Ok [
        LeftParen
        LeftParen
        Identifier "x"
        Operator "+"
        Identifier "y"
        RightParen
        Operator "*"
        LeftParen
        Identifier "a"
        Operator "-"
        Identifier "b"
        RightParen
        RightParen
        EOF
    ])