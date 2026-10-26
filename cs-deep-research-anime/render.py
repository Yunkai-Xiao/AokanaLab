"""CS Deep Research — anime-flavoured reimagination. Frames drawn with Pillow, encoded with ffmpeg.

Usage:
  python render.py stills <t> [<t> ...]      # write preview PNGs at the given seconds
  python render.py video <ffmpeg> [out.mp4]  # render the full silent MP4

Everything is timed on a 120 BPM grid (one beat = 0.5 s, one bar = 2 s) so the picture
lands on the music.
"""
import math
import random
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

W, H, S, FPS = 1920, 1080, 2, 30
BPM = 120
BEAT = 60 / BPM

NAVY = (27, 35, 64)
WHITE = (255, 255, 255)
PAPER = (255, 253, 247)
PINK = (255, 104, 160)
YELLOW = (255, 206, 72)
CYAN = (92, 226, 255)
AMBER = (255, 166, 52)
SHADE = (206, 226, 255)
RED = (222, 44, 58)
EARPAD = (62, 86, 170)
VISOR = (30, 40, 82)

SKIES = {
    "day": [(0.0, (58, 120, 255)), (0.62, (122, 186, 255)), (1.0, (196, 232, 255))],
    "dusk": [(0.0, (52, 44, 132)), (0.5, (236, 108, 150)), (1.0, (255, 200, 128))],
    "night": [(0.0, (10, 14, 40)), (0.65, (34, 46, 108)), (1.0, (72, 72, 150))],
}

FONT_DIR = "C:/Windows/Fonts/"
_fonts = {}


def font(name, size):
    size = max(2, int(size))
    key = (name, size)
    if key not in _fonts:
        file = {"title": "seguibli.ttf", "jp": "YuGothB.ttc", "bold": "segoeuib.ttf",
                "semi": "seguisb.ttf", "reg": "segoeui.ttf", "mono": "CascadiaMono.ttf"}[name]
        _fonts[key] = ImageFont.truetype(FONT_DIR + file, size * S)
    return _fonts[key]


# ---------- timing helpers ----------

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
    """Overshoots then settles: the anime 'pop'."""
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


def rgba(col, a):
    return (col[0], col[1], col[2], int(255 * clamp(a)))


def lerp(a, b, k):
    return a + (b - a) * k


def mix(c1, c2, k):
    return tuple(int(round(lerp(c1[i], c2[i], clamp(k)))) for i in range(3))


# ---------- canvas ----------

class Canvas:
    def __init__(self, img):
        self.img = img
        self.d = ImageDraw.Draw(img, "RGBA")
        self.zoom = 1.0
        self.shake = 0.0
        self.flash = 0.0      # white impact frame
        self.black = 0.0      # fade to black
        self.bars = 0.0       # letterbox height in px
        self.later = []

    def _p(self, pts):
        return [(x * S, y * S) for x, y in pts]

    def ellipse(self, box, fill=None, outline=NAVY, width=3, a=1.0):
        if a <= 0.004:
            return
        x0, y0, x1, y1 = box
        if x1 <= x0 or y1 <= y0:
            return
        self.d.ellipse([x0 * S, y0 * S, x1 * S, y1 * S], fill=rgba(fill, a) if fill else None,
                       outline=rgba(outline, a) if outline else None,
                       width=max(1, int(width * S)) if outline else 0)

    def rrect(self, box, r, fill=None, outline=NAVY, width=3, a=1.0):
        if a <= 0.004:
            return
        x0, y0, x1, y1 = box
        if x1 <= x0 or y1 <= y0:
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

    def text(self, s, xy, f, fill=WHITE, a=1.0, anchor="mm", stroke=0, stroke_fill=NAVY, shadow=None):
        """Text with optional outline and offset shadow. Partial alpha goes through a mask,
        because Pillow does not alpha-blend text ink on its own."""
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


def width_of(s, f):
    return f.getlength(s) / S


# ---------- backgrounds ----------

def make_sky(stops):
    v = np.linspace(0, 1, H * S, dtype=np.float32)
    rgb = np.zeros((H * S, 3), np.float32)
    for (p0, c0), (p1, c1) in zip(stops, stops[1:]):
        m = (v >= p0) & (v <= p1)
        k = ((v[m] - p0) / (p1 - p0))[:, None]
        rgb[m] = np.array(c0) * (1 - k) + np.array(c1) * k
    return Image.fromarray(np.repeat(rgb[:, None, :], W * S, 1).astype(np.uint8), "RGB")


CLOUDS = []
_r = random.Random(11)
for _i in range(9):
    CLOUDS.append((_r.uniform(0, W + 600), _r.uniform(150, 900), _r.uniform(0.6, 1.5),
                   _r.uniform(8, 26), [(_r.uniform(-1, 1), _r.uniform(-0.35, 0.1), _r.uniform(0.45, 0.8))
                                       for _ in range(6)]))


def clouds(c, gt, a=1.0, tint=None, every=1):
    top = tint or WHITE
    under = mix(SHADE, tint, 0.4) if tint else SHADE
    for x0, y, sc, speed, bumps in CLOUDS[::every]:
        x = (x0 - gt * speed) % (W + 600) - 300
        r = 90 * sc
        # shadow layer then the bright layer, offset up: two-tone cel shading
        for col, dy in ((under, 10 * sc), (top, 0)):
            for bx, by, br in bumps:
                cx, cy, rr = x + bx * r * 1.6, y + by * r + dy, br * r
                c.ellipse((cx - rr, cy - rr, cx + rr, cy + rr), fill=col, outline=None, a=a)
            hh = r * 0.42 + 6 * sc
            c.rrect((x - r * 1.3, y - 6 * sc + dy, x + r * 1.3, y - 6 * sc + dy + hh), hh / 2, fill=col, outline=None, a=a)


