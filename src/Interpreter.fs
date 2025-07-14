module Teach.Interpreter

open Teach.Parser
open System.Collections.Generic

type Value =
    | Number of float
    | String of string
    | Boolean of bool
    | Unit
    | Function of string list * Statement list * Environment
    | Array of Value list

and Environment = Dictionary<string, Value>

type RuntimeError =
    | UndefinedVariable of string * string option // variable name, suggestion
    | UndefinedFunction of string * string option // function name, suggestion
    | InvalidOperation of string
    | TypeError of string
    | DivisionByZero
    | InvalidArguments of string * string // function name, explanation
    | IndexOutOfRange of string // explanation
    | InvalidNumberFormat of string // explanation

let builtinFunctions =
    Dictionary<string, Value list -> Result<Value, RuntimeError>>()

let setupBuiltins () =
    builtinFunctions.["print"] <-
        fun args ->
            match args with
            | [ String s ] ->
                printfn "%s" s
                Ok Unit
            | [ Number n ] ->
                printfn "%g" n
                Ok Unit
            | [ Boolean b ] ->
                printfn "%b" b
                Ok Unit
            | [ Array elements ] ->
                let formatValue = function
                    | Number n -> string n
                    | String s -> sprintf "\"%s\"" s
                    | Boolean b -> string b
                    | Unit -> "()"
                    | Function _ -> "<function>"
                    | Array _ -> "<array>"
                let elementsStr = elements |> List.map formatValue |> String.concat ", "
                printfn "[%s]" elementsStr
                Ok Unit
            | [] ->
                printfn ""
                Ok Unit
            | _ ->
                Error(
                    InvalidArguments(
                        "print",
                        "The print function can take 0 or 1 argument (text, number, boolean, or array). Try: print(\"Hello\") or print([1, 2, 3])"
                    )
                )

    builtinFunctions.["input"] <-
        fun args ->
            match args with
            | [ String prompt ] ->
                printf "%s" prompt
                Ok(String(System.Console.ReadLine()))
            | [] -> Ok(String(System.Console.ReadLine()))
            | _ ->
                Error(
                    InvalidArguments(
                        "input",
                        "The input function can take 0 or 1 argument (prompt text). Try: input() or input(\"Enter name: \")"
                    )
                )

    // Mathematical functions
    builtinFunctions.["abs"] <-
        fun args ->
            match args with
            | [ Number n ] -> Ok(Number(abs n))
            | _ -> Error(InvalidArguments("abs", "The abs function needs exactly one number. Try: abs(-5) to get 5"))

    builtinFunctions.["min"] <-
        fun args ->
            match args with
            | [ Number a; Number b ] -> Ok(Number(min a b))
            | _ ->
                Error(
                    InvalidArguments(
                        "min",
                        "The min function needs exactly two numbers. Try: min(5, 3) to get the smaller number"
                    )
                )

    builtinFunctions.["max"] <-
        fun args ->
            match args with
            | [ Number a; Number b ] -> Ok(Number(max a b))
            | _ ->
                Error(
                    InvalidArguments(
                        "max",
                        "The max function needs exactly two numbers. Try: max(5, 3) to get the larger number"
                    )
                )

    builtinFunctions.["sqrt"] <-
        fun args ->
            match args with
            | [ Number n ] when n >= 0.0 -> Ok(Number(sqrt n))
            | [ Number _ ] ->
                Error(
                    InvalidArguments(
                        "sqrt",
                        "The sqrt function needs a non-negative number. You can't take the square root of a negative number!"
                    )
                )
            | _ -> Error(InvalidArguments("sqrt", "The sqrt function needs exactly one number. Try: sqrt(9) to get 3"))

    builtinFunctions.["pow"] <-
        fun args ->
            match args with
            | [ Number base_; Number exp ] -> Ok(Number(base_ ** exp))
            | _ ->
                Error(
                    InvalidArguments(
                        "pow",
                        "The pow function needs exactly two numbers (base and exponent). Try: pow(2, 3) to get 8"
                    )
                )

    builtinFunctions.["floor"] <-
        fun args ->
            match args with
            | [ Number n ] -> Ok(Number(System.Math.Floor n))
            | _ ->
                Error(
                    InvalidArguments(
                        "floor",
                        "The floor function needs exactly one number. Try: floor(3.14) to get 3"
                    )
                )

    builtinFunctions.["ceil"] <-
        fun args ->
            match args with
            | [ Number n ] -> Ok(Number(System.Math.Ceiling n))
            | _ ->
                Error(
                    InvalidArguments(
                        "ceil",
                        "The ceil function needs exactly one number. Try: ceil(3.14) to get 4"
                    )
                )

    builtinFunctions.["round"] <-
        fun args ->
            match args with
            | [ Number n ] -> Ok(Number(System.Math.Round n))
            | _ ->
                Error(
                    InvalidArguments(
                        "round",
                        "The round function needs exactly one number. Try: round(3.14) to get 3"
                    )
                )

    // String functions
    builtinFunctions.["length"] <-
        fun args ->
            match args with
            | [ String s ] -> Ok(Number(float s.Length))
            | _ ->
                Error(
                    InvalidArguments(
                        "length",
                        "The length function needs exactly one text string. Try: length(\"hello\") to get 5"
                    )
                )

    builtinFunctions.["substring"] <-
        fun args ->
            match args with
            | [ String s; Number start; Number len ] ->
                let startInt = int start
                let lenInt = int len

                if
                    startInt >= 0
                    && lenInt >= 0
                    && startInt < s.Length
                    && startInt + lenInt <= s.Length
                then
                    Ok(String(s.Substring(startInt, lenInt)))
                else
                    Error(
                        IndexOutOfRange(
                            sprintf
                                "substring: start position %d or length %d is out of bounds for string of length %d"
                                startInt
                                lenInt
                                s.Length
                        )
                    )
            | _ ->
                Error(
                    InvalidArguments(
                        "substring",
                        "The substring function needs a string, start position, and length. Try: substring(\"hello\", 1, 3) to get \"ell\""
                    )
                )

    builtinFunctions.["concat"] <-
        fun args ->
            match args with
            | [ String a; String b ] -> Ok(String(a + b))
            | _ ->
                Error(
                    InvalidArguments(
                        "concat",
                        "The concat function needs exactly two text strings. Try: concat(\"hello\", \" world\") to get \"hello world\""
                    )
                )

    builtinFunctions.["toUpper"] <-
        fun args ->
            match args with
            | [ String s ] -> Ok(String(s.ToUpper()))
            | _ ->
                Error(
                    InvalidArguments(
                        "toUpper",
                        "The toUpper function needs exactly one text string. Try: toUpper(\"hello\") to get \"HELLO\""
                    )
                )

    builtinFunctions.["toLower"] <-
        fun args ->
            match args with
            | [ String s ] -> Ok(String(s.ToLower()))
            | _ ->
                Error(
                    InvalidArguments(
                        "toLower",
                        "The toLower function needs exactly one text string. Try: toLower(\"HELLO\") to get \"hello\""
                    )
                )

    builtinFunctions.["contains"] <-
        fun args ->
            match args with
            | [ String s; String substring ] -> Ok(Boolean(s.Contains(substring)))
            | _ ->
                Error(
                    InvalidArguments(
                        "contains",
                        "The contains function needs exactly two text strings. Try: contains(\"hello world\", \"world\") to get true"
                    )
                )

    builtinFunctions.["startsWith"] <-
        fun args ->
            match args with
            | [ String s; String prefix ] -> Ok(Boolean(s.StartsWith(prefix)))
            | _ ->
                Error(
                    InvalidArguments(
                        "startsWith",
                        "The startsWith function needs exactly two text strings. Try: startsWith(\"hello\", \"he\") to get true"
                    )
                )

    builtinFunctions.["endsWith"] <-
        fun args ->
            match args with
            | [ String s; String suffix ] -> Ok(Boolean(s.EndsWith(suffix)))
            | _ ->
                Error(
                    InvalidArguments(
                        "endsWith",
                        "The endsWith function needs exactly two text strings. Try: endsWith(\"hello\", \"lo\") to get true"
                    )
                )

    // Type conversion functions
    builtinFunctions.["toString"] <-
        fun args ->
            match args with
            | [ Number n ] -> Ok(String(string n))
            | [ Boolean b ] -> Ok(String(string b))
            | [ String s ] -> Ok(String s)
            | [ Array elements ] ->
                let formatValue = function
                    | Number n -> string n
                    | String s -> sprintf "\"%s\"" s
                    | Boolean b -> string b
                    | Unit -> "()"
                    | Function _ -> "<function>"
                    | Array _ -> "<array>"
                let elementsStr = elements |> List.map formatValue |> String.concat ", "
                Ok(String(sprintf "[%s]" elementsStr))
            | _ ->
                Error(
                    InvalidArguments(
                        "toString",
                        "The toString function needs exactly one argument (number, boolean, string, or array). Try: toString([1, 2, 3]) to get \"[1, 2, 3]\""
                    )
                )

    builtinFunctions.["toNumber"] <-
        fun args ->
            match args with
            | [ String s ] ->
                match System.Double.TryParse(s) with
                | (true, n) -> Ok(Number n)
                | (false, _) ->
                    Error(
                        InvalidNumberFormat(
                            sprintf "toNumber: '%s' is not a valid number. Try something like \"42\" or \"3.14\"" s
                        )
                    )
            | [ Number n ] -> Ok(Number n)
            | _ ->
                Error(
                    InvalidArguments(
                        "toNumber",
                        "The toNumber function needs exactly one string or number. Try: toNumber(\"42\") to get 42"
                    )
                )

    builtinFunctions.["toBoolean"] <-
        fun args ->
            match args with
            | [ String s ] ->
                match s.ToLower() with
                | "true" -> Ok(Boolean true)
                | "false" -> Ok(Boolean false)
                | _ ->
                    Error(
                        InvalidArguments(
                            "toBoolean",
                            sprintf "toBoolean: '%s' is not a valid boolean. Use \"true\" or \"false\"" s
                        )
                    )
            | [ Number n ] -> Ok(Boolean(n <> 0.0))
            | [ Boolean b ] -> Ok(Boolean b)
            | _ ->
                Error(
                    InvalidArguments(
                        "toBoolean",
                        "The toBoolean function needs exactly one string, number, or boolean. Try: toBoolean(\"true\") or toBoolean(1)"
                    )
                )

    // Array functions
    builtinFunctions.["push"] <-
        fun args ->
            match args with
            | [ Array elements; value ] -> Ok(Array(elements @ [value]))
            | _ ->
                Error(
                    InvalidArguments(
                        "push",
                        "The push function needs an array and a value to add. Try: push([1, 2], 3) to get [1, 2, 3]"
                    )
                )

    builtinFunctions.["pop"] <-
        fun args ->
            match args with
            | [ Array elements ] ->
                match List.rev elements with
                | [] -> Error(InvalidOperation "Cannot pop from empty array")
                | last :: rest -> Ok(Array(List.rev rest))
            | _ ->
                Error(
                    InvalidArguments(
                        "pop",
                        "The pop function needs exactly one array. Try: pop([1, 2, 3]) to get [1, 2]"
                    )
                )

    builtinFunctions.["slice"] <-
        fun args ->
            match args with
            | [ Array elements; Number start; Number length ] ->
                let startInt = int start
                let lengthInt = int length
                let arrayLength = List.length elements
                
                if startInt >= 0 && startInt < arrayLength && lengthInt >= 0 && startInt + lengthInt <= arrayLength then
                    let sliced = elements |> List.skip startInt |> List.take lengthInt
                    Ok(Array(sliced))
                else
                    Error(
                        IndexOutOfRange(
                            sprintf "slice: start position %d or length %d is out of bounds for array of length %d" startInt lengthInt arrayLength
                        )
                    )
            | _ ->
                Error(
                    InvalidArguments(
                        "slice",
                        "The slice function needs an array, start position, and length. Try: slice([1, 2, 3, 4], 1, 2) to get [2, 3]"
                    )
                )

    builtinFunctions.["arrayLength"] <-
        fun args ->
            match args with
            | [ Array elements ] -> Ok(Number(float (List.length elements)))
            | _ ->
                Error(
                    InvalidArguments(
                        "arrayLength",
                        "The arrayLength function needs exactly one array. Try: arrayLength([1, 2, 3]) to get 3"
                    )
                )

