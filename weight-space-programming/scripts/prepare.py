"""Rebuild the published p50c edit, keeping the cached base checkpoint untouched."""
import argparse
import hashlib
import json
import shutil
import sys
from pathlib import Path

import numpy as np

ROOT = Path(__file__).resolve().parents[1]
UPSTREAM = ROOT / "vendor/exp8_math"
sys.path.insert(0, str(UPSTREAM / "code"))
import apply_edit
import st_numpy as S


def digest(array):
    return hashlib.sha256(np.ascontiguousarray(array).tobytes()).hexdigest()


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("base", type=Path)
    args = ap.parse_args()
    base = args.base.resolve()
    index = json.loads((base / "model.safetensors.index.json").read_text())
    shards = set(index["weight_map"].values())
    if len(shards) != 1:
        raise ValueError("Expected the pinned single-shard base release")
    source = base / shards.pop()
    header, _ = S.read_header(source)
    names = [n for n in header if n.startswith("model.language_model.") or n == "lm_head.weight"]
    tensors = S.load(source, names)
    before = {n: digest(t[1]) for n, t in tensors.items()}
    edit_dir = UPSTREAM / "runs/p50c/edit"
    manifest = json.loads((edit_dir / "manifest.json").read_text())
    models = ROOT / "models"
    for variant in ("base", "p50c"):
        dst = models / variant
        dst.mkdir(parents=True, exist_ok=True)
        if (dst / "model.safetensors").exists():
            raise FileExistsError(f"Refusing to overwrite {dst}")
        for name in ("tokenizer.json", "vocab.json", "merges.txt"):
            shutil.copyfile(base / name, dst / name)
        for file in (UPSTREAM / "base_model/Qwen3.5-0.8B-text").iterdir():
            shutil.copyfile(file, dst / file.name)
    S.save(str(models / "base/model.safetensors"), tensors, {"format": "pt"})
    changes = []
    with np.load(edit_dir / "edit.npz", allow_pickle=False) as patch:
        for i, spec in enumerate(manifest["tensors"]):
            name = spec["name"]
            dtype, bits = tensors[name]
            assert dtype == "BF16" and list(bits.shape) == spec["shape"]
            assert digest(bits) == spec["base_sha256"], f"Base hash mismatch: {name}"
            edited = apply_edit.rebuild(bits, spec, patch, i)
            assert digest(edited) == spec["edited_sha256"], f"Edit hash mismatch: {name}"
            count = int(np.count_nonzero(bits != edited))
            assert count == spec["changed_entries"]
            tensors[name] = (dtype, edited)
            changes.append({"name": name, "changed_entries": count, "sha256": digest(edited)})
    S.save(str(models / "p50c/model.safetensors"), tensors, {"format": "pt"})
    # Read both saved checkpoints back; verify every untouched tensor as well.
    changed = {c["name"]: c["sha256"] for c in changes}
    for variant in ("base", "p50c"):
        saved = S.load(str(models / variant / "model.safetensors"))
        assert set(saved) == set(before)
        for name, (_, arr) in saved.items():
            expected = changed.get(name, before[name]) if variant == "p50c" else before[name]
            assert digest(arr) == expected, (variant, name)
        del saved
    report = {"base_revision": base.name, "source": str(source), "text_tensors": len(tensors),
              "text_parameters": sum(t[1].size for t in tensors.values()), "changes": changes,
              "changed_entries": sum(c["changed_entries"] for c in changes),
              "all_saved_tensor_hashes_verified": True}
    (ROOT / "results/reconstruction.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, indent=2), flush=True)


if __name__ == "__main__":
    main()