def speedlines(c, gt, center=(W / 2, H / 2), inner=360, n=70, color=WHITE, a=0.5, seed=0):
    """Manga focus lines. Re-randomised on twos (every other frame) for that hand-drawn jitter."""
    rnd = random.Random(seed * 1000 + int(gt * 15))
    cx, cy = center
    for _ in range(n):
        ang = rnd.uniform(0, 2 * math.pi)
        wid = rnd.uniform(0.004, 0.018)
        r0 = inner * rnd.uniform(0.85, 1.5)
        r1 = 1500
        p0 = (cx + r0 * math.cos(ang), cy + r0 * math.sin(ang))
        p1 = (cx + r1 * math.cos(ang - wid), cy + r1 * math.sin(ang - wid))
        p2 = (cx + r1 * math.cos(ang + wid), cy + r1 * math.sin(ang + wid))
        c.poly([p0, p1, p2], fill=color, a=a * rnd.uniform(0.5, 1))


def rays(c, gt, center, color=WHITE, a=0.08, n=18, spin=0.05):
    cx, cy = center
    for i in range(n):
        a0 = i * 2 * math.pi / n + gt * spin
        a1 = a0 + math.pi / n
        c.poly([(cx, cy), (cx + 2200 * math.cos(a0), cy + 2200 * math.sin(a0)),
                (cx + 2200 * math.cos(a1), cy + 2200 * math.sin(a1))], fill=color, a=a)


def twinkles(c, gt, n=40, seed=3, color=WHITE, a=1.0, area=(0, 0, W, H * 0.7)):
    rnd = random.Random(seed)
    for i in range(n):
        x, y = rnd.uniform(area[0], area[2]), rnd.uniform(area[1], area[3])
        ph = rnd.uniform(0, 6.28)
        r = rnd.uniform(3, 9) * (0.5 + 0.5 * math.sin(gt * rnd.uniform(1.5, 3.5) + ph))
        c.star((x, y), r, color, a)


# ---------- characters and props ----------

def bot(c, x, y, s, t, expr="normal", look=(0, 0), eye=CYAN, a=1.0, glow=0.0):
    """The CS Deep Research mascot: a little support bot with a headset and big anime eyes."""
    if a <= 0.004 or s <= 0.01:
        return
    if glow > 0:
        for k in range(4):
            r = (120 + k * 26) * s
            c.ellipse((x - r, y - r, x + r, y + r), fill=eye, outline=None, a=glow * 0.12 * a)
    # antenna
    wig = math.sin(t * 5) * 6 * s
    c.line([(x + 6 * s, y - 76 * s), (x + 14 * s + wig, y - 120 * s)], NAVY, 5 * s, a)
    c.ellipse((x + 3 * s + wig, y - 133 * s, x + 25 * s + wig, y - 111 * s), fill=PINK, width=4 * s, a=a)
    # headband
    c.d.arc([(x - 104 * s) * S, (y - 104 * s) * S, (x + 104 * s) * S, (y + 70 * s) * S], 196, 344,
            fill=rgba(NAVY, a), width=max(1, int(12 * s * S)))
    # head, cel-shaded: shadow tone underneath, light tone offset up-left
    c.ellipse((x - 90 * s, y - 82 * s, x + 90 * s, y + 80 * s), fill=SHADE, width=5 * s, a=a)
    c.ellipse((x - 84 * s, y - 78 * s, x + 74 * s, y + 62 * s), fill=WHITE, outline=None, a=a)
    # ear pads + mic
    for sx in (-1, 1):
        ex = x + sx * 94 * s
        c.ellipse((ex - 16 * s, y - 26 * s, ex + 16 * s, y + 30 * s), fill=EARPAD, width=4 * s, a=a)
        c.ellipse((ex - 6 * s, y - 8 * s, ex + 6 * s, y + 12 * s), fill=CYAN, outline=None, a=a)
    c.line([(x - 96 * s, y + 24 * s), (x - 84 * s, y + 58 * s), (x - 46 * s, y + 70 * s)], NAVY, 5 * s, a)
    c.ellipse((x - 54 * s, y + 63 * s, x - 38 * s, y + 77 * s), fill=PINK, width=3 * s, a=a)
    # visor
    c.rrect((x - 64 * s, y - 42 * s, x + 64 * s, y + 34 * s), 30 * s, fill=VISOR, width=4 * s, a=a)
    c.d.arc([(x - 54 * s) * S, (y - 36 * s) * S, (x + 20 * s) * S, (y + 10 * s) * S], 190, 250,
            fill=rgba(WHITE, a * 0.6), width=max(1, int(4 * s * S)))
    # blush
    for sx in (-1, 1):
        bx = x + sx * 56 * s
        c.ellipse((bx - 12 * s, y + 44 * s, bx + 12 * s, y + 53 * s), fill=PINK, outline=None, a=a * 0.55)
    # eyes
    lx, ly = look
    if expr == "normal" and (t % 3.3) < 0.12:
        expr = "blink"
    for sx in (-1, 1):
        ex, ey = x + sx * 28 * s + lx * s, y - 6 * s + ly * s
        if expr in ("normal", "determined", "surprised", "lost"):
            w_, h_ = (11, 17) if expr != "surprised" else (14, 16)
            if expr == "lost":
                w_, h_ = 7, 7
            c.ellipse((ex - w_ * s, ey - h_ * s, ex + w_ * s, ey + h_ * s), fill=eye, outline=None, a=a)
            if expr != "lost":
                c.ellipse((ex - 7 * s, ey - 12 * s, ex + 1 * s, ey - 4 * s), fill=WHITE, outline=None, a=a)
                c.ellipse((ex + 2 * s, ey + 5 * s, ex + 6 * s, ey + 9 * s), fill=WHITE, outline=None, a=a)
            if expr == "determined":  # slanted lids
                c.poly([(ex - 14 * s, ey - 20 * s), (ex + 14 * s, ey - 20 * s),
                        (ex + 14 * s, ey - 20 * s + (8 if sx < 0 else 0) * s + 6 * s),
                        (ex - 14 * s, ey - 20 * s + (0 if sx < 0 else 8) * s + 6 * s)], fill=VISOR, a=a)
        elif expr == "blink":
            c.line([(ex - 10 * s, ey), (ex + 10 * s, ey)], eye, 4 * s, a)
        elif expr == "happy":
            c.line([(ex - 11 * s, ey + 5 * s), (ex, ey - 7 * s), (ex + 11 * s, ey + 5 * s)], eye, 5 * s, a)
    if expr == "happy":
        c.d.arc([(x - 12 * s) * S, (y + 6 * s) * S, (x + 12 * s) * S, (y + 24 * s) * S], 20, 160,
                fill=rgba(eye, a), width=max(1, int(4 * s * S)))
    if expr == "surprised":
        c.ellipse((x - 5 * s, y + 12 * s, x + 5 * s, y + 24 * s), fill=eye, outline=None, a=a)


