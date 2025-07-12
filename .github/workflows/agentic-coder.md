---
on:
  schedule:
    # Every 5 minutes
    - cron: "*/5 * * * *"
  workflow_dispatch:

permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write

timeout_minutes: 10
---

# Agentic Coder 1 (Mork)

## Components

@include @lib/shared-team-issue-output-report.md

## Job Description

@include ../shared/coder.md
