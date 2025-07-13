# Build Instructions for Teach Language

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- F# support (included with .NET SDK)

## Building the Project

### Build the main project:
```bash
dotnet build src/Teach.fsproj
```

### Build the test project:
```bash
dotnet build tests/Teach.Tests.fsproj
```

### Build the entire solution:
```bash
dotnet build Teach.sln
```

## Running Tests

### Run all tests:
```bash
dotnet test
```

### Run tests with verbose output:
```bash
dotnet test --verbosity normal
```

### Run specific test project:
```bash
dotnet test tests/Teach.Tests.fsproj
```

## Running the Teach Interpreter

### Build and run:
```bash
dotnet run --project src/Teach.fsproj
```

### Run with a file:
```bash
dotnet run --project src/Teach.fsproj -- examples/hello.teach
```

### Run in interactive mode:
```bash
dotnet run --project src/Teach.fsproj -- --interactive
```

### Run with verbose output:
```bash
dotnet run --project src/Teach.fsproj -- --verbose examples/hello.teach
```

## Publishing

### Create a self-contained executable:
```bash
dotnet publish -c Release -r win-x64 --self-contained
dotnet publish -c Release -r linux-x64 --self-contained
dotnet publish -c Release -r osx-x64 --self-contained
```

## Development Workflow

1. Make changes to the source code
2. Run tests to ensure everything works:
   ```bash
   dotnet test
   ```
3. Test with example programs:
   ```bash
   dotnet run --project src/Teach.fsproj -- examples/hello.teach
   ```
4. Test the REPL:
   ```bash
   dotnet run --project src/Teach.fsproj -- --interactive
   ```

## Project Structure

- `src/` - Source code
  - `Lexer.fs` - Tokenizer implementation
  - `Parser.fs` - Parser and AST definitions
  - `Interpreter.fs` - Interpreter implementation
  - `CLI.fs` - Command-line interface
  - `Program.fs` - Main entry point
- `tests/` - Test code
  - `LexerTests.fs` - Lexer unit tests
  - `ParserTests.fs` - Parser unit tests
  - `InterpreterTests.fs` - Interpreter unit tests
- `examples/` - Example Teach programs
- `src/Teach.fsproj` - Main project file
- `tests/Teach.Tests.fsproj` - Test project file
- `Teach.sln` - Solution file

## Troubleshooting

If you encounter build errors:

1. Make sure you have .NET 8.0 SDK installed:
   ```bash
   dotnet --version
   ```

2. Clean and rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```

3. Restore packages:
   ```bash
   dotnet restore
   ```

For more information, see the [F# documentation](https://docs.microsoft.com/en-us/dotnet/fsharp/).
