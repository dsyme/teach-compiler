#!/usr/bin/env python3
"""
Unit tests for the Teach programming language interpreter
"""

import unittest
import sys
import os
from io import StringIO

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from teach import Lexer, Parser, Interpreter, TeachError, TokenType

class TestLexer(unittest.TestCase):
    """Test the lexer/tokenizer"""
    
    def test_basic_tokens(self):
        """Test basic token recognition"""
        lexer = Lexer("function main() { print(\"Hello\"); }")
        tokens = lexer.tokenize()
        
        expected_types = [
            TokenType.FUNCTION,
            TokenType.IDENTIFIER,
            TokenType.LPAREN,
            TokenType.RPAREN,
            TokenType.LBRACE,
            TokenType.IDENTIFIER,
            TokenType.LPAREN,
            TokenType.STRING,
            TokenType.RPAREN,
            TokenType.SEMICOLON,
            TokenType.RBRACE,
            TokenType.EOF
        ]
        
        actual_types = [token.type for token in tokens if token.type != TokenType.COMMENT]
        self.assertEqual(actual_types, expected_types)
    
    def test_numbers(self):
        """Test number tokenization"""
        lexer = Lexer("123 45.67 0")
        tokens = lexer.tokenize()
        
        number_tokens = [t for t in tokens if t.type == TokenType.NUMBER]
        self.assertEqual(len(number_tokens), 3)
        self.assertEqual(number_tokens[0].value, "123")
        self.assertEqual(number_tokens[1].value, "45.67")
        self.assertEqual(number_tokens[2].value, "0")
    
    def test_strings(self):
        """Test string tokenization"""
        lexer = Lexer('"Hello, World!" "Test\\nString"')
        tokens = lexer.tokenize()
        
        string_tokens = [t for t in tokens if t.type == TokenType.STRING]
        self.assertEqual(len(string_tokens), 2)
        self.assertEqual(string_tokens[0].value, "Hello, World!")
        self.assertEqual(string_tokens[1].value, "Test\nString")
    
    def test_comments(self):
        """Test comment tokenization"""
        lexer = Lexer("// This is a comment\nfunction main() {}")
        tokens = lexer.tokenize()
        
        comment_tokens = [t for t in tokens if t.type == TokenType.COMMENT]
        self.assertEqual(len(comment_tokens), 1)
        self.assertEqual(comment_tokens[0].value, " This is a comment")


class TestParser(unittest.TestCase):
    """Test the parser"""
    
    def test_function_definition(self):
        """Test parsing function definitions"""
        source = "function add(a, b) { return a + b; }"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        
        self.assertEqual(len(ast.statements), 1)
        func_def = ast.statements[0]
        self.assertEqual(func_def.name, "add")
        self.assertEqual(func_def.params, ["a", "b"])
        self.assertEqual(len(func_def.body), 1)
    
    def test_function_call(self):
        """Test parsing function calls"""
        source = "print(\"Hello\", 42);"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        
        self.assertEqual(len(ast.statements), 1)
        func_call = ast.statements[0]
        self.assertEqual(func_call.name, "print")
        self.assertEqual(len(func_call.args), 2)
    
    def test_assignment(self):
        """Test parsing assignments"""
        source = "x = 10 + 5;"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        
        self.assertEqual(len(ast.statements), 1)
        assignment = ast.statements[0]
        self.assertEqual(assignment.name, "x")
    
    def test_if_statement(self):
        """Test parsing if statements"""
        source = "if (x > 0) { print(\"positive\"); } else { print(\"negative\"); }"
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        
        self.assertEqual(len(ast.statements), 1)
        if_stmt = ast.statements[0]
        self.assertIsNotNone(if_stmt.condition)
        self.assertIsNotNone(if_stmt.then_stmt)
        self.assertIsNotNone(if_stmt.else_stmt)


