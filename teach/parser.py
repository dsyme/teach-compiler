"""
Parser for the Teach programming language.

This module implements the syntax analysis phase of the Teach interpreter.
It parses tokens into an Abstract Syntax Tree (AST) that can be executed
by the interpreter.
"""

from typing import List, Optional, Union, Any
from abc import ABC, abstractmethod
from .lexer import Token, TokenType, Lexer


class ASTNode(ABC):
    """Base class for all AST nodes."""
    pass


class Expression(ASTNode):
    """Base class for all expressions."""
    pass


class Statement(ASTNode):
    """Base class for all statements."""
    pass


class Program(ASTNode):
    """Root node of the AST representing the entire program."""
    
    def __init__(self, statements: List[Statement]):
        self.statements = statements


class Literal(Expression):
    """Represents a literal value (string, number, boolean)."""
    
    def __init__(self, value: Any):
        self.value = value


class Identifier(Expression):
    """Represents an identifier (variable name)."""
    
    def __init__(self, name: str):
        self.name = name


class BinaryOperation(Expression):
    """Represents a binary operation (e.g., +, -, *, /)."""
    
    def __init__(self, left: Expression, operator: Token, right: Expression):
        self.left = left
        self.operator = operator
        self.right = right


class UnaryOperation(Expression):
    """Represents a unary operation (e.g., !, -)."""
    
    def __init__(self, operator: Token, operand: Expression):
        self.operator = operator
        self.operand = operand


class FunctionCall(Expression):
    """Represents a function call."""
    
    def __init__(self, name: str, arguments: List[Expression]):
        self.name = name
        self.arguments = arguments


class Assignment(Expression):
    """Represents an assignment expression."""
    
    def __init__(self, name: str, value: Expression):
        self.name = name
        self.value = value


class ArrayLiteral(Expression):
    """Represents an array literal [1, 2, 3]."""
    
    def __init__(self, elements: List[Expression]):
        self.elements = elements


class ArrayAccess(Expression):
    """Represents array access array[index]."""
    
    def __init__(self, array: Expression, index: Expression):
        self.array = array
        self.index = index


class ArrayAssignment(Expression):
    """Represents array assignment array[index] = value."""
    
    def __init__(self, array: Expression, index: Expression, value: Expression):
        self.array = array
        self.index = index
        self.value = value


class VariableDeclaration(Statement):
    """Represents a variable declaration."""
    
    def __init__(self, name: str, initializer: Optional[Expression] = None):
        self.name = name
        self.initializer = initializer


class FunctionDeclaration(Statement):
    """Represents a function declaration."""
    
    def __init__(self, name: str, parameters: List[str], body: List[Statement]):
        self.name = name
        self.parameters = parameters
        self.body = body


class IfStatement(Statement):
    """Represents an if statement."""
    
    def __init__(self, condition: Expression, then_branch: List[Statement], 
                 else_branch: Optional[List[Statement]] = None):
        self.condition = condition
        self.then_branch = then_branch
        self.else_branch = else_branch


class WhileStatement(Statement):
    """Represents a while loop."""
    
    def __init__(self, condition: Expression, body: List[Statement]):
        self.condition = condition
        self.body = body


class ReturnStatement(Statement):
    """Represents a return statement."""
    
    def __init__(self, value: Optional[Expression] = None):
        self.value = value


class ExpressionStatement(Statement):
    """Represents an expression used as a statement."""
    
    def __init__(self, expression: Expression):
        self.expression = expression


class Block(Statement):
    """Represents a block of statements."""
    
    def __init__(self, statements: List[Statement]):
        self.statements = statements


class ParseError(Exception):
    """Exception raised for parsing errors."""
    
    def __init__(self, message: str, token: Token):
        self.message = message
        self.token = token
        super().__init__(f"Parse error at line {token.line}, column {token.column}: {message}")


