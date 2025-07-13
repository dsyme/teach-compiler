module Teach.Tests.ParserTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser

[<Fact>]
let ``parse simple variable reassignment`` () =
    let tokens = [ Token.Identifier "x"; Operator "="; Number 5.0; EOF ]
    let result = parse tokens

    match result with
    | Ok [ Assignment("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment statement"

[<Fact>]
let ``parse function call`` () =
    let tokens =
        [ Token.Identifier "print"; LeftParen; String "Hello"; RightParen; EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression(FunctionCall("print", [ StringLiteral "Hello" ])) ] -> ()
    | _ -> failwith "Expected function call expression"

[<Fact>]
let ``parse binary expression`` () =
    let tokens = [ Number 5.0; Operator "+"; Number 3.0; EOF ]
    let result = parse tokens

    match result with
    | Ok [ Expression(BinaryOp(NumberLiteral 5.0, "+", NumberLiteral 3.0)) ] -> ()
    | _ -> failwith "Expected binary operation"

[<Fact>]
let ``parse if statement`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Keyword "true"
          RightParen
          Token.Identifier "x"
          Operator "="
          Number 1.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ IfStatement(BooleanLiteral true, [ Assignment("x", NumberLiteral 1.0) ], None) ] -> ()
    | _ -> failwith "Expected if statement"

[<Fact>]
let ``parse function definition`` () =
    let tokens =
        [ Keyword "function"
          Token.Identifier "test"
          LeftParen
          RightParen
          LeftBrace
          Keyword "return"
          Number 42.0
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef("test", [], [ ReturnStatement(Some(NumberLiteral 42.0)) ]) ] -> ()
    | _ -> failwith "Expected function definition"

[<Fact>]
let ``parse for loop`` () =
    let tokens =
        [ Keyword "for"
          LeftParen
          Token.Identifier "i"
          Operator "="
          Number 1.0
          Semicolon
          Number 5.0
          RightParen
          Token.Identifier "x"
          Operator "="
          Token.Identifier "i"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ForStatement("i", NumberLiteral 1.0, NumberLiteral 5.0, [ Assignment("x", Identifier "i") ]) ] -> ()
    | _ -> failwith "Expected for loop statement"

[<Fact>]
let ``parse let declaration`` () =
    let tokens = [ Keyword "let"; Token.Identifier "x"; Operator "="; Number 42.0; EOF ]
    let result = parse tokens

    match result with
    | Ok [ LetDeclaration("x", NumberLiteral 42.0) ] -> ()
    | _ -> failwith "Expected let declaration"

[<Fact>]
let ``parse var declaration`` () =
    let tokens =
        [ Keyword "var"; Token.Identifier "y"; Operator "="; String "hello"; EOF ]

    let result = parse tokens

    match result with
    | Ok [ VarDeclaration("y", StringLiteral "hello") ] -> ()
    | _ -> failwith "Expected var declaration"

[<Fact>]
let ``parse let declaration with semicolon`` () =
    let tokens =
        [ Keyword "let"
          Token.Identifier "x"
          Operator "="
          Number 42.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ LetDeclaration("x", NumberLiteral 42.0) ] -> ()
    | _ -> failwith "Expected let declaration with semicolon"

[<Fact>]
let ``parse var declaration with semicolon`` () =
    let tokens =
        [ Keyword "var"
          Token.Identifier "y"
          Operator "="
          String "hello"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ VarDeclaration("y", StringLiteral "hello") ] -> ()
    | _ -> failwith "Expected var declaration with semicolon"
