"""
Interpreter for the Teach programming language.

This module implements the execution engine for the Teach language,
evaluating the AST produced by the parser.
"""

from typing import Any, Dict, List, Optional, Callable
from .parser import (
    ASTNode, Expression, Statement, Program, Literal, Identifier,
    BinaryOperation, UnaryOperation, FunctionCall, Assignment,
    VariableDeclaration, FunctionDeclaration, IfStatement, WhileStatement,
    ReturnStatement, ExpressionStatement, Block, ArrayLiteral, ArrayAccess,
    ArrayAssignment
)
from .lexer import TokenType


class ReturnValue(Exception):
    """Exception used to handle return statements."""
    def __init__(self, value: Any):
        self.value = value


class RuntimeError(Exception):
    """Exception raised for runtime errors."""
    def __init__(self, message: str):
        self.message = message
        super().__init__(message)


class Environment:
    """Environment for variable and function storage."""
    
    def __init__(self, enclosing: Optional['Environment'] = None):
        self.enclosing = enclosing
        self.values: Dict[str, Any] = {}
    
    def define(self, name: str, value: Any) -> None:
        """Define a variable in this environment."""
        self.values[name] = value
    
    def get(self, name: str) -> Any:
        """Get a variable value."""
        if name in self.values:
            return self.values[name]
        
        if self.enclosing is not None:
            return self.enclosing.get(name)
        
        raise RuntimeError(f"Undefined variable '{name}'")
    
    def assign(self, name: str, value: Any) -> None:
        """Assign a value to an existing variable."""
        if name in self.values:
            self.values[name] = value
            return
        
        if self.enclosing is not None:
            self.enclosing.assign(name, value)
            return
        
        raise RuntimeError(f"Undefined variable '{name}'")


class TeachFunction:
    """Represents a user-defined function."""
    
    def __init__(self, declaration: FunctionDeclaration, closure: Environment):
        self.declaration = declaration
        self.closure = closure
    
    def call(self, interpreter: 'Interpreter', arguments: List[Any]) -> Any:
        """Call the function with given arguments."""
        # Create new environment for function execution
        environment = Environment(self.closure)
        
        # Bind parameters to arguments
        if len(arguments) != len(self.declaration.parameters):
            raise RuntimeError(
                f"Expected {len(self.declaration.parameters)} arguments "
                f"but got {len(arguments)}"
            )
        
        for i, param in enumerate(self.declaration.parameters):
            environment.define(param, arguments[i])
        
        try:
            interpreter.execute_block(self.declaration.body, environment)
        except ReturnValue as return_value:
            return return_value.value
        
        return None


