module Teach.Interpreter

open Teach.Parser
open System.Collections.Generic

type Value =
    | Number of float
    | String of string
    | Boolean of bool
    | Unit
    | Function of string list * Statement list * Environment

type Environment = Dictionary<string, Value>

type RuntimeError =
    | UndefinedVariable of string
    | UndefinedFunction of string
    | InvalidOperation of string
    | TypeError of string
    | DivisionByZero

let builtinFunctions = Dictionary<string, Value list -> Value>()

let setupBuiltins () =
    builtinFunctions.["print"] <- fun args ->
        match args with
        | [String s] -> printfn "%s" s; Unit
        | [Number n] -> printfn "%g" n; Unit
        | [Boolean b] -> printfn "%b" b; Unit
        | [] -> printfn ""; Unit
        | _ -> failwith "print: invalid arguments"
    
    builtinFunctions.["input"] <- fun args ->
        match args with
        | [String prompt] -> 
            printf "%s" prompt
            String (System.Console.ReadLine())
        | [] -> 
            String (System.Console.ReadLine())
        | _ -> failwith "input: invalid arguments"

let rec evaluateExpression (env: Environment) (expr: Expression) : Result<Value, RuntimeError> =
    match expr with
    | NumberLiteral n -> Ok (Number n)
    | StringLiteral s -> Ok (String s)
    | BooleanLiteral b -> Ok (Boolean b)
    | Identifier name ->
        if env.ContainsKey(name) then
            Ok env.[name]
        else
            Error (UndefinedVariable name)
    | BinaryOp (left, op, right) ->
        match evaluateExpression env left, evaluateExpression env right with
        | Ok (Number l), Ok (Number r) ->
            match op with
            | "+" -> Ok (Number (l + r))
            | "-" -> Ok (Number (l - r))
            | "*" -> Ok (Number (l * r))
            | "/" -> 
                if r = 0.0 then Error DivisionByZero
                else Ok (Number (l / r))
            | "==" -> Ok (Boolean (l = r))
            | "!=" -> Ok (Boolean (l <> r))
            | "<" -> Ok (Boolean (l < r))
            | ">" -> Ok (Boolean (l > r))
            | "<=" -> Ok (Boolean (l <= r))
            | ">=" -> Ok (Boolean (l >= r))
            | _ -> Error (InvalidOperation op)
        | Ok (String l), Ok (String r) ->
            match op with
            | "+" -> Ok (String (l + r))
            | "==" -> Ok (Boolean (l = r))
            | "!=" -> Ok (Boolean (l <> r))
            | _ -> Error (InvalidOperation op)
        | Ok (Boolean l), Ok (Boolean r) ->
            match op with
            | "&&" -> Ok (Boolean (l && r))
            | "||" -> Ok (Boolean (l || r))
            | "==" -> Ok (Boolean (l = r))
            | "!=" -> Ok (Boolean (l <> r))
            | _ -> Error (InvalidOperation op)
        | Error err, _ -> Error err
        | _, Error err -> Error err
        | _ -> Error (TypeError "Binary operation type mismatch")
    | UnaryOp (op, expr) ->
        match evaluateExpression env expr with
        | Ok (Number n) ->
            match op with
            | "-" -> Ok (Number (-n))
            | _ -> Error (InvalidOperation op)
        | Ok (Boolean b) ->
            match op with
            | "!" -> Ok (Boolean (not b))
            | _ -> Error (InvalidOperation op)
        | Error err -> Error err
        | _ -> Error (TypeError "Unary operation type mismatch")
    | FunctionCall (name, args) ->
        if builtinFunctions.ContainsKey(name) then
            match args |> List.map (evaluateExpression env) with
            | argResults when List.forall (function Ok _ -> true | _ -> false) argResults ->
                let values = argResults |> List.map (function Ok v -> v | _ -> failwith "unreachable")
                try
                    Ok (builtinFunctions.[name] values)
                with
                | ex -> Error (InvalidOperation ex.Message)
            | _ -> Error (InvalidOperation "Function call argument evaluation failed")
        elif env.ContainsKey(name) then
            match env.[name] with
            | Function (params, body, closureEnv) ->
                match args |> List.map (evaluateExpression env) with
                | argResults when List.forall (function Ok _ -> true | _ -> false) argResults ->
                    let values = argResults |> List.map (function Ok v -> v | _ -> failwith "unreachable")
                    if List.length params = List.length values then
                        let functionEnv = Dictionary<string, Value>()
                        for kvp in closureEnv do
                            functionEnv.[kvp.Key] <- kvp.Value
                        List.iter2 (fun param value -> functionEnv.[param] <- value) params values
                        match executeStatements functionEnv body with
                        | Ok (Some returnValue) -> Ok returnValue
                        | Ok None -> Ok Unit
                        | Error err -> Error err
                    else
                        Error (InvalidOperation (sprintf "Function %s expects %d arguments but got %d" name (List.length params) (List.length values)))
                | _ -> Error (InvalidOperation "Function call argument evaluation failed")
            | _ -> Error (TypeError (sprintf "%s is not a function" name))
        else
            Error (UndefinedFunction name)

let rec executeStatement (env: Environment) (stmt: Statement) : Result<Value option, RuntimeError> =
    match stmt with
    | Expression expr ->
        match evaluateExpression env expr with
        | Ok value -> Ok None
        | Error err -> Error err
    | Assignment (name, expr) ->
        match evaluateExpression env expr with
        | Ok value ->
            env.[name] <- value
            Ok None
        | Error err -> Error err
    | FunctionDef (name, params, body) ->
        let functionValue = Function (params, body, env)
        env.[name] <- functionValue
        Ok None
    | IfStatement (condition, thenStmts, elseStmts) ->
        match evaluateExpression env condition with
        | Ok (Boolean true) ->
            executeStatements env thenStmts
        | Ok (Boolean false) ->
            match elseStmts with
            | Some stmts -> executeStatements env stmts
            | None -> Ok None
        | Ok _ -> Error (TypeError "If condition must be boolean")
        | Error err -> Error err
    | WhileStatement (condition, body) ->
        let rec loop () =
            match evaluateExpression env condition with
            | Ok (Boolean true) ->
                match executeStatements env body with
                | Ok None -> loop ()
                | Ok (Some value) -> Ok (Some value)
                | Error err -> Error err
            | Ok (Boolean false) -> Ok None
            | Ok _ -> Error (TypeError "While condition must be boolean")
            | Error err -> Error err
        loop ()
    | ReturnStatement exprOpt ->
        match exprOpt with
        | Some expr ->
            match evaluateExpression env expr with
            | Ok value -> Ok (Some value)
            | Error err -> Error err
        | None -> Ok (Some Unit)
    | Block stmts ->
        let blockEnv = Dictionary<string, Value>()
        for kvp in env do
            blockEnv.[kvp.Key] <- kvp.Value
        executeStatements blockEnv stmts

and executeStatements (env: Environment) (stmts: Statement list) : Result<Value option, RuntimeError> =
    let rec loop stmts =
        match stmts with
        | [] -> Ok None
        | stmt :: rest ->
            match executeStatement env stmt with
            | Ok None -> loop rest
            | Ok (Some value) -> Ok (Some value)
            | Error err -> Error err
    loop stmts

let interpret (program: Program) : Result<Value option, RuntimeError> =
    setupBuiltins ()
    let env = Environment()
    executeStatements env program
