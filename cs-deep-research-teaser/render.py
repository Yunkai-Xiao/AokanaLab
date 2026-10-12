"""CS Deep Research — teaser sample. Renders frames with Pillow, encodes with ffmpeg.

Usage:
  python render.py stills            # write a few preview PNGs
  python render.py video <ffmpeg>    # render full MP4
"""
import math
import random
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

W, H, S, FPS = 1920, 1080, 2, 30  # S = supersample factor

BG = (14, 15, 17)
FG = (236, 234, 228)
MUTED = (128, 131, 138)
DIM = (70, 73, 80)
ACCENT = (157, 180, 255)
PAPER = (243, 241, 236)
INK = (28, 29, 32)

FONT_DIR = "C:/Windows/Fonts/"
_fonts = {}


def font(name, size):
    key = (name, size)
    if key not in _fonts:
        file = {"light": "segoeuil.ttf", "semi": "segoeuisl.ttf", "reg": "segoeui.ttf",
                "bold": "segoeuib.ttf", "italic": "segoeuii.ttf", "mono": "CascadiaMono.ttf"}[name]
        _fonts[key] = ImageFont.truetype(FONT_DIR + file, size * S)
    return _fonts[key]


# ---------- helpers ----------

def clamp(x, a=0.0, b=1.0):
    return max(a, min(b, x))


def prog(t, a, b):
    return clamp((t - a) / (b - a)) if b > a else float(t >= a)


def ease(x):
    x = clamp(x)
    return 4 * x ** 3 if x < 0.5 else 1 - (-2 * x + 2) ** 3 / 2


def ease_out(x):
    return 1 - (1 - clamp(x)) ** 3


def mix(c1, c2, a):
    a = clamp(a)
    return tuple(int(round(c1[i] + (c2[i] - c1[i]) * a)) for i in range(3))


def fade(t, a_in, b_in, a_out, b_out):
    return ease(prog(t, a_in, b_in)) * (1 - ease(prog(t, a_out, b_out)))


class Canvas:
    def __init__(self, img):
        self.img = img
        self.d = ImageDraw.Draw(img)

    def text(self, s, xy, f, color, a=1.0, anchor="mm", under=BG):
        if a <= 0.004:
            return
        self.d.text((xy[0] * S, xy[1] * S), s, font=f, fill=mix(under, color, a), anchor=anchor)

    def line(self, p1, p2, color, a=1.0, width=1.5, under=BG):
        if a <= 0.004:
            return
        self.d.line([(p1[0] * S, p1[1] * S), (p2[0] * S, p2[1] * S)],
                    fill=mix(under, color, a), width=max(1, int(round(width * S))))

    def poly(self, pts, color, a=1.0, width=1.5, under=BG):
        if a <= 0.004 or len(pts) < 2:
            return
        self.d.line([(x * S, y * S) for x, y in pts], fill=mix(under, color, a),
                    width=max(1, int(round(width * S))), joint="curve")

    def rrect(self, box, r, fill=None, outline=None, a=1.0, width=1.5, under=BG):
        if a <= 0.004:
            return
        x0, y0, x1, y1 = box
        self.d.rounded_rectangle(
            [x0 * S, y0 * S, x1 * S, y1 * S], radius=r * S,
            fill=mix(under, fill, a) if fill else None,
            outline=mix(under, outline, a) if outline else None,
            width=max(1, int(round(width * S))))

    def dot(self, xy, r, color, a=1.0, under=BG):
        if a <= 0.004:
            return
        x, y = xy
        self.d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=mix(under, color, a))


def width_of(s, f):
    return f.getlength(s) / S


def make_background():
    yy, xx = np.mgrid[0:H * S, 0:W * S].astype(np.float32)
    cx, cy = W * S / 2, H * S / 2
    r = np.sqrt(((xx - cx) / cx) ** 2 + ((yy - cy) / cy) ** 2)
    v = np.clip((r - 0.75) / 0.8, 0, 1) ** 2 * 0.45
    base = np.array(BG, np.float32)
    arr = base[None, None, :] * (1 - v[..., None])
    return Image.fromarray(arr.astype(np.uint8), "RGB")


