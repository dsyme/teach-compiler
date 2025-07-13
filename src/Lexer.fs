module Teach.Lexer

type Token =
    | Identifier of string
    | Number of float
    | String of string
    | Keyword of string
    | Operator of string
    | LeftParen
    | RightParen
    | LeftBrace
    | RightBrace
    | LeftBracket
    | RightBracket
    | Semicolon
    | Comma
    | Colon
    | EOF
    | Newline
    | Comment of string

type LexerError =
    | UnexpectedCharacter of char * int * int
    | UnterminatedString of int * int

let keywords = 
    ["function"; "if"; "else"; "while"; "for"; "return"; "true"; "false"; "let"; "var"]

let operators = 
    ["+"; "-"; "*"; "/"; "="; "=="; "!="; "<"; ">"; "<="; ">="; "&&"; "||"; "!"]

let tokenize (input: string) : Result<Token list, LexerError> =
    let rec tokenizeHelper (chars: char list) (line: int) (col: int) (acc: Token list) =
        match chars with
        | [] -> Ok (List.rev (EOF :: acc))
        | ' ' :: rest | '\t' :: rest -> 
            tokenizeHelper rest line (col + 1) acc
        | '\n' :: rest -> 
            tokenizeHelper rest (line + 1) 0 (Newline :: acc)
        | '\r' :: '\n' :: rest -> 
            tokenizeHelper rest (line + 1) 0 (Newline :: acc)
        | '\r' :: rest -> 
            tokenizeHelper rest (line + 1) 0 (Newline :: acc)
        | '(' :: rest -> 
            tokenizeHelper rest line (col + 1) (LeftParen :: acc)
        | ')' :: rest -> 
            tokenizeHelper rest line (col + 1) (RightParen :: acc)
        | '{' :: rest -> 
            tokenizeHelper rest line (col + 1) (LeftBrace :: acc)
        | '}' :: rest -> 
            tokenizeHelper rest line (col + 1) (RightBrace :: acc)
        | '[' :: rest -> 
            tokenizeHelper rest line (col + 1) (LeftBracket :: acc)
        | ']' :: rest -> 
            tokenizeHelper rest line (col + 1) (RightBracket :: acc)
        | ';' :: rest -> 
            tokenizeHelper rest line (col + 1) (Semicolon :: acc)
        | ',' :: rest -> 
            tokenizeHelper rest line (col + 1) (Comma :: acc)
        | ':' :: rest -> 
            tokenizeHelper rest line (col + 1) (Colon :: acc)
        | '/' :: '/' :: rest ->
            let rec readComment chars acc =
                match chars with
                | '\n' :: rest -> (String.concat "" (List.rev acc), rest)
                | '\r' :: '\n' :: rest -> (String.concat "" (List.rev acc), rest)
                | '\r' :: rest -> (String.concat "" (List.rev acc), rest)
                | [] -> (String.concat "" (List.rev acc), [])
                | c :: rest -> readComment rest (string c :: acc)
            let (comment, remaining) = readComment rest []
            tokenizeHelper remaining line (col + 2 + comment.Length) (Comment comment :: acc)
        | '"' :: rest ->
            let rec readString chars acc =
                match chars with
                | '"' :: rest -> Ok (String.concat "" (List.rev acc), rest)
                | '\\' :: 'n' :: rest -> readString rest ("\n" :: acc)
                | '\\' :: 't' :: rest -> readString rest ("\t" :: acc)
                | '\\' :: 'r' :: rest -> readString rest ("\r" :: acc)
                | '\\' :: '\\' :: rest -> readString rest ("\\" :: acc)
                | '\\' :: '"' :: rest -> readString rest ("\"" :: acc)
                | [] -> Error (UnterminatedString (line, col))
                | c :: rest -> readString rest (string c :: acc)
            match readString rest [] with
            | Ok (str, remaining) -> 
                tokenizeHelper remaining line (col + str.Length + 2) (String str :: acc)
            | Error err -> Error err
        | c :: rest when System.Char.IsDigit(c) ->
            let rec readNumber chars acc =
                match chars with
                | c :: rest when System.Char.IsDigit(c) || c = '.' -> 
                    readNumber rest (c :: acc)
                | _ -> (List.rev acc |> List.toArray |> System.String, chars)
            let (numStr, remaining) = readNumber (c :: rest) []
            match System.Double.TryParse(numStr) with
            | (true, num) -> 
                tokenizeHelper remaining line (col + numStr.Length) (Number num :: acc)
            | (false, _) -> 
                Error (UnexpectedCharacter (c, line, col))
        | c :: rest when System.Char.IsLetter(c) || c = '_' ->
            let rec readIdentifier chars acc =
                match chars with
                | c :: rest when System.Char.IsLetterOrDigit(c) || c = '_' -> 
                    readIdentifier rest (c :: acc)
                | _ -> (List.rev acc |> List.toArray |> System.String, chars)
            let (id, remaining) = readIdentifier (c :: rest) []
            let token = 
                if List.contains id keywords then Keyword id
                else Identifier id
            tokenizeHelper remaining line (col + id.Length) (token :: acc)
        | c :: rest ->
            let rec readOperator chars acc =
                match chars with
                | c :: rest when List.contains (List.rev (c :: acc) |> List.toArray |> System.String) operators ->
                    readOperator rest (c :: acc)
                | _ -> 
                    let op = List.rev acc |> List.toArray |> System.String
                    if List.contains op operators then (op, chars)
                    else (List.rev acc |> List.tail |> List.rev |> List.toArray |> System.String, List.head acc :: chars)
            let (op, remaining) = readOperator (c :: rest) []
            if List.contains op operators then
                tokenizeHelper remaining line (col + op.Length) (Operator op :: acc)
            else
                Error (UnexpectedCharacter (c, line, col))
    
    tokenizeHelper (input.ToCharArray() |> Array.toList) 1 0 []