"""CS Deep Research — the next step: from one agent to a research platform that trains small
models with people in the loop. Frames drawn with Pillow, encoded with ffmpeg.

Usage:
  python render.py stills <t> [<t> ...]
  python render.py video <ffmpeg> [out.mp4]

Every scene lasts a whole number of bars at 120 BPM (one bar = 2 s) so cuts land on the music.
The ocean gets deeper as the film goes on: each loop of the platform takes the research deeper.
"""
import math
import random
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw

from engine import (W, H, S, FPS, BPM, BEAT, NAVY, WHITE, PAPER, PINK, YELLOW, MINT, CYAN, AMBER, RED, GREEN,
                    Canvas, font, width_of, clamp, prog, ease, ease_out, back_out, bounce_out, pop, lerp, mix,
                    bubble, pill, panel, speedlines, headline, step_chip)
from mascot import octopus, fish, person

FISH_COLS = [YELLOW, MINT, PINK, (255, 150, 90), CYAN]


# ---------- the ocean ----------

SHALLOW = ((96, 204, 255), (34, 116, 224))
DEEP = ((12, 34, 100), (3, 9, 34))
_levels = {}


def sea_img(depth):
    """Vertical gradient for a depth in 0..1, cached in 17 steps and blended between them."""
    def level(k):
        if k not in _levels:
            d = k / 16
            top = mix(SHALLOW[0], DEEP[0], d)
            bot = mix(SHALLOW[1], DEEP[1], d)
            v = np.linspace(0, 1, H * S, dtype=np.float32)[:, None]
            rgb = np.array(top, np.float32) * (1 - v) + np.array(bot, np.float32) * v
            _levels[k] = Image.fromarray(np.repeat(rgb[:, None, :], W * S, 1).astype(np.uint8), "RGB")
        return _levels[k]
    x = clamp(depth) * 16
    k0 = int(math.floor(x))
    k1 = min(16, k0 + 1)
    f = x - k0
    if f < 0.02 or k0 == k1:
        return level(k0).copy()
    return Image.blend(level(k0), level(k1), f)


_r = random.Random(4)
BUBBLES = [(_r.uniform(0, W), _r.uniform(0, H), _r.uniform(3, 11), _r.uniform(30, 80), _r.uniform(0, 6.28))
           for _ in range(46)]
SNOW = [(_r.uniform(0, W), _r.uniform(0, H), _r.uniform(1.2, 2.8), _r.uniform(6, 18)) for _ in range(90)]
GLOWS = [(_r.uniform(0, W), _r.uniform(140, H - 140), _r.uniform(4, 9), _r.choice([CYAN, PINK, MINT]),
          _r.uniform(0, 6.28)) for _ in range(40)]


def ocean(c, gt, depth, seabed=False, rays=True):
    if rays and depth < 0.7:
        ra = 0.10 * (1 - depth / 0.7)
        for i in range(7):
            x = 160 + i * 280 + math.sin(gt * 0.4 + i) * 40
            w0, w1 = 40 + 20 * (i % 3), 160 + 40 * (i % 2)
            c.poly([(x - w0, -10), (x + w0, -10), (x + 220 + w1, H + 10), (x + 220 - w1, H + 10)],
                   fill=(255, 255, 240), a=ra)
    if depth > 0.3:
        sa = clamp((depth - 0.3) / 0.4) * 0.5
        for x0, y0, r, sp in SNOW:
            y = (y0 + gt * sp) % H
            x = x0 + math.sin(gt * 0.5 + y0) * 6
            c.circle((x, y), r, fill=WHITE, a=sa)
    if depth > 0.55:
        ga = clamp((depth - 0.55) / 0.3)
        for x0, y0, r, col, ph in GLOWS:
            k = 0.5 + 0.5 * math.sin(gt * 1.7 + ph)
            x, y = x0 + math.sin(gt * 0.3 + ph) * 20, y0 + math.cos(gt * 0.4 + ph) * 14
            c.circle((x, y), r * 3.2, fill=col, a=0.10 * ga * k)
            c.circle((x, y), r, fill=mix(col, WHITE, 0.4), a=0.8 * ga * k)
    ba = 0.75 * (1 - 0.5 * clamp(depth))
    for x0, y0, r, sp, ph in BUBBLES:
        y = (y0 - gt * sp) % (H + 40) - 20
        x = x0 + math.sin(gt * 1.3 + ph) * 8
        c.circle((x, y), r, outline=WHITE, width=2, a=ba)
        c.circle((x - r * 0.35, y - r * 0.35), r * 0.28, fill=WHITE, a=ba)
    if seabed:
        pts = [(0, H)] + [(x, 940 + 18 * math.sin(x / 140)) for x in range(0, W + 41, 40)] + [(W, H)]
        c.poly(pts, fill=(238, 214, 160))
        c.poly([(0, H)] + [(x, 975 + 12 * math.sin(x / 90 + 1)) for x in range(0, W + 41, 40)] + [(W, H)],
               fill=(222, 192, 136))
        for i, sx in enumerate((90, 160, 1720, 1800, 1860)):
            pts = []
            for k in range(9):
                u = k / 8
                pts.append((sx + math.sin(gt * 1.6 + i + u * 3) * 16 * u, 960 - u * (180 + 40 * (i % 2))))
            c.line(pts, (60, 170, 110), 14, 1.0)
            c.line(pts, (110, 214, 140), 6, 1.0)


