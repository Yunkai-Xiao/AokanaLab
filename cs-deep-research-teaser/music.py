"""Synthesised score for the CS Deep Research teaser — soft piano + pad, cued to the picture.

Usage: python music.py out.wav
"""
import math
import sys
import wave

import numpy as np
from scipy import signal

from render import SCENES, TOTAL

SR = 44100
DUR = TOTAL
N = int(SR * DUR)
rng = np.random.default_rng(3)

L = np.zeros(N)
R = np.zeros(N)


def hz(m):
    return 440.0 * 2 ** ((m - 69) / 12)


def add(sig, t0, pan=0.0):
    i0 = int(t0 * SR)
    if i0 >= N:
        return
    sig = sig[: N - i0]
    gl, gr = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4)
    L[i0:i0 + len(sig)] += sig * gl
    R[i0:i0 + len(sig)] += sig * gr


def piano(m, t0, vel=0.5, ring=5.0):
    f = hz(m)
    n = int(ring * SR)
    t = np.arange(n) / SR
    out = np.zeros(n)
    bright = 0.55 + 0.45 * vel
    for h in range(1, 13):
        fh = f * h * np.sqrt(1 + 0.0004 * h * h)
        if fh > 16000:
            break
        amp = (1 / h ** 1.1) * (bright ** (h - 1))
        decay = (0.55 + 0.75 * h) * (f / 262) ** 0.35
        out += amp * np.exp(-t * decay) * np.sin(2 * np.pi * fh * t + rng.random() * 6.28)
    out *= 1 - np.exp(-t / 0.004)
    out *= np.minimum(1, (n - np.arange(n)) / (0.3 * SR))
    pan = np.clip((m - 64) / 30, -0.6, 0.6)
    add(out * vel * 0.26, t0, pan)


def roll(notes, t0, vel=0.45, gap=0.07, ring=6.0):
    for i, m in enumerate(notes):
        piano(m, t0 + i * gap, vel * (0.85 + 0.15 * (i == len(notes) - 1)), ring)


def pad(notes, t0, t1, level=0.05, attack=1.6, release=2.0):
    n = int((t1 - t0 + release) * SR)
    t = np.arange(n) / SR
    env = np.minimum(1, t / attack)
    env *= np.clip((t1 - t0 + release - t) / release, 0, 1)
    env = env ** 1.5
    trem = 1 + 0.08 * np.sin(2 * np.pi * 0.18 * t)
    for k, m in enumerate(notes):
        f = hz(m)
        for side, det in ((-0.6, 0.9985), (0.6, 1.0015)):
            s = np.sin(2 * np.pi * f * det * t + rng.random() * 6.28)
            s += 0.12 * np.sin(2 * np.pi * 2 * f * det * t)
            add(s * env * trem * level / len(notes) * 1.1, t0, side * 0.5)


def bass(m, t0, t1, level=0.05):
    n = int((t1 - t0 + 1.5) * SR)
    t = np.arange(n) / SR
    env = np.minimum(1, t / 0.8) * np.clip((t1 - t0 + 1.5 - t) / 1.5, 0, 1)
    s = np.sin(2 * np.pi * hz(m) * t) + 0.2 * np.sin(2 * np.pi * 2 * hz(m) * t)
    add(s * env * level, t0)


# ---------- sound design for the reveals ----------

def riser(t0, t1, level=0.06):
    """Filtered noise whose energy climbs from low to high bands, then stops dead at t1."""
    n = int((t1 - t0) * SR)
    t = np.arange(n) / SR
    u = t / (t1 - t0)
    noise = rng.standard_normal(n)
    out = np.zeros(n)
    centers = np.geomspace(250, 7000, 10)
    for i, fc in enumerate(centers):
        sos = signal.butter(2, [fc / 1.25, fc * 1.25], btype="bandpass", fs=SR, output="sos")
        band = signal.sosfilt(sos, noise)
        pos = i / (len(centers) - 1)
        out += band * np.exp(-((u - pos) / 0.28) ** 2)
    glide = np.sin(2 * np.pi * np.cumsum(110 * 2 ** (2.5 * u)) / SR) * 0.25
    out = (out / np.abs(out).max() + glide) * (u ** 2.2)
    out *= np.minimum(1, (n - np.arange(n)) / (0.01 * SR))
    add(out * level, t0, -0.15)
    add(out * level, t0, 0.15)


def boom(t0, level=0.22):
    """A low, soft impact: a pitch-dropping sine with a muffled transient."""
    n = int(3.0 * SR)
    t = np.arange(n) / SR
    f = 36 + 70 * np.exp(-t / 0.10)
    body = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.85)
    sos = signal.butter(2, 180, btype="lowpass", fs=SR, output="sos")
    click = signal.sosfilt(sos, rng.standard_normal(n)) * np.exp(-t / 0.04) * 3
    out = (body + click) * (1 - np.exp(-t / 0.002))
    add(out * level, t0)


# ---------- the score, cued to the picture ----------
# Every cue is relative to a scene's start, read from render.py by scene name.

