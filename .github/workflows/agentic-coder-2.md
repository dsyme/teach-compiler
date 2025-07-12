---
on:
  schedule:
    # Every 10 minutes
    - cron: "*/10 * * * *"
  workflow_dispatch:

timeout_minutes: 10

permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write
---

# Agentic Coder 2 (Mindy)

## Components

@include @lib/shared-team-issue-output-report.md

## Job Description

@include ../shared/coder.md
