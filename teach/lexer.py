"""
Lexer for the Teach programming language.

This module implements the lexical analysis phase of the Teach interpreter.
It tokenizes the source code into a stream of tokens that can be processed
by the parser.
"""

from typing import List, NamedTuple, Optional, Iterator
from enum import Enum, auto
import re


class TokenType(Enum):
    """Token types for the Teach programming language."""
    
    # Literals
    STRING = auto()
    NUMBER = auto()
    BOOLEAN = auto()
    
    # Identifiers and keywords
    IDENTIFIER = auto()
    FUNCTION = auto()
    LET = auto()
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
    SEMICOLON = auto()
    COMMA = auto()
    DOT = auto()
    LEFT_PAREN = auto()
    RIGHT_PAREN = auto()
    LEFT_BRACE = auto()
    RIGHT_BRACE = auto()
    LEFT_BRACKET = auto()
    RIGHT_BRACKET = auto()
    
    # Special
    NEWLINE = auto()
    EOF = auto()
    COMMENT = auto()


class Token(NamedTuple):
    """Represents a token in the source code."""
    type: TokenType
    value: str
    line: int
    column: int


class LexerError(Exception):
    """Exception raised for lexer errors."""
    
    def __init__(self, message: str, line: int, column: int):
        self.message = message
        self.line = line
        self.column = column
        super().__init__(f"Lexer error at line {line}, column {column}: {message}")


class Lexer:
    """Lexer for the Teach programming language."""
    
    # Keywords mapping
    KEYWORDS = {
        'function': TokenType.FUNCTION,
        'let': TokenType.LET,
        'if': TokenType.IF,
        'else': TokenType.ELSE,
        'while': TokenType.WHILE,
        'for': TokenType.FOR,
        'return': TokenType.RETURN,
        'true': TokenType.TRUE,
        'false': TokenType.FALSE,
        'and': TokenType.AND,
        'or': TokenType.OR,
        'not': TokenType.NOT,
    }
    
    # Token patterns
    TOKEN_PATTERNS = [
        (r'//.*', TokenType.COMMENT),
        (r'/\*[\s\S]*?\*/', TokenType.COMMENT),
        (r'\d+\.\d+', TokenType.NUMBER),
        (r'\d+', TokenType.NUMBER),
        (r'"([^"\\]|\\.)*"', TokenType.STRING),
        (r"'([^'\\]|\\.)*'", TokenType.STRING),
        (r'[a-zA-Z_][a-zA-Z0-9_]*', TokenType.IDENTIFIER),
        (r'==', TokenType.EQUAL),
        (r'!=', TokenType.NOT_EQUAL),
        (r'<=', TokenType.LESS_EQUAL),
        (r'>=', TokenType.GREATER_EQUAL),
        (r'&&', TokenType.AND),
        (r'\|\|', TokenType.OR),
        (r'\+', TokenType.PLUS),
        (r'-', TokenType.MINUS),
        (r'\*', TokenType.MULTIPLY),
        (r'/', TokenType.DIVIDE),
        (r'%', TokenType.MODULO),
        (r'=', TokenType.ASSIGN),
        (r'<', TokenType.LESS_THAN),
        (r'>', TokenType.GREATER_THAN),
        (r'!', TokenType.NOT),
        (r';', TokenType.SEMICOLON),
        (r',', TokenType.COMMA),
        (r'\.', TokenType.DOT),
        (r'\(', TokenType.LEFT_PAREN),
        (r'\)', TokenType.RIGHT_PAREN),
        (r'\{', TokenType.LEFT_BRACE),
        (r'\}', TokenType.RIGHT_BRACE),
        (r'\[', TokenType.LEFT_BRACKET),
        (r'\]', TokenType.RIGHT_BRACKET),
        (r'\n', TokenType.NEWLINE),
        (r'[ \t]+', None),  # Skip whitespace
    ]
    
    def __init__(self, source: str):
        """Initialize the lexer with source code."""
        self.source = source
        self.position = 0
        self.line = 1
        self.column = 1
        self.tokens: List[Token] = []
    
    def tokenize(self) -> List[Token]:
        """Tokenize the source code and return a list of tokens."""
        while self.position < len(self.source):
            self._scan_token()
        
        # Add EOF token
        self.tokens.append(Token(TokenType.EOF, '', self.line, self.column))
        return self.tokens
    
    def _scan_token(self) -> None:
        """Scan a single token from the source code."""
        current_char = self.source[self.position]
        
        # Try to match token patterns
        for pattern, token_type in self.TOKEN_PATTERNS:
            regex = re.compile(pattern)
            match = regex.match(self.source, self.position)
            
            if match:
                value = match.group(0)
                
                # Skip whitespace
                if token_type is None:
                    self._advance_position(len(value))
                    return
                
                # Check if identifier is a keyword
                if token_type == TokenType.IDENTIFIER and value in self.KEYWORDS:
                    token_type = self.KEYWORDS[value]
                
                # Skip comments
                if token_type == TokenType.COMMENT:
                    self._advance_position(len(value))
                    return
                
                # Create token
                token = Token(token_type, value, self.line, self.column)
                self.tokens.append(token)
                self._advance_position(len(value))
                return
        
        # No pattern matched - raise error
        raise LexerError(f"Unexpected character '{current_char}'", self.line, self.column)
    
    def _advance_position(self, count: int) -> None:
        """Advance the position and update line/column tracking."""
        for _ in range(count):
            if self.position < len(self.source):
                if self.source[self.position] == '\n':
                    self.line += 1
                    self.column = 1
                else:
                    self.column += 1
                self.position += 1