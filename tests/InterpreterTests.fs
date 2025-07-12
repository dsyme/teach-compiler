module Teach.Tests.InterpreterTests

open Xunit
open FsUnit.Xunit
open Teach.Parser
open Teach.Interpreter

[<Fact>]
let ``interpret number literal`` () =
    let program = [Expression (NumberLiteral 42.0)]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret assignment`` () =
    let program = [Assignment ("x", NumberLiteral 5.0)]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret binary operation`` () =
    let program = [Expression (BinaryOp (NumberLiteral 5.0, "+", NumberLiteral 3.0))]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret boolean operations`` () =
    let program = [Expression (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false))]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret string concatenation`` () =
    let program = [Expression (BinaryOp (StringLiteral "Hello", "+", StringLiteral " World"))]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``handle division by zero`` () =
    let program = [Expression (BinaryOp (NumberLiteral 5.0, "/", NumberLiteral 0.0))]
    let result = interpret program
    
    match result with
    | Error DivisionByZero -> ()
    | _ -> failwith "Expected division by zero error"

[<Fact>]
let ``handle undefined variable`` () =
    let program = [Expression (Identifier "undefined")]
    let result = interpret program
    
    match result with
    | Error (UndefinedVariable "undefined") -> ()
    | _ -> failwith "Expected undefined variable error"

