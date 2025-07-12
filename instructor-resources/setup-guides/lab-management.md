# Lab Management Guidelines for Teach Programming Language

This guide provides best practices for managing computer labs and classroom environments when teaching with the Teach programming language.

## Classroom Setup and Organization

### Physical Lab Layout

#### Recommended Seating Arrangements
- **Pairs Programming**: 2 students per computer for collaborative learning
- **Individual Work**: 1 student per computer for assessments
- **Instructor Station**: Central location with projection capabilities
- **Help Desk**: Designated area for technical assistance

#### Screen Positioning
- Monitors should be visible to instructor for easy monitoring
- Avoid placing screens against walls facing away from instructor
- Consider adjustable monitor arms for different student heights

### Software Environment Management

#### User Accounts and Permissions
```
Student Account Setup:
- Limited user privileges (cannot install software)
- Access to Teach programming environment
- Write access to designated project folders
- Read access to shared resources and examples
```

#### File Organization Structure
```
Recommended Directory Structure:
/Students/
  ├── [StudentName]/
  │   ├── Projects/
  │   ├── Homework/
  │   └── Practice/
  ├── Shared/
  │   ├── Examples/
  │   ├── Templates/
  │   └── Resources/
  └── Instructor/
      ├── Solutions/
      ├── Rubrics/
      └── Lesson-Materials/
```

## Session Management

### Class Startup Routine

#### Pre-Class Checklist (5 minutes before class)
1. ✅ All computers powered on and logged in
2. ✅ Teach environment verified (`teach --version`)
3. ✅ Network connectivity confirmed
4. ✅ Projector/screen setup for demonstrations
5. ✅ Today's lesson materials ready

#### Student Login Process
```bash
# Automated startup script for students
echo "Welcome to Programming Class!"
echo "Today's date: $(date)"
teach --version
echo "Ready to code? Type 'teach' to start!"
```

### During Class Management

#### Monitoring Student Progress
- Use classroom management software to view all screens
- Walk around regularly to provide individual help
- Implement "green/red card" system for help requests
- Check in with struggling students frequently

#### Handling Technical Issues
```
Common Issue Response Protocol:
1. Student raises hand/card for help
2. Check if issue is widespread (>3 students)
3. If widespread: Address to whole class
4. If individual: Provide one-on-one assistance
5. Document recurring issues for future prevention
```

## File and Project Management

### Student Work Organization

#### Project Naming Conventions
```
Recommended Format: LastnameFirstname_ProjectName_Date
Examples:
- SmithJohn_HelloWorld_20231201
- JohnsonSarah_Calculator_20231208
- BrownMike_GuessingGame_20231215
```

#### Version Control for Students
```bash
# Simple backup system for students
cp my_project.teach my_project_backup_$(date +%Y%m%d).teach
```

#### Assignment Submission
1. **Shared Network Drive**: Students save to submission folder
2. **Email**: For small programs, email as attachments
3. **USB Collection**: Instructor collects on portable drive
4. **Git** (Advanced classes): Students commit to shared repository

### Backup and Recovery

#### Daily Backup Routine
```bash
# Automated backup script (run after each class)
#!/bin/bash
DATE=$(date +%Y%m%d)
mkdir -p /backups/students/$DATE
cp -r /Students/* /backups/students/$DATE/
echo "Backup completed for $DATE"
```

#### Recovery Procedures
```
File Recovery Process:
1. Check local recycle bin/trash
2. Restore from daily backup
3. Check auto-save files (if available)
4. Recreate from last known working version
```

## Troubleshooting Common Lab Issues

### Software Issues

#### Teach Not Starting
```
Diagnostic Steps:
1. Check PATH environment variable
2. Verify installation integrity: teach --version
3. Check file permissions
4. Restart application/computer if necessary
```

