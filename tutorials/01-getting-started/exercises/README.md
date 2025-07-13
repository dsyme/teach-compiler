# Tutorial 1 Exercises

These exercises will help you practice what you've learned in Tutorial 1. Work through them at your own pace, and don't worry if you need to look back at the tutorial or examples for help!

## Exercise 1: Modify the Greeting

**Goal**: Practice editing existing code and personalizing programs.

**Instructions**: 
1. Take the "Hello, World!" program from the examples
2. Change it to print your own name instead of "World"
3. Save it as `my-greeting.teach` and run it

**Expected Output**: 
```
Hello, [Your Name]!
```

## Exercise 2: Multiple Messages

**Goal**: Practice writing multiple print statements.

**Instructions**:
1. Create a new file called `three-messages.teach`
2. Write a program that prints exactly three different messages
3. Each message should be on its own line
4. Make the messages about something you enjoy (favorite food, hobby, etc.)

**Example Output**:
```
I love eating pizza!
My favorite hobby is drawing.
I enjoy listening to music.
```

## Exercise 3: Create Your Own Function

**Goal**: Practice creating and naming your own functions.

**Instructions**:
1. Create a file called `about-me.teach`
2. Write a function called `aboutMe` (notice the camelCase naming)
3. Inside the function, print at least 4 lines of information about yourself:
   - Your name
   - Your age or grade
   - Your favorite subject or hobby
   - Something you want to learn

**Template to get you started**:
```teach
function aboutMe() {
    // Add your print statements here
}

// Don't forget to call your function!
```

## Exercise 4: Interactive Mode Practice

**Goal**: Get comfortable with the REPL (interactive mode).

**Instructions**:
1. Open Teach in interactive mode: `teach --interactive`
2. Try these commands one by one:
   - `print("Hello from REPL!");`
   - `print("I can type directly here!");`
   - `print("This is pretty cool!");`
3. Try making up your own print statements
4. Type `exit` when you're done

**Note**: There's no file to create for this exercise - just practice using interactive mode!

## Exercise 5: Add Comments

**Goal**: Practice writing helpful comments.

**Instructions**:
1. Take the `03-multiple-messages.teach` example
2. Copy it to a new file called `commented-messages.teach`
3. Add helpful comments that explain:
   - What the program does (at the top)
   - What the function does
   - What each print statement does
4. Use both comment styles shown in the tutorial

## Exercise 6: Fix the Mistakes

**Goal**: Practice debugging and recognizing common errors.

**Instructions**:
The following program has several mistakes. Copy it to a file called `fix-me.teach` and correct all the errors:

```teach
// This program has mistakes - can you fix them?
function sayGoodbye() {
    print('Goodbye!');
    print("See you later!")
    Print("Have a great day!");
}

// Missing function call here
```

**Hints**:
- Check the quotes
- Check for missing semicolons
- Check the capitalization
- Make sure the function gets called

## Exercise 7: Create a Story Program

**Goal**: Practice creating a longer program with multiple functions.

**Instructions**:
1. Create a file called `short-story.teach`
2. Write three functions:
   - `beginning()` - prints the start of a story
   - `middle()` - prints what happens next
   - `ending()` - prints how the story ends
3. Call all three functions in order to tell a complete story
4. Add comments explaining each part

**Example structure**:
```teach
// A short story about [your topic]

function beginning() {
    // Print the opening of your story
}

function middle() {
    // Print what happens in the middle
}

function ending() {
    // Print how the story concludes
}

// Tell the complete story
beginning();
middle();
ending();
```

## Bonus Challenge: ASCII Art

**Goal**: Have fun with print statements while practicing precise syntax.

**Instructions**:
1. Create a file called `ascii-art.teach`
2. Use multiple print statements to draw a simple picture using text characters
3. Try drawing something simple like a house, tree, or smiley face

**Example**:
```teach
function drawSmiley() {
    print("  ^   ^  ");
    print("    o    ");
    print("  \\_____/ ");
}

drawSmiley();
```

## Tips for Success

1. **Start small**: If an exercise seems overwhelming, break it into smaller steps
2. **Test frequently**: Run your programs often to catch mistakes early
3. **Read error messages**: Teach provides helpful error messages that tell you what's wrong
4. **Use examples**: Look back at the tutorial examples when you need help
5. **Experiment**: Try changing things to see what happens
6. **Practice regularly**: Programming improves with practice, like any skill

## Getting Help

If you're stuck:
1. Review the tutorial content
2. Look at the example programs
3. Try the code in interactive mode first
4. Check for common mistakes (semicolons, quotes, capitalization)
5. Read any error messages carefully
6. Ask for help from a teacher, friend, or online community

Remember: Making mistakes is part of learning programming. Every programmer has written code with bugs - it's how we learn and improve!