class TestInterpreter(unittest.TestCase):
    """Test the interpreter"""
    
    def setUp(self):
        """Set up test environment"""
        self.interpreter = Interpreter()
        # Capture stdout for testing print statements
        self.old_stdout = sys.stdout
        self.captured_output = StringIO()
        sys.stdout = self.captured_output
    
    def tearDown(self):
        """Clean up test environment"""
        sys.stdout = self.old_stdout
    
    def get_output(self):
        """Get captured output"""
        return self.captured_output.getvalue()
    
    def execute_code(self, source_code):
        """Helper to execute code"""
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        return self.interpreter.interpret(ast)
    
    def test_hello_world(self):
        """Test the hello world example"""
        source = '''
        function main() {
            print("Hello, World!");
        }
        main();
        '''
        
        self.execute_code(source)
        output = self.get_output()
        self.assertIn("Hello, World!", output)
    
    def test_variables(self):
        """Test variable assignment and usage"""
        source = '''
        x = 10;
        y = 20;
        result = x + y;
        print(result);
        '''
        
        self.execute_code(source)
        output = self.get_output()
        self.assertIn("30", output)
    
    def test_arithmetic(self):
        """Test arithmetic operations"""
        source = '''
        a = 10;
        b = 3;
        print(a + b);
        print(a - b);
        print(a * b);
        print(a / b);
        '''
        
        self.execute_code(source)
        output = self.get_output()
        lines = output.strip().split('\n')
        self.assertEqual(lines[0], "13")
        self.assertEqual(lines[1], "7")
        self.assertEqual(lines[2], "30")
        self.assertAlmostEqual(float(lines[3]), 3.333333333333333, places=5)
    
    def test_function_with_parameters(self):
        """Test function with parameters and return"""
        source = '''
        function add(a, b) {
            return a + b;
        }
        result = add(5, 3);
        print(result);
        '''
        
        self.execute_code(source)
        output = self.get_output()
        self.assertIn("8", output)
    
    def test_if_statement(self):
        """Test if statements"""
        source = '''
        x = 10;
        if (x > 5) {
            print("greater");
        } else {
            print("not greater");
        }
        '''
        
        self.execute_code(source)
        output = self.get_output()
        self.assertIn("greater", output)
    
    def test_while_loop(self):
        """Test while loops"""
        source = '''
        i = 0;
        while (i < 3) {
            print(i);
            i = i + 1;
        }
        '''
        
        self.execute_code(source)
        output = self.get_output()
        lines = output.strip().split('\n')
        self.assertEqual(lines[0], "0")
        self.assertEqual(lines[1], "1")
        self.assertEqual(lines[2], "2")
    
    def test_comparison_operators(self):
        """Test comparison operators"""
        source = '''
        print(5 > 3);
        print(5 < 3);
        print(5 == 5);
        print(5 != 3);
        '''
        
        self.execute_code(source)
        output = self.get_output()
        lines = output.strip().split('\n')
        self.assertEqual(lines[0], "True")
        self.assertEqual(lines[1], "False")
        self.assertEqual(lines[2], "True")
        self.assertEqual(lines[3], "True")
    
    def test_error_handling(self):
        """Test error handling"""
        source = '''
        x = 10 / 0;
        '''
        
        with self.assertRaises(TeachError) as context:
            self.execute_code(source)
        
        self.assertIn("Division by zero", str(context.exception))
    
    def test_undefined_variable(self):
        """Test undefined variable error"""
        source = '''
        print(undefined_var);
        '''
        
        with self.assertRaises(TeachError) as context:
            self.execute_code(source)
        
        self.assertIn("Undefined variable", str(context.exception))
    
    def test_undefined_function(self):
        """Test undefined function error"""
        source = '''
        undefined_func();
        '''
        
        with self.assertRaises(TeachError) as context:
            self.execute_code(source)
        
        self.assertIn("Undefined function", str(context.exception))


if __name__ == '__main__':
    unittest.main()