# ---------- shared pieces ----------

def chapter_mark(c, t, idx, total, a):
    c.text(f"{idx:02d}", (96, 92), font("mono", 18), MUTED, a * 0.9, anchor="lm")
    c.text(f"/ {total:02d}", (126, 92), font("mono", 18), DIM, a * 0.9, anchor="lm")


def question(c, t, s, dur, rise_at=1.5):
    """Question appears centred, then rises to the top while the visual builds."""
    a = fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1)
    k = ease(prog(t, rise_at, rise_at + 0.8))
    y = 540 + (150 - 540) * k
    c.text(s, (W / 2, y), font("light", 50), FG, a)
    return a


def body_alpha(t, dur, start):
    return fade(t, start, start + 0.8, dur - 0.7, dur - 0.1)


# ---------- scenes ----------

def scene_open(c, t, dur):
    a = fade(t, 0.3, 1.4, dur - 0.9, dur - 0.1)
    dy = (1 - ease_out(prog(t, 0.3, 2.0))) * 12
    c.text("Every customer conversation holds an answer.", (W / 2, 540 + dy), font("light", 58), FG, a)


QUOTES = [
    "It says delivered, but there's no package here.",
    "My refund still hasn't shown up after ten days.",
    "Can I change the address? It already shipped.",
    "The box arrived crushed and the item is broken.",
    "Why was my Prime delivery late again?",
    "The return label won't print from the app.",
    "I got someone else's package by mistake.",
    "My order got split into three shipments.",
    "The driver left it out in the rain.",
    "The locker code isn't working.",
    "I was charged twice for the same order.",
    "Tracking hasn't updated in four days.",
    "I dropped off the return a week ago.",
    "Can someone just tell me where my order is?",
    "The wrong size came, again.",
    "It was marked delivered at 2am.",
    "I've called three times about this.",
    "Delivery photo shows a door that isn't mine.",
    "The replacement never arrived either.",
    "Thank you, that was resolved really fast.",
    "Why do I have to return it in person?",
    "I'm honestly thinking about cancelling Prime.",
]


def scene_transcripts(c, t, dur):
    chapter_mark(c, t, 1, 4, fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1))
    question(c, t, "No one can read millions of conversations.", dur)
    a = body_alpha(t, dur, 1.6)
    if a <= 0:
        return
    rnd = random.Random(7)
    f = font("mono", 15)
    top, bot = 250, 960
    cols = 4
    colw = 400
    x0 = (W - cols * colw) / 2 + 10
    for ci in range(cols):
        speed = 38 + ci * 9 + rnd.random() * 10
        offset = rnd.random() * 400
        order = QUOTES[:]
        rnd.shuffle(order)
        lh = 30
        n = len(order)
        scroll = (t * speed + offset) % (n * lh)
        for li in range(n * 2 + 2):
            y = top + li * lh - scroll
            if y < top - 10 or y > bot + 10:
                continue
            edge = min(prog(y, top, top + 140), 1 - prog(y, bot - 140, bot))
            s = order[li % n]
            if width_of(s, f) > colw - 30:
                s = s[: int(len(s) * (colw - 50) / width_of(s, f))].rstrip() + "…"
            c.text(s, (x0 + ci * colw, y), f, MUTED, a * edge * 0.55, anchor="lm")
    # counter
    k = ease_out(prog(t, 1.8, dur - 0.8))
    n = int(2847193 * k)
    c.text("contacts transcribed", (W - 96, 1000), font("mono", 15), DIM, a, anchor="rm")
    c.text(f"{n:,}", (W - 96, 972), font("mono", 22), FG, a * 0.9, anchor="rm")