def clam(c, x, y, s, open_, glow, t):
    """A scallop that opens to show a glowing pearl (the new pattern)."""
    shell, shell_top = (255, 168, 196), (255, 192, 212)
    lift = 64 * s * open_
    pr = 26 * s * clamp(open_ * 1.3)
    py = y - 10 * s - lift * 0.35
    if glow > 0:
        for k in range(5):
            c.circle((x, py), (40 + k * 26) * s, fill=(255, 240, 180), a=0.10 * glow)
    # lower shell, ridges fanning from the hinge
    c.chord((x - 104 * s, y - 52 * s, x + 104 * s, y + 52 * s), 0, 180, fill=shell, outline=NAVY, width=4 * s)
    for k in range(-3, 4):
        ang = math.radians(90 + k * 22)
        c.line([(x, y + 6 * s), (x + 96 * s * math.cos(ang), y + 46 * s * math.sin(ang))], NAVY, 2.5 * s, 0.3)
    # the pearl sits in the gap
    if pr > 0.5:
        c.circle((x, py), pr, fill=(255, 250, 236), outline=NAVY, width=3 * s)
        c.circle((x - pr * 0.35, py - pr * 0.35), pr * 0.3, fill=WHITE)
    # upper shell, lifted open
    c.chord((x - 104 * s, y - 52 * s - lift, x + 104 * s, y + 52 * s - lift), 180, 360, fill=shell_top, outline=NAVY,
            width=4 * s)
    for k in range(-3, 4):
        ang = math.radians(270 + k * 22)
        c.line([(x, y - 6 * s - lift), (x + 96 * s * math.cos(ang), y - lift + 46 * s * math.sin(ang))], NAVY,
               2.5 * s, 0.3)


def big_count(c, value, label, xy, a=1.0, col=WHITE, size=54):
    c.text(f"{int(value):,}", xy, font("title", size), col, a, stroke=5, shadow=(4, 5, NAVY))
    c.text(label, (xy[0], xy[1] + size * 0.95), font("bold", 22), WHITE, a, stroke=3)


# ---------- scenes ----------

def scene_today(c, t, dur, gt):
    c.bars, c.depth = 90, 0.06
    ocean(c, gt, c.depth, seabed=True)
    headline(c, t, dur, "Today, our agent researches one question at a time.", start=0.3)
    x = lerp(-260, 660, ease_out(prog(t, 0.0, 1.4)))
    octopus(c, x, 600 + math.sin(gt * 2) * 10, 1.0, gt, expr="focused" if t > 2.0 else "normal",
            look=(10, -4), glass=True)
    k = back_out(prog(t, 1.6, 2.0), 1.3)
    if k > 0.02:
        x0 = lerp(W + 40, 1040, k)
        panel(c, (x0, 400, x0 + 720, 640))
        c.text("QUESTION", (x0 + 40, 446), font("mono", 18), PINK, anchor="lm")
        c.text("Why are missing-package", (x0 + 40, 512), font("bold", 36), NAVY, anchor="lm")
        c.text("contacts rising?", (x0 + 40, 564), font("bold", 36), NAVY, anchor="lm")
    pill(c, "One report, a few minutes later", (1400, 720), ("semi", 24), fill=YELLOW, ink=NAVY, sc=pop(t, 3.4))


QUOTES = ["It says delivered, but it's not here.", "Where is my refund?", "The box arrived crushed.",
          "Why was my delivery late again?", "The return label won't print.", "Wrong size, again.",
          "Tracking hasn't moved in days.", "Can I change the address?", "I've called three times.",
          "That photo isn't my door.", "Charged twice for one order.", "The locker code doesn't work."]


