module ComprehensiveParserTests

open System
open Xunit
open Parser
open Lexer

[<Fact>]
let ``Test parse comprehensive program`` () =
    let input = """
    let x = 5;
    var y = 10;
    function add(a, b) {
        return a + b;
    }
    if (x < y) {
        print("x is less than y");
    } else {
        print("x is not less than y");
    }
    """
    let tokens = tokenize input
    let result = parseProgram tokens
    match result with
    | Ok(statements) -> 
        Assert.Equal(4, List.length statements)
        Assert.True(true)
    | Error err -> Assert.True(false, sprintf "Parse error: %A" err)

[<Fact>]
let ``Test parse nested function calls`` () =
    let tokens = [ Identifier "print"; LeftParen; Identifier "add"; LeftParen; Number 5.0; Comma; Number 3.0; RightParen; RightParen ]
    let result = parseExpression tokens
    match result with
    | Ok(FunctionCall("print", [FunctionCall("add", [NumberLiteral 5.0; NumberLiteral 3.0])]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected nested function call")

[<Fact>]
let ``Test parse complex boolean expression`` () =
    let tokens = [ Keyword "true"; Operator "&&"; Keyword "false"; Operator "||"; Keyword "true" ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(BinaryOp(BooleanLiteral true, "&&", BooleanLiteral false), "||", BooleanLiteral true), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected complex boolean expression")

[<Fact>]
let ``Test parse function with no parameters`` () =
    let tokens = [ Keyword "function"; Identifier "test"; LeftParen; RightParen; LeftBrace; Keyword "return"; Number 42.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(FunctionDef("test", [], [ReturnStatement(Some(NumberLiteral 42.0))]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected function with no parameters")

[<Fact>]
let ``Test parse function with one parameter`` () =
    let tokens = [ Keyword "function"; Identifier "double"; LeftParen; Identifier "x"; RightParen; LeftBrace; Keyword "return"; Identifier "x"; Operator "*"; Number 2.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(FunctionDef("double", ["x"], [ReturnStatement(Some(BinaryOp(Identifier "x", "*", NumberLiteral 2.0)))]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected function with one parameter")

[<Fact>]
let ``Test parse nested if statements`` () =
    let tokens = [ Keyword "if"; LeftParen; Keyword "true"; RightParen; LeftBrace; Keyword "if"; LeftParen; Keyword "false"; RightParen; LeftBrace; Keyword "return"; Number 1.0; Semicolon; RightBrace; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(IfStatement(BooleanLiteral true, [IfStatement(BooleanLiteral false, [ReturnStatement(Some(NumberLiteral 1.0))], None)], None), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected nested if statement")

[<Fact>]
let ``Test parse while loop with complex condition`` () =
    let tokens = [ Keyword "while"; LeftParen; Identifier "x"; Operator "<"; Number 10.0; Operator "&&"; Identifier "y"; Operator ">"; Number 0.0; RightParen; LeftBrace; Identifier "x"; Operator "="; Identifier "x"; Operator "+"; Number 1.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(WhileStatement(BinaryOp(BinaryOp(Identifier "x", "<", NumberLiteral 10.0), "&&", BinaryOp(Identifier "y", ">", NumberLiteral 0.0)), [ExpressionStatement(BinaryOp(Identifier "x", "=", BinaryOp(Identifier "x", "+", NumberLiteral 1.0)))]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected while loop with complex condition")

[<Fact>]
let ``Test parse for loop with complex expressions`` () =
    let tokens = [ Keyword "for"; LeftParen; Identifier "i"; Operator "="; Number 0.0; Semicolon; Number 10.0; RightParen; LeftBrace; Identifier "sum"; Operator "="; Identifier "sum"; Operator "+"; Identifier "i"; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(ForStatement("i", NumberLiteral 0.0, NumberLiteral 10.0, [ExpressionStatement(BinaryOp(Identifier "sum", "=", BinaryOp(Identifier "sum", "+", Identifier "i")))]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected for loop with complex expressions")

[<Fact>]
let ``Test parse block statement`` () =
    let tokens = [ LeftBrace; Keyword "let"; Identifier "x"; Operator "="; Number 1.0; Semicolon; Keyword "let"; Identifier "y"; Operator "="; Number 2.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(Block [LetDeclaration("x", NumberLiteral 1.0); LetDeclaration("y", NumberLiteral 2.0)], []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected block statement")

[<Fact>]
let ``Test parse string concatenation`` () =
    let tokens = [ String "hello"; Operator "+"; String "world" ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(StringLiteral "hello", "+", StringLiteral "world"), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected string concatenation")

[<Fact>]
let ``Test parse operator precedence`` () =
    let tokens = [ Number 2.0; Operator "+"; Number 3.0; Operator "*"; Number 4.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 2.0, "+", BinaryOp(NumberLiteral 3.0, "*", NumberLiteral 4.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected correct operator precedence")

[<Fact>]
let ``Test parse equality operators`` () =
    let tokens = [ Number 5.0; Operator "=="; Number 5.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 5.0, "==", NumberLiteral 5.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected equality expression")

[<Fact>]
let ``Test parse inequality operators`` () =
    let tokens = [ Number 5.0; Operator "!="; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 5.0, "!=", NumberLiteral 3.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected inequality expression")

[<Fact>]
let ``Test parse logical NOT operator`` () =
    let tokens = [ Operator "!"; Keyword "true" ]
    let result = parseExpression tokens
    match result with
    | Ok(UnaryOp("!", BooleanLiteral true), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected logical NOT expression")

[<Fact>]
let ``Test parse empty return statement`` () =
    let tokens = [ Keyword "return"; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(ReturnStatement None, []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected empty return statement")

[<Fact>]
let ``Test parse modulo operator`` () =
    let tokens = [ Number 10.0; Operator "%"; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 10.0, "%", NumberLiteral 3.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected modulo expression")

[<Fact>]
let ``Test parse function call with no arguments`` () =
    let tokens = [ Identifier "test"; LeftParen; RightParen ]
    let result = parseExpression tokens
    match result with
    | Ok(FunctionCall("test", []), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected function call with no arguments")

[<Fact>]
let ``Test parse assignment in expression context`` () =
    let tokens = [ Identifier "x"; Operator "="; Number 5.0; Operator "+"; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(Identifier "x", "=", BinaryOp(NumberLiteral 5.0, "+", NumberLiteral 3.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected assignment with expression")

[<Fact>]
let ``Test parse comparison chains`` () =
    let tokens = [ Number 1.0; Operator "<"; Number 2.0; Operator "<"; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(BinaryOp(NumberLiteral 1.0, "<", NumberLiteral 2.0), "<", NumberLiteral 3.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected comparison chain")

[<Fact>]
let ``Test parse complex nested expressions`` () =
    let tokens = [ LeftParen; Number 1.0; Operator "+"; Number 2.0; RightParen; Operator "*"; LeftParen; Number 3.0; Operator "+"; Number 4.0; RightParen ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(BinaryOp(NumberLiteral 1.0, "+", NumberLiteral 2.0), "*", BinaryOp(NumberLiteral 3.0, "+", NumberLiteral 4.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected complex nested expression")
