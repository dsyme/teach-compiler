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

@include @lib/sample-jobs/planner.md
