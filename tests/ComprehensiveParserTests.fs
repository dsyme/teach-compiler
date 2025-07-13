module Teach.Tests.ComprehensiveParserTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser

[<Fact>]
let ``parse function definition`` () =
    let tokens =
        [ Keyword "function"
          Identifier "myFunc"
          LeftParen
          Identifier "x"
          Comma
          Identifier "y"
          RightParen
          LeftBrace
          Keyword "return"
          Identifier "x"
          Operator "+"
          Identifier "y"
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef ("myFunc", [ "x"; "y" ], _) ] -> ()
    | _ -> failwith "Expected function definition"

[<Fact>]
let ``parse function call`` () =
    let tokens =
        [ Identifier "myFunc"
          LeftParen
          Identifier "x"
          Comma
          Identifier "y"
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("myFunc", [ Identifier "x"; Identifier "y" ])) ] -> ()
    | _ -> failwith "Expected function call"

[<Fact>]
let ``parse if statement`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Identifier "x"
          Operator ">"
          Number 0.0
          RightParen
          LeftBrace
          Identifier "print"
          LeftParen
          String "positive"
          RightParen
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ IfStatement (BinaryOp (Identifier "x", ">", NumberLiteral 0.0), _, None) ] -> ()
    | _ -> failwith "Expected if statement"

[<Fact>]
let ``parse if-else statement`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Identifier "x"
          Operator ">"
          Number 0.0
          RightParen
          LeftBrace
          Identifier "print"
          LeftParen
          String "positive"
          RightParen
          Semicolon
          RightBrace
          Keyword "else"
          LeftBrace
          Identifier "print"
          LeftParen
          String "not positive"
          RightParen
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ IfStatement (_, _, Some _) ] -> ()
    | _ -> failwith "Expected if-else statement"

