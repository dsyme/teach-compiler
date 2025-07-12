module Teach.Tests.ParserTests

open Xunit
open FsUnit.Xunit
open Teach.Lexer
open Teach.Parser

[<Fact>]
let ``parse simple assignment`` () =
    let tokens = [Identifier "x"; Operator "="; Number 5.0; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Assignment ("x", NumberLiteral 5.0)] -> ()
    | _ -> failwith "Expected assignment statement"

[<Fact>]
let ``parse function call`` () =
    let tokens = [Identifier "print"; LeftParen; String "Hello"; RightParen; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (FunctionCall ("print", [StringLiteral "Hello"]))] -> ()
    | _ -> failwith "Expected function call expression"

[<Fact>]
let ``parse binary expression`` () =
    let tokens = [Number 5.0; Operator "+"; Number 3.0; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (NumberLiteral 5.0, "+", NumberLiteral 3.0))] -> ()
    | _ -> failwith "Expected binary operation"

[<Fact>]
let ``parse if statement`` () =
    let tokens = [Keyword "if"; LeftParen; Keyword "true"; RightParen; Identifier "x"; Operator "="; Number 1.0; EOF]
    let result = parse tokens
    
    match result with
    | Ok [IfStatement (BooleanLiteral true, [Assignment ("x", NumberLiteral 1.0)], None)] -> ()
    | _ -> failwith "Expected if statement"

[<Fact>]
let ``parse function definition`` () =
    let tokens = [Keyword "function"; Identifier "test"; LeftParen; RightParen; LeftBrace; Keyword "return"; Number 42.0; RightBrace; EOF]
    let result = parse tokens
    
    match result with
    | Ok [FunctionDef ("test", [], [ReturnStatement (Some (NumberLiteral 42.0))])] -> ()
    | _ -> failwith "Expected function definition"

[<Fact>]
let ``parse function with parameters`` () =
    let tokens = [Keyword "function"; Identifier "add"; LeftParen; Identifier "a"; Comma; Identifier "b"; RightParen; LeftBrace; Keyword "return"; Identifier "a"; Operator "+"; Identifier "b"; RightBrace; EOF]
    let result = parse tokens
    
    match result with
    | Ok [FunctionDef ("add", ["a"; "b"], [ReturnStatement (Some (BinaryOp (Identifier "a", "+", Identifier "b")))])] -> ()
    | _ -> failwith "Expected function definition with parameters"

[<Fact>]
let ``parse while loop`` () =
    let tokens = [Keyword "while"; LeftParen; Identifier "x"; Operator "<"; Number 10.0; RightParen; LeftBrace; Identifier "x"; Operator "="; Identifier "x"; Operator "+"; Number 1.0; RightBrace; EOF]
    let result = parse tokens
    
    match result with
    | Ok [WhileLoop (BinaryOp (Identifier "x", "<", NumberLiteral 10.0), [Assignment ("x", BinaryOp (Identifier "x", "+", NumberLiteral 1.0))])] -> ()
    | _ -> failwith "Expected while loop"

[<Fact>]
let ``parse for loop`` () =
    let tokens = [Keyword "for"; LeftParen; Identifier "i"; Operator "="; Number 0.0; Semicolon; Identifier "i"; Operator "<"; Number 5.0; Semicolon; Identifier "i"; Operator "="; Identifier "i"; Operator "+"; Number 1.0; RightParen; LeftBrace; Identifier "print"; LeftParen; Identifier "i"; RightParen; RightBrace; EOF]
    let result = parse tokens
    
    match result with
    | Ok [ForLoop (Assignment ("i", NumberLiteral 0.0), BinaryOp (Identifier "i", "<", NumberLiteral 5.0), Assignment ("i", BinaryOp (Identifier "i", "+", NumberLiteral 1.0)), [Expression (FunctionCall ("print", [Identifier "i"]))])] -> ()
    | _ -> failwith "Expected for loop"

[<Fact>]
let ``parse if-else statement`` () =
    let tokens = [Keyword "if"; LeftParen; Identifier "x"; Operator ">"; Number 0.0; RightParen; LeftBrace; Identifier "result"; Operator "="; String "positive"; RightBrace; Keyword "else"; LeftBrace; Identifier "result"; Operator "="; String "negative"; RightBrace; EOF]
    let result = parse tokens
    
    match result with
    | Ok [IfStatement (BinaryOp (Identifier "x", ">", NumberLiteral 0.0), [Assignment ("result", StringLiteral "positive")], Some [Assignment ("result", StringLiteral "negative")])] -> ()
    | _ -> failwith "Expected if-else statement"

