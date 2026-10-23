#!/usr/bin/env bash
# Score every eval split with each named run's best adapter, one GPU job at a time.
# Usage (WSL, venv active, from the project folder): bash scripts/eval_runs.sh q2b_full
set -u
mkdir -p outputs/v2/logs
for run in "$@"; do
  python src/eval_lora.py --name "$run" > "outputs/v2/logs/eval_$run.log" 2>&1
  echo "== $run"
  grep -E "n=|Error|Traceback" "outputs/v2/logs/eval_$run.log"
done
