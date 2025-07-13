---
on:
  # Trigger when an issue is labelled with "${{ github.workflow }}"
  issues:
    types: [labeled]

if: github.event.label.name == '${{ github.workflow }}'

permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write

timeout_minutes: 15
---

# Agentic Planner (for issues)

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

0. If a label "${{ github.workflow }}" doesn't exist in the repository, create it. This will be used to label issues and pull requests that you work on. You can list or search labels using the `gh label list` command.

@include @lib/sample-jobs/planner.md
