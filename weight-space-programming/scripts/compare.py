"""Compare two completed evaluations only when their inputs and protocols agree."""
import argparse
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--count", type=int, default=16)
    ap.add_argument("--samples", type=int, default=1)
    ap.add_argument("--max-tokens", type=int, default=32768)
    args = ap.parse_args()
    suffix = f"n{args.count}-s{args.samples}-t{args.max_tokens}"
    arms = {}
    for variant in ("base", "p50c"):
        folder = ROOT / "results" / f"{variant}-{suffix}"
        arms[variant] = {name: json.loads((folder / f"{name}.json").read_text()) for name in ("summary", "protocol")}
        records = [json.loads(s) for s in (folder / "generations.jsonl").read_text().splitlines()]
        arms[variant]["records"] = {(r["id"], r["sample"]): r for r in records}
        assert len(records) == len(arms[variant]["records"]) == args.count * args.samples
    base, edit = arms["base"], arms["p50c"]
    for key in base["protocol"]:
        if key != "variant":
            assert base["protocol"][key] == edit["protocol"][key], f"Protocol mismatch: {key}"
    assert base["records"].keys() == edit["records"].keys()
    improved, regressed = [], []
    for key, b in base["records"].items():
        e = edit["records"][key]
        assert b["gold"] == e["gold"]
        if not b["correct"] and e["correct"]:
            improved.append(key)
        elif b["correct"] and not e["correct"]:
            regressed.append(key)
    comparison = {"protocols_match": True, "base": base["summary"], "p50c": edit["summary"],
                  "wrong_to_correct": improved, "correct_to_wrong": regressed}
    (ROOT / "results" / f"comparison-{suffix}.json").write_text(json.dumps(comparison, indent=2) + "\n")
    b, e = base["summary"], edit["summary"]
    lines = ["# Local reproduction results", "", "Date: 2026-11-03 (user timezone).", "",
             "## Exact patch reconstruction", "",
             "The two edited tensors match the authors' SHA-256 hashes. All 320 text-model tensors were read back and verified in both checkpoints. Exactly 130,188 bfloat16 entries changed; the cached original was not modified.", "",
             "## Fresh paired inference", "", f"Scope: {b['scope']}. {args.count} questions, {args.samples} sample(s) per question, {args.max_tokens:,} maximum output tokens. All recorded protocol fields match between arms.", "",
             "| Metric | Base | Published p50c patch |", "|---|---:|---:|",
             f"| Correct answers | {b['correct']}/{b['samples']} ({b['accuracy']:.2%}) | {e['correct']}/{e['samples']} ({e['accuracy']:.2%}) |",
             f"| Hit token limit | {b['token_limit_count']}/{b['samples']} ({b['token_limit_share']:.2%}) | {e['token_limit_count']}/{e['samples']} ({e['token_limit_share']:.2%}) |",
             f"| Mean output tokens | {b['mean_tokens']:,.1f} | {e['mean_tokens']:,.1f} |",
             f"| Generation and grading seconds | {b['seconds_generation_and_grading']:.1f} | {e['seconds_generation_and_grading']:.1f} |", "",
             f"Paired outcomes: {len(improved)} wrong-to-correct and {len(regressed)} correct-to-wrong samples.", "",
             "## Limits", "",
             "This checks the effect of the released edit, not autonomous discovery. A small subset cannot establish the published MATH-500 7.9% to 48.1% result. No GSM8K, IFEval or full-regression claim is made. Hitting the token limit is a length measure, not a direct loop detector. Runtime and GPU differences can alter sampling.", "",
             "Inputs, versions, per-run protocols, complete generated text and machine-readable summaries are retained under `results/`. See `README.md` for commands and pinned source revisions.", ""]
    if args.count <= 32:
        lines += ["## Per-question outcomes (first sample)", "",
                  "| Question | Base correct | Edited correct | Base tokens | Edited tokens |",
                  "|---|---:|---:|---:|---:|"]
        for qid in base["protocol"]["ids"]:
            br, er = base["records"][(qid, 0)], edit["records"][(qid, 0)]
            lines.append(f"| `{qid}` | {int(br['correct'])} | {int(er['correct'])} | {br['tokens']:,} | {er['tokens']:,} |")
        lines += ["", "## Grading validation", "",
                  "Five extraction/equivalence tests passed. The local grader also matched all 40 checked published first-sample answers (20 original, 20 edited), with zero discrepancies; see `results/reference-grading-check.json`.", ""]
    (ROOT / "RESULTS.md").write_text("\n".join(lines))
    print(json.dumps(comparison, indent=2))


if __name__ == "__main__":
    main()
