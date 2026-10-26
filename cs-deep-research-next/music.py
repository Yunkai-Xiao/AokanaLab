"""Synthesised score for "CS Deep Research: the next step".

120 BPM, D major, anime-opening energy. Chorus on the royal-road progression (G–A–F#m–Bm),
verses on D–Bm–G–A, sound effects cued to the picture. Scene starts are read from render.py.

Usage: python music.py out.wav
"""
import math
import sys
import wave

import numpy as np
from scipy import signal

from render import BPM, SCENES, TOTAL

SR = 44100
DUR = TOTAL
N = int(SR * DUR)
B = 60 / BPM          # one beat
BAR = 4 * B
rng = np.random.default_rng(7)

# two buses: "wet" goes through the reverb, "dry" (drums, bass) stays tight
WL, WR = np.zeros(N), np.zeros(N)
DL, DR = np.zeros(N), np.zeros(N)

T = {}
_acc = 0.0
for _fn, _d in SCENES:
    T[_fn.__name__.replace("scene_", "")] = _acc
    _acc += _d


def at(name, dt=0.0):
    return T[name] + dt


def hz(m):
    return 440.0 * 2 ** ((m - 69) / 12)


def add(sig, t0, pan=0.0, dry=False):
    i0 = int(round(t0 * SR))
    if i0 >= N or i0 + len(sig) <= 0:
        return
    if i0 < 0:
        sig, i0 = sig[-i0:], 0
    sig = sig[: N - i0]
    gl, gr = math.cos((pan + 1) * math.pi / 4), math.sin((pan + 1) * math.pi / 4)
    L, R = (DL, DR) if dry else (WL, WR)
    L[i0:i0 + len(sig)] += sig * gl
    R[i0:i0 + len(sig)] += sig * gr


def tt(sec):
    return np.arange(int(sec * SR)) / SR


def fade_edges(x, a=0.003, r=0.02):
    n = len(x)
    ka, kr = max(1, int(a * SR)), max(1, int(r * SR))
    x[:ka] *= np.linspace(0, 1, ka)
    x[-kr:] *= np.linspace(1, 0, kr)
    return x


def additive(f, t, shape="saw", top=12000, decay_by_h=0.0):
    out = np.zeros_like(t)
    h = 1
    while f * h < top and h <= 40:
        if shape == "saw":
            amp = 1 / h
        elif shape == "square":
            amp = (1 / h) if h % 2 else 0
        else:
            amp = 1.0 if h == 1 else 0
        if amp:
            env = np.exp(-t * decay_by_h * h) if decay_by_h else 1
            out += amp * env * np.sin(2 * np.pi * f * h * t + rng.random() * 6.28)
        h += 1
    return out


# ---------- instruments ----------

def kick(t0, vel=1.0):
    t = tt(0.45)
    f = 45 + 110 * np.exp(-t / 0.035)
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.18)
    x += 0.4 * rng.standard_normal(len(t)) * np.exp(-t / 0.004)
    add(fade_edges(x) * 0.42 * vel, t0, dry=True)


_hp = signal.butter(2, 7000, btype="highpass", fs=SR, output="sos")
_bp = signal.butter(2, [1200, 6000], btype="bandpass", fs=SR, output="sos")
_hp3 = signal.butter(2, 3000, btype="highpass", fs=SR, output="sos")


def snare(t0, vel=1.0):
    t = tt(0.3)
    x = signal.sosfilt(_bp, rng.standard_normal(len(t))) * np.exp(-t / 0.09) * 1.4
    x += np.sin(2 * np.pi * 190 * t) * np.exp(-t / 0.05) * 0.6
    add(fade_edges(x) * 0.32 * vel, t0, 0.05, dry=True)


def hat(t0, vel=1.0, open_=False):
    t = tt(0.35 if open_ else 0.08)
    x = signal.sosfilt(_hp, rng.standard_normal(len(t))) * np.exp(-t / (0.12 if open_ else 0.018))
    add(fade_edges(x) * 0.12 * vel, t0, 0.3, dry=True)


