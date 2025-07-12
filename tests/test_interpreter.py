"""
Tests for the Teach interpreter.
"""

import pytest
from io import StringIO
from unittest.mock import patch, MagicMock
from teach.lexer import Lexer
from teach.parser import Parser
from teach.interpreter import Interpreter, RuntimeError, Environment, TeachFunction


class TestInterpreter:
    """Test cases for the Interpreter class."""

    def _interpret(self, source: str, input_values: list = None):
        """Helper to interpret source code."""
        if input_values is None:
            input_values = []
        
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        interpreter = Interpreter()
        
        # Mock input function if input values provided
        if input_values:
            with patch('builtins.input', side_effect=input_values):
                interpreter.interpret(program)
        else:
            interpreter.interpret(program)
        
        return interpreter

    def _evaluate_expression(self, source: str):
        """Helper to evaluate a single expression."""
        interpreter = self._interpret(f"let result = {source};")
        return interpreter.globals.get("result")

    def test_literal_evaluation(self):
        """Test evaluation of literal values."""
        test_cases = [
            ("42", 42),
            ("3.14", 3.14),
            ("true", True),
            ("false", False),
            ('"hello"', "hello"),
            ("'world'", "world"),
        ]

        for source, expected in test_cases:
            result = self._evaluate_expression(source)
            assert result == expected

    def test_arithmetic_operations(self):
        """Test arithmetic operations."""
        test_cases = [
            ("5 + 3", 8),
            ("10 - 4", 6),
            ("6 * 7", 42),
            ("15 / 3", 5.0),
            ("17 % 5", 2),
            ("-5", -5),
            ("-(3 + 2)", -5),
        ]

        for source, expected in test_cases:
            result = self._evaluate_expression(source)
            assert result == expected

    def test_string_operations(self):
        """Test string operations."""
        test_cases = [
            ('"hello" + " world"', "hello world"),
            ('"Count: " + 42', "Count: 42"),
            ('5 + " items"', "5 items"),
        ]

        for source, expected in test_cases:
            result = self._evaluate_expression(source)
            assert result == expected

    def test_comparison_operations(self):
        """Test comparison operations."""
        test_cases = [
            ("5 > 3", True),
            ("2 >= 2", True),
            ("4 < 7", True),
            ("6 <= 6", True),
            ("5 == 5", True),
            ("3 != 7", True),
            ("'a' == 'a'", True),
            ("'a' != 'b'", True),
        ]

        for source, expected in test_cases:
            result = self._evaluate_expression(source)
            assert result == expected

    def test_logical_operations(self):
        """Test logical operations."""
        test_cases = [
            ("true && true", True),
            ("true && false", False),
            ("false || true", True),
            ("false || false", False),
            ("!true", False),
            ("!false", True),
            ("!(5 > 3)", False),
        ]

        for source, expected in test_cases:
            result = self._evaluate_expression(source)
            assert result == expected

    def test_variable_declaration_and_access(self):
        """Test variable declaration and access."""
        source = """
        let x = 10;
        let y = x + 5;
        let z;
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("x") == 10
        assert interpreter.globals.get("y") == 15
        assert interpreter.globals.get("z") is None

    def test_variable_assignment(self):
        """Test variable assignment."""
        source = """
        let x = 10;
        x = 20;
        x = x + 5;
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("x") == 25

    def test_function_declaration_and_call(self):
        """Test function declaration and calling."""
        source = """
        function add(a, b) {
            return a + b;
        }
        
        let result = add(5, 3);
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == 8

    def test_function_with_no_parameters(self):
        """Test function with no parameters."""
        source = """
        function greet() {
            return "Hello, World!";
        }
        
        let message = greet();
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("message") == "Hello, World!"

    def test_function_with_no_return(self):
        """Test function with no return value."""
        source = """
        function doNothing() {
            let x = 5;
        }
        
        let result = doNothing();
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") is None

    def test_function_scope(self):
        """Test function variable scoping."""
        source = """
        let global_var = "global";
        
        function test() {
            let local_var = "local";
            return global_var + " " + local_var;
        }
        
        let result = test();
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == "global local"
        
        # Local variable should not be accessible outside function
        with pytest.raises(RuntimeError):
            interpreter.globals.get("local_var")

    def test_function_parameter_shadowing(self):
        """Test that function parameters shadow outer variables."""
        source = """
        let x = "outer";
        
        function test(x) {
            return x + " modified";
        }
        
        let result = test("inner");
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == "inner modified"
        assert interpreter.globals.get("x") == "outer"  # Outer variable unchanged

    def test_recursive_function(self):
        """Test recursive function calls."""
        source = """
        function factorial(n) {
            if (n <= 1) {
                return 1;
            } else {
                return n * factorial(n - 1);
            }
        }
        
        let result = factorial(5);
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == 120

    def test_if_statement(self):
        """Test if statement execution."""
        source = """
        let x = 5;
        let result = 0;
        
        if (x > 0) {
            result = 1;
        }
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == 1

    def test_if_else_statement(self):
        """Test if-else statement execution."""
        source = """
        let x = -5;
        let result = 0;
        
        if (x > 0) {
            result = 1;
        } else {
            result = -1;
        }
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == -1

    def test_while_loop(self):
        """Test while loop execution."""
        source = """
        let i = 0;
        let sum = 0;
        
        while (i < 5) {
            sum = sum + i;
            i = i + 1;
        }
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("sum") == 10
        assert interpreter.globals.get("i") == 5

    def test_nested_blocks(self):
        """Test nested block scoping."""
        source = """
        let x = 1;
        
        {
            let y = 2;
            {
                let z = 3;
                x = x + y + z;
            }
        }
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("x") == 6

    def test_built_in_functions(self):
        """Test built-in functions."""
        with patch('builtins.print') as mock_print:
            source = """
            print("Hello", "World");
            let length = len("test");
            let str_val = str(42);
            let int_val = int("123");
            let float_val = float("3.14");
            """
            interpreter = self._interpret(source)
            
            mock_print.assert_called_once_with("Hello World")
            assert interpreter.globals.get("length") == 4
            assert interpreter.globals.get("str_val") == "42"
            assert interpreter.globals.get("int_val") == 123
            assert interpreter.globals.get("float_val") == 3.14

    def test_input_function(self):
        """Test input function."""
        source = """
        let name = input("Enter name: ");
        let age = int(input("Enter age: "));
        """
        interpreter = self._interpret(source, ["Alice", "25"])
        
        assert interpreter.globals.get("name") == "Alice"
        assert interpreter.globals.get("age") == 25

    def test_division_by_zero(self):
        """Test division by zero error handling."""
        source = """
        let result = 10 / 0;
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            mock_print.assert_called_once_with("Runtime error: Division by zero")

    def test_undefined_variable_error(self):
        """Test undefined variable error handling."""
        source = """
        let x = undefined_var;
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            mock_print.assert_called_once_with("Runtime error: Undefined variable 'undefined_var'")

    def test_function_arity_error(self):
        """Test function arity error handling."""
        source = """
        function add(a, b) {
            return a + b;
        }
        
        let result = add(5);
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            assert mock_print.called
            call_args = mock_print.call_args[0][0]
            assert "Runtime error:" in call_args
            assert "Expected 2 arguments" in call_args

    def test_call_non_function_error(self):
        """Test calling non-function error handling."""
        source = """
        let x = 5;
        let result = x();
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            assert mock_print.called
            call_args = mock_print.call_args[0][0]
            assert "Runtime error:" in call_args
            assert "is not a function" in call_args

    def test_assignment_to_undefined_variable(self):
        """Test assignment to undefined variable error."""
        source = """
        undefined_var = 10;
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            mock_print.assert_called_once_with("Runtime error: Undefined variable 'undefined_var'")

    def test_truthiness(self):
        """Test truthiness evaluation."""
        test_cases = [
            ("true", True),
            ("false", False),
            ("0", False),
            ("1", True),
            ("-1", True),
            ('""', False),
            ('"hello"', True),
        ]

        for source, expected in test_cases:
            result_source = f"""
            let result = false;
            if ({source}) {{
                result = true;
            }}
            """
            interpreter = self._interpret(result_source)
            assert interpreter.globals.get("result") == expected

    def test_string_concatenation_with_numbers(self):
        """Test string concatenation with numbers."""
        source = """
        let msg = "Count: " + 42;
        let msg2 = 100 + " items";
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("msg") == "Count: 42"
        assert interpreter.globals.get("msg2") == "100 items"

    def test_built_in_len_function(self):
        """Test built-in len function with different types."""
        source = """
        let str_len = len("hello");
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("str_len") == 5

    def test_built_in_type_conversion_errors(self):
        """Test built-in type conversion error handling."""
        source = """
        let invalid_int = int("not_a_number");
        """
        with patch('builtins.print') as mock_print:
            self._interpret(source)
            assert mock_print.called
            call_args = mock_print.call_args[0][0]
            assert "Runtime error:" in call_args
            assert "Cannot convert" in call_args

    def test_complex_expression_evaluation(self):
        """Test complex expression evaluation."""
        source = """
        let a = 5;
        let b = 3;
        let c = 2;
        let result = (a + b) * c - (a % b);
        """
        interpreter = self._interpret(source)
        
        # (5 + 3) * 2 - (5 % 3) = 8 * 2 - 2 = 16 - 2 = 14
        assert interpreter.globals.get("result") == 14

    def test_function_closure(self):
        """Test function closure behavior."""
        source = """
        let outer_var = "outer";
        
        function outer_function() {
            let middle_var = "middle";
            
            function inner_function() {
                return outer_var + " " + middle_var;
            }
            
            return inner_function();
        }
        
        let result = outer_function();
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result") == "outer middle"

    def test_multiple_return_statements(self):
        """Test multiple return statements in a function."""
        source = """
        function test(x) {
            if (x > 0) {
                return "positive";
            }
            if (x < 0) {
                return "negative";
            }
            return "zero";
        }
        
        let result1 = test(5);
        let result2 = test(-3);
        let result3 = test(0);
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("result1") == "positive"
        assert interpreter.globals.get("result2") == "negative"
        assert interpreter.globals.get("result3") == "zero"

    def test_expression_statements(self):
        """Test expression statements (expressions used as statements)."""
        source = """
        let x = 0;
        x = x + 1;  // This is an expression statement
        5 + 3;      // This expression is evaluated but result is discarded
        """
        interpreter = self._interpret(source)
        
        assert interpreter.globals.get("x") == 1

    def test_environment_class(self):
        """Test Environment class functionality."""
        env = Environment()
        
        # Test define and get
        env.define("x", 10)
        assert env.get("x") == 10
        
        # Test assign
        env.assign("x", 20)
        assert env.get("x") == 20
        
        # Test undefined variable
        with pytest.raises(RuntimeError):
            env.get("undefined")
        
        # Test assign to undefined variable
        with pytest.raises(RuntimeError):
            env.assign("undefined", 5)

    def test_nested_environments(self):
        """Test nested environment scoping."""
        outer = Environment()
        inner = Environment(outer)
        
        outer.define("x", 10)
        inner.define("y", 20)
        
        # Inner can access outer variables
        assert inner.get("x") == 10
        assert inner.get("y") == 20
        
        # Outer cannot access inner variables
        with pytest.raises(RuntimeError):
            outer.get("y")
        
        # Inner can shadow outer variables
        inner.define("x", 30)
        assert inner.get("x") == 30
        assert outer.get("x") == 10

    def test_teach_function_class(self):
        """Test TeachFunction class functionality."""
        # Create a mock function declaration
        from teach.parser import FunctionDeclaration, ReturnStatement, Literal
        
        body = [ReturnStatement(Literal(42))]
        func_decl = FunctionDeclaration("test", ["param"], body)
        env = Environment()
        
        func = TeachFunction(func_decl, env)
        interpreter = Interpreter()
        
        # Test calling function
        result = func.call(interpreter, [10])
        assert result == 42
        
        # Test arity checking
        with pytest.raises(RuntimeError):
            func.call(interpreter, [])  # Too few arguments
        
        with pytest.raises(RuntimeError):
            func.call(interpreter, [1, 2, 3])  # Too many arguments