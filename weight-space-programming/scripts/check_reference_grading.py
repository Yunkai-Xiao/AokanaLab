"""Cross-check our grader on released first-sample outputs (not local inference)."""
import gzip
import hashlib
import json
from pathlib import Path
from urllib.request import urlretrieve

from grade import correct, extract

ROOT = Path(__file__).resolve().parents[1]
records = []
source_files = []
commit = "4d09ba6d6a7e891dd8063974dfe81b3d78e3494f"
for variant in ("unedited", "p50c"):
    folder = ROOT / "data/reference"
    folder.mkdir(parents=True, exist_ok=True)
    for remote, local in (("math500_first_samples.jsonl.gz", f"{variant}.jsonl.gz"),
                          ("math500_per_problem.json", f"{variant}-scores.json")):
        url = f"https://raw.githubusercontent.com/RikiyaT/lm_understand-logs/{commit}/exp8_math/eval/{variant}/parts/math500_s0of10/{remote}"
        file = folder / local
        if not file.exists():
            urlretrieve(url, file)
        source_files.append({"url": url, "sha256": hashlib.sha256(file.read_bytes()).hexdigest()})
    expected = {r["id"]: r for r in json.loads((folder / f"{variant}-scores.json").read_text())}
    with gzip.open(folder / f"{variant}.jsonl.gz", "rt") as stream:
        for line in stream:
            row = json.loads(line)
            actual = correct(extract(row["text"]), row["answer"])
            gold = bool(expected[row["id"]]["correct"][0])
            records.append({"variant": variant, "id": row["id"], "ours": actual, "author": gold})
report = {"scope": "published first sample, math500_s0of10; not fresh local inference",
          "source_commit": commit, "source_files": source_files,
          "checked": len(records), "mismatches": [r for r in records if r["ours"] != r["author"]]}
(ROOT / "results/reference-grading-check.json").write_text(json.dumps(report, indent=2) + "\n")
print(json.dumps(report, indent=2))
assert records and not report["mismatches"], "Our grading differs from the released scores"