def scene_signals(c, t, dur):
    chapter_mark(c, t, 2, 4, fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1))
    question(c, t, "What customers say isn't always what they mean.", dur)
    a = body_alpha(t, dur, 1.7)
    if a <= 0:
        return
    f = font("semi", 30)
    lines = [
        "\u201cMy package says delivered, but it's not here.",
        "Third time this month. Honestly, I'm about to",
        "cancel Prime.\u201d",
    ]
    lx, ly, lh = 560, 350, 50
    c.text("CUSTOMER CONTACT  ·  VOICE  ·  09:42", (lx, ly - 62), font("mono", 15), DIM, a, anchor="lm")
    for i, s in enumerate(lines):
        c.text(s, (lx, ly + i * lh), f, FG, a * 0.92, anchor="lm")

    def span(line_i, phrase):
        s = lines[line_i]
        i = s.index(phrase)
        x1 = lx + width_of(s[:i], f)
        return x1, x1 + width_of(phrase, f), ly + line_i * lh + 24

    marks = [
        (span(0, "it's not here"), 2.4, "CRC", "Delivery  ›  Missing package"),
        (span(0, "says delivered"), 3.0, "RC", "Premature delivery scan"),
        (span(2, "cancel Prime"), 3.6, "SIGNAL", "Prime churn risk"),
    ]
    chip_y = 580
    chip_x = lx
    for (x1, x2, uy), st, tag, val in marks:
        k = ease_out(prog(t, st, st + 0.5))
        c.line((x1, uy), (x1 + (x2 - x1) * k, uy), ACCENT, a * k, width=2)
        ka = ease_out(prog(t, st + 0.25, st + 0.8)) * a
        tf, vf = font("mono", 15), font("semi", 20)
        wtag = width_of(tag, tf)
        wv = width_of(val, vf)
        wbox = wtag + wv + 54
        yy = chip_y + (1 - ka) * 10
        c.rrect((chip_x, yy - 22, chip_x + wbox, yy + 22), 22, outline=DIM, a=ka, width=1)
        c.text(tag, (chip_x + 20, yy), tf, ACCENT, ka, anchor="lm")
        c.text(val, (chip_x + 34 + wtag, yy), vf, FG, ka * 0.9, anchor="lm")
        chip_x += wbox + 16

    # the same signals, counted across every conversation
    kc = ease_out(prog(t, 5.4, 6.0)) * a
    c.text("RC  ·  ACROSS ALL CONVERSATIONS THIS WEEK", (lx, 680), font("mono", 13), DIM, kc, anchor="lm")
    rows = [("Premature delivery scan", 48612), ("Refund delay after return", 31207),
            ("Damaged in transit", 19884), ("Address change after dispatch", 12950)]
    for i, (name, n) in enumerate(rows):
        st = 5.6 + i * 0.3
        kr = ease_out(prog(t, st, st + 0.6))
        y = 722 + i * 40
        hi = i == 0
        c.text(name, (lx, y), font("semi", 19), FG if hi else MUTED, a * kr, anchor="lm")
        bx0, bmax = lx + 330, 380
        bw = bmax * n / rows[0][1] * ease_out(prog(t, st, st + 0.9))
        c.rrect((bx0, y - 4, bx0 + max(bw, 1), y + 4), 4, fill=ACCENT if hi else DIM, a=a * kr)
        c.text(f"{int(n * ease_out(prog(t, st, st + 0.9))):,}", (bx0 + bmax + 90, y), font("mono", 16),
               FG if hi else MUTED, a * kr, anchor="rm")


