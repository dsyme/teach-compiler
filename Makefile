# Makefile for Teach Programming Language

.PHONY: test run-hello run-examples clean help

# Default target
help:
	@echo "Available targets:"
	@echo "  test         - Run all tests"
	@echo "  run-hello    - Run hello world example"
	@echo "  run-examples - Run comprehensive examples"
	@echo "  clean        - Clean up temporary files"
	@echo "  help         - Show this help message"

# Run all tests
test:
	@echo "Running unit tests..."
	python test_teach.py
	@echo "Running integration tests..."
	python test_interpreter.py

# Run hello world example
run-hello:
	@echo "Running hello world example:"
	python teach.py hello.teach

# Run comprehensive examples
run-examples:
	@echo "Running comprehensive examples:"
	python teach.py examples.teach

# Clean up temporary files
clean:
	@echo "Cleaning up..."
	rm -f *.pyc
	rm -rf __pycache__
	rm -rf .pytest_cache

# Test specific features
test-hello:
	@echo "Testing hello world example:"
	python teach.py hello.teach

test-syntax:
	@echo "Testing basic syntax:"
	python -c "
from teach import Lexer, Parser
source = 'function test() { print(\"Hello\"); }'
lexer = Lexer(source)
tokens = lexer.tokenize()
parser = Parser(tokens)
ast = parser.parse()
print('Syntax test passed!')
"