#### Performance Problems
```
Performance Optimization:
1. Close unnecessary applications
2. Clear temporary files: temp, cache directories
3. Restart computers if sluggish
4. Check available disk space (minimum 1GB free)
```

### Hardware Issues

#### Keyboard/Mouse Problems
- Keep spare USB keyboards and mice available
- Test input devices before class
- Have cleaning supplies for sticky keys

#### Display Issues
- Verify cable connections
- Check display resolution settings
- Keep spare VGA/HDMI cables

#### Network Connectivity
```bash
# Quick network test
ping google.com
# Teach-specific connectivity (if needed)
teach --check-updates
```

## Student Behavior Management

### Digital Citizenship

#### Acceptable Use Guidelines
1. **Focus**: Use computers only for programming activities during class
2. **Respect**: No accessing other students' files without permission
3. **Integrity**: Complete your own work (except during pair programming)
4. **Safety**: Report any technical issues immediately

#### Monitoring Strategies
- Use classroom management software for screen monitoring
- Implement periodic "screen freeze" for demonstrations
- Random walk-throughs to check student work
- Peer accountability partnerships

### Collaboration Management

#### Pair Programming Rules
```
Pair Programming Etiquette:
1. Switch "driver" every 10-15 minutes
2. "Navigator" provides suggestions, not commands
3. Both partners must understand all code written
4. Ask instructor for help if pair cannot agree
```

#### Group Work Guidelines
- Assign specific roles (coder, tester, documentarian)
- Rotate roles regularly
- Ensure all members contribute equally
- Individual accountability within group projects

## Assessment and Grading

### Live Coding Assessments

#### Setup for Programming Tests
1. Clear all personal files from desktop
2. Provide clean Teach environment
3. Display timer for timed assessments
4. Disable internet if necessary for academic integrity

#### Monitoring During Tests
- Increase frequency of walk-throughs
- Watch for collaboration during individual assessments
- Note students who finish early for additional challenges

### Portfolio Management

#### Digital Portfolio Structure
```
Student Portfolio Organization:
├── Unit1_Basics/
│   ├── HelloWorld.teach
│   ├── Variables.teach
│   └── Reflection.md
├── Unit2_Functions/
│   ├── Calculator.teach
│   ├── GameFunctions.teach
│   └── Reflection.md
└── FinalProject/
    ├── ProjectPlan.md
    ├── FinalCode.teach
    └── Presentation.pdf
```

## Emergency Procedures

### Technology Failures

#### Complete Lab Failure
1. Switch to unplugged activity (algorithm design on paper)
2. Use instructor computer with projector for guided practice
3. Reschedule lab work if necessary
4. Have backup lesson plans ready

#### Individual Computer Failures
1. Move student to working computer
2. Implement temporary pair programming
3. Use instructor/spare computer if available
4. Provide alternative assignment if necessary

### Data Loss Prevention
```
Prevention Strategies:
1. Implement automatic save reminders
2. Teach students manual backup habits
3. Use version control for longer projects
4. Maintain recent backup copies
```

## End-of-Class Procedures

### Student Shutdown Routine
1. Save all work to appropriate folders
2. Organize files with proper naming conventions
3. Log out of computers properly
4. Return any borrowed materials
5. Clean workspace

### Instructor Cleanup Checklist
1. ✅ Collect any physical materials
2. ✅ Check for forgotten USB drives
3. ✅ Verify all computers are properly shut down
4. ✅ Run backup procedures if needed
5. ✅ Document any issues for next class
6. ✅ Prepare materials for next session

---

**Best Practices Summary**:
- Establish clear routines and expectations
- Prepare for common technical issues
- Maintain organized file systems
- Foster collaborative but accountable learning
- Always have backup plans ready

**Resource Links**:
- [Classroom Installation Guide](classroom-installation.md)
- [Network Setup Instructions](network-setup.md)
- [Assessment Rubrics](../assessment/rubrics/)
- [Technical Troubleshooting](../solutions/common-errors.md)