def sweat(c, x, y, s, a=1.0):
    c.poly([(x, y - 22 * s), (x + 11 * s, y), (x - 11 * s, y)], fill=CYAN, outline=NAVY, width=2.5 * s, a=a)
    c.ellipse((x - 11 * s, y - 10 * s, x + 11 * s, y + 12 * s), fill=CYAN, width=2.5 * s, a=a)


def bubble(c, cx, cy, s, sc=1.0, a=1.0, size=22, tail=(-30, 34), fill=WHITE, ink=NAVY, f="semi"):
    """Manga speech bubble that grows from its centre (sc is the pop scale)."""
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
    c.poly([(cx - 11 * sc, base_y - 3 * sc), (cx + 7 * sc, base_y - 3 * sc), (cx + tx * sc * 0.6, box[3] + ty * sc * 0.5)],
           fill=fill, a=a)
    c.text(s, (cx, cy), fn, ink, a)


def pill(c, s, xy, f, fill=PINK, ink=WHITE, a=1.0, sc=1.0, pad=(18, 10), anchor="mm"):
    if sc <= 0.05:
        return
    fn = font(f[0], f[1] * sc)
    tw = width_of(s, fn)
    w_, h_ = tw + pad[0] * 2 * sc, f[1] * sc * 1.2 + pad[1] * 2 * sc
    x, y = xy
    if anchor == "lm":
        x += w_ / 2
    c.rrect((x - w_ / 2, y - h_ / 2, x + w_ / 2, y + h_ / 2), h_ / 2, fill=fill, outline=NAVY, width=3 * sc, a=a)
    c.text(s, (x, y + 1), fn, ink, a)


def panel(c, box, a=1.0, fill=PAPER, shadow=10):
    """A manga panel: white card, thick ink outline, hard offset shadow."""
    x0, y0, x1, y1 = box
    c.rrect((x0 + shadow, y0 + shadow, x1 + shadow, y1 + shadow), 18, fill=NAVY, outline=None, a=a)
    c.rrect(box, 18, fill=fill, outline=NAVY, width=4, a=a)


def poof(c, x, y, k, s=1.0):
    """Shadow-clone smoke puff (k runs 0→1)."""
    if not 0 < k < 1:
        return
    rnd = random.Random(int(x * 7 + y))
    for i in range(7):
        ang = i / 7 * 6.28 + rnd.uniform(-0.3, 0.3)
        d = 50 * s * ease_out(k)
        r = 34 * s * (1 - 0.6 * k)
        cx, cy = x + d * math.cos(ang), y + d * math.sin(ang)
        c.ellipse((cx - r, cy - r, cx + r, cy + r), fill=WHITE, width=3 * s, a=1 - k)


def headline(c, t, dur, s, y=170, size=50, start=0.0, color=WHITE):
    """Anime-subtitle headline: white with an ink outline and a hard shadow. Drawn last."""
    k = back_out(prog(t, start, start + 0.45), 1.4)
    a = prog(t, start, start + 0.2) * (1 - prog(t, dur - 0.25, dur))
    if a <= 0:
        return
    f = font("bold", size)

    def draw():
        c.text(s, (W / 2, y + (1 - k) * 24), f, color, a, stroke=4, shadow=(4, 5, NAVY))
    c.later.append(draw)


def episode_card(c, t, num, en, jp, dur=1.5):
    """Diagonal stripes sweep in, the episode title slams, then everything sweeps out."""
    if t > dur:
        return
    k_in = ease_out(prog(t, 0.0, 0.32))
    k_out = ease(prog(t, dur - 0.32, dur))
    sk = 420  # slant
    for i, (col, lag) in enumerate(((NAVY, 0.0), (PINK, 0.07), (YELLOW, 0.12))):
        kin = ease_out(prog(t, lag, 0.32 + lag))
        kout = ease(prog(t, dur - 0.32 + lag * 0.5, dur + lag * 0.5))
        x0 = lerp(-W - sk, 0, kin) + lerp(0, W + sk, kout)
        if i == 0:
            c.poly([(x0 - sk, 0), (x0 + W + sk, 0), (x0 + W, H), (x0 - 2 * sk, H)], fill=col)
        else:
            off = 120 + i * 60
            c.poly([(x0 + W - off, 0), (x0 + W - off + 70, 0), (x0 + W - off + 70 - sk, H), (x0 + W - off - sk, H)],
                   fill=col)
    if k_in < 1 or k_out > 0.25:
        return
    sc = back_out(prog(t, 0.28, 0.6), 2.2)
    a = 1 - prog(t, dur - 0.4, dur - 0.32)
    c.text(f"EP.{num:02d}", (620, 400), font("title", 70 * sc), YELLOW, a, anchor="lm", stroke=5, shadow=(6, 6, PINK))
    c.text(en, (620, 530), font("title", 150 * sc), WHITE, a, anchor="lm", stroke=7, shadow=(8, 8, PINK))
    c.text(jp, (628, 668), font("jp", 66 * sc), WHITE, a, anchor="lm", stroke=5)