def scene_limit(c, t, dur, gt):
    c.bars, c.depth = 90, 0.1
    ocean(c, gt, c.depth, seabed=True)
    headline(c, t, dur, "But every question starts from scratch.", start=0.2)
    rnd = random.Random(2)
    n = int(8 + 34 * ease(prog(t, 0.2, 3.0)))
    reset = prog(t, 4.6, 5.4)
    for i in range(n):
        x, y = rnd.uniform(140, W - 140), rnd.uniform(250, 760)
        if abs(x - W / 2) < 260 and abs(y - 600) < 230:
            continue
        sc = pop(t, rnd.uniform(0.2, 3.0), 0.25) * rnd.uniform(0.55, 0.85)
        read = i % 9 == 0 and t > 2.4
        fill = YELLOW if read and reset < 0.5 else WHITE
        bubble(c, x, y, QUOTES[i % len(QUOTES)] if sc > 0.75 else "· · ·", sc, 1.0, size=20,
               tail=(rnd.choice([-24, 24]), 24), fill=fill)
    worried = 1.6 < t < 4.6
    octopus(c, W / 2, 600 + math.sin(gt * 2) * 8, 0.85, gt, expr="worried" if worried else ("surprised" if t > 4.6 else "normal"),
            glass=True, look=(math.sin(gt * 2.5) * 10, 0))
    if worried:
        c.poly([(W / 2 + 110, 470), (W / 2 + 124, 500), (W / 2 + 96, 500)], fill=CYAN, outline=NAVY, width=3)
        c.circle((W / 2 + 110, 504), 14, fill=CYAN, outline=NAVY, width=3)
    ka = prog(t, 2.6, 3.0)
    c.text("Read this time: 2,140 of 2.8M conversations", (W / 2, 846), font("bold", 30), WHITE, ka, stroke=3)
    if t > 4.6:
        speedlines(c, gt, center=(W / 2, 600), inner=320, n=40, color=WHITE, a=0.35 * (1 - prog(t, 5.0, 6.0)), seed=3)
        c.text("Next question? Start over.", (W / 2, 920), font("title", 46 * back_out(prog(t, 4.8, 5.1), 2)), YELLOW,
               1 - prog(t, dur - 0.3, dur), stroke=5, shadow=(4, 5, NAVY))


def scene_title(c, t, dur, gt):
    c.bars, c.depth = 110, 0.16
    ocean(c, gt, c.depth)
    c.flash = 1 - prog(t, 0.0, 0.35)
    for i in range(16):
        a0 = i * 2 * math.pi / 16 + gt * 0.08
        c.poly([(W / 2, 420), (W / 2 + 2200 * math.cos(a0), 420 + 2200 * math.sin(a0)),
                (W / 2 + 2200 * math.cos(a0 + 0.12), 420 + 2200 * math.sin(a0 + 0.12))], fill=WHITE,
               a=0.07 * prog(t, 0.2, 1.0))
    rise = bounce_out(prog(t, 0.2, 1.3))
    octopus(c, W / 2, lerp(H + 260, 410, rise) + math.sin(gt * 2.2) * 8, 0.95, gt,
            expr="happy" if t > 1.9 else "focused", arms_up=prog(t, 1.9, 2.2), lamp=prog(t, 1.9, 2.3),
            lamp_dir=(0, -1), beam=0.5)
    for i in range(8):
        ang = i / 8 * 6.28 + gt * 0.7
        c.star((W / 2 + 250 * math.cos(ang), 410 + 180 * math.sin(ang)), 12 + 5 * math.sin(gt * 4 + i), YELLOW,
               prog(t, 2.0, 2.3))
    if t >= 2.0:
        pill(c, "NEXT", (W / 2, 640), ("title", 30), fill=YELLOW, ink=NAVY, sc=back_out(prog(t, 2.0, 2.25), 2.4))
        k = back_out(prog(t, 2.1, 2.4), 2.4)
        c.text("CS DEEP RESEARCH", (W / 2, 740), font("title", 116 * k), WHITE, 1.0, stroke=9, shadow=(9, 11, PINK))
        k2 = back_out(prog(t, 2.4, 2.7), 2.4)
        if t >= 2.4:
            c.text("PLATFORM", (W / 2, 850), font("title", 92 * k2), PINK, 1.0, stroke=8, shadow=(8, 10, NAVY))
        c.shake = 14 * (1 - prog(t, 2.1, 2.55))
    c.text("Teaching small models, with people in the loop.", (W / 2, 935), font("semi", 30), WHITE,
           prog(t, 3.6, 4.0), stroke=3)


