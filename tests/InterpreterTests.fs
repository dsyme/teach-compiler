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