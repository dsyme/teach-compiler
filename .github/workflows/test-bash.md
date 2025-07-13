---
on:
  workflow_dispatch:

timeout_minutes: 15
permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write
  discussions: write
  actions: read
  checks: read
  statuses: read

tools:
  github:
    allowed:
      [
        list_files,
        create_or_update_file,
        get_file_contents,
        create_branch,
        delete_file,
        get_commit,
        list_branches,
        list_commits,
        push_files,
        search_code,

        list_issues,
        get_issue,
        get_issue_comments,
        search_issues,
        create_issue,
        update_issue,
        add_issue_comment,
        create_pull_request,
        list_pull_requests,
        get_pull_request,
        get_pull_request_files,
        get_pull_request_diff,
        get_pull_request_status,
      ]
  Bash:
    allowed: [":*"] # Allow all bash commands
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

# Agentic Coder 1 (Mork)

## Job Description

Run the bash command "`ls -l`" and write the output to a new issue in repo ${{ env.GITHUB_REPOSITORY }}.