def scene_discover(c, t, dur, gt):
    c.bars, c.depth = 60, 0.24
    ocean(c, gt, c.depth, seabed=True)
    step_chip(c, t, dur, 1, "DISCOVER")
    headline(c, t, dur, "The agent spots a new pattern.", start=0.3)
    op = ease(prog(t, 1.6, 2.4))
    clam(c, 1260, 900, 1.25, op, prog(t, 2.0, 2.6), gt)
    octopus(c, 640, 520 + math.sin(gt * 2) * 8, 0.95, gt, expr="surprised" if 2.0 < t < 3.0 else "focused",
            look=(12, 8), lamp=prog(t, 0.6, 1.0), lamp_dir=(1.0, 0.8), beam=1.15)
    if t > 2.6:
        bubble(c, 1260, 640, "Premature delivery scans", pop(t, 2.6, 0.35), 1.0, size=32, tail=(0, 40),
               fill=YELLOW, f="bold")
        for i in range(6):
            ang = i / 6 * 6.28 + gt
            c.star((1260 + 110 * math.cos(ang), 830 + 60 * math.sin(ang)), 10, YELLOW, prog(t, 2.4, 2.8))


def scene_label(c, t, dur, gt):
    c.bars, c.depth = 60, 0.3
    ocean(c, gt, c.depth)
    step_chip(c, t, dur, 2, "LABEL")
    headline(c, t, dur, "It drafts a definition and labels thousands of examples.", start=0.3)
    k = back_out(prog(t, 0.8, 1.2), 1.2)
    x0 = lerp(-760, 120, k)
    panel(c, (x0, 290, x0 + 640, 690))
    c.text("NEW SIGNAL", (x0 + 40, 338), font("mono", 18), PINK, anchor="lm")
    c.text("Premature delivery scan", (x0 + 40, 392), font("bold", 34), NAVY, anchor="lm")
    c.line([(x0 + 40, 432), (x0 + 600, 432)], NAVY, 2, 0.2)
    for i, s in enumerate(["The package is marked delivered", "while the driver is more than",
                           "200 m from the address."]):
        c.text(s, (x0 + 40, 480 + i * 44), font("semi", 27), NAVY, anchor="lm")
    c.text("Drafted by the agent", (x0 + 40, 650), font("mono", 16), (110, 120, 150), anchor="lm")
    # octopus working with four arms
    ox, oy = 1060, 640 + math.sin(gt * 2) * 6
    octopus(c, ox, oy, 0.85, gt * 2.2, expr="focused", look=(14, 0), arms_up=0.5 + 0.5 * math.sin(gt * 9))
    # labelled cards fly onto a growing stack
    stack_x, stack_y = 1600, 760
    n_done = int(clamp((t - 2.0) / 4.0) * 24)
    for i in range(n_done):
        y = stack_y - i * 10
        col = [PINK, MINT, YELLOW][i % 3]
        c.rrect((stack_x - 110, y - 34, stack_x + 110, y + 34), 10, fill=WHITE, outline=NAVY, width=2.5)
        c.rrect((stack_x - 96, y - 20, stack_x - 40, y - 6), 5, fill=col, outline=None)
        c.rrect((stack_x - 96, y + 4, stack_x + 80, y + 12), 4, fill=(220, 226, 240), outline=None)
    if 2.0 < t < 6.0:
        u = ((t - 2.0) * 6) % 1
        fx, fy = lerp(ox + 170, stack_x, u), lerp(oy + 70, stack_y - n_done * 10, u) - math.sin(u * math.pi) * 120
        c.rrect((fx - 60, fy - 20, fx + 60, fy + 20), 8, fill=WHITE, outline=NAVY, width=2.5)
    count = 5000 * ease_out(prog(t, 2.0, 6.0))
    if t > 2.0:
        big_count(c, count, "examples labeled", (stack_x, 380), 1.0)


EXAMPLES = ["“Says delivered. Not here.”", "“Photo shows a different door.”", "“Delivered at 2am?”",
            "“Neighbor has it, actually.”", "“Driver never came.”", "“Wrong building.”"]


