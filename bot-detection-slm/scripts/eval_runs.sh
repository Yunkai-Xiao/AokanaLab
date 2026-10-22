#!/usr/bin/env bash
# Score every eval split with each named run's best adapter, one GPU job at a time.
# Usage (WSL, venv active, from the project folder): bash scripts/eval_runs.sh q08b_full q08b_60k
set -u
mkdir -p outputs/logs
for run in "$@"; do
  python src/eval_lora.py --name "$run" > "outputs/logs/eval_$run.log" 2>&1
  echo "== $run"
  grep -E "n=|Error|Traceback" "outputs/logs/eval_$run.log"
done
