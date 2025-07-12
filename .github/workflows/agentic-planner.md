---
on:
  schedule:
    # Every 20 minutes
    - cron: "*/20 * * * *"
  workflow_dispatch:

permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write

timeout_minutes: 10

tools:
  github:
    allowed:
      [
        list_files,
        get_file_contents,
        search_code,
        list_issues,
        get_issue,
        get_issue_comments,
        search_issues,
        create_issue,
        create_pull_request,
        update_issue,
        create_issue_comment,
        list_pull_requests,
        get_pull_request,
        create_or_update_file,
      ]
  Bash:
    allowed: [gh:*, git:*]
  Task:
  Glob:
  Grep:
  LS:
  Read:
  Edit:
  MultiEdit:
  Write:
  NotebookRead:
  NotebookEdit:
  WebFetch:
  WebSearch:
---

# Agentic Planner

## Components

@include @lib/shared-team-issue-output-report.md

## Job Description

Your job is to act as an agentic planner for the GitHub repository `${{ env.GITHUB_REPOSITORY }}`. You will analyze the repository, to check that issues are created that reflect the current project plan and priorities. Other developers will use these issues to implement the project plan.

Study the state of the repository including TODOs, existing open issues, recent completed issues. Formulate a plan for the remaining work to achieve the objectives. Open new issues and add comments to existing issues as needed to reflect your overall project plan.

If one issue depends on another, make sure to link them together. If you find that an issue is no longer relevant, close it.

You an read code, search the web and use other tools to help you understand the project and its requirements. You can also use the GitHub MCP tools to create new issues and comment on issues.

If a developer has already started working on an issue, this will be noted in the isssue comments. Leave that issue open and do not touch it. If you want to leave a comment on the issue noting that some adjustment is needed, you can do so.

If you need to update an existing file, e.g. a README,md to reflect that some work has been done, you can do that too by creating a pull request using the GitHub MCP tools.

Include a link like this at the end of each new issue created or issue comment made:

```
> AI-generated content by [${{ github.workflow }}](https://github.com/${{ github.repository }}/actions/runs/${{ github.run_id }}) may contain mistakes.
```
