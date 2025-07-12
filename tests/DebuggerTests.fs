module Teach.Tests.DebuggerTests

open Xunit
open FsUnit.Xunit
open Teach.Parser
open Teach.Interpreter
open Teach.Debugger

[<Fact>]
let ``valueToString formats numbers correctly`` () =
    let intValue = Number 42.0
    let floatValue = Number 3.14
    
    valueToString intValue |> should equal "42 (number)"
    valueToString floatValue |> should equal "3.14 (number)"

[<Fact>]
let ``valueToString formats strings correctly`` () =
    let stringValue = String "Hello World"
    
    valueToString stringValue |> should equal "\"Hello World\" (text)"

[<Fact>]
let ``valueToString formats booleans correctly`` () =
    let trueValue = Boolean true
    let falseValue = Boolean false
    
    valueToString trueValue |> should equal "true (true/false)"
    valueToString falseValue |> should equal "false (true/false)"

[<Fact>]
let ``valueToString formats unit correctly`` () =
    let unitValue = Unit
    
    valueToString unitValue |> should equal "(no value)"

[<Fact>]
let ``explainStatement provides meaningful explanations`` () =
    let numberLiteral = Expression (NumberLiteral 42.0)
    let stringLiteral = Expression (StringLiteral "Hello")
    let booleanLiteral = Expression (BooleanLiteral true)
    let identifier = Expression (Identifier "x")
    
    explainStatement numberLiteral |> should contain "Using the number 42"
    explainStatement stringLiteral |> should contain "Using the text \"Hello\""
    explainStatement booleanLiteral |> should contain "Using the value true"
    explainStatement identifier |> should contain "Getting the value of variable 'x'"

[<Fact>]
let ``explainStatement explains binary operations`` () =
    let addition = Expression (BinaryOp (NumberLiteral 5.0, "+", NumberLiteral 3.0))
    let subtraction = Expression (BinaryOp (NumberLiteral 5.0, "-", NumberLiteral 3.0))
    let multiplication = Expression (BinaryOp (NumberLiteral 5.0, "*", NumberLiteral 3.0))
    let division = Expression (BinaryOp (NumberLiteral 5.0, "/", NumberLiteral 3.0))
    
    explainStatement addition |> should contain "Adding two values together"
    explainStatement subtraction |> should contain "Subtracting one value from another"
    explainStatement multiplication |> should contain "Multiplying two values"
    explainStatement division |> should contain "Dividing one value by another"

[<Fact>]
let ``explainStatement explains comparison operations`` () =
    let equality = Expression (BinaryOp (NumberLiteral 5.0, "==", NumberLiteral 3.0))
    let inequality = Expression (BinaryOp (NumberLiteral 5.0, "!=", NumberLiteral 3.0))
    let lessThan = Expression (BinaryOp (NumberLiteral 5.0, "<", NumberLiteral 3.0))
    let greaterThan = Expression (BinaryOp (NumberLiteral 5.0, ">", NumberLiteral 3.0))
    
    explainStatement equality |> should contain "Checking if two values are equal"
    explainStatement inequality |> should contain "Checking if two values are different"
    explainStatement lessThan |> should contain "Checking if the first value is less than the second"
    explainStatement greaterThan |> should contain "Checking if the first value is greater than the second"

[<Fact>]
let ``explainStatement explains logical operations`` () =
    let andOperation = Expression (BinaryOp (BooleanLiteral true, "&&", BooleanLiteral false))
    let orOperation = Expression (BinaryOp (BooleanLiteral true, "||", BooleanLiteral false))
    
    explainStatement andOperation |> should contain "Checking if both conditions are true"
    explainStatement orOperation |> should contain "Checking if at least one condition is true"

[<Fact>]
let ``explainStatement explains unary operations`` () =
    let negation = Expression (UnaryOp ("!", BooleanLiteral true))
    let negative = Expression (UnaryOp ("-", NumberLiteral 5.0))
    
    explainStatement negation |> should contain "Checking the opposite of a true/false value"
    explainStatement negative |> should contain "Making a number negative"

[<Fact>]
let ``explainStatement explains function calls`` () =
    let functionCall = Expression (FunctionCall ("print", [StringLiteral "Hello"]))
    
    explainStatement functionCall |> should contain "Calling function 'print' with 1 argument(s)"

[<Fact>]
let ``explainStatement explains assignments`` () =
    let assignment = Assignment ("x", NumberLiteral 42.0)
    
    explainStatement assignment |> should contain "Storing a value in variable 'x'"

[<Fact>]
let ``explainStatement explains function definitions`` () =
    let functionDef = FunctionDef ("test", ["a"; "b"], [])
    
    explainStatement functionDef |> should contain "Defining function 'test' with 2 parameter(s)"

