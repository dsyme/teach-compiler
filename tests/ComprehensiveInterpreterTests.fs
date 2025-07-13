module Teach.Tests.ComprehensiveInterpreterTests

open Xunit
open FsUnit.Xunit
open Teach.Parser
open Teach.Interpreter

[<Fact>]
let ``interpret nested function calls`` () =
    let program = [
        Expression (FunctionCall ("abs", [FunctionCall ("sqrt", [NumberLiteral 16.0])]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret recursive function`` () =
    let program = [
        FunctionDef ("factorial", ["n"], [
            IfStatement (
                BinaryOp (Identifier "n", "<=", NumberLiteral 1.0),
                [ReturnStatement (Some (NumberLiteral 1.0))],
                Some [ReturnStatement (Some (BinaryOp (
                    Identifier "n",
                    "*",
                    FunctionCall ("factorial", [BinaryOp (Identifier "n", "-", NumberLiteral 1.0)])
                )))]
            )
        ]);
        Expression (FunctionCall ("factorial", [NumberLiteral 5.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret variable scoping in functions`` () =
    let program = [
        VarDeclaration ("x", NumberLiteral 10.0);
        FunctionDef ("test", [], [
            VarDeclaration ("x", NumberLiteral 20.0);
            ReturnStatement (Some (Identifier "x"))
        ]);
        Expression (FunctionCall ("test", []))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret function with parameters`` () =
    let program = [
        FunctionDef ("add", ["a"; "b"], [
            ReturnStatement (Some (BinaryOp (Identifier "a", "+", Identifier "b")))
        ]);
        Expression (FunctionCall ("add", [NumberLiteral 5.0; NumberLiteral 3.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret complex arithmetic expressions`` () =
    let program = [
        Expression (BinaryOp (
            BinaryOp (NumberLiteral 10.0, "+", NumberLiteral 5.0),
            "*",
            BinaryOp (NumberLiteral 3.0, "-", NumberLiteral 1.0)
        ))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret boolean logic expressions`` () =
    let program = [
        Expression (BinaryOp (
            BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false),
            "||",
            BinaryOp (NumberLiteral 5.0, ">", NumberLiteral 3.0)
        ))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret string operations`` () =
    let program = [
        VarDeclaration ("greeting", BinaryOp (StringLiteral "Hello", "+", StringLiteral " World"));
        Expression (FunctionCall ("length", [Identifier "greeting"]));
        Expression (FunctionCall ("toUpper", [Identifier "greeting"]));
        Expression (FunctionCall ("toLower", [Identifier "greeting"]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret while loop`` () =
    let program = [
        VarDeclaration ("i", NumberLiteral 0.0);
        VarDeclaration ("sum", NumberLiteral 0.0);
        WhileStatement (
            BinaryOp (Identifier "i", "<", NumberLiteral 5.0),
            [
                Assignment ("sum", BinaryOp (Identifier "sum", "+", Identifier "i"));
                Assignment ("i", BinaryOp (Identifier "i", "+", NumberLiteral 1.0))
            ]
        )
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret for loop with calculations`` () =
    let program = [
        VarDeclaration ("total", NumberLiteral 0.0);
        ForStatement ("i", NumberLiteral 1.0, NumberLiteral 5.0, [
            Assignment ("total", BinaryOp (Identifier "total", "+", 
                BinaryOp (Identifier "i", "*", Identifier "i")))
        ])
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret nested control structures`` () =
    let program = [
        ForStatement ("i", NumberLiteral 1.0, NumberLiteral 3.0, [
            IfStatement (
                BinaryOp (Identifier "i", "==", NumberLiteral 2.0),
                [VarDeclaration ("x", NumberLiteral 10.0)],
                Some [VarDeclaration ("x", NumberLiteral 20.0)]
            )
        ])
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret all built-in math functions`` () =
    let program = [
        Expression (FunctionCall ("abs", [NumberLiteral -5.0]));
        Expression (FunctionCall ("sqrt", [NumberLiteral 16.0]));
        Expression (FunctionCall ("pow", [NumberLiteral 2.0; NumberLiteral 3.0]));
        Expression (FunctionCall ("floor", [NumberLiteral 3.7]));
        Expression (FunctionCall ("ceil", [NumberLiteral 3.2]));
        Expression (FunctionCall ("round", [NumberLiteral 3.6]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret all built-in string functions`` () =
    let program = [
        VarDeclaration ("text", StringLiteral "Hello World");
        Expression (FunctionCall ("length", [Identifier "text"]));
        Expression (FunctionCall ("toUpper", [Identifier "text"]));
        Expression (FunctionCall ("toLower", [Identifier "text"]));
        Expression (FunctionCall ("substring", [Identifier "text"; NumberLiteral 0.0; NumberLiteral 5.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret type conversion functions`` () =
    let program = [
        Expression (FunctionCall ("toNumber", [StringLiteral "42"]));
        Expression (FunctionCall ("toString", [NumberLiteral 42.0]));
        Expression (FunctionCall ("toBoolean", [NumberLiteral 1.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret complex function with all features`` () =
    let program = [
        FunctionDef ("complexFunction", ["n"], [
            Assignment ("result", NumberLiteral 0.0);
            ForStatement ("i", NumberLiteral 1.0, Identifier "n", [
                IfStatement (
                    BinaryOp (BinaryOp (Identifier "i", "%", NumberLiteral 2.0), "==", NumberLiteral 0.0),
                    [Assignment ("result", BinaryOp (Identifier "result", "+", Identifier "i"))],
                    Some [Assignment ("result", BinaryOp (Identifier "result", "-", Identifier "i"))]
                )
            ]);
            ReturnStatement (Some (Identifier "result"))
        ]);
        Expression (FunctionCall ("complexFunction", [NumberLiteral 10.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret function returning different types`` () =
    let program = [
        FunctionDef ("getNumber", [], [ReturnStatement (Some (NumberLiteral 42.0))]);
        FunctionDef ("getString", [], [ReturnStatement (Some (StringLiteral "hello"))]);
        FunctionDef ("getBoolean", [], [ReturnStatement (Some (BooleanLiteral true))]);
        Expression (FunctionCall ("getNumber", []));
        Expression (FunctionCall ("getString", []));
        Expression (FunctionCall ("getBoolean", []))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret error handling - undefined function`` () =
    let program = [
        Expression (FunctionCall ("undefinedFunction", []))
    ]
    let result = interpret program
    
    match result with
    | Error (UndefinedFunction _) -> ()
    | _ -> failwith "Expected undefined function error"

[<Fact>]
let ``interpret error handling - wrong number of arguments`` () =
    let program = [
        Expression (FunctionCall ("abs", [NumberLiteral 1.0; NumberLiteral 2.0]))
    ]
    let result = interpret program
    
    match result with
    | Error (InvalidArguments _) -> ()
    | _ -> failwith "Expected invalid arguments error"

[<Fact>]
let ``interpret error handling - type mismatch`` () =
    let program = [
        Expression (BinaryOp (StringLiteral "hello", "+", NumberLiteral 42.0))
    ]
    let result = interpret program
    
    match result with
    | Error (TypeError _) -> ()
    | _ -> failwith "Expected type error"

[<Fact>]
let ``interpret error handling - invalid operation`` () =
    let program = [
        Expression (BinaryOp (StringLiteral "hello", "*", StringLiteral "world"))
    ]
    let result = interpret program
    
    match result with
    | Error (InvalidOperation _) -> ()
    | _ -> failwith "Expected invalid operation error"

[<Fact>]
let ``interpret comparison operations`` () =
    let program = [
        Expression (BinaryOp (NumberLiteral 5.0, "==", NumberLiteral 5.0));
        Expression (BinaryOp (NumberLiteral 5.0, "!=", NumberLiteral 3.0));
        Expression (BinaryOp (NumberLiteral 5.0, "<", NumberLiteral 10.0));
        Expression (BinaryOp (NumberLiteral 10.0, ">", NumberLiteral 5.0));
        Expression (BinaryOp (NumberLiteral 5.0, "<=", NumberLiteral 5.0));
        Expression (BinaryOp (NumberLiteral 5.0, ">=", NumberLiteral 5.0))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret string comparisons`` () =
    let program = [
        Expression (BinaryOp (StringLiteral "hello", "==", StringLiteral "hello"));
        Expression (BinaryOp (StringLiteral "hello", "!=", StringLiteral "world"));
        Expression (BinaryOp (StringLiteral "apple", "<", StringLiteral "banana"));
        Expression (BinaryOp (StringLiteral "zebra", ">", StringLiteral "apple"))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret boolean comparisons`` () =
    let program = [
        Expression (BinaryOp (BooleanLiteral true, "==", BooleanLiteral true));
        Expression (BinaryOp (BooleanLiteral true, "!=", BooleanLiteral false));
        Expression (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false));
        Expression (BinaryOp (BooleanLiteral true, "||", BooleanLiteral false))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret variable reassignment`` () =
    let program = [
        VarDeclaration ("x", NumberLiteral 10.0);
        Assignment ("x", NumberLiteral 20.0);
        Assignment ("x", BinaryOp (Identifier "x", "+", NumberLiteral 5.0))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret early return from function`` () =
    let program = [
        FunctionDef ("earlyReturn", ["x"], [
            IfStatement (
                BinaryOp (Identifier "x", "<", NumberLiteral 0.0),
                [ReturnStatement (Some (NumberLiteral 0.0))],
                None
            );
            ReturnStatement (Some (Identifier "x"))
        ]);
        Expression (FunctionCall ("earlyReturn", [NumberLiteral -5.0]));
        Expression (FunctionCall ("earlyReturn", [NumberLiteral 5.0]))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err

[<Fact>]
let ``interpret function without explicit return`` () =
    let program = [
        VarDeclaration ("x", NumberLiteral 0.0);
        FunctionDef ("noReturn", [], [
            Assignment ("x", NumberLiteral 42.0)
        ]);
        Expression (FunctionCall ("noReturn", []))
    ]
    let result = interpret program
    
    match result with
    | Ok value -> value |> should equal None
    | Error err -> failwithf "Test failed: %A" err