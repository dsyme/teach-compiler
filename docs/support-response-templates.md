# Support Response Templates

## Installation Issues

### Windows Installation Template
```markdown
Hi @{username},

Thank you for reporting this installation issue. Let's get Teach up and running on your Windows system.

**First, let's check the basics:**
1. Are you running Windows 10 or later?
2. Do you have .NET 8.0 or later installed? You can check by running `dotnet --version` in Command Prompt.
3. Are you running the installation script as an administrator?

**If you're still having issues, please try these steps:**

1. **Install .NET 8.0 if needed:**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose "Run apps - Runtime" for your system

2. **Run installation with elevated permissions:**
   ```cmd
   # Right-click Command Prompt and select "Run as administrator"
   # Navigate to the installation directory
   # Run the installation script
   ```

3. **Check antivirus settings:**
   - Temporarily disable real-time protection
   - Add the installation directory to exclusions
   - Re-run the installation

**If you're still experiencing issues, please provide:**
- The exact error message you're seeing
- Your Windows version
- Output of `dotnet --version`
- Any antivirus software you're using

We'll get this resolved quickly. Installation issues are high priority for us!

Best regards,
The Teach Support Team
```

### macOS Installation Template
```markdown
Hi @{username},

Thanks for trying Teach on macOS! Let's resolve this installation issue.

**First, let's verify your system:**
1. Are you running macOS 11 (Big Sur) or later?
2. Do you have .NET 8.0 installed? Check with `dotnet --version`
3. Are you running the installation script with appropriate permissions?

**Common macOS installation steps:**

1. **Install .NET 8.0:**
   ```bash
   # Using Homebrew (recommended)
   brew install dotnet@8
   
   # Or download from Microsoft
   # https://dotnet.microsoft.com/download/dotnet/8.0
   ```

2. **Handle Gatekeeper security:**
   ```bash
   # If blocked by Gatekeeper, run:
   sudo spctl --master-disable
   # Or right-click the installer and select "Open"
   ```

3. **Set correct permissions:**
   ```bash
   chmod +x install.sh
   ./install.sh
   ```

**If you're still having trouble, please share:**
- Your macOS version
- The exact error message
- Output of `dotnet --version`
- Whether you're using Homebrew or manual installation

We'll get this sorted out for you promptly!

Best regards,
The Teach Support Team
```

### Linux Installation Template
```markdown
Hi @{username},

Thanks for installing Teach on Linux! Let's resolve this installation issue.

**First, let's check your system:**
1. Which Linux distribution are you using?
2. Do you have .NET 8.0 runtime installed?
3. Are you installing system-wide or for your user?

**Common Linux installation steps:**

1. **Install .NET 8.0 runtime:**
   ```bash
   # Ubuntu/Debian
   sudo apt update
   sudo apt install dotnet-runtime-8.0
   
   # CentOS/RHEL/Fedora
   sudo yum install dotnet-runtime-8.0
   # or
   sudo dnf install dotnet-runtime-8.0
   
   # Arch Linux
   sudo pacman -S dotnet-runtime-8.0
   ```

2. **Run installation:**
   ```bash
   # For system-wide installation
   sudo ./install.sh
   
   # For user installation
   ./install.sh --user
   ```

3. **Update PATH if needed:**
   ```bash
   # Add to ~/.bashrc or ~/.zshrc
   export PATH="$PATH:/usr/local/bin"
   ```

**Please provide if still having issues:**
- Your Linux distribution and version
- Output of `dotnet --version`
- The exact error message
- Whether you want system-wide or user installation

We'll get this working for you!

Best regards,
The Teach Support Team
```

## Runtime Error Responses

