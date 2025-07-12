#!/usr/bin/env python3
"""
Teach Programming Language Interpreter
A simple educational programming language interpreter
"""

import re
import sys
from typing import List, Dict, Any, Optional, Union
from enum import Enum
from dataclasses import dataclass


class TokenType(Enum):
    # Literals
    STRING = "STRING"
    NUMBER = "NUMBER"
    IDENTIFIER = "IDENTIFIER"
    
    # Keywords
    FUNCTION = "FUNCTION"
    IF = "IF"
    ELSE = "ELSE"
    WHILE = "WHILE"
    FOR = "FOR"
    RETURN = "RETURN"
    
    # Operators
    ASSIGN = "ASSIGN"
    PLUS = "PLUS"
    MINUS = "MINUS"
    MULTIPLY = "MULTIPLY"
    DIVIDE = "DIVIDE"
    EQUALS = "EQUALS"
    NOT_EQUALS = "NOT_EQUALS"
    LESS_THAN = "LESS_THAN"
    GREATER_THAN = "GREATER_THAN"
    
    # Delimiters
    LPAREN = "LPAREN"
    RPAREN = "RPAREN"
    LBRACE = "LBRACE"
    RBRACE = "RBRACE"
    SEMICOLON = "SEMICOLON"
    COMMA = "COMMA"
    
    # Special
    EOF = "EOF"
    NEWLINE = "NEWLINE"
    COMMENT = "COMMENT"


@dataclass
class Token:
    type: TokenType
    value: str
    line: int
    column: int


class TeachError(Exception):
    """Base exception for Teach interpreter errors"""
    def __init__(self, message: str, line: int = 0, column: int = 0):
        self.message = message
        self.line = line
        self.column = column
        super().__init__(f"Line {line}, Column {column}: {message}")