T = {}
_acc = 0.0
for _fn, _d in SCENES:
    T[_fn.__name__.replace("scene_", "")] = (_acc, _d)
    _acc += _d


def at(name, dt=0.0):
    return T[name][0] + dt


def end(name, dt=0.0):
    return T[name][0] + T[name][1] + dt


def pulse(notes, t0, t1, step=0.32, vel=(0.09, 0.14)):
    """A quiet, steady eighth-note figure that gives the workflow its momentum."""
    k = int((t1 - t0) / step)
    for i in range(k):
        v = vel[0] + (vel[1] - vel[0]) * math.sin(math.pi * (i + 0.5) / k)
        piano(notes[i % len(notes)], t0 + i * step, v, ring=1.6)


# Opening — Dmaj9, almost nothing
pad([50, 57, 61, 64, 66], 0.0, end("open", 0.2), level=0.045, attack=2.5)
piano(78, 1.0, 0.28)
piano(76, 2.9, 0.24)

# The wall of transcripts — Bm9
bass(47, at("transcripts"), end("transcripts", 0.1))
pad([47, 54, 57, 61, 62], at("transcripts"), end("transcripts", 0.1))
roll([59, 62, 66, 69], at("transcripts", 0.1), 0.36)
piano(73, at("transcripts", 2.8), 0.3)
piano(69, at("transcripts", 4.6), 0.26)

# Signals — Gmaj7(9); a high note per highlight, one per counted row
bass(43, at("signals"), end("signals", -0.5))
pad([43, 50, 54, 57, 59], at("signals"), end("signals", -0.5))
roll([55, 59, 62, 66], at("signals", 0.1), 0.34)
for dt, m in ((2.4, 81), (3.0, 83), (3.6, 86)):
    piano(m, at("signals", dt), 0.2, ring=3.5)
for i, m in enumerate([74, 71, 69, 66]):
    piano(m, at("signals", 5.6 + i * 0.3), 0.15, ring=2.5)
piano(78, at("signals", 8.6), 0.16)

# Introducing — a riser into near-silence, then the impact and the widest chord in the piece
riser(at("intro", 0.0), at("intro", 2.6), level=0.09)
piano(81, at("intro", 1.0), 0.14, ring=3.0)
boom(at("intro", 2.6), level=0.15)
bass(38, at("intro", 2.6), end("intro", 0.3), level=0.06)
pad([38, 45, 54, 61, 64, 69, 73], at("intro", 2.6), end("intro", 0.3), level=0.07, attack=0.6)
roll([50, 57, 62, 66, 69, 76], at("intro", 2.62), 0.42, gap=0.05, ring=6.0)
for i, m in enumerate([88, 90, 93]):
    piano(m, at("intro", 3.2 + i * 0.35), 0.11, ring=3.0)

# The platform — Gmaj9 as the columns build, then A with a pulse that settles
bass(43, at("system"), at("system", 4.3))
pad([43, 50, 54, 57, 59, 64], at("system"), at("system", 4.3), level=0.055)
roll([55, 59, 62, 66], at("system", 0.1), 0.32)
for i, m in enumerate([69, 71, 74, 76, 78]):
    piano(m, at("system", 1.9 + i * 0.6), 0.22 + 0.02 * i, ring=3.5)
bass(45, at("system", 4.3), end("system", 0.1), level=0.055)
pad([45, 52, 57, 61, 64, 71], at("system", 4.3), end("system", 0.1), level=0.06)
pulse([57, 64, 69, 64, 61, 64, 71, 64], at("system", 4.8), at("system", 9.8), step=0.21, vel=(0.1, 0.22))

# How it works — one continuous pulse under all four steps, harmony moving with each step
pulse([59, 66, 62, 66], at("plan", 1.4), end("plan"), vel=(0.08, 0.12))
pulse([64, 71, 67, 71], at("query"), end("query"), vel=(0.09, 0.14))
# Analyze: the pulse turns uneasy (flattened fifth) while a subagent is off course,
# rights itself when steering takes over, then moves to A at synthesis
pulse([59, 66, 62, 69], at("analyze"), at("analyze", 3.3), vel=(0.1, 0.14))
pulse([59, 65, 62, 65], at("analyze", 3.3), at("analyze", 6.6), vel=(0.12, 0.15))
pulse([59, 66, 62, 69], at("analyze", 6.6), at("analyze", 8.2), vel=(0.13, 0.15))
pulse([57, 64, 61, 69], at("analyze", 8.2), end("analyze"), vel=(0.13, 0.09))

# Plan — Bm9; a note as each step of the plan is written
bass(47, at("plan"), end("plan", 0.1))
pad([47, 54, 57, 61, 62], at("plan"), end("plan", 0.1), level=0.045)
piano(78, at("plan", 2.0), 0.18, ring=3.0)
for i, m in enumerate([74, 76, 78, 81, 83]):
    piano(m, at("plan", 3.3 + i * 0.5), 0.15, ring=2.5)

