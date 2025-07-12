"""
Command Line Interface for the Teach Programming Language
"""

import argparse
import sys
from pathlib import Path
from typing import Optional

from teach import __version__


def main() -> None:
    """Main entry point for the teach command."""
    parser = argparse.ArgumentParser(
        description="Teach Programming Language Interpreter",
        prog="teach"
    )
    
    parser.add_argument(
        "--version",
        action="version",
        version=f"Teach {__version__}"
    )
    
    parser.add_argument(
        "file",
        nargs="?",
        help="Teach source file to execute"
    )
    
    parser.add_argument(
        "-i", "--interactive",
        action="store_true",
        help="Start interactive mode"
    )
    
    args = parser.parse_args()
    
    if args.file:
        run_file(args.file)
    elif args.interactive:
        run_interactive()
    else:
        print("Teach Programming Language")
        print(f"Version: {__version__}")
        print("Usage: teach [file] or teach -i for interactive mode")


def run_file(filename: str) -> None:
    """Run a Teach source file."""
    file_path = Path(filename)
    
    if not file_path.exists():
        print(f"Error: File '{filename}' not found", file=sys.stderr)
        sys.exit(1)
    
    if not file_path.suffix == ".teach":
        print(f"Warning: File '{filename}' doesn't have .teach extension")
    
    try:
        with open(file_path, "r", encoding="utf-8") as f:
            source = f.read()
        
        # TODO: Implement interpreter
        print(f"TODO: Execute Teach program from {filename}")
        print(f"Source code:\n{source}")
        
    except Exception as e:
        print(f"Error reading file: {e}", file=sys.stderr)
        sys.exit(1)


def run_interactive() -> None:
    """Run interactive REPL mode."""
    print(f"Teach {__version__} Interactive Mode")
    print("Type 'exit' or 'quit' to exit, 'help' for help.")
    
    while True:
        try:
            line = input("teach> ")
            
            if line.strip().lower() in ("exit", "quit"):
                print("Goodbye!")
                break
            elif line.strip().lower() == "help":
                print("Teach Programming Language Help")
                print("Commands:")
                print("  help - Show this help message")
                print("  exit/quit - Exit the interpreter")
                print("  <code> - Execute Teach code")
            elif line.strip():
                # TODO: Implement interpreter for interactive mode
                print(f"TODO: Execute: {line}")
            
        except KeyboardInterrupt:
            print("\nGoodbye!")
            break
        except EOFError:
            print("\nGoodbye!")
            break


if __name__ == "__main__":
    main()