def crash(t0, vel=1.0):
    t = tt(2.2)
    x = signal.sosfilt(_hp3, rng.standard_normal(len(t))) * np.exp(-t / 0.7)
    add(fade_edges(x) * 0.16 * vel, t0, -0.2)
    add(fade_edges(x) * 0.16 * vel, t0, 0.2)


def bass(m, t0, dur, vel=1.0):
    t = tt(dur)
    f = hz(m)
    x = additive(f, t, "saw", top=2200) * 0.5 + np.sin(2 * np.pi * f * t)
    env = np.minimum(1, t / 0.006) * np.exp(-t / (dur * 1.4))
    add(fade_edges(x * env) * 0.17 * vel, t0, dry=True)


def pluck(m, t0, vel=1.0, pan=0.0):
    t = tt(0.6)
    x = additive(hz(m), t, "saw", top=9000, decay_by_h=2.2) * np.exp(-t / 0.22)
    add(fade_edges(x) * 0.07 * vel, t0, pan)


def lead(m, t0, dur, vel=1.0):
    t = tt(dur + 0.12)
    f = hz(m) * (1 + 0.006 * np.sin(2 * np.pi * 5.5 * t) * np.minimum(1, t / 0.25))
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = np.zeros_like(t)
    for h in (1, 3, 5, 7, 9):
        x += np.sin(h * ph) / h
    x += 0.5 * np.sin(2 * ph)
    env = np.minimum(1, t / 0.01) * np.clip((dur + 0.12 - t) / 0.12, 0, 1) * (0.85 + 0.15 * np.exp(-t / 0.2))
    add(x * env * 0.075 * vel, t0, 0.1)


def bell(m, t0, vel=1.0, pan=0.2):
    t = tt(1.6)
    f = hz(m)
    x = (np.sin(2 * np.pi * f * t) + 0.5 * np.sin(2 * np.pi * f * 2.76 * t) * np.exp(-t / 0.25)
         + 0.25 * np.sin(2 * np.pi * f * 5.4 * t) * np.exp(-t / 0.1)) * np.exp(-t / 0.55)
    add(fade_edges(x) * 0.08 * vel, t0, pan)


def chordpad(notes, t0, t1, level=1.0, attack=0.04):
    t = tt(t1 - t0 + 0.4)
    env = np.minimum(1, t / attack) * np.clip((t1 - t0 + 0.4 - t) / 0.4, 0, 1)
    for m in notes:
        for det, pan in ((0.996, -0.5), (1.0, 0.0), (1.004, 0.5)):
            x = additive(hz(m) * det, t, "saw", top=5000)
            add(x * env * 0.018 * level / len(notes) * 4, t0, pan)


def piano(m, t0, vel=0.5, ring=3.0):
    t = tt(ring)
    f = hz(m)
    x = np.zeros_like(t)
    for h in range(1, 9):
        x += (1 / h ** 1.2) * np.exp(-t * (0.8 + 0.9 * h)) * np.sin(2 * np.pi * f * h * t)
    add(fade_edges(x * np.minimum(1, t / 0.004)) * 0.2 * vel, t0, (m - 64) / 40)


# ---------- sound effects ----------

def blip(m, t0, vel=1.0):
    t = tt(0.12)
    f = hz(m) * (1 + 0.5 * np.exp(-t / 0.02))
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.04)
    add(fade_edges(x) * 0.12 * vel, t0, rng.uniform(-0.4, 0.4))


def whoosh(t0, dur=0.5, vel=1.0, up=True):
    n = int(dur * SR)
    noise = rng.standard_normal(n)
    out = np.zeros(n)
    seg = 1024
    for i in range(0, n, seg):
        u = i / n
        fc = 400 * 2 ** ((u if up else 1 - u) * 4)
        sos = signal.butter(2, [fc, min(fc * 2.5, 18000)], btype="bandpass", fs=SR, output="sos")
        out[i:i + seg] = signal.sosfilt(sos, noise[i:i + seg])
    env = np.sin(np.pi * np.linspace(0, 1, n)) ** 1.5
    add(out * env * 0.35 * vel, t0, -0.3)
    add(out * env * 0.35 * vel, t0 + 0.01, 0.3)