def scene_review(c, t, dur, gt):
    c.bars, c.depth = 60, 0.32
    ocean(c, gt, c.depth)
    step_chip(c, t, dur, 3, "REVIEW")
    headline(c, t, dur, "People review a few hundred and set the bar.", start=0.3)
    # the definition, being refined
    k = back_out(prog(t, 0.6, 1.0), 1.2)
    x0 = lerp(-700, 110, k)
    panel(c, (x0, 260, x0 + 560, 510), shadow=8)
    c.text("Premature delivery scan", (x0 + 32, 304), font("bold", 28), NAVY, anchor="lm")
    c.text("Marked delivered while the driver", (x0 + 32, 352), font("semi", 23), NAVY, anchor="lm")
    c.text("is more than", (x0 + 32, 392), font("semi", 23), NAVY, anchor="lm")
    old_x = x0 + 32 + width_of("is more than ", font("semi", 23))
    kfix = prog(t, 5.6, 6.0)
    c.text("200 m", (old_x, 392), font("semi", 23), mix(NAVY, RED, kfix), anchor="lm")
    if kfix > 0:
        w200 = width_of("200 m", font("semi", 23))
        c.line([(old_x - 2, 392), (old_x - 2 + (w200 + 4) * kfix, 392)], RED, 3)
        c.text("150 m", (old_x + w200 + 14, 392), font("bold", 23), GREEN, kfix, anchor="lm")
        c.text("from the address.", (old_x + w200 + 96, 392), font("semi", 23), NAVY, kfix, anchor="lm")
    else:
        c.text("from the address.", (old_x + width_of("200 m ", font("semi", 23)), 392), font("semi", 23), NAVY,
               anchor="lm")
    pill(c, "Refined by reviewers", (x0 + 150, 456), ("semi", 18), fill=GREEN, ink=WHITE, sc=pop(t, 6.0))
    # three reviewers, each checking examples
    for j, px in enumerate((620, 1010, 1400)):
        person(c, px, 900, 0.95, j, nod=math.sin(gt * 3 + j))
        cx, cy = px, 640
        idx = int(clamp((t - 1.6) / 1.2, 0, 4))
        ex = EXAMPLES[(idx + j * 2) % len(EXAMPLES)]
        kc = pop(t, 1.6 + idx * 1.2, 0.3)
        panel(c, (cx - 170 * kc, cy - 64 * kc, cx + 170 * kc, cy + 64 * kc), shadow=6)
        if kc > 0.3:
            c.text(ex, (cx, cy - 8), font("semi", 21 * kc), NAVY)
        mark_t = 1.6 + idx * 1.2 + 0.6
        if t > mark_t:
            bad = (j == 1 and idx == 3)
            (c.cross if bad else c.check)((cx + 150, cy - 56), 22 * pop(t, mark_t, 0.25))
    count = 300 * ease_out(prog(t, 1.6, 7.0))
    big_count(c, count, "reviewed by people", (1640, 330), 1.0, size=50)
    if t > 7.4:
        k = back_out(prog(t, 7.4, 7.7), 2.2)
        c.circle((1640, 500), 58 * k, fill=YELLOW, outline=NAVY, width=4)
        c.text("GOLD", (1640, 488), font("title", 26 * k), NAVY)
        c.text("SET", (1640, 516), font("title", 22 * k), NAVY)


def scene_train(c, t, dur, gt):
    c.bars, c.depth = 60, 0.36
    ocean(c, gt, c.depth)
    step_chip(c, t, dur, 4, "TRAIN")
    headline(c, t, dur, "A small model learns from both.", start=0.3)
    cx, cy = 960, 600
    # inputs flowing into the ring
    for k_, (lab, y, col) in enumerate((("5,000 labeled", 470, WHITE), ("300 gold", 730, YELLOW))):
        pill(c, lab, (300, y), ("bold", 26), fill=col, ink=NAVY, sc=pop(t, 0.8 + k_ * 0.2))
        if t > 1.4:
            for j in range(3):
                u = ((gt * 0.8 + j / 3) % 1)
                x = lerp(440, cx - 210, u)
                yy = lerp(y, cy, u)
                c.circle((x, yy), 7, fill=col, outline=NAVY, width=2, a=prog(t, 1.4, 1.8) * (1 - prog(t, 5.0, 5.4)))
    # progress ring
    p = ease(prog(t, 1.8, 5.0))
    c.circle((cx, cy), 200, outline=(255, 255, 255), width=16, a=0.25)
    pts = [(cx + 200 * math.cos(-math.pi / 2 + a_ * 2 * math.pi), cy + 200 * math.sin(-math.pi / 2 + a_ * 2 * math.pi))
           for a_ in np.linspace(0, p, max(2, int(60 * p) + 2))]
    c.line(pts, YELLOW, 16)
    # the school assembles inside the ring
    n = int(1 + 9 * p)
    for i in range(n):
        ang = gt * 1.1 + i * 2 * math.pi / 10
        r = 110 + 20 * math.sin(gt * 2 + i)
        fish(c, cx + r * math.cos(ang), cy + r * 0.55 * math.sin(ang), 0.9, gt + i, FISH_COLS[i % 5],
             facing=-1 if math.sin(ang) > 0 else 1, phase=i)
    c.text(f"{int(p * 100)}%", (cx, cy), font("title", 60), WHITE, 1.0, stroke=6, shadow=(4, 5, NAVY))
    octopus(c, 1620, 640 + math.sin(gt * 2) * 8, 0.7, gt, expr="happy" if t > 5.2 else "focused", look=(-14, 0))
    pill(c, "Agrees with reviewers 94% of the time", (cx, 900), ("bold", 28), fill=YELLOW, ink=NAVY, sc=pop(t, 5.3))
    c.text("Not sure? It hands the case to the agent.", (cx, 962), font("semi", 24), WHITE, prog(t, 5.9, 6.3), stroke=3)