### Parse Error Template
```markdown
Hi @{username},

Thanks for reporting this parse error. These are usually quick to fix once we identify the issue.

**Common parse errors and solutions:**

1. **Missing semicolons:**
   ```teach
   // Wrong
   print("Hello")
   
   // Correct
   print("Hello");
   ```

2. **Mismatched quotes:**
   ```teach
   // Wrong
   print("Hello');
   
   // Correct
   print("Hello");
   ```

3. **Mismatched braces:**
   ```teach
   // Wrong
   function test() {
       print("Hello");
   // Missing closing brace
   
   // Correct
   function test() {
       print("Hello");
   }
   ```

**To help debug your specific issue:**
1. Please share the exact error message
2. Include the code that's causing the error
3. Let us know which line the error occurs on

**Quick debugging tips:**
- Check that every `{` has a matching `}`
- Verify all strings have matching quotes
- Ensure statements end with semicolons
- Count parentheses in function calls

We'll help you get this resolved quickly!

Best regards,
The Teach Support Team
```

### Runtime Error Template
```markdown
Hi @{username},

Thanks for reporting this runtime error. Let's get your code running smoothly.

**Common runtime errors and solutions:**

1. **Variable not defined:**
   ```teach
   // Wrong - using before declaring
   print(x);
   let x = 5;
   
   // Correct - declare first
   let x = 5;
   print(x);
   ```

2. **Type mismatch:**
   ```teach
   // Wrong - mixing string and number
   let age = 25;
   print("I am " + age + " years old");
   
   // Correct - convert number to string
   let age = 25;
   print("I am " + toString(age) + " years old");
   ```

3. **Function call error:**
   ```teach
   // Wrong - missing parentheses
   function greet() {
       print("Hello");
   }
   greet;
   
   // Correct - add parentheses
   function greet() {
       print("Hello");
   }
   greet();
   ```

**To help debug your specific error:**
1. Please share the exact error message
2. Include your complete code
3. Let us know what you expected to happen

**Quick debugging steps:**
- Check variable declarations come before use
- Verify all function calls have parentheses
- Ensure data types match for operations
- Use `toString()` when mixing numbers and strings

We'll help you resolve this quickly!

Best regards,
The Teach Support Team
```

## Educational Support Responses

### Teacher Support Template
```markdown
Hi @{username},

Thank you for reaching out about using Teach in your classroom. We're excited to support your teaching!

**For your specific educational context:**
- **Grade Level**: {grade_level}
- **Programming Experience**: {experience_level}
- **Class Size**: {class_size}
- **Timeline**: {timeline}

**Recommended resources for your situation:**

1. **Getting Started:**
   - [Quick Start Guide](getting-started.md)
   - [Installation Guide](installation.md)
   - [Instructor Resources](../instructor-resources/)

2. **Curriculum Integration:**
   - [Lesson Plans](../instructor-resources/lesson-plans/)
   - [Assessment Rubrics](../instructor-resources/assessment/)
   - [Standards Alignment](../instructor-resources/curriculum-integration/)

3. **Classroom Management:**
   - [Setup Guide](../instructor-resources/setup-guides/)
   - [Common Errors Guide](../instructor-resources/solutions/common-errors.md)
   - [Troubleshooting](troubleshooting.md)

**Next steps:**
1. Try the [first lesson plan](../instructor-resources/lesson-plans/lesson-01-introduction.md)
2. Set up Teach in your classroom using our [setup guide](../instructor-resources/setup-guides/classroom-installation.md)
3. Join our [educator community discussions](https://github.com/githubnext/dsyme-swarm2/discussions)

**We're here to support you:**
- Response time for educational questions: 1-3 days
- Priority support for classroom-blocking issues
- Follow-up available throughout your teaching experience

Please don't hesitate to reach out with specific questions or if you need any clarification on the resources!

Best regards,
The Teach Educational Support Team
```

### Student Support Template
```markdown
Hi @{username},

Thanks for reaching out! We're here to help you learn programming with Teach.

**For your learning situation:**
- **Programming Experience**: {experience_level}
- **Current Topic**: {current_topic}
- **Assignment/Project**: {assignment_info}
- **Deadline**: {deadline}

**Recommended learning path:**

1. **Start with basics:**
   - [Getting Started Tutorial](../tutorials/01-getting-started/)
   - [Variables and Data](../tutorials/02-variables-and-data/)
   - [Making Decisions](../tutorials/04-making-decisions/)

2. **Practice with examples:**
   - [Basic Examples](../examples/1-basics/)
   - [Interactive Examples](../docs/interactive-examples.md)
   - [Tutorial Exercises](../tutorials/)

3. **When you get stuck:**
   - [Common Errors Guide](../instructor-resources/solutions/common-errors.md)
   - [Troubleshooting Guide](troubleshooting.md)
   - [Community Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)

**Specific help for your question:**
{specific_guidance}

**Learning tips:**
- Start with simple examples and build up complexity
- Run code frequently to catch errors early
- Use print statements to debug your thinking
- Don't be afraid to experiment!

**Getting more help:**
- Ask specific questions in [GitHub Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)
- Share your code when asking for help
- Let us know what you've tried already

Keep at it - programming takes practice, but you've got this!

Best regards,
The Teach Learning Support Team
```

## Performance Issue Responses

### Performance Issue Template
```markdown
Hi @{username},

Thank you for reporting this performance issue. Let's optimize your code for better execution.

**Based on your report:**
- **Execution Time**: {execution_time}
- **Expected Time**: {expected_time}
- **System**: {system_info}
- **Code Size**: {code_size}

**Common performance optimizations:**

1. **Loop optimization:**
   ```teach
   // Inefficient - continues even after finding result
   function slowSearch(target) {
       let found = false;
       let i = 0;
       while (i < 1000000) {
           if (i == target) {
               found = true;
           }
           i = i + 1;
       }
       return found;
   }
   
   // Efficient - stops when result found
   function fastSearch(target) {
       let found = false;
       let i = 0;
       while (i < 1000000 && !found) {
           if (i == target) {
               found = true;
           }
           i = i + 1;
       }
       return found;
   }
   ```

2. **Avoid unnecessary operations:**
   ```teach
   // Inefficient - recalculates every time
   function inefficient() {
       let i = 0;
       while (i < 1000) {
           print("Value: " + toString(i * 2 + 1));
           i = i + 1;
       }
   }
   
   // Efficient - calculate once
   function efficient() {
       let i = 0;
       while (i < 1000) {
           let value = i * 2 + 1;
           print("Value: " + toString(value));
           i = i + 1;
       }
   }
   ```

**Specific suggestions for your code:**
{specific_optimizations}

**Next steps:**
1. Try the suggested optimizations
2. Test with smaller inputs first
3. Monitor execution time improvements
4. Let us know if performance is still an issue

**If you need further assistance:**
- Share the optimized code if still slow
- Provide timing measurements
- Let us know your performance requirements

We'll help you get the best performance possible!

Best regards,
The Teach Performance Team
```

## Feature Request Responses

### Feature Request Acknowledgment Template
```markdown
Hi @{username},

Thank you for this feature request! We appreciate you taking the time to suggest improvements to Teach.

**Your request:** {feature_summary}

**Our initial assessment:**
- **Educational Value**: {educational_value}
- **Implementation Complexity**: {complexity}
- **Timeline**: {estimated_timeline}
- **Priority**: {priority_level}

**Next steps:**
1. We'll discuss this request with the development team
2. We'll evaluate it against our roadmap priorities
3. We'll consider the educational impact for learners
4. We'll provide updates on implementation timeline

**How you can help:**
- Provide additional use cases or examples
- Share feedback from other educators/students
- Participate in design discussions when available
- Test beta features when they become available

**Related resources:**
- [Feature Roadmap](../POST_V1_FEATURE_ROADMAP.md)
- [Contributing Guidelines](../CONTRIBUTING.md)
- [Development Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)

**Expected timeline for updates:**
- Initial team review: 1-2 weeks
- Roadmap inclusion decision: 2-4 weeks
- Implementation updates: Based on priority

We value your input in making Teach better for everyone!

Best regards,
The Teach Development Team
```

### Feature Request Declined Template
```markdown
Hi @{username},

Thank you for your feature request about {feature_summary}.

After careful consideration by our team, we've decided not to implement this feature at this time.

**Reason for declining:**
{decline_reason}

**Alternative suggestions:**
{alternatives}

**This decision is not final:**
- You can resubmit with additional use cases
- Community support might change our prioritization
- Future versions might reconsider this feature
- You're welcome to contribute an implementation

**Ways to achieve similar results:**
{workarounds}

**Thank you for your contribution:**
- Your feedback helps us understand user needs
- Please continue suggesting improvements
- We appreciate your engagement with the project

If you have questions about this decision or want to discuss alternatives, please feel free to continue the conversation.

Best regards,
The Teach Development Team
```

## Community Response Templates

### Welcome New Contributor Template
```markdown
Hi @{username},

Welcome to the Teach community! 🎉

We're excited to have you contributing to the project. Here's how to get started:

**Getting oriented:**
- Review our [Contributing Guidelines](../CONTRIBUTING.md)
- Check out our [Code of Conduct](../CODE_OF_CONDUCT.md)
- Look at [good first issues](https://github.com/githubnext/dsyme-swarm2/issues?q=is%3Aissue+is%3Aopen+label%3A%22good+first+issue%22)

**Development setup:**
- Follow the [Build Instructions](../BUILD.md)
- Set up your development environment
- Run the test suite to ensure everything works

**Ways to contribute:**
- Fix bugs or implement features
- Improve documentation
- Add examples or tutorials
- Help with educational content
- Answer questions in discussions

**Getting help:**
- Ask questions in [Discussions](https://github.com/githubnext/dsyme-swarm2/discussions)
- Join our development conversations
- Reach out to maintainers if you get stuck

**Community guidelines:**
- Be respectful and inclusive
- Help others learn and grow
- Focus on educational impact
- Follow our coding standards

Looking forward to your contributions!

Best regards,
The Teach Community Team
```

### Thank You Template
```markdown
Hi @{username},

Thank you for {contribution_type}! 

**Your contribution:**
{contribution_summary}

**Impact:**
{impact_description}

**What happens next:**
{next_steps}

**Recognition:**
- Your contribution will be acknowledged in our release notes
- You'll be added to our contributors list
- We'll mention your work in community updates

**Keep contributing:**
- Check out other [open issues](https://github.com/githubnext/dsyme-swarm2/issues)
- Help others in [discussions](https://github.com/githubnext/dsyme-swarm2/discussions)
- Share your experience with Teach

We truly appreciate your time and effort in making Teach better for everyone!

Best regards,
The Teach Community Team
```

## Escalation Response Templates

### Escalation to Maintainer Template
```markdown
Hi @{username},

Your issue has been escalated to the maintainer team due to its {priority_level} priority.

**Issue summary:** {issue_summary}
**Escalation reason:** {escalation_reason}
**Current status:** {current_status}

**Maintainer actions:**
- {action_1}
- {action_2}
- {action_3}

**Expected resolution timeline:** {timeline}

**You can expect:**
- Regular updates on progress
- Direct communication from maintainers
- Priority handling of your issue

**How to reach us:**
- Continue using this GitHub issue for updates
- Emergency contact: {emergency_contact}
- Community discussions: {discussions_link}

We're committed to resolving this issue quickly and effectively.

Best regards,
The Teach Maintainer Team
```

### Critical Issue Response Template
```markdown
🚨 **CRITICAL ISSUE ACKNOWLEDGED** 🚨

Hi @{username},

We've identified this as a critical issue affecting {affected_users}.

**Immediate actions taken:**
- ✅ Issue escalated to core team
- ✅ Investigation started
- ✅ Temporary workaround: {workaround}

**Timeline:**
- **Investigation**: In progress
- **Fix development**: {fix_timeline}
- **Testing**: {testing_timeline}
- **Release**: {release_timeline}

**Communication plan:**
- Updates every {update_frequency}
- Status page: {status_page}
- Community notification: {notification_plan}

**Temporary mitigation:**
{mitigation_steps}

**How you can help:**
- Provide additional details if available
- Test workarounds and provide feedback
- Monitor for updates in this issue

We're treating this with the highest priority and will provide regular updates.

Best regards,
The Teach Core Team
```

---

*These templates should be customized for each specific situation while maintaining a helpful, professional, and educational tone. Always personalize responses and provide specific, actionable guidance.*