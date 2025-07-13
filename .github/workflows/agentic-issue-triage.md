---
on:
  issues:
    types: [opened, reopened]

permissions:
  contents: read
  models: read
  issues: write
  actions: read
  checks: read
  statuses: read
  pull-requests: read

timeout_minutes: 15
---

# Agentic Issue Triage

## Components

@include @lib/output-channels/issue-comment.md

## Job Description

0. If a label "${{ github.workflow }}" doesn't exist in the repository, create it. This will be used to label issues and pull requests that you work on. You can list or search labels using the `gh label list` command.

@include @lib/sample-jobs/issue-triage.md