def scene_run(c, t, dur, gt):
    c.bars, c.depth = 60, 0.38
    ocean(c, gt, c.depth)
    step_chip(c, t, dur, 5, "RUN")
    headline(c, t, dur, "It reads every conversation, every day.", start=0.3)
    rnd = random.Random(9)
    # a stream of conversations flowing right; anything that passes the school gets a tag
    school_x = 980
    for i in range(70):
        y = rnd.uniform(380, 820)
        speed = rnd.uniform(160, 260)
        x = (rnd.uniform(0, W + 400) + gt * speed) % (W + 400) - 200
        tagged = x > school_x
        sc = rnd.uniform(0.5, 0.75)
        bubble(c, x, y, "· · ·", sc, 1.0, size=20, tail=(-20, 20), fill=WHITE)
        if tagged:
            c.circle((x + 34 * sc, y - 22 * sc), 8, fill=[PINK, MINT, YELLOW][i % 3], outline=NAVY, width=2)
    for i in range(10):
        fx = school_x + 60 * math.sin(gt * 1.3 + i) + (i % 3 - 1) * 70
        fy = 400 + i * 44 + 14 * math.sin(gt * 2 + i)
        fish(c, fx, fy, 0.95, gt + i, FISH_COLS[i % 5], facing=1, phase=i)
    count = 2847193 * ease_out(prog(t, 0.6, 6.0))
    c.rrect((560, 880, 1360, 1000), 24, fill=NAVY, outline=None, a=0.55)
    c.text(f"Tagged today: {int(count):,}", (W / 2, 918), font("title", 40), WHITE, 1.0, stroke=4)
    c.text("Every conversation, every day, at a fraction of the cost", (W / 2, 966), font("semi", 24), YELLOW,
           prog(t, 3.0, 3.4), stroke=3)


def scene_reuse(c, t, dur, gt):
    c.bars, c.depth = 60, 0.42
    ocean(c, gt, c.depth)
    step_chip(c, t, dur, 6, "REUSE")
    headline(c, t, dur, "Every signal becomes a new tool for the agent.", start=0.3)
    ox, oy = 700, 600 + math.sin(gt * 2) * 8
    snapped = t > 2.6
    octopus(c, ox, oy, 1.0, gt, expr="happy" if snapped else "normal", arms_up=prog(t, 2.6, 2.9) * (1 - prog(t, 4.6, 5.2)),
            look=(14, 0))
    tools = ["orders", "tracking", "refunds", "contact history"]
    for i, name in enumerate(tools):
        pill(c, name, (1300, 380 + i * 84), ("mono", 24), fill=WHITE, ink=NAVY, sc=pop(t, 0.6 + i * 0.12))
    # the new tool flies in from the fish school and snaps into the belt
    k = ease(prog(t, 1.4, 2.6))
    x, y = lerp(1820, 1300, k), lerp(980, 380 + 4 * 84, k) - math.sin(k * math.pi) * 120
    pill(c, "+ premature_scan_rate", (x, y), ("mono", 26), fill=PINK, ink=WHITE, sc=1.0 if t > 1.4 else pop(t, 1.2))
    if snapped:
        speedlines(c, gt, center=(1300, 716), inner=170, n=30, color=YELLOW, a=0.5 * (1 - prog(t, 2.6, 3.4)), seed=5)
        for i in range(6):
            ang = i / 6 * 6.28 + gt
            c.star((1300 + 220 * math.cos(ang), 716 + 50 * math.sin(ang)), 10, YELLOW, 1 - prog(t, 3.6, 4.2))
        c.shake = 8 * (1 - prog(t, 2.6, 2.9))
    for i in range(3):
        fish(c, lerp(1900, 1560, prog(t, 0.6, 1.6)) + i * 60, 960 - i * 30, 0.8, gt + i, FISH_COLS[i], facing=-1)


