---
on:
  schedule:
    # Every 10 minutes, starting 6 minutes past the hour
    - cron: "6/10 * * * *"
  workflow_dispatch:
  # Also trigger when an issue is labelled with "${{ github.workflow }}"
  # Write the GitHub Actions trigger below
  issues:
    types: [labeled]

if: github.event.issue.labels.*.name == '${{ github.workflow }}'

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

# Agentic Coder 3 (Zeke)

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

@include @lib/sample-jobs/coder.md