[<Fact>]
let ``parse nested expressions`` () =
    let tokens = [LeftParen; Number 1.0; Operator "+"; Number 2.0; RightParen; Operator "*"; LeftParen; Number 3.0; Operator "+"; Number 4.0; RightParen; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (BinaryOp (NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", BinaryOp (NumberLiteral 3.0, "+", NumberLiteral 4.0)))] -> ()
    | _ -> failwith "Expected nested binary operations"

[<Fact>]
let ``parse boolean expressions`` () =
    let tokens = [Keyword "true"; Operator "&&"; Keyword "false"; Operator "||"; Identifier "x"; Operator "=="; Number 5.0; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false), "||", BinaryOp (Identifier "x", "==", NumberLiteral 5.0)))] -> ()
    | _ -> failwith "Expected boolean expression"

[<Fact>]
let ``parse comparison expressions`` () =
    let tokens = [Identifier "a"; Operator "<="; Identifier "b"; Operator "&&"; Identifier "c"; Operator ">="; Identifier "d"; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (BinaryOp (Identifier "a", "<=", Identifier "b"), "&&", BinaryOp (Identifier "c", ">=", Identifier "d")))] -> ()
    | _ -> failwith "Expected comparison expression"

[<Fact>]
let ``parse string operations`` () =
    let tokens = [String "Hello"; Operator "+"; String " World"; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (StringLiteral "Hello", "+", StringLiteral " World"))] -> ()
    | _ -> failwith "Expected string concatenation"

[<Fact>]
let ``parse function call with multiple arguments`` () =
    let tokens = [Identifier "max"; LeftParen; Number 10.0; Comma; Number 20.0; Comma; Number 5.0; RightParen; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (FunctionCall ("max", [NumberLiteral 10.0; NumberLiteral 20.0; NumberLiteral 5.0]))] -> ()
    | _ -> failwith "Expected function call with multiple arguments"

[<Fact>]
let ``parse return statement without value`` () =
    let tokens = [Keyword "return"; EOF]
    let result = parse tokens
    
    match result with
    | Ok [ReturnStatement None] -> ()
    | _ -> failwith "Expected return statement without value"

[<Fact>]
let ``parse multiple statements`` () =
    let tokens = [Identifier "x"; Operator "="; Number 5.0; Semicolon; Identifier "y"; Operator "="; Number 10.0; Semicolon; Identifier "result"; Operator "="; Identifier "x"; Operator "+"; Identifier "y"; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Assignment ("x", NumberLiteral 5.0); Assignment ("y", NumberLiteral 10.0); Assignment ("result", BinaryOp (Identifier "x", "+", Identifier "y"))] -> ()
    | _ -> failwith "Expected multiple statements"

[<Fact>]
let ``parse unary expression`` () =
    let tokens = [Operator "!"; Keyword "true"; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (UnaryOp ("!", BooleanLiteral true))] -> ()
    | _ -> failwith "Expected unary expression"

[<Fact>]
let ``parse operator precedence`` () =
    let tokens = [Number 1.0; Operator "+"; Number 2.0; Operator "*"; Number 3.0; EOF]
    let result = parse tokens
    
    match result with
    | Ok [Expression (BinaryOp (NumberLiteral 1.0, "+", BinaryOp (NumberLiteral 2.0, "*", NumberLiteral 3.0)))] -> ()
    | _ -> failwith "Expected correct operator precedence"

[<Fact>]
let ``parse empty program`` () =
    let tokens = [EOF]
    let result = parse tokens
    
    match result with
    | Ok [] -> ()
    | _ -> failwith "Expected empty program"

[<Fact>]
let ``handle syntax error`` () =
    let tokens = [Identifier "x"; Operator "="; EOF]
    let result = parse tokens
    
    match result with
    | Error (SyntaxError _) -> ()
    | _ -> failwith "Expected syntax error"

[<Fact>]
let ``handle unexpected token`` () =
    let tokens = [Identifier "x"; Operator "="; LeftParen; EOF]
    let result = parse tokens
    
    match result with
    | Error (UnexpectedToken _) -> ()
    | _ -> failwith "Expected unexpected token error"