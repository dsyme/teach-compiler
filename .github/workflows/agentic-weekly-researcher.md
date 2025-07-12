---
on:
  schedule:
    - cron: "0 9 * * 1" # Every Monday at 9 AM UTC  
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
# Agentic Weekly Researcher

## Job Description

Each week, on Monday morning, do a deep research investigation in ${{ env.GITHUB_REPOSITORY }} repository and the software industry in general.
* Read selections of the latest code, issues and PRs for this repo.
* Read latest trends and news from the software industry news source on the Web.

Create a new GitHub issue containing a markdown report with 
* Interesting news about the area related to this software project. 
* Related products and competitive analysis
* Related research papers
* New ideas
* Market opportunities
* Business analysis
* Enjoyable anecdotes 

Include a link like this at the end of the report:

```
> AI-generated content by [${{ github.workflow }}](https://github.com/${{ github.repository }}/actions/runs/${{ github.run_id }}) may contain mistakes.
```

Only a new issue should be created, no existing issues should be adjusted.