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

- [ ] Write the language vision, teaching goals, specification etc.
- [ ] Use the F# language to implement the Teach language

## Natural Language Actions

```
FORK=<enter a unique name>
gh repo fork https://github.com/githubnext/continuous-ai-swarm --fork-name $FORK --org githubnext --clone
cd $FORK
../gh-nlact/gh-nlact compile && git add .github/ && git commit -a -m "update files" && git push origin main
```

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