class Lexer:
    """Tokenizer for the Teach language"""
    
    def __init__(self, text: str):
        self.text = text
        self.pos = 0
        self.line = 1
        self.column = 1
        self.tokens = []
        
        # Keywords mapping
        self.keywords = {
            'function': TokenType.FUNCTION,
            'if': TokenType.IF,
            'else': TokenType.ELSE,
            'while': TokenType.WHILE,
            'for': TokenType.FOR,
            'return': TokenType.RETURN,
        }
    
    def error(self, message: str):
        raise TeachError(message, self.line, self.column)
    
    def peek(self, offset: int = 0) -> Optional[str]:
        """Look ahead at characters without consuming them"""
        pos = self.pos + offset
        if pos >= len(self.text):
            return None
        return self.text[pos]
    
    def advance(self) -> Optional[str]:
        """Consume and return the current character"""
        if self.pos >= len(self.text):
            return None
        
        char = self.text[self.pos]
        self.pos += 1
        
        if char == '\n':
            self.line += 1
            self.column = 1
        else:
            self.column += 1
        
        return char
    
    def skip_whitespace(self):
        """Skip whitespace characters except newlines"""
        while self.peek() and self.peek() in ' \t\r':
            self.advance()
    
    def read_string(self) -> str:
        """Read a string literal"""
        value = ''
        self.advance()  # Skip opening quote
        
        while self.peek() and self.peek() != '"':
            char = self.advance()
            if char == '\\':
                # Handle escape sequences
                next_char = self.advance()
                if next_char == 'n':
                    value += '\n'
                elif next_char == 't':
                    value += '\t'
                elif next_char == '\\':
                    value += '\\'
                elif next_char == '"':
                    value += '"'
                else:
                    value += next_char
            else:
                value += char
        
        if not self.peek():
            self.error("Unterminated string literal")
        
        self.advance()  # Skip closing quote
        return value
    
    def read_number(self) -> str:
        """Read a number literal"""
        value = ''
        
        while self.peek() and (self.peek().isdigit() or self.peek() == '.'):
            value += self.advance()
        
        return value
    
    def read_identifier(self) -> str:
        """Read an identifier or keyword"""
        value = ''
        
        while self.peek() and (self.peek().isalnum() or self.peek() == '_'):
            value += self.advance()
        
        return value
    
    def read_comment(self) -> str:
        """Read a comment"""
        value = ''
        self.advance()  # Skip first /
        self.advance()  # Skip second /
        
        while self.peek() and self.peek() != '\n':
            value += self.advance()
        
        return value
    
    def tokenize(self) -> List[Token]:
        """Tokenize the entire input text"""
        while self.pos < len(self.text):
            self.skip_whitespace()
            
            if self.pos >= len(self.text):
                break
            
            char = self.peek()
            line, column = self.line, self.column
            
            # Comments
            if char == '/' and self.peek(1) == '/':
                comment_text = self.read_comment()
                self.tokens.append(Token(TokenType.COMMENT, comment_text, line, column))
                continue
            
            # String literals
            if char == '"':
                value = self.read_string()
                self.tokens.append(Token(TokenType.STRING, value, line, column))
                continue
            
            # Numbers
            if char.isdigit():
                value = self.read_number()
                self.tokens.append(Token(TokenType.NUMBER, value, line, column))
                continue
            
            # Identifiers and keywords
            if char.isalpha() or char == '_':
                value = self.read_identifier()
                token_type = self.keywords.get(value, TokenType.IDENTIFIER)
                self.tokens.append(Token(token_type, value, line, column))
                continue
            
            # Single character tokens
            if char == '(':
                self.tokens.append(Token(TokenType.LPAREN, char, line, column))
                self.advance()
            elif char == ')':
                self.tokens.append(Token(TokenType.RPAREN, char, line, column))
                self.advance()
            elif char == '{':
                self.tokens.append(Token(TokenType.LBRACE, char, line, column))
                self.advance()
            elif char == '}':
                self.tokens.append(Token(TokenType.RBRACE, char, line, column))
                self.advance()
            elif char == ';':
                self.tokens.append(Token(TokenType.SEMICOLON, char, line, column))
                self.advance()
            elif char == ',':
                self.tokens.append(Token(TokenType.COMMA, char, line, column))
                self.advance()
            elif char == '+':
                self.tokens.append(Token(TokenType.PLUS, char, line, column))
                self.advance()
            elif char == '-':
                self.tokens.append(Token(TokenType.MINUS, char, line, column))
                self.advance()
            elif char == '*':
                self.tokens.append(Token(TokenType.MULTIPLY, char, line, column))
                self.advance()
            elif char == '/':
                self.tokens.append(Token(TokenType.DIVIDE, char, line, column))
                self.advance()
            elif char == '=':
                if self.peek(1) == '=':
                    self.tokens.append(Token(TokenType.EQUALS, '==', line, column))
                    self.advance()
                    self.advance()
                else:
                    self.tokens.append(Token(TokenType.ASSIGN, char, line, column))
                    self.advance()
            elif char == '!':
                if self.peek(1) == '=':
                    self.tokens.append(Token(TokenType.NOT_EQUALS, '!=', line, column))
                    self.advance()
                    self.advance()
                else:
                    self.error(f"Unexpected character: {char}")
            elif char == '<':
                self.tokens.append(Token(TokenType.LESS_THAN, char, line, column))
                self.advance()
            elif char == '>':
                self.tokens.append(Token(TokenType.GREATER_THAN, char, line, column))
                self.advance()
            elif char == '\n':
                self.tokens.append(Token(TokenType.NEWLINE, char, line, column))
                self.advance()
            else:
                self.error(f"Unexpected character: {char}")
        
        self.tokens.append(Token(TokenType.EOF, '', self.line, self.column))
        return self.tokens


# AST Node classes
class ASTNode:
    """Base class for all AST nodes"""
    pass


class Program(ASTNode):
    def __init__(self, statements: List[ASTNode]):
        self.statements = statements


class FunctionDef(ASTNode):
    def __init__(self, name: str, params: List[str], body: List[ASTNode]):
        self.name = name
        self.params = params
        self.body = body


class FunctionCall(ASTNode):
    def __init__(self, name: str, args: List[ASTNode]):
        self.name = name
        self.args = args


class Assignment(ASTNode):
    def __init__(self, name: str, value: ASTNode):
        self.name = name
        self.value = value


class BinaryOp(ASTNode):
    def __init__(self, left: ASTNode, operator: str, right: ASTNode):
        self.left = left
        self.operator = operator
        self.right = right


