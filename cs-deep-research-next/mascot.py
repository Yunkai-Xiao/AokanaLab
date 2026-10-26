"""Characters: the deep-sea octopus mascot, the small-model fish, and the human reviewers."""
import math

from engine import NAVY, WHITE, PINK, YELLOW, lerp, mix

BODY = (66, 136, 255)        # bright, friendly blue
BODY_DARK = (42, 96, 214)    # cel shadow
BODY_LIGHT = (160, 205, 255)  # spots and belly
BACK_ARM = (48, 108, 228)


def _arm(c, base, ang0, length, r0, r1, curl, t, phase, col, outline, a, s):
    """One tentacle: a chain of circles, outline pass then fill pass, curling at the tip."""
    pts = []
    x, y = base
    n = 16
    for i in range(n + 1):
        u = i / n
        wig = math.sin(t * 2.6 + phase + u * 3.0) * 0.32 * u
        ang = ang0 + wig + curl * (u ** 2.2) * 1.9
        r = lerp(r0, r1, u)
        pts.append((x, y, r))
        x += math.cos(ang) * length / n
        y += math.sin(ang) * length / n
    for px, py, r in pts:
        c.circle((px, py), r + 4.5 * s, fill=outline, a=a)
    for px, py, r in pts:
        c.circle((px, py), r, fill=col, a=a)
    # suckers on the underside of the curl
    for i in (10, 12, 14):
        px, py, r = pts[i]
        c.circle((px + 0.25 * r, py + 0.35 * r), r * 0.32, fill=BODY_LIGHT, a=a)
    return pts[-1][:2]


