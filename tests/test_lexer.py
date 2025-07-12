"""
Tests for the Teach lexer.
"""

import pytest
from teach.lexer import Lexer, TokenType, LexerError


class TestLexer:
    """Test cases for the Lexer class."""
    
    def test_empty_source(self):
        """Test lexing empty source code."""
        lexer = Lexer("")
        tokens = lexer.tokenize()
        
        assert len(tokens) == 1
        assert tokens[0].type == TokenType.EOF
    
    def test_single_tokens(self):
        """Test lexing single tokens."""
        test_cases = [
            ("+", TokenType.PLUS),
            ("-", TokenType.MINUS),
            ("*", TokenType.MULTIPLY),
            ("/", TokenType.DIVIDE),
            ("(", TokenType.LEFT_PAREN),
            (")", TokenType.RIGHT_PAREN),
            ("{", TokenType.LEFT_BRACE),
            ("}", TokenType.RIGHT_BRACE),
            (";", TokenType.SEMICOLON),
            (",", TokenType.COMMA),
        ]
        
        for source, expected_type in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2  # token + EOF
            assert tokens[0].type == expected_type
            assert tokens[0].value == source
            assert tokens[1].type == TokenType.EOF
    
    def test_numbers(self):
        """Test lexing numbers."""
        test_cases = [
            ("123", TokenType.NUMBER, "123"),
            ("456.789", TokenType.NUMBER, "456.789"),
            ("0", TokenType.NUMBER, "0"),
            ("0.0", TokenType.NUMBER, "0.0"),
        ]
        
        for source, expected_type, expected_value in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2
            assert tokens[0].type == expected_type
            assert tokens[0].value == expected_value
    
    def test_strings(self):
        """Test lexing strings."""
        test_cases = [
            ('"hello"', TokenType.STRING, '"hello"'),
            ("'world'", TokenType.STRING, "'world'"),
            ('"Hello, World!"', TokenType.STRING, '"Hello, World!"'),
            ('""', TokenType.STRING, '""'),
        ]
        
        for source, expected_type, expected_value in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2
            assert tokens[0].type == expected_type
            assert tokens[0].value == expected_value
    
    def test_identifiers(self):
        """Test lexing identifiers."""
        test_cases = [
            ("hello", TokenType.IDENTIFIER, "hello"),
            ("world123", TokenType.IDENTIFIER, "world123"),
            ("_variable", TokenType.IDENTIFIER, "_variable"),
            ("camelCase", TokenType.IDENTIFIER, "camelCase"),
        ]
        
        for source, expected_type, expected_value in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2
            assert tokens[0].type == expected_type
            assert tokens[0].value == expected_value
    
    def test_keywords(self):
        """Test lexing keywords."""
        test_cases = [
            ("function", TokenType.FUNCTION),
            ("let", TokenType.LET),
            ("if", TokenType.IF),
            ("else", TokenType.ELSE),
            ("while", TokenType.WHILE),
            ("return", TokenType.RETURN),
            ("true", TokenType.TRUE),
            ("false", TokenType.FALSE),
        ]
        
        for source, expected_type in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2
            assert tokens[0].type == expected_type
            assert tokens[0].value == source
    
    def test_operators(self):
        """Test lexing operators."""
        test_cases = [
            ("==", TokenType.EQUAL),
            ("!=", TokenType.NOT_EQUAL),
            ("<=", TokenType.LESS_EQUAL),
            (">=", TokenType.GREATER_EQUAL),
            ("<", TokenType.LESS_THAN),
            (">", TokenType.GREATER_THAN),
            ("=", TokenType.ASSIGN),
        ]
        
        for source, expected_type in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            assert len(tokens) == 2
            assert tokens[0].type == expected_type
            assert tokens[0].value == source
    
    def test_comments(self):
        """Test lexing comments."""
        test_cases = [
            "// This is a comment",
            "/* This is a block comment */",
            "/* Multi-line\n   comment */",
        ]
        
        for source in test_cases:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            
            # Comments should be skipped
            assert len(tokens) == 1
            assert tokens[0].type == TokenType.EOF
    
    def test_whitespace(self):
        """Test that whitespace is handled correctly."""
        lexer = Lexer("   \t  ")
        tokens = lexer.tokenize()
        
        # Whitespace should be skipped
        assert len(tokens) == 1
        assert tokens[0].type == TokenType.EOF
    
    def test_simple_program(self):
        """Test lexing a simple program."""
        source = '''
        function main() {
            print("Hello, World!");
        }
        '''
        
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        expected_types = [
            TokenType.NEWLINE,
            TokenType.FUNCTION,
            TokenType.IDENTIFIER,
            TokenType.LEFT_PAREN,
            TokenType.RIGHT_PAREN,
            TokenType.LEFT_BRACE,
            TokenType.NEWLINE,
            TokenType.IDENTIFIER,
            TokenType.LEFT_PAREN,
            TokenType.STRING,
            TokenType.RIGHT_PAREN,
            TokenType.SEMICOLON,
            TokenType.NEWLINE,
            TokenType.RIGHT_BRACE,
            TokenType.NEWLINE,
            TokenType.EOF,
        ]
        
        assert len(tokens) == len(expected_types)
        for i, expected_type in enumerate(expected_types):
            assert tokens[i].type == expected_type
    
    def test_line_column_tracking(self):
        """Test that line and column numbers are tracked correctly."""
        source = "hello\nworld"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        # First token should be on line 1, column 1
        assert tokens[0].line == 1
        assert tokens[0].column == 1
        
        # Second token should be on line 2, column 1
        assert tokens[2].line == 2
        assert tokens[2].column == 1
    
    def test_invalid_character(self):
        """Test error handling for invalid characters."""
        lexer = Lexer("@")
        
        with pytest.raises(LexerError) as exc_info:
            lexer.tokenize()
        
        assert "Unexpected character" in str(exc_info.value)
        assert exc_info.value.line == 1
        assert exc_info.value.column == 1