[<Fact>]
let ``parse nested if statements`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Keyword "true"
          RightParen
          LeftBrace
          Keyword "if"
          LeftParen
          Keyword "false"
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
    | Ok [ IfStatement (BooleanLiteral true, _, None) ] -> ()
    | _ -> failwith "Expected nested if statements"

[<Fact>]
let ``parse while loop`` () =
    let tokens =
        [ Keyword "while"
          LeftParen
          Identifier "i"
          Operator "<"
          Number 10.0
          RightParen
          LeftBrace
          Identifier "i"
          Operator "="
          Identifier "i"
          Operator "+"
          Number 1.0
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ WhileStatement (BinaryOp (Identifier "i", "<", NumberLiteral 10.0), _) ] -> ()
    | _ -> failwith "Expected while loop"

[<Fact>]
let ``parse for loop`` () =
    let tokens =
        [ Keyword "for"
          LeftParen
          Identifier "i"
          Operator "="
          Number 0.0
          Semicolon
          Identifier "i"
          Operator "<"
          Number 10.0
          RightParen
          LeftBrace
          Identifier "print"
          LeftParen
          Identifier "i"
          RightParen
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ForStatement ("i", NumberLiteral 0.0, BinaryOp (Identifier "i", "<", NumberLiteral 10.0), _) ] -> ()
    | _ -> failwith "Expected for loop"

[<Fact>]
let ``parse function call with multiple arguments`` () =
    let tokens =
        [ Identifier "myFunc"
          LeftParen
          Number 1.0
          Comma
          String "hello"
          Comma
          Keyword "true"
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("myFunc", [ NumberLiteral 1.0; StringLiteral "hello"; BooleanLiteral true ])) ] -> ()
    | _ -> failwith "Expected function call with multiple arguments"

[<Fact>]
let ``parse assignment`` () =
    let tokens =
        [ Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment"

[<Fact>]
let ``parse boolean expressions`` () =
    let tokens =
        [
          Keyword "true"; Operator "&&";
          Keyword "false"; Operator "||";
          Keyword "true";
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected boolean expression"

[<Fact>]
let ``parse arithmetic expression`` () =
    let tokens =
        [ Number 1.0
          Operator "+"
          Number 2.0
          Operator "*"
          Number 3.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (NumberLiteral 1.0, "+", BinaryOp (NumberLiteral 2.0, "*", NumberLiteral 3.0))) ] -> ()
    | _ -> failwith "Expected arithmetic expression with correct precedence"

[<Fact>]
let ``parse comparison expression`` () =
    let tokens =
        [ Identifier "x"
          Operator "=="
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (Identifier "x", "==", NumberLiteral 5.0)) ] -> ()
    | _ -> failwith "Expected comparison expression"

[<Fact>]
let ``parse logical expression`` () =
    let tokens =
        [ Identifier "a"
          Operator "&&"
          Identifier "b"
          Operator "||"
          Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (Identifier "a", "&&", Identifier "b"), "||", Identifier "c")) ] -> ()
    | _ -> failwith "Expected logical expression"

[<Fact>]
let ``parse unary expression`` () =
    let tokens =
        [ Operator "!"
          Identifier "x"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (UnaryOp ("!", Identifier "x")) ] -> ()
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse return statement`` () =
    let tokens =
        [ Keyword "return"
          Identifier "x"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement (Some (Identifier "x")) ] -> ()
    | _ -> failwith "Expected return statement"

[<Fact>]
let ``parse empty return statement`` () =
    let tokens =
        [ Keyword "return"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement None ] -> ()
    | _ -> failwith "Expected empty return statement"

[<Fact>]
let ``parse let declaration`` () =
    let tokens =
        [ Keyword "let"
          Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ LetDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected let declaration"

[<Fact>]
let ``parse var declaration`` () =
    let tokens =
        [ Keyword "var"
          Identifier "y"
          Operator "="
          String "hello"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ VarDeclaration ("y", StringLiteral "hello") ] -> ()
    | _ -> failwith "Expected var declaration"

[<Fact>]
let ``parse block statement`` () =
    let tokens =
        [ LeftBrace
          Identifier "x"
          Operator "="
          Number 1.0
          Semicolon
          Identifier "y"
          Operator "="
          Number 2.0
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Block [ Assignment ("x", NumberLiteral 1.0); Assignment ("y", NumberLiteral 2.0) ] ] -> ()
    | _ -> failwith "Expected block statement"

[<Fact>]
let ``parse nested function call`` () =
    let tokens =
        [ Identifier "outer"
          LeftParen
          Identifier "inner"
          LeftParen
          Number 1.0
          RightParen
          Comma
          Number 2.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("outer", [ FunctionCall ("inner", [ NumberLiteral 1.0 ]); NumberLiteral 2.0 ])) ] -> ()
    | _ -> failwith "Expected nested function call"

[<Fact>]
let ``parse parenthesized expression`` () =
    let tokens =
        [ LeftParen
          Number 1.0
          Operator "+"
          Number 2.0
          RightParen
          Operator "*"
          Number 3.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", NumberLiteral 3.0)) ] -> ()
    | _ -> failwith "Expected parenthesized expression"

[<Fact>]
let ``parse complex expression`` () =
    let tokens =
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
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", _) ] -> ()
    | _ -> failwith "Expected complex assignment"

[<Fact>]
let ``parse error - missing semicolon`` () =
    let tokens =
        [ Keyword "if"
          LeftParen
          Keyword "true"
          Token.Identifier "x"
          Operator "="
          Number 1.0
          EOF ]

    let result = parse tokens

    match result with
    | Error _ -> ()
    | Ok _ -> failwith "Expected parse error"

[<Fact>]
let ``parse error - unexpected token`` () =
    let tokens =
        [ Keyword "function"
          LeftParen
          Identifier "test"
          RightParen
          LeftBrace
          Keyword "return"
          Identifier "x"
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Error _ -> ()
    | Ok _ -> failwith "Expected parse error"

[<Fact>]
let ``parse multiple statements`` () =
    let tokens =
        [ Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          Identifier "y"
          Operator "="
          Number 10.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0); Assignment ("y", NumberLiteral 10.0) ] -> ()
    | _ -> failwith "Expected multiple statements"

[<Fact>]
let ``parse unary negation`` () =
    let tokens =
        [ Operator "-"
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (UnaryOp ("-", NumberLiteral 5.0)) ] -> ()
    | _ -> failwith "Expected unary negation"

[<Fact>]
let ``parse boolean negation`` () =
    let tokens =
        [ Operator "!"
          Keyword "true"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse chained comparisons`` () =
    let tokens =
        [ Identifier "a"
          Operator "<"
          Identifier "b"
          Operator "<"
          Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (Identifier "a", "<", Identifier "b"), "<", Identifier "c")) ] -> ()
    | _ -> failwith "Expected chained comparisons"

[<Fact>]
let ``parse function no parameters`` () =
    let tokens =
        [ Keyword "function"
          Identifier "test"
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
    | Ok [ FunctionDef ("test", [], _) ] -> ()
    | _ -> failwith "Expected function with no parameters"

[<Fact>]
let ``parse function single parameter`` () =
    let tokens =
        [ Keyword "function"
          Identifier "test"
          LeftParen
          Identifier "x"
          RightParen
          LeftBrace
          Keyword "return"
          Identifier "x"
          Semicolon
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef ("test", [ "x" ], _) ] -> ()
    | _ -> failwith "Expected function with single parameter"

[<Fact>]
let ``parse string literal`` () =
    let tokens =
        [ String "hello world"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (StringLiteral "hello world") ] -> ()
    | _ -> failwith "Expected string literal"

[<Fact>]
let ``parse number literal`` () =
    let tokens =
        [ Number 42.5
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (NumberLiteral 42.5) ] -> ()
    | _ -> failwith "Expected number literal"

[<Fact>]
let ``parse boolean literal true`` () =
    let tokens =
        [ Keyword "true"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BooleanLiteral true) ] -> ()
    | _ -> failwith "Expected boolean literal true"

[<Fact>]
let ``parse boolean literal false`` () =
    let tokens =
        [ Keyword "false"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BooleanLiteral false) ] -> ()
    | _ -> failwith "Expected boolean literal false"

[<Fact>]
let ``parse identifier`` () =
    let tokens =
        [ Identifier "myVar"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (Identifier "myVar") ] -> ()
    | _ -> failwith "Expected identifier"

[<Fact>]
let ``parse operator precedence`` () =
    let tokens =
        [ Number 1.0
          Operator "+"
          Number 2.0
          Operator "*"
          Number 3.0
          Operator "-"
          Number 4.0
          Operator "/"
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression _ ] -> ()
    | _ -> failwith "Expected expression with operator precedence"

[<Fact>]
let ``parse empty program`` () =
    let tokens = [ EOF ]

    let result = parse tokens

    match result with
    | Ok [] -> ()
    | _ -> failwith "Expected empty program"

[<Fact>]
let ``parse comments ignored`` () =
    let tokens =
        [ Comment "This is a comment"
          Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          Comment "Another comment"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment with comments ignored"

[<Fact>]
let ``parse newlines ignored`` () =
    let tokens =
        [ Newline
          Identifier "x"
          Operator "="
          Number 5.0
          Semicolon
          Newline
          Newline
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment with newlines ignored"

[<Fact>]
let ``parse complex nested structure`` () =
    let tokens =
        [ Keyword "function"
          Identifier "factorial"
          LeftParen
          Identifier "n"
          RightParen
          LeftBrace
          Keyword "if"
          LeftParen
          Identifier "n"
          Operator "<="
          Number 1.0
          RightParen
          LeftBrace
          Keyword "return"
          Number 1.0
          Semicolon
          RightBrace
          Keyword "else"
          LeftBrace
          Keyword "return"
          Identifier "n"
          Operator "*"
          Identifier "factorial"
          LeftParen
          Identifier "n"
          Operator "-"
          Number 1.0
          RightParen
          Semicolon
          RightBrace
          RightBrace
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ FunctionDef ("factorial", [ "n" ], _) ] -> ()
    | _ -> failwith "Expected complex nested structure"

[<Fact>]
let ``parse expression precedence with parentheses`` () =
    let tokens =
        [ LeftParen
          Number 1.0
          Operator "+"
          Number 2.0
          RightParen
          Operator "*"
          LeftParen
          Number 3.0
          Operator "+"
          Number 4.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", BinaryOp (NumberLiteral 3.0, "+", NumberLiteral 4.0))) ] -> ()
    | _ -> failwith "Expected expression with parentheses precedence"

[<Fact>]
let ``parse mixed operators`` () =
    let tokens =
        [ Identifier "x"
          Operator ">"
          Number 0.0
          Operator "&&"
          Identifier "y"
          Operator "<"
          Number 10.0
          Operator "||"
          Identifier "z"
          Operator "=="
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression _ ] -> ()
    | _ -> failwith "Expected mixed operator expression"

[<Fact>]
let ``parse assignment with expression`` () =
    let tokens =
        [ Identifier "result"
          Operator "="
          Identifier "a"
          Operator "+"
          Identifier "b"
          Operator "*"
          Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("result", BinaryOp (Identifier "a", "+", BinaryOp (Identifier "b", "*", Identifier "c"))) ] -> ()
    | _ -> failwith "Expected assignment with expression"

[<Fact>]
let ``parse function call no arguments`` () =
    let tokens =
        [ Identifier "test"
          LeftParen
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("test", [])) ] -> ()
    | _ -> failwith "Expected function call with no arguments"

[<Fact>]
let ``parse function call single argument`` () =
    let tokens =
        [ Identifier "test"
          LeftParen
          Number 42.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("test", [ NumberLiteral 42.0 ])) ] -> ()
    | _ -> failwith "Expected function call with single argument"

[<Fact>]
let ``parse assignment without semicolon`` () =
    let tokens =
        [ Identifier "x"
          Operator "="
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment without semicolon"

[<Fact>]
let ``parse let declaration without semicolon`` () =
    let tokens =
        [ Keyword "let"
          Identifier "x"
          Operator "="
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ LetDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected let declaration without semicolon"

[<Fact>]
let ``parse var declaration without semicolon`` () =
    let tokens =
        [ Keyword "var"
          Identifier "x"
          Operator "="
          Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ VarDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected var declaration without semicolon"

[<Fact>]
let ``parse return statement without semicolon`` () =
    let tokens =
        [ Keyword "return"
          Number 42.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement (Some (NumberLiteral 42.0)) ] -> ()
    | _ -> failwith "Expected return statement without semicolon"

[<Fact>]
let ``parse expression without semicolon`` () =
    let tokens =
        [ Number 42.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (NumberLiteral 42.0) ] -> ()
    | _ -> failwith "Expected expression without semicolon"
