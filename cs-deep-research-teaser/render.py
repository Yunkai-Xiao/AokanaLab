"""CS Deep Research — teaser. Renders frames with Pillow, encodes with ffmpeg.

Usage:
  python render.py stills <t> [<t> ...]      # write preview PNGs at the given seconds
  python render.py video <ffmpeg> [out.mp4]  # render the full silent MP4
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
AMBER = (226, 168, 92)   # used only for the subagent that goes off course
PAPER = (243, 241, 236)
INK = (28, 29, 32)
NODE = (26, 28, 32)

# hero gradient: cool to warm, with a light sweep on top
HERO_STOPS = [(0.0, (150, 178, 255)), (0.5, (214, 200, 255)), (1.0, (255, 210, 190))]
GLOW = np.array([36, 47, 118], np.float32)

FONT_DIR = "C:/Windows/Fonts/"
_fonts = {}


def font(name, size):
    key = (name, size)
    if key not in _fonts:
        file = {"light": "segoeuil.ttf", "semi": "segoeuisl.ttf", "reg": "segoeui.ttf",
                "sb": "seguisb.ttf", "bold": "segoeuib.ttf", "italic": "segoeuii.ttf",
                "mono": "CascadiaMono.ttf"}[name]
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
        self.zoom = 1.0   # slow camera push-in, applied when the frame is downsampled
        self.glow = 0.0   # additive bloom behind hero moments
        self.later = []   # draws deferred to the end of the frame (headlines stay on top)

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

    def hero(self, s, xy, f, a, sweep):
        """Gradient-filled text with a moving band of light (sweep 0→1 crosses the word)."""
        if a <= 0.004:
            return
        cx, cy = xy[0] * S, xy[1] * S
        x0, y0, x1, y1 = self.d.textbbox((cx, cy), s, font=f, anchor="mm")
        x0, y0, x1, y1 = int(x0) - 2, int(y0) - 2, int(x1) + 2, int(y1) + 2
        w, h = x1 - x0, y1 - y0
        mask = Image.new("L", (w, h), 0)
        ImageDraw.Draw(mask).text((cx - x0, cy - y0), s, font=f, fill=255, anchor="mm")
        u = np.linspace(0, 1, w, dtype=np.float32)
        rgb = np.zeros((w, 3), np.float32)
        for (p0, c0), (p1, c1) in zip(HERO_STOPS, HERO_STOPS[1:]):
            m = (u >= p0) & (u <= p1)
            k = ((u[m] - p0) / (p1 - p0))[:, None]
            rgb[m] = np.array(c0) * (1 - k) + np.array(c1) * k
        band = np.exp(-(((u - (-0.25 + 1.5 * sweep)) / 0.07) ** 2))[:, None]
        rgb = rgb + (255 - rgb) * band * 0.85
        fill = Image.fromarray(np.repeat(rgb[None, :, :], h, 0).astype(np.uint8), "RGB")
        alpha = mask.point(lambda v: int(v * clamp(a)))
        self.img.paste(fill, (x0, y0), alpha)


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


def make_glow():
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    g = np.exp(-(((xx - W / 2) / 560) ** 2 + ((yy - H / 2) / 230) ** 2))
    return g[..., None] * GLOW[None, None, :]


# ---------- shared pieces ----------

def headline(c, t, dur, parts, rise_at=1.4, y_top=140, big=68, small=42):
    """Big semibold line, centred, then it shrinks and rises to become the section title.
    parts: [(text, colour), ...] drawn as one line — Apple-style two-tone."""
    a = fade(t, 0.1, 0.9, dur - 0.7, dur - 0.1)
    if a <= 0:
        return
    k = ease(prog(t, rise_at, rise_at + 0.9))
    f = font("sb", int(round(big + (small - big) * k)))
    y = 540 + (y_top - 540) * k + (1 - ease_out(prog(t, 0.1, 1.2))) * 14
    total = sum(width_of(s, f) for s, _ in parts)

    def draw():
        x = W / 2 - total / 2
        for s, col in parts:
            c.text(s, (x, y), f, col, a, anchor="lm")
            x += width_of(s, f)
    c.later.append(draw)


def body_alpha(t, dur, start):
    return fade(t, start, start + 0.8, dur - 0.7, dur - 0.1)


STEPS = ["Plan", "Query", "Analyze", "Report"]


def steps_bar(c, t, dur, active, fade_in=False, fade_out=False):
    """The 'How it works' bar. It persists across the four workflow scenes; the underline
    slides from the previous step to the active one."""
    a = 1.0
    if fade_in:
        a *= ease(prog(t, 0.1, 0.9))
    if fade_out:
        a *= 1 - ease(prog(t, dur - 0.7, dur - 0.1))
    f = font("sb", 24)
    gap = 84
    widths = [width_of(s, f) for s in STEPS]
    x = W / 2 - (sum(widths) + gap * (len(STEPS) - 1)) / 2
    xs = []
    for s, w in zip(STEPS, widths):
        xs.append((x, w))
        x += w + gap
    c.text("HOW IT WORKS", (W / 2, 52), font("mono", 13), DIM, a)
    for i, (s, (x, w)) in enumerate(zip(STEPS, xs)):
        col = FG if i == active else (MUTED if i < active else DIM)
        c.text(s, (x, 96), f, col, a, anchor="lm")
        if i < len(STEPS) - 1:
            c.dot((x + w + gap / 2, 97), 2, DIM, a)
    k = ease(prog(t, 0.2, 0.9))
    prev = max(active - 1, 0)
    (px, pw), (ax_, aw) = xs[prev], xs[active]
    ux = px + (ax_ - px) * k
    uw = pw + (aw - pw) * k
    if active == 0:
        ux, uw = ax_ + aw / 2 * (1 - k), aw * k
    c.line((ux, 122), (ux + uw, 122), ACCENT, a, width=2)


def check(c, xy, a, done):
    x, y = xy
    if done <= 0:
        c.rrect((x - 9, y - 9, x + 9, y + 9), 9, outline=DIM, a=a, width=1.2)
        return
    c.dot((x, y), 9.5, ACCENT, a * done)
    c.poly([(x - 4.5, y + 0.5), (x - 1.2, y + 4), (x + 5, y - 3.5)], BG, a, width=2, under=BG)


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


# ---------- act one: the problem ----------

def scene_open(c, t, dur):
    a1 = fade(t, 0.3, 1.3, dur - 0.9, dur - 0.1)
    a2 = fade(t, 1.2, 2.2, dur - 0.9, dur - 0.1)
    dy = (1 - ease_out(prog(t, 0.3, 2.0))) * 14
    f = font("sb", 72)
    c.text("Every day, millions of customers", (W / 2, 495 + dy), f, FG, a1)
    c.text("tell us what went wrong.", (W / 2, 590 + dy), f, FG, a2)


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
    headline(c, t, dur, [("No one can read them all.", FG)])
    a = body_alpha(t, dur, 1.6)
    if a <= 0:
        return
    rnd = random.Random(7)
    f = font("mono", 15)
    top, bot = 250, 960
    cols, colw = 4, 400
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
    k = ease_out(prog(t, 1.8, dur - 0.8))
    c.text("contacts transcribed", (W - 96, 1000), font("mono", 15), DIM, a, anchor="rm")
    c.text(f"{int(2847193 * k):,}", (W - 96, 972), font("mono", 22), FG, a * 0.9, anchor="rm")


def scene_signals(c, t, dur):
    headline(c, t, dur, [("What they say ", MUTED), ("isn't always what they mean.", FG)])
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
    chip_y, chip_x = 580, lx
    for (x1, x2, uy), st, tag, val in marks:
        k = ease_out(prog(t, st, st + 0.5))
        c.line((x1, uy), (x1 + (x2 - x1) * k, uy), ACCENT, a * k, width=2)
        ka = ease_out(prog(t, st + 0.25, st + 0.8)) * a
        tf, vf = font("mono", 15), font("semi", 20)
        wtag, wv = width_of(tag, tf), width_of(val, vf)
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
        grow = ease_out(prog(t, st, st + 0.9))
        c.rrect((bx0, y - 4, bx0 + max(bmax * n / rows[0][1] * grow, 1), y + 4), 4,
                fill=ACCENT if hi else DIM, a=a * kr)
        c.text(f"{int(n * grow):,}", (bx0 + bmax + 90, y), font("mono", 16),
               FG if hi else MUTED, a * kr, anchor="rm")


# ---------- act two: introducing ----------

def scene_intro(c, t, dur):
    out = 1 - ease(prog(t, dur - 0.9, dur - 0.1))
    c.text("Introducing", (W / 2, 438), font("light", 34), MUTED, ease(prog(t, 1.0, 1.9)) * out)
    ka = ease_out(prog(t, 2.6, 3.3)) * out
    rise = (1 - ease_out(prog(t, 2.6, 3.8))) * 16
    c.hero("CS Deep Research", (W / 2, 540 + rise), font("sb", 124), ka, ease(prog(t, 2.9, 4.4)))
    c.glow = (ease_out(prog(t, 2.5, 3.1)) * (1 - 0.55 * ease(prog(t, 3.1, 5.0)))) * out
    c.text("An AI research agent for every customer conversation.", (W / 2, 660),
           font("light", 34), MUTED, ease(prog(t, 4.4, 5.3)) * out)


def scene_system(c, t, dur):
    """The whole platform, connected."""
    headline(c, t, dur, [("It took many pieces to make it feel simple.", FG)], rise_at=1.5)
    a = body_alpha(t, dur, 1.7)
    if a <= 0:
        return
    hf, lf, sf = font("mono", 13), font("semi", 19), font("mono", 15)
    cy = 578
    cols = [230, 580, 960, 1340, 1690]
    starts = [1.9, 2.5, 3.1, 3.7, 4.3]
    heads = ["INPUTS", "SIGNALS", "AGENT", "REPORT", "LEADERSHIP"]
    ks = [ease_out(prog(t, s, s + 0.6)) * a for s in starts]
    for x, h, kk in zip(cols, heads, ks):
        c.text(h, (x, 385), hf, DIM, kk)

    inputs = [("Transcripts", True), ("Surveys", False), ("Reviews", False), ("Social", False)]
    for i, (name, live) in enumerate(inputs):
        y = 470 + i * 72
        kk = ks[0] * ease_out(prog(t, starts[0] + i * 0.08, starts[0] + 0.5 + i * 0.08))
        c.rrect((140, y - 24, 320, y + 24), 8, fill=NODE if live else None,
                outline=MUTED if live else (40, 42, 47), a=kk, width=1)
        c.text(name, (230, y), lf, FG if live else DIM, kk)
    c.text("+ any source", (230, 470 + 4 * 72 - 6), sf, DIM, ks[0] * 0.9)

    for i, name in enumerate(["CRC", "RC", "Sentiment", "Churn risk"]):
        y = 470 + i * 72
        kk = ks[1] * ease_out(prog(t, starts[1] + i * 0.08, starts[1] + 0.5 + i * 0.08))
        c.rrect((500, y - 22, 660, y + 22), 22, outline=DIM, a=kk, width=1)
        c.text(name, (580, y), sf, ACCENT if i < 2 else MUTED, kk)

    c.rrect((800, cy - 140, 1120, cy + 140), 12, fill=NODE, outline=MUTED, a=ks[2], width=1)
    c.text("agent", (960, cy - 88), font("mono", 18), FG, ks[2])
    for i, cap in enumerate(["skills", "mcp tools", "steering", "subagents"]):
        bx = 960 + (-75 if i % 2 == 0 else 75)
        by = cy + 2 + (i // 2) * 66
        kk = ks[2] * ease_out(prog(t, starts[2] + 0.2 + i * 0.1, starts[2] + 0.7 + i * 0.1))
        c.rrect((bx - 66, by - 24, bx + 66, by + 24), 8, outline=(52, 55, 62), a=kk, width=1)
        c.text(cap, (bx, by), sf, ACCENT, kk)

    c.rrect((1285, cy - 80, 1395, cy + 80), 4, fill=PAPER, a=ks[3])
    for j, fr in enumerate([0.8, 1, 1, 0.7, 1, 0.55]):
        ly = cy - 52 + j * 20 + (8 if j > 0 else 0)
        c.rrect((1300, ly - 2, 1300 + 80 * fr, ly + 2), 2,
                fill=INK if j == 0 else (200, 197, 190), a=ks[3], under=mix(BG, PAPER, ks[3]))

    c.rrect((1600, cy - 28, 1780, cy + 28), 8, fill=NODE, outline=MUTED, a=ks[4], width=1)
    c.text("Decisions", (1690, cy), lf, FG, ks[4])

    gaps = [(336, 484), (676, 795), (1125, 1280), (1400, 1595)]
    for i, (g0, g1) in enumerate(gaps):
        kl = ease_out(prog(t, starts[i + 1] - 0.2, starts[i + 1] + 0.3))
        c.line((g0, cy), (g0 + (g1 - g0) * kl, cy), DIM, a * kl, width=1.3)
        if t > 4.8:
            for j in range(2):
                ph = ((t - 4.8) * 0.55 + j * 0.5 + i * 0.13) % 1
                c.dot((g0 + (g1 - g0) * ph, cy), 3.2, ACCENT, a * math.sin(math.pi * ph))
    br = (44, 46, 52)
    for x0, d, kk in ((320, 16, ks[1]), (660, 16, ks[2]), (500, -16, ks[1])):
        c.line((x0 + d, 470), (x0 + d, 470 + 3 * 72), br, a * kk, width=1)
        for i in range(4):
            c.line((x0, 470 + i * 72), (x0 + d, 470 + i * 72), br, a * kk, width=1)


# ---------- act three: how it works ----------

PLAN = [
    "Size the trend by region and delivery station",
    "Pull delivery scans with a GPS mismatch",
    "Line it up against routing changes",
    "Measure repeat contacts and Prime impact",
    "Collect representative customer quotes",
]
QUERIES = [
    ('mcp.contact_history.trend(reason="missing", by="station")', "+212% at 3 stations"),
    ('mcp.delivery_scans.find(status="delivered", gps_mismatch=true)', "12,408 scans"),
    ('mcp.tracking.timeline(region="affected", weeks=8)', "routing change · wk 6"),
    ('mcp.contact_history.repeats(reason="missing")', "+38% · 6.1k Prime"),
    ('mcp.transcripts.search("delivered but not here")', "2,140 contacts"),
]


def scene_plan(c, t, dur):
    steps_bar(c, t, dur, 0, fade_in=True)
    headline(c, t, dur, [("First, ", MUTED), ("it makes a plan.", FG)], y_top=196, small=40)
    a = body_alpha(t, dur, 2.0)
    if a <= 0:
        return
    x0, x1, y0, y1 = 500, 1420, 262, 900
    c.rrect((x0, y0, x1, y1), 14, fill=(20, 22, 26), outline=(40, 42, 47), a=a, width=1)
    m, mr = x0 + 52, x1 - 52
    c.text("RESEARCH PLAN", (m, y0 + 46), font("mono", 13), DIM, a, anchor="lm")
    c.text("skill · root-cause-analysis", (mr, y0 + 46), font("mono", 14), ACCENT,
           a * ease_out(prog(t, 1.9, 2.4)), anchor="rm")
    c.text("QUESTION", (m, y0 + 98), font("mono", 12), DIM, a, anchor="lm")
    q = "Why are missing-package contacts rising?"
    kq = prog(t, 2.0, 3.0)
    c.text(q[: int(len(q) * kq)], (m, y0 + 138), font("sb", 28), FG, a, anchor="lm")
    c.line((m, y0 + 186), (mr, y0 + 186), (40, 42, 47), a, width=1)
    for i, s in enumerate(PLAN):
        st = 3.3 + i * 0.5
        ki = ease_out(prog(t, st, st + 0.5)) * a
        y = y0 + 236 + i * 74 + (1 - ki) * 8
        c.text(f"{i + 1:02d}", (m, y), font("mono", 16), DIM, ki, anchor="lm")
        c.text(s, (m + 52, y), font("semi", 22), FG, ki, anchor="lm")
        check(c, (mr - 9, y), ki, 0)


def scene_query(c, t, dur):
    steps_bar(c, t, dur, 1)
    headline(c, t, dur, [("Next, ", MUTED), ("it finds the evidence.", FG)], y_top=196, small=40)
    a = body_alpha(t, dur, 1.5)
    if a <= 0:
        return
    lf, qf, rf = font("semi", 20), font("mono", 15), font("mono", 16)
    for i, (s, (call, res)) in enumerate(zip(PLAN, QUERIES)):
        y = 330 + i * 104
        st = 1.9 + i * 0.85
        done = ease_out(prog(t, st + 1.1, st + 1.4))
        check(c, (172, y), a, done)
        c.text(s, (200, y), lf, mix(MUTED, FG, done), a, anchor="lm")
        kl = ease_out(prog(t, st, st + 0.3))
        c.line((690, y), (690 + 90 * kl, y), DIM, a * kl, width=1.2)
        kc = ease_out(prog(t, st + 0.2, st + 0.5)) * a
        c.text(call, (800, y), qf, MUTED, kc, anchor="lm")
        run = prog(t, st + 0.4, st + 1.1)
        if 0 < run < 1:
            wcall = width_of(call, qf)
            c.line((800, y + 20), (800 + wcall * ease(run), y + 20), ACCENT, a * 0.8, width=1.5)
        kr = ease_out(prog(t, st + 1.1, st + 1.5)) * a
        c.text(res, (1780, y), rf, FG, kr, anchor="rm")
    c.text("8 sources  ·  23 queries  ·  41 seconds", (W / 2, 900), font("mono", 15), DIM,
           a * ease_out(prog(t, 6.6, 7.2)))


def scene_analyze(c, t, dur):
    steps_bar(c, t, dur, 2)
    headline(c, t, dur, [("Then, ", MUTED), ("it splits the work and stays on course.", FG)], y_top=196, small=40)
    a = body_alpha(t, dur, 1.5)
    if a <= 0:
        return
    ax, ay = 450, 590
    bx, by = 1470, 590
    tf = font("mono", 16)
    c.text("23 query results", (ax, ay - 56), font("mono", 13), DIM, a)
    c.rrect((ax - 70, ay - 26, ax + 70, ay + 26), 8, fill=NODE, outline=MUTED, a=a, width=1)
    c.text("agent", (ax, ay), font("mono", 18), FG, a)

    ys = [410, 530, 650, 770]
    labels = ["by region & station", "timeline vs routing", "customer & Prime impact", "evidence & quotes"]
    mid = (ax + bx) / 2
    p0, p3 = (ax + 80, ay), (bx - 90, by)
    for i, y in enumerate(ys):
        st = 1.9 + i * 0.15
        k = ease(prog(t, st, st + 2.2))
        col, head = DIM, ACCENT
        if i == 2:
            # Goes wrong on purpose: heads off scope, sits there long enough to read, then steering
            # bends it back.  d = 1 is fully off course, d = 0 is back on the right path.
            wx, wy = 1190, 845
            d = 1 - ease(prog(t, st + 4.6, st + 5.8))
            end_pt = (p3[0] + (wx - p3[0]) * d, p3[1] + (wy - p3[1]) * d)
            c2 = (bx - 240 + (wx - 160 - (bx - 240)) * d, y + (wy - y) * d)
            pts2 = bezier((mid, y), (mid + 120, y + 60 * d), c2, end_pt)
            path = bezier(p0, (ax + 240, y), (mid - 120, y), (mid, y)) + pts2[1:]
            # amber while off course; the moment steering takes over it turns blue, then bends back
            wrong = clamp((k - 0.5) * 3) * (1 - ease(prog(t, st + 4.4, st + 4.8)))
            settle = ease(prog(t, st + 5.8, st + 7.0))
            col = mix(mix(ACCENT, DIM, settle), AMBER, wrong)
            head = mix(ACCENT, AMBER, wrong)
            if k >= 1 and d > 0.02:
                c.dot(end_pt, 4 + 1.5 * math.sin(t * 6), mix(ACCENT, AMBER, 1 - ease(prog(t, st + 4.4, st + 4.8))), a * d)
            c.text("drifting into returns policy", (wx + 18, wy), font("mono", 15), AMBER,
                   a * fade(t, st + 1.6, st + 2.2, st + 4.6, st + 5.0), anchor="lm")
            # steering: a pill below the detour with a leader to the point of greatest deviation
            label = "steering · back to scope"
            tw = width_of(label, tf)
            kp = fade(t, st + 4.2, st + 4.6, st + 6.4, st + 7.0) * a
            lx, ly = max(pts2, key=lambda p: p[1])
            c.line((lx, ly + 10), (wx, 900), ACCENT, kp * 0.6 * (1 - ease(prog(t, st + 5.8, st + 6.4))), width=1)
            c.rrect((wx - tw / 2 - 16, 900, wx + tw / 2 + 16, 940), 20, fill=NODE, outline=ACCENT, a=kp, width=1)
            c.text(label, (wx, 920), tf, ACCENT, kp)
        else:
            path = bezier(p0, (ax + 240, y), (mid - 120, y), (mid, y)) + \
                bezier((mid, y), (mid + 120, y), (bx - 240, y), p3)[1:]
        seg = partial(path, k)
        c.poly(seg, col, a, width=1.6 if i == 2 else 1.3)
        if 0 < k < 1 and seg:
            c.dot(seg[-1], 3.5, head, a)
        lab_x = mid - 70 if i == 3 else mid  # keeps the steering leader line clear of this label
        c.text("subagent · " + labels[i], (lab_x, y - 20), tf, MUTED, a * ease_out(prog(t, st + 0.4, st + 0.8)))
    # synthesis waits until the drifted subagent is back on course
    kb = ease_out(prog(t, 8.2, 8.7)) * a
    c.rrect((bx - 90, by - 26, bx + 90, by + 26), 8, fill=NODE, outline=ACCENT, a=kb, width=1)
    c.text("synthesis", (bx, by), font("mono", 18), FG, kb)
    c.text("cross-checked · cited", (bx, by + 56), tf, MUTED, ease_out(prog(t, 8.7, 9.2)) * a)


def scene_report(c, t, dur):
    steps_bar(c, t, dur, 3, fade_out=True)
    headline(c, t, dur, [("Leadership has five minutes. One page is enough.", FG)],
             rise_at=1.6, y_top=172, big=60, small=34)
    ka = body_alpha(t, dur, 2.2)
    if ka <= 0:
        return
    rise = (1 - ease_out(prog(t, 2.0, 3.2))) * 60
    px0, py0 = W / 2 - 330, 222 + rise
    px1, py1 = W / 2 + 330, 982 + rise
    c.rrect((px0, py0, px1, py1), 6, fill=PAPER, a=ka)

    def pc(col, al=1.0):
        """Colour of an element on the paper, faded together with the paper itself."""
        return mix(BG, mix(PAPER, col, al), ka)

    def pt(s, xy, f, col, al=1.0, anchor="lm"):
        c.text(s, xy, f, pc(col, al), 1.0, anchor=anchor)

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
        c.rrect((m + 28, yy + 22, m + 28 + (mr - m - 28) * wfrac, yy + 28), 3, fill=pc(rule, ki), a=1.0)
        yy += 56

    kc = ease_out(prog(t, 4.4, 4.8))
    cy0, cy1 = py0 + 395, py0 + 490
    pt("MISSING-PACKAGE CONTACTS  ·  LAST 8 WEEKS", (m, py0 + 362), font("mono", 12), grey, kc)
    c.line((m, cy1), (mr, cy1), pc(rule, kc), 1.0, width=1)
    vals = [410, 380, 445, 430, 470, 1260, 2390, 3412]
    xs = [m + 10 + i * (mr - m - 90) / 7 for i in range(8)]
    ys = [cy1 - 8 - (v / 3412) * (cy1 - cy0 - 12) for v in vals]
    kd = prog(t, 4.6, 5.8)
    rx = xs[6] - 0.5 * (xs[6] - xs[5])
    c.line((rx, cy0 - 6), (rx, cy1), pc((205, 202, 195), kc), 1.0, width=1)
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
    c.poly(pts, pc((90, 104, 160), kc), 1.0, width=2)
    if kd >= 1:
        c.dot((xs[-1], ys[-1]), 4, pc((90, 104, 160)), 1.0)
        pt("48.6k", (xs[-1] + 14, ys[-1]), font("mono", 14), INK, ease_out(prog(t, 5.8, 6.1)))

    ke = ease_out(prog(t, 6.6, 7.1))
    ey = py0 + 535
    c.line((m, ey - 8), (m, ey + 56), pc((90, 104, 160), ke), 1.0, width=2)
    pt("EVIDENCE", (m + 18, ey), font("mono", 12), grey, ke)
    pt("\u201cIt says delivered, but it's not here. Third time this month.\u201d",
       (m + 18, ey + 26), font("italic", 17), INK, ke)
    pt("+ 2,140 similar contacts  ·  3 delivery stations  ·  view sources \u203a",
       (m + 18, ey + 52), font("mono", 12), grey, ke)

    kr = ease_out(prog(t, 8.0, 8.6))
    ry = py0 + 630
    c.rrect((m, ry, mr, ry + 72), 6, fill=pc((232, 236, 250), kr), a=1.0)
    pt("RECOMMENDATION", (m + 22, ry + 23), font("mono", 12), (90, 104, 160), kr)
    pt("Add photo-on-delivery checks at the 3 affected stations.", (m + 22, ry + 49), font("semi", 19), INK, kr)


# ---------- act four: the decision, and the close ----------

def scene_decision(c, t, dur):
    headline(c, t, dur, [("And then, ", MUTED), ("a decision gets made.", FG)], rise_at=1.3)
    a = body_alpha(t, dur, 2.0)
    if a <= 0:
        return
    x0, x1, top = 600, 1320, 300
    rowh = 78
    c.rrect((x0, top, x1, top + 90 + 4 * rowh), 12, fill=(22, 24, 28), outline=(40, 42, 47), a=a, width=1)
    c.text("Q4 PRIORITIES", (x0 + 48, top + 42), font("mono", 13), DIM, a, anchor="lm")
    items = ["Peak season staffing", "Returns self-service", "Locker network expansion", "Delivery scan accuracy"]
    final = [1, 2, 3, 0]
    km = ease(prog(t, 2.9, 4.0))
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
            kt = ease_out(prog(t, 4.0, 4.6)) * a
            c.line((x0 + 1, y - 22), (x0 + 1, y + 22), ACCENT, kt, width=3)
            c.text("informed by CS Deep Research", (x1 - 48, y), font("mono", 13), ACCENT, kt, anchor="rm")


def scene_close(c, t, dur):
    a1 = fade(t, 0.4, 1.6, 4.4, 5.2)
    c.text("These were all hard problems, once.", (W / 2, 540), font("light", 60), FG, a1)
    out = 1 - ease(prog(t, dur - 1.2, dur - 0.1))
    ka = ease_out(prog(t, 5.6, 6.4)) * out
    rise = (1 - ease_out(prog(t, 5.6, 6.8))) * 14
    c.hero("CS Deep Research", (W / 2, 520 + rise), font("sb", 108), ka, ease(prog(t, 5.9, 7.4)))
    c.glow = ease_out(prog(t, 5.5, 6.2)) * (1 - 0.5 * ease(prog(t, 6.2, 8.0))) * out
    c.text("Every conversation, understood.", (W / 2, 628), font("light", 32), MUTED,
           ease(prog(t, 7.2, 8.1)) * out)


SCENES = [
    (scene_open, 6.0),
    (scene_transcripts, 7.0),
    (scene_signals, 11.5),
    (scene_intro, 8.5),
    (scene_system, 11.5),
    (scene_plan, 9.5),
    (scene_query, 10.5),
    (scene_analyze, 13.0),
    (scene_report, 14.5),
    (scene_decision, 8.5),
    (scene_close, 11.0),
]
TOTAL = sum(d for _, d in SCENES)

# every scene pushes in slowly; the hero reveals push a little further
PUSH = {scene_intro: 0.04, scene_close: 0.04}


# the four "How it works" scenes share one continuous push, so the steps bar never jumps at a cut
WORKFLOW = [scene_plan, scene_query, scene_analyze, scene_report]
_starts = {}
_acc = 0.0
for _fn, _d in SCENES:
    _starts[_fn] = _acc
    _acc += _d
WF_START = _starts[WORKFLOW[0]]
WF_DUR = _starts[WORKFLOW[-1]] + dict(SCENES)[WORKFLOW[-1]] - WF_START


def render_frame(gt, bg, glow):
    img = bg.copy()
    c = Canvas(img)
    for fn, d in SCENES:
        start = _starts[fn]
        if start <= gt < start + d:
            t = gt - start
            fn(c, t, d)
            for draw in c.later:
                draw()
            if fn in WORKFLOW:
                c.zoom = 1 + 0.035 * ((gt - WF_START) / WF_DUR)
            else:
                c.zoom = 1 + PUSH.get(fn, 0.025) * ease(t / d)
            break
    if c.zoom > 1.0005:
        cw, ch = W * S / c.zoom, H * S / c.zoom
        box = ((W * S - cw) / 2, (H * S - ch) / 2, (W * S + cw) / 2, (H * S + ch) / 2)
        out = img.resize((W, H), Image.LANCZOS, box=box)
    else:
        out = img.reduce(S)
    if c.glow > 0.003:
        arr = np.asarray(out, np.float32) + glow * c.glow
        out = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")
    return out


def main():
    mode = sys.argv[1]
    bg, glow = make_background(), make_glow()
    if mode == "stills":
        for gt in [float(x) for x in sys.argv[2:]]:
            render_frame(gt, bg, glow).save(f"still_{gt:05.1f}.png")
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
        proc.stdin.write(render_frame(i / FPS, bg, glow).tobytes())
        if i % 300 == 0:
            print(f"{i}/{n}", flush=True)
    proc.stdin.close()
    proc.wait()
    print("done", out, f"{TOTAL:.1f}s")


if __name__ == "__main__":
    main()
