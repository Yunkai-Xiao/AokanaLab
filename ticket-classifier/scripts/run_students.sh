#!/usr/bin/env bash
# Train ModernBERT students one after another (never two at once: they would share the 12 GB GPU and stall).
# Each argument is "dataset labels train_split [agree_with]"; every config runs for each seed in $SEEDS.
# Usage: SEEDS="42 43 44" bash scripts/run_students.sh "banking77 human train" "abcd opus-v2-medium train_full sonnet-v2-medium"
set -u
cd "$(dirname "$0")/.."
PY=.venv/Scripts/python.exe
SEEDS=${SEEDS:-"42 43 44"}
CONFIGS=("$@")
for seed in $SEEDS; do
  for cfg in "${CONFIGS[@]}"; do
    read -r ds labels split agree <<< "$cfg"
    agree=${agree:-}
    extra=()
    tag="${ds}_${labels}_${split}"
    if [ -n "$agree" ]; then extra=(--agree-with "$agree"); tag="${tag}_agree-${agree}"; fi
    log="outputs/logs/${tag}_seed${seed}.txt"
    mkdir -p outputs/logs
    $PY src/train_bert.py --dataset "$ds" --labels "$labels" --train-split "$split" --seed "$seed" "${extra[@]}" > "$log" 2>&1
    echo "$(date +%H:%M) $tag seed$seed: $(tr '\r' '\n' < "$log" | grep -E 'acc=|Error' | tail -1)"
  done
done
