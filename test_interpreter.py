#!/usr/bin/env python3
"""
Test script for the Teach interpreter
"""

import sys
import os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from teach import Lexer, Parser, Interpreter, TeachError

def test_hello_world():
    """Test the hello world example"""
    source_code = '''
// This is a simple program that prints "Hello, World!" to the console
function main() {
    print("Hello, World!");
}
main(); // Call the main function to execute the program
'''
    
    try:
        # Tokenize
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        print("Tokenization successful!")
        
        # Parse
        parser = Parser(tokens)
        ast = parser.parse()
        print("Parsing successful!")
        
        # Interpret
        interpreter = Interpreter()
        print("Executing program:")
        interpreter.interpret(ast)
        print("Program executed successfully!")
        
    except TeachError as e:
        print(f"Teach Error: {e}")
        return False
    except Exception as e:
        print(f"Unexpected error: {e}")
        return False
    
    return True

def test_variables():
    """Test variable assignment and usage"""
    source_code = '''
function test_vars() {
    x = 10;
    y = 20;
    result = x + y;
    print("Result:", result);
}
test_vars();
'''
    
    try:
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        interpreter = Interpreter()
        print("Testing variables:")
        interpreter.interpret(ast)
        print("Variables test passed!")
        
    except Exception as e:
        print(f"Variables test failed: {e}")
        return False
    
    return True

def test_control_structures():
    """Test if statements and loops"""
    source_code = '''
function test_control() {
    x = 5;
    if (x > 3) {
        print("x is greater than 3");
    } else {
        print("x is not greater than 3");
    }
    
    i = 0;
    while (i < 3) {
        print("Loop iteration:", i);
        i = i + 1;
    }
}
test_control();
'''
    
    try:
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        parser = Parser(tokens)
        ast = parser.parse()
        interpreter = Interpreter()
        print("Testing control structures:")
        interpreter.interpret(ast)
        print("Control structures test passed!")
        
    except Exception as e:
        print(f"Control structures test failed: {e}")
        return False
    
    return True

if __name__ == "__main__":
    print("Testing Teach Interpreter")
    print("=" * 40)
    
    tests = [
        ("Hello World", test_hello_world),
        ("Variables", test_variables),
        ("Control Structures", test_control_structures),
    ]
    
    passed = 0
    total = len(tests)
    
    for test_name, test_func in tests:
        print(f"\nTest: {test_name}")
        print("-" * 20)
        if test_func():
            print(f"✓ {test_name} passed")
            passed += 1
        else:
            print(f"✗ {test_name} failed")
    
    print(f"\n" + "=" * 40)
    print(f"Results: {passed}/{total} tests passed")
    
    if passed == total:
        print("All tests passed! ✓")
    else:
        print("Some tests failed! ✗")
        sys.exit(1)