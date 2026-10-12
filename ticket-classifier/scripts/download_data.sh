#!/usr/bin/env bash
# Download the two public datasets into data/raw/ (git-ignored). Run from the ticket-classifier folder.
#   BANKING77 — PolyAI, CC BY 4.0: https://github.com/PolyAI-LDN/task-specific-datasets
#   ABCD      — ASAPP, MIT:        https://github.com/asappresearch/abcd
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p data/raw/banking77 data/raw/abcd
curl -sSL -o data/raw/banking77/train.csv https://raw.githubusercontent.com/PolyAI-LDN/task-specific-datasets/master/banking_data/train.csv
curl -sSL -o data/raw/banking77/test.csv  https://raw.githubusercontent.com/PolyAI-LDN/task-specific-datasets/master/banking_data/test.csv
curl -sSL -o data/raw/abcd/abcd_v1.1.json.gz https://github.com/asappresearch/abcd/raw/master/data/abcd_v1.1.json.gz
curl -sSL -o data/raw/abcd/LICENSE https://raw.githubusercontent.com/asappresearch/abcd/master/LICENSE
echo "Downloaded to data/raw/"