class UnaryOp(ASTNode):
    def __init__(self, operator: str, operand: ASTNode):
        self.operator = operator
        self.operand = operand


class Literal(ASTNode):
    def __init__(self, value: Union[str, int, float]):
        self.value = value


class Identifier(ASTNode):
    def __init__(self, name: str):
        self.name = name


class IfStatement(ASTNode):
    def __init__(self, condition: ASTNode, then_stmt: ASTNode, else_stmt: Optional[ASTNode] = None):
        self.condition = condition
        self.then_stmt = then_stmt
        self.else_stmt = else_stmt


class WhileStatement(ASTNode):
    def __init__(self, condition: ASTNode, body: ASTNode):
        self.condition = condition
        self.body = body


class ReturnStatement(ASTNode):
    def __init__(self, value: Optional[ASTNode] = None):
        self.value = value


class Block(ASTNode):
    def __init__(self, statements: List[ASTNode]):
        self.statements = statements


class Parser:
    """Parser for the Teach language"""
    
    def __init__(self, tokens: List[Token]):
        self.tokens = [t for t in tokens if t.type != TokenType.COMMENT]  # Filter out comments
        self.pos = 0
        self.current_token = self.tokens[0] if self.tokens else None
    
    def error(self, message: str):
        if self.current_token:
            raise TeachError(message, self.current_token.line, self.current_token.column)
        else:
            raise TeachError(message)
    
    def advance(self):
        """Move to the next token"""
        if self.pos < len(self.tokens) - 1:
            self.pos += 1
            self.current_token = self.tokens[self.pos]
        else:
            self.current_token = None
    
    def peek(self, offset: int = 1) -> Optional[Token]:
        """Look ahead at tokens without consuming them"""
        pos = self.pos + offset
        if pos < len(self.tokens):
            return self.tokens[pos]
        return None
    
    def expect(self, token_type: TokenType) -> Token:
        """Consume a token of the expected type or raise an error"""
        if not self.current_token:
            self.error(f"Expected {token_type.value}, but reached end of input")
        
        if self.current_token.type != token_type:
            self.error(f"Expected {token_type.value}, but got {self.current_token.type.value}")
        
        token = self.current_token
        self.advance()
        return token
    
    def match(self, *token_types: TokenType) -> bool:
        """Check if current token matches any of the given types"""
        if not self.current_token:
            return False
        return self.current_token.type in token_types
    
    def skip_newlines(self):
        """Skip newline tokens"""
        while self.match(TokenType.NEWLINE):
            self.advance()
    
    def parse(self) -> Program:
        """Parse the entire program"""
        statements = []
        
        while self.current_token and self.current_token.type != TokenType.EOF:
            self.skip_newlines()
            if self.current_token and self.current_token.type != TokenType.EOF:
                stmt = self.parse_statement()
                if stmt:
                    statements.append(stmt)
        
        return Program(statements)
    
    def parse_statement(self) -> Optional[ASTNode]:
        """Parse a single statement"""
        if self.match(TokenType.FUNCTION):
            return self.parse_function_def()
        elif self.match(TokenType.IF):
            return self.parse_if_statement()
        elif self.match(TokenType.WHILE):
            return self.parse_while_statement()
        elif self.match(TokenType.RETURN):
            return self.parse_return_statement()
        elif self.match(TokenType.IDENTIFIER):
            # Could be assignment or function call
            if self.peek() and self.peek().type == TokenType.ASSIGN:
                return self.parse_assignment()
            else:
                return self.parse_expression_statement()
        else:
            return self.parse_expression_statement()
    
    def parse_function_def(self) -> FunctionDef:
        """Parse a function definition"""
        self.expect(TokenType.FUNCTION)
        name = self.expect(TokenType.IDENTIFIER).value
        
        self.expect(TokenType.LPAREN)
        params = []
        
        if not self.match(TokenType.RPAREN):
            params.append(self.expect(TokenType.IDENTIFIER).value)
            while self.match(TokenType.COMMA):
                self.advance()
                params.append(self.expect(TokenType.IDENTIFIER).value)
        
        self.expect(TokenType.RPAREN)
        body = self.parse_block()
        
        return FunctionDef(name, params, body.statements)
    
    def parse_block(self) -> Block:
        """Parse a block of statements"""
        self.expect(TokenType.LBRACE)
        statements = []
        
        while not self.match(TokenType.RBRACE) and self.current_token:
            self.skip_newlines()
            if not self.match(TokenType.RBRACE) and self.current_token:
                stmt = self.parse_statement()
                if stmt:
                    statements.append(stmt)
        
        self.expect(TokenType.RBRACE)
        return Block(statements)
    
    def parse_if_statement(self) -> IfStatement:
        """Parse an if statement"""
        self.expect(TokenType.IF)
        self.expect(TokenType.LPAREN)
        condition = self.parse_expression()
        self.expect(TokenType.RPAREN)
        then_stmt = self.parse_statement()
        
        else_stmt = None
        if self.match(TokenType.ELSE):
            self.advance()
            else_stmt = self.parse_statement()
        
        return IfStatement(condition, then_stmt, else_stmt)
    
    def parse_while_statement(self) -> WhileStatement:
        """Parse a while statement"""
        self.expect(TokenType.WHILE)
        self.expect(TokenType.LPAREN)
        condition = self.parse_expression()
        self.expect(TokenType.RPAREN)
        body = self.parse_statement()
        
        return WhileStatement(condition, body)
    
    def parse_return_statement(self) -> ReturnStatement:
        """Parse a return statement"""
        self.expect(TokenType.RETURN)
        value = None
        
        if not self.match(TokenType.SEMICOLON, TokenType.NEWLINE, TokenType.EOF):
            value = self.parse_expression()
        
        if self.match(TokenType.SEMICOLON):
            self.advance()
        
        return ReturnStatement(value)
    
    def parse_assignment(self) -> Assignment:
        """Parse an assignment statement"""
        name = self.expect(TokenType.IDENTIFIER).value
        self.expect(TokenType.ASSIGN)
        value = self.parse_expression()
        
        if self.match(TokenType.SEMICOLON):
            self.advance()
        
        return Assignment(name, value)
    
    def parse_expression_statement(self) -> ASTNode:
        """Parse an expression statement"""
        expr = self.parse_expression()
        
        if self.match(TokenType.SEMICOLON):
            self.advance()
        
        return expr
    
    def parse_expression(self) -> ASTNode:
        """Parse an expression"""
        return self.parse_or_expression()
    
    def parse_or_expression(self) -> ASTNode:
        """Parse logical OR expression"""
        left = self.parse_and_expression()
        
        while self.match(TokenType.IDENTIFIER) and self.current_token.value == 'or':
            op = self.current_token.value
            self.advance()
            right = self.parse_and_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_and_expression(self) -> ASTNode:
        """Parse logical AND expression"""
        left = self.parse_equality_expression()
        
        while self.match(TokenType.IDENTIFIER) and self.current_token.value == 'and':
            op = self.current_token.value
            self.advance()
            right = self.parse_equality_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_equality_expression(self) -> ASTNode:
        """Parse equality expression"""
        left = self.parse_comparison_expression()
        
        while self.match(TokenType.EQUALS, TokenType.NOT_EQUALS):
            op = self.current_token.value
            self.advance()
            right = self.parse_comparison_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_comparison_expression(self) -> ASTNode:
        """Parse comparison expression"""
        left = self.parse_additive_expression()
        
        while self.match(TokenType.LESS_THAN, TokenType.GREATER_THAN):
            op = self.current_token.value
            self.advance()
            right = self.parse_additive_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_additive_expression(self) -> ASTNode:
        """Parse additive expression"""
        left = self.parse_multiplicative_expression()
        
        while self.match(TokenType.PLUS, TokenType.MINUS):
            op = self.current_token.value
            self.advance()
            right = self.parse_multiplicative_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_multiplicative_expression(self) -> ASTNode:
        """Parse multiplicative expression"""
        left = self.parse_unary_expression()
        
        while self.match(TokenType.MULTIPLY, TokenType.DIVIDE):
            op = self.current_token.value
            self.advance()
            right = self.parse_unary_expression()
            left = BinaryOp(left, op, right)
        
        return left
    
    def parse_unary_expression(self) -> ASTNode:
        """Parse unary expression"""
        if self.match(TokenType.MINUS, TokenType.PLUS):
            op = self.current_token.value
            self.advance()
            operand = self.parse_unary_expression()
            return UnaryOp(op, operand)
        
        return self.parse_primary_expression()
    
    def parse_primary_expression(self) -> ASTNode:
        """Parse primary expression"""
        if self.match(TokenType.STRING):
            value = self.current_token.value
            self.advance()
            return Literal(value)
        
        if self.match(TokenType.NUMBER):
            value = self.current_token.value
            self.advance()
            # Try to parse as int first, then float
            try:
                if '.' in value:
                    return Literal(float(value))
                else:
                    return Literal(int(value))
            except ValueError:
                self.error(f"Invalid number: {value}")
        
        if self.match(TokenType.IDENTIFIER):
            name = self.current_token.value
            self.advance()
            
            # Check for function call
            if self.match(TokenType.LPAREN):
                self.advance()
                args = []
                
                if not self.match(TokenType.RPAREN):
                    args.append(self.parse_expression())
                    while self.match(TokenType.COMMA):
                        self.advance()
                        args.append(self.parse_expression())
                
                self.expect(TokenType.RPAREN)
                return FunctionCall(name, args)
            else:
                return Identifier(name)
        
        if self.match(TokenType.LPAREN):
            self.advance()
            expr = self.parse_expression()
            self.expect(TokenType.RPAREN)
            return expr
        
        self.error(f"Unexpected token: {self.current_token.type.value if self.current_token else 'EOF'}")