def riser(t0, t1, vel=1.0):
    whoosh(t0, t1 - t0, 0.8 * vel, up=True)
    t = tt(t1 - t0)
    u = t / (t1 - t0)
    x = np.sin(2 * np.pi * np.cumsum(220 * 2 ** (2 * u)) / SR) * u ** 2
    add(x * 0.05 * vel, t0)


def boom(t0, vel=1.0):
    t = tt(2.0)
    f = 34 + 80 * np.exp(-t / 0.09)
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.6)
    add(fade_edges(x) * 0.32 * vel, t0, dry=True)


_lp = signal.butter(2, 900, btype="lowpass", fs=SR, output="sos")


def puff(t0):
    t = tt(0.35)
    x = signal.sosfilt(_lp, rng.standard_normal(len(t))) * np.exp(-t / 0.08) * 2.5
    add(fade_edges(x) * 0.25, t0, rng.uniform(-0.3, 0.3))


def boing(t0):
    t = tt(0.8)
    f = 150 + 500 * np.exp(-t / 0.18)
    f = f * (1 + 0.04 * np.sin(2 * np.pi * 14 * t))
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.35)
    add(fade_edges(x) * 0.18, t0)


def thump(t0):
    boom(t0, 0.7)
    t = tt(0.12)
    x = signal.sosfilt(_lp, rng.standard_normal(len(t))) * np.exp(-t / 0.02) * 3
    add(fade_edges(x) * 0.3, t0, dry=True)


def sparkle(t0, vel=1.0):
    for i, m in enumerate([86, 90, 93, 98, 102]):
        bell(m, t0 + i * 0.045, 0.55 * vel, pan=-0.4 + i * 0.2)


# ---------- harmony ----------

CH = {
    "D": ([50, 57, 62, 66], 38), "Bm": ([47, 54, 59, 62], 35), "G": ([43, 55, 59, 62], 43),
    "A": ([45, 57, 61, 64], 45), "F#m": ([42, 54, 57, 61], 42), "Em": ([40, 55, 59, 62], 40),
}


def groove_bar(t0, chord, drums=True, energy=1.0, arp=True, fill=False):
    notes, root = CH[chord]
    chordpad(notes, t0, t0 + BAR, level=0.8 * energy)
    for i in range(8):
        tb = t0 + i * B / 2
        bass(root + (12 if i % 2 else 0), tb, B / 2 * 0.9, 0.9 * energy)
        if arp:
            seq = [notes[1] + 12, notes[2] + 12, notes[3] + 12, notes[2] + 12]
            pluck(seq[i % 4], tb, 0.9 * energy, pan=-0.3 + 0.2 * (i % 4))
    if drums:
        for beat in range(4):
            tb = t0 + beat * B
            if beat in (0, 2):
                kick(tb, energy)
            if beat == 2:
                kick(tb + B / 2, 0.6 * energy)
            if beat in (1, 3):
                snare(tb, energy)
            hat(tb, 0.9 * energy)
            hat(tb + B / 2, 0.6 * energy)
        if fill:
            for k in range(4):
                snare(t0 + 3 * B + k * B / 4, 0.5 + 0.15 * k)


HOOK = [  # (beat, midi, beats) for one 4-bar pass over G–A–F#m–Bm
    [(0, 78, .5), (.5, 81, .5), (1, 83, .5), (1.5, 81, .5), (2, 86, 1), (3, 83, 1)],
    [(0, 81, .5), (.5, 83, .5), (1, 85, 1), (2, 88, 1.5), (3.5, 86, .5)],
    [(0, 85, .5), (.5, 81, .5), (1, 78, 1), (2, 81, .5), (2.5, 83, .5), (3, 85, 1)],
    [(0, 86, 1.5), (1.5, 85, .5), (2, 83, 1), (3, 81, 1)],
]