def octopus(c, x, y, s, t, expr="normal", look=(0, 0), a=1.0, lamp=0.0, lamp_dir=(0.0, 1.0),
            glass=False, arms_up=0.0, eye_col=None, beam=1.0):
    """The CS Deep Research mascot: a plump deep-sea octopus with a head lamp.

    lamp: 0..1 brightness of the head lamp beam; lamp_dir: beam direction; beam: beam length factor.
    glass: hold a magnifying glass in the right front arm.
    arms_up: 0..1 raises the two front arms (cheer / working pose).
    """
    if a <= 0.004 or s <= 0.01:
        return
    eye = eye_col or NAVY
    # lamp beam behind everything
    if lamp > 0.01:
        lx, ly = x, y - 98 * s
        dx, dy = lamp_dir
        n = math.hypot(dx, dy) or 1
        dx, dy = dx / n, dy / n
        px, py = -dy, dx
        for k, (ln, wd, al) in enumerate(((620, 220, 0.10), (520, 150, 0.12), (420, 90, 0.14))):
            tipx, tipy = lx + dx * ln * beam * s, ly + dy * ln * beam * s
            c.poly([(lx + px * 10 * s, ly + py * 10 * s), (lx - px * 10 * s, ly - py * 10 * s),
                    (tipx - px * wd * beam * s, tipy - py * wd * beam * s), (tipx + px * wd * beam * s, tipy + py * wd * beam * s)],
                   fill=(255, 236, 150), a=al * lamp * a)
    # back arms
    bases = [(-74, 52), (-44, 66), (-14, 74), (14, 74), (44, 66), (74, 52)]
    angles = [2.45, 2.1, 1.75, 1.39, 1.04, 0.69]
    curls = [1, 1, 1, -1, -1, -1]
    for i in (0, 5):
        bx, by = bases[i]
        _arm(c, (x + bx * s, y + by * s), angles[i] + (-0.25 if i == 0 else 0.25), 118 * s, 21 * s, 6 * s,
             curls[i] * 0.9, t, i * 1.3, BACK_ARM, NAVY, a, s)
    tip = None
    for i in (1, 2, 3, 4):
        bx, by = bases[i]
        ang = angles[i]
        if i in (1, 4) and arms_up > 0:
            ang = lerp(ang, -0.35 if i == 4 else math.pi + 0.35, arms_up)
        p = _arm(c, (x + bx * s, y + by * s), ang, 122 * s, 23 * s, 6 * s, curls[i], t, i * 1.3,
                 BODY, NAVY, a, s)
        if i == 4:
            tip = p
    # head: outline, cel shadow, base, belly glow, spots, gloss
    c.ellipse((x - 116 * s, y - 120 * s, x + 116 * s, y + 92 * s), fill=NAVY, outline=None, a=a)
    c.ellipse((x - 110 * s, y - 114 * s, x + 110 * s, y + 86 * s), fill=BODY_DARK, outline=None, a=a)
    c.ellipse((x - 110 * s, y - 114 * s, x + 96 * s, y + 70 * s), fill=BODY, outline=None, a=a)
    for sx, sy, r in ((52, -74, 12), (78, -44, 8), (30, -98, 7), (-62, -82, 6)):
        c.circle((x + sx * s, y + sy * s), r * s, fill=BODY_LIGHT, a=a * 0.85)
    c.ellipse((x - 82 * s, y - 96 * s, x - 36 * s, y - 64 * s), fill=WHITE, outline=None, a=a * 0.55)
    # head lamp on a little strap
    c.arc((x - 108 * s, y - 118 * s, x + 108 * s, y + 40 * s), 200, 340, NAVY, 8 * s, a)
    c.arc((x - 108 * s, y - 118 * s, x + 108 * s, y + 40 * s), 200, 340, (255, 150, 80), 4 * s, a)
    c.circle((x, y - 100 * s), 19 * s, fill=YELLOW, outline=NAVY, width=4 * s, a=a)
    c.circle((x, y - 100 * s), 10 * s, fill=mix(WHITE, (255, 248, 200), 1 - lamp), outline=None, a=a)
    if lamp > 0.01:
        c.circle((x, y - 100 * s), 34 * s, fill=(255, 240, 160), a=0.25 * lamp * a)
    # face
    lx_, ly_ = look
    if expr == "normal" and (t % 3.4) < 0.12:
        expr = "blink"
    for sx in (-1, 1):
        ex, ey = x + sx * 44 * s + lx_ * s, y + 2 * s + ly_ * s
        if expr in ("normal", "focused", "surprised", "worried"):
            w_, h_ = (17, 22) if expr != "surprised" else (19, 21)
            c.ellipse((ex - w_ * s, ey - h_ * s, ex + w_ * s, ey + h_ * s), fill=eye, outline=None, a=a)
            c.ellipse((ex - 9 * s, ey - 15 * s, ex + 1 * s, ey - 5 * s), fill=WHITE, outline=None, a=a)
            c.circle((ex + 6 * s, ey + 9 * s), 3.5 * s, fill=WHITE, a=a)
            if expr == "focused":
                c.line([(ex - 18 * s, ey - 30 * s + (6 if sx > 0 else 0) * s),
                        (ex + 18 * s, ey - 30 * s + (0 if sx > 0 else 6) * s)], NAVY, 5 * s, a)
            if expr == "worried":
                c.line([(ex - 16 * s, ey - 28 * s + (0 if sx > 0 else 6) * s),
                        (ex + 16 * s, ey - 28 * s + (6 if sx > 0 else 0) * s)], NAVY, 5 * s, a)
        elif expr == "blink":
            c.line([(ex - 14 * s, ey + 2 * s), (ex + 14 * s, ey + 2 * s)], NAVY, 5 * s, a)
        elif expr == "happy":
            c.line([(ex - 15 * s, ey + 6 * s), (ex, ey - 9 * s), (ex + 15 * s, ey + 6 * s)], NAVY, 6 * s, a)
    for sx in (-1, 1):
        bx = x + sx * 76 * s
        c.ellipse((bx - 15 * s, y + 26 * s, bx + 15 * s, y + 38 * s), fill=PINK, outline=None, a=a * 0.6)
    if expr == "surprised":
        c.ellipse((x - 8 * s, y + 30 * s, x + 8 * s, y + 46 * s), fill=NAVY, outline=None, a=a)
    elif expr == "happy":
        c.poly([(x - 14 * s, y + 30 * s), (x + 14 * s, y + 30 * s), (x + 8 * s, y + 44 * s), (x - 8 * s, y + 44 * s)],
               fill=(240, 90, 120), outline=NAVY, width=3 * s, a=a)
    elif expr == "worried":
        c.arc((x - 12 * s, y + 34 * s, x + 12 * s, y + 52 * s), 200, 340, NAVY, 4 * s, a)
    else:
        c.arc((x - 13 * s, y + 22 * s, x + 13 * s, y + 42 * s), 20, 160, NAVY, 4 * s, a)
    # magnifying glass in the right front arm
    if glass and tip:
        gx, gy = tip[0] + 30 * s, tip[1] - 40 * s
        c.line([tip, (gx - 18 * s, gy + 18 * s)], (120, 80, 50), 10 * s, a)
        c.circle((gx, gy), 34 * s, fill=(200, 235, 255), outline=NAVY, width=6 * s, a=a * 0.85)
        c.arc((gx - 24 * s, gy - 24 * s, gx + 24 * s, gy + 24 * s), 200, 260, WHITE, 5 * s, a)