# Query — Em9; a note as each result comes back
bass(40, at("query"), end("query", 0.1))
pad([40, 47, 50, 54, 55], at("query"), end("query", 0.1), level=0.045)
for i, m in enumerate([79, 81, 83, 86, 88]):
    piano(m, at("query", 1.9 + i * 0.85 + 1.1), 0.16, ring=2.5)
piano(74, at("query", 6.6), 0.14)

# Analyze — Bm7, a suspension while it drifts, resolving to A(add9) at synthesis
bass(47, at("analyze"), at("analyze", 8.2))
pad([47, 54, 57, 62], at("analyze"), at("analyze", 8.2), level=0.045)
piano(65, at("analyze", 3.4), 0.2, ring=3.5)   # drifting off scope
piano(72, at("analyze", 5.0), 0.15, ring=3.0)  # still off course
piano(66, at("analyze", 6.6), 0.24, ring=3.0)  # steering takes over
piano(73, at("analyze", 6.9), 0.18, ring=3.0)
bass(45, at("analyze", 8.2), end("analyze", 0.1))
pad([45, 52, 59, 61, 64], at("analyze", 8.2), end("analyze", 0.1), level=0.05)
roll([57, 61, 64, 71], at("analyze", 8.2), 0.36)

# Report — home: Dmaj9, warm and open; a note as each part of the page arrives
bass(38, at("report"), end("report", 0.1), level=0.055)
pad([38, 45, 54, 57, 61, 64], at("report"), end("report", 0.1), level=0.055)
roll([50, 57, 62, 66, 69], at("report", 0.1), 0.4, gap=0.09)
for i, m in enumerate([76, 74, 73]):
    piano(m, at("report", 2.3 + i * 0.6), 0.22, ring=3.0)
for i, m in enumerate([74, 76, 78, 81]):
    piano(m, at("report", 4.6 + i * 0.3), 0.16 + 0.02 * i, ring=2.5)
piano(73, at("report", 6.6), 0.22)
roll([69, 74], at("report", 8.0), 0.26, gap=0.05)
piano(78, at("report", 10.6), 0.16)

# Decision — reflective: Bm9, turning to Gmaj7 as the priorities reorder
bass(47, at("decision"), at("decision", 2.9))
pad([47, 54, 57, 61, 62], at("decision"), at("decision", 2.9), level=0.045)
roll([59, 62, 66, 69], at("decision", 0.1), 0.3)
bass(43, at("decision", 2.9), end("decision", 0.1))
pad([43, 50, 54, 57, 59], at("decision", 2.9), end("decision", 0.1), level=0.045)
roll([55, 59, 62, 66, 71], at("decision", 2.9), 0.32, gap=0.12)
piano(78, at("decision", 4.0), 0.24)

# Close — space under "These were all hard problems, once.", then the name, with a softer impact
pad([62, 69], at("close"), at("close", 5.2), level=0.025, attack=1.0, release=1.5)
boom(at("close", 5.6), level=0.1)
bass(38, at("close", 5.6), DUR - 1.4, level=0.05)
pad([38, 45, 54, 61, 64, 69], at("close", 5.6), DUR - 1.4, level=0.055, attack=0.6, release=1.4)
roll([50, 57, 64, 66, 73], at("close", 5.62), 0.38, gap=0.08, ring=5.0)
for i, m in enumerate([85, 88]):
    piano(m, at("close", 6.4 + i * 0.5), 0.1, ring=3.0)


# ---------- reverb + master ----------

def reverb(x, seed):
    n = int(3.2 * SR)
    t = np.arange(n) / SR
    ir = np.random.default_rng(seed).standard_normal(n) * np.exp(-t / 0.75)
    spec = np.fft.rfft(ir)
    fr = np.fft.rfftfreq(n, 1 / SR)
    ir = np.fft.irfft(spec / (1 + (fr / 7000) ** 2), n)
    ir[: int(0.02 * SR)] *= np.linspace(0, 1, int(0.02 * SR))
    ir /= np.sqrt(np.sum(ir ** 2))
    m = 1 << int(np.ceil(np.log2(len(x) + n)))
    y = np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(ir, m), m)[: len(x)]
    return y


wl, wr = reverb(L, 11), reverb(R, 12)
outL, outR = L + 0.45 * wl, R + 0.45 * wr
t = np.arange(N) / SR
fade = np.minimum(1, t / 0.3) * np.clip((DUR - t) / 1.2, 0, 1)
outL *= fade
outR *= fade
peak = max(np.abs(outL).max(), np.abs(outR).max())
outL, outR = np.tanh(outL / peak * 1.1) * 0.8, np.tanh(outR / peak * 1.1) * 0.8

pcm = (np.stack([outL, outR], 1) * 32767).astype(np.int16)
with wave.open(sys.argv[1], "wb") as w:
    w.setnchannels(2)
    w.setsampwidth(2)
    w.setframerate(SR)
    w.writeframes(pcm.tobytes())
print("wrote", sys.argv[1])
