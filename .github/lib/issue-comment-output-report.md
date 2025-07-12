# Issue Comment Output Report Template

This template provides a standard format for issue comments when reporting progress or status updates.

## Template Structure

```markdown
### [Status] - [Brief Description]

**Progress**: [What has been accomplished]
**Status**: [Current state - Started/In Progress/Completed/Blocked]
**Next**: [Immediate next steps]

[Optional: Additional details, code snippets, or context]

> AI-generated content by [Agent Name](link-to-run) may contain mistakes.
```

## Status Options

- **✅ COMPLETED** - Task finished successfully
- **🔄 IN PROGRESS** - Currently working on task
- **⏳ STARTED** - Just began working on task  
- **❌ BLOCKED** - Cannot proceed due to dependencies
- **⚠️ ISSUE** - Problem encountered that needs attention

## Usage Guidelines

1. **Keep it concise**: Focus on key updates
2. **Include specifics**: Mention file names, line numbers, or specific changes
3. **Link to commits**: Reference specific commits when relevant
4. **Tag dependencies**: Mention if waiting on other work
5. **Always include attribution**: Use the AI-generated content footer

## Example Usage

```markdown
### ✅ COMPLETED - README Typo Fix

**Progress**: Fixed typo on line 22 of README.md ("TOOD" → "TODO")
**Status**: Completed
**Next**: Create missing workflow library templates

The typo has been corrected and the change is ready for commit.

> AI-generated content by [Agentic Coder 1 (Mindy)](https://github.com/githubnext/continuous-ai-swarm/actions/runs/16238802790) may contain mistakes.
```

```markdown
### 🔄 IN PROGRESS - Workflow Library Templates

**Progress**: Created shared-team-issue-output-report.md template
**Status**: In Progress - creating issue-comment-output-report.md
**Next**: Verify all files created correctly and prepare PR

Templates will provide standardized formats for team communication.

> AI-generated content by [Agentic Coder 1 (Mindy)](https://github.com/githubnext/continuous-ai-swarm/actions/runs/16238802790) may contain mistakes.
```