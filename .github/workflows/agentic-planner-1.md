---
on:
  schedule:
    # Every 30 minutes, starting top of the hour
    - cron: "0/30 * * * * disabled"
  workflow_dispatch:

permissions:
  contents: write
  models: read
  issues: write
  pull-requests: write

timeout_minutes: 15
---

# Agentic Planner (Penny)

## Components

@include @lib/output-channels/shared-team-issue.md

## Job Description

@include @lib/sample-jobs/planner.md
