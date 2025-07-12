"""
Tests for the Teach parser.
"""

import pytest
from teach.lexer import Lexer
from teach.parser import (
    Parser, ParseError, Program, Literal, Identifier, BinaryOperation,
    UnaryOperation, FunctionCall, Assignment, VariableDeclaration,
    FunctionDeclaration, IfStatement, WhileStatement, ReturnStatement,
    ExpressionStatement, Block
)
from teach.lexer import TokenType


class TestParser:
    """Test cases for the Parser class."""

    def _parse_expression(self, source: str):
        """Helper to parse a single expression."""
        lexer = Lexer(source + ";")
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        return program.statements[0].expression

    def _parse_statement(self, source: str):
        """Helper to parse a single statement."""
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        return program.statements[0]

    def _parse_program(self, source: str):
        """Helper to parse a complete program."""
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        return parser.parse()

    def test_empty_program(self):
        """Test parsing an empty program."""
        program = self._parse_program("")
        assert isinstance(program, Program)
        assert len(program.statements) == 0

    def test_literal_expressions(self):
        """Test parsing literal expressions."""
        test_cases = [
            ("123", int, 123),
            ("456.789", float, 456.789),
            ("true", bool, True),
            ("false", bool, False),
            ('"hello"', str, "hello"),
            ("'world'", str, "world"),
        ]

        for source, expected_type, expected_value in test_cases:
            expr = self._parse_expression(source)
            assert isinstance(expr, Literal)
            assert type(expr.value) == expected_type
            assert expr.value == expected_value

    def test_identifier_expressions(self):
        """Test parsing identifier expressions."""
        test_cases = ["x", "variable", "camelCase", "_underscore"]

        for source in test_cases:
            expr = self._parse_expression(source)
            assert isinstance(expr, Identifier)
            assert expr.name == source

    def test_binary_operations(self):
        """Test parsing binary operations."""
        test_cases = [
            ("1 + 2", TokenType.PLUS),
            ("3 - 4", TokenType.MINUS),
            ("5 * 6", TokenType.MULTIPLY),
            ("7 / 8", TokenType.DIVIDE),
            ("9 % 10", TokenType.MODULO),
            ("a == b", TokenType.EQUAL),
            ("c != d", TokenType.NOT_EQUAL),
            ("e < f", TokenType.LESS_THAN),
            ("g <= h", TokenType.LESS_EQUAL),
            ("i > j", TokenType.GREATER_THAN),
            ("k >= l", TokenType.GREATER_EQUAL),
            ("m && n", TokenType.AND),
            ("o || p", TokenType.OR),
        ]

        for source, expected_op in test_cases:
            expr = self._parse_expression(source)
            assert isinstance(expr, BinaryOperation)
            assert expr.operator.type == expected_op

    def test_unary_operations(self):
        """Test parsing unary operations."""
        test_cases = [
            ("-x", TokenType.MINUS),
            ("!flag", TokenType.NOT),
        ]

        for source, expected_op in test_cases:
            expr = self._parse_expression(source)
            assert isinstance(expr, UnaryOperation)
            assert expr.operator.type == expected_op

    def test_operator_precedence(self):
        """Test operator precedence in expressions."""
        # Test multiplication has higher precedence than addition
        expr = self._parse_expression("2 + 3 * 4")
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.PLUS
        assert isinstance(expr.left, Literal)
        assert isinstance(expr.right, BinaryOperation)
        assert expr.right.operator.type == TokenType.MULTIPLY

        # Test parentheses override precedence
        expr = self._parse_expression("(2 + 3) * 4")
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.MULTIPLY
        assert isinstance(expr.left, BinaryOperation)
        assert expr.left.operator.type == TokenType.PLUS

    def test_function_call(self):
        """Test parsing function calls."""
        # No arguments
        expr = self._parse_expression("print()")
        assert isinstance(expr, FunctionCall)
        assert expr.name == "print"
        assert len(expr.arguments) == 0

        # Single argument
        expr = self._parse_expression("len(arr)")
        assert isinstance(expr, FunctionCall)
        assert expr.name == "len"
        assert len(expr.arguments) == 1

        # Multiple arguments
        expr = self._parse_expression("add(1, 2, 3)")
        assert isinstance(expr, FunctionCall)
        assert expr.name == "add"
        assert len(expr.arguments) == 3

    def test_assignment(self):
        """Test parsing assignment expressions."""
        expr = self._parse_expression("x = 42")
        assert isinstance(expr, Assignment)
        assert expr.name == "x"
        assert isinstance(expr.value, Literal)
        assert expr.value.value == 42

    def test_variable_declaration(self):
        """Test parsing variable declarations."""
        # Declaration without initializer
        stmt = self._parse_statement("let x;")
        assert isinstance(stmt, VariableDeclaration)
        assert stmt.name == "x"
        assert stmt.initializer is None

        # Declaration with initializer
        stmt = self._parse_statement("let y = 10;")
        assert isinstance(stmt, VariableDeclaration)
        assert stmt.name == "y"
        assert isinstance(stmt.initializer, Literal)
        assert stmt.initializer.value == 10

    def test_function_declaration(self):
        """Test parsing function declarations."""
        # Function with no parameters
        source = """
        function greet() {
            print("Hello");
        }
        """
        stmt = self._parse_statement(source)
        assert isinstance(stmt, FunctionDeclaration)
        assert stmt.name == "greet"
        assert len(stmt.parameters) == 0
        assert len(stmt.body) == 1

        # Function with parameters
        source = """
        function add(a, b) {
            return a + b;
        }
        """
        stmt = self._parse_statement(source)
        assert isinstance(stmt, FunctionDeclaration)
        assert stmt.name == "add"
        assert stmt.parameters == ["a", "b"]
        assert len(stmt.body) == 1

    def test_if_statement(self):
        """Test parsing if statements."""
        # If without else
        source = "if (x > 0) print(x);"
        stmt = self._parse_statement(source)
        assert isinstance(stmt, IfStatement)
        assert isinstance(stmt.condition, BinaryOperation)
        assert len(stmt.then_branch) == 1
        assert stmt.else_branch is None

        # If with else
        source = "if (x > 0) print(x); else print(0);"
        stmt = self._parse_statement(source)
        assert isinstance(stmt, IfStatement)
        assert isinstance(stmt.condition, BinaryOperation)
        assert len(stmt.then_branch) == 1
        assert stmt.else_branch is not None
        assert len(stmt.else_branch) == 1

    def test_while_statement(self):
        """Test parsing while statements."""
        source = "while (x < 10) x = x + 1;"
        stmt = self._parse_statement(source)
        assert isinstance(stmt, WhileStatement)
        assert isinstance(stmt.condition, BinaryOperation)
        assert len(stmt.body) == 1

    def test_return_statement(self):
        """Test parsing return statements."""
        # Return without value
        stmt = self._parse_statement("return;")
        assert isinstance(stmt, ReturnStatement)
        assert stmt.value is None

        # Return with value
        stmt = self._parse_statement("return 42;")
        assert isinstance(stmt, ReturnStatement)
        assert isinstance(stmt.value, Literal)
        assert stmt.value.value == 42

    def test_expression_statement(self):
        """Test parsing expression statements."""
        stmt = self._parse_statement("print(\"hello\");")
        assert isinstance(stmt, ExpressionStatement)
        assert isinstance(stmt.expression, FunctionCall)

    def test_block_statement(self):
        """Test parsing block statements."""
        source = """
        {
            let x = 10;
            print(x);
        }
        """
        stmt = self._parse_statement(source)
        assert isinstance(stmt, Block)
        assert len(stmt.statements) == 2

    def test_complex_program(self):
        """Test parsing a complex program with multiple statements."""
        source = """
        let x = 10;
        
        function factorial(n) {
            if (n <= 1) {
                return 1;
            } else {
                return n * factorial(n - 1);
            }
        }
        
        let result = factorial(x);
        print(result);
        """
        program = self._parse_program(source)
        assert isinstance(program, Program)
        assert len(program.statements) == 4

    def test_associativity(self):
        """Test operator associativity."""
        # Left associative: a - b - c should be (a - b) - c
        expr = self._parse_expression("a - b - c")
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.MINUS
        assert isinstance(expr.left, BinaryOperation)
        assert expr.left.operator.type == TokenType.MINUS
        assert isinstance(expr.right, Identifier)

        # Right associative: a = b = c should be a = (b = c)
        expr = self._parse_expression("a = b = c")
        assert isinstance(expr, Assignment)
        assert expr.name == "a"
        assert isinstance(expr.value, Assignment)
        assert expr.value.name == "b"

    def test_string_literals(self):
        """Test parsing string literals with different quote types."""
        test_cases = [
            ('"hello world"', "hello world"),
            ("'single quotes'", "single quotes"),
            ('""', ""),
            ("''", ""),
            ('"with \\"quotes\\""', 'with "quotes"'),
        ]

        for source, expected in test_cases:
            expr = self._parse_expression(source)
            assert isinstance(expr, Literal)
            assert expr.value == expected

    def test_nested_expressions(self):
        """Test parsing deeply nested expressions."""
        source = "((1 + 2) * (3 - 4)) / (5 + 6)"
        expr = self._parse_expression(source)
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.DIVIDE

    def test_multiple_function_calls(self):
        """Test parsing chained function calls."""
        source = "f()()"
        expr = self._parse_expression(source)
        assert isinstance(expr, FunctionCall)
        assert isinstance(expr, FunctionCall)  # The outer call

    def test_parse_error_handling(self):
        """Test error handling for invalid syntax."""
        invalid_sources = [
            "1 +",  # Missing right operand
            "let;",  # Missing variable name
            "function { }",  # Missing function name
            "if print(x);",  # Missing condition parentheses
            "while print(x);",  # Missing condition parentheses
            "return return 5;",  # Invalid return statement
            "let x = ;",  # Missing initializer value
        ]

        for source in invalid_sources:
            with pytest.raises(ParseError):
                self._parse_program(source)

    def test_error_recovery(self):
        """Test parser error recovery and synchronization."""
        source = """
        let x = 10;
        invalid syntax here;
        let y = 20;
        """
        # Parser should recover and continue parsing after error
        program = self._parse_program(source)
        # Should have at least the valid statements
        assert len(program.statements) >= 1

    def test_line_column_info_in_errors(self):
        """Test that parse errors include line and column information."""
        source = "let x =\n\n  invalid;"
        try:
            self._parse_program(source)
            assert False, "Expected ParseError"
        except ParseError as e:
            assert hasattr(e, 'token')
            assert e.token.line >= 1
            assert e.token.column >= 1

    def test_whitespace_and_newlines(self):
        """Test that whitespace and newlines are handled correctly."""
        source = """
        
        let   x   =   10   ;
        
        
        function   test   (   )   {
            return   x   ;
        }
        
        """
        program = self._parse_program(source)
        assert len(program.statements) == 2
        assert isinstance(program.statements[0], VariableDeclaration)
        assert isinstance(program.statements[1], FunctionDeclaration)

    def test_comments_ignored(self):
        """Test that comments are properly ignored during parsing."""
        source = """
        // This is a comment
        let x = 10; // Another comment
        /* Block comment */
        function test() {
            /* Multi-line
               comment */
            return x;
        }
        """
        program = self._parse_program(source)
        assert len(program.statements) == 2

    def test_empty_blocks(self):
        """Test parsing empty blocks."""
        source = """
        function empty() {
        }
        
        if (true) {
        }
        """
        program = self._parse_program(source)
        assert len(program.statements) == 2
        assert len(program.statements[0].body) == 0
        assert len(program.statements[1].then_branch[0].statements) == 0

    def test_boolean_operators(self):
        """Test parsing boolean operators with correct precedence."""
        # AND has higher precedence than OR
        expr = self._parse_expression("a || b && c")
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.OR
        assert isinstance(expr.right, BinaryOperation)
        assert expr.right.operator.type == TokenType.AND

    def test_comparison_chains(self):
        """Test parsing comparison operator chains."""
        expr = self._parse_expression("a < b <= c")
        assert isinstance(expr, BinaryOperation)
        assert expr.operator.type == TokenType.LESS_EQUAL
        assert isinstance(expr.left, BinaryOperation)
        assert expr.left.operator.type == TokenType.LESS_THAN