# ---------- scenes ----------

QUOTES = [
    "It says delivered, but it's not here.", "Where is my refund?", "The box arrived crushed.",
    "Why was my Prime delivery late again?", "The return label won't print.", "Wrong size, again.",
    "Tracking hasn't moved in four days.", "Can I change the address?", "I've called three times.",
    "That photo isn't my door.", "Charged twice for one order.", "The locker code doesn't work.",
    "Third time this month.", "Can someone just tell me where it is?",
]
BUBBLE_POS = [(330, 230), (980, 210), (1560, 250), (620, 360), (1300, 380), (250, 520), (1680, 520),
              (880, 520), (520, 690), (1420, 650), (1080, 760), (300, 820), (1660, 800), (760, 830)]
TAILS = [(-30, 30), (24, 30), (30, 32), (-26, 28), (28, 30), (-24, 30), (26, 30), (-30, 28), (28, 30),
         (-26, 30), (26, 28), (-24, 30), (28, 30), (-28, 30)]


def scene_voices(c, t, dur, gt):
    c.bars = 90
    clouds(c, gt)
    for i, (q, (x, y), tl) in enumerate(zip(QUOTES, BUBBLE_POS, TAILS)):
        t0 = 0.25 + i * BEAT * 0.5
        sc = pop(t, t0, 0.3)
        bob = math.sin(gt * 1.6 + i) * 4
        bubble(c, x, y + bob, q, sc, 1.0, size=22, tail=tl)
    c.text("Every day, millions of customers tell us what went wrong.", (W / 2, 950),
           font("bold", 44), WHITE, prog(t, 4.0, 4.3), stroke=4, shadow=(4, 5, NAVY))


def scene_storm(c, t, dur, gt):
    c.bars = 90
    clouds(c, gt)
    rnd = random.Random(5)
    n = int(14 + 70 * ease(prog(t, 0, 2.2)))
    for i in range(n):
        x, y = rnd.uniform(80, W - 80), rnd.uniform(140, H - 140)
        sc = pop(t, rnd.uniform(0, 2.0), 0.25) * rnd.uniform(0.45, 0.9)
        bubble(c, x, y, "· · ·", sc, 1.0, size=22, tail=(rnd.choice([-24, 24]), 26))
    speedlines(c, gt, inner=380 - 120 * prog(t, 0.8, 3.6), n=int(40 + 50 * prog(t, 0.8, 3.6)),
               color=NAVY, a=0.55 * prog(t, 0.8, 1.2), seed=1)
    k = back_out(prog(t, 1.0, 1.3), 2.6)
    if t >= 1.0:
        c.text("No one can read them all.", (W / 2, H / 2), font("title", 104 * k), WHITE, 1.0, stroke=9,
               shadow=(9, 10, PINK))
    c.shake = 14 * (1 - prog(t, 1.0, 1.45)) if t >= 1.0 else 0
    c.zoom = 1 + 0.08 * ease(prog(t, 1.0, dur))
    c.flash = prog(t, dur - 0.25, dur)


def scene_title(c, t, dur, gt):
    c.bars = 110
    twinkles(c, gt, n=60, seed=4, a=0.9)
    rays(c, gt, (W / 2, 470), WHITE, a=0.06 * prog(t, 0.2, 1.0), spin=0.08)
    c.flash = 1 - prog(t, 0.0, 0.35)
    drop = bounce_out(prog(t, 0.25, 1.35))
    by = lerp(-220, 430, drop) + math.sin(gt * 2.2) * 6 * prog(t, 1.4, 2)
    expr = "determined" if t < 2.0 else "happy"
    bot(c, W / 2, by, 1.15, gt, expr=expr, glow=prog(t, 1.9, 2.3) * 0.9)
    for i in range(8):
        ang = i / 8 * 6.28 + gt * 0.6
        r = 210 + 20 * math.sin(gt * 3 + i)
        c.star((W / 2 + r * math.cos(ang), 430 + r * 0.7 * math.sin(ang)), 12 + 6 * math.sin(gt * 4 + i), YELLOW,
               prog(t, 2.0, 2.3))
    if t >= 2.0:
        k = back_out(prog(t, 2.0, 2.3), 2.4)
        c.text("CS DEEP RESEARCH", (W / 2, 740), font("title", 132 * k), WHITE, 1.0, stroke=10, shadow=(10, 12, PINK))
        c.text("CSディープリサーチ", (W / 2, 850), font("jp", 46 * back_out(prog(t, 2.35, 2.65), 2.0)), YELLOW,
               prog(t, 2.35, 2.45), stroke=4)
        c.shake = 16 * (1 - prog(t, 2.0, 2.45))
    c.text("Your research agent for every customer conversation.", (W / 2, 925), font("semi", 32), WHITE,
           prog(t, 3.5, 3.9), stroke=3)


