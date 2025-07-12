"""
Lexer for the Teach Programming Language

Tokenizes Teach source code into tokens for parsing.
"""

from dataclasses import dataclass
from enum import Enum, auto
from typing import List, Optional, Iterator


class TokenType(Enum):
    """Token types for the Teach language."""
    # Literals
    NUMBER = auto()
    STRING = auto()
    IDENTIFIER = auto()
    
    # Keywords
    FUNCTION = auto()
    IF = auto()
    ELSE = auto()
    WHILE = auto()
    FOR = auto()
    RETURN = auto()
    TRUE = auto()
    FALSE = auto()
    
    # Operators
    PLUS = auto()
    MINUS = auto()
    MULTIPLY = auto()
    DIVIDE = auto()
    MODULO = auto()
    ASSIGN = auto()
    EQUAL = auto()
    NOT_EQUAL = auto()
    LESS_THAN = auto()
    GREATER_THAN = auto()
    LESS_EQUAL = auto()
    GREATER_EQUAL = auto()
    AND = auto()
    OR = auto()
    NOT = auto()
    
    # Delimiters
    LEFT_PAREN = auto()
    RIGHT_PAREN = auto()
    LEFT_BRACE = auto()
    RIGHT_BRACE = auto()
    LEFT_BRACKET = auto()
    RIGHT_BRACKET = auto()
    COMMA = auto()
    SEMICOLON = auto()
    
    # Special
    NEWLINE = auto()
    EOF = auto()
    COMMENT = auto()


@dataclass
class Token:
    """Represents a token in the source code."""
    type: TokenType
    value: str
    line: int
    column: int


class Lexer:
    """Lexer for the Teach programming language."""
    
    KEYWORDS = {
        "function": TokenType.FUNCTION,
        "if": TokenType.IF,
        "else": TokenType.ELSE,
        "while": TokenType.WHILE,
        "for": TokenType.FOR,
        "return": TokenType.RETURN,
        "true": TokenType.TRUE,
        "false": TokenType.FALSE,
        "and": TokenType.AND,
        "or": TokenType.OR,
        "not": TokenType.NOT,
    }
    
    def __init__(self, source: str) -> None:
        self.source = source
        self.position = 0
        self.line = 1
        self.column = 1
        self.tokens: List[Token] = []
    
    def tokenize(self) -> List[Token]:
        """Tokenize the source code."""
        while not self.is_at_end():
            self.scan_token()
        
        self.tokens.append(Token(TokenType.EOF, "", self.line, self.column))
        return self.tokens
    
    def scan_token(self) -> None:
        """Scan a single token."""
        char = self.advance()
        
        # Skip whitespace (except newlines)
        if char in " \t\r":
            return
        
        # Newlines
        if char == "\n":
            self.add_token(TokenType.NEWLINE, char)
            self.line += 1
            self.column = 1
            return
        
        # Comments
        if char == "/" and self.peek() == "/":
            self.scan_comment()
            return
        
        # Single character tokens
        single_char_tokens = {
            "(": TokenType.LEFT_PAREN,
            ")": TokenType.RIGHT_PAREN,
            "{": TokenType.LEFT_BRACE,
            "}": TokenType.RIGHT_BRACE,
            "[": TokenType.LEFT_BRACKET,
            "]": TokenType.RIGHT_BRACKET,
            ",": TokenType.COMMA,
            ";": TokenType.SEMICOLON,
            "+": TokenType.PLUS,
            "-": TokenType.MINUS,
            "*": TokenType.MULTIPLY,
            "/": TokenType.DIVIDE,
            "%": TokenType.MODULO,
        }
        
        if char in single_char_tokens:
            self.add_token(single_char_tokens[char], char)
            return
        
        # Two character tokens
        if char == "=":
            if self.peek() == "=":
                self.advance()
                self.add_token(TokenType.EQUAL, "==")
            else:
                self.add_token(TokenType.ASSIGN, "=")
            return
        
        if char == "!":
            if self.peek() == "=":
                self.advance()
                self.add_token(TokenType.NOT_EQUAL, "!=")
            else:
                self.add_token(TokenType.NOT, "!")
            return
        
        if char == "<":
            if self.peek() == "=":
                self.advance()
                self.add_token(TokenType.LESS_EQUAL, "<=")
            else:
                self.add_token(TokenType.LESS_THAN, "<")
            return
        
        if char == ">":
            if self.peek() == "=":
                self.advance()
                self.add_token(TokenType.GREATER_EQUAL, ">=")
            else:
                self.add_token(TokenType.GREATER_THAN, ">")
            return
        
        # String literals
        if char == '"':
            self.scan_string()
            return
        
        # Numbers
        if char.isdigit():
            self.scan_number()
            return
        
        # Identifiers and keywords
        if char.isalpha() or char == "_":
            self.scan_identifier()
            return
        
        # Unexpected character
        raise SyntaxError(f"Unexpected character '{char}' at line {self.line}, column {self.column}")
    
    def scan_comment(self) -> None:
        """Scan a comment."""
        start_pos = self.position - 1
        
        while not self.is_at_end() and self.peek() != "\n":
            self.advance()
        
        comment_text = self.source[start_pos:self.position]
        self.add_token(TokenType.COMMENT, comment_text)
    
    def scan_string(self) -> None:
        """Scan a string literal."""
        start_pos = self.position - 1
        
        while not self.is_at_end() and self.peek() != '"':
            if self.peek() == "\n":
                self.line += 1
                self.column = 1
            self.advance()
        
        if self.is_at_end():
            raise SyntaxError(f"Unterminated string at line {self.line}")
        
        # Consume closing quote
        self.advance()
        
        # Get string value without quotes
        string_value = self.source[start_pos + 1:self.position - 1]
        self.add_token(TokenType.STRING, string_value)
    
    def scan_number(self) -> None:
        """Scan a number literal."""
        start_pos = self.position - 1
        
        while not self.is_at_end() and self.peek().isdigit():
            self.advance()
        
        # Check for decimal point
        if not self.is_at_end() and self.peek() == "." and self.peek_next().isdigit():
            self.advance()  # consume the '.'
            while not self.is_at_end() and self.peek().isdigit():
                self.advance()
        
        number_value = self.source[start_pos:self.position]
        self.add_token(TokenType.NUMBER, number_value)
    
    def scan_identifier(self) -> None:
        """Scan an identifier or keyword."""
        start_pos = self.position - 1
        
        while not self.is_at_end() and (self.peek().isalnum() or self.peek() == "_"):
            self.advance()
        
        identifier_value = self.source[start_pos:self.position]
        token_type = self.KEYWORDS.get(identifier_value, TokenType.IDENTIFIER)
        self.add_token(token_type, identifier_value)
    
    def advance(self) -> str:
        """Consume and return the current character."""
        if self.is_at_end():
            return "\0"
        
        char = self.source[self.position]
        self.position += 1
        self.column += 1
        return char
    
    def peek(self) -> str:
        """Return the current character without consuming it."""
        if self.is_at_end():
            return "\0"
        return self.source[self.position]
    
    def peek_next(self) -> str:
        """Return the next character without consuming it."""
        if self.position + 1 >= len(self.source):
            return "\0"
        return self.source[self.position + 1]
    
    def is_at_end(self) -> bool:
        """Check if we've reached the end of the source."""
        return self.position >= len(self.source)
    
    def add_token(self, token_type: TokenType, value: str) -> None:
        """Add a token to the token list."""
        self.tokens.append(Token(token_type, value, self.line, self.column - len(value)))