[<Fact>]
let ``interpret variable assignment and retrieval`` () =
    let program = [
        Assignment ("x", NumberLiteral 42.0)
        Expression (Identifier "x")
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret function definition and call`` () =
    let program = [
        FunctionDef ("double", ["x"], [ReturnStatement (Some (BinaryOp (Identifier "x", "*", NumberLiteral 2.0)))])
        Expression (FunctionCall ("double", [NumberLiteral 5.0]))
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret if statement with true condition`` () =
    let program = [
        IfStatement (BooleanLiteral true, [Assignment ("result", StringLiteral "true")], None)
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret if-else statement with false condition`` () =
    let program = [
        IfStatement (BooleanLiteral false, [Assignment ("result", StringLiteral "true")], Some [Assignment ("result", StringLiteral "false")])
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret while loop`` () =
    let program = [
        Assignment ("i", NumberLiteral 0.0)
        WhileLoop (BinaryOp (Identifier "i", "<", NumberLiteral 3.0), [Assignment ("i", BinaryOp (Identifier "i", "+", NumberLiteral 1.0))])
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret for loop`` () =
    let program = [
        ForLoop (
            Assignment ("i", NumberLiteral 0.0),
            BinaryOp (Identifier "i", "<", NumberLiteral 3.0),
            Assignment ("i", BinaryOp (Identifier "i", "+", NumberLiteral 1.0)),
            [Expression (FunctionCall ("print", [Identifier "i"]))]
        )
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret return statement`` () =
    let program = [
        FunctionDef ("getValue", [], [ReturnStatement (Some (NumberLiteral 42.0))])
        Expression (FunctionCall ("getValue", []))
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret arithmetic operations`` () =
    let testCases = [
        (BinaryOp (NumberLiteral 10.0, "+", NumberLiteral 5.0), "addition")
        (BinaryOp (NumberLiteral 10.0, "-", NumberLiteral 5.0), "subtraction")
        (BinaryOp (NumberLiteral 10.0, "*", NumberLiteral 5.0), "multiplication")
        (BinaryOp (NumberLiteral 10.0, "/", NumberLiteral 5.0), "division")
        (BinaryOp (NumberLiteral 10.0, "%", NumberLiteral 3.0), "modulo")
    ]
    
    for (expr, _) in testCases do
        let program = [Expression expr]
        let result = interpret program
        result |> should equal (Ok None)

[<Fact>]
let ``interpret comparison operations`` () =
    let testCases = [
        (BinaryOp (NumberLiteral 10.0, "==", NumberLiteral 10.0), "equality")
        (BinaryOp (NumberLiteral 10.0, "!=", NumberLiteral 5.0), "inequality")
        (BinaryOp (NumberLiteral 10.0, "<", NumberLiteral 15.0), "less than")
        (BinaryOp (NumberLiteral 10.0, ">", NumberLiteral 5.0), "greater than")
        (BinaryOp (NumberLiteral 10.0, "<=", NumberLiteral 10.0), "less than or equal")
        (BinaryOp (NumberLiteral 10.0, ">=", NumberLiteral 10.0), "greater than or equal")
    ]
    
    for (expr, _) in testCases do
        let program = [Expression expr]
        let result = interpret program
        result |> should equal (Ok None)

[<Fact>]
let ``interpret logical operations`` () =
    let testCases = [
        (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral true), "logical AND")
        (BinaryOp (BooleanLiteral true, "||", BooleanLiteral false), "logical OR")
        (UnaryOp ("!", BooleanLiteral true), "logical NOT")
    ]
    
    for (expr, _) in testCases do
        let program = [Expression expr]
        let result = interpret program
        result |> should equal (Ok None)

[<Fact>]
let ``interpret nested function calls`` () =
    let program = [
        FunctionDef ("add", ["a"; "b"], [ReturnStatement (Some (BinaryOp (Identifier "a", "+", Identifier "b")))])
        FunctionDef ("multiply", ["x"; "y"], [ReturnStatement (Some (BinaryOp (Identifier "x", "*", Identifier "y")))])
        Expression (FunctionCall ("multiply", [FunctionCall ("add", [NumberLiteral 2.0; NumberLiteral 3.0]); NumberLiteral 4.0]))
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret complex expression`` () =
    let program = [
        Assignment ("x", NumberLiteral 10.0)
        Assignment ("y", NumberLiteral 5.0)
        Assignment ("result", BinaryOp (BinaryOp (Identifier "x", "+", Identifier "y"), "*", NumberLiteral 2.0))
        Expression (Identifier "result")
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``handle invalid operation`` () =
    let program = [Expression (BinaryOp (StringLiteral "hello", "*", NumberLiteral 2.0))]
    let result = interpret program
    
    match result with
    | Error (InvalidOperation _) -> ()
    | _ -> failwith "Expected invalid operation error"

[<Fact>]
let ``handle function not found`` () =
    let program = [Expression (FunctionCall ("nonexistent", []))]
    let result = interpret program
    
    match result with
    | Error (FunctionNotFound "nonexistent") -> ()
    | _ -> failwith "Expected function not found error"

[<Fact>]
let ``handle wrong number of arguments`` () =
    let program = [
        FunctionDef ("test", ["a"], [ReturnStatement (Some (Identifier "a"))])
        Expression (FunctionCall ("test", [NumberLiteral 1.0; NumberLiteral 2.0]))
    ]
    let result = interpret program
    
    match result with
    | Error (WrongArgumentCount _) -> ()
    | _ -> failwith "Expected wrong argument count error"

[<Fact>]
let ``interpret print function`` () =
    let program = [Expression (FunctionCall ("print", [StringLiteral "Hello World"]))]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret input function`` () =
    let program = [Expression (FunctionCall ("input", [StringLiteral "Enter value: "]))]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret multiple variable assignments`` () =
    let program = [
        Assignment ("a", NumberLiteral 1.0)
        Assignment ("b", NumberLiteral 2.0)
        Assignment ("c", NumberLiteral 3.0)
        Assignment ("sum", BinaryOp (BinaryOp (Identifier "a", "+", Identifier "b"), "+", Identifier "c"))
        Expression (Identifier "sum")
    ]
    let result = interpret program
    
    result |> should equal (Ok None)

[<Fact>]
let ``interpret scope isolation`` () =
    let program = [
        Assignment ("x", NumberLiteral 10.0)
        FunctionDef ("test", [], [Assignment ("x", NumberLiteral 20.0); ReturnStatement (Some (Identifier "x"))])
        Expression (FunctionCall ("test", []))
        Expression (Identifier "x")
    ]
    let result = interpret program
    
    result |> should equal (Ok None)