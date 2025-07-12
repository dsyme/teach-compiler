"""
Teach Programming Language

A simple programming language designed for educational purposes.
"""

__version__ = "0.1.0"
__author__ = "Teach Language Contributors"
__email__ = "noreply@github.com"
__license__ = "MIT"

from .interpreter import Interpreter
from .lexer import Lexer
from .parser import Parser

__all__ = ["Interpreter", "Lexer", "Parser"]