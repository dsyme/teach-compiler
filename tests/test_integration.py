"""
Integration tests for the Teach interpreter.
"""

import pytest
from io import StringIO
import sys
from teach.lexer import Lexer
from teach.parser import Parser
from teach.interpreter import Interpreter, RuntimeError


class TestIntegration:
    """Integration tests for the complete Teach interpreter."""

    def _run_program(self, source: str) -> str:
        """Run a program and capture its output."""
        # Capture stdout
        old_stdout = sys.stdout
        sys.stdout = captured_output = StringIO()
        
        try:
            lexer = Lexer(source)
            tokens = lexer.tokenize()
            parser = Parser(tokens)
            program = parser.parse()
            interpreter = Interpreter()
            interpreter.interpret(program)
            
            return captured_output.getvalue().strip()
        finally:
            sys.stdout = old_stdout

    def test_hello_world(self):
        """Test the classic Hello, World! program."""
        source = 'print("Hello, World!");'
        output = self._run_program(source)
        assert output == "Hello, World!"

    def test_variable_operations(self):
        """Test variable declarations and operations."""
        source = '''
        let x = 10;
        let y = 5;
        let sum = x + y;
        let product = x * y;
        print("Sum:", sum);
        print("Product:", product);
        '''
        output = self._run_program(source)
        expected_lines = ["Sum: 15", "Product: 50"]
        assert output == "\n".join(expected_lines)

    def test_function_definition_and_call(self):
        """Test function definition and calling."""
        source = '''
        function greet(name) {
            print("Hello,", name);
        }
        
        greet("Alice");
        greet("Bob");
        '''
        output = self._run_program(source)
        expected_lines = ["Hello, Alice", "Hello, Bob"]
        assert output == "\n".join(expected_lines)

    def test_function_with_return_value(self):
        """Test function with return value."""
        source = '''
        function add(a, b) {
            return a + b;
        }
        
        let result = add(3, 7);
        print("3 + 7 =", result);
        '''
        output = self._run_program(source)
        assert output == "3 + 7 = 10"

    def test_conditional_statements(self):
        """Test if-else statements."""
        source = '''
        let age = 18;
        
        if (age >= 18) {
            print("You are an adult");
        } else {
            print("You are a minor");
        }
        
        let score = 85;
        if (score >= 90) {
            print("Grade: A");
        } else if (score >= 80) {
            print("Grade: B");
        } else {
            print("Grade: C");
        }
        '''
        output = self._run_program(source)
        expected_lines = ["You are an adult", "Grade: B"]
        assert output == "\n".join(expected_lines)

    def test_loop_statements(self):
        """Test while loops."""
        source = '''
        let i = 1;
        while (i <= 3) {
            print("Count:", i);
            i = i + 1;
        }
        '''
        output = self._run_program(source)
        expected_lines = ["Count: 1", "Count: 2", "Count: 3"]
        assert output == "\n".join(expected_lines)

    def test_nested_function_calls(self):
        """Test nested function calls."""
        source = '''
        function square(x) {
            return x * x;
        }
        
        function add(a, b) {
            return a + b;
        }
        
        let result = add(square(3), square(4));
        print("3² + 4² =", result);
        '''
        output = self._run_program(source)
        assert output == "3² + 4² = 25"

    def test_recursion(self):
        """Test recursive functions."""
        source = '''
        function factorial(n) {
            if (n <= 1) {
                return 1;
            } else {
                return n * factorial(n - 1);
            }
        }
        
        print("5! =", factorial(5));
        '''
        output = self._run_program(source)
        assert output == "5! = 120"

    def test_scope_and_closure(self):
        """Test variable scope and closure."""
        source = '''
        let global_var = "global";
        
        function outer() {
            let outer_var = "outer";
            
            function inner() {
                print("Inner can access:", outer_var);
                print("Inner can access:", global_var);
            }
            
            inner();
        }
        
        outer();
        '''
        output = self._run_program(source)
        expected_lines = [
            "Inner can access: outer",
            "Inner can access: global"
        ]
        assert output == "\n".join(expected_lines)

    def test_built_in_functions(self):
        """Test built-in functions."""
        source = '''
        let text = "Hello";
        print("Length of text:", len(text));
        print("Text as string:", str(text));
        print("Number as int:", int("42"));
        print("Number as float:", float("3.14"));
        '''
        output = self._run_program(source)
        expected_lines = [
            "Length of text: 5",
            "Text as string: Hello",
            "Number as int: 42",
            "Number as float: 3.14"
        ]
        assert output == "\n".join(expected_lines)

    def test_boolean_operations(self):
        """Test boolean operations and logical operators."""
        source = '''
        let x = true;
        let y = false;
        
        print("x and y:", x and y);
        print("x or y:", x or y);
        print("not x:", not x);
        print("not y:", not y);
        '''
        output = self._run_program(source)
        expected_lines = [
            "x and y: False",
            "x or y: True",
            "not x: False",
            "not y: True"
        ]
        assert output == "\n".join(expected_lines)

    def test_complex_expression_evaluation(self):
        """Test complex mathematical expressions."""
        source = '''
        let result = (5 + 3) * 2 - 1;
        print("(5 + 3) * 2 - 1 =", result);
        
        let x = 10;
        let y = 3;
        print("10 / 3 =", x / y);
        print("10 % 3 =", x % y);
        '''
        output = self._run_program(source)
        expected_lines = [
            "(5 + 3) * 2 - 1 = 15",
            "10 / 3 = 3.3333333333333335",
            "10 % 3 = 1"
        ]
        assert output == "\n".join(expected_lines)

    def test_string_operations(self):
        """Test string concatenation and operations."""
        source = '''
        let first = "Hello";
        let second = "World";
        let greeting = first + ", " + second + "!";
        print(greeting);
        '''
        output = self._run_program(source)
        assert output == "Hello, World!"

    def test_array_operations(self):
        """Test array operations."""
        source = '''
        let arr = [1, 2, 3, 4, 5];
        print("Length:", len(arr));
        print("First element:", arr[0]);
        print("Last element:", arr[4]);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Length: 5",
            "First element: 1",
            "Last element: 5"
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
        '''
        output = self._run_program(source)
        expected_lines = [
            "Full name: Hello World",
            "Length: 11"
        ]
        assert output == "\n".join(expected_lines)

    def test_comparison_operators(self):
        """Test comparison operators."""
        source = '''
        let a = 5;
        let b = 10;
        
        print("a < b:", a < b);
        print("a > b:", a > b);
        print("a <= b:", a <= b);
        print("a >= b:", a >= b);
        print("a == b:", a == b);
        print("a != b:", a != b);
        '''
        output = self._run_program(source)
        expected_lines = [
            "a < b: True",
            "a > b: False",
            "a <= b: True",
            "a >= b: False",
            "a == b: False",
            "a != b: True"
        ]
        assert output == "\n".join(expected_lines)

    def test_algorithm_implementation(self):
        """Test a simple algorithm implementation."""
        source = '''
        function findMax(arr) {
            let max = arr[0];
            let i = 1;
            while (i < len(arr)) {
                if (arr[i] > max) {
                    max = arr[i];
                }
                i = i + 1;
            }
            return max;
        }
        
        let numbers = [3, 1, 4, 1, 5, 9, 2, 6];
        let maximum = findMax(numbers);
        print("Maximum value:", maximum);
        '''
        output = self._run_program(source)
        assert output == "Maximum value: 9"

    def test_practical_example(self):
        """Test a practical programming example."""
        source = '''
        function isPrime(n) {
            if (n <= 1) {
                return false;
            }
            if (n <= 3) {
                return true;
            }
            if (n % 2 == 0 or n % 3 == 0) {
                return false;
            }
            
            let i = 5;
            while (i * i <= n) {
                if (n % i == 0 or n % (i + 2) == 0) {
                    return false;
                }
                i = i + 6;
            }
            return true;
        }
        
        let num = 17;
        if (isPrime(num)) {
            print(num, "is prime");
        } else {
            print(num, "is not prime");
        }
        '''
        output = self._run_program(source)
        assert output == "17 is prime"

    def test_search_algorithm(self):
        """Test a search algorithm implementation."""
        source = '''
        function linearSearch(arr, target) {
            let i = 0;
            while (i < len(arr)) {
                if (arr[i] == target) {
                    return i;
                }
                i = i + 1;
            }
            return -1;
        }
        
        let data = [10, 20, 30, 40, 50];
        let target = 30;
        let index = linearSearch(data, target);
        
        if (index != -1) {
            print("Found target at:", index);
        } else {
            print("Target not found");
        }
        '''
        output = self._run_program(source)
        expected_lines = [
            "Found target at: 2"
        ]
        assert output == "\n".join(expected_lines)

    def test_edge_cases(self):
        """Test edge cases and error handling."""
        # Test division by zero
        source = '''
        let result = 10 / 0;
        print(result);
        '''
        output = self._run_program(source)
        assert "Runtime error" in output

        # Test undefined variable
        source = '''
        print(undefinedVariable);
        '''
        output = self._run_program(source)
        assert "Runtime error" in output

    def test_function_parameter_mismatch(self):
        """Test function parameter count mismatch."""
        source = '''
        function add(a, b) {
            return a + b;
        }
        
        let result = add(5);
        print(result);
        '''
        output = self._run_program(source)
        assert "Runtime error" in output

    def test_comments_and_whitespace(self):
        """Test that comments and whitespace are handled correctly."""
        source = '''
        // This is a comment
        let x = 10; // Another comment
        
        /* Multi-line
           comment */
        function test() {
            return x * 2;
        }
        
        print("Result:", test());
        '''
        output = self._run_program(source)
        assert output == "Result: 20"

    def test_empty_program(self):
        """Test empty program execution."""
        source = ""
        output = self._run_program(source)
        assert output == ""

    def test_calculator_example(self):
        """Test a simple calculator implementation."""
        source = '''
        function calculate(op, a, b) {
            if (op == "+") {
                return a + b;
            } else if (op == "-") {
                return a - b;
            } else if (op == "*") {
                return a * b;
            } else if (op == "/") {
                if (b == 0) {
                    print("Error: Division by zero");
                    return 0;
                }
                return a / b;
            } else {
                print("Error: Unknown operator");
                return 0;
            }
        }
        
        print("5 + 3 =", calculate("+", 5, 3));
        print("10 - 4 =", calculate("-", 10, 4));
        print("6 * 7 =", calculate("*", 6, 7));
        print("15 / 3 =", calculate("/", 15, 3));
        '''
        output = self._run_program(source)
        expected_lines = [
            "5 + 3 = 8",
            "10 - 4 = 6",
            "6 * 7 = 42",
            "15 / 3 = 5.0"
        ]
        assert output == "\n".join(expected_lines)

    def test_array_processing_example(self):
        """Test array processing with functions."""
        source = '''
        function sum(arr) {
            let total = 0;
            let i = 0;
            while (i < len(arr)) {
                total = total + arr[i];
                i = i + 1;
            }
            return total;
        }
        
        function average(arr) {
            return sum(arr) / len(arr);
        }
        
        let scores = [95, 87, 92, 78, 85];
        print("Total:", sum(scores));
        print("Average:", average(scores));
        '''
        output = self._run_program(source)
        expected_lines = [
            "Total: 437",
            "Average: 87.4"
        ]
        assert output == "\n".join(expected_lines)

    def test_string_processing_example(self):
        """Test string processing functions."""
        source = '''
        function countVowels(text) {
            let count = 0;
            let i = 0;
            while (i < len(text)) {
                let char = text; // Note: This would need proper character access
                i = i + 1;
            }
            return count;
        }
        
        let sentence = "Hello World";
        print("Text:", sentence);
        print("Length:", len(sentence));
        // print("Vowels:", countVowels(sentence));
        '''
        output = self._run_program(source)
        expected_lines = [
            "Text: Hello World",
            "Length: 11"
        ]
        assert output == "\n".join(expected_lines)

    def test_educational_examples(self):
        """Test educational programming examples."""
        source = '''
        // Simple interest calculation
        function simpleInterest(principal, rate, time) {
            return (principal * rate * time) / 100;
        }
        
        let principal = 1000;
        let rate = 5;
        let time = 2;
        let interest = simpleInterest(principal, rate, time);
        
        print("Principal:", principal);
        print("Rate:", rate, "%");
        print("Time:", time, "years");
        print("Simple Interest:", interest);
        print("Total Amount:", principal + interest);
        '''
        output = self._run_program(source)
        expected_lines = [
            "Principal: 1000",
            "Rate: 5 %",
            "Time: 2 years",
            "Simple Interest: 100.0",
            "Total Amount: 1100.0"
        ]
        assert output == "\n".join(expected_lines)

    def test_fibonacci_sequence(self):
        """Test Fibonacci sequence generation."""
        source = '''
        function fibonacci(n) {
            if (n <= 1) {
                return n;
            }
            return fibonacci(n - 1) + fibonacci(n - 2);
        }
        
        print("Fibonacci sequence (first 8 numbers):");
        let i = 0;
        while (i < 8) {
            print("F(", i, ") =", fibonacci(i));
            i = i + 1;
        }
        '''
        output = self._run_program(source)
        expected_lines = [
            "Fibonacci sequence (first 8 numbers):",
            "F( 0 ) = 0",
            "F( 1 ) = 1",
            "F( 2 ) = 1",
            "F( 3 ) = 2",
            "F( 4 ) = 3",
            "F( 5 ) = 5",
            "F( 6 ) = 8",
            "F( 7 ) = 13"
        ]
        assert output == "\n".join(expected_lines)