def scene_tools(c, t, dur):
    chapter_mark(c, t, 3, 4, fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1))
    question(c, t, "The answer lives in ten different places.", dur, rise_at=1.3)
    a = body_alpha(t, dur, 1.5)
    if a <= 0:
        return
    cx, cy = W / 2, 540
    names = ["orders", "tracking", "delivery scans", "refunds",
             "returns", "contact history", "SOPs", "station metrics"]
    rx, ry = 430, 190
    tf = font("mono", 16)
    # centre node
    c.rrect((cx - 70, cy - 26, cx + 70, cy + 26), 8, fill=(26, 28, 32), outline=MUTED, a=a, width=1)
    c.text("agent", (cx, cy), font("mono", 18), FG, a)
    order = [0, 4, 2, 6, 1, 5, 3, 7]  # reveal in a scattered order
    for i, n in enumerate(names):
        ang = -math.pi / 2 + i * 2 * math.pi / len(names) + math.pi / len(names)
        dx, dy = math.cos(ang), math.sin(ang)
        nx, ny = cx + rx * dx, cy + ry * dy
        # line from the edge of the centre node to just short of the label
        sx, sy = cx + 92 * dx, cy + 40 * dy
        gx, gy = nx - 14 * dx, ny - 14 * dy
        st = 1.9 + order.index(i) * 0.2
        k = ease_out(prog(t, st, st + 0.45))
        ex, ey = sx + (gx - sx) * k, sy + (gy - sy) * k
        c.line((sx, sy), (ex, ey), DIM, a * k, width=1.2)
        ka = ease_out(prog(t, st + 0.3, st + 0.7)) * a
        anchor = "lm" if dx > 0.25 else "rm" if dx < -0.25 else ("md" if dy < 0 else "ma")
        c.text("mcp · " + n, (nx, ny), tf, MUTED, ka, anchor=anchor)
        # data travelling back to the agent
        pk = prog(t, st + 0.7, st + 1.5)
        if 0 < pk < 1:
            e = ease(pk)
            c.dot((gx + (sx - gx) * e, gy + (sy - gy) * e), 3.5, ACCENT, a)
        if pk >= 1:
            c.dot((sx, sy), 2.5, ACCENT, a * 0.8)

    # what the agent is actually doing
    calls = [
        ('mcp.delivery_scans.find(status="delivered", gps_mismatch=true)', "12,408 scans"),
        ('mcp.station_metrics.query(metric="early_scan_rate")', "3 stations"),
        ('mcp.tracking.timeline(region="affected", weeks=8)', "routing change · wk 6"),
        ('mcp.contact_history.repeats(reason="missing_package")', "+38% repeat"),
        ('mcp.sops.find("delivered not received")', "SOP rev 7"),
    ]
    x0, x1, y0 = 520, 1400, 832
    c.line((x0, y0 - 28), (x1, y0 - 28), DIM, a * 0.6, width=1)
    lf = font("mono", 16)
    shown = [i for i in range(len(calls)) if t >= 2.1 + i * 0.55]
    for row, i in enumerate(shown):
        kl = ease_out(prog(t, 2.1 + i * 0.55, 2.4 + i * 0.55))
        y = y0 + row * 34
        call, res = calls[i]
        c.text("›", (x0, y), lf, ACCENT, a * kl, anchor="lm")
        c.text(call, (x0 + 24, y), lf, MUTED, a * kl, anchor="lm")
        kres = ease_out(prog(t, 2.45 + i * 0.55, 2.75 + i * 0.55))
        c.text(res, (x1, y), lf, FG, a * kres, anchor="rm")


def bezier(p0, p1, p2, p3, n=40):
    pts = []
    for i in range(n + 1):
        u = i / n
        x = (1 - u) ** 3 * p0[0] + 3 * (1 - u) ** 2 * u * p1[0] + 3 * (1 - u) * u ** 2 * p2[0] + u ** 3 * p3[0]
        y = (1 - u) ** 3 * p0[1] + 3 * (1 - u) ** 2 * u * p1[1] + 3 * (1 - u) * u ** 2 * p2[1] + u ** 3 * p3[1]
        pts.append((x, y))
    return pts


def partial(pts, k):
    if k <= 0:
        return []
    n = max(2, int(len(pts) * k))
    return pts[:n]


