---
on:
  # Trigger when an issue is labelled with "${{ github.workflow }}"
  issues:
    types: [labeled]

if: github.event.label.name == '${{ github.workflow }}'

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
---

# Agentic QA Engineer (for issues)

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

0. If a label "${{ github.workflow }}" doesn't exist in the repository, create it. This will be used to label issues and pull requests that you work on. You can list or search labels using the `gh label list` command.

@include @lib/sample-jobs/qa-engineer.md