def chorus(t0, chords=("G", "A", "F#m", "Bm"), hook=True):
    for b, ch in enumerate(chords):
        groove_bar(t0 + b * BAR, ch, energy=1.15, fill=(b == len(chords) - 1))
        if hook and b < len(HOOK):
            for beat, m, ln in HOOK[b]:
                lead(m, t0 + b * BAR + beat * B, ln * B * 0.95)
    crash(t0)


# ---------- the score ----------

def verse(name, bars, start_bar=0, energy=0.9, chords=("D", "Bm", "G", "A"), fill_last=True):
    for b in range(bars):
        groove_bar(at(name) + b * BAR, chords[(start_bar + b) % len(chords)], energy=energy,
                   fill=(fill_last and b == bars - 1))


def step_hit(name):
    whoosh(at(name, -0.3), 0.5, 0.9)
    kick(at(name), 1.0)
    crash(at(name), 0.5)


# Today (3 bars) — gentle: pad and plucks, a blip when the question appears
for b, ch in enumerate(["D", "A", "Bm"]):
    groove_bar(at("today") + b * BAR, ch, drums=False, energy=0.75)
    for k in range(8):
        hat(at("today") + b * BAR + k * B / 2, 0.35)
blip(86, at("today", 1.6))
bell(81, at("today", 3.4), 0.8)

# The limit (4 bars) — bubbles pile up, then a reset and a slam, then the riser into the title
for b, ch in enumerate(["G", "A", "F#m"]):
    groove_bar(at("limit") + b * BAR, ch, energy=0.8)
PENTA = [74, 76, 78, 81, 83, 86]
for i in range(16):
    blip(PENTA[i % 6] + (12 if i % 4 == 0 else 0), at("limit", 0.3 + i * 0.17), 0.5)
whoosh(at("limit", 4.5), 0.5, 1.0, up=False)
boing(at("limit", 4.6))
kick(at("limit", 4.8), 1.1)
crash(at("limit", 4.8), 0.6)
chordpad(CH["Bm"][0], at("limit", 6.0), at("limit", 8.0) - 0.2, 0.9)
riser(at("limit", 6.0), at("limit", 8.0), 1.0)
for k in range(8):
    snare(at("limit", 6.0) + k * B / 2 * (1 - k / 20), 0.3 + 0.08 * k)

# Title (4 bars) — the drop: chorus with the hook, impacts on the logo
crash(at("title"), 1.3)
boom(at("title"), 1.0)
chorus(at("title"))
boom(at("title", 2.1), 0.8)
sparkle(at("title", 2.15), 1.2)
kick(at("title", 2.4), 0.9)

# The six steps — a continuous verse groove, a whoosh-and-hit into every step
verse("discover", 3, 0, 0.85)
verse("label", 4, 3, 0.9)
verse("review", 5, 3, 0.9)
verse("train", 4, 0, 0.95)
verse("run", 4, 0, 1.05)
verse("reuse", 3, 0, 1.0)
for name in ("discover", "label", "review", "train", "run", "reuse"):
    step_hit(name)

# Discover — lamp on, the clam opens, the pearl
bell(88, at("discover", 0.6), 0.7)
whoosh(at("discover", 1.5), 0.6, 0.6, up=True)
sparkle(at("discover", 2.6), 1.1)

# Label — a quick tick for every card that flies onto the stack
for k in range(24):
    blip(98, at("label", 2.0 + k / 6), 0.25)
bell(86, at("label", 6.0), 0.8)

# Review — a ding for each round of checks, a bonk for the one that is wrong, a swish for the fix
for idx in range(5):
    tm = at("review", 1.6 + idx * 1.2 + 0.6)
    for j, m in enumerate((78, 81, 85)):
        bell(m + (0 if idx != 3 else -12 * (j == 1)), tm + j * 0.03, 0.6)
    if idx == 3:
        boing(tm)
whoosh(at("review", 5.5), 0.5, 0.7, up=True)
bell(90, at("review", 6.0), 0.8)
sparkle(at("review", 7.4), 1.1)
kick(at("review", 7.4), 0.9)

