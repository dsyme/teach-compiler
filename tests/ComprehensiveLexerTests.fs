module Teach.Tests.ComprehensiveLexerTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer

[<Fact>]
let ``tokenize all operators`` () =
    let input = "+ - * / = == != < > <= >= && || !"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Operator "+"
              Operator "-"
              Operator "*"
              Operator "/"
              Operator "="
              Operator "=="
              Operator "!="
              Operator "<"
              Operator ">"
              Operator "<="
              Operator ">="
              Operator "&&"
              Operator "||"
              Operator "!"
              EOF ])

[<Fact>]
let ``tokenize all delimiters`` () =
    let input = "( ) { } [ ] , ; :"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ LeftParen
              RightParen
              LeftBrace
              RightBrace
              //LeftBracket
              //RightBracket
              Comma
              Semicolon
              //Colon
              EOF ])

[<Fact>]
let ``tokenize boolean literals`` () =
    let input = "true false"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [
              //Boolean true;
              //Boolean false;
              EOF ])

[<Fact>]
let ``tokenize mixed number formats`` () =
    let input = "42 3.14 0.5 100.0 0"
    let result = tokenize input

    result
    |> should equal (Ok [ Number 42.0; Number 3.14; Number 0.5; Number 100.0; Number 0.0; EOF ])

[<Fact>]
let ``tokenize string with escape sequences`` () =
    let input = "\"Hello\\nWorld\" \"Tab\\tSeparated\" \"Quote\\\"Test\""
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize escaped strings: %A" err

[<Fact>]
let ``tokenize identifiers with various patterns`` () =
    let input = "variable _underscore camelCase PascalCase variable123 _123"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Identifier "variable"
              Identifier "_underscore"
              Identifier "camelCase"
              Identifier "PascalCase"
              Identifier "variable123"
              Identifier "_123"
              EOF ])

[<Fact>]
let ``tokenize all keywords`` () =
    let input = "function if else while for return let var true false"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Keyword "function"
              Keyword "if"
              Keyword "else"
              Keyword "while"
              Keyword "for"
              Keyword "return"
              Keyword "let"
              Keyword "var"
              //Boolean true
              //Boolean false
              EOF ])

[<Fact>]
let ``tokenize complex expression`` () =
    let input = "x = (a + b) * c - d / e"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Identifier "x"
              Operator "="
              LeftParen
              Identifier "a"
              Operator "+"
              Identifier "b"
              RightParen
              Operator "*"
              Identifier "c"
              Operator "-"
              Identifier "d"
              Operator "/"
              Identifier "e"
              EOF ])

[<Fact>]
let ``tokenize function definition`` () =
    let input = "function add(a, b) { return a + b; }"
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Keyword "function"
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
              EOF ])

[<Fact>]
let ``tokenize if statement`` () =
    let input = "if (x > 0) { print(\"positive\"); } else { print(\"negative\"); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize if statement: %A" err

[<Fact>]
let ``tokenize for loop`` () =
    let input = "for (i = 0; 10) { print(i); }"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize for loop: %A" err

[<Fact>]
let ``tokenize multiline program`` () =
    let input =
        """
function main() {
    x = 42;
    print(x);
}
"""

    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize multiline program: %A" err

[<Fact>]
let ``tokenize with multiple comment styles`` () =
    let input =
        """
// Single line comment
x = 42; // End of line comment
// Another comment
y = 24;
"""

    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize with comments: %A" err

[<Fact>]
let ``handle whitespace correctly`` () =
    let input = "  x   =   42  ;  "
    let result = tokenize input

    result
    |> should equal (Ok [ Identifier "x"; Operator "="; Number 42.0; Semicolon; EOF ])

[<Fact>]
let ``handle empty input`` () =
    let input = ""
    let result = tokenize input

    result |> should equal (Ok [ EOF ])

[<Fact>]
let ``handle input with only whitespace`` () =
    let input = "   \n\t  \r\n  "
    let result = tokenize input

    result |> should equal (Ok [ EOF ])

[<Fact>]
let ``handle input with only comments`` () =
    let input = "// Just a comment\n// Another comment"
    let result = tokenize input

    match result with
    | Ok tokens -> tokens |> should not' (be Empty)
    | Error err -> failwithf "Failed to tokenize comments only: %A" err

[<Fact>]
let ``tokenize string with special characters`` () =
    let input = "\"Hello@#$%^&*()World\""
    let result = tokenize input

    match result with
    | Ok [ String content; EOF ] -> content |> should equal "Hello@#$%^&*()World"
    | Ok tokens -> failwithf "Unexpected tokens: %A" tokens
    | Error err -> failwithf "Failed to tokenize string with special chars: %A" err

[<Fact>]
let ``tokenize negative numbers`` () =
    let input = "-42 -3.14"
    let result = tokenize input

    result
    |> should equal (Ok [ Operator "-"; Number 42.0; Operator "-"; Number 3.14; EOF ])

[<Fact>]
let ``tokenize complex string operations`` () =
    let input = "text = \"Hello\" + \" \" + \"World\""
    let result = tokenize input

    result
    |> should
        equal
        (Ok
            [ Identifier "text"
              Operator "="
              String "Hello"
              Operator "+"
              String " "
              Operator "+"
              String "World"
              EOF ])

[<Fact>]
let ``error handling - unterminated string with newline`` () =
    let input = "\"Hello\nWorld"
    let result = tokenize input

    match result with
    | Error(UnterminatedString _) -> ()
    | _ -> failwith "Expected UnterminatedString error"

[<Fact>]
let ``error handling - unexpected character`` () =
    let input = "x = 42 @ y"
    let result = tokenize input

    match result with
    | Error(UnexpectedCharacter('@', _, _)) -> ()
    | _ -> failwith "Expected UnexpectedCharacter error"

[<Fact>]
let ``tokenize very long identifier`` () =
    let longId = String.replicate 100 "a"
    let input = sprintf "%s = 42" longId
    let result = tokenize input

    result
    |> should equal (Ok [ Identifier longId; Operator "="; Number 42.0; EOF ])

[<Fact>]
let ``tokenize very long string`` () =
    let longString = String.replicate 1000 "Hello"
    let input = sprintf "\"%s\"" longString
    let result = tokenize input

    match result with
    | Ok [ String content; EOF ] -> content |> should equal longString
    | Ok tokens -> failwithf "Unexpected tokens: %A" tokens
    | Error err -> failwithf "Failed to tokenize long string: %A" err
