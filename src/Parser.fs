namespace Teach

open System
open System.Collections.Generic

type ParseError =
    | UnexpectedToken of Token * int
    | UnexpectedEndOfInput
    | InvalidExpression of string
    | InvalidStatement of string

type Expression =
    | NumberLiteral of float
    | StringLiteral of string
    | BooleanLiteral of bool
    | Identifier of string
    | BinaryOp of Expression * string * Expression
    | UnaryOp of string * Expression
    | FunctionCall of string * Expression list

type Statement =
    | Expression of Expression
    | Assignment of string * Expression
    | LetDeclaration of string * Expression
    | VarDeclaration of string * Expression
    | FunctionDef of string * string list * Statement list
    | IfStatement of Expression * Statement list * Statement list option
    | WhileStatement of Expression * Statement list
    | ForStatement of Statement option * Expression option * Statement option * Statement list
    | ReturnStatement of Expression option
    | Block of Statement list

type Program = Statement list

module Parser =
    let rec parse (tokens: Token list) : Result<Program, ParseError> =
        let rec parseStatements (tokens: Token list) (acc: Statement list) : Result<Program * Token list, ParseError> =
            match tokens with
            | EOF :: _ -> Ok(List.rev acc, tokens)
            | [] -> Ok(List.rev acc, tokens)
            | _ ->
                match parseStatement tokens with
                | Ok(stmt, remaining) -> parseStatements remaining (stmt :: acc)
                | Error err -> Error err

        match parseStatements tokens [] with
        | Ok(program, _) -> Ok program
        | Error err -> Error err

    and parseStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Keyword "function" :: rest -> parseFunctionDef rest
        | Keyword "if" :: rest -> parseIfStatement rest
        | Keyword "while" :: rest -> parseWhileStatement rest
        | Keyword "for" :: rest -> parseForStatement rest
        | Keyword "return" :: rest -> parseReturnStatement rest
        | Keyword "let" :: rest -> parseLetDeclaration rest
        | Keyword "var" :: rest -> parseVarDeclaration rest
        | LeftBrace :: rest -> parseBlock rest
        | Token.Identifier name :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(Assignment(name, expr), rest)
                | _ -> Ok(Assignment(name, expr), remaining)
            | Error err -> Error err
        | _ ->
            match parseExpression tokens with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(Expression expr, rest)
                | _ -> Ok(Expression expr, remaining)
            | Error err -> Error err

    and parseBlock (tokens: Token list) : Result<Statement * Token list, ParseError> =
        let rec parseBlockStatements (tokens: Token list) (acc: Statement list) : Result<Statement list * Token list, ParseError> =
            match tokens with
            | RightBrace :: rest -> Ok(List.rev acc, rest)
            | EOF :: _ -> Error UnexpectedEndOfInput
            | [] -> Error UnexpectedEndOfInput
            | _ ->
                match parseStatement tokens with
                | Ok(stmt, remaining) -> parseBlockStatements remaining (stmt :: acc)
                | Error err -> Error err

        match parseBlockStatements tokens [] with
        | Ok(statements, remaining) -> Ok(Block statements, remaining)
        | Error err -> Error err

    and parseFunctionDef (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Token.Identifier name :: LeftParen :: rest ->
            let rec parseParameters (tokens: Token list) (acc: string list) : Result<string list * Token list, ParseError> =
                match tokens with
                | RightParen :: rest -> Ok(List.rev acc, rest)
                | Token.Identifier param :: Comma :: rest -> parseParameters rest (param :: acc)
                | Token.Identifier param :: RightParen :: rest -> Ok(List.rev (param :: acc), rest)
                | _ -> Error(UnexpectedToken(List.head tokens, 0))

            match parseParameters rest [] with
            | Ok(params, remaining) ->
                match parseStatement remaining with
                | Ok(body, remaining) -> Ok(FunctionDef(name, params, [ body ]), remaining)
                | Error err -> Error err
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseIfStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | LeftParen :: rest ->
            match parseExpression rest with
            | Ok(condition, RightParen :: rest) ->
                match parseStatement rest with
                | Ok(thenStmt, remaining) ->
                    match remaining with
                    | Keyword "else" :: rest ->
                        match parseStatement rest with
                        | Ok(elseStmt, remaining) -> Ok(IfStatement(condition, [ thenStmt ], Some [ elseStmt ]), remaining)
                        | Error err -> Error err
                    | _ -> Ok(IfStatement(condition, [ thenStmt ], None), remaining)
                | Error err -> Error err
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseWhileStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | LeftParen :: rest ->
            match parseExpression rest with
            | Ok(condition, RightParen :: rest) ->
                match parseStatement rest with
                | Ok(bodyStmt, remaining) -> Ok(WhileStatement(condition, [ bodyStmt ]), remaining)
                | Error err -> Error err
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseForStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | LeftParen :: rest ->
            // Parse init statement (optional)
            let (initStmt, afterInit) = 
                match rest with
                | Semicolon :: remaining -> (None, remaining)
                | _ -> 
                    match parseStatement rest with
                    | Ok(stmt, remaining) -> (Some stmt, remaining)
                    | Error err -> (None, rest) // Continue parsing even if init fails
                    
            // Parse condition (optional)
            let (conditionExpr, afterCondition) = 
                match afterInit with
                | Semicolon :: remaining -> (None, remaining)
                | _ -> 
                    match parseExpression afterInit with
                    | Ok(expr, Semicolon :: remaining) -> (Some expr, remaining)
                    | Ok(expr, remaining) -> (Some expr, remaining)
                    | Error err -> (None, afterInit)
                    
            // Parse increment statement (optional)
            let (incrementStmt, afterIncrement) = 
                match afterCondition with
                | RightParen :: remaining -> (None, remaining)
                | _ -> 
                    match parseStatement afterCondition with
                    | Ok(stmt, RightParen :: remaining) -> (Some stmt, remaining)
                    | Ok(stmt, remaining) -> (Some stmt, remaining)
                    | Error err -> (None, afterCondition)
                    
            // Parse body
            match parseStatement afterIncrement with
            | Ok(bodyStmt, remaining) -> Ok(ForStatement(initStmt, conditionExpr, incrementStmt, [ bodyStmt ]), remaining)
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseReturnStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Semicolon :: rest -> Ok(ReturnStatement None, rest)
        | _ ->
            match parseExpression tokens with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(ReturnStatement(Some expr), rest)
                | _ -> Ok(ReturnStatement(Some expr), remaining)
            | Error err -> Error err

    and parseLetDeclaration (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Token.Identifier name :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(LetDeclaration(name, expr), rest)
                | _ -> Ok(LetDeclaration(name, expr), remaining)
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseVarDeclaration (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Token.Identifier name :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(VarDeclaration(name, expr), rest)
                | _ -> Ok(VarDeclaration(name, expr), remaining)
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
        parseLogicalOr tokens

    and parseLogicalOr (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseLogicalOrRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "||" :: rest ->
                match parseLogicalAnd rest with
                | Ok(right, remaining) -> parseLogicalOrRest (BinaryOp(left, "||", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseLogicalAnd tokens with
        | Ok(left, remaining) -> parseLogicalOrRest left remaining
        | Error err -> Error err

    and parseLogicalAnd (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseLogicalAndRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "&&" :: rest ->
                match parseEquality rest with
                | Ok(right, remaining) -> parseLogicalAndRest (BinaryOp(left, "&&", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseEquality tokens with
        | Ok(left, remaining) -> parseLogicalAndRest left remaining
        | Error err -> Error err

    and parseEquality (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseEqualityRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "==" :: rest ->
                match parseComparison rest with
                | Ok(right, remaining) -> parseEqualityRest (BinaryOp(left, "==", right)) remaining
                | Error err -> Error err
            | Operator "!=" :: rest ->
                match parseComparison rest with
                | Ok(right, remaining) -> parseEqualityRest (BinaryOp(left, "!=", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseComparison tokens with
        | Ok(left, remaining) -> parseEqualityRest left remaining
        | Error err -> Error err

    and parseComparison (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseComparisonRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "<" :: rest ->
                match parseAddition rest with
                | Ok(right, remaining) -> parseComparisonRest (BinaryOp(left, "<", right)) remaining
                | Error err -> Error err
            | Operator ">" :: rest ->
                match parseAddition rest with
                | Ok(right, remaining) -> parseComparisonRest (BinaryOp(left, ">", right)) remaining
                | Error err -> Error err
            | Operator "<=" :: rest ->
                match parseAddition rest with
                | Ok(right, remaining) -> parseComparisonRest (BinaryOp(left, "<=", right)) remaining
                | Error err -> Error err
            | Operator ">=" :: rest ->
                match parseAddition rest with
                | Ok(right, remaining) -> parseComparisonRest (BinaryOp(left, ">=", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseAddition tokens with
        | Ok(left, remaining) -> parseComparisonRest left remaining
        | Error err -> Error err

    and parseAddition (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseAdditionRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "+" :: rest ->
                match parseMultiplication rest with
                | Ok(right, remaining) -> parseAdditionRest (BinaryOp(left, "+", right)) remaining
                | Error err -> Error err
            | Operator "-" :: rest ->
                match parseMultiplication rest with
                | Ok(right, remaining) -> parseAdditionRest (BinaryOp(left, "-", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseMultiplication tokens with
        | Ok(left, remaining) -> parseAdditionRest left remaining
        | Error err -> Error err

    and parseMultiplication (tokens: Token list) : Result<Expression * Token list, ParseError> =
        let rec parseMultiplicationRest (left: Expression) (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match tokens with
            | Operator "*" :: rest ->
                match parseUnary rest with
                | Ok(right, remaining) -> parseMultiplicationRest (BinaryOp(left, "*", right)) remaining
                | Error err -> Error err
            | Operator "/" :: rest ->
                match parseUnary rest with
                | Ok(right, remaining) -> parseMultiplicationRest (BinaryOp(left, "/", right)) remaining
                | Error err -> Error err
            | _ -> Ok(left, tokens)

        match parseUnary tokens with
        | Ok(left, remaining) -> parseMultiplicationRest left remaining
        | Error err -> Error err

    and parseUnary (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match tokens with
        | Operator "!" :: rest ->
            match parseUnary rest with
            | Ok(expr, remaining) -> Ok(UnaryOp("!", expr), remaining)
            | Error err -> Error err
        | Operator "-" :: rest ->
            match parseUnary rest with
            | Ok(expr, remaining) -> Ok(UnaryOp("-", expr), remaining)
            | Error err -> Error err
        | _ -> parsePrimary tokens

    and parsePrimary (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match tokens with
        | Number n :: rest -> Ok(NumberLiteral n, rest)
        | String s :: rest -> Ok(StringLiteral s, rest)
        | Keyword "true" :: rest -> Ok(BooleanLiteral true, rest)
        | Keyword "false" :: rest -> Ok(BooleanLiteral false, rest)
        | Token.Identifier name :: LeftParen :: rest ->
            let rec parseArguments (tokens: Token list) (acc: Expression list) : Result<Expression list * Token list, ParseError> =
                match tokens with
                | RightParen :: rest -> Ok(List.rev acc, rest)
                | _ ->
                    match parseExpression tokens with
                    | Ok(expr, Comma :: rest) -> parseArguments rest (expr :: acc)
                    | Ok(expr, RightParen :: rest) -> Ok(List.rev (expr :: acc), rest)
                    | Ok(expr, remaining) -> Ok(List.rev (expr :: acc), remaining)
                    | Error err -> Error err

            match parseArguments rest [] with
            | Ok(args, remaining) -> Ok(FunctionCall(name, args), remaining)
            | Error err -> Error err
        | Token.Identifier name :: rest -> Ok(Identifier name, rest)
        | LeftParen :: rest ->
            match parseExpression rest with
            | Ok(expr, RightParen :: rest) -> Ok(expr, rest)
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err
        | token :: _ -> Error(UnexpectedToken(token, 0))
        | [] -> Error UnexpectedEndOfInput