def fish(c, x, y, s, t, color=YELLOW, facing=1, a=1.0, phase=0.0):
    """A small-model fish: a little round minnow with a big eye."""
    if a <= 0.004:
        return
    f = facing
    wag = math.sin(t * 10 + phase) * 7 * s
    # tail
    c.poly([(x - f * 26 * s, y), (x - f * 50 * s, y - 18 * s + wag), (x - f * 50 * s, y + 18 * s + wag)],
           fill=color, outline=NAVY, width=3 * s, a=a)
    # body
    c.ellipse((x - 32 * s, y - 22 * s, x + 32 * s, y + 22 * s), fill=color, outline=NAVY, width=3 * s, a=a)
    c.ellipse((x - 22 * s, y + 2 * s, x + 26 * s, y + 18 * s), fill=mix(color, WHITE, 0.45), outline=None, a=a)
    # fin
    c.poly([(x - f * 4 * s, y - 20 * s), (x - f * 18 * s, y - 34 * s), (x - f * 16 * s, y - 16 * s)],
           fill=mix(color, NAVY, 0.15), outline=NAVY, width=2.5 * s, a=a)
    # eye
    ex = x + f * 14 * s
    c.circle((ex, y - 4 * s), 8 * s, fill=NAVY, a=a)
    c.circle((ex - f * 2 * s, y - 7 * s), 3 * s, fill=WHITE, a=a)


SKIN = [(255, 214, 186), (233, 180, 140), (196, 140, 102), (140, 96, 70)]
HAIR = [(60, 40, 30), (30, 26, 34), (150, 90, 50), (90, 70, 60)]
SHIRT = [(255, 120, 150), (110, 200, 160), (255, 196, 80), (150, 140, 255)]


def person(c, x, y, s, idx, a=1.0, nod=0.0):
    """A friendly reviewer: rounded bust, simple hair, dot eyes. idx picks the look."""
    skin, hair, shirt = SKIN[idx % 4], HAIR[(idx * 3) % 4], SHIRT[idx % 4]
    hy = y - 70 * s + nod * 4 * s
    c.rrect((x - 62 * s, y - 10 * s, x + 62 * s, y + 70 * s), 40 * s, fill=shirt, outline=NAVY, width=3.5 * s, a=a)
    c.rrect((x - 12 * s, y - 24 * s, x + 12 * s, y - 2 * s), 6 * s, fill=skin, outline=NAVY, width=3 * s, a=a)
    style = idx % 4
    if style == 1:  # bun
        c.circle((x, hy - 50 * s), 18 * s, fill=hair, outline=NAVY, width=3 * s, a=a)
    if style == 3:  # long hair behind
        c.rrect((x - 44 * s, hy - 30 * s, x + 44 * s, hy + 46 * s), 30 * s, fill=hair, outline=NAVY, width=3 * s, a=a)
    c.circle((x, hy), 40 * s, fill=skin, outline=NAVY, width=3.5 * s, a=a)
    if style == 2:  # cap
        c.poly([(x - 42 * s, hy - 6 * s), (x + 42 * s, hy - 6 * s), (x + 30 * s, hy - 38 * s), (x - 30 * s, hy - 38 * s)],
               fill=hair, outline=NAVY, width=3 * s, a=a)
        c.rrect((x - 10 * s, hy - 12 * s, x + 56 * s, hy - 2 * s), 5 * s, fill=hair, outline=NAVY, width=3 * s, a=a)
    else:  # fringe
        c.arc((x - 42 * s, hy - 42 * s, x + 42 * s, hy + 30 * s), 190, 350, hair, 22 * s, a)
    for sx in (-1, 1):
        c.circle((x + sx * 14 * s, hy + 6 * s), 4.5 * s, fill=NAVY, a=a)
    c.arc((x - 10 * s, hy + 8 * s, x + 10 * s, hy + 24 * s), 20, 160, NAVY, 3 * s, a)
    c.ellipse((x - 30 * s, hy + 14 * s, x - 18 * s, hy + 22 * s), fill=PINK, outline=None, a=a * 0.5)
    c.ellipse((x + 18 * s, hy + 14 * s, x + 30 * s, hy + 22 * s), fill=PINK, outline=None, a=a * 0.5)
