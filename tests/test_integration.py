"""
Integration tests for the Teach programming language.

These tests verify the complete pipeline from source code to execution,
testing the interaction between lexer, parser, and interpreter.
"""

import pytest
from io import StringIO
from unittest.mock import patch
from teach.lexer import Lexer
from teach.parser import Parser
from teach.interpreter import Interpreter


class TestIntegration:
    """Integration test cases for the complete Teach pipeline."""

    def _run_program(self, source: str, input_values: list = None):
        """Helper to run a complete program and capture output."""
        if input_values is None:
            input_values = []
        
        # Capture stdout
        output = StringIO()
        
        with patch('sys.stdout', output), \
             patch('builtins.input', side_effect=input_values):
            
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            parser = Parser(tokens)
            program = parser.parse()
            interpreter = Interpreter()
            interpreter.interpret(program)
        
        return output.getvalue().strip()

    def test_hello_world_program(self):
        """Test the classic Hello World program."""
        source = '''
        print("Hello, World!");
        '''
        output = self._run_program(source)
        assert output == "Hello, World!"

    def test_basic_calculator(self):
        """Test a basic calculator program."""
        source = '''
        let a = 10;
        let b = 5;
        
        print("Addition:", a + b);
        print("Subtraction:", a - b);
        print("Multiplication:", a * b);
        print("Division:", a / b);
        print("Modulo:", a % b);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Addition: 15",
            "Subtraction: 5",
            "Multiplication: 50",
            "Division: 2.0",
            "Modulo: 0"
        ]
        assert output == "\n".join(expected_lines)

    def test_factorial_function(self):
        """Test factorial function implementation."""
        source = '''
        function factorial(n) {
            if (n <= 1) {
                return 1;
            } else {
                return n * factorial(n - 1);
            }
        }
        
        print("Factorial of 5:", factorial(5));
        print("Factorial of 0:", factorial(0));
        print("Factorial of 1:", factorial(1));
        '''
        output = self._run_program(source)
        expected_lines = [
            "Factorial of 5: 120",
            "Factorial of 0: 1",
            "Factorial of 1: 1"
        ]
        assert output == "\n".join(expected_lines)

    def test_fibonacci_function(self):
        """Test Fibonacci function implementation."""
        source = '''
        function fibonacci(n) {
            if (n <= 1) {
                return n;
            } else {
                return fibonacci(n - 1) + fibonacci(n - 2);
            }
        }
        
        print("Fibonacci sequence:");
        let i = 0;
        while (i < 8) {
            print(fibonacci(i));
            i = i + 1;
        }
        '''
        output = self._run_program(source)
        expected_lines = [
            "Fibonacci sequence:",
            "0", "1", "1", "2", "3", "5", "8", "13"
        ]
        assert output == "\n".join(expected_lines)

    def test_interactive_program(self):
        """Test an interactive program with user input."""
        source = '''
        let name = input("Enter your name: ");
        let age = int(input("Enter your age: "));
        
        print("Hello,", name + "!");
        print("You are", age, "years old.");
        
        if (age >= 18) {
            print("You are an adult.");
        } else {
            print("You are a minor.");
        }
        '''
        output = self._run_program(source, ["Alice", "25"])
        expected_lines = [
            "Hello, Alice!",
            "You are 25 years old.",
            "You are an adult."
        ]
        assert output == "\n".join(expected_lines)

    def test_nested_functions_and_scope(self):
        """Test nested functions and variable scoping."""
        source = '''
        let global_var = "global";
        
        function outer(x) {
            let outer_var = "outer";
            
            function inner(y) {
                return global_var + " " + outer_var + " " + x + " " + y;
            }
            
            return inner;
        }
        
        let inner_func = outer("param");
        print(inner_func("arg"));
        '''
        output = self._run_program(source)
        assert output == "global outer param arg"

    def test_loop_with_break_simulation(self):
        """Test loop with break-like behavior using conditions."""
        source = '''
        let i = 0;
        let found = false;
        
        while (i < 10 && !found) {
            if (i == 5) {
                found = true;
                print("Found target at:", i);
            } else {
                print("Checking:", i);
            }
            i = i + 1;
        }
        '''
        output = self._run_program(source)
        expected_lines = [
            "Checking: 0",
            "Checking: 1",
            "Checking: 2",
            "Checking: 3",
            "Checking: 4",
            "Found target at: 5"
        ]
        assert output == "\n".join(expected_lines)

    def test_array_like_operations(self):
        """Test array-like operations using strings."""
        source = '''
        let text = "Hello";
        print("Length:", len(text));
        print("First char:", text);  // Note: actual array access would need implementation
        '''
        output = self._run_program(source)
        expected_lines = [
            "Length: 5",
            "First char: Hello"
        ]
        assert output == "\n".join(expected_lines)

    def test_string_manipulation(self):
        """Test string manipulation operations."""
        source = '''
        let first = "Hello";
        let last = "World";
        let full = first + " " + last;
        
        print("Full name:", full);
        print("Length:", len(full));
        
        let number = 42;
        let message = "The answer is " + number;
        print(message);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Full name: Hello World",
            "Length: 11",
            "The answer is 42"
        ]
        assert output == "\n".join(expected_lines)

    def test_complex_conditional_logic(self):
        """Test complex conditional logic."""
        source = '''
        function grade_letter(score) {
            if (score >= 90) {
                return "A";
            } else if (score >= 80) {
                return "B";
            } else if (score >= 70) {
                return "C";
            } else if (score >= 60) {
                return "D";
            } else {
                return "F";
            }
        }
        
        let scores = [95, 87, 75, 62, 45];  // Simulated array
        print("Grade for 95:", grade_letter(95));
        print("Grade for 87:", grade_letter(87));
        print("Grade for 75:", grade_letter(75));
        print("Grade for 62:", grade_letter(62));
        print("Grade for 45:", grade_letter(45));
        '''
        output = self._run_program(source)
        expected_lines = [
            "Grade for 95: A",
            "Grade for 87: B",
            "Grade for 75: C",
            "Grade for 62: D",
            "Grade for 45: F"
        ]
        assert output == "\n".join(expected_lines)

    def test_mathematical_operations(self):
        """Test various mathematical operations."""
        source = '''
        let x = 10;
        let y = 3;
        
        print("Basic operations:");
        print(x, "+", y, "=", x + y);
        print(x, "-", y, "=", x - y);
        print(x, "*", y, "=", x * y);
        print(x, "/", y, "=", x / y);
        print(x, "%", y, "=", x % y);
        
        print("Comparison operations:");
        print(x, ">", y, "=", x > y);
        print(x, "<", y, "=", x < y);
        print(x, "==", y, "=", x == y);
        print(x, "!=", y, "=", x != y);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Basic operations:",
            "10 + 3 = 13",
            "10 - 3 = 7",
            "10 * 3 = 30",
            "10 / 3 = 3.3333333333333335",
            "10 % 3 = 1",
            "Comparison operations:",
            "10 > 3 = True",
            "10 < 3 = False",
            "10 == 3 = False",
            "10 != 3 = True"
        ]
        assert output == "\n".join(expected_lines)

    def test_logical_operations(self):
        """Test logical operations."""
        source = '''
        let a = true;
        let b = false;
        
        print("Logical operations:");
        print("true && true =", true && true);
        print("true && false =", true && false);
        print("false || true =", false || true);
        print("false || false =", false || false);
        print("!true =", !true);
        print("!false =", !false);
        
        print("With variables:");
        print("a && b =", a && b);
        print("a || b =", a || b);
        print("!a =", !a);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Logical operations:",
            "true && true = True",
            "true && false = False",
            "false || true = True",
            "false || false = False",
            "!true = False",
            "!false = True",
            "With variables:",
            "a && b = False",
            "a || b = True",
            "!a = False"
        ]
        assert output == "\n".join(expected_lines)

    def test_type_conversion_operations(self):
        """Test type conversion operations."""
        source = '''
        let num = 42;
        let str_num = "123";
        let float_str = "3.14";
        
        print("Type conversions:");
        print("str(42) =", str(num));
        print("int(\"123\") =", int(str_num));
        print("float(\"3.14\") =", float(float_str));
        
        let mixed = "Value: " + num;
        print("String concatenation:", mixed);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Type conversions:",
            "str(42) = 42",
            "int(\"123\") = 123",
            "float(\"3.14\") = 3.14",
            "String concatenation: Value: 42"
        ]
        assert output == "\n".join(expected_lines)

    def test_nested_control_structures(self):
        """Test nested control structures."""
        source = '''
        let i = 0;
        while (i < 3) {
            let j = 0;
            while (j < 3) {
                if (i == j) {
                    print("Diagonal:", i, j);
                } else {
                    print("Off-diagonal:", i, j);
                }
                j = j + 1;
            }
            i = i + 1;
        }
        '''
        output = self._run_program(source)
        expected_lines = [
            "Diagonal: 0 0",
            "Off-diagonal: 0 1",
            "Off-diagonal: 0 2",
            "Off-diagonal: 1 0",
            "Diagonal: 1 1",
            "Off-diagonal: 1 2",
            "Off-diagonal: 2 0",
            "Off-diagonal: 2 1",
            "Diagonal: 2 2"
        ]
        assert output == "\n".join(expected_lines)

    def test_function_returning_function(self):
        """Test functions that return other functions."""
        source = '''
        function create_adder(x) {
            function adder(y) {
                return x + y;
            }
            return adder;
        }
        
        let add5 = create_adder(5);
        let add10 = create_adder(10);
        
        print("add5(3) =", add5(3));
        print("add10(3) =", add10(3));
        '''
        output = self._run_program(source)
        expected_lines = [
            "add5(3) = 8",
            "add10(3) = 13"
        ]
        assert output == "\n".join(expected_lines)

    def test_error_handling_integration(self):
        """Test that errors are handled gracefully in the full pipeline."""
        source = '''
        print("Before error");
        let result = 10 / 0;
        print("After error");
        '''
        output = self._run_program(source)
        assert "Before error" in output
        assert "Runtime error: Division by zero" in output
        # Note: execution stops after error, so "After error" won't appear

    def test_comprehensive_program(self):
        """Test a comprehensive program that uses many language features."""
        source = '''
        // Comprehensive test program
        let global_counter = 0;
        
        function increment() {
            global_counter = global_counter + 1;
            return global_counter;
        }
        
        function is_even(n) {
            return n % 2 == 0;
        }
        
        function process_numbers(start, end) {
            let i = start;
            let even_count = 0;
            let odd_count = 0;
            
            while (i <= end) {
                increment();
                
                if (is_even(i)) {
                    even_count = even_count + 1;
                } else {
                    odd_count = odd_count + 1;
                }
                
                i = i + 1;
            }
            
            print("Processed numbers from", start, "to", end);
            print("Even count:", even_count);
            print("Odd count:", odd_count);
            print("Total function calls:", global_counter);
            
            return even_count + odd_count;
        }
        
        let total = process_numbers(1, 10);
        print("Total numbers processed:", total);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Processed numbers from 1 to 10",
            "Even count: 5",
            "Odd count: 5",
            "Total function calls: 10",
            "Total numbers processed: 10"
        ]
        assert output == "\n".join(expected_lines)

    def test_existing_example_programs(self):
        """Test the existing example programs in the repository."""
        # Test hello.teach
        hello_source = '''
        print("Hello, World!");
        '''
        output = self._run_program(hello_source)
        assert output == "Hello, World!"

        # Test basic calculator functionality
        calc_source = '''
        let a = 10;
        let b = 5;
        print("Sum:", a + b);
        print("Product:", a * b);
        '''
        output = self._run_program(calc_source)
        expected_lines = [
            "Sum: 15",
            "Product: 50"
        ]
        assert output == "\n".join(expected_lines)

    def test_whitespace_and_formatting_tolerance(self):
        """Test that the interpreter handles various whitespace and formatting."""
        source = '''
        
        
        let    x    =    10    ;
        
        
        function    test    (    a    ,    b    )    {
            return    a    +    b    ;
        }
        
        
        print    (    "Result:"    ,    test    (    x    ,    5    )    )    ;
        
        
        '''
        output = self._run_program(source)
        assert output == "Result: 15"

    def test_comment_handling_in_integration(self):
        """Test that comments are properly handled in the full pipeline."""
        source = '''
        // This is a single-line comment
        let x = 10; // Another comment
        
        /* This is a
           multi-line comment */
        function test() {
            /* Another block comment */
            return x * 2;
        }
        
        print("Result:", test()); // Final comment
        '''
        output = self._run_program(source)
        assert output == "Result: 20"