def scene_subagents(c, t, dur):
    chapter_mark(c, t, 4, 4, fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1))
    question(c, t, "Some questions are too big for one pass.", dur, rise_at=1.2)
    a = body_alpha(t, dur, 1.4)
    if a <= 0:
        return
    ax, ay = 470, 600
    bx, by = 1450, 600
    tf = font("mono", 16)
    # agent node + skill tag
    c.rrect((ax - 70, ay - 26, ax + 70, ay + 26), 8, fill=(26, 28, 32), outline=MUTED, a=a, width=1)
    c.text("agent", (ax, ay), font("mono", 18), FG, a)
    ks = ease_out(prog(t, 1.7, 2.2)) * a
    c.text("skill · root-cause-analysis", (ax, ay + 56), tf, ACCENT, ks)

    ys = [430, 540, 660, 770]
    for i, y in enumerate(ys):
        st = 2.3 + i * 0.12
        k = ease(prog(t, st, st + 1.6))
        mid = (ax + bx) / 2
        p0, p3 = (ax + 80, ay), (bx - 80, by)
        if i == 2:
            # drifts off course, then steering corrects it
            drift = ease(prog(t, st + 0.3, st + 0.9)) * (1 - ease(prog(t, st + 1.1, st + 1.7)))
            pts = bezier(p0, (ax + 240, y), (mid - 120, y), (mid, y))
            pts2 = bezier((mid, y), (mid + 120, y + 150 * drift), (bx - 240, y + 40 * drift), p3)
            path = pts + pts2[1:]
            ksteer = fade(t, st + 0.95, st + 1.2, st + 2.0, st + 2.4)
            c.text("steering", (mid + 150, y + 120 * drift + 34), tf, ACCENT, a * ksteer, anchor="lm")
        else:
            path = bezier(p0, (ax + 240, y), (mid - 120, y), (mid, y)) + \
                bezier((mid, y), (mid + 120, y), (bx - 240, y), p3)[1:]
        seg = partial(path, k)
        c.poly(seg, DIM, a, width=1.3)
        if 0 < k < 1 and seg:
            c.dot(seg[-1], 3.5, ACCENT, a)
        lab = ["subagent · by region & station", "subagent · timeline vs routing",
               "subagent · customer & Prime impact", "subagent · evidence & quotes"][i]
        c.text(lab, (mid, y - 18), tf, MUTED, a * ease_out(prog(t, st + 0.4, st + 0.8)))
    kb = ease_out(prog(t, 3.9, 4.4)) * a
    c.rrect((bx - 80, by - 26, bx + 80, by + 26), 8, fill=(26, 28, 32), outline=ACCENT, a=kb, width=1)
    c.text("synthesis", (bx, by), font("mono", 18), FG, kb)
    kc = ease_out(prog(t, 4.3, 4.8)) * a
    c.text("cross-checked · cited", (bx, by + 56), tf, MUTED, kc)