class Interpreter:
    """Interpreter for the Teach programming language."""
    
    def __init__(self):
        self.globals = Environment()
        self.environment = self.globals
        
        # Define built-in functions
        self._define_builtins()
    
    def _define_builtins(self) -> None:
        """Define built-in functions."""
        def builtin_print(*args):
            """Built-in print function."""
            output = ' '.join(str(arg) for arg in args)
            print(output)
            return None
        
        def builtin_input(prompt: str = "") -> str:
            """Built-in input function."""
            try:
                return input(str(prompt))
            except EOFError:
                return ""
        
        def builtin_len(obj: Any) -> int:
            """Built-in len function."""
            if isinstance(obj, str):
                return len(obj)
            elif isinstance(obj, list):
                return len(obj)
            else:
                raise RuntimeError(f"Cannot get length of {type(obj).__name__}")
        
        def builtin_str(obj: Any) -> str:
            """Built-in str function."""
            return str(obj)
        
        def builtin_int(obj: Any) -> int:
            """Built-in int function."""
            try:
                return int(obj)
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot convert {type(obj).__name__} to int")
        
        def builtin_float(obj: Any) -> float:
            """Built-in float function."""
            try:
                return float(obj)
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot convert {type(obj).__name__} to float")
        
        # Register built-in functions
        self.globals.define("print", builtin_print)
        self.globals.define("input", builtin_input)
        self.globals.define("len", builtin_len)
        self.globals.define("str", builtin_str)
        self.globals.define("int", builtin_int)
        self.globals.define("float", builtin_float)
    
    def interpret(self, program: Program) -> None:
        """Interpret a program."""
        try:
            for statement in program.statements:
                self.execute(statement)
        except RuntimeError as error:
            print(f"Runtime error: {error.message}")
        except Exception as error:
            print(f"Unexpected error: {error}")
    
    def execute(self, node: ASTNode) -> Any:
        """Execute an AST node."""
        if isinstance(node, Program):
            for statement in node.statements:
                self.execute(statement)
            return None
        
        elif isinstance(node, VariableDeclaration):
            value = None
            if node.initializer is not None:
                value = self.evaluate(node.initializer)
            self.environment.define(node.name, value)
            return None
        
        elif isinstance(node, FunctionDeclaration):
            function = TeachFunction(node, self.environment)
            self.environment.define(node.name, function)
            return None
        
        elif isinstance(node, IfStatement):
            condition = self.evaluate(node.condition)
            if self._is_truthy(condition):
                for stmt in node.then_branch:
                    self.execute(stmt)
            elif node.else_branch:
                for stmt in node.else_branch:
                    self.execute(stmt)
            return None
        
        elif isinstance(node, WhileStatement):
            while self._is_truthy(self.evaluate(node.condition)):
                for stmt in node.body:
                    self.execute(stmt)
            return None
        
        elif isinstance(node, ReturnStatement):
            value = None
            if node.value is not None:
                value = self.evaluate(node.value)
            raise ReturnValue(value)
        
        elif isinstance(node, ExpressionStatement):
            return self.evaluate(node.expression)
        
        elif isinstance(node, Block):
            self.execute_block(node.statements, Environment(self.environment))
            return None
        
        else:
            raise RuntimeError(f"Unknown statement type: {type(node).__name__}")
    
    def execute_block(self, statements: List[Statement], environment: Environment) -> None:
        """Execute a block of statements in a new environment."""
        previous = self.environment
        
        try:
            self.environment = environment
            for statement in statements:
                self.execute(statement)
        finally:
            self.environment = previous
    
    def evaluate(self, node: Expression) -> Any:
        """Evaluate an expression."""
        if isinstance(node, Literal):
            return node.value
        
        elif isinstance(node, Identifier):
            return self.environment.get(node.name)
        
        elif isinstance(node, Assignment):
            value = self.evaluate(node.value)
            self.environment.assign(node.name, value)
            return value
        
        elif isinstance(node, BinaryOperation):
            left = self.evaluate(node.left)
            right = self.evaluate(node.right)
            
            if node.operator.type == TokenType.PLUS:
                if isinstance(left, str) or isinstance(right, str):
                    return str(left) + str(right)
                return left + right
            elif node.operator.type == TokenType.MINUS:
                return left - right
            elif node.operator.type == TokenType.MULTIPLY:
                return left * right
            elif node.operator.type == TokenType.DIVIDE:
                if right == 0:
                    raise RuntimeError("Division by zero")
                return left / right
            elif node.operator.type == TokenType.MODULO:
                return left % right
            elif node.operator.type == TokenType.GREATER_THAN:
                return left > right
            elif node.operator.type == TokenType.GREATER_EQUAL:
                return left >= right
            elif node.operator.type == TokenType.LESS_THAN:
                return left < right
            elif node.operator.type == TokenType.LESS_EQUAL:
                return left <= right
            elif node.operator.type == TokenType.EQUAL:
                return left == right
            elif node.operator.type == TokenType.NOT_EQUAL:
                return left != right
            elif node.operator.type == TokenType.AND:
                return self._is_truthy(left) and self._is_truthy(right)
            elif node.operator.type == TokenType.OR:
                return self._is_truthy(left) or self._is_truthy(right)
            else:
                raise RuntimeError(f"Unknown binary operator: {node.operator.type}")
        
        elif isinstance(node, UnaryOperation):
            operand = self.evaluate(node.operand)
            
            if node.operator.type == TokenType.MINUS:
                return -operand
            elif node.operator.type == TokenType.NOT:
                return not self._is_truthy(operand)
            else:
                raise RuntimeError(f"Unknown unary operator: {node.operator.type}")
        
        elif isinstance(node, FunctionCall):
            function = self.environment.get(node.name)
            
            arguments = []
            for arg in node.arguments:
                arguments.append(self.evaluate(arg))
            
            if callable(function):
                # Built-in function
                try:
                    return function(*arguments)
                except TypeError as e:
                    raise RuntimeError(f"Error calling function '{node.name}': {e}")
            elif isinstance(function, TeachFunction):
                # User-defined function
                return function.call(self, arguments)
            else:
                raise RuntimeError(f"'{node.name}' is not a function")
        
        elif isinstance(node, ArrayLiteral):
            # Evaluate array literal [1, 2, 3]
            elements = []
            for element in node.elements:
                elements.append(self.evaluate(element))
            return elements
        
        elif isinstance(node, ArrayAccess):
            # Evaluate array access array[index]
            array_value = self.evaluate(node.array)
            index_value = self.evaluate(node.index)
            
            if not isinstance(array_value, list):
                raise RuntimeError(f"Array access requires an array, but variable contains a {type(array_value).__name__}")
            
            if not isinstance(index_value, int):
                raise RuntimeError(f"Array index must be a number, got {type(index_value).__name__}")
            
            if index_value < 0 or index_value >= len(array_value):
                raise RuntimeError(f"Array index {index_value} is out of bounds. Array has {len(array_value)} elements (indices 0-{len(array_value)-1})")
            
            return array_value[index_value]
        
        elif isinstance(node, ArrayAssignment):
            # Evaluate array assignment array[index] = value
            if not isinstance(node.array, Identifier):
                raise RuntimeError("Can only assign to array variables")
            
            array_value = self.environment.get(node.array.name)
            index_value = self.evaluate(node.index)
            new_value = self.evaluate(node.value)
            
            if not isinstance(array_value, list):
                raise RuntimeError(f"Array assignment requires an array, but variable contains a {type(array_value).__name__}")
            
            if not isinstance(index_value, int):
                raise RuntimeError(f"Array index must be a number, got {type(index_value).__name__}")
            
            if index_value < 0 or index_value >= len(array_value):
                raise RuntimeError(f"Array index {index_value} is out of bounds. Array has {len(array_value)} elements (indices 0-{len(array_value)-1})")
            
            array_value[index_value] = new_value
            return new_value
        
        else:
            raise RuntimeError(f"Unknown expression type: {type(node).__name__}")
    
    def _is_truthy(self, value: Any) -> bool:
        """Determine if a value is truthy."""
        if value is None:
            return False
        if isinstance(value, bool):
            return value
        if isinstance(value, (int, float)):
            return value != 0
        if isinstance(value, str):
            return len(value) > 0
        return True
