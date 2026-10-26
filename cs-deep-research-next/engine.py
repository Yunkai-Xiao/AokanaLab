"""Shared drawing engine: canvas with real alpha, easing, text with outlines, UI props.

Coordinates are in 1920x1080 units; everything is drawn at S x supersampling.
"""
import math
import random

import numpy as np
from PIL import Image, ImageDraw, ImageFont

W, H, S, FPS = 1920, 1080, 2, 30
BPM = 120
BEAT = 60 / BPM

NAVY = (24, 32, 66)
WHITE = (255, 255, 255)
PAPER = (255, 253, 247)
PINK = (255, 110, 165)
YELLOW = (255, 208, 76)
MINT = (82, 222, 178)
CYAN = (96, 222, 255)
AMBER = (255, 166, 52)
RED = (232, 72, 84)
GREEN = (60, 200, 120)

FONT_DIR = "C:/Windows/Fonts/"
_fonts = {}


def font(name, size):
    size = max(2, int(size))
    key = (name, size)
    if key not in _fonts:
        file = {"title": "seguibli.ttf", "bold": "segoeuib.ttf", "semi": "seguisb.ttf",
                "reg": "segoeui.ttf", "mono": "CascadiaMono.ttf"}[name]
        _fonts[key] = ImageFont.truetype(FONT_DIR + file, size * S)
    return _fonts[key]


# ---------- easing ----------

def clamp(x, a=0.0, b=1.0):
    return max(a, min(b, x))


def prog(t, a, b):
    return clamp((t - a) / (b - a)) if b > a else float(t >= a)


def ease(x):
    x = clamp(x)
    return 4 * x ** 3 if x < 0.5 else 1 - (-2 * x + 2) ** 3 / 2


def ease_out(x):
    return 1 - (1 - clamp(x)) ** 3


def back_out(x, k=1.9):
    x = clamp(x)
    return 1 + (k + 1) * (x - 1) ** 3 + k * (x - 1) ** 2


def bounce_out(x):
    x = clamp(x)
    n, d = 7.5625, 2.75
    if x < 1 / d:
        return n * x * x
    if x < 2 / d:
        x -= 1.5 / d
        return n * x * x + 0.75
    if x < 2.5 / d:
        x -= 2.25 / d
        return n * x * x + 0.9375
    x -= 2.625 / d
    return n * x * x + 0.984375


def pop(t, t0, dur=0.35):
    return back_out(prog(t, t0, t0 + dur))


def lerp(a, b, k):
    return a + (b - a) * k


def mix(c1, c2, k):
    return tuple(int(round(lerp(c1[i], c2[i], clamp(k)))) for i in range(3))


def rgba(col, a):
    return (col[0], col[1], col[2], int(255 * clamp(a)))


# ---------- canvas ----------