def scene_system(c, t, dur):
    """Pull back: every piece, connected, as one platform."""
    a_top = fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1)
    k = ease(prog(t, 1.5, 2.3))
    c.text("It took many pieces to make it feel simple.", (W / 2, 540 + (150 - 540) * k),
           font("light", 50), FG, a_top)
    a = body_alpha(t, dur, 1.7)
    if a <= 0:
        return
    hf, lf, sf = font("mono", 13), font("semi", 19), font("mono", 15)
    node_fill = (24, 26, 30)
    cy = 578  # centre of the four-row columns
    cols = [230, 580, 960, 1340, 1690]
    starts = [1.9, 2.5, 3.1, 3.7, 4.3]
    heads = ["INPUTS", "SIGNALS", "AGENT", "REPORT", "LEADERSHIP"]
    ks = [ease_out(prog(t, s, s + 0.6)) * a for s in starts]
    for x, h, kk in zip(cols, heads, ks):
        c.text(h, (x, 385), hf, DIM, kk)

    # inputs: transcripts today, room for more
    inputs = [("Transcripts", True), ("Surveys", False), ("Reviews", False), ("Social", False)]
    for i, (name, live) in enumerate(inputs):
        y = 470 + i * 72
        kk = ks[0] * ease_out(prog(t, starts[0] + i * 0.08, starts[0] + 0.5 + i * 0.08))
        c.rrect((140, y - 24, 320, y + 24), 8, fill=node_fill if live else None,
                outline=MUTED if live else (40, 42, 47), a=kk, width=1)
        c.text(name, (230, y), lf, FG if live else DIM, kk)
    c.text("+ any source", (230, 470 + 4 * 72 - 6), sf, DIM, ks[0] * 0.9)

    # signals
    for i, name in enumerate(["CRC", "RC", "Sentiment", "Churn risk"]):
        y = 470 + i * 72
        kk = ks[1] * ease_out(prog(t, starts[1] + i * 0.08, starts[1] + 0.5 + i * 0.08))
        c.rrect((500, y - 22, 660, y + 22), 22, outline=DIM, a=kk, width=1)
        c.text(name, (580, y), sf, ACCENT if i < 2 else MUTED, kk)

    # agent with its capabilities
    c.rrect((800, cy - 140, 1120, cy + 140), 12, fill=node_fill, outline=MUTED, a=ks[2], width=1)
    c.text("agent", (960, cy - 88), font("mono", 18), FG, ks[2])
    caps = ["skills", "mcp tools", "steering", "subagents"]
    for i, cap in enumerate(caps):
        bx = 960 + (-75 if i % 2 == 0 else 75)
        by = cy + 2 + (i // 2) * 66
        kk = ks[2] * ease_out(prog(t, starts[2] + 0.2 + i * 0.1, starts[2] + 0.7 + i * 0.1))
        c.rrect((bx - 66, by - 24, bx + 66, by + 24), 8, outline=(52, 55, 62), a=kk, width=1)
        c.text(cap, (bx, by), sf, ACCENT, kk)

    # report: a small page
    c.rrect((1285, cy - 80, 1395, cy + 80), 4, fill=PAPER, a=ks[3])
    for j, fr in enumerate([0.8, 1, 1, 0.7, 1, 0.55]):
        ly = cy - 52 + j * 20 + (8 if j > 0 else 0)
        c.rrect((1300, ly - 2, 1300 + 80 * fr, ly + 2), 2,
                fill=INK if j == 0 else (200, 197, 190), a=ks[3], under=PAPER)

    # leadership
    c.rrect((1600, cy - 28, 1780, cy + 28), 8, fill=node_fill, outline=MUTED, a=ks[4], width=1)
    c.text("Decisions", (1690, cy), lf, FG, ks[4])

    # connectors, then a steady flow along them
    gaps = [(336, 484), (676, 795), (1125, 1280), (1400, 1595)]
    for i, (g0, g1) in enumerate(gaps):
        kl = ease_out(prog(t, starts[i + 1] - 0.2, starts[i + 1] + 0.3))
        c.line((g0, cy), (g0 + (g1 - g0) * kl, cy), DIM, a * kl, width=1.3)
        if t > 4.8:
            for j in range(2):
                ph = ((t - 4.8) * 0.55 + j * 0.5 + i * 0.13) % 1
                c.dot((g0 + (g1 - g0) * ph, cy), 3.2, ACCENT, a * math.sin(math.pi * ph))
    # inputs and signals gather into a bracket before each connector
    br = (44, 46, 52)
    for x0, d, kk in ((320, 16, ks[1]), (660, 16, ks[2]), (500, -16, ks[1])):
        c.line((x0 + d, 470), (x0 + d, 470 + 3 * 72), br, a * kk, width=1)
        for i in range(4):
            c.line((x0, 470 + i * 72), (x0 + d, 470 + i * 72), br, a * kk, width=1)


def scene_report(c, t, dur):
    a_top = fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1)
    k = ease(prog(t, 1.7, 2.5))
    y = 505 + (88 - 505) * k
    c.text("Leadership has five minutes.", (W / 2, y), font("light", 44), FG, a_top)
    a2 = fade(t, 0.9, 1.5, dur - 0.7, dur - 0.1)
    c.text("One page is enough.", (W / 2, y + 60), font("light", 44), MUTED, a2)
    ka = body_alpha(t, dur, 2.0)
    if ka <= 0:
        return
    rise = (1 - ease_out(prog(t, 2.0, 3.2))) * 60
    px0, py0 = W / 2 - 330, 205 + rise
    px1, py1 = W / 2 + 330, 965 + rise
    c.rrect((px0, py0, px1, py1), 6, fill=PAPER, a=ka)
    under = mix(BG, PAPER, ka)

    def pt(s, xy, f, col, al=1.0, anchor="lm"):
        c.text(s, xy, f, col, ka * al, anchor=anchor, under=under)

    grey, faint, rule = (110, 112, 118), (157, 160, 168), (222, 219, 212)
    m, mr = px0 + 56, px1 - 56
    pt("CS DEEP RESEARCH  ·  WEEKLY REPORT", (m, py0 + 50), font("mono", 13), (120, 122, 128))
    pt("What customers told us this week", (m, py0 + 92), font("semi", 28), INK)
    pt("Synthesised from 2.8M contacts  ·  8 sources  ·  4 subagents", (m, py0 + 127),
       font("reg", 15), grey)

    findings = [
        ("Early delivery scans drive missing-package contacts.", 0.8),
        ("Refund delays spike after return drop-off.", 0.62),
        ("Address-change contacts down for the third week.", 0.7),
    ]
    yy = py0 + 182
    for i, (s, wfrac) in enumerate(findings):
        ki = ease_out(prog(t, 2.3 + i * 0.6, 2.8 + i * 0.6))
        pt(f"{i + 1}", (m, yy), font("mono", 15), faint, ki)
        pt(s, (m + 28, yy), font("semi", 18), INK, ki)
        c.rrect((m + 28, yy + 22, m + 28 + (mr - m - 28) * wfrac, yy + 28), 3, fill=rule, a=ka * ki, under=PAPER)
        yy += 56

    # chart: export-timeout mentions, last eight weeks, with the release marked
    kc = ease_out(prog(t, 4.4, 4.8))
    cy0, cy1 = py0 + 395, py0 + 490
    pt("MISSING-PACKAGE CONTACTS  ·  LAST 8 WEEKS", (m, py0 + 362), font("mono", 12), grey, kc)
    c.line((m, cy1), (mr, cy1), rule, ka * kc, width=1, under=PAPER)
    vals = [410, 380, 445, 430, 470, 1260, 2390, 3412]
    xs = [m + 10 + i * (mr - m - 90) / 7 for i in range(8)]
    ys = [cy1 - 8 - (v / 3412) * (cy1 - cy0 - 12) for v in vals]
    kd = prog(t, 4.6, 5.8)
    rx = xs[6] - 0.5 * (xs[6] - xs[5])
    c.line((rx, cy0 - 6), (rx, cy1), (205, 202, 195), ka * kc, width=1, under=PAPER)
    pt("routing change", (rx - 8, cy0 + 2), font("mono", 11), grey, kc, anchor="rm")
    pts = []
    for i in range(8):
        f_i = clamp(kd * 7 - i + 1)
        if f_i <= 0:
            break
        if i == 0:
            pts.append((xs[0], ys[0]))
        else:
            pts.append((xs[i - 1] + (xs[i] - xs[i - 1]) * f_i, ys[i - 1] + (ys[i] - ys[i - 1]) * f_i))
    c.poly(pts, (90, 104, 160), ka * kc, width=2, under=PAPER)
    if kd >= 1:
        c.dot((xs[-1], ys[-1]), 4, (90, 104, 160), ka, under=PAPER)
        pt("48.6k", (xs[-1] + 14, ys[-1]), font("mono", 14), INK, ease_out(prog(t, 5.8, 6.1)))

    # evidence, traceable back to the conversations
    ke = ease_out(prog(t, 6.6, 7.1))
    ey = py0 + 535
    c.line((m, ey - 8), (m, ey + 56), (90, 104, 160), ka * ke, width=2, under=PAPER)
    pt("EVIDENCE", (m + 18, ey), font("mono", 12), grey, ke)
    pt("“It says delivered, but it's not here. Third time this month.”",
       (m + 18, ey + 26), font("italic", 17), INK, ke)
    pt("+ 2,140 similar contacts  ·  3 delivery stations  ·  view sources ›",
       (m + 18, ey + 52), font("mono", 12), grey, ke)

    kr = ease_out(prog(t, 8.0, 8.6))
    ry = py0 + 630
    c.rrect((m, ry, mr, ry + 72), 6, fill=(232, 236, 250), a=ka * kr, under=PAPER)
    pt("RECOMMENDATION", (m + 22, ry + 23), font("mono", 12), (90, 104, 160), kr)
    pt("Add photo-on-delivery checks at the 3 affected stations.", (m + 22, ry + 49), font("semi", 19), INK, kr)


