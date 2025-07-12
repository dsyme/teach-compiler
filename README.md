# Teach - a simple programming language for teaching

Teach is a simple programming language designed for educational purposes. It aims to introduce programming concepts in an easy-to-understand manner, making it suitable for beginners.

The concepts in Teach are

- **Variables**: Used to store data values.
- **Functions**: Blocks of code that perform a specific task.
- **Control Structures**: Includes loops and conditionals to control the flow of the program.
- **Input/Output**: Mechanisms to interact with users.

## Example Code

```teach
// This is a simple program that prints "Hello, World!" to the console
function main() {
    print("Hello, World!");
}
main(); // Call the main function to execute the program
```

## TODO

- [ ] Write the language vision
- [ ] Write the language teaching goals
- [ ] Write the language specification
- [ ] Add more examples
- [ ] Implement error handling
- [ ] Create a comprehensive tutorial
- [ ] Develop an interpreter for the Teach language
- [ ] Implement a standard library with common functions
- [ ] Test cases
- [ ] Implement compiler to target different platforms

## Natural Language Actions

This repo uses GitHub Natural Language Actions.

```bash
gh extension install githubnext/gh-nlact
gh nlact compile
```

Or with parallel checkout of `gh-nlact`:

```bash
../gh-nlact/gh-nlact compile && git add .github/ && git commit -a -m "update files" && git push origin main
```

After you push your swarm will start running.
