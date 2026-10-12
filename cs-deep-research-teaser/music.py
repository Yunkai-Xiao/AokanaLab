"""Synthesised score for the CS Deep Research teaser — soft piano + pad, cued to the picture.

Usage: python music.py out.wav
"""
import math
import sys
import wave

import numpy as np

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


# ---------- the score, cued to the picture ----------
# Scene boundaries come straight from render.py, so retiming the picture retimes the music.

_b = [0.0]
for _fn, _d in SCENES:
    _b.append(_b[-1] + _d)
T1, T2, T3, T4, T5, T6, T7, T8 = _b[1:9]

# Opening — Dmaj9, almost nothing
pad([50, 57, 61, 64, 66], 0.0, T1 + 0.2, level=0.045, attack=2.5)
piano(78, 1.0, 0.28)
piano(76, 2.9, 0.24)

# 01 transcripts — Bm9
bass(47, T1, T2 + 0.1)
pad([47, 54, 57, 61, 62], T1, T2 + 0.1)
roll([59, 62, 66, 69], T1 + 0.1, 0.36)
piano(73, T1 + 2.8, 0.3)
piano(69, T1 + 4.6, 0.26)

# 02 signals — Gmaj7(9); a high note per highlight, one per counted row, then room to read
bass(43, T2, T3 + 0.1)
pad([43, 50, 54, 57, 59], T2, T3 + 0.1)
roll([55, 59, 62, 66], T2 + 0.1, 0.34)
for dt, m in ((2.4, 81), (3.0, 83), (3.6, 86)):
    piano(m, T2 + dt, 0.2, ring=3.5)
for i, m in enumerate([74, 71, 69, 66]):
    piano(m, T2 + 5.6 + i * 0.3, 0.15, ring=2.5)
piano(78, T2 + 8.6, 0.18)
piano(74, T2 + 10.0, 0.15)

# 03 tools — Em9; a rising figure as sources light up, a soft tick per trace line
bass(40, T3, T4 + 0.1)
pad([40, 47, 50, 54, 55], T3, T4 + 0.1)
roll([52, 55, 59, 62], T3 + 0.1, 0.34)
for i, m in enumerate([74, 76, 78, 81, 83, 86, 88, 90]):
    piano(m, T3 + 1.9 + i * 0.2, 0.13 + 0.01 * i, ring=2.5)
for i, m in enumerate([66, 69, 71, 74, 76]):
    piano(m, T3 + 2.45 + i * 0.55, 0.12, ring=2.0)
piano(79, T3 + 7.4, 0.16)

# 04 subagents — Bm7 with a gentle pulse, resolving to A(add9) at synthesis
bass(47, T4, T4 + 3.9)
pad([47, 54, 57, 62], T4, T4 + 3.9)
for i, m in enumerate([59, 66, 62, 69, 59, 66, 62, 71]):
    piano(m, T4 + 2.3 + i * 0.21, 0.16 + 0.015 * i, ring=2.0)
piano(64, T4 + 3.3, 0.18, ring=2.5)  # steering: a brief suspension
bass(45, T4 + 3.9, T5 + 0.1)
pad([45, 52, 59, 61, 64], T4 + 3.9, T5 + 0.1)
roll([57, 61, 64, 71], T4 + 3.9, 0.38)
piano(76, T4 + 6.6, 0.16)

# One platform — the fullest moment: Gmaj9 as the columns build, then A with a pulse that settles
bass(43, T5, T5 + 4.3)
pad([43, 50, 54, 57, 59, 64], T5, T5 + 4.3, level=0.055)
roll([55, 59, 62, 66], T5 + 0.1, 0.32)
for i, m in enumerate([69, 71, 74, 76, 78]):
    piano(m, T5 + 1.9 + i * 0.6, 0.22 + 0.02 * i, ring=3.5)
bass(45, T5 + 4.3, T6 + 0.1, level=0.055)
pad([45, 52, 57, 61, 64, 71], T5 + 4.3, T6 + 0.1, level=0.06)
pulse = [57, 64, 69, 64, 61, 64, 71, 64]
n = 24
for i in range(n):
    swell = math.sin(math.pi * (i + 1) / (n + 1))
    piano(pulse[i % 8], T5 + 4.8 + i * 0.21, 0.12 + 0.12 * swell, ring=1.8)
piano(81, T5 + 10.0, 0.2, ring=4.0)

# Report — home: Dmaj9, warm and open; a note as each part of the page arrives
bass(38, T6, T7 + 0.1, level=0.055)
pad([38, 45, 54, 57, 61, 64], T6, T7 + 0.1, level=0.055)
roll([50, 57, 62, 66, 69], T6 + 0.1, 0.4, gap=0.09)
for i, m in enumerate([76, 74, 73]):
    piano(m, T6 + 2.3 + i * 0.6, 0.22, ring=3.0)
for i, m in enumerate([74, 76, 78, 81]):
    piano(m, T6 + 4.6 + i * 0.3, 0.16 + 0.02 * i, ring=2.5)
piano(73, T6 + 6.6, 0.22)
roll([69, 74], T6 + 8.0, 0.26, gap=0.05)
piano(78, T6 + 10.6, 0.16)
piano(76, T6 + 12.4, 0.14)

# Decision — reflective: Bm9, turning to Gmaj7 as the priorities reorder
bass(47, T7, T7 + 2.4)
pad([47, 54, 57, 61, 62], T7, T7 + 2.4, level=0.045)
roll([59, 62, 66, 69], T7 + 0.1, 0.3)
bass(43, T7 + 2.4, T8 + 0.1)
pad([43, 50, 54, 57, 59], T7 + 2.4, T8 + 0.1, level=0.045)
roll([55, 59, 62, 66, 71], T7 + 2.4, 0.32, gap=0.12)
piano(78, T7 + 3.5, 0.24)
piano(74, T7 + 5.8, 0.16)

# Close — space under "These were all hard problems, once.", then a last chord for the name
pad([62, 69], T8, T8 + 5.2, level=0.025, attack=1.0, release=1.5)
bass(38, T8 + 5.6, DUR - 1.2, level=0.045)
pad([50, 57, 64, 66, 73], T8 + 5.6, DUR - 1.2, level=0.04, attack=0.8, release=1.5)
roll([50, 57, 64, 66, 73], T8 + 5.6, 0.36, gap=0.11, ring=4.0)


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