def scene_decision(c, t, dur):
    question(c, t, "Then, a decision gets made.", dur, rise_at=1.3)
    a = body_alpha(t, dur, 1.5)
    if a <= 0:
        return
    x0, x1, top = 600, 1320, 300
    rowh = 78
    c.rrect((x0, top, x1, top + 90 + 4 * rowh), 12, fill=(22, 24, 28), outline=(40, 42, 47), a=a, width=1)
    c.text("Q4 PRIORITIES", (x0 + 48, top + 42), font("mono", 13), DIM, a, anchor="lm")
    items = ["Peak season staffing", "Returns self-service", "Locker network expansion", "Delivery scan accuracy"]
    final = [1, 2, 3, 0]
    km = ease(prog(t, 2.4, 3.5))
    for slot in range(4):
        y = top + 100 + slot * rowh
        c.text(f"{slot + 1:02d}", (x0 + 48, y), font("mono", 16), DIM, a, anchor="lm")
        if slot < 3:
            c.line((x0 + 48, y + rowh / 2), (x1 - 48, y + rowh / 2), (34, 36, 41), a, width=1)
    for i, name in enumerate(items):
        pos = i + (final[i] - i) * km
        y = top + 100 + pos * rowh
        hi = i == 3
        col = mix(MUTED, FG, km) if hi else mix(FG, MUTED, km * 0.6)
        c.text(name, (x0 + 110, y), font("semi", 22), col, a, anchor="lm")
        if hi:
            kt = ease_out(prog(t, 3.5, 4.1)) * a
            c.line((x0 + 1, y - 22), (x0 + 1, y + 22), ACCENT, kt, width=3)
            c.text("informed by CS Deep Research", (x1 - 48, y), font("mono", 13), ACCENT, kt, anchor="rm")


