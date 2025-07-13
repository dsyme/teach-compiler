module Teach.Tests.ComprehensiveParserTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser

[<Fact>]
let ``parse function definition`` () =
    let tokens =
        [ Token.Keyword "function"
          Token.Identifier "myFunc"
          LeftParen
          Token.Identifier "x"
          Comma
          Token.Identifier "y"
          RightParen
          LeftBrace
          Token.Keyword "return"
          Token.Identifier "x"
          Token.Operator "+"
          Token.Identifier "y"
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
        [ Token.Identifier "myFunc"
          LeftParen
          Token.Identifier "x"
          Comma
          Token.Identifier "y"
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("myFunc", [ Identifier "x"; Identifier "y" ])) ] -> ()
    | _ -> failwith "Expected function call"

[<Fact>]
let ``parse if statement`` () =
    let tokens =
        [ Token.Keyword "if"
          LeftParen
          Token.Identifier "x"
          Token.Operator ">"
          Token.Number 0.0
          RightParen
          LeftBrace
          Token.Identifier "print"
          LeftParen
          Token.String "positive"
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
        [ Token.Keyword "if"
          LeftParen
          Token.Identifier "x"
          Token.Operator ">"
          Token.Number 0.0
          RightParen
          LeftBrace
          Token.Identifier "print"
          LeftParen
          Token.String "positive"
          RightParen
          Semicolon
          RightBrace
          Token.Keyword "else"
          LeftBrace
          Token.Identifier "print"
          LeftParen
          Token.String "not positive"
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
        [ Token.Keyword "if"
          LeftParen
          Token.Keyword "true"
          RightParen
          LeftBrace
          Token.Keyword "if"
          LeftParen
          Token.Keyword "false"
          RightParen
          LeftBrace
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 1.0
          Semicolon
          RightBrace
          Token.Keyword "else"
          LeftBrace
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 2.0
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
        [ Token.Keyword "while"
          LeftParen
          Token.Identifier "i"
          Token.Operator "<"
          Token.Number 10.0
          RightParen
          LeftBrace
          Token.Identifier "i"
          Token.Operator "="
          Token.Identifier "i"
          Token.Operator "+"
          Token.Number 1.0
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
        [ Token.Keyword "for"
          LeftParen
          Token.Identifier "i"
          Token.Operator "="
          Token.Number 0.0
          Semicolon
          Token.Identifier "i"
          Token.Operator "<"
          Token.Number 10.0
          RightParen
          LeftBrace
          Token.Identifier "print"
          LeftParen
          Token.Identifier "i"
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
        [ Token.Identifier "myFunc"
          LeftParen
          Token.Number 1.0
          Comma
          Token.String "hello"
          Comma
          Token.Keyword "true"
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("myFunc", [ NumberLiteral 1.0; StringLiteral "hello"; BooleanLiteral true ])) ] -> ()
    | _ -> failwith "Expected function call with multiple arguments"

[<Fact>]
let ``parse assignment`` () =
    let tokens =
        [ Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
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
          Token.Keyword "true"; Operator "&&";
          Token.Keyword "false"; Operator "||";
          Token.Keyword "true";
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected boolean expression"

[<Fact>]
let ``parse arithmetic expression`` () =
    let tokens =
        [ Token.Number 1.0
          Token.Operator "+"
          Token.Number 2.0
          Token.Operator "*"
          Token.Number 3.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (NumberLiteral 1.0, "+", BinaryOp (NumberLiteral 2.0, "*", NumberLiteral 3.0))) ] -> ()
    | _ -> failwith "Expected arithmetic expression with correct precedence"

[<Fact>]
let ``parse comparison expression`` () =
    let tokens =
        [ Token.Identifier "x"
          Token.Operator "=="
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (Identifier "x", "==", NumberLiteral 5.0)) ] -> ()
    | _ -> failwith "Expected comparison expression"

[<Fact>]
let ``parse logical expression`` () =
    let tokens =
        [ Token.Identifier "a"
          Token.Operator "&&"
          Token.Identifier "b"
          Token.Operator "||"
          Token.Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (Identifier "a", "&&", Identifier "b"), "||", Identifier "c")) ] -> ()
    | _ -> failwith "Expected logical expression"

[<Fact>]
let ``parse unary expression`` () =
    let tokens =
        [ Token.Operator "!"
          Token.Identifier "x"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (UnaryOp ("!", Identifier "x")) ] -> ()
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse return statement`` () =
    let tokens =
        [ Token.Keyword "return"
          Token.Identifier "x"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement (Some (Identifier "x")) ] -> ()
    | _ -> failwith "Expected return statement"

[<Fact>]
let ``parse empty return statement`` () =
    let tokens =
        [ Token.Keyword "return"
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement None ] -> ()
    | _ -> failwith "Expected empty return statement"

[<Fact>]
let ``parse let declaration`` () =
    let tokens =
        [ Token.Keyword "let"
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ LetDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected let declaration"

[<Fact>]
let ``parse var declaration`` () =
    let tokens =
        [ Token.Keyword "var"
          Token.Identifier "y"
          Token.Operator "="
          Token.String "hello"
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
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 1.0
          Semicolon
          Token.Identifier "y"
          Token.Operator "="
          Token.Number 2.0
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
        [ Token.Identifier "outer"
          LeftParen
          Token.Identifier "inner"
          LeftParen
          Token.Number 1.0
          RightParen
          Comma
          Token.Number 2.0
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
          Token.Number 1.0
          Token.Operator "+"
          Token.Number 2.0
          RightParen
          Token.Operator "*"
          Token.Number 3.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", NumberLiteral 3.0)) ] -> ()
    | _ -> failwith "Expected parenthesized expression"

[<Fact>]
let ``parse complex expression`` () =
    let tokens =
        [ Token.Identifier "x"
          Token.Operator "="
          LeftParen
          Token.Identifier "a"
          Token.Operator "+"
          Token.Identifier "b"
          RightParen
          Token.Operator "*"
          Token.Identifier "c"
          Token.Operator "-"
          Token.Identifier "d"
          Token.Operator "/"
          Token.Identifier "e"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", _) ] -> ()
    | _ -> failwith "Expected complex assignment"

[<Fact>]
let ``parse error - missing semicolon`` () =
    let tokens =
        [ Token.Keyword "if"
          LeftParen
          Token.Keyword "true"
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 1.0
          EOF ]

    let result = parse tokens

    match result with
    | Error _ -> ()
    | Ok _ -> failwith "Expected parse error"

[<Fact>]
let ``parse error - unexpected token`` () =
    let tokens =
        [ Token.Keyword "function"
          LeftParen
          Token.Identifier "test"
          RightParen
          LeftBrace
          Token.Keyword "return"
          Token.Identifier "x"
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
        [ Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          Semicolon
          Token.Identifier "y"
          Token.Operator "="
          Token.Number 10.0
          Semicolon
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0); Assignment ("y", NumberLiteral 10.0) ] -> ()
    | _ -> failwith "Expected multiple statements"

[<Fact>]
let ``parse unary negation`` () =
    let tokens =
        [ Token.Operator "-"
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (UnaryOp ("-", NumberLiteral 5.0)) ] -> ()
    | _ -> failwith "Expected unary negation"

[<Fact>]
let ``parse boolean negation`` () =
    let tokens =
        [ Token.Operator "!"
          Token.Keyword "true"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression expr ] -> expr |> should not' (be Null)
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse chained comparisons`` () =
    let tokens =
        [ Token.Identifier "a"
          Token.Operator "<"
          Token.Identifier "b"
          Token.Operator "<"
          Token.Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (Identifier "a", "<", Identifier "b"), "<", Identifier "c")) ] -> ()
    | _ -> failwith "Expected chained comparisons"

[<Fact>]
let ``parse function no parameters`` () =
    let tokens =
        [ Token.Keyword "function"
          Token.Identifier "test"
          LeftParen
          RightParen
          LeftBrace
          Token.Keyword "return"
          Token.Number 42.0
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
        [ Token.Keyword "function"
          Token.Identifier "test"
          LeftParen
          Token.Identifier "x"
          RightParen
          LeftBrace
          Token.Keyword "return"
          Token.Identifier "x"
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
        [ Token.String "hello world"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (StringLiteral "hello world") ] -> ()
    | _ -> failwith "Expected string literal"

[<Fact>]
let ``parse number literal`` () =
    let tokens =
        [ Token.Number 42.5
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (NumberLiteral 42.5) ] -> ()
    | _ -> failwith "Expected number literal"

[<Fact>]
let ``parse boolean literal true`` () =
    let tokens =
        [ Token.Keyword "true"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BooleanLiteral true) ] -> ()
    | _ -> failwith "Expected boolean literal true"

[<Fact>]
let ``parse boolean literal false`` () =
    let tokens =
        [ Token.Keyword "false"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BooleanLiteral false) ] -> ()
    | _ -> failwith "Expected boolean literal false"

[<Fact>]
let ``parse identifier`` () =
    let tokens =
        [ Token.Identifier "myVar"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (Identifier "myVar") ] -> ()
    | _ -> failwith "Expected identifier"

[<Fact>]
let ``parse operator precedence`` () =
    let tokens =
        [ Token.Number 1.0
          Token.Operator "+"
          Token.Number 2.0
          Token.Operator "*"
          Token.Number 3.0
          Token.Operator "-"
          Token.Number 4.0
          Token.Operator "/"
          Token.Number 5.0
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
        [ Token.Comment "This is a comment"
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          Semicolon
          Token.Comment "Another comment"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment with comments ignored"

[<Fact>]
let ``parse newlines ignored`` () =
    let tokens =
        [ Newline
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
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
        [ Token.Keyword "function"
          Token.Identifier "factorial"
          LeftParen
          Token.Identifier "n"
          RightParen
          LeftBrace
          Token.Keyword "if"
          LeftParen
          Token.Identifier "n"
          Token.Operator "<="
          Token.Number 1.0
          RightParen
          LeftBrace
          Token.Keyword "return"
          Token.Number 1.0
          Semicolon
          RightBrace
          Token.Keyword "else"
          LeftBrace
          Token.Keyword "return"
          Token.Identifier "n"
          Token.Operator "*"
          Token.Identifier "factorial"
          LeftParen
          Token.Identifier "n"
          Token.Operator "-"
          Token.Number 1.0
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
          Token.Number 1.0
          Token.Operator "+"
          Token.Number 2.0
          RightParen
          Token.Operator "*"
          LeftParen
          Token.Number 3.0
          Token.Operator "+"
          Token.Number 4.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (BinaryOp (BinaryOp (NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", BinaryOp (NumberLiteral 3.0, "+", NumberLiteral 4.0))) ] -> ()
    | _ -> failwith "Expected expression with parentheses precedence"

[<Fact>]
let ``parse mixed operators`` () =
    let tokens =
        [ Token.Identifier "x"
          Token.Operator ">"
          Token.Number 0.0
          Token.Operator "&&"
          Token.Identifier "y"
          Token.Operator "<"
          Token.Number 10.0
          Token.Operator "||"
          Token.Identifier "z"
          Token.Operator "=="
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression _ ] -> ()
    | _ -> failwith "Expected mixed operator expression"

[<Fact>]
let ``parse assignment with expression`` () =
    let tokens =
        [ Token.Identifier "result"
          Token.Operator "="
          Token.Identifier "a"
          Token.Operator "+"
          Token.Identifier "b"
          Token.Operator "*"
          Token.Identifier "c"
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("result", BinaryOp (Identifier "a", "+", BinaryOp (Identifier "b", "*", Identifier "c"))) ] -> ()
    | _ -> failwith "Expected assignment with expression"

[<Fact>]
let ``parse function call no arguments`` () =
    let tokens =
        [ Token.Identifier "test"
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
        [ Token.Identifier "test"
          LeftParen
          Token.Number 42.0
          RightParen
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (FunctionCall ("test", [ NumberLiteral 42.0 ])) ] -> ()
    | _ -> failwith "Expected function call with single argument"

[<Fact>]
let ``parse assignment without semicolon`` () =
    let tokens =
        [ Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Assignment ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected assignment without semicolon"

[<Fact>]
let ``parse let declaration without semicolon`` () =
    let tokens =
        [ Token.Keyword "let"
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ LetDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected let declaration without semicolon"

[<Fact>]
let ``parse var declaration without semicolon`` () =
    let tokens =
        [ Token.Keyword "var"
          Token.Identifier "x"
          Token.Operator "="
          Token.Number 5.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ VarDeclaration ("x", NumberLiteral 5.0) ] -> ()
    | _ -> failwith "Expected var declaration without semicolon"

[<Fact>]
let ``parse return statement without semicolon`` () =
    let tokens =
        [ Token.Keyword "return"
          Token.Number 42.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ ReturnStatement (Some (NumberLiteral 42.0)) ] -> ()
    | _ -> failwith "Expected return statement without semicolon"

[<Fact>]
let ``parse expression without semicolon`` () =
    let tokens =
        [ Token.Number 42.0
          EOF ]

    let result = parse tokens

    match result with
    | Ok [ Expression (NumberLiteral 42.0) ] -> ()
    | _ -> failwith "Expected expression without semicolon"
