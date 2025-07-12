"""
Tests for the Teach language lexer.
"""

import pytest
from teach.lexer import Lexer, TokenType, Token


class TestLexer:
    """Test cases for the lexer."""
    
    def test_empty_input(self):
        """Test lexing empty input."""
        lexer = Lexer("")
        tokens = lexer.tokenize()
        
        assert len(tokens) == 1
        assert tokens[0].type == TokenType.EOF
    
    def test_single_character_tokens(self):
        """Test lexing single character tokens."""
        source = "(){}[]+-*/%=<>!,;"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        expected_types = [
            TokenType.LEFT_PAREN, TokenType.RIGHT_PAREN,
            TokenType.LEFT_BRACE, TokenType.RIGHT_BRACE,
            TokenType.LEFT_BRACKET, TokenType.RIGHT_BRACKET,
            TokenType.PLUS, TokenType.MINUS,
            TokenType.MULTIPLY, TokenType.DIVIDE, TokenType.MODULO,
            TokenType.ASSIGN,
            TokenType.LESS_THAN, TokenType.GREATER_THAN,
            TokenType.NOT,
            TokenType.COMMA, TokenType.SEMICOLON,
            TokenType.EOF
        ]
        
        assert len(tokens) == len(expected_types)
        for i, expected_type in enumerate(expected_types):
            assert tokens[i].type == expected_type
    
    def test_two_character_tokens(self):
        """Test lexing two character tokens."""
        source = "== != <= >="
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        expected_types = [
            TokenType.EQUAL, TokenType.NOT_EQUAL,
            TokenType.LESS_EQUAL, TokenType.GREATER_EQUAL,
            TokenType.EOF
        ]
        
        assert len(tokens) == len(expected_types)
        for i, expected_type in enumerate(expected_types):
            assert tokens[i].type == expected_type
    
    def test_numbers(self):
        """Test lexing numbers."""
        source = "123 456.789 0 3.14"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        number_tokens = [t for t in tokens if t.type == TokenType.NUMBER]
        assert len(number_tokens) == 4
        assert number_tokens[0].value == "123"
        assert number_tokens[1].value == "456.789"
        assert number_tokens[2].value == "0"
        assert number_tokens[3].value == "3.14"
    
    def test_strings(self):
        """Test lexing strings."""
        source = '"Hello, World!" "test" "with spaces" ""'
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        string_tokens = [t for t in tokens if t.type == TokenType.STRING]
        assert len(string_tokens) == 4
        assert string_tokens[0].value == "Hello, World!"
        assert string_tokens[1].value == "test"
        assert string_tokens[2].value == "with spaces"
        assert string_tokens[3].value == ""
    
    def test_identifiers(self):
        """Test lexing identifiers."""
        source = "variable_name camelCase PascalCase _underscore a1b2c3"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        identifier_tokens = [t for t in tokens if t.type == TokenType.IDENTIFIER]
        assert len(identifier_tokens) == 5
        assert identifier_tokens[0].value == "variable_name"
        assert identifier_tokens[1].value == "camelCase"
        assert identifier_tokens[2].value == "PascalCase"
        assert identifier_tokens[3].value == "_underscore"
        assert identifier_tokens[4].value == "a1b2c3"
    
    def test_keywords(self):
        """Test lexing keywords."""
        source = "function if else while for return true false and or not"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        expected_types = [
            TokenType.FUNCTION, TokenType.IF, TokenType.ELSE,
            TokenType.WHILE, TokenType.FOR, TokenType.RETURN,
            TokenType.TRUE, TokenType.FALSE,
            TokenType.AND, TokenType.OR, TokenType.NOT,
            TokenType.EOF
        ]
        
        assert len(tokens) == len(expected_types)
        for i, expected_type in enumerate(expected_types):
            assert tokens[i].type == expected_type
    
    def test_comments(self):
        """Test lexing comments."""
        source = "// This is a comment\n123 // Another comment"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        comment_tokens = [t for t in tokens if t.type == TokenType.COMMENT]
        assert len(comment_tokens) == 2
        assert comment_tokens[0].value == "// This is a comment"
        assert comment_tokens[1].value == "// Another comment"
    
    def test_hello_world_program(self):
        """Test lexing the hello world program from README."""
        source = '''
        function main() {
            print("Hello, World!");
        }
        main();
        '''
        
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        # Remove newlines and comments for easier testing
        filtered_tokens = [t for t in tokens if t.type not in [TokenType.NEWLINE, TokenType.COMMENT]]
        
        expected_types = [
            TokenType.FUNCTION, TokenType.IDENTIFIER,  # function main
            TokenType.LEFT_PAREN, TokenType.RIGHT_PAREN,  # ()
            TokenType.LEFT_BRACE,  # {
            TokenType.IDENTIFIER,  # print
            TokenType.LEFT_PAREN,  # (
            TokenType.STRING,  # "Hello, World!"
            TokenType.RIGHT_PAREN,  # )
            TokenType.SEMICOLON,  # ;
            TokenType.RIGHT_BRACE,  # }
            TokenType.IDENTIFIER,  # main
            TokenType.LEFT_PAREN, TokenType.RIGHT_PAREN,  # ()
            TokenType.SEMICOLON,  # ;
            TokenType.EOF
        ]
        
        assert len(filtered_tokens) == len(expected_types)
        for i, expected_type in enumerate(expected_types):
            assert filtered_tokens[i].type == expected_type
    
    def test_line_numbers(self):
        """Test that line numbers are tracked correctly."""
        source = "line1\nline2\nline3"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        identifier_tokens = [t for t in tokens if t.type == TokenType.IDENTIFIER]
        assert identifier_tokens[0].line == 1
        assert identifier_tokens[1].line == 2
        assert identifier_tokens[2].line == 3
    
    def test_unterminated_string_error(self):
        """Test that unterminated strings raise an error."""
        source = '"unterminated string'
        lexer = Lexer(source)
        
        with pytest.raises(SyntaxError, match="Unterminated string"):
            lexer.tokenize()
    
    def test_unexpected_character_error(self):
        """Test that unexpected characters raise an error."""
        source = "valid_code @#$%"
        lexer = Lexer(source)
        
        with pytest.raises(SyntaxError, match="Unexpected character"):
            lexer.tokenize()