let rec evaluateExpression (env: Environment) (expr: Expression) : Result<Value, RuntimeError> =
    match expr with
    | NumberLiteral n -> Ok(Number n)
    | StringLiteral s -> Ok(String s)
    | BooleanLiteral b -> Ok(Boolean b)
    | Identifier name ->
        if env.ContainsKey(name) then
            Ok env.[name]
        else
            Error(UndefinedVariable(name, None))
    | BinaryOp(left, op, right) ->
        match evaluateExpression env left, evaluateExpression env right with
        | Ok(Number l), Ok(Number r) ->
            match op with
            | "+" -> Ok(Number(l + r))
            | "-" -> Ok(Number(l - r))
            | "*" -> Ok(Number(l * r))
            | "/" -> if r = 0.0 then Error DivisionByZero else Ok(Number(l / r))
            | "%" -> if r = 0.0 then Error DivisionByZero else Ok(Number(l % r))
            | "==" -> Ok(Boolean(l = r))
            | "!=" -> Ok(Boolean(l <> r))
            | "<" -> Ok(Boolean(l < r))
            | ">" -> Ok(Boolean(l > r))
            | "<=" -> Ok(Boolean(l <= r))
            | ">=" -> Ok(Boolean(l >= r))
            | _ -> Error(InvalidOperation op)
        | Ok(String l), Ok(String r) ->
            match op with
            | "+" -> Ok(String(l + r))
            | "==" -> Ok(Boolean(l = r))
            | "!=" -> Ok(Boolean(l <> r))
            | "<" -> Ok(Boolean(l < r))
            | ">" -> Ok(Boolean(l > r))
            | "<=" -> Ok(Boolean(l <= r))
            | ">=" -> Ok(Boolean(l >= r))
            | _ -> Error(InvalidOperation op)
        | Ok(Boolean l), Ok(Boolean r) ->
            match op with
            | "&&" -> Ok(Boolean(l && r))
            | "||" -> Ok(Boolean(l || r))
            | "==" -> Ok(Boolean(l = r))
            | "!=" -> Ok(Boolean(l <> r))
            | _ -> Error(InvalidOperation op)
        | Error err, _ -> Error err
        | _, Error err -> Error err
        | _ -> Error(TypeError "Binary operation type mismatch")
    | UnaryOp(op, expr) ->
        match evaluateExpression env expr with
        | Ok(Number n) ->
            match op with
            | "-" -> Ok(Number(-n))
            | _ -> Error(InvalidOperation op)
        | Ok(Boolean b) ->
            match op with
            | "!" -> Ok(Boolean(not b))
            | _ -> Error(InvalidOperation op)
        | Error err -> Error err
        | _ -> Error(TypeError "Unary operation type mismatch")
    | ArrayLiteral elements ->
        let rec evaluateElements acc remaining =
            match remaining with
            | [] -> Ok(List.rev acc)
            | elem :: rest ->
                match evaluateExpression env elem with
                | Ok value -> evaluateElements (value :: acc) rest
                | Error err -> Error err
        
        match evaluateElements [] elements with
        | Ok values -> Ok(Array(values))
        | Error err -> Error err
    | ArrayIndex(arrayExpr, indexExpr) ->
        match evaluateExpression env arrayExpr, evaluateExpression env indexExpr with
        | Ok(Array elements), Ok(Number index) ->
            let idx = int index
            if idx >= 0 && idx < List.length elements then
                Ok(List.item idx elements)
            else
                Error(IndexOutOfRange(sprintf "Array index %d is out of bounds for array of length %d" idx (List.length elements)))
        | Ok(Array _), Ok(_) -> Error(TypeError "Array index must be a number")
        | Ok(_), Ok(_) -> Error(TypeError "Only arrays can be indexed")
        | Error err, _ -> Error err
        | _, Error err -> Error err
    | FunctionCall(name, args) ->
        if builtinFunctions.ContainsKey(name) then
            match args |> List.map (evaluateExpression env) with
            | argResults when
                List.forall
                    (function
                    | Ok _ -> true
                    | _ -> false)
                    argResults
                ->
                let values =
                    argResults
                    |> List.map (function
                        | Ok v -> v
                        | Error _ -> Number 0.0)

                builtinFunctions.[name] values
            | argResults ->
                // Find the first error and return it instead of generic message
                match argResults |> List.tryFind (function | Error _ -> true | _ -> false) with
                | Some (Error err) -> Error err
                | _ -> Error(InvalidOperation "Function call argument evaluation failed")
        elif env.ContainsKey(name) then
            match env.[name] with
            | Function(ps, body, closureEnv) ->
                match args |> List.map (evaluateExpression env) with
                | argResults when
                    List.forall
                        (function
                        | Ok _ -> true
                        | _ -> false)
                        argResults
                    ->
                    let values =
                        argResults
                        |> List.map (function
                            | Ok v -> v
                            | Error _ -> Number 0.0) // This should not be reachable due to check above

                    if List.length ps = List.length values then
                        let functionEnv = Dictionary<string, Value>()

                        for kvp in closureEnv do
                            functionEnv.[kvp.Key] <- kvp.Value

                        List.iter2 (fun param value -> functionEnv.[param] <- value) ps values

                        match executeStatements functionEnv body with
                        | Ok(Some returnValue) -> Ok returnValue
                        | Ok None -> Ok Unit
                        | Error err -> Error err
                    else
                        Error(
                            InvalidOperation(
                                sprintf
                                    "Function %s expects %d arguments but got %d"
                                    name
                                    (List.length ps)
                                    (List.length values)
                            )
                        )
                | argResults ->
                    // Find the first error and return it instead of generic message
                    match argResults |> List.tryFind (function | Error _ -> true | _ -> false) with
                    | Some (Error err) -> Error err
                    | _ -> Error(InvalidOperation "Function call argument evaluation failed")
            | _ -> Error(TypeError(sprintf "%s is not a function" name))
        else
            Error(UndefinedFunction(name, None))

