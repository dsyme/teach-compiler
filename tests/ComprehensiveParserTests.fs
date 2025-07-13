module Teach.Tests.ComprehensiveParserTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser

[<Fact>]
let ``parse complex expression with precedence`` () =
    let tokens =
        [ Number 5.0
          Operator "+"
          Number 3.0
          Operator "*"
          Number 2.0
          Operator "-"
          Number 1.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected single expression statement"

[<Fact>]
let ``parse nested parentheses`` () =
    let tokens =
        [ LeftParen
          LeftParen
          Number 5.0
          Operator "+"
          Number 3.0
          RightParen
          Operator "*"
          Number 2.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected single expression statement"

[<Fact>]
let ``parse function with multiple parameters`` () =
    let tokens =
        [ Keyword "function"
          Token.Identifier "test"
          LeftParen
          Token.Identifier "a"
          Comma
          Token.Identifier "b"
          Comma
          Token.Identifier "c"
          RightParen
          LeftBrace
          Keyword "return"
          Token.Identifier "a"
          Operator "+"
          Token.Identifier "b"
          Operator "+"
          Token.Identifier "c"
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef("test", [ "a"; "b"; "c" ], _) ] -> ()
    | _ -> failwith "Expected function definition with 3 parameters"

[<Fact>]
let ``parse function with no parameters`` () =
    let tokens =
        [ Keyword "function"
          Token.Identifier "test"
          LeftParen
          RightParen
          LeftBrace
          Keyword "return"
          Number 42.0
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef("test", [], _) ] -> ()
    | _ -> failwith "Expected function definition with no parameters"

[<Fact>]
let ``parse nested if statements`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          //Boolean true
          RightParen
          LeftBrace
          Keyword "if"
          LeftParen
          //Boolean false
          RightParen
          LeftBrace
          Token.Identifier "x"
          Operator "="
          Number 1.0
          Semicolon
          RightBrace
          Keyword "else"
          LeftBrace
          Token.Identifier "x"
          Operator "="
          Number 2.0
          Semicolon
          RightBrace
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ IfStatement(BooleanLiteral true, [ IfStatement _ ], None) ] -> ()
    | _ -> failwith "Expected nested if statement"

[<Fact>]
let ``parse if-else statement`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Token.Identifier "x"
          Operator ">"
          Number 0.0
          RightParen
          Token.Identifier "y"
          Operator "="
          Number 1.0
          Semicolon
          Keyword "else"
          Token.Identifier "y"
          Operator "="
          Number 2.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ IfStatement(BinaryOp(Identifier "x", ">", NumberLiteral 0.0),
                       [ Assignment("y", NumberLiteral 1.0) ],
                       Some [ Assignment("y", NumberLiteral 2.0) ]) ] -> ()
    | _ -> failwith "Expected if-else statement"

[<Fact>]
let ``parse while loop`` () =
    let tokens =
        [ Keyword "while"
          LeftParen
          Token.Identifier "x"
          Operator "<"
          Number 10.0
          RightParen
          LeftBrace
          Token.Identifier "x"
          Operator "="
          Token.Identifier "x"
          Operator "+"
          Number 1.0
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ WhileStatement(BinaryOp(Identifier "x", "<", NumberLiteral 10.0), _) ] -> ()
    | _ -> failwith "Expected while loop statement"

[<Fact>]
let ``parse for loop with complex body`` () =
    let tokens =
        [ Keyword "for"
          LeftParen
          Token.Identifier "i"
          Operator "="
          Number 0.0
          Semicolon
          Number 10.0
          RightParen
          LeftBrace
          Token.Identifier "sum"
          Operator "="
          Token.Identifier "sum"
          Operator "+"
          Token.Identifier "i"
          Semicolon
          Keyword "if"
          LeftParen
          Token.Identifier "i"
          Operator "=="
          Number 5.0
          RightParen
          Token.Identifier "print"
          LeftParen
          String "halfway"
          RightParen
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ForStatement("i", NumberLiteral 0.0, NumberLiteral 10.0, _) ] -> ()
    | _ -> failwith "Expected for loop statement"

[<Fact>]
let ``parse function call with multiple arguments`` () =
    let tokens =
        [ Token.Identifier "test"
          LeftParen
          Number 1.0
          Comma
          Number 2.0
          Comma
          String "hello"
          Comma
          //Boolean true
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression(FunctionCall("test",
                                   [ NumberLiteral 1.0; NumberLiteral 2.0; StringLiteral "hello"; BooleanLiteral true ])) ] ->
        ()
    | _ -> failwith "Expected function call with 4 arguments"

[<Fact>]
let ``parse function call with no arguments`` () =
    let tokens = [ Token.Identifier "test"; LeftParen; RightParen; EOF ]
    let result = parse tokens

    match result with
    | Ok [ Expression(FunctionCall("test", [])) ] -> ()
    | _ -> failwith "Expected function call with no arguments"

[<Fact>]
let ``parse boolean expressions`` () =
    let tokens =
        [
          //Boolean true; Operator "&&";
          // Boolean false; Operator "||";
          //Boolean true;
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected boolean expression"

[<Fact>]
let ``parse comparison expressions`` () =
    let tokens =
        [ Number 5.0
          Operator "=="
          Number 5.0
          Operator "&&"
          Number 3.0
          Operator "!="
          Number 4.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected comparison expression"

[<Fact>]
let ``parse string concatenation`` () =
    let tokens =
        [ String "Hello"; Operator "+"; String " "; Operator "+"; String "World"; EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression(BinaryOp(BinaryOp(StringLiteral "Hello", "+", StringLiteral " "), "+", StringLiteral "World")) ] ->
        ()
    | _ -> failwith "Expected string concatenation"

[<Fact>]
let ``parse assignment to expression result`` () =
    let tokens =
        [ Token.Identifier "x"
          Operator "="
          Number 5.0
          Operator "+"
          Number 3.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment("x", BinaryOp(NumberLiteral 5.0, "+", NumberLiteral 3.0)) ] -> ()
    | _ -> failwith "Expected assignment to expression"

[<Fact>]
let ``parse return statement with expression`` () =
    let tokens =
        [ Keyword "return"; Number 5.0; Operator "*"; Number 3.0; Semicolon; EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement(Some(BinaryOp(NumberLiteral 5.0, "*", NumberLiteral 3.0))) ] -> ()
    | _ -> failwith "Expected return statement with expression"

[<Fact>]
let ``parse return statement without expression`` () =
    let tokens = [ Keyword "return"; Semicolon; EOF ]
    let result = parse tokens

    match result with
    | Ok [ ReturnStatement None ] -> ()
    | _ -> failwith "Expected return statement without expression"

[<Fact>]
let ``parse multiple statements`` () =
    let tokens =
        [ Token.Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          Token.Identifier "y"
          Operator "="
          Number 3.0
          Semicolon
          Token.Identifier "z"
          Operator "="
          Token.Identifier "x"
          Operator "+"
          Token.Identifier "y"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment("x", NumberLiteral 5.0)
           Assignment("y", NumberLiteral 3.0)
           Assignment("z", BinaryOp(Identifier "x", "+", Identifier "y")) ] -> ()
    | _ -> failwith "Expected three assignment statements"

[<Fact>]
let ``parse complex program structure`` () =
    let tokens =
        [ Keyword "function"
          Token.Identifier "main"
          LeftParen
          RightParen
          LeftBrace
          Token.Identifier "x"
          Operator "="
          Number 10.0
          Semicolon
          Keyword "if"
          LeftParen
          Token.Identifier "x"
          Operator ">"
          Number 5.0
          RightParen
          LeftBrace
          Token.Identifier "print"
          LeftParen
          String "big"
          RightParen
          Semicolon
          RightBrace
          Keyword "return"
          Token.Identifier "x"
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef("main", [], _) ] -> ()
    | _ -> failwith "Expected function definition with complex body"

[<Fact>]
let ``error handling - unexpected token`` () =
    let tokens = [ Token.Identifier "x"; Operator "="; Number 5.0; Operator "+"; EOF ]
    let result = parse tokens

    match result with
    | Error(UnexpectedEndOfFile) -> ()
    | _ -> failwith "Expected UnexpectedEndOfFile error"

[<Fact>]
let ``error handling - missing closing brace`` () =
    let tokens =
        [ Keyword "function"
          Token.Identifier "test"
          LeftParen
          RightParen
          LeftBrace
          Keyword "return"
          Number 42.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Error(UnexpectedEndOfFile) -> ()
    | _ -> failwith "Expected UnexpectedEndOfFile error"

[<Fact>]
let ``error handling - missing closing parenthesis`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          //Boolean true
          Token.Identifier "x"
          Operator "="
          Number 1.0
          EOF ]

    let result = parse tokens

    match result with
    | Error _ -> ()
    | _ -> failwith "Expected parse error"

[<Fact>]
let ``parse empty program`` () =
    let tokens = [ EOF ]
    let result = parse tokens

    match result with
    | Ok [] -> ()
    | _ -> failwith "Expected empty program"

[<Fact>]
let ``parse program with only comments`` () =
    let tokens = [ Comment " This is a comment"; EOF ]
    let result = parse tokens

    match result with
    | Ok [] -> ()
    | _ -> failwith "Expected empty program (comments should be ignored)"

[<Fact>]
let ``parse deeply nested expressions`` () =
    let tokens =
        [ LeftParen
          LeftParen
          LeftParen
          Number 1.0
          Operator "+"
          Number 2.0
          RightParen
          Operator "*"
          Number 3.0
          RightParen
          Operator "+"
          Number 4.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected deeply nested expression"

[<Fact>]
let ``parse unary operators`` () =
    let tokens =
        [ Operator "!"
          //Boolean true;
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse negative number expression`` () =
    let tokens = [ Operator "-"; Number 5.0; EOF ]
    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected negative number expression"