[<Fact>]
let ``explainStatement explains if statements`` () =
    let ifWithElse = IfStatement (BooleanLiteral true, [], Some [])
    let ifWithoutElse = IfStatement (BooleanLiteral true, [], None)
    
    explainStatement ifWithElse |> should contain "if something is true, do one thing; otherwise, do another"
    explainStatement ifWithoutElse |> should contain "if something is true, do something"

[<Fact>]
let ``explainStatement explains while loops`` () =
    let whileLoop = WhileStatement (BooleanLiteral true, [])
    
    explainStatement whileLoop |> should contain "Repeating actions while a condition is true"

[<Fact>]
let ``explainStatement explains return statements`` () =
    let returnWithValue = ReturnStatement (Some (NumberLiteral 42.0))
    let returnWithoutValue = ReturnStatement None
    
    explainStatement returnWithValue |> should contain "Returning a value from a function"
    explainStatement returnWithoutValue |> should contain "Returning from a function (no value)"

[<Fact>]
let ``explainStatement explains blocks`` () =
    let block = Block [Assignment ("x", NumberLiteral 1.0); Assignment ("y", NumberLiteral 2.0)]
    
    explainStatement block |> should contain "Executing a block of 2 statement(s)"

[<Fact>]
let ``formatVariables shows empty state`` () =
    let variables = Map.empty
    
    let result = formatVariables variables None false
    
    result |> should contain "Variables: (none defined yet)"

[<Fact>]
let ``formatVariables shows variables correctly`` () =
    let variables = Map.ofList [("x", Number 5.0); ("name", String "John")]
    
    let result = formatVariables variables None false
    
    result |> should contain "Variables:"
    result |> should contain "x = 5 (number)"
    result |> should contain "name = \"John\" (text)"

[<Fact>]
let ``formatVariables highlights changes`` () =
    let oldVariables = Map.ofList [("x", Number 5.0)]
    let newVariables = Map.ofList [("x", Number 10.0); ("y", String "new")]
    
    let result = formatVariables newVariables (Some oldVariables) true
    
    result |> should contain "🔄 x = 10 (number)  (changed!)"
    result |> should contain "🔄 y = \"new\" (text)  (changed!)"

[<Fact>]
let ``createDebugStep creates proper debug step`` () =
    let statement = Assignment ("x", NumberLiteral 42.0)
    let variables = Map.ofList [("x", Number 42.0)]
    
    let debugStep = createDebugStep 1 statement variables
    
    debugStep.StepNumber |> should equal 1
    debugStep.StatementType |> should equal "Assignment"
    debugStep.Statement |> should equal statement
    debugStep.Variables |> should equal variables
    debugStep.Message |> should contain "Step 1: Assignment"
    debugStep.Explanation |> should contain "Storing a value in variable 'x'"

[<Fact>]
let ``analyzeProgram detects potential infinite loops`` () =
    let infiniteLoop = [WhileStatement (BooleanLiteral true, [])]
    
    let warnings = analyzeProgram infiniteLoop
    
    warnings |> should not' (be Empty)
    warnings |> should contain "⚠️  Warning: Potential infinite loop detected (while true)"

[<Fact>]
let ``analyzeProgram detects unreachable code`` () =
    let unreachableCode = [
        ReturnStatement (Some (NumberLiteral 1.0))
        Assignment ("x", NumberLiteral 2.0)  // This is unreachable
    ]
    
    let warnings = analyzeProgram unreachableCode
    
    warnings |> should not' (be Empty)
    warnings |> should contain "⚠️  Warning: Code after return statement may not be executed"

[<Fact>]
let ``getEducationalTips provides helpful tips`` () =
    let program = [
        FunctionDef ("test", [], [])
        IfStatement (BooleanLiteral true, [], None)
        WhileStatement (BooleanLiteral true, [])
    ]
    
    let tips = getEducationalTips program
    
    tips |> should not' (be Empty)
    tips |> should contain "💡 Great! You're using functions. Functions help organize your code and make it reusable."
    tips |> should contain "💡 Nice! You're using if statements to make decisions in your code."
    tips |> should contain "💡 Excellent! You're using loops to repeat actions efficiently."

[<Fact>]
let ``getEducationalTips suggests functions when none are used`` () =
    let program = [Assignment ("x", NumberLiteral 42.0)]
    
    let tips = getEducationalTips program
    
    tips |> should contain "💡 Tip: Consider using functions to organize your code better."

[<Fact>]
let ``defaultDebugConfig has sensible defaults`` () =
    defaultDebugConfig.ShowVariables |> should equal true
    defaultDebugConfig.ShowSteps |> should equal true
    defaultDebugConfig.ShowExplanations |> should equal true
    defaultDebugConfig.PauseAtEachStep |> should equal false
    defaultDebugConfig.HighlightChanges |> should equal true