def scene_close(c, t, dur):
    a1 = fade(t, 0.4, 1.6, 4.4, 5.2)
    c.text("These were all hard problems, once.", (W / 2, 540), font("light", 58), FG, a1)
    a2 = fade(t, 5.6, 6.8, dur - 0.6, dur)
    c.text("CS Deep Research", (W / 2, 540), font("semi", 54), FG, a2)


SCENES = [
    (scene_open, 5.0),
    (scene_transcripts, 7.0),
    (scene_signals, 12.0),
    (scene_tools, 10.5),
    (scene_subagents, 9.5),
    (scene_system, 12.0),
    (scene_report, 15.0),
    (scene_decision, 8.5),
    (scene_close, 9.5),
]
TOTAL = sum(d for _, d in SCENES)


def render_frame(gt, bg):
    img = bg.copy()
    c = Canvas(img)
    acc = 0.0
    for fn, d in SCENES:
        if acc <= gt < acc + d:
            fn(c, gt - acc, d)
            break
        acc += d
    return img.reduce(S)


def main():
    mode = sys.argv[1]
    bg = make_background()
    if mode == "stills":
        for gt in [float(x) for x in sys.argv[2:]]:
            render_frame(gt, bg).save(f"still_{gt:05.1f}.png")
        return
    ffmpeg = sys.argv[2]
    out = sys.argv[3] if len(sys.argv) > 3 else "cs-deep-research-teaser.mp4"
    proc = subprocess.Popen(
        [ffmpeg, "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24",
         "-s", f"{W}x{H}", "-r", str(FPS), "-i", "-",
         "-c:v", "libx264", "-preset", "slow", "-crf", "17", "-pix_fmt", "yuv420p",
         "-movflags", "+faststart", out],
        stdin=subprocess.PIPE)
    n = int(TOTAL * FPS)
    for i in range(n):
        proc.stdin.write(render_frame(i / FPS, bg).tobytes())
        if i % 150 == 0:
            print(f"{i}/{n}", flush=True)
    proc.stdin.close()
    proc.wait()
    print("done", out, f"{TOTAL:.1f}s")


if __name__ == "__main__":
    main()