class Canvas:
    def __init__(self, img):
        self.img = img
        self.d = ImageDraw.Draw(img, "RGBA")
        self.zoom = 1.0
        self.shake = 0.0
        self.flash = 0.0
        self.black = 0.0
        self.bars = 0.0
        self.later = []

    def _p(self, pts):
        return [(x * S, y * S) for x, y in pts]

    def ellipse(self, box, fill=None, outline=NAVY, width=3, a=1.0):
        x0, y0, x1, y1 = box
        if a <= 0.004 or x1 <= x0 or y1 <= y0:
            return
        self.d.ellipse([x0 * S, y0 * S, x1 * S, y1 * S], fill=rgba(fill, a) if fill else None,
                       outline=rgba(outline, a) if outline else None,
                       width=max(1, int(width * S)) if outline else 0)

    def circle(self, xy, r, fill=None, outline=None, width=3, a=1.0):
        self.ellipse((xy[0] - r, xy[1] - r, xy[0] + r, xy[1] + r), fill, outline, width, a)

    def rrect(self, box, r, fill=None, outline=NAVY, width=3, a=1.0):
        x0, y0, x1, y1 = box
        if a <= 0.004 or x1 <= x0 or y1 <= y0:
            return
        self.d.rounded_rectangle([x0 * S, y0 * S, x1 * S, y1 * S], radius=max(0, r * S),
                                 fill=rgba(fill, a) if fill else None,
                                 outline=rgba(outline, a) if outline else None,
                                 width=max(1, int(width * S)) if outline else 0)

    def poly(self, pts, fill=None, outline=None, width=3, a=1.0):
        if a <= 0.004 or len(pts) < 3:
            return
        self.d.polygon(self._p(pts), fill=rgba(fill, a) if fill else None,
                       outline=rgba(outline, a) if outline else None,
                       width=max(1, int(width * S)) if outline else 1)

    def line(self, pts, color, width=3, a=1.0):
        if a <= 0.004 or len(pts) < 2:
            return
        self.d.line(self._p(pts), fill=rgba(color, a), width=max(1, int(width * S)), joint="curve")

    def chord(self, box, start, end, fill=None, outline=NAVY, width=3, a=1.0):
        if a <= 0.004:
            return
        x0, y0, x1, y1 = box
        self.d.chord([x0 * S, y0 * S, x1 * S, y1 * S], start, end, fill=rgba(fill, a) if fill else None,
                     outline=rgba(outline, a) if outline else None, width=max(1, int(width * S)))

    def arc(self, box, start, end, color, width=3, a=1.0):
        if a <= 0.004:
            return
        x0, y0, x1, y1 = box
        self.d.arc([x0 * S, y0 * S, x1 * S, y1 * S], start, end, fill=rgba(color, a), width=max(1, int(width * S)))

    def text(self, s, xy, f, fill=WHITE, a=1.0, anchor="mm", stroke=0, stroke_fill=NAVY, shadow=None):
        """Text with optional outline and hard shadow; partial alpha is composited through a mask,
        because Pillow does not alpha-blend text ink by itself."""
        if a <= 0.004 or not s:
            return
        x, y = xy[0] * S, xy[1] * S
        sw = int(stroke * S)
        layers = []
        if shadow:
            dx, dy, scol = shadow
            layers.append((dx * S, dy * S, scol, True))
        if sw:
            layers.append((0, 0, stroke_fill, True))
        layers.append((0, 0, fill, False))
        if a >= 0.995:
            for dx, dy, col, stroked in layers:
                self.d.text((x + dx, y + dy), s, font=f, fill=col, anchor=anchor,
                            stroke_width=sw if stroked else 0, stroke_fill=col)
            return
        for dx, dy, col, stroked in layers:
            w_ = sw if stroked else 0
            x0, y0, x1, y1 = self.d.textbbox((x + dx, y + dy), s, font=f, anchor=anchor, stroke_width=w_)
            x0, y0, x1, y1 = int(x0) - 2, int(y0) - 2, int(x1) + 2, int(y1) + 2
            if x1 <= x0 or y1 <= y0:
                continue
            m = Image.new("L", (x1 - x0, y1 - y0), 0)
            ImageDraw.Draw(m).text((x + dx - x0, y + dy - y0), s, font=f, fill=255, anchor=anchor,
                                   stroke_width=w_, stroke_fill=255)
            m = m.point(lambda v: int(v * clamp(a)))
            self.img.paste(col, (x0, y0, x1, y1), m)

    def star(self, xy, r, color=WHITE, a=1.0):
        x, y = xy
        k = r * 0.22
        self.poly([(x, y - r), (x + k, y - k), (x + r, y), (x + k, y + k), (x, y + r),
                   (x - k, y + k), (x - r, y), (x - k, y - k)], fill=color, a=a)

    def check(self, xy, r, color=GREEN, a=1.0):
        x, y = xy
        self.circle(xy, r, fill=color, outline=NAVY, width=2.5, a=a)
        self.line([(x - r * 0.45, y + r * 0.02), (x - r * 0.12, y + r * 0.38), (x + r * 0.5, y - r * 0.35)],
                  WHITE, r * 0.28, a)

    def cross(self, xy, r, color=RED, a=1.0):
        x, y = xy
        self.circle(xy, r, fill=color, outline=NAVY, width=2.5, a=a)
        k = r * 0.38
        self.line([(x - k, y - k), (x + k, y + k)], WHITE, r * 0.26, a)
        self.line([(x - k, y + k), (x + k, y - k)], WHITE, r * 0.26, a)


def width_of(s, f):
    return f.getlength(s) / S


# ---------- props ----------

