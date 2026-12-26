"""No-limit Hold'em chip-EV calculator. Read a decision as JSON from stdin or a file."""

import itertools
import json
import math
import random
import re
import sys
from collections import Counter
from functools import lru_cache

RANKS = "23456789TJQKA"
SUITS = "cdhs"
DECK = tuple(range(52))


def card(name):
    if not isinstance(name, str) or not re.fullmatch(r"[2-9TJQKA][cdhs]", name):
        raise ValueError(f"Invalid card: {name!r}; use e.g. As or Th")
    return RANKS.index(name[0]) * 4 + SUITS.index(name[1])


def strength(cards):
    """Comparable best-five score for five through seven distinct cards."""
    ranks = sorted((c // 4 for c in cards), reverse=True)
    counts = Counter(ranks)
    groups = sorted(((n, r) for r, n in counts.items()), reverse=True)

    def straight(values):
        values = set(values)
        if 12 in values:
            values.add(-1)
        for top in sorted(values, reverse=True):
            if all(top - i in values for i in (1, 2, 3, 4)):
                return top
        return None

    suits = Counter(c % 4 for c in cards)
    suit, length = max(suits.items(), key=lambda entry: entry[1])
    flush = sorted((c // 4 for c in cards if c % 4 == suit), reverse=True) if length >= 5 else []
    if flush:
        high = straight(flush)
        if high is not None:
            return (8, high)
    n, r = groups[0]
    if n == 4:
        return (7, r, max(x for x in ranks if x != r))
    if n == 3 and groups[1][0] >= 2:
        return (6, r, groups[1][1])
    if flush:
        return (5, *flush[:5])
    high = straight(ranks)
    if high is not None:
        return (4, high)
    kickers = [x for x in ranks if x != r]
    if n == 3:
        return (3, r, *kickers[:2])
    if n == 2 and groups[1][0] == 2:
        second = groups[1][1]
        return (2, r, second, max(x for x in kickers if x != second))
    if n == 2:
        return (1, r, *kickers[:3])
    return (0, *ranks[:5])


@lru_cache(maxsize=512)
def hand_range(spec):
    """Comma lists: exact combos, pairs, suited/offsuit, pair/kicker plus, any, none."""
    out = set()
    for token in spec.replace(" ", "").split(","):
        if token == "any":
            out.update(itertools.combinations(DECK, 2))
            continue
        if token == "none":
            continue
        if re.fullmatch(r"[2-9TJQKA][cdhs][2-9TJQKA][cdhs]", token):
            a, b = card(token[:2]), card(token[2:])
            if a == b:
                raise ValueError("A hand cannot contain the same card twice")
            out.add(tuple(sorted((a, b))))
            continue
        match = re.fullmatch(r"([2-9TJQKA])([2-9TJQKA])([so]?)(\+?)", token)
        if not match:
            raise ValueError(f"Invalid range token: {token!r}")
        first, second, suited, plus = match.groups()
        hi, lo = RANKS.index(first), RANKS.index(second)
        if hi < lo or (hi == lo and suited):
            raise ValueError(f"Invalid range token: {token!r}")
        if hi == lo:
            pairs = [(r, r) for r in range(hi, 13 if plus else hi + 1)]
        else:
            pairs = [(hi, r) for r in range(lo, hi if plus else lo + 1)]
        for a, b in pairs:
            for s, t in itertools.product(range(4), repeat=2):
                if (a == b and s == t) or (suited == "s" and s != t) or (suited == "o" and s == t):
                    continue
                out.add(tuple(sorted((4 * a + s, 4 * b + t))))
    return frozenset(out)


def chips(value):
    if type(value) is not int or value < 0:
        raise ValueError("Chip amounts must be nonnegative integers in the smallest chip unit")
    return value


def analyze(spot, samples=10000, seed=17):
    hero = tuple(map(card, spot["hand"]))
    board = tuple(map(card, spot["board"]))
    known = set(hero + board)
    if len(hero) != 2 or len(board) not in (0, 3, 4, 5) or len(known) != len(hero + board):
        raise ValueError("Invalid hand, board length, or duplicate card")
    if spot.get("side_pots") or spot.get("tournament_payouts"):
        raise ValueError("Only single-pot chip EV is supported")
    pot = chips(spot["pot"])
    invested, stack = chips(spot["invested"]), chips(spot["stack"])
    seats = spot["opponents"]
    if not 1 <= len(seats) <= 9 or not stack or not pot:
        raise ValueError("Supply a positive pot, hero stack, and 1-9 live opponents")
    bets = [chips(s["invested"]) for s in seats]
    caps = [b + chips(s["stack"]) for b, s in zip(bets, seats)]
    target = max(invested, *bets)
    if invested > max(bets) or pot < invested + sum(bets):
        raise ValueError("Inconsistent street contributions or pot")
    if min(invested + stack, *caps) < target:
        raise ValueError("Unequal all-in contributions need a side-pot calculation")
    pool = tuple(c for c in DECK if c not in known)
    combos = [sorted(h for h in hand_range(s.get("range", "any")) if known.isdisjoint(h)) for s in seats]
    if not all(combos):
        raise ValueError("An opponent range has no legal hands")
    call = target - invested
    actions = ["fold", f"call {call}"] if call else ["check"]
    passive = actions[-1]
    raises = []
    for item in spot.get("raises", []):
        to = chips(item["to"])
        if not target < to <= min(invested + stack, *caps):
            raise ValueError("Size exceeds the common effective stack or fails to raise")
        # The game supplies its legal minimum (including any short all-in exception).
        minimum = chips(spot["min_raise_to"])
        if minimum <= target or to < minimum or spot.get("raise_reopened", True) is False:
            raise ValueError("Size is below the legal minimum or raising is closed")
        key = f"{'raise' if target else 'bet'} to {to}"
        if key in actions or len(item["calls_with"]) != len(seats):
            raise ValueError("Specify distinct sizes and one calling range per opponent per size")
        actions.append(key)
        raises.append((key, to, [hand_range(r) for r in item["calls_with"]]))

    def share(scores):
        if any(v > hero_score for v in scores):
            return 0.0
        return 1 / (1 + scores.count(hero_score))

    rng = random.Random(seed)
    exact = len(seats) == 1 and len(board) == 5
    if type(samples) is not int or samples <= 0:
        raise ValueError("samples must be a positive integer")
    trials = len(combos[0]) if exact else samples
    totals = dict.fromkeys(actions, 0.0)
    equity = wins = ties = 0.0
    passive_pot = pot + call + sum(target - b for b in bets)
    # Picking independently, then rejecting conflicts, preserves the joint range weights.
    # Unrestricted seats can be dealt directly after sampling the restricted ones.
    unrestricted = [i for i, hands in enumerate(combos) if len(hands) == math.comb(len(pool), 2)]
    restricted = [i for i in range(len(seats)) if i not in unrestricted]
    for trial in range(trials):
        if exact:
            hands = [combos[0][trial]]
            runout = board
        else:
            for _ in range(1000):
                held = {i: rng.choice(combos[i]) for i in restricted}
                used = {c for pair in held.values() for c in pair}
                if len(used) == 2 * len(held):
                    break
            else:
                raise ValueError("Ranges conflict or overlap too tightly to sample")
            available = [c for c in pool if c not in used] if used else pool
            drawn = rng.sample(available, 2 * len(unrestricted) + 5 - len(board))
            for j, seat in enumerate(unrestricted):
                held[seat] = tuple(sorted(drawn[2*j:2*j+2]))
            hands = [held[i] for i in range(len(seats))]
            runout = board + tuple(drawn[2*len(unrestricted):])
        hero_score = strength(hero + runout)
        scores = [strength(h + runout) for h in hands]
        fraction = share(scores)
        equity += fraction
        wins += fraction == 1
        ties += 0 < fraction < 1
        totals[passive] += fraction * passive_pot - call
        for key, to, ranges in raises:
            callers = [i for i, h in enumerate(hands) if h in ranges[i]]
            cost = to - invested
            final_pot = pot + cost + sum(to - bets[i] for i in callers)
            totals[key] += share([scores[i] for i in callers]) * final_pot - cost
    return {
        "action": max(totals, key=totals.get),
        "estimated_chip_ev": {k: round(v/trials, 3) for k, v in totals.items()},
        "equity_pct": round(100*equity/trials, 2), "win_pct": round(100*wins/trials, 2),
        "tie_pct": round(100*ties/trials, 2), "deals": trials,
        "method": "exact river enumeration" if exact else "Monte Carlo",
        "model": "Single pot. Passive line: all opponents match and check down. Aggressive lines: specified callers match and check down; others fold. Only supplied sizes compared.",
    }


if __name__ == "__main__":
    try:
        if len(sys.argv) > 1:
            with open(sys.argv[1], encoding="utf-8-sig") as f:
                spot = json.load(f)
        else:
            spot = json.load(sys.stdin)
        print(json.dumps(analyze(spot), ensure_ascii=False, indent=2))
    except (ValueError, KeyError, TypeError, OSError) as error:
        sys.exit(f"Invalid decision: {error}")
