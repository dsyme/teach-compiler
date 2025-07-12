# Cancel all running workflows
echo "Cancelling all running workflows..."
workflow_runs=$(gh run list -s in_progress --json databaseId -q '.[].databaseId')
for run_id in $workflow_runs; do
  echo "Cancelling workflow run with ID: $run_id"
  gh api -X POST /repos/:owner/:repo/actions/runs/$run_id/cancel
done
