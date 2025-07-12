"""
Parser for the Teach Programming Language

Parses tokens into an Abstract Syntax Tree (AST).
"""

from abc import ABC, abstractmethod
from dataclasses import dataclass
from typing import List, Optional, Union, Any

from teach.lexer import Token, TokenType


class ASTNode(ABC):
    """Base class for AST nodes."""
    pass


@dataclass
class Program(ASTNode):
    """Root node of the AST."""
    statements: List["Statement"]


class Statement(ASTNode):
    """Base class for statements."""
    pass


class Expression(ASTNode):
    """Base class for expressions."""
    pass


@dataclass
class FunctionDeclaration(Statement):
    """Function declaration statement."""
    name: str
    parameters: List[str]
    body: List[Statement]


@dataclass
class IfStatement(Statement):
    """If statement."""
    condition: Expression
    then_branch: List[Statement]
    else_branch: Optional[List[Statement]] = None


@dataclass
class WhileStatement(Statement):
    """While loop statement."""
    condition: Expression
    body: List[Statement]


@dataclass
class ReturnStatement(Statement):
    """Return statement."""
    value: Optional[Expression] = None


@dataclass
class ExpressionStatement(Statement):
    """Expression used as a statement."""
    expression: Expression


@dataclass
class AssignmentExpression(Expression):
    """Assignment expression."""
    name: str
    value: Expression


@dataclass
class BinaryExpression(Expression):
    """Binary expression."""
    left: Expression
    operator: str
    right: Expression


@dataclass
class UnaryExpression(Expression):
    """Unary expression."""
    operator: str
    operand: Expression


@dataclass
class CallExpression(Expression):
    """Function call expression."""
    callee: Expression
    arguments: List[Expression]


@dataclass
class Identifier(Expression):
    """Identifier expression."""
    name: str


@dataclass
class NumberLiteral(Expression):
    """Number literal expression."""
    value: Union[int, float]


@dataclass
class StringLiteral(Expression):
    """String literal expression."""
    value: str


@dataclass
class BooleanLiteral(Expression):
    """Boolean literal expression."""
    value: bool


class ParseError(Exception):
    """Exception raised when parsing fails."""
    pass


