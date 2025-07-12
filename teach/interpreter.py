"""Interpreter for the Teach programming language.

This module implements the execution engine for the Teach language,
evaluating the AST produced by the parser.
"""

from typing import Any, Dict, List, Optional, Callable
from .parser import (
    ASTNode, Expression, Statement, Program, Literal, Identifier,
    BinaryOperation, UnaryOperation, FunctionCall, Assignment,
    VariableDeclaration, FunctionDeclaration, IfStatement, WhileStatement,
    ReturnStatement, ExpressionStatement, Block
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
        
        # Mathematical functions
        def builtin_abs(number: Any) -> float:
            """Built-in abs function."""
            try:
                return abs(float(number))
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot get absolute value of {type(number).__name__}")
        
        def builtin_max(a: Any, b: Any) -> Any:
            """Built-in max function."""
            try:
                return max(a, b)
            except TypeError:
                raise RuntimeError(f"Cannot compare {type(a).__name__} and {type(b).__name__}")
        
        def builtin_min(a: Any, b: Any) -> Any:
            """Built-in min function."""
            try:
                return min(a, b)
            except TypeError:
                raise RuntimeError(f"Cannot compare {type(a).__name__} and {type(b).__name__}")
        
        def builtin_sqrt(number: Any) -> float:
            """Built-in sqrt function."""
            try:
                import math
                num = float(number)
                if num < 0:
                    raise RuntimeError("Cannot take square root of negative number")
                return math.sqrt(num)
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot take square root of {type(number).__name__}")
        
        def builtin_pow(base: Any, exponent: Any) -> float:
            """Built-in pow function."""
            try:
                return pow(float(base), float(exponent))
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot raise {type(base).__name__} to power of {type(exponent).__name__}")
        
        def builtin_round(number: Any) -> int:
            """Built-in round function."""
            try:
                return round(float(number))
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot round {type(number).__name__}")
        
        def builtin_floor(number: Any) -> int:
            """Built-in floor function."""
            try:
                import math
                return math.floor(float(number))
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot floor {type(number).__name__}")
        
        def builtin_ceil(number: Any) -> int:
            """Built-in ceil function."""
            try:
                import math
                return math.ceil(float(number))
            except (ValueError, TypeError):
                raise RuntimeError(f"Cannot ceil {type(number).__name__}")
        
        # String functions
        def builtin_substring(string: Any, start: Any, end: Any) -> str:
            """Built-in substring function."""
            try:
                s = str(string)
                start_idx = int(start)
                end_idx = int(end)
                return s[start_idx:end_idx]
            except (ValueError, TypeError):
                raise RuntimeError("Invalid arguments for substring function")
        
        def builtin_uppercase(string: Any) -> str:
            """Built-in uppercase function."""
            return str(string).upper()
        
        def builtin_lowercase(string: Any) -> str:
            """Built-in lowercase function."""
            return str(string).lower()
        
        def builtin_split(string: Any, delimiter: Any) -> List[str]:
            """Built-in split function."""
            return str(string).split(str(delimiter))
        
        def builtin_join(array: Any, delimiter: Any) -> str:
            """Built-in join function."""
            if not isinstance(array, list):
                raise RuntimeError("First argument to join must be an array")
            return str(delimiter).join(str(item) for item in array)
        
        def builtin_replace(string: Any, old: Any, new: Any) -> str:
            """Built-in replace function."""
            return str(string).replace(str(old), str(new))
        
        # Array functions
        def builtin_push(array: Any, value: Any) -> None:
            """Built-in push function."""
            if not isinstance(array, list):
                raise RuntimeError("First argument to push must be an array")
            array.append(value)
            return None
        
        def builtin_pop(array: Any) -> Any:
            """Built-in pop function."""
            if not isinstance(array, list):
                raise RuntimeError("Argument to pop must be an array")
            if len(array) == 0:
                raise RuntimeError("Cannot pop from empty array")
            return array.pop()
        
        def builtin_sort(array: Any) -> None:
            """Built-in sort function."""
            if not isinstance(array, list):
                raise RuntimeError("Argument to sort must be an array")
            try:
                array.sort()
            except TypeError:
                raise RuntimeError("Cannot sort array with incomparable elements")
            return None
        
        def builtin_reverse(array: Any) -> None:
            """Built-in reverse function."""
            if not isinstance(array, list):
                raise RuntimeError("Argument to reverse must be an array")
            array.reverse()
            return None
        
        def builtin_slice(array: Any, start: Any, end: Any) -> List[Any]:
            """Built-in slice function."""
            if not isinstance(array, list):
                raise RuntimeError("First argument to slice must be an array")
            try:
                start_idx = int(start)
                end_idx = int(end)
                return array[start_idx:end_idx]
            except (ValueError, TypeError):
                raise RuntimeError("Invalid arguments for slice function")
        
        # Educational utility functions
        def builtin_random() -> float:
            """Built-in random function."""
            import random
            return random.random()
        
        def builtin_random_int(min_val: Any, max_val: Any) -> int:
            """Built-in randomInt function."""
            import random
            try:
                min_int = int(min_val)
                max_int = int(max_val)
                return random.randint(min_int, max_int)
            except (ValueError, TypeError):
                raise RuntimeError("randomInt requires two integer arguments")
        
        def builtin_sleep(seconds: Any) -> None:
            """Built-in sleep function."""
            import time
            try:
                time.sleep(float(seconds))
            except (ValueError, TypeError):
                raise RuntimeError("Sleep requires a number argument")
            return None
        
        def builtin_clear() -> None:
            """Built-in clear function."""
            import os
            os.system('cls' if os.name == 'nt' else 'clear')
            return None
        
        def builtin_type(value: Any) -> str:
            """Built-in type function."""
            if isinstance(value, bool):
                return "boolean"
            elif isinstance(value, int):
                return "number"
            elif isinstance(value, float):
                return "number"
            elif isinstance(value, str):
                return "string"
            elif isinstance(value, list):
                return "array"
            elif callable(value):
                return "function"
            else:
                return "unknown"
        
        # Register built-in functions
        self.globals.define("print", builtin_print)
        self.globals.define("input", builtin_input)
        self.globals.define("len", builtin_len)
        self.globals.define("str", builtin_str)
        self.globals.define("int", builtin_int)
        self.globals.define("float", builtin_float)
        
        # Mathematical functions
        self.globals.define("abs", builtin_abs)
        self.globals.define("max", builtin_max)
        self.globals.define("min", builtin_min)
        self.globals.define("sqrt", builtin_sqrt)
        self.globals.define("pow", builtin_pow)
        self.globals.define("round", builtin_round)
        self.globals.define("floor", builtin_floor)
        self.globals.define("ceil", builtin_ceil)
        
        # String functions
        self.globals.define("substring", builtin_substring)
        self.globals.define("uppercase", builtin_uppercase)
        self.globals.define("lowercase", builtin_lowercase)
        self.globals.define("split", builtin_split)
        self.globals.define("join", builtin_join)
        self.globals.define("replace", builtin_replace)
        
        # Array functions
        self.globals.define("push", builtin_push)
        self.globals.define("pop", builtin_pop)
        self.globals.define("sort", builtin_sort)
        self.globals.define("reverse", builtin_reverse)
        self.globals.define("slice", builtin_slice)
        
        # Educational utility functions
        self.globals.define("random", builtin_random)
        self.globals.define("randomInt", builtin_random_int)
        self.globals.define("sleep", builtin_sleep)
        self.globals.define("clear", builtin_clear)
        self.globals.define("type", builtin_type)
    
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
