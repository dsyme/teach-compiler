module Teach.Parser

open Teach.Lexer

type Expression =
    | NumberLiteral of float
    | StringLiteral of string
    | BooleanLiteral of bool
    | Identifier of string
    | BinaryOp of Expression * string * Expression
    | UnaryOp of string * Expression
    | FunctionCall of string * Expression list
    | ArrayLiteral of Expression list
    | ArrayIndex of Expression * Expression

type Statement =
    | Expression of Expression
    | Assignment of string * Expression
    | ArrayAssignment of Expression * Expression * Expression
    | LetDeclaration of string * Expression
    | VarDeclaration of string * Expression
    | FunctionDef of string * string list * Statement list
    | IfStatement of Expression * Statement list * Statement list option
    | WhileStatement of Expression * Statement list
    | ForStatement of string * Expression * Expression * Statement list
    | ReturnStatement of Expression option
    | Block of Statement list

type Program = Statement list

type ParseError =
    | UnexpectedToken of Token * int
    | UnexpectedEndOfFile
    | InvalidExpression of string

let parse (tokens: Token list) : Result<Program, ParseError> =
    let rec parseTokens (tokens: Token list) (index: int) : Result<Program * Token list, ParseError> =
        let rec skipCommentsAndNewlines (tokens: Token list) =
            match tokens with
            | Comment _ :: rest -> skipCommentsAndNewlines rest
            | Newline :: rest -> skipCommentsAndNewlines rest
            | _ -> tokens
        
        let rec parseStatements (tokens: Token list) (acc: Statement list) =
            match tokens with
            | EOF :: _ -> Ok(List.rev acc, tokens)
            | RightBrace :: _ -> Ok(List.rev acc, tokens)
            | Newline :: rest -> parseStatements rest acc
            | Comment _ :: rest -> parseStatements rest acc
            | _ ->
                match parseStatement tokens with
                | Ok(stmt, remaining) -> parseStatements remaining (stmt :: acc)
                | Error err -> Error err

        and parseStatement (tokens: Token list) : Result<Statement * Token list, ParseError> =
            match tokens with
            | Comment _ :: rest -> parseStatement rest
            | Keyword "function" :: rest -> parseFunctionDef rest
            | Keyword "if" :: rest -> parseIfStatement rest
            | Keyword "while" :: rest -> parseWhileStatement rest
            | Keyword "for" :: rest -> parseForStatement rest
            | Keyword "return" :: rest -> parseReturnStatement rest
            | Keyword "let" :: rest -> parseLetDeclaration rest
            | Keyword "var" :: rest -> parseVarDeclaration rest
            | LeftBrace :: rest -> parseBlock rest
            | Token.Identifier id :: LeftBracket :: rest ->
                match parseExpression rest with
                | Ok(index, RightBracket :: Operator "=" :: rest) ->
                    match parseExpression rest with
                    | Ok(expr, remaining) ->
                        match remaining with
                        | Semicolon :: rest -> Ok(ArrayAssignment(Identifier id, index, expr), rest)
                        | _ -> Ok(ArrayAssignment(Identifier id, index, expr), remaining)
                    | Error err -> Error err
                | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
                | Error err -> Error err
            | Token.Identifier id :: Operator "=" :: rest ->
                match parseExpression rest with
                | Ok(expr, remaining) ->
                    match remaining with
                    | Semicolon :: rest -> Ok(Assignment(id, expr), rest)
                    | _ -> Ok(Assignment(id, expr), remaining)
                | Error err -> Error err
            | _ ->
                match parseExpression tokens with
                | Ok(expr, remaining) ->
                    match remaining with
                    | Semicolon :: rest -> Ok(Expression expr, rest)
                    | _ -> Ok(Expression expr, remaining)
                | Error err -> Error err

        and parseFunctionDef (tokens: Token list) : Result<Statement * Token list, ParseError> =
            match tokens with
            | Token.Identifier name :: LeftParen :: rest ->
                let rec parseParams (tokens: Token list) (acc: string list) =
                    match tokens with
                    | RightParen :: rest -> Ok(List.rev acc, rest)
                    | Token.Identifier param :: Comma :: rest -> parseParams rest (param :: acc)
                    | Token.Identifier param :: RightParen :: rest -> Ok(List.rev (param :: acc), rest)
                    | _ -> Error(UnexpectedToken(List.head tokens, 0))

                match parseParams rest [] with
                | Ok(ps, remaining) ->
                    match remaining with
                    | LeftBrace :: rest ->
                        match parseStatements rest [] with
                        | Ok(body, RightBrace :: remaining) -> Ok(FunctionDef(name, ps, body), remaining)
                        | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
                        | Error err -> Error err
                    | _ -> Error(UnexpectedToken(List.head remaining, 0))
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
                            | Ok(elseStmt, remaining) ->
                                Ok(IfStatement(condition, [ thenStmt ], Some [ elseStmt ]), remaining)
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
            | LeftParen :: Token.Identifier var :: Operator "=" :: rest ->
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

        and parseBlock (tokens: Token list) : Result<Statement * Token list, ParseError> =
            match parseStatements tokens [] with
            | Ok(stmts, RightBrace :: remaining) -> Ok(Block stmts, remaining)
            | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
            | Error err -> Error err

        and parseExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            parseOrExpression tokens

        and parseOrExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseAndExpression tokens with
            | Ok(left, Operator "||" :: rest) ->
                let rest = skipCommentsAndNewlines rest
                match parseOrExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, "||", right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseAndExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseEqualityExpression tokens with
            | Ok(left, Operator "&&" :: rest) ->
                let rest = skipCommentsAndNewlines rest
                match parseAndExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, "&&", right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseEqualityExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseComparisonExpression tokens with
            | Ok(left, Operator op :: rest) when op = "==" || op = "!=" ->
                let rest = skipCommentsAndNewlines rest
                match parseEqualityExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, op, right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseComparisonExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseAddExpression tokens with
            | Ok(left, Operator op :: rest) when op = "<" || op = ">" || op = "<=" || op = ">=" ->
                let rest = skipCommentsAndNewlines rest
                match parseAddExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, op, right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseAddExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseMultExpression tokens with
            | Ok(left, Operator op :: rest) when op = "+" || op = "-" ->
                let rest = skipCommentsAndNewlines rest
                match parseAddExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, op, right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseMultExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            match parseUnaryExpression tokens with
            | Ok(left, Operator op :: rest) when op = "*" || op = "/" || op = "%" ->
                let rest = skipCommentsAndNewlines rest
                match parseMultExpression rest with
                | Ok(right, remaining) -> Ok(BinaryOp(left, op, right), remaining)
                | Error err -> Error err
            | Ok(expr, remaining) -> Ok(expr, remaining)
            | Error err -> Error err

        and parseUnaryExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            let tokens = skipCommentsAndNewlines tokens
            match tokens with
            | Operator op :: rest when op = "!" || op = "-" ->
                match parseUnaryExpression rest with
                | Ok(expr, remaining) -> Ok(UnaryOp(op, expr), remaining)
                | Error err -> Error err
            | _ -> parsePrimaryExpression tokens

        and parsePrimaryExpression (tokens: Token list) : Result<Expression * Token list, ParseError> =
            let tokens = skipCommentsAndNewlines tokens
            match tokens with
            | Number n :: rest -> Ok(NumberLiteral n, rest)
            | String s :: rest -> Ok(StringLiteral s, rest)
            | Keyword "true" :: rest -> Ok(BooleanLiteral true, rest)
            | Keyword "false" :: rest -> Ok(BooleanLiteral false, rest)
            | LeftBracket :: rest -> parseArrayLiteral rest
            | Token.Identifier id :: LeftParen :: rest ->
                let rec parseArgs (tokens: Token list) (acc: Expression list) =
                    match tokens with
                    | RightParen :: rest -> Ok(List.rev acc, rest)
                    | _ ->
                        match parseExpression tokens with
                        | Ok(expr, Comma :: rest) -> parseArgs rest (expr :: acc)
                        | Ok(expr, RightParen :: rest) -> Ok(List.rev (expr :: acc), rest)
                        | Ok(expr, rest) -> Error(UnexpectedToken(List.head rest, 0))
                        | Error err -> Error err

                match parseArgs rest [] with
                | Ok(args, remaining) -> Ok(FunctionCall(id, args), remaining)
                | Error err -> Error err
            | Token.Identifier id :: LeftBracket :: rest ->
                match parseExpression rest with
                | Ok(index, RightBracket :: remaining) -> Ok(ArrayIndex(Identifier id, index), remaining)
                | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
                | Error err -> Error err
            | Token.Identifier id :: rest -> Ok(Identifier id, rest)
            | LeftParen :: rest ->
                match parseExpression rest with
                | Ok(expr, RightParen :: rest) -> Ok(expr, rest)
                | Ok(_, remaining) -> Error(UnexpectedToken(List.head remaining, 0))
                | Error err -> Error err
            | [] -> Error UnexpectedEndOfFile
            | token :: _ -> Error(UnexpectedToken(token, 0))

        and parseArrayLiteral (tokens: Token list) : Result<Expression * Token list, ParseError> =
            let rec parseArrayElements (tokens: Token list) (acc: Expression list) =
                match tokens with
                | RightBracket :: rest -> Ok(List.rev acc, rest)
                | _ ->
                    match parseExpression tokens with
                    | Ok(expr, Comma :: rest) -> parseArrayElements rest (expr :: acc)
                    | Ok(expr, RightBracket :: rest) -> Ok(List.rev (expr :: acc), rest)
                    | Ok(expr, rest) -> Ok(List.rev (expr :: acc), rest)
                    | Error err -> Error err

            match parseArrayElements tokens [] with
            | Ok(elements, remaining) -> Ok(ArrayLiteral elements, remaining)
            | Error err -> Error err


        parseStatements tokens []

    match parseTokens tokens 0 with
    | Ok(program, _) -> Ok program
    | Error err -> Error err
