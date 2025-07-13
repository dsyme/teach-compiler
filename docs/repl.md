---
layout: default
title: "Try Teach Online"
description: "Interactive Teach programming language REPL - try code directly in your browser"
---

# Try Teach Online

Experience the Teach programming language directly in your browser! This interactive REPL (Read-Eval-Print Loop) allows you to write and execute Teach code without installing anything.

## Interactive Shell

<div class="teach-repl"></div>

## Quick Examples

Try these examples in the REPL above:

### Hello World
```teach
print("Hello, World!")
```

### Variables and Math
```teach
let x = 10
let y = 20
print("x + y = " + toString(x + y))
```

### Functions
```teach
function greet(name) {
    return "Hello, " + name + "!"
}
print(greet("Alice"))
```

### Control Flow
```teach
for (i = 1; 6) {
    if (i % 2 == 0) {
        print(toString(i) + " is even")
    } else {
        print(toString(i) + " is odd")
    }
}
```

### Arrays
```teach
let numbers = [1, 2, 3, 4, 5]
let sum = 0
for (i = 0; length(numbers)) {
    sum = sum + numbers[i]
}
print("Sum: " + toString(sum))
```

## Features

- **Real-time Execution**: Code runs instantly in your browser
- **Command History**: Use up/down arrows to navigate previous commands
- **Error Handling**: Clear error messages help you learn
- **No Installation Required**: Start coding immediately

## Getting Started

1. Click in the input area at the bottom of the REPL
2. Type your Teach code
3. Press Enter to execute
4. See the results immediately

## Tips

- Use `print()` to display values
- Variables persist between commands
- Functions remain defined throughout your session
- Clear the screen with the clear button (🧹)
- Get help with the help button (❓)

## Next Steps

Ready to dive deeper? Check out our:

- [Getting Started Guide]({{ '/getting-started/' | relative_url }})
- [Complete Tutorial Series]({{ '/tutorials/' | relative_url }})
- [Example Programs]({{ '/examples/' | relative_url }})
- [Language Reference]({{ '/reference/' | relative_url }})

---

*The Teach interpreter runs entirely in your browser using JavaScript. Your code is not sent to any server.*