class Environment:
    """Environment for variable and function storage"""
    
    def __init__(self, parent: Optional['Environment'] = None):
        self.parent = parent
        self.variables: Dict[str, Any] = {}
        self.functions: Dict[str, FunctionDef] = {}
    
    def define_variable(self, name: str, value: Any):
        """Define a variable in this environment"""
        self.variables[name] = value
    
    def get_variable(self, name: str) -> Any:
        """Get a variable value"""
        if name in self.variables:
            return self.variables[name]
        elif self.parent:
            return self.parent.get_variable(name)
        else:
            raise TeachError(f"Undefined variable: {name}")
    
    def set_variable(self, name: str, value: Any):
        """Set a variable value"""
        if name in self.variables:
            self.variables[name] = value
        elif self.parent:
            self.parent.set_variable(name, value)
        else:
            raise TeachError(f"Undefined variable: {name}")
    
    def define_function(self, name: str, func: FunctionDef):
        """Define a function in this environment"""
        self.functions[name] = func
    
    def get_function(self, name: str) -> FunctionDef:
        """Get a function definition"""
        if name in self.functions:
            return self.functions[name]
        elif self.parent:
            return self.parent.get_function(name)
        else:
            raise TeachError(f"Undefined function: {name}")


class ReturnException(Exception):
    """Exception used to implement return statements"""
    def __init__(self, value: Any = None):
        self.value = value