and executeStatement (env: Environment) (stmt: Statement) : Result<Value option, RuntimeError> =
    match stmt with
    | Expression expr ->
        match evaluateExpression env expr with
        | Ok value -> Ok None
        | Error err -> Error err
    | Assignment(name, expr) ->
        match evaluateExpression env expr with
        | Ok value ->
            env.[name] <- value
            Ok None
        | Error err -> Error err
    | ArrayAssignment(arrayExpr, indexExpr, valueExpr) ->
        match arrayExpr with
        | Identifier name ->
            if env.ContainsKey(name) then
                match env.[name], evaluateExpression env indexExpr, evaluateExpression env valueExpr with
                | Array elements, Ok(Number index), Ok(value) ->
                    let idx = int index
                    if idx >= 0 && idx < List.length elements then
                        let newElements = List.mapi (fun i elem -> if i = idx then value else elem) elements
                        env.[name] <- Array(newElements)
                        Ok None
                    else
                        Error(IndexOutOfRange(sprintf "Array index %d is out of bounds for array of length %d" idx (List.length elements)))
                | Array _, Ok(_), Ok(_) -> Error(TypeError "Array index must be a number")
                | Array _, Error err, _ -> Error err
                | Array _, _, Error err -> Error err
                | _, _, _ -> Error(TypeError "Only arrays can be indexed for assignment")
            else
                Error(UndefinedVariable(name, None))
        | _ -> Error(InvalidOperation "Array assignment target must be a variable")
    | LetDeclaration(name, expr) ->
        match evaluateExpression env expr with
        | Ok value ->
            env.[name] <- value
            Ok None
        | Error err -> Error err
    | VarDeclaration(name, expr) ->
        match evaluateExpression env expr with
        | Ok value ->
            env.[name] <- value
            Ok None
        | Error err -> Error err
    | FunctionDef(name, ps, body) ->
        let functionValue = Function(ps, body, env)
        env.[name] <- functionValue
        Ok None
    | IfStatement(condition, thenStmts, elseStmts) ->
        match evaluateExpression env condition with
        | Ok(Boolean true) -> executeStatements env thenStmts
        | Ok(Boolean false) ->
            match elseStmts with
            | Some stmts -> executeStatements env stmts
            | None -> Ok None
        | Ok _ -> Error(TypeError "If condition must be boolean")
        | Error err -> Error err
    | WhileStatement(condition, body) ->
        let rec loop () =
            match evaluateExpression env condition with
            | Ok(Boolean true) ->
                match executeStatements env body with
                | Ok None -> loop ()
                | Ok(Some value) -> Ok(Some value)
                | Error err -> Error err
            | Ok(Boolean false) -> Ok None
            | Ok _ -> Error(TypeError "While condition must be boolean")
            | Error err -> Error err

        loop ()
    | ForStatement(var, startExpr, endExpr, body) ->
        match evaluateExpression env startExpr, evaluateExpression env endExpr with
        | Ok(Number start), Ok(Number end_) ->
            let rec loop current =
                if current <= end_ then
                    env.[var] <- Number current

                    match executeStatements env body with
                    | Ok None -> loop (current + 1.0)
                    | Ok(Some value) -> Ok(Some value)
                    | Error err -> Error err
                else
                    Ok None

            loop start
        | Ok(Number _), Ok _ -> Error(TypeError "For loop end value must be a number")
        | Ok _, Ok(Number _) -> Error(TypeError "For loop start value must be a number")
        | Ok _, Ok _ -> Error(TypeError "For loop start and end values must be numbers")
        | Error err, _ -> Error err
        | _, Error err -> Error err
    | ReturnStatement exprOpt ->
        match exprOpt with
        | Some expr ->
            match evaluateExpression env expr with
            | Ok value -> Ok(Some value)
            | Error err -> Error err
        | None -> Ok(Some Unit)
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
            | Ok(Some value) -> Ok(Some value)
            | Error err -> Error err

    loop stmts

let interpret (program: Program) : Result<Value option, RuntimeError> =
    setupBuiltins ()
    let env = Environment()
    executeStatements env program
