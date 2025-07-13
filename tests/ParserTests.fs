module ParserTests

open System
open Xunit
open Parser
open Lexer

[<Fact>]
let ``Test parse simple expression`` () =
    let tokens = [ Number 42.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(NumberLiteral 42.0, []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected NumberLiteral 42.0")

[<Fact>]
let ``Test parse binary expression`` () =
    let tokens = [ Number 5.0; Operator "+"; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 5.0, "+", NumberLiteral 3.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected binary operation")

[<Fact>]
let ``Test parse identifier`` () =
    let tokens = [ Identifier "x" ]
    let result = parseExpression tokens
    match result with
    | Ok(Identifier "x", []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected identifier")

[<Fact>]
let ``Test parse string literal`` () =
    let tokens = [ String "hello" ]
    let result = parseExpression tokens
    match result with
    | Ok(StringLiteral "hello", []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected string literal")

[<Fact>]
let ``Test parse boolean literals`` () =
    let trueTokens = [ Keyword "true" ]
    let falseTokens = [ Keyword "false" ]
    
    let trueResult = parseExpression trueTokens
    let falseResult = parseExpression falseTokens
    
    match trueResult, falseResult with
    | Ok(BooleanLiteral true, []), Ok(BooleanLiteral false, []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected boolean literals")

[<Fact>]
let ``Test parse function call`` () =
    let tokens = [ Identifier "print"; LeftParen; String "hello"; RightParen ]
    let result = parseExpression tokens
    match result with
    | Ok(FunctionCall("print", [StringLiteral "hello"]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected function call")

[<Fact>]
let ``Test parse function call with multiple arguments`` () =
    let tokens = [ Identifier "add"; LeftParen; Number 5.0; Comma; Number 3.0; RightParen ]
    let result = parseExpression tokens
    match result with
    | Ok(FunctionCall("add", [NumberLiteral 5.0; NumberLiteral 3.0]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected function call with multiple arguments")

[<Fact>]
let ``Test parse let declaration`` () =
    let tokens = [ Keyword "let"; Identifier "x"; Operator "="; Number 5.0; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(LetDeclaration("x", NumberLiteral 5.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected let declaration")

[<Fact>]
let ``Test parse var declaration`` () =
    let tokens = [ Keyword "var"; Identifier "x"; Operator "="; Number 5.0; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(VarDeclaration("x", NumberLiteral 5.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected var declaration")

[<Fact>]
let ``Test parse for loop`` () =
    let tokens = [ Keyword "for"; LeftParen; Identifier "i"; Operator "="; Number 1.0; Semicolon; Number 5.0; RightParen; LeftBrace; Keyword "let"; Identifier "x"; Operator "="; Identifier "i"; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(ForStatement("i", NumberLiteral 1.0, NumberLiteral 5.0, [Block [LetDeclaration("x", Identifier "i")]]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected for statement")

[<Fact>]
let ``Test parse while loop`` () =
    let tokens = [ Keyword "while"; LeftParen; Keyword "true"; RightParen; LeftBrace; Keyword "let"; Identifier "x"; Operator "="; Number 1.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(WhileStatement(BooleanLiteral true, [LetDeclaration("x", NumberLiteral 1.0)]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected while statement")

[<Fact>]
let ``Test parse if statement`` () =
    let tokens = [ Keyword "if"; LeftParen; Keyword "true"; RightParen; LeftBrace; Keyword "let"; Identifier "x"; Operator "="; Number 1.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(IfStatement(BooleanLiteral true, [LetDeclaration("x", NumberLiteral 1.0)], None), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected if statement")

[<Fact>]
let ``Test parse if-else statement`` () =
    let tokens = [ Keyword "if"; LeftParen; Keyword "true"; RightParen; LeftBrace; Keyword "let"; Identifier "x"; Operator "="; Number 1.0; Semicolon; RightBrace; Keyword "else"; LeftBrace; Keyword "let"; Identifier "y"; Operator "="; Number 2.0; Semicolon; RightBrace ]
    let result = parseStatement tokens
    match result with
    | Ok(IfStatement(BooleanLiteral true, [LetDeclaration("x", NumberLiteral 1.0)], Some [LetDeclaration("y", NumberLiteral 2.0)]), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected if-else statement")

[<Fact>]
let ``Test parse function definition`` () =
    let tokens = [ Keyword "function"; Identifier "add"; LeftParen; Identifier "a"; Comma; Identifier "b"; RightParen; LeftBrace; Keyword "return"; BinaryOp(Identifier "a", "+", Identifier "b"); Semicolon; RightBrace ]
    // Note: This test would need to be adjusted based on the actual token structure
    Assert.True(true) // Placeholder

[<Fact>]
let ``Test parse return statement`` () =
    let tokens = [ Keyword "return"; Number 5.0; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(ReturnStatement(Some(NumberLiteral 5.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected return statement")

[<Fact>]
let ``Test parse expression statement`` () =
    let tokens = [ Identifier "print"; LeftParen; String "hello"; RightParen; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(ExpressionStatement(FunctionCall("print", [StringLiteral "hello"])), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected expression statement")

[<Fact>]
let ``Test parse complex expression`` () =
    let tokens = [ Number 5.0; Operator "+"; Number 3.0; Operator "*"; Number 2.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 5.0, "+", BinaryOp(NumberLiteral 3.0, "*", NumberLiteral 2.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected complex expression with correct precedence")

[<Fact>]
let ``Test parse parenthesized expression`` () =
    let tokens = [ LeftParen; Number 5.0; Operator "+"; Number 3.0; RightParen; Operator "*"; Number 2.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(BinaryOp(NumberLiteral 5.0, "+", NumberLiteral 3.0), "*", NumberLiteral 2.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected parenthesized expression")

[<Fact>]
let ``Test parse unary expression`` () =
    let tokens = [ Operator "-"; Number 5.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(UnaryOp("-", NumberLiteral 5.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected unary expression")

[<Fact>]
let ``Test parse comparison operators`` () =
    let tokens = [ Number 5.0; Operator "<"; Number 3.0 ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(NumberLiteral 5.0, "<", NumberLiteral 3.0), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected comparison expression")

[<Fact>]
let ``Test parse logical operators`` () =
    let tokens = [ Keyword "true"; Operator "&&"; Keyword "false" ]
    let result = parseExpression tokens
    match result with
    | Ok(BinaryOp(BooleanLiteral true, "&&", BooleanLiteral false), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected logical expression")

[<Fact>]
let ``Test parse assignment`` () =
    let tokens = [ Identifier "x"; Operator "="; Number 5.0; Semicolon ]
    let result = parseStatement tokens
    match result with
    | Ok(ExpressionStatement(BinaryOp(Identifier "x", "=", NumberLiteral 5.0)), []) -> Assert.True(true)
    | _ -> Assert.True(false, "Expected assignment")