class Interpreter:
    """Interpreter for the Teach language"""
    
    def __init__(self):
        self.global_env = Environment()
        self.current_env = self.global_env
        self.setup_builtins()
    
    def setup_builtins(self):
        """Set up built-in functions"""
        def builtin_print(*args):
            print(*args)
        
        def builtin_input(prompt=""):
            return input(prompt)
        
        # Store built-in functions
        self.global_env.variables['print'] = builtin_print
        self.global_env.variables['input'] = builtin_input
    
    def interpret(self, program: Program):
        """Interpret a program"""
        try:
            for stmt in program.statements:
                self.execute(stmt)
        except ReturnException as e:
            return e.value
        except TeachError:
            raise
        except Exception as e:
            raise TeachError(f"Runtime error: {str(e)}")
    
    def execute(self, node: ASTNode) -> Any:
        """Execute an AST node"""
        if isinstance(node, Program):
            result = None
            for stmt in node.statements:
                result = self.execute(stmt)
            return result
        
        elif isinstance(node, FunctionDef):
            self.current_env.define_function(node.name, node)
            return None
        
        elif isinstance(node, FunctionCall):
            return self.execute_function_call(node)
        
        elif isinstance(node, Assignment):
            value = self.execute(node.value)
            self.current_env.define_variable(node.name, value)
            return value
        
        elif isinstance(node, BinaryOp):
            return self.execute_binary_op(node)
        
        elif isinstance(node, UnaryOp):
            return self.execute_unary_op(node)
        
        elif isinstance(node, Literal):
            return node.value
        
        elif isinstance(node, Identifier):
            return self.current_env.get_variable(node.name)
        
        elif isinstance(node, IfStatement):
            return self.execute_if_statement(node)
        
        elif isinstance(node, WhileStatement):
            return self.execute_while_statement(node)
        
        elif isinstance(node, ReturnStatement):
            value = None
            if node.value:
                value = self.execute(node.value)
            raise ReturnException(value)
        
        elif isinstance(node, Block):
            result = None
            for stmt in node.statements:
                result = self.execute(stmt)
            return result
        
        else:
            raise TeachError(f"Unknown AST node type: {type(node)}")
    
    def execute_function_call(self, node: FunctionCall) -> Any:
        """Execute a function call"""
        # Check for built-in functions first
        if node.name in self.current_env.variables:
            func = self.current_env.get_variable(node.name)
            if callable(func):
                args = [self.execute(arg) for arg in node.args]
                return func(*args)
        
        # Look for user-defined functions
        try:
            func_def = self.current_env.get_function(node.name)
        except TeachError:
            raise TeachError(f"Undefined function: {node.name}")
        
        # Check argument count
        if len(node.args) != len(func_def.params):
            raise TeachError(f"Function {node.name} expects {len(func_def.params)} arguments, got {len(node.args)}")
        
        # Create new environment for function
        func_env = Environment(self.current_env)
        
        # Bind parameters
        for param, arg in zip(func_def.params, node.args):
            value = self.execute(arg)
            func_env.define_variable(param, value)
        
        # Execute function body
        old_env = self.current_env
        self.current_env = func_env
        
        try:
            result = None
            for stmt in func_def.body:
                result = self.execute(stmt)
            return result
        except ReturnException as e:
            return e.value
        finally:
            self.current_env = old_env
    
    def execute_binary_op(self, node: BinaryOp) -> Any:
        """Execute a binary operation"""
        left = self.execute(node.left)
        right = self.execute(node.right)
        
        if node.operator == '+':
            return left + right
        elif node.operator == '-':
            return left - right
        elif node.operator == '*':
            return left * right
        elif node.operator == '/':
            if right == 0:
                raise TeachError("Division by zero")
            return left / right
        elif node.operator == '==':
            return left == right
        elif node.operator == '!=':
            return left != right
        elif node.operator == '<':
            return left < right
        elif node.operator == '>':
            return left > right
        elif node.operator == 'and':
            return left and right
        elif node.operator == 'or':
            return left or right
        else:
            raise TeachError(f"Unknown binary operator: {node.operator}")
    
    def execute_unary_op(self, node: UnaryOp) -> Any:
        """Execute a unary operation"""
        operand = self.execute(node.operand)
        
        if node.operator == '-':
            return -operand
        elif node.operator == '+':
            return +operand
        else:
            raise TeachError(f"Unknown unary operator: {node.operator}")
    
    def execute_if_statement(self, node: IfStatement) -> Any:
        """Execute an if statement"""
        condition = self.execute(node.condition)
        
        if condition:
            return self.execute(node.then_stmt)
        elif node.else_stmt:
            return self.execute(node.else_stmt)
        
        return None
    
    def execute_while_statement(self, node: WhileStatement) -> Any:
        """Execute a while statement"""
        result = None
        while self.execute(node.condition):
            result = self.execute(node.body)
        return result


def main():
    """Main function to run the interpreter"""
    if len(sys.argv) != 2:
        print("Usage: python teach.py <filename>")
        sys.exit(1)
    
    filename = sys.argv[1]
    
    try:
        with open(filename, 'r') as f:
            source_code = f.read()
        
        # Tokenize
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        
        # Parse
        parser = Parser(tokens)
        ast = parser.parse()
        
        # Interpret
        interpreter = Interpreter()
        interpreter.interpret(ast)
        
    except FileNotFoundError:
        print(f"Error: File '{filename}' not found.")
        sys.exit(1)
    except TeachError as e:
        print(f"Teach Error: {e}")
        sys.exit(1)
    except Exception as e:
        print(f"Unexpected error: {e}")
        sys.exit(1)


if __name__ == "__main__":
    main()