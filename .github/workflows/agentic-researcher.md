---
on:
  schedule:
    # Every week, 9AM UTC, Monday
    - cron: "0 9 * * 1"
  workflow_dispatch:

timeout_minutes: 15
permissions:
  contents: read
  models: read
  issues: write
  pull-requests: read
  discussions: read
  actions: read
  checks: read
  statuses: read
---

# Agentic Weekly Researcher

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

@include @lib/sample-jobs/researcher.md
