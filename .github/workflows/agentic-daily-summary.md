---
on:
  schedule:
    - cron: "* 9 * * 1" # Every day at 9 AM UTC  
  workflow_dispatch:

permissions:
  contents: read
  models: read
  issues: write

timeout_minutes: 10

tools:
  github:
    allowed: [list_files,get_file_contents,search_code,list_issues,get_issue,get_issue_comments,search_issues,create_issue]

---

# Agentic Daily Summary

## Job Description

Each day, at 9AM UK time, write an upbeat, friendly, motiviating, emjoi-filled summary of recent activity in the repo.

Include some or all of the following:
* Recent issues activity
* Recent pull requests
* Recent discussions
* Recent releases
* Recent comments
* Recent code reviews
* Recent code changes
* Recent failed CI runs

Give some depth thought into ways the team can improve their productivity, and suggest some ways to do that.

Write a summary of current team structure as inferred from recent activity. Include a description of open source community engagement, if any.

Highlight suggestions for possible investment, ideas for features and project plan, ways to improve community engagement, and so on.

Be helpful, thoughtful, respectful, positive, kind, and encouraging.

Create a new GitHub issue containing a markdown report with your findings. Use links where appropriate.

Include a short haiku at the end of the report to help orient the team to the season of their work.

In a note at the end of the report, include a log of
* all search queries (web, issues, pulls, content) you used to generate the data for the report
* all commands you used to generate the data for the report
* all files you read to generate the data for the report
* places you didn't have time to read or search, but would have liked to

Include a link like this at the end of the report:

```
> AI-generated content by [${{ github.workflow }}](https://github.com/${{ github.repository }}/actions/runs/${{ github.run_id }}) may contain mistakes.
```

NOTE: there are other implementations of daily summary reports in this repo. Ignore those and just wrote your own summary as instructed.