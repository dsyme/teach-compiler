#!/bin/bash

# Ensure you're authenticated with gh and in the correct repo directory
# Requires: gh CLI v2.0+ with the api extension enabled

echo "Fetching all issue numbers..."
issue_numbers=$(gh issue list --limit 1000 --json number -q '.[].number')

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
echo "Cleaning repository..."

# Use find to list all top-level items except the ones we want to keep
find . -mindepth 1 -maxdepth 1 ! -name '.github' ! -name '.git' ! -name '.gitignore' !-name '.vscode' ! -name 'README.md' ! -name '.' ! -name '..' | while read item; do
  echo "Deleting: $item"
  rm -rf "$item"
done

echo "Cleanup complete. Only .github/, .vscode/, and README.md remain."