def scene_plan(c, t, dur, gt):
    c.bars = 60
    clouds(c, gt, a=0.9, every=2)
    headline(c, t, dur, "First, it makes a plan.", start=1.4)
    ka = ease_out(prog(t, 1.4, 1.8))
    bob = math.sin(gt * 2.2) * 8
    bot(c, 420, 590 + bob + (1 - ka) * 80, 1.0, gt, expr="determined" if t < 3.6 else "normal",
        look=(8, -2), a=1.0, glow=prog(t, 1.9, 2.2) * (1 - prog(t, 3.0, 3.6)))
    # skill activation
    ks = pop(t, 2.0, 0.35)
    pill(c, "SKILL · root-cause-analysis", (420, 770), ("mono", 20), fill=PINK, sc=ks)
    c.text("スキル発動!", (420, 410 + bob), font("jp", 34 * pop(t, 2.1, 0.3)), YELLOW,
           1 - prog(t, 3.4, 3.7), stroke=5)
    for i in range(6):
        ang = i / 6 * 6.28 + gt * 1.5
        c.star((420 + 150 * math.cos(ang), 590 + bob + 130 * math.sin(ang)), 10, YELLOW,
               prog(t, 2.0, 2.2) * (1 - prog(t, 3.2, 3.6)))
    # the plan, as a manga panel
    kp = back_out(prog(t, 1.6, 2.0), 1.3)
    px = lerp(W + 100, 700, kp)
    panel(c, (px, 270, px + 860, 910))
    m = px + 52
    c.text("MISSION", (m, 318), font("mono", 18), PINK, 1.0, anchor="lm")
    q = "Why are missing-package contacts rising?"
    shown = q[: int(len(q) * prog(t, 2.2, 3.0))]
    c.text(shown, (m, 372), font("bold", 32), NAVY, 1.0, anchor="lm")
    c.line([(m, 420), (px + 808, 420)], NAVY, 2, 0.25)
    items = ["Trend by delivery station", "Scans with a GPS mismatch", "Line up routing changes",
             "Repeat contacts & Prime impact", "Collect customer quotes"]
    for i, s in enumerate(items):
        t0 = 3.0 + i * BEAT
        sc = pop(t, t0, 0.3)
        if sc <= 0.05:
            continue
        y = 482 + i * 82
        c.rrect((m, y - 20 * sc, m + 40 * sc, y + 20 * sc), 8, fill=WHITE, outline=NAVY, width=3, a=1)
        c.text(f"{i + 1}", (m + 20, y), font("bold", 22 * sc), NAVY)
        c.text(s, (m + 64, y), font("semi", 30 * sc), NAVY, 1.0, anchor="lm")


SOURCES = [
    ("delivery scans", "12,408 GPS mismatches", (520, 360)),
    ("station metrics", "3 stations", (1400, 360)),
    ("tracking", "routing change · wk 6", (1560, 640)),
    ("contact history", "+38% repeat contacts", (1250, 880)),
    ("transcripts", "2,140 quotes", (420, 760)),
]


def scene_query(c, t, dur, gt):
    c.bars = 60
    clouds(c, gt, a=0.9, every=2)
    headline(c, t, dur, "Next, it finds the evidence.", start=1.4)
    cx, cy = 900, 600
    active = int(clamp((t - 2.0) / (BEAT * 2), 0, len(SOURCES) - 1))
    tx, ty = SOURCES[active][2]
    dx, dy = tx - cx, ty - cy
    n = math.hypot(dx, dy)
    look = (12 * dx / n, 8 * dy / n) if t > 2.0 else (0, 0)
    for i, (name, res, (x, y)) in enumerate(SOURCES):
        t0 = 2.0 + i * BEAT * 2
        ks = pop(t, 1.5 + i * 0.1, 0.3)
        # beam: dashes running out to the source, then the answer comes back as a bubble
        kb = prog(t, t0, t0 + 0.35)
        if kb > 0:
            ex, ey = lerp(cx, x, kb), lerp(cy, y, kb)
            c.line([(cx, cy), (ex, ey)], CYAN, 6, 0.35)
            ph = (gt * 2.2) % 1
            for j in range(4):
                u = ((j / 4 + ph) % 1) * kb
                c.ellipse((lerp(cx, x, u) - 5, lerp(cy, y, u) - 5, lerp(cx, x, u) + 5, lerp(cy, y, u) + 5),
                          fill=WHITE, outline=None, a=0.9)
        pill(c, name, (x, y), ("semi", 26), fill=WHITE, ink=NAVY, sc=ks)
        kr = pop(t, t0 + 0.4, 0.3)
        bubble(c, x, y - 78, res, kr, 1.0, size=26, tail=(0, 22), fill=YELLOW, f="bold")
    bob = math.sin(gt * 2.4) * 8
    bot(c, cx, cy + bob, 0.95, gt, expr="determined", look=look)
    pill(c, "8 sources  ·  23 queries  ·  41 seconds", (W / 2, 1000 - 40), ("mono", 20), fill=NAVY, ink=WHITE,
         sc=pop(t, 7.0, 0.3))


LANES = [380, 520, 660, 800]
MINI_LABELS = ["by station", "vs routing", "Prime impact", "quotes"]


