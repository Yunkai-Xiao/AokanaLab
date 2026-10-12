#!/usr/bin/env bash
# New-issue detection experiment: hold out intents, train students without them, simulate them appearing.
# Run from the ticket-classifier folder with the project venv. GPU for the features step; Bedrock for the LLM steps.
#   bash scripts/run_novelty.sh                 # both datasets, holdout sets 0-2, LLM steps on holdout set 0
#   DATASETS="banking77" HOLDOUTS="0" bash scripts/run_novelty.sh
set -euo pipefail
cd "$(dirname "$0")/.."
PY=${PY:-.venv/Scripts/python}
DATASETS=${DATASETS:-"banking77 abcd"}
HOLDOUTS=${HOLDOUTS:-"0 1 2"}
LLM_MAX_USD=${LLM_MAX_USD:-10}
mkdir -p outputs/logs

for ds in $DATASETS; do
  for h in $HOLDOUTS; do   # one GPU job at a time
    if [ ! -f "outputs/novelty/$ds/bert__holdout$h/features.npz" ]; then
      $PY src/novelty_features.py --dataset "$ds" --backend bert --holdout-seed "$h" 2>&1 | tee "outputs/logs/novelty_${ds}_h$h.log"
    fi
  done
  $PY src/novelty_llm.py label --dataset "$ds" --run bert__holdout0 --max-usd "$LLM_MAX_USD"
  $PY src/novelty_eval.py --dataset "$ds" --backend bert
  $PY src/novelty_llm.py name --dataset "$ds" --run bert__holdout0 --config "${NAME_CONFIG:-msp|gen}"
done
