"""
Tests for the Teach interpreter.
"""

import pytest
from teach.interpreter import Interpreter, RuntimeError
from teach.parser import Parser
from teach.lexer import Lexer


class TestInterpreter:
    """Test cases for the Interpreter class."""
    
    def get_interpreter(self, source_code: str) -> Interpreter:
        """Helper to create an interpreter with parsed code."""
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        program = parser.parse()
        interpreter = Interpreter()
        interpreter.interpret(program)
        return interpreter
    
    def test_mathematical_functions(self):
        """Test mathematical built-in functions."""
        interpreter = Interpreter()
        
        # Test abs function
        assert interpreter.globals.get("abs")(-5) == 5
        assert interpreter.globals.get("abs")(3.14) == 3.14
        
        # Test max function  
        assert interpreter.globals.get("max")(5, 3) == 5
        assert interpreter.globals.get("max")(1.5, 2.5) == 2.5
        
        # Test min function
        assert interpreter.globals.get("min")(5, 3) == 3
        assert interpreter.globals.get("min")(1.5, 2.5) == 1.5
        
        # Test sqrt function
        assert interpreter.globals.get("sqrt")(9) == 3.0
        assert interpreter.globals.get("sqrt")(16) == 4.0
        
        # Test pow function
        assert interpreter.globals.get("pow")(2, 3) == 8.0
        assert interpreter.globals.get("pow")(5, 2) == 25.0
        
        # Test round function
        assert interpreter.globals.get("round")(3.7) == 4
        assert interpreter.globals.get("round")(3.2) == 3
        
        # Test floor function
        assert interpreter.globals.get("floor")(3.7) == 3
        assert interpreter.globals.get("floor")(3.2) == 3
        
        # Test ceil function
        assert interpreter.globals.get("ceil")(3.7) == 4
        assert interpreter.globals.get("ceil")(3.2) == 4
    
    def test_string_functions(self):
        """Test string built-in functions."""
        interpreter = Interpreter()
        
        # Test substring function
        assert interpreter.globals.get("substring")("hello", 1, 4) == "ell"
        assert interpreter.globals.get("substring")("world", 0, 3) == "wor"
        
        # Test uppercase function
        assert interpreter.globals.get("uppercase")("hello") == "HELLO"
        assert interpreter.globals.get("uppercase")("World") == "WORLD"
        
        # Test lowercase function
        assert interpreter.globals.get("lowercase")("HELLO") == "hello"
        assert interpreter.globals.get("lowercase")("World") == "world"
        
        # Test split function
        assert interpreter.globals.get("split")("a,b,c", ",") == ["a", "b", "c"]
        assert interpreter.globals.get("split")("hello world", " ") == ["hello", "world"]
        
        # Test join function
        assert interpreter.globals.get("join")(["a", "b", "c"], ",") == "a,b,c"
        assert interpreter.globals.get("join")([1, 2, 3], "-") == "1-2-3"
        
        # Test replace function
        assert interpreter.globals.get("replace")("hello world", "world", "there") == "hello there"
        assert interpreter.globals.get("replace")("abc abc", "abc", "xyz") == "xyz xyz"
    
    def test_array_functions(self):
        """Test array built-in functions."""
        interpreter = Interpreter()
        
        # Test push function
        arr = [1, 2, 3]
        interpreter.globals.get("push")(arr, 4)
        assert arr == [1, 2, 3, 4]
        
        # Test pop function
        arr = [1, 2, 3]
        result = interpreter.globals.get("pop")(arr)
        assert result == 3
        assert arr == [1, 2]
        
        # Test sort function
        arr = [3, 1, 4, 1, 5]
        interpreter.globals.get("sort")(arr)
        assert arr == [1, 1, 3, 4, 5]
        
        # Test reverse function
        arr = [1, 2, 3]
        interpreter.globals.get("reverse")(arr)
        assert arr == [3, 2, 1]
        
        # Test slice function
        arr = [1, 2, 3, 4, 5]
        result = interpreter.globals.get("slice")(arr, 1, 4)
        assert result == [2, 3, 4]
        assert arr == [1, 2, 3, 4, 5]  # Original unchanged
    
    def test_utility_functions(self):
        """Test utility built-in functions."""
        interpreter = Interpreter()
        
        # Test random function
        result = interpreter.globals.get("random")()
        assert 0 <= result < 1
        
        # Test randomInt function
        result = interpreter.globals.get("randomInt")(1, 10)
        assert 1 <= result <= 10
        
        # Test type function
        assert interpreter.globals.get("type")(42) == "number"
        assert interpreter.globals.get("type")(3.14) == "number"
        assert interpreter.globals.get("type")("hello") == "string"
        assert interpreter.globals.get("type")([1, 2, 3]) == "array"
        assert interpreter.globals.get("type")(True) == "boolean"
        assert interpreter.globals.get("type")(False) == "boolean"
    
    def test_error_handling(self):
        """Test error handling for built-in functions."""
        interpreter = Interpreter()
        
        # Test sqrt with negative number
        with pytest.raises(RuntimeError, match="Cannot take square root of negative number"):
            interpreter.globals.get("sqrt")(-1)
        
        # Test pop with empty array
        with pytest.raises(RuntimeError, match="Cannot pop from empty array"):
            interpreter.globals.get("pop")([])
        
        # Test push with non-array
        with pytest.raises(RuntimeError, match="First argument to push must be an array"):
            interpreter.globals.get("push")("not an array", 1)
        
        # Test pop with non-array
        with pytest.raises(RuntimeError, match="Argument to pop must be an array"):
            interpreter.globals.get("pop")("not an array")
        
        # Test sort with non-array
        with pytest.raises(RuntimeError, match="Argument to sort must be an array"):
            interpreter.globals.get("sort")("not an array")
        
        # Test reverse with non-array
        with pytest.raises(RuntimeError, match="Argument to reverse must be an array"):
            interpreter.globals.get("reverse")("not an array")
        
        # Test slice with non-array
        with pytest.raises(RuntimeError, match="First argument to slice must be an array"):
            interpreter.globals.get("slice")("not an array", 0, 1)
        
        # Test join with non-array
        with pytest.raises(RuntimeError, match="First argument to join must be an array"):
            interpreter.globals.get("join")("not an array", ",")
        
        # Test randomInt with invalid arguments
        with pytest.raises(RuntimeError, match="randomInt requires two integer arguments"):
            interpreter.globals.get("randomInt")("not a number", 10)
    
    def test_existing_functions_still_work(self):
        """Test that existing functions still work correctly."""
        interpreter = Interpreter()
        
        # Test len function
        assert interpreter.globals.get("len")("hello") == 5
        assert interpreter.globals.get("len")([1, 2, 3]) == 3
        
        # Test str function
        assert interpreter.globals.get("str")(42) == "42"
        assert interpreter.globals.get("str")(3.14) == "3.14"
        
        # Test int function
        assert interpreter.globals.get("int")("42") == 42
        assert interpreter.globals.get("int")(3.14) == 3
        
        # Test float function
        assert interpreter.globals.get("float")("3.14") == 3.14
        assert interpreter.globals.get("float")(42) == 42.0
