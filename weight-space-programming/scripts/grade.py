"""Box extraction adapted from the pinned upstream mathqa.py (MIT); math-verify 0.9.0."""
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parents[1] / ".deps"))


def extract(text):
    if "</think>" in text:
        text = text.split("</think>")[-1].strip()
    idx = text.rfind("\\boxed")
    key = "\\boxed"
    if idx < 0:
        idx, key = text.rfind("\\fbox"), "\\fbox"
    if idx < 0:
        return None
    rest = text[idx + len(key):]
    r = rest.lstrip()
    if r.startswith("{"):
        depth = 0
        for k, ch in enumerate(r):
            depth += (ch == "{") - (ch == "}")
            if depth == 0:
                return r[1:k].strip() or None
        return None
    if key == "\\boxed" and rest.startswith(" "):
        return rest.strip().split("$")[0].split("\n")[0].strip() or None
    return None


def correct(pred, gold):
    from math_verify import parse, verify
    if pred is None or gold is None:
        return False
    g = parse("\\boxed{" + gold + "}", parsing_timeout=5)
    p = parse("\\boxed{" + pred + "}", parsing_timeout=5)
    if not g or not p:
        return False
    try:
        return bool(verify(g, p, timeout_seconds=5))
    except Exception:
        return False
