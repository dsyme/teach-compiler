---
on:
  schedule:
    # Every 10 minutes, starting top of the hour
    - cron: "0/10 * * * * disabled"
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
---

# Agentic QA Engineer (Freddy)

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

@include @lib/sample-jobs/qa-engineer.md
