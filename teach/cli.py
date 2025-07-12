"""
Command-line interface for the Teach programming language.
"""

import sys
import argparse
from pathlib import Path
from typing import Optional

from .lexer import Lexer, LexerError
from .parser import Parser, ParseError
from .interpreter import Interpreter, RuntimeError as TeachRuntimeError


def read_file(file_path: str) -> str:
    """Read source code from a file."""
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            return f.read()
    except FileNotFoundError:
        print(f"Error: File '{file_path}' not found.")
        sys.exit(1)
    except IOError as e:
        print(f"Error reading file '{file_path}': {e}")
        sys.exit(1)


def run_source(source: str, debug: bool = False) -> None:
    """Run Teach source code."""
    try:
        # Lexical analysis
        lexer = Lexer(source)
        tokens = lexer.tokenize()
        
        if debug:
            print("Tokens:")
            for token in tokens:
                print(f"  {token}")
            print()
        
        # Syntax analysis
        parser = Parser(tokens)
        ast = parser.parse()
        
        if debug:
            print("AST:")
            print(f"  Program with {len(ast.statements)} statements")
            print()
        
        # Interpretation
        interpreter = Interpreter()
        interpreter.interpret(ast)
        
    except LexerError as e:
        print(f"Lexer error: {e}")
        sys.exit(1)
    except ParseError as e:
        print(f"Parse error: {e}")
        sys.exit(1)
    except TeachRuntimeError as e:
        print(f"Runtime error: {e}")
        sys.exit(1)
    except Exception as e:
        print(f"Unexpected error: {e}")
        sys.exit(1)


def run_file(file_path: str, debug: bool = False) -> None:
    """Run a Teach source file."""
    source = read_file(file_path)
    run_source(source, debug)


def run_repl() -> None:
    """Run the interactive REPL."""
    print("Teach Programming Language REPL")
    print("Type 'exit' to quit")
    print()
    
    interpreter = Interpreter()
    
    while True:
        try:
            line = input("teach> ")
            
            if line.strip() == 'exit':
                break
            
            if line.strip() == '':
                continue
            
            # Add semicolon if not present for expressions
            if not line.strip().endswith(';'):
                line += ';'
            
            # Tokenize and parse
            lexer = Lexer(line)
            tokens = lexer.tokenize()
            
            parser = Parser(tokens)
            ast = parser.parse()
            
            # Execute
            interpreter.interpret(ast)
            
        except KeyboardInterrupt:
            print("\nGoodbye!")
            break
        except EOFError:
            print("\nGoodbye!")
            break
        except (LexerError, ParseError, TeachRuntimeError) as e:
            print(f"Error: {e}")
        except Exception as e:
            print(f"Unexpected error: {e}")


def main() -> None:
    """Main entry point for the CLI."""
    parser = argparse.ArgumentParser(
        description="Teach Programming Language Interpreter",
        formatter_class=argparse.RawDescriptionHelpFormatter,
        epilog="""
Examples:
  teach                    # Start interactive REPL
  teach hello.teach        # Run a Teach program
  teach --debug hello.teach # Run with debug output
        """
    )
    
    parser.add_argument(
        'file',
        nargs='?',
        help='Teach source file to execute'
    )
    
    parser.add_argument(
        '--debug',
        action='store_true',
        help='Enable debug output (show tokens and AST)'
    )
    
    parser.add_argument(
        '--version',
        action='version',
        version='Teach 0.1.0'
    )
    
    args = parser.parse_args()
    
    if args.file:
        # Run file
        if not Path(args.file).exists():
            print(f"Error: File '{args.file}' not found.")
            sys.exit(1)
        
        run_file(args.file, args.debug)
    else:
        # Run REPL
        run_repl()


if __name__ == '__main__':
    main()