def scene_analyze(c, t, dur, gt):
    c.bars = 60
    clouds(c, gt, a=0.9, every=2)
    headline(c, t, dur, "Then, it splits the work and stays on course.", start=1.4)
    hx, hy = 250, 590
    gx, gy = 1660, 590
    bob = math.sin(gt * 2.2) * 6
    lost_phase = prog(t, 4.6, 5.0) * (1 - prog(t, 6.9, 7.1))
    main_expr = "determined" if 6.8 < t < 8.2 else ("happy" if t > 9.0 else "normal")
    bot(c, hx, hy + bob, 0.8, gt, expr=main_expr, look=(10, 6 if 6.8 < t < 8.2 else 0))
    # synthesis gate
    kg = pop(t, 2.0, 0.4)
    glow = prog(t, 9.0, 9.3) * (1 - 0.5 * prog(t, 9.6, 10.5))
    for k in range(3):
        r = (90 + k * 14) * kg
        c.ellipse((gx - r * 0.6, gy - r, gx + r * 0.6, gy + r), fill=None, outline=CYAN if k == 0 else WHITE,
                  width=6 - k * 2, a=0.9 - k * 0.25)
    if glow > 0:
        for k in range(4):
            r = 110 + k * 30
            c.ellipse((gx - r * 0.7, gy - r, gx + r * 0.7, gy + r), fill=CYAN, outline=None, a=glow * 0.15)
    pill(c, "SYNTHESIS", (gx, gy + 150), ("title", 26), fill=CYAN, ink=NAVY, sc=kg)
    c.text("cross-checked · cited", (gx, gy + 204), font("semi", 24), NAVY, prog(t, 9.4, 9.8))
    # the signpost the lost clone wanders to; it leaves once the clone is back on course
    spx, spy = 1120, 900
    ksp = pop(t, 4.2, 0.35)
    asp = 1 - prog(t, 8.6, 9.0)
    if ksp > 0.05 and asp > 0:
        c.rrect((spx - 7, spy - 80 * ksp, spx + 7, spy + 60), 3, fill=(170, 112, 64), width=3, a=asp)
        bw = 250 * ksp
        c.poly([(spx - 20, spy - 100 * ksp), (spx - 20 + bw, spy - 100 * ksp), (spx + bw + 14, spy - 74 * ksp),
                (spx - 20 + bw, spy - 48 * ksp), (spx - 20, spy - 48 * ksp)], fill=(255, 226, 170), outline=NAVY,
               width=3, a=asp)
        c.text("RETURNS POLICY", (spx - 8 + bw / 2, spy - 74 * ksp), font("bold", 22 * ksp), NAVY, asp)
    # the clones run their lanes and converge on the gate
    end_x = gx - 190

    def lane_end(ly):
        return end_x, lerp(ly, gy, 0.08)

    for i, ly in enumerate(LANES):
        kpo = prog(t, 1.6 + i * 0.12, 2.1 + i * 0.12)
        poof(c, 470, ly, kpo, 1.0)
        if kpo <= 0.25:
            continue
        ex, ey = lane_end(ly)
        run = ease(prog(t, 2.6 + i * 0.1, 5.0 + i * 0.15))
        x, y = lerp(470, ex, run), lerp(ly, ey, run)
        expr, eye = "normal", CYAN
        if i == 2:
            # drifts off course at the midpoint, gets lost, then steering reels it back in
            off = ease(prog(t, 3.6, 4.6))
            back = ease(prog(t, 7.6, 8.6))
            run = ease(prog(t, 2.6, 3.6)) * 0.45
            sx, sy = lerp(470, ex, run), lerp(ly, ey, run)
            lx_, ly_ = spx - 110, spy - 40
            x, y = lerp(sx, lx_, off), lerp(sy, ly_, off)
            if t > 7.6:
                x, y = lerp(lx_, ex, back), lerp(ly_, ey, back) - math.sin(back * math.pi) * 120
            if off > 0.5 and t < 7.0:
                expr, eye = "lost", AMBER
            if 7.0 <= t < 7.9:
                expr = "surprised"
        y += math.sin(gt * 3 + i) * 5
        merge = prog(t, 8.8, 9.2)
        a_ = 1.0
        if merge > 0:
            x, y = lerp(x, gx, merge), lerp(y, gy, merge)
            a_ = 1 - merge
        if a_ > 0:
            bot(c, x, y, 0.42, gt + i, expr=expr, eye=eye, a=a_)
            lost_label = i == 2 and lost_phase > 0.5
            pill(c, MINI_LABELS[i], (x, y - 74), ("semi", 18), fill=AMBER if lost_label else WHITE, ink=NAVY, a=a_)
        if i == 2:
            if lost_phase > 0:
                bubble(c, x - 104, y - 40, "?", pop(t, 4.7, 0.3), lost_phase, size=40, tail=(34, 14), f="title")
                sweat(c, x + 40, y - 34 + math.sin(gt * 6) * 3, 1.0, lost_phase)
            # steering: a tether from the main bot that reels the clone back
            ks = prog(t, 6.8, 7.1) * (1 - prog(t, 8.6, 9.0))
            if ks > 0:
                mx, my = hx + 60, hy + bob
                kx = lerp(mx, x, prog(t, 6.8, 7.1))
                ky = lerp(my, y, prog(t, 6.8, 7.1))
                pts = [(lerp(mx, kx, u), lerp(my, ky, u) - math.sin(u * math.pi) * 90) for u in np.linspace(0, 1, 24)]
                c.line(pts, CYAN, 8, ks * 0.5)
                c.line(pts, WHITE, 3, ks)
            if 6.9 < t < 8.4:
                speedlines(c, gt, center=(x, y), inner=110, n=40, color=CYAN, a=0.45 * (1 - prog(t, 8.0, 8.4)), seed=7)
                k = back_out(prog(t, 6.9, 7.2), 2.4)
                fa = 1 - prog(t, 8.1, 8.4)
                c.text("STEERING!", (x + 30, y - 220), font("title", 64 * k), YELLOW, fa, stroke=6, shadow=(6, 6, NAVY))
                c.text("軌道修正", (x + 30, y - 160), font("jp", 30 * k), WHITE, fa, stroke=4)
    if 6.9 < t < 7.3:
        c.shake = 10 * (1 - prog(t, 6.9, 7.3))
    # the payoff once everything has merged
    bubble(c, gx - 180, gy - 210, "Root cause: early scans at 3 stations", pop(t, 9.6, 0.35), 1.0, size=28,
           tail=(70, 30), fill=YELLOW, f="bold")


_stamp = None


def stamp_img():
    global _stamp
    if _stamp is None:
        sz = 230 * S
        im = Image.new("RGBA", (sz, sz), (0, 0, 0, 0))
        d = ImageDraw.Draw(im)
        d.ellipse([10 * S, 10 * S, sz - 10 * S, sz - 10 * S], outline=RED + (235,), width=10 * S)
        d.ellipse([26 * S, 26 * S, sz - 26 * S, sz - 26 * S], outline=RED + (200,), width=3 * S)
        d.text((sz / 2, sz / 2 - 14 * S), "推奨", font=font("jp", 66), fill=RED + (235,), anchor="mm")
        d.text((sz / 2, sz / 2 + 52 * S), "RECOMMENDED", font=font("bold", 17), fill=RED + (235,), anchor="mm")
        _stamp = im.rotate(-14, resample=Image.BICUBIC, expand=True)
    return _stamp


