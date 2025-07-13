module Teach.Tests.InterpreterTests

open Xunit
open FsUnit.Xunit
open Teach.Parser
open Teach.Interpreter

[<Fact>]
let ``interpret number literal`` () =
    let program = [Expression (NumberLiteral 42.0)]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret variable reassignment`` () =
    let program = [VarDeclaration ("x", NumberLiteral 5.0); Assignment ("x", NumberLiteral 10.0)]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret binary operation`` () =
    let program = [Expression (BinaryOp (NumberLiteral 5.0, "+", NumberLiteral 3.0))]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret boolean operations`` () =
    let program = [Expression (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false))]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret string concatenation`` () =
    let program = [Expression (BinaryOp (StringLiteral "Hello", "+", StringLiteral " World"))]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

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
    | Error (UndefinedVariable ("undefined", _)) -> ()
    | _ -> failwith "Expected undefined variable error"

[<Fact>]
let ``interpret for loop`` () =
    let program = [VarDeclaration ("x", NumberLiteral 0.0); ForStatement ("i", NumberLiteral 1.0, NumberLiteral 3.0, [Assignment ("x", Identifier "i")])]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret mathematical built-ins`` () =
    let program = [Expression (FunctionCall ("abs", [NumberLiteral -5.0]))]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret string built-ins`` () =
    let program = [Expression (FunctionCall ("length", [StringLiteral "Hello"]))]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``handle builtin function with wrong arguments`` () =
    let program = [Expression (FunctionCall ("print", [NumberLiteral 1.0; NumberLiteral 2.0]))]
    let result = interpret program
    
    match result with
    | Error (InvalidArguments ("print", _)) -> ()
    | _ -> failwith "Expected invalid arguments error"

[<Fact>]
let ``handle sqrt with negative number`` () =
    let program = [Expression (FunctionCall ("sqrt", [NumberLiteral -1.0]))]
    let result = interpret program
    
    match result with
    | Error (InvalidArguments ("sqrt", _)) -> ()
    | _ -> failwith "Expected invalid arguments error for negative sqrt"

[<Fact>]
let ``handle invalid number conversion`` () =
    let program = [Expression (FunctionCall ("toNumber", [StringLiteral "not a number"]))]
    let result = interpret program
    
    match result with
    | Error (InvalidNumberFormat _) -> ()
    | _ -> failwith "Expected invalid number format error"

[<Fact>]
let ``handle substring out of bounds`` () =
    let program = [Expression (FunctionCall ("substring", [StringLiteral "hello"; NumberLiteral 10.0; NumberLiteral 5.0]))]
    let result = interpret program
    
    match result with
    | Error (IndexOutOfRange _) -> ()
    | _ -> failwith "Expected index out of range error"

[<Fact>]
let ``interpret let declaration`` () =
    let program = [LetDeclaration ("x", NumberLiteral 42.0)]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret var declaration`` () =
    let program = [VarDeclaration ("y", StringLiteral "hello")]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret let declaration and use`` () =
    let program = [LetDeclaration ("x", NumberLiteral 42.0); Expression (Identifier "x")]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret var declaration and use`` () =
    let program = [VarDeclaration ("y", StringLiteral "hello"); Expression (Identifier "y")]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err