def bubble(c, cx, cy, s, sc=1.0, a=1.0, size=22, tail=(-30, 34), fill=WHITE, ink=NAVY, f="semi"):
    """Comic speech bubble that grows from its centre (sc is the pop scale)."""
    if sc <= 0.05 or a <= 0.004:
        return
    fn = font(f, size * sc)
    tw = width_of(s, fn)
    th = size * sc * 1.15
    px, py = 22 * sc, 15 * sc
    box = (cx - tw / 2 - px, cy - th / 2 - py, cx + tw / 2 + px, cy + th / 2 + py)
    tx, ty = tail
    base_y = box[3] - 4 * sc
    tip = (cx + tx * sc, box[3] + ty * sc)
    c.poly([(cx - 14 * sc, base_y), (cx + 10 * sc, base_y), tip], fill=fill, outline=NAVY, width=3 * sc, a=a)
    c.rrect(box, (th / 2 + py), fill=fill, outline=NAVY, width=3 * sc, a=a)
    c.poly([(cx - 11 * sc, base_y - 3 * sc), (cx + 7 * sc, base_y - 3 * sc),
            (cx + tx * sc * 0.6, box[3] + ty * sc * 0.5)], fill=fill, a=a)
    c.text(s, (cx, cy), fn, ink, a)


def pill(c, s, xy, f, fill=PINK, ink=WHITE, a=1.0, sc=1.0, pad=(18, 10)):
    if sc <= 0.05:
        return
    fn = font(f[0], f[1] * sc)
    tw = width_of(s, fn)
    w_, h_ = tw + pad[0] * 2 * sc, f[1] * sc * 1.2 + pad[1] * 2 * sc
    x, y = xy
    c.rrect((x - w_ / 2, y - h_ / 2, x + w_ / 2, y + h_ / 2), h_ / 2, fill=fill, outline=NAVY, width=3 * sc, a=a)
    c.text(s, (x, y + 1), fn, ink, a)


def panel(c, box, a=1.0, fill=PAPER, shadow=10, r=18):
    x0, y0, x1, y1 = box
    c.rrect((x0 + shadow, y0 + shadow, x1 + shadow, y1 + shadow), r, fill=NAVY, outline=None, a=a)
    c.rrect(box, r, fill=fill, outline=NAVY, width=4, a=a)


def speedlines(c, gt, center=(W / 2, H / 2), inner=360, n=70, color=WHITE, a=0.5, seed=0):
    rnd = random.Random(seed * 1000 + int(gt * 15))
    cx, cy = center
    for _ in range(n):
        ang = rnd.uniform(0, 2 * math.pi)
        wid = rnd.uniform(0.004, 0.018)
        r0 = inner * rnd.uniform(0.85, 1.5)
        p0 = (cx + r0 * math.cos(ang), cy + r0 * math.sin(ang))
        p1 = (cx + 1500 * math.cos(ang - wid), cy + 1500 * math.sin(ang - wid))
        p2 = (cx + 1500 * math.cos(ang + wid), cy + 1500 * math.sin(ang + wid))
        c.poly([p0, p1, p2], fill=color, a=a * rnd.uniform(0.5, 1))


def headline(c, t, dur, s, y=150, size=48, start=0.0, color=WHITE):
    """Subtitle-style headline: white, ink outline, hard shadow; drawn after everything else."""
    k = back_out(prog(t, start, start + 0.45), 1.4)
    a = prog(t, start, start + 0.2) * (1 - prog(t, dur - 0.25, dur))
    if a <= 0:
        return
    f = font("bold", size)

    def draw():
        c.text(s, (W / 2, y + (1 - k) * 24), f, color, a, stroke=3, shadow=(4, 5, NAVY))
    c.later.append(draw)


def step_chip(c, t, dur, num, label, start=0.0):
    """Top-left chapter chip: '2  LABEL'. Drawn on top."""
    k = back_out(prog(t, start, start + 0.35), 2.0)
    a = prog(t, start, start + 0.15) * (1 - prog(t, dur - 0.25, dur))
    if a <= 0:
        return

    def draw():
        x, y = 110, 98
        c.circle((x, y), 30 * k, fill=YELLOW, outline=NAVY, width=3, a=a)
        c.text(str(num), (x, y + 1), font("title", 32 * k), NAVY, a)
        c.text(label, (x + 48, y + 2), font("title", 34 * k), WHITE, a, anchor="lm", stroke=4, shadow=(3, 4, NAVY))
    c.later.append(draw)