class Parser:
    """Parser for the Teach programming language."""
    
    def __init__(self, tokens: List[Token]):
        self.tokens = tokens
        self.current = 0
    
    def parse(self) -> Program:
        """Parse the tokens into an AST."""
        statements = []
        
        while not self._is_at_end():
            # Skip newlines at the top level
            if self._peek().type == TokenType.NEWLINE:
                self._advance()
                continue
            
            stmt = self._declaration()
            if stmt:
                statements.append(stmt)
        
        return Program(statements)
    
    def _declaration(self) -> Optional[Statement]:
        """Parse a declaration."""
        try:
            if self._match(TokenType.FUNCTION):
                return self._function_declaration()
            if self._match(TokenType.LET):
                return self._variable_declaration()
            
            return self._statement()
        except ParseError:
            self._synchronize()
            return None
    
    def _function_declaration(self) -> FunctionDeclaration:
        """Parse a function declaration."""
        name = self._consume(TokenType.IDENTIFIER, "Expected function name").value
        
        self._consume(TokenType.LEFT_PAREN, "Expected '(' after function name")
        
        parameters = []
        if not self._check(TokenType.RIGHT_PAREN):
            while True:
                param = self._consume(TokenType.IDENTIFIER, "Expected parameter name")
                parameters.append(param.value)
                
                if not self._match(TokenType.COMMA):
                    break
        
        self._consume(TokenType.RIGHT_PAREN, "Expected ')' after parameters")
        self._consume(TokenType.LEFT_BRACE, "Expected '{' before function body")
        
        body = self._block()
        
        return FunctionDeclaration(name, parameters, body)
    
    def _variable_declaration(self) -> VariableDeclaration:
        """Parse a variable declaration."""
        name = self._consume(TokenType.IDENTIFIER, "Expected variable name").value
        
        initializer = None
        if self._match(TokenType.ASSIGN):
            initializer = self._expression()
        
        self._consume(TokenType.SEMICOLON, "Expected ';' after variable declaration")
        return VariableDeclaration(name, initializer)
    
    def _statement(self) -> Statement:
        """Parse a statement."""
        if self._match(TokenType.IF):
            return self._if_statement()
        if self._match(TokenType.WHILE):
            return self._while_statement()
        if self._match(TokenType.RETURN):
            return self._return_statement()
        if self._match(TokenType.LEFT_BRACE):
            return Block(self._block())
        
        return self._expression_statement()
    
    def _if_statement(self) -> IfStatement:
        """Parse an if statement."""
        self._consume(TokenType.LEFT_PAREN, "Expected '(' after 'if'")
        condition = self._expression()
        self._consume(TokenType.RIGHT_PAREN, "Expected ')' after if condition")
        
        then_branch = [self._statement()]
        
        else_branch = None
        if self._match(TokenType.ELSE):
            else_branch = [self._statement()]
        
        return IfStatement(condition, then_branch, else_branch)
    
    def _while_statement(self) -> WhileStatement:
        """Parse a while statement."""
        self._consume(TokenType.LEFT_PAREN, "Expected '(' after 'while'")
        condition = self._expression()
        self._consume(TokenType.RIGHT_PAREN, "Expected ')' after while condition")
        
        body = [self._statement()]
        
        return WhileStatement(condition, body)
    
    def _return_statement(self) -> ReturnStatement:
        """Parse a return statement."""
        value = None
        if not self._check(TokenType.SEMICOLON):
            value = self._expression()
        
        self._consume(TokenType.SEMICOLON, "Expected ';' after return value")
        return ReturnStatement(value)
    
    def _expression_statement(self) -> ExpressionStatement:
        """Parse an expression statement."""
        expr = self._expression()
        self._consume(TokenType.SEMICOLON, "Expected ';' after expression")
        return ExpressionStatement(expr)
    
    def _block(self) -> List[Statement]:
        """Parse a block of statements."""
        statements = []
        
        while not self._check(TokenType.RIGHT_BRACE) and not self._is_at_end():
            if self._peek().type == TokenType.NEWLINE:
                self._advance()
                continue
            
            stmt = self._declaration()
            if stmt:
                statements.append(stmt)
        
        self._consume(TokenType.RIGHT_BRACE, "Expected '}' after block")
        return statements
    
    def _expression(self) -> Expression:
        """Parse an expression."""
        return self._assignment()
    
    def _assignment(self) -> Expression:
        """Parse an assignment expression."""
        expr = self._or()
        
        if self._match(TokenType.ASSIGN):
            value = self._assignment()
            
            if isinstance(expr, Identifier):
                return Assignment(expr.name, value)
            elif isinstance(expr, ArrayAccess):
                return ArrayAssignment(expr.array, expr.index, value)
            
            raise ParseError("Invalid assignment target", self._previous())
        
        return expr
    
    def _or(self) -> Expression:
        """Parse a logical OR expression."""
        expr = self._and()
        
        while self._match(TokenType.OR):
            operator = self._previous()
            right = self._and()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _and(self) -> Expression:
        """Parse a logical AND expression."""
        expr = self._equality()
        
        while self._match(TokenType.AND):
            operator = self._previous()
            right = self._equality()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _equality(self) -> Expression:
        """Parse an equality expression."""
        expr = self._comparison()
        
        while self._match(TokenType.EQUAL, TokenType.NOT_EQUAL):
            operator = self._previous()
            right = self._comparison()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _comparison(self) -> Expression:
        """Parse a comparison expression."""
        expr = self._term()
        
        while self._match(TokenType.GREATER_THAN, TokenType.GREATER_EQUAL,
                          TokenType.LESS_THAN, TokenType.LESS_EQUAL):
            operator = self._previous()
            right = self._term()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _term(self) -> Expression:
        """Parse a term expression (addition/subtraction)."""
        expr = self._factor()
        
        while self._match(TokenType.MINUS, TokenType.PLUS):
            operator = self._previous()
            right = self._factor()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _factor(self) -> Expression:
        """Parse a factor expression (multiplication/division)."""
        expr = self._unary()
        
        while self._match(TokenType.DIVIDE, TokenType.MULTIPLY, TokenType.MODULO):
            operator = self._previous()
            right = self._unary()
            expr = BinaryOperation(expr, operator, right)
        
        return expr
    
    def _unary(self) -> Expression:
        """Parse a unary expression."""
        if self._match(TokenType.NOT, TokenType.MINUS):
            operator = self._previous()
            right = self._unary()
            return UnaryOperation(operator, right)
        
        return self._call()
    
    def _call(self) -> Expression:
        """Parse a function call expression and array access."""
        expr = self._primary()
        
        while True:
            if self._match(TokenType.LEFT_PAREN):
                expr = self._finish_call(expr)
            elif self._match(TokenType.LEFT_BRACKET):
                index = self._expression()
                self._consume(TokenType.RIGHT_BRACKET, "Expected ']' after array index")
                expr = ArrayAccess(expr, index)
            else:
                break
        
        return expr
    
    def _finish_call(self, callee: Expression) -> Expression:
        """Finish parsing a function call."""
        arguments = []
        
        if not self._check(TokenType.RIGHT_PAREN):
            while True:
                arguments.append(self._expression())
                if not self._match(TokenType.COMMA):
                    break
        
        self._consume(TokenType.RIGHT_PAREN, "Expected ')' after arguments")
        
        if isinstance(callee, Identifier):
            return FunctionCall(callee.name, arguments)
        
        raise ParseError("Invalid function call", self._previous())
    
    def _primary(self) -> Expression:
        """Parse a primary expression."""
        if self._match(TokenType.TRUE):
            return Literal(True)
        
        if self._match(TokenType.FALSE):
            return Literal(False)
        
        if self._match(TokenType.NUMBER):
            value = self._previous().value
            return Literal(float(value) if '.' in value else int(value))
        
        if self._match(TokenType.STRING):
            # Remove quotes
            value = self._previous().value[1:-1]
            return Literal(value)
        
        if self._match(TokenType.IDENTIFIER):
            return Identifier(self._previous().value)
        
        if self._match(TokenType.LEFT_PAREN):
            expr = self._expression()
            self._consume(TokenType.RIGHT_PAREN, "Expected ')' after expression")
            return expr
        
        if self._match(TokenType.LEFT_BRACKET):
            return self._array_literal()
        
        raise ParseError("Expected expression", self._peek())
    
    def _array_literal(self) -> ArrayLiteral:
        """Parse an array literal [1, 2, 3]."""
        elements = []
        
        if not self._check(TokenType.RIGHT_BRACKET):
            while True:
                elements.append(self._expression())
                if not self._match(TokenType.COMMA):
                    break
        
        self._consume(TokenType.RIGHT_BRACKET, "Expected ']' after array elements")
        return ArrayLiteral(elements)
    
    def _match(self, *types: TokenType) -> bool:
        """Check if current token matches any of the given types."""
        for token_type in types:
            if self._check(token_type):
                self._advance()
                return True
        return False
    
    def _check(self, token_type: TokenType) -> bool:
        """Check if current token is of given type."""
        if self._is_at_end():
            return False
        return self._peek().type == token_type
    
    def _advance(self) -> Token:
        """Consume and return current token."""
        if not self._is_at_end():
            self.current += 1
        return self._previous()
    
    def _is_at_end(self) -> bool:
        """Check if we're at the end of tokens."""
        return self._peek().type == TokenType.EOF
    
    def _peek(self) -> Token:
        """Return current token without consuming it."""
        return self.tokens[self.current]
    
    def _previous(self) -> Token:
        """Return previous token."""
        return self.tokens[self.current - 1]
    
    def _consume(self, token_type: TokenType, message: str) -> Token:
        """Consume token of given type or raise error."""
        if self._check(token_type):
            return self._advance()
        
        raise ParseError(message, self._peek())
    
    def _synchronize(self) -> None:
        """Synchronize after a parse error."""
        self._advance()
        
        while not self._is_at_end():
            if self._previous().type == TokenType.SEMICOLON:
                return
            
            if self._peek().type in [TokenType.FUNCTION, TokenType.LET, 
                                   TokenType.IF, TokenType.WHILE, TokenType.RETURN]:
                return
            
            self._advance()