LOOP = ["Discover", "Label", "Review", "Train", "Run"]


def scene_loop(c, t, dur, gt):
    c.bars = 60
    c.depth = lerp(0.42, 0.92, ease(prog(t, 0.5, dur - 0.5)))
    ocean(c, gt, c.depth)
    headline(c, t, dur, "Every loop, the research goes deeper.", start=0.3)
    cx, cy, R = 640, 600, 250
    spin = t * 1.6
    c.circle((cx, cy), R, outline=WHITE, width=6, a=0.3)
    # moving arrowheads around the wheel
    for k in range(10):
        a_ = spin + k * 2 * math.pi / 10
        c.circle((cx + R * math.cos(a_), cy + R * math.sin(a_)), 5, fill=YELLOW, a=0.8)
    active = int((spin / (2 * math.pi / 5)) % 5)
    for i, name in enumerate(LOOP):
        a_ = -math.pi / 2 + i * 2 * math.pi / 5
        x, y = cx + R * math.cos(a_), cy + R * math.sin(a_)
        on = i == active
        pill(c, name, (x, y), ("bold", 26 if on else 22), fill=YELLOW if on else WHITE, ink=NAVY,
             sc=pop(t, 0.5 + i * 0.1) * (1.08 if on else 1.0))
    loops = 1 + int(clamp((t - 1.0) / (dur - 2.0)) * 2.99)
    c.text(f"Loop {loops}", (cx, cy), font("title", 56), WHITE, prog(t, 0.8, 1.2), stroke=6, shadow=(4, 5, NAVY))
    # the octopus dives, lamp on, as the depth gauge climbs
    oy = 520 + math.sin(gt * 1.6) * 30
    octopus(c, 1340, oy, 0.75, gt, expr="focused", lamp=prog(t, 1.0, 2.0), lamp_dir=(0.1, 1.0), beam=0.9)
    for i in range(4):
        fish(c, 1180 + i * 90 + 30 * math.sin(gt + i), oy + 230 + 20 * math.sin(gt * 2 + i), 0.7, gt + i,
             FISH_COLS[i], facing=1 if i % 2 else -1, phase=i)
    gx, gy0, gy1 = 1760, 260, 940
    c.rrect((gx - 14, gy0, gx + 14, gy1), 14, fill=NAVY, outline=WHITE, width=3, a=0.8)
    marks = [(200, 0.0), (1000, 0.45), (4000, 1.0)]
    for m, f in marks:
        y = lerp(gy0 + 30, gy1 - 30, f)
        c.line([(gx - 26, y), (gx - 14, y)], WHITE, 3)
        c.text(f"{m:,} m", (gx - 40, y), font("bold", 22), WHITE, 1.0, anchor="rm", stroke=3)
    f = ease(prog(t, 0.5, dur - 0.5))
    my = lerp(gy0 + 30, gy1 - 30, f)
    c.circle((gx, my), 18, fill=YELLOW, outline=NAVY, width=4)


def scene_finale(c, t, dur, gt):
    c.bars, c.depth = 110, 0.95
    black = prog(t, dur - 0.6, dur)
    ocean(c, gt, c.depth, rays=False)
    lines = ["People set the bar.", "Small models do the reading.", "The agent goes deeper."]
    for i, s in enumerate(lines):
        k = back_out(prog(t, 0.4 + i * 1.0, 0.8 + i * 1.0), 1.4)
        a = prog(t, 0.4 + i * 1.0, 0.6 + i * 1.0) * (1 - prog(t, 5.4, 5.8))
        c.text(s, (W / 2, 420 + i * 110 + (1 - k) * 20), font("title", 70), [WHITE, YELLOW, CYAN][i], a, stroke=6,
               shadow=(5, 6, NAVY))
    if t >= 6.0:
        t = t - 0.8  # the logo lands on the downbeat at 6.0
        c.flash = 0.6 * (1 - prog(t, 5.2, 5.6))
        rise = bounce_out(prog(t, 5.2, 6.1))
        octopus(c, W / 2, lerp(H + 240, 360, rise) + math.sin(gt * 2) * 8, 0.85, gt, expr="happy",
                lamp=1.0, lamp_dir=(0, -1), beam=0.45, arms_up=prog(t, 6.0, 6.3))
        k = back_out(prog(t, 5.6, 5.9), 2.4)
        c.text("CS DEEP RESEARCH", (W / 2, 660), font("title", 108 * k), WHITE, 1.0, stroke=9, shadow=(9, 11, PINK))
        if t >= 5.9:
            c.text("PLATFORM", (W / 2, 760), font("title", 80 * back_out(prog(t, 5.9, 6.2), 2.4)), PINK, 1.0, stroke=7,
                   shadow=(7, 9, NAVY))
        c.shake = 12 * (1 - prog(t, 5.6, 6.0))
        c.text("Coming next.", (W / 2, 862), font("semi", 34), WHITE, prog(t, 6.8, 7.2), stroke=3)
    c.black = black