# Train — a rising line while the ring fills, then the landing
for k in range(16):
    pluck(62 + [0, 2, 4, 7, 9][k % 5] + 12 * (k // 5), at("train", 1.8 + k * 0.2), 1.1)
sparkle(at("train", 5.0), 1.2)
kick(at("train", 5.0), 1.0)
bell(86, at("train", 5.3), 0.9)

# Run — tags ticking along with the stream
for k in range(28):
    blip([86, 90, 93][k % 3], at("run", 0.8 + k * 0.25), 0.3)

# Reuse — the new tool flies in and snaps onto the belt
whoosh(at("reuse", 1.4), 1.2, 0.8, up=True)
boom(at("reuse", 2.6), 0.6)
kick(at("reuse", 2.6), 1.1)
sparkle(at("reuse", 2.65), 1.2)

# Loop (6 bars) — the dive: the groove builds, a downward whoosh and a bell every time a loop completes
for b, ch in enumerate(["Bm", "G", "D", "A", "Bm", "A"]):
    groove_bar(at("loop") + b * BAR, ch, energy=0.85 + 0.07 * b, fill=(b == 5))
for tm in (4.34, 7.69):
    whoosh(at("loop", tm - 0.3), 0.7, 0.8, up=False)
    bell(74, at("loop", tm), 1.0)
    boom(at("loop", tm), 0.4)

# Finale — three quiet lines over piano, a riser, then the last chorus landing home on D
fin = at("finale")
chordpad(CH["D"][0], fin, fin + 6.0, 0.5, attack=0.8)
for i, m in enumerate([62, 66, 69, 74]):
    piano(m, fin + 0.4 + i * 0.12, 0.4, ring=4.0)
piano(78, fin + 1.4, 0.3)
piano(81, fin + 2.4, 0.3)
riser(fin + 4.4, fin + 6.0, 1.0)
drop = fin + 6.0
crash(drop, 1.3)
boom(drop, 1.0)
for b, ch in enumerate(["G", "A"]):
    groove_bar(drop + b * BAR, ch, energy=1.15)
    for beat, m, ln in HOOK[b]:
        lead(m, drop + b * BAR + beat * B, ln * B * 0.95)
sparkle(drop + 0.45, 1.2)
end = drop + 2 * BAR
crash(end, 1.0)
kick(end, 1.2)
boom(end, 0.6)
chordpad(CH["D"][0] + [69, 74], end, DUR - 0.2, 1.0)
lead(86, end, 1.4, 1.0)
bass(38, end, 1.4, 1.0)
bell(98, at("finale", 7.6), 0.7)


# ---------- reverb + master ----------

def reverb(x, seed):
    n = int(2.2 * SR)
    t = np.arange(n) / SR
    ir = np.random.default_rng(seed).standard_normal(n) * np.exp(-t / 0.45)
    spec = np.fft.rfft(ir)
    fr = np.fft.rfftfreq(n, 1 / SR)
    ir = np.fft.irfft(spec / (1 + (fr / 6000) ** 2), n)
    ir[: int(0.015 * SR)] *= np.linspace(0, 1, int(0.015 * SR))
    ir /= np.sqrt(np.sum(ir ** 2))
    m = 1 << int(np.ceil(np.log2(len(x) + n)))
    return np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(ir, m), m)[: len(x)]


outL = WL + 0.3 * reverb(WL, 21) + DL + 0.08 * reverb(DL, 23)
outR = WR + 0.3 * reverb(WR, 22) + DR + 0.08 * reverb(DR, 24)
t = np.arange(N) / SR
fade = np.minimum(1, t / 0.05) * np.clip((DUR - t) / 0.6, 0, 1)
outL, outR = outL * fade, outR * fade
peak = max(np.abs(outL).max(), np.abs(outR).max())
outL, outR = np.tanh(outL / peak * 1.3) * 0.85, np.tanh(outR / peak * 1.3) * 0.85

pcm = (np.stack([outL, outR], 1) * 32767).astype(np.int16)
with wave.open(sys.argv[1], "wb") as w:
    w.setnchannels(2)
    w.setsampwidth(2)
    w.setframerate(SR)
    w.writeframes(pcm.tobytes())
print("wrote", sys.argv[1], f"{DUR:.1f}s")
