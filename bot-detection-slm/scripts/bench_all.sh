#!/usr/bin/env bash
# Throughput / memory sweep for the LoRA scorer. Run in WSL with the venv active, from the project folder.
set -u
for cfg in "Qwen/Qwen3.5-0.8B 8" "Qwen/Qwen3.5-0.8B 16" "Qwen/Qwen3.5-2B 4" "Qwen/Qwen3.5-2B 8"; do
  set -- $cfg
  python scripts/bench_lora.py --model "$1" --batch "$2" --seq 256 2>&1 | grep -E "ms/step|Error" | tail -2
done