def scene_report(c, t, dur, gt):
    c.bars = 60
    clouds(c, gt, a=0.9, every=2)
    headline(c, t, dur, "Leadership gets one page.", start=1.4)
    k = back_out(prog(t, 1.6, 2.1), 1.2)
    py0 = lerp(H + 60, 240, k)
    px0, px1 = 540, 1300
    panel(c, (px0, py0, px1, py0 + 760), fill=PAPER, shadow=12)
    m, mr = px0 + 56, px1 - 56
    c.text("CS DEEP RESEARCH  ·  WEEKLY REPORT", (m, py0 + 50), font("mono", 16), PINK, 1.0, anchor="lm")
    c.text("What customers told us this week", (m, py0 + 100), font("bold", 36), NAVY, 1.0, anchor="lm")
    c.text("2.8M contacts  ·  8 sources  ·  4 subagents", (m, py0 + 142), font("semi", 20), (110, 116, 140), 1.0,
           anchor="lm")
    findings = ["Early delivery scans drive missing-package contacts.",
                "Refund delays spike after return drop-off.",
                "Address-change contacts down for the third week."]
    for i, s in enumerate(findings):
        sc = pop(t, 2.5 + i * BEAT, 0.3)
        y = py0 + 210 + i * 60
        c.ellipse((m, y - 13 * sc, m + 26 * sc, y + 13 * sc), fill=[PINK, CYAN, YELLOW][i], width=2.5)
        c.text(s, (m + 44, y), font("semi", 25 * sc), NAVY, 1.0, anchor="lm")
    # chart
    ka = prog(t, 4.0, 4.6)
    cy0, cy1 = py0 + 400, py0 + 520
    c.text("MISSING-PACKAGE CONTACTS · 8 WEEKS", (m, py0 + 380), font("mono", 15), (110, 116, 140), ka, anchor="lm")
    vals = [410, 380, 445, 430, 470, 1260, 2390, 3412]
    xs = [m + 10 + i * (mr - m - 120) / 7 for i in range(8)]
    ys = [cy1 - 8 - v / 3412 * (cy1 - cy0 - 24) for v in vals]
    kd = prog(t, 4.2, 5.2)
    pts = []
    for i in range(8):
        f_i = clamp(kd * 7 - i + 1)
        if f_i <= 0:
            break
        pts.append((xs[0], ys[0]) if i == 0 else (lerp(xs[i - 1], xs[i], f_i), lerp(ys[i - 1], ys[i], f_i)))
    c.line([(m, cy1), (mr, cy1)], NAVY, 2, ka * 0.3)
    c.line(pts, PINK, 5, 1.0)
    if kd >= 1:
        c.ellipse((xs[-1] - 9, ys[-1] - 9, xs[-1] + 9, ys[-1] + 9), fill=PINK, width=3)
        c.text("48.6k", (xs[-1] + 22, ys[-1]), font("bold", 24 * pop(t, 5.2, 0.3)), NAVY, 1.0, anchor="lm")
    # recommendation, then the stamp
    kr = pop(t, 5.6, 0.3)
    ry = py0 + 580
    if kr > 0.05:
        c.rrect((m, ry, mr, ry + 120), 14, fill=(232, 240, 255), outline=NAVY, width=3)
        c.text("RECOMMENDATION", (m + 26, ry + 34), font("mono", 16), (70, 90, 170), 1.0, anchor="lm")
        c.text("Add photo-on-delivery checks", (m + 26, ry + 70), font("bold", 28 * kr), NAVY, 1.0, anchor="lm")
        c.text("at the 3 affected stations.", (m + 26, ry + 102), font("bold", 28 * kr), NAVY, 1.0, anchor="lm")
    if t >= 6.5:
        ks = 1 + 1.4 * (1 - ease_out(prog(t, 6.5, 6.75)))
        st = stamp_img()
        sz = int(st.width * ks * 0.5)
        stmp = st.resize((sz, sz), Image.BICUBIC)
        cxs, cys = int((mr - 70) * S), int((ry + 50) * S)
        c.img.paste(stmp, (cxs - sz // 2, cys - sz // 2), stmp)
        c.shake = 8 * (1 - prog(t, 6.75, 7.05)) if t >= 6.75 else 0
    bot(c, 1530, 760 + math.sin(gt * 2.2) * 8, 0.75, gt, expr="happy" if t > 6.8 else "normal", look=(-10, 0),
        a=1.0)


def scene_decision(c, t, dur, gt):
    c.bars = 60
    clouds(c, gt, a=0.9, every=2)
    c.flash = 1 - prog(t, 0, 0.15)
    headline(c, t, dur, "And a decision gets made.", start=0.3)
    kp = back_out(prog(t, 0.5, 0.9), 1.3)
    x0, x1, top = 560, 1360, lerp(H + 40, 300, kp)
    panel(c, (x0, top, x1, top + 480))
    c.text("Q4 PRIORITIES", (x0 + 50, top + 52), font("mono", 18), PINK, 1.0, anchor="lm")
    items = ["Peak season staffing", "Returns self-service", "Locker network expansion", "Delivery scan accuracy"]
    final = [1, 2, 3, 0]
    km = ease(prog(t, 2.0, 2.6))
    for slot in range(4):
        c.text(f"{slot + 1:02d}", (x0 + 50, top + 130 + slot * 92), font("title", 30), (150, 156, 180), 1.0, anchor="lm")
    for i, name in enumerate(items):
        pos = i + (final[i] - i) * km
        y = top + 130 + pos * 92
        hi = i == 3
        if hi:
            lift = math.sin(km * math.pi) * 24
            c.text(name, (x0 + 130 + lift, y), font("bold", 34), mix(NAVY, PINK, km), 1.0, anchor="lm")
        else:
            c.text(name, (x0 + 130, y), font("semi", 32), NAVY, 1.0, anchor="lm")
    if t >= 2.6:
        y = top + 130
        speedlines(c, gt, center=(x0 + 330, y), inner=260, n=30, color=YELLOW, a=0.5 * (1 - prog(t, 2.6, 3.4)), seed=9)
        pill(c, "informed by CS Deep Research", (x1 - 40, y - 54), ("bold", 22), fill=PINK, sc=pop(t, 2.7, 0.3),
             anchor="mm")
    bot(c, 1600, 640 + math.sin(gt * 2.2) * 8, 0.7, gt, expr="happy" if t > 2.6 else "normal", look=(-12, 0))


def scene_finale(c, t, dur, gt):
    c.bars = 110
    black = prog(t, dur - 0.5, dur)
    t = t - 0.4
    sun_y = 760
    for k in range(5):
        r = 120 + k * 50
        c.ellipse((W / 2 - r, sun_y - r, W / 2 + r, sun_y + r), fill=(255, 220, 160), outline=None, a=0.12)
    c.ellipse((W / 2 - 110, sun_y - 110, W / 2 + 110, sun_y + 110), fill=(255, 236, 190), outline=None, a=0.9)
    rays(c, gt, (W / 2, sun_y), (255, 240, 210), a=0.07, spin=0.04)
    clouds(c, gt, a=0.95, tint=(255, 214, 220))
    a1 = prog(t, 0.2, 0.6) * (1 - prog(t, 3.2, 3.5))
    c.text("These were all hard problems, once.", (W / 2, 540), font("bold", 60), WHITE, a1, stroke=7,
           shadow=(6, 7, NAVY))
    if t >= 3.6:
        c.flash = 1 - prog(t, 3.6, 3.95)
        drop = bounce_out(prog(t, 3.6, 4.5))
        bot(c, W / 2, lerp(-200, 390, drop) + math.sin(gt * 2) * 6, 1.0, gt, expr="happy", glow=0.6)
        k = back_out(prog(t, 3.9, 4.2), 2.4)
        c.text("CS DEEP RESEARCH", (W / 2, 640), font("title", 124 * k), WHITE, 1.0, stroke=10, shadow=(10, 12, PINK))
        c.text("CSディープリサーチ", (W / 2, 748), font("jp", 42 * back_out(prog(t, 4.2, 4.5), 2)), YELLOW,
               prog(t, 4.2, 4.3), stroke=4)
        c.text("Every conversation, understood.", (W / 2, 818), font("semi", 34), WHITE, prog(t, 5.0, 5.4), stroke=3)
        c.shake = 14 * (1 - prog(t, 3.9, 4.35))
        twinkles(c, gt, n=24, seed=8, color=YELLOW, a=prog(t, 4.0, 4.4), area=(300, 160, W - 300, 560))
    # next-episode card, anime style
    kn = ease_out(prog(t, 6.6, 7.0))
    if kn > 0:
        x = lerp(W + 20, W - 700, kn)
        c.poly([(x, 880), (x + 700, 880), (x + 700, 960), (x - 30, 960)], fill=NAVY)
        c.poly([(x - 30, 960), (x + 700, 960), (x + 700, 968), (x - 32, 968)], fill=PINK)
        c.text("次回予告", (x + 20, 900), font("jp", 22), YELLOW, 1.0, anchor="lm")
        c.text("NEXT  →  Teaching small models, with humans in the loop", (x + 20, 934), font("semi", 22), WHITE, 1.0,
               anchor="lm")
    c.black = black


SCENES = [
    (scene_voices, 8.0),
    (scene_storm, 4.0),
    (scene_title, 8.0),
    (scene_plan, 8.0),
    (scene_query, 10.0),
    (scene_analyze, 12.0),
    (scene_report, 10.0),
    (scene_decision, 6.0),
    (scene_finale, 13.0),
]
TOTAL = sum(d for _, d in SCENES)
EPISODES = {scene_plan: (1, "PLAN", "計画"), scene_query: (2, "QUERY", "調査"),
            scene_analyze: (3, "ANALYZE", "分析"), scene_report: (4, "REPORT", "報告")}
SKY_OF = {scene_title: "night", scene_finale: "dusk"}

_starts, _acc = {}, 0.0
for _fn, _d in SCENES:
    _starts[_fn] = _acc
    _acc += _d

_skies = {}


def sky(name):
    if name not in _skies:
        _skies[name] = make_sky(SKIES[name])
    return _skies[name]


def render_frame(gt):
    for fn, d in SCENES:
        start = _starts[fn]
        if start <= gt < start + d:
            break
    t = gt - start
    c = Canvas(sky(SKY_OF.get(fn, "day")).copy())
    fn(c, t, d, gt)
    for draw in c.later:
        draw()
    if fn in EPISODES:
        num, en, jp = EPISODES[fn]
        episode_card(c, t, num, en, jp)
    c.zoom = max(c.zoom, 1 + 0.02 * ease(t / d))
    # a shake needs room to move inside the frame, so push in just enough to make that room
    c.zoom = max(c.zoom, 1 + 2.4 * c.shake / H)
    cw, ch = W * S / c.zoom, H * S / c.zoom
    rnd = random.Random(int(gt * 30))
    mx, my = (W * S - cw) / 2, (H * S - ch) / 2
    ox = clamp(rnd.uniform(-1, 1) * c.shake * S, -mx, mx)
    oy = clamp(rnd.uniform(-1, 1) * c.shake * S, -my, my)
    box = ((W * S - cw) / 2 + ox, (H * S - ch) / 2 + oy, (W * S + cw) / 2 + ox, (H * S + ch) / 2 + oy)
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
    out = sys.argv[3] if len(sys.argv) > 3 else "cs-deep-research-anime.mp4"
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
    proc.wait()
    print("done", out, f"{TOTAL:.1f}s")


if __name__ == "__main__":
    main()
