"""
Tests for array functionality in the Teach language.
"""

import pytest
from teach.lexer import Lexer
from teach.parser import Parser, ArrayLiteral, ArrayAccess, ArrayAssignment
from teach.interpreter import Interpreter, RuntimeError


class TestArrays:
    """Test cases for array functionality."""

    def _parse_expression(self, source: str):
        """Helper to parse a single expression."""
        lexer = Lexer(source + ";")
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        return program.statements[0].expression

    def _execute_program(self, source: str):
        """Helper to execute a program and return the interpreter."""
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        interpreter = Interpreter()
        interpreter.interpret(program)
        return interpreter

    def test_array_literal_parsing(self):
        """Test parsing array literals."""
        # Empty array
        expr = self._parse_expression("[]")
        assert isinstance(expr, ArrayLiteral)
        assert len(expr.elements) == 0

        # Single element array
        expr = self._parse_expression("[42]")
        assert isinstance(expr, ArrayLiteral)
        assert len(expr.elements) == 1

        # Multiple elements
        expr = self._parse_expression("[1, 2, 3]")
        assert isinstance(expr, ArrayLiteral)
        assert len(expr.elements) == 3

        # Mixed types
        expr = self._parse_expression('[1, "hello", true]')
        assert isinstance(expr, ArrayLiteral)
        assert len(expr.elements) == 3

    def test_array_access_parsing(self):
        """Test parsing array access."""
        expr = self._parse_expression("arr[0]")
        assert isinstance(expr, ArrayAccess)
        assert hasattr(expr, 'array')
        assert hasattr(expr, 'index')

        # Nested access
        expr = self._parse_expression("matrix[0][1]")
        assert isinstance(expr, ArrayAccess)
        assert isinstance(expr.array, ArrayAccess)

    def test_array_assignment_parsing(self):
        """Test parsing array assignment."""
        expr = self._parse_expression("arr[0] = 42")
        assert isinstance(expr, ArrayAssignment)
        assert hasattr(expr, 'array')
        assert hasattr(expr, 'index')
        assert hasattr(expr, 'value')

    def test_array_literal_evaluation(self):
        """Test evaluating array literals."""
        interpreter = self._execute_program("let arr = [1, 2, 3];")
        arr = interpreter.environment.get("arr")
        assert isinstance(arr, list)
        assert arr == [1, 2, 3]

        # Empty array
        interpreter = self._execute_program("let empty = [];")
        empty = interpreter.environment.get("empty")
        assert isinstance(empty, list)
        assert empty == []

        # Mixed types
        interpreter = self._execute_program('let mixed = [1, "hello", true];')
        mixed = interpreter.environment.get("mixed")
        assert isinstance(mixed, list)
        assert mixed == [1, "hello", True]

    def test_array_access_evaluation(self):
        """Test evaluating array access."""
        source = """
        let arr = [10, 20, 30];
        let first = arr[0];
        let second = arr[1];
        let third = arr[2];
        """
        interpreter = self._execute_program(source)
        assert interpreter.environment.get("first") == 10
        assert interpreter.environment.get("second") == 20
        assert interpreter.environment.get("third") == 30

    def test_array_assignment_evaluation(self):
        """Test evaluating array assignment."""
        source = """
        let arr = [1, 2, 3];
        arr[1] = 99;
        """
        interpreter = self._execute_program(source)
        arr = interpreter.environment.get("arr")
        assert arr == [1, 99, 3]

    def test_nested_array_access(self):
        """Test nested array access."""
        source = """
        let matrix = [[1, 2], [3, 4]];
        let val = matrix[0][1];
        """
        interpreter = self._execute_program(source)
        assert interpreter.environment.get("val") == 2

    def test_array_bounds_checking(self):
        """Test array bounds checking."""
        source = """
        let arr = [1, 2, 3];
        let val = arr[5];  // Out of bounds
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "out of bounds" in str(exc_info.value).lower()

        # Negative index
        source = """
        let arr = [1, 2, 3];
        let val = arr[-1];
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "out of bounds" in str(exc_info.value).lower()

    def test_array_type_checking(self):
        """Test array type checking."""
        # Non-array access
        source = """
        let x = 42;
        let val = x[0];
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "requires an array" in str(exc_info.value).lower()

        # Non-integer index
        source = """
        let arr = [1, 2, 3];
        let val = arr["hello"];
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "must be a number" in str(exc_info.value).lower()

    def test_array_with_expressions(self):
        """Test arrays with complex expressions."""
        source = """
        let x = 5;
        let y = 10;
        let arr = [x + 1, y * 2, x + y];
        """
        interpreter = self._execute_program(source)
        arr = interpreter.environment.get("arr")
        assert arr == [6, 20, 15]

    def test_array_access_with_expressions(self):
        """Test array access with expression indices."""
        source = """
        let arr = [10, 20, 30];
        let index = 1;
        let val = arr[index + 1];
        """
        interpreter = self._execute_program(source)
        assert interpreter.environment.get("val") == 30

    def test_array_in_function_calls(self):
        """Test arrays in function calls."""
        source = """
        let arr = [1, 2, 3];
        let length = len(arr);
        """
        interpreter = self._execute_program(source)
        assert interpreter.environment.get("length") == 3

    def test_array_educational_error_messages(self):
        """Test educational error messages for arrays."""
        # Out of bounds with helpful message
        source = """
        let arr = [1, 2, 3];
        let val = arr[5];
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        error_msg = str(exc_info.value).lower()
        assert "5" in error_msg
        assert "3 elements" in error_msg
        assert "0-2" in error_msg

    def test_empty_array_bounds(self):
        """Test bounds checking on empty arrays."""
        source = """
        let arr = [];
        let val = arr[0];
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "out of bounds" in str(exc_info.value).lower()

    def test_array_assignment_bounds(self):
        """Test bounds checking on array assignment."""
        source = """
        let arr = [1, 2, 3];
        arr[5] = 99;
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "out of bounds" in str(exc_info.value).lower()

    def test_array_assignment_type_checking(self):
        """Test type checking on array assignment."""
        # Non-array assignment
        source = """
        let x = 42;
        x[0] = 99;
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "requires an array" in str(exc_info.value).lower()

        # Non-integer index in assignment
        source = """
        let arr = [1, 2, 3];
        arr["hello"] = 99;
        """
        with pytest.raises(RuntimeError) as exc_info:
            self._execute_program(source)
        assert "must be a number" in str(exc_info.value).lower()