SCENES = [
    (scene_today, 6.0),
    (scene_limit, 8.0),
    (scene_title, 8.0),
    (scene_discover, 6.0),
    (scene_label, 8.0),
    (scene_review, 10.0),
    (scene_train, 8.0),
    (scene_run, 8.0),
    (scene_reuse, 6.0),
    (scene_loop, 12.0),
    (scene_finale, 12.0),
]
TOTAL = sum(d for _, d in SCENES)
DEPTH_HINT = {scene_today: 0.06, scene_limit: 0.1, scene_title: 0.16, scene_discover: 0.24, scene_label: 0.3,
              scene_review: 0.32, scene_train: 0.36, scene_run: 0.38, scene_reuse: 0.42, scene_finale: 0.95}

_starts, _acc = {}, 0.0
for _fn, _d in SCENES:
    _starts[_fn] = _acc
    _acc += _d


def render_frame(gt):
    for fn, d in SCENES:
        if _starts[fn] <= gt < _starts[fn] + d:
            break
    t = gt - _starts[fn]
    if fn is scene_loop:
        depth = lerp(0.42, 0.92, ease(prog(t, 0.5, d - 0.5)))
    else:
        depth = DEPTH_HINT[fn]
    c = Canvas(sea_img(depth))
    fn(c, t, d, gt)
    for draw in c.later:
        draw()
    c.zoom = max(c.zoom, 1 + 0.02 * ease(t / d))
    c.zoom = max(c.zoom, 1 + 2.4 * c.shake / H)
    cw, ch = W * S / c.zoom, H * S / c.zoom
    rnd = random.Random(int(gt * 30))
    mx, my = (W * S - cw) / 2, (H * S - ch) / 2
    ox = clamp(rnd.uniform(-1, 1) * c.shake * S, -mx, mx)
    oy = clamp(rnd.uniform(-1, 1) * c.shake * S, -my, my)
    box = (mx + ox, my + oy, mx + ox + cw, my + oy + ch)
    out = c.img.resize((W, H), Image.LANCZOS, box=box)
    if c.flash > 0.003 or c.black > 0.003 or c.bars > 0:
        d_ = ImageDraw.Draw(out, "RGBA")
        if c.flash > 0.003:
            d_.rectangle([0, 0, W, H], fill=(255, 255, 255, int(255 * clamp(c.flash))))
        if c.bars > 0:
            d_.rectangle([0, 0, W, c.bars], fill=(0, 0, 0, 255))
            d_.rectangle([0, H - c.bars, W, H], fill=(0, 0, 0, 255))
        if c.black > 0.003:
            d_.rectangle([0, 0, W, H], fill=(0, 0, 0, int(255 * clamp(c.black))))
    return out


def main():
    mode = sys.argv[1]
    if mode == "stills":
        for gt in [float(x) for x in sys.argv[2:]]:
            render_frame(gt).save(f"still_{gt:05.1f}.png")
        return
    ffmpeg = sys.argv[2]
    out = sys.argv[3] if len(sys.argv) > 3 else "cs-deep-research-next.mp4"
    proc = subprocess.Popen(
        [ffmpeg, "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24",
         "-s", f"{W}x{H}", "-r", str(FPS), "-i", "-",
         "-c:v", "libx264", "-preset", "slow", "-crf", "17", "-pix_fmt", "yuv420p",
         "-movflags", "+faststart", out],
        stdin=subprocess.PIPE)
    n = int(TOTAL * FPS)
    for i in range(n):
        proc.stdin.write(render_frame(i / FPS).tobytes())
        if i % 300 == 0:
            print(f"{i}/{n}", flush=True)
    proc.stdin.close()
    if proc.wait() != 0:
        raise SystemExit("ffmpeg failed")
    print("done", out, f"{TOTAL:.1f}s")


if __name__ == "__main__":
    main()
