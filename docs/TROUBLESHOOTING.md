# Troubleshooting Guide

This guide helps you resolve common issues with the Teach programming language.

## Installation Issues

### Problem: Installation fails with "permission denied"
**Solution:**
- On macOS/Linux: Run with `sudo` if using manual installation
- On Windows: Run PowerShell as Administrator
- Recommended: Use package managers (Homebrew, Chocolatey) instead

### Problem: Command not found after installation
**Solution:**
1. Restart your terminal/command prompt
2. Check if the installation directory is in your PATH
3. Verify installation with `teach --version`

### Problem: Dependencies not found
**Solution:**
1. Ensure .NET 8.0 or later is installed
2. Run `dotnet --version` to verify
3. Update .NET runtime if needed

## Runtime Issues

### Problem: "Parse error" when running code
**Common causes:**
- Missing semicolons at end of statements
- Unmatched parentheses or braces
- Invalid variable names (must start with letter)

**Solution:**
```teach
// Correct syntax
let x = 5;
if (x > 0) {
    print("positive");
}
```

### Problem: "Variable not found" errors
**Solution:**
- Ensure variables are declared before use
- Check variable scope (declared in same block or parent block)
- Verify correct spelling and case

### Problem: Functions not working
**Common issues:**
- Missing `function` keyword
- Incorrect parameter syntax
- Missing return statement

**Solution:**
```teach
function add(a, b) {
    return a + b;
}
```

## Educational Context Issues

### Problem: Students struggling with syntax
**Solution:**
- Start with simple examples
- Use the interactive REPL for exploration
- Emphasize one concept at a time
- Provide clear error explanations

### Problem: Difficulty understanding error messages
**Solution:**
- Read error messages carefully - they point to specific lines
- Check for common mistakes first (semicolons, parentheses)
- Use the debugger to step through code

## Performance Issues

### Problem: Programs running slowly
**Solution:**
- Avoid infinite loops
- Check for recursive functions without base cases
- Optimize complex calculations

### Problem: Memory usage too high
**Solution:**
- Avoid creating unnecessary variables
- Use functions to organize code
- Consider algorithm efficiency

## Platform-Specific Issues

### Windows
- PowerShell execution policy may block scripts
- Solution: Run `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser`

### macOS
- Gatekeeper may block unsigned binaries
- Solution: Run `sudo spctl --master-disable` temporarily or use Homebrew

### Linux
- Missing dependencies in minimal distributions
- Solution: Install required packages based on your distribution

## Getting Help

### Before reporting a bug:
1. Check this troubleshooting guide
2. Search existing GitHub issues
3. Try the latest version of Teach
4. Create a minimal example that reproduces the issue

### When reporting a bug:
1. Use the bug report template
2. Include your operating system and Teach version
3. Provide the exact error message
4. Include a minimal code sample
5. Describe expected vs actual behavior

### For educators:
- Join the Teach community Discord for real-time help
- Access lesson plans and teaching resources
- Share experiences with other educators
- Report educational-specific issues with classroom context

## Common Error Messages

### "UnexpectedToken"
- **Cause:** Syntax error in your code
- **Solution:** Check for missing semicolons, unmatched brackets, or invalid characters

### "VariableNotFound"
- **Cause:** Using a variable that hasn't been declared
- **Solution:** Declare the variable with `let` before using it

### "FunctionNotFound"
- **Cause:** Calling a function that doesn't exist
- **Solution:** Check function spelling and ensure it's defined before calling

### "TypeError"
- **Cause:** Using wrong data type for an operation
- **Solution:** Verify data types and use appropriate operations

## Performance Optimization

### For Educators:
- Use simple examples in class to avoid performance issues
- Teach students to write efficient code from the start
- Monitor resource usage during classroom activities

### For Students:
- Start with small programs and gradually increase complexity
- Test code frequently to catch issues early
- Ask for help when programs become slow or unresponsive

## Advanced Troubleshooting

### Debug Mode
Enable debug mode for detailed error information:
```bash
teach --debug your_program.teach
```

### Verbose Logging
Get detailed execution information:
```bash
teach --verbose your_program.teach
```

### Check Installation
Verify your installation:
```bash
teach --version
teach --help
```

## Community Resources

- **GitHub Issues:** Report bugs and request features
- **Documentation:** Comprehensive guides and tutorials
- **Community Discord:** Real-time help and discussion
- **Educational Resources:** Lesson plans and teaching materials

## Still Need Help?

If you can't find a solution here:
1. Check the GitHub issues for similar problems
2. Create a new issue with detailed information
3. Join the community Discord for real-time help
4. Contact the maintainers for critical issues

Remember: The Teach community is here to help you succeed in teaching and learning programming!