module Parser

open Lexer
open System

type ParseError =
    | UnexpectedToken of Token * int
    | UnexpectedEndOfInput
    | InvalidExpression of string
    | DuplicateParameter of string
    | InvalidStatement of string
    | InvalidFunctionDefinition of string

type Expression =
    | NumberLiteral of float
    | StringLiteral of string
    | BooleanLiteral of bool
    | Identifier of string
    | BinaryOp of Expression * string * Expression
    | UnaryOp of string * Expression
    | FunctionCall of string * Expression list

type Statement =
    | ExpressionStatement of Expression
    | LetDeclaration of string * Expression
    | VarDeclaration of string * Expression
    | FunctionDef of string * string list * Statement list
    | IfStatement of Expression * Statement list * Statement list option
    | WhileStatement of Expression * Statement list
    | ForStatement of string * Expression * Expression * Statement list
    | ReturnStatement of Expression option
    | Block of Statement list

module rec ParseHelpers =
    let rec parseProgram (tokens: Token list) : Result<Statement list, ParseError> =
        let rec parseStatements tokens acc =
            match tokens with
            | [] -> Ok(List.rev acc)
            | _ ->
                match parseStatement tokens with
                | Ok(stmt, remaining) -> parseStatements remaining (stmt :: acc)
                | Error err -> Error err

        parseStatements tokens []

    and parseStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | [] -> Error UnexpectedEndOfInput
        | LeftBrace :: rest ->
            match parseBlock rest with
            | Ok(block, remaining) -> Ok(Block block, remaining)
            | Error err -> Error err
        | _ ->
            match tokens with
            | Identifier id :: Operator "=" :: rest ->
                match parseExpression rest with
                | Ok(expr, remaining) ->
                    match remaining with
                    | Semicolon :: rest -> Ok(ExpressionStatement(BinaryOp(Identifier id, "=", expr)), rest)
                    | _ -> Ok(ExpressionStatement(BinaryOp(Identifier id, "=", expr)), remaining)
                | Error err -> Error err
            | Keyword "function" :: rest -> parseFunctionDef rest
            | Keyword "if" :: rest -> parseIfStatement rest
            | Keyword "while" :: rest -> parseWhileStatement rest
            | Keyword "for" :: rest -> parseForStatement rest
            | Keyword "return" :: rest -> parseReturnStatement rest
            | Keyword "let" :: rest -> parseLetDeclaration rest
            | Keyword "var" :: rest -> parseVarDeclaration rest
            | _ ->
                match parseExpression tokens with
                | Ok(expr, remaining) ->
                    match remaining with
                    | Semicolon :: rest -> Ok(ExpressionStatement expr, rest)
                    | _ -> Ok(ExpressionStatement expr, remaining)
                | Error err -> Error err

    and parseFunctionDef (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Identifier name :: LeftParen :: rest ->
            let rec parseParams tokens acc =
                match tokens with
                | RightParen :: rest -> Ok(List.rev acc, rest)
                | Identifier param :: Comma :: rest ->
                    if List.contains param acc then
                        Error(DuplicateParameter param)
                    else
                        parseParams rest (param :: acc)
                | Identifier param :: RightParen :: rest ->
                    if List.contains param acc then
                        Error(DuplicateParameter param)
                    else
                        Ok(List.rev (param :: acc), rest)
                | _ -> Error(UnexpectedToken(List.head tokens, 0))

            match parseParams rest [] with
            | Ok(params, remaining) ->
                match parseStatement remaining with
                | Ok(Block body, remaining) -> Ok(FunctionDef(name, params, body), remaining)
                | Ok(singleStmt, remaining) -> Ok(FunctionDef(name, params, [ singleStmt ]), remaining)
                | Error err -> Error err
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseIfStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | LeftParen :: rest ->
            match parseExpression rest with
            | Ok(condition, RightParen :: rest) ->
                match parseStatement rest with
                | Ok(Block thenBody, remaining) ->
                    match remaining with
                    | Keyword "else" :: rest ->
                        match parseStatement rest with
                        | Ok(Block elseBody, remaining) -> Ok(IfStatement(condition, thenBody, Some elseBody), remaining)
                        | Ok(singleStmt, remaining) -> Ok(IfStatement(condition, thenBody, Some [ singleStmt ]), remaining)
                        | Error err -> Error err
                    | _ -> Ok(IfStatement(condition, thenBody, None), remaining)
                | Ok(singleStmt, remaining) ->
                    match remaining with
                    | Keyword "else" :: rest ->
                        match parseStatement rest with
                        | Ok(Block elseBody, remaining) -> Ok(IfStatement(condition, [ singleStmt ], Some elseBody), remaining)
                        | Ok(singleStmt2, remaining) -> Ok(IfStatement(condition, [ singleStmt ], Some [ singleStmt2 ]), remaining)
                        | Error err -> Error err
                    | _ -> Ok(IfStatement(condition, [ singleStmt ], None), remaining)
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
                | Ok(Block body, remaining) -> Ok(WhileStatement(condition, body), remaining)
                | Ok(singleStmt, remaining) -> Ok(WhileStatement(condition, [ singleStmt ]), remaining)
                | Error err -> Error err
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseForStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | LeftParen :: Identifier var :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(startExpr, Semicolon :: rest) ->
                match parseExpression rest with
                | Ok(endExpr, RightParen :: rest) ->
                    match parseStatement rest with
                    | Ok(bodyStmt, remaining) -> Ok(ForStatement(var, startExpr, endExpr, [ bodyStmt ]), remaining)
                    | Error err -> Error err
                | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
                | Error err -> Error err
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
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
        | Identifier name :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(LetDeclaration(name, expr), rest)
                | _ -> Ok(LetDeclaration(name, expr), remaining)
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseVarDeclaration (tokens: Token list) : Result<Statement * Token list, ParseError> =
        match tokens with
        | Identifier name :: Operator "=" :: rest ->
            match parseExpression rest with
            | Ok(expr, remaining) ->
                match remaining with
                | Semicolon :: rest -> Ok(VarDeclaration(name, expr), rest)
                | _ -> Ok(VarDeclaration(name, expr), remaining)
            | Error err -> Error err
        | _ -> Error(UnexpectedToken(List.head tokens, 0))

    and parseBlock (tokens: Token list) : Result<Statement list * Token list, ParseError> =
        let rec parseStmts tokens acc =
            match tokens with
            | RightBrace :: rest -> Ok(List.rev acc, rest)
            | [] -> Error UnexpectedEndOfInput
            | _ ->
                match parseStatement tokens with
                | Ok(stmt, remaining) -> parseStmts remaining (stmt :: acc)
                | Error err -> Error err

        parseStmts tokens []

    and parseExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
        parseLogicalOr tokens

    and parseLogicalOr (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseLogicalAnd tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "||" :: rest ->
                    match parseLogicalAnd rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "||", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseLogicalAnd (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseEquality tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "&&" :: rest ->
                    match parseEquality rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "&&", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseEquality (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseComparison tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "==" :: rest ->
                    match parseComparison rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "==", right)) remaining
                    | Error err -> Error err
                | Operator "!=" :: rest ->
                    match parseComparison rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "!=", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseComparison (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseAddition tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "<" :: rest ->
                    match parseAddition rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "<", right)) remaining
                    | Error err -> Error err
                | Operator ">" :: rest ->
                    match parseAddition rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, ">", right)) remaining
                    | Error err -> Error err
                | Operator "<=" :: rest ->
                    match parseAddition rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "<=", right)) remaining
                    | Error err -> Error err
                | Operator ">=" :: rest ->
                    match parseAddition rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, ">=", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseAddition (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseMultiplication tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "+" :: rest ->
                    match parseMultiplication rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "+", right)) remaining
                    | Error err -> Error err
                | Operator "-" :: rest ->
                    match parseMultiplication rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "-", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseMultiplication (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match parseUnary tokens with
        | Ok(left, remaining) ->
            let rec parseRest left tokens =
                match tokens with
                | Operator "*" :: rest ->
                    match parseUnary rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "*", right)) remaining
                    | Error err -> Error err
                | Operator "/" :: rest ->
                    match parseUnary rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "/", right)) remaining
                    | Error err -> Error err
                | Operator "%" :: rest ->
                    match parseUnary rest with
                    | Ok(right, remaining) -> parseRest (BinaryOp(left, "%", right)) remaining
                    | Error err -> Error err
                | _ -> Ok(left, tokens)

            parseRest left remaining
        | Error err -> Error err

    and parseUnary (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match tokens with
        | Operator "-" :: rest ->
            match parseUnary rest with
            | Ok(expr, remaining) -> Ok(UnaryOp("-", expr), remaining)
            | Error err -> Error err
        | Operator "!" :: rest ->
            match parseUnary rest with
            | Ok(expr, remaining) -> Ok(UnaryOp("!", expr), remaining)
            | Error err -> Error err
        | _ -> parsePrimary tokens

    and parsePrimary (tokens: Token list) : Result<Expression * Token list, ParseError> =
        match tokens with
        | Number n :: rest -> Ok(NumberLiteral n, rest)
        | String s :: rest -> Ok(StringLiteral s, rest)
        | Keyword "true" :: rest -> Ok(BooleanLiteral true, rest)
        | Keyword "false" :: rest -> Ok(BooleanLiteral false, rest)
        | LeftParen :: rest ->
            match parseExpression rest with
            | Ok(expr, RightParen :: remaining) -> Ok(expr, remaining)
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err
        | Identifier id :: LeftParen :: rest ->
            let rec parseArgs tokens acc =
                match tokens with
                | RightParen :: rest -> Ok(List.rev acc, rest)
                | _ when List.isEmpty acc ->
                    match parseExpression tokens with
                    | Ok(expr, remaining) -> parseArgs remaining [ expr ]
                    | Error err -> Error err
                | Comma :: rest ->
                    match parseExpression rest with
                    | Ok(expr, remaining) -> parseArgs remaining (expr :: acc)
                    | Error err -> Error err
                | _ -> Error(UnexpectedToken(List.head tokens, 0))

            match parseArgs rest [] with
            | Ok(args, remaining) -> Ok(FunctionCall(id, args), remaining)
            | Error err -> Error err
        | Identifier id :: rest ->
            Ok(Identifier id, rest)
        | [] -> Error UnexpectedEndOfInput
        | token :: _ -> Error(UnexpectedToken(token, 0))

let parseProgram = ParseHelpers.parseProgram
let parseExpression = ParseHelpers.parseExpression
let parseStatement = ParseHelpers.parseStatement
