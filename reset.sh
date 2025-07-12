#!/bin/bash

echo "⚠️ This will reset everything in this repo."
read -p "Are you sure you want to continue? (y/N): " confirm
if [[ "$confirm" != "y" && "$confirm" != "Y" ]]; then
  echo "Aborted."
  exit 1
fi


# Cancel all running workflows
echo "Cancelling all running workflows..."
workflow_runs=$(gh run list -s in_progress --json databaseId -q '.[].databaseId')
for run_id in $workflow_runs; do
  echo "Cancelling workflow run with ID: $run_id"
  gh api -X POST /repos/:owner/:repo/actions/runs/$run_id/cancel
done



echo "Fetching all open issue numbers..."
issue_numbers=$(gh issue list --state open --limit 1000 --json number -q '.[].number')

for issue in $issue_numbers; do
  echo "Processing issue #$issue..."
  
  # Get all comment IDs for the issue
  comment_ids=$(gh api repos/:owner/:repo/issues/$issue/comments --paginate -q '.[].id')

  for comment_id in $comment_ids; do
    echo "Deleting comment $comment_id from issue #$issue"
    gh api repos/:owner/:repo/issues/comments/$comment_id -X DELETE
  done
done

echo "All issue comments deleted."


echo "Closing all open issues..."

for issue in $issue_numbers; do
  echo "Closing issue #$issue..."
  gh issue close "$issue"
done

echo "✅ All open issues have been closed."

echo "Cleaning repository..."

# Use find to list all top-level items except the ones we want to keep
find . -mindepth 1 -maxdepth 1 ! -name '.github' ! -name '.git' ! -name '.gitignore' ! -name '.vscode' ! -name 'README.md' ! -name 'reset.sh' ! -name 'stop.sh' ! -name '.' ! -name '..' | while read item; do
  echo "Deleting: $item"
  rm -rf "$item"
done

# Remove all .github/workflows/*.lock.yml

find .github/workflows -type f -name '*.lock.yml' -exec rm -f {} \;
old_branch=$(git symbolic-ref --short HEAD)

# Create a new orphan branch, delete it if it already exists
if git show-ref --verify --quiet refs/heads/temp-reset-branch; then
  echo "Deleting existing temp-reset-branch..."
  git branch -D temp-reset-branch
fi
git checkout --orphan temp-reset-branch

# Add all files and commit
git add -A
git commit -m "Initial commit (history reset)"

# Delete the old branch (usually 'main' or 'master')
git branch -D "$old_branch"

# Rename the new branch to the old branch name
git branch -m "$old_branch"

# Force push to overwrite remote history (optional)
git push -f origin "$old_branch"

git checkout "$old_branch"
git reset --hard origin/"$old_branch"

echo "✅ Git history has been reset using an orphan branch. Current state is preserved."

echo "Cleanup complete."