class Parser:
    """Parser for the Teach programming language."""
    
    def __init__(self, tokens: List[Token]) -> None:
        self.tokens = tokens
        self.current = 0
    
    def parse(self) -> Program:
        """Parse tokens into an AST."""
        statements = []
        
        while not self.is_at_end():
            if self.match(TokenType.NEWLINE, TokenType.COMMENT):
                continue
            
            stmt = self.statement()
            if stmt:
                statements.append(stmt)
        
        return Program(statements)
    
    def statement(self) -> Optional[Statement]:
        """Parse a statement."""
        try:
            if self.match(TokenType.FUNCTION):
                return self.function_declaration()
            
            if self.match(TokenType.IF):
                return self.if_statement()
            
            if self.match(TokenType.WHILE):
                return self.while_statement()
            
            if self.match(TokenType.RETURN):
                return self.return_statement()
            
            return self.expression_statement()
        
        except ParseError:
            self.synchronize()
            return None
    
    def function_declaration(self) -> FunctionDeclaration:
        """Parse a function declaration."""
        name = self.consume(TokenType.IDENTIFIER, "Expected function name").value
        
        self.consume(TokenType.LEFT_PAREN, "Expected '(' after function name")
        
        parameters = []
        if not self.check(TokenType.RIGHT_PAREN):
            parameters.append(self.consume(TokenType.IDENTIFIER, "Expected parameter name").value)
            while self.match(TokenType.COMMA):
                parameters.append(self.consume(TokenType.IDENTIFIER, "Expected parameter name").value)
        
        self.consume(TokenType.RIGHT_PAREN, "Expected ')' after parameters")
        self.consume(TokenType.LEFT_BRACE, "Expected '{' before function body")
        
        body = []
        while not self.check(TokenType.RIGHT_BRACE) and not self.is_at_end():
            if self.match(TokenType.NEWLINE, TokenType.COMMENT):
                continue
            
            stmt = self.statement()
            if stmt:
                body.append(stmt)
        
        self.consume(TokenType.RIGHT_BRACE, "Expected '}' after function body")
        
        return FunctionDeclaration(name, parameters, body)
    
    def if_statement(self) -> IfStatement:
        """Parse an if statement."""
        self.consume(TokenType.LEFT_PAREN, "Expected '(' after 'if'")
        condition = self.expression()
        self.consume(TokenType.RIGHT_PAREN, "Expected ')' after if condition")
        
        self.consume(TokenType.LEFT_BRACE, "Expected '{' before if body")
        
        then_branch = []
        while not self.check(TokenType.RIGHT_BRACE) and not self.is_at_end():
            if self.match(TokenType.NEWLINE, TokenType.COMMENT):
                continue
            
            stmt = self.statement()
            if stmt:
                then_branch.append(stmt)
        
        self.consume(TokenType.RIGHT_BRACE, "Expected '}' after if body")
        
        else_branch = None
        if self.match(TokenType.ELSE):
            self.consume(TokenType.LEFT_BRACE, "Expected '{' before else body")
            
            else_branch = []
            while not self.check(TokenType.RIGHT_BRACE) and not self.is_at_end():
                if self.match(TokenType.NEWLINE, TokenType.COMMENT):
                    continue
                
                stmt = self.statement()
                if stmt:
                    else_branch.append(stmt)
            
            self.consume(TokenType.RIGHT_BRACE, "Expected '}' after else body")
        
        return IfStatement(condition, then_branch, else_branch)
    
    def while_statement(self) -> WhileStatement:
        """Parse a while statement."""
        self.consume(TokenType.LEFT_PAREN, "Expected '(' after 'while'")
        condition = self.expression()
        self.consume(TokenType.RIGHT_PAREN, "Expected ')' after while condition")
        
        self.consume(TokenType.LEFT_BRACE, "Expected '{' before while body")
        
        body = []
        while not self.check(TokenType.RIGHT_BRACE) and not self.is_at_end():
            if self.match(TokenType.NEWLINE, TokenType.COMMENT):
                continue
            
            stmt = self.statement()
            if stmt:
                body.append(stmt)
        
        self.consume(TokenType.RIGHT_BRACE, "Expected '}' after while body")
        
        return WhileStatement(condition, body)
    
    def return_statement(self) -> ReturnStatement:
        """Parse a return statement."""
        value = None
        if not self.check(TokenType.SEMICOLON) and not self.check(TokenType.NEWLINE):
            value = self.expression()
        
        self.consume_statement_terminator()
        return ReturnStatement(value)
    
    def expression_statement(self) -> ExpressionStatement:
        """Parse an expression statement."""
        expr = self.expression()
        self.consume_statement_terminator()
        return ExpressionStatement(expr)
    
    def expression(self) -> Expression:
        """Parse an expression."""
        return self.assignment()
    
    def assignment(self) -> Expression:
        """Parse an assignment expression."""
        expr = self.logical_or()
        
        if self.match(TokenType.ASSIGN):
            value = self.assignment()
            
            if isinstance(expr, Identifier):
                return AssignmentExpression(expr.name, value)
            
            raise ParseError("Invalid assignment target")
        
        return expr
    
    def logical_or(self) -> Expression:
        """Parse a logical OR expression."""
        expr = self.logical_and()
        
        while self.match(TokenType.OR):
            operator = self.previous().value
            right = self.logical_and()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def logical_and(self) -> Expression:
        """Parse a logical AND expression."""
        expr = self.equality()
        
        while self.match(TokenType.AND):
            operator = self.previous().value
            right = self.equality()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def equality(self) -> Expression:
        """Parse an equality expression."""
        expr = self.comparison()
        
        while self.match(TokenType.EQUAL, TokenType.NOT_EQUAL):
            operator = self.previous().value
            right = self.comparison()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def comparison(self) -> Expression:
        """Parse a comparison expression."""
        expr = self.term()
        
        while self.match(TokenType.GREATER_THAN, TokenType.GREATER_EQUAL,
                         TokenType.LESS_THAN, TokenType.LESS_EQUAL):
            operator = self.previous().value
            right = self.term()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def term(self) -> Expression:
        """Parse a term expression."""
        expr = self.factor()
        
        while self.match(TokenType.PLUS, TokenType.MINUS):
            operator = self.previous().value
            right = self.factor()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def factor(self) -> Expression:
        """Parse a factor expression."""
        expr = self.unary()
        
        while self.match(TokenType.MULTIPLY, TokenType.DIVIDE, TokenType.MODULO):
            operator = self.previous().value
            right = self.unary()
            expr = BinaryExpression(expr, operator, right)
        
        return expr
    
    def unary(self) -> Expression:
        """Parse a unary expression."""
        if self.match(TokenType.NOT, TokenType.MINUS):
            operator = self.previous().value
            expr = self.unary()
            return UnaryExpression(operator, expr)
        
        return self.call()
    
    def call(self) -> Expression:
        """Parse a function call expression."""
        expr = self.primary()
        
        while True:
            if self.match(TokenType.LEFT_PAREN):
                expr = self.finish_call(expr)
            else:
                break
        
        return expr
    
    def finish_call(self, callee: Expression) -> CallExpression:
        """Finish parsing a function call."""
        arguments = []
        
        if not self.check(TokenType.RIGHT_PAREN):
            arguments.append(self.expression())
            while self.match(TokenType.COMMA):
                arguments.append(self.expression())
        
        self.consume(TokenType.RIGHT_PAREN, "Expected ')' after arguments")
        return CallExpression(callee, arguments)
    
    def primary(self) -> Expression:
        """Parse a primary expression."""
        if self.match(TokenType.TRUE):
            return BooleanLiteral(True)
        
        if self.match(TokenType.FALSE):
            return BooleanLiteral(False)
        
        if self.match(TokenType.NUMBER):
            value = self.previous().value
            if "." in value:
                return NumberLiteral(float(value))
            else:
                return NumberLiteral(int(value))
        
        if self.match(TokenType.STRING):
            return StringLiteral(self.previous().value)
        
        if self.match(TokenType.IDENTIFIER):
            return Identifier(self.previous().value)
        
        if self.match(TokenType.LEFT_PAREN):
            expr = self.expression()
            self.consume(TokenType.RIGHT_PAREN, "Expected ')' after expression")
            return expr
        
        raise ParseError(f"Unexpected token: {self.peek()}")
    
    def consume_statement_terminator(self) -> None:
        """Consume a statement terminator (semicolon or newline)."""
        if not self.match(TokenType.SEMICOLON, TokenType.NEWLINE) and not self.is_at_end():
            if not self.check(TokenType.RIGHT_BRACE):
                raise ParseError("Expected ';' or newline after statement")
    
    def match(self, *token_types: TokenType) -> bool:
        """Check if current token matches any of the given types."""
        for token_type in token_types:
            if self.check(token_type):
                self.advance()
                return True
        return False
    
    def check(self, token_type: TokenType) -> bool:
        """Check if current token is of given type."""
        if self.is_at_end():
            return False
        return self.peek().type == token_type
    
    def advance(self) -> Token:
        """Consume current token and return it."""
        if not self.is_at_end():
            self.current += 1
        return self.previous()
    
    def is_at_end(self) -> bool:
        """Check if we've reached the end of tokens."""
        return self.peek().type == TokenType.EOF
    
    def peek(self) -> Token:
        """Return current token without consuming it."""
        return self.tokens[self.current]
    
    def previous(self) -> Token:
        """Return previous token."""
        return self.tokens[self.current - 1]
    
    def consume(self, token_type: TokenType, message: str) -> Token:
        """Consume token of given type or raise error."""
        if self.check(token_type):
            return self.advance()
        
        current_token = self.peek()
        raise ParseError(f"{message}. Got {current_token.type} at line {current_token.line}")
    
    def synchronize(self) -> None:
        """Synchronize after a parse error."""
        self.advance()
        
        while not self.is_at_end():
            if self.previous().type == TokenType.SEMICOLON:
                return
            
            if self.peek().type in [TokenType.FUNCTION, TokenType.IF, TokenType.WHILE, TokenType.RETURN]:
                return
            
            self.advance()