"""The CS Deep Research character: an original chibi researcher with a support headset.

Deep-blue hair fading to cyan at the tips, a small glowing lantern hair clip (finding insight),
an explorer's short coat, and a magnifying glass. Deliberately avoids any whale motifs.
"""
import math

from engine import NAVY, WHITE, PINK, YELLOW, CYAN, lerp, mix

HAIR = (56, 96, 210)
HAIR_DARK = (36, 64, 156)
HAIR_TIP = (96, 210, 255)
SKIN = (255, 228, 210)
SKIN_SHADE = (246, 196, 180)
COAT = (36, 56, 120)
COAT_LIGHT = (62, 92, 176)
IRIS = (38, 92, 210)
IRIS_LIGHT = (110, 220, 255)
TIE = (96, 210, 255)


def bez(p0, p1, p2, p3, n=14):
    pts = []
    for i in range(n + 1):
        u = i / n
        a, b, c_, d = (1 - u) ** 3, 3 * (1 - u) ** 2 * u, 3 * (1 - u) * u ** 2, u ** 3
        pts.append((a * p0[0] + b * p1[0] + c_ * p2[0] + d * p3[0], a * p0[1] + b * p1[1] + c_ * p2[1] + d * p3[1]))
    return pts


def path(*segs):
    """Join cubic segments [(p0, p1, p2, p3), ...] and straight points into one polygon (local units)."""
    pts = []
    for s in segs:
        if len(s) == 4 and isinstance(s[0], tuple):
            pts += bez(*s)[(1 if pts else 0):]
        else:
            pts.append(s)
    return pts


def _T(x, y, s, mirror=1):
    return lambda pts: [(x + px * s * mirror, y + py * s) for px, py in pts]


def _arm(c, T, s, shoulder, hand, a, sleeve=COAT):
    (sx, sy), (hx, hy) = T([shoulder, hand])
    mx, my = (sx + hx) / 2 + (hy - sy) * 0.12, (sy + hy) / 2 - (hx - sx) * 0.12
    pts = bez((sx, sy), (mx, my), (mx, my), (hx, hy), 10)
    c.line(pts, NAVY, 30 * s, a)
    c.line(pts, sleeve, 22 * s, a)
    c.circle((hx, hy), 17 * s, fill=SKIN, outline=NAVY, width=3.5 * s, a=a)


def character(c, x, y, s, t, expr="normal", look=(0, 0), pose="idle", glass=False, lamp=0.0, a=1.0,
              body=True, blink=True):
    """Draw the character with the head centre at (x, y). s=1 gives a head about 240 px wide.

    expr: normal, happy, focused, surprised, worried, wink
    pose: idle, cheer, point, hold, wave
    """
    if a <= 0.004 or s <= 0.01:
        return
    T = _T(x, y, s)
    sway = math.sin(t * 2.0) * 3

    # ---- body (drawn first, the head overlaps the neck) ----
    if body:
        poses = {
            "idle": ((-70, 160), (-92, 262), (70, 160), (92, 262)),
            "cheer": ((-70, 158), (-176, 70), (70, 158), (176, 70)),
            "point": ((-70, 160), (-92, 262), (70, 156), (170, 128)),
            "hold": ((-70, 160), (-92, 262), (70, 160), (104, 214)),
            "wave": ((-70, 160), (-92, 262), (70, 156), (176, 66 + 14 * math.sin(t * 8))),
        }
        ls, lh, rs, rh = poses.get(pose, poses["idle"])
        # legs and boots
        for sx in (-1, 1):
            c.rrect(T([(sx * 34 - 16, 280)])[0] + T([(sx * 34 + 16, 350)])[0], 10 * s, fill=WHITE, width=3.5 * s, a=a)
            bx0, by0 = T([(sx * 34 - 22, 336)])[0]
            bx1, by1 = T([(sx * 34 + 22 + sx * 6, 366)])[0]
            c.rrect((min(bx0, bx1), by0, max(bx0, bx1), by1), 12 * s, fill=COAT, width=3.5 * s, a=a)
        # back arm (left) behind the coat
        _arm(c, T, s, ls, lh, a)
        # coat
        coat = T(path(((-58, 132), (-80, 170), (-108, 240), (-116, 296)),
                      ((-116, 296), (-60, 310), (60, 310), (116, 296)),
                      ((116, 296), (108, 240), (80, 170), (58, 132))))
        c.poly(coat, fill=COAT, outline=NAVY, width=4 * s, a=a)
        c.poly(T([(-10, 150), (-38, 300), (-74, 300), (-50, 156)]), fill=COAT_LIGHT, a=a * 0.55)
        hem = T(path(((-116, 296), (-60, 310), (60, 310), (116, 296)), ((116, 296), (118, 284), (118, 284), (112, 282)),
                     ((112, 282), (60, 294), (-60, 294), (-112, 282)), ((-112, 282), (-118, 284), (-118, 284), (-116, 296))))
        c.poly(hem, fill=WHITE, outline=NAVY, width=3 * s, a=a)
        for sx in (-1, 1):
            c.poly(_T(x, y, s, sx)([(34, 130), (58, 132), (40, 196), (22, 168)]), fill=WHITE, outline=NAVY,
                   width=3 * s, a=a)
        # shirt V and tie
        c.poly(T([(-34, 132), (34, 132), (0, 196)]), fill=WHITE, outline=NAVY, width=3 * s, a=a)
        c.poly(T([(-12, 150), (12, 150), (8, 196), (0, 206), (-8, 196)]), fill=TIE, outline=NAVY, width=3 * s, a=a)
        # coat buttons + pocket
        for by in (232, 266):
            c.circle(T([(30, by)])[0], 5 * s, fill=YELLOW, outline=NAVY, width=2 * s, a=a)
        # front arm
        _arm(c, T, s, rs, rh, a)
        if glass:
            hx, hy = T([rh])[0]
            gx, gy = hx + 34 * s, hy - 40 * s
            c.line([(hx, hy), (gx - 16 * s, gy + 16 * s)], (120, 80, 50), 9 * s, a)
            c.circle((gx, gy), 32 * s, fill=(206, 238, 255), outline=NAVY, width=6 * s, a=a * 0.9)
            c.arc((gx - 22 * s, gy - 22 * s, gx + 22 * s, gy + 22 * s), 200, 260, WHITE, 5 * s, a)
        # neck
        c.rrect(T([(-16, 100)])[0] + T([(16, 138)])[0], 6 * s, fill=SKIN_SHADE, width=3 * s, a=a)

    # ---- back hair ----
    back = T(path(((-118, 40), (-134, -80), (-74, -132), (0, -132)),
                  ((0, -132), (74, -132), (134, -80), (118, 40)),
                  ((118, 40), (126, 96), (124, 126), (112, 150)),
                  ((112, 150), (90, 132), (70, 120), (52, 116)),
                  (0, 124),
                  ((-52, 116), (-70, 120), (-90, 132), (-112, 150)),
                  ((-112, 150), (-124, 126), (-126, 96), (-118, 40))))
    c.poly(back, fill=HAIR_DARK, outline=NAVY, width=4.5 * s, a=a)

    # ---- face ----
    face = T(path(((-102, 4), (-104, -60), (-60, -100), (0, -100)),
                  ((0, -100), (60, -100), (104, -60), (102, 4)),
                  ((102, 4), (100, 62), (48, 106), (0, 112)),
                  ((0, 112), (-48, 106), (-100, 62), (-102, 4))))
    c.poly(face, fill=SKIN, outline=NAVY, width=4.5 * s, a=a)

    # ---- eyes ----
    lx, ly = look
    if blink and expr == "normal" and (t % 3.6) < 0.12:
        expr = "blink"
    for sx in (-1, 1):
        ex, ey = T([(sx * 44 + lx, 30 + ly)])[0]
        if expr in ("normal", "focused", "worried", "surprised") or (expr == "wink" and sx < 0):
            w_, h_ = (34, 44) if expr != "surprised" else (27, 33)
            c.ellipse((ex - w_ * s / 2 * 1.0 - 0.0, ey - h_ * s / 2 * 1.0 - 4 * s, ex + w_ * s / 2, ey + h_ * s / 2),
                      fill=IRIS, outline=NAVY, width=3 * s, a=a)
            c.ellipse((ex - 10 * s, ey + 1 * s, ex + 10 * s, ey + h_ * s / 2 - 3 * s), fill=IRIS_LIGHT, outline=None,
                      a=a * 0.9)
            c.ellipse((ex - 6 * s, ey - 9 * s, ex + 6 * s, ey + 5 * s), fill=NAVY, outline=None, a=a)
            c.circle((ex - 7 * s, ey - 11 * s), 8.5 * s, fill=WHITE, a=a)
            c.circle((ex + 6 * s, ey + 9 * s), 3 * s, fill=WHITE, a=a)
            # upper lash line with a little outer flick
            c.arc((ex - 21 * s, ey - 30 * s, ex + 21 * s, ey + 16 * s), 200, 340, NAVY, 5.5 * s, a)
            fx = ex + sx * 19 * s
            c.line([(fx, ey - 14 * s), (fx + sx * 9 * s, ey - 20 * s)], NAVY, 4 * s, a)
        elif expr == "blink":
            c.arc((ex - 16 * s, ey - 10 * s, ex + 16 * s, ey + 12 * s), 20, 160, NAVY, 5 * s, a)
        elif expr in ("happy", "wink"):
            c.arc((ex - 16 * s, ey - 4 * s, ex + 16 * s, ey + 22 * s), 200, 340, NAVY, 6 * s, a)
        # brows
        by = ey - 34 * s
        if expr == "focused":
            c.line([(ex - 14 * s, by + (4 if sx > 0 else -4) * s), (ex + 14 * s, by + (-4 if sx > 0 else 4) * s)],
                   HAIR_DARK, 5 * s, a)
        elif expr == "worried":
            c.line([(ex - 14 * s, by + (-4 if sx > 0 else 4) * s), (ex + 14 * s, by + (4 if sx > 0 else -4) * s)],
                   HAIR_DARK, 5 * s, a)
    # blush with little hatch lines
    for sx in (-1, 1):
        bx, by = T([(sx * 62, 62)])[0]
        c.ellipse((bx - 17 * s, by - 7 * s, bx + 17 * s, by + 7 * s), fill=PINK, outline=None, a=a * 0.45)
        for k in (-1, 0, 1):
            c.line([(bx + k * 7 * s - 3 * s, by + 3 * s), (bx + k * 7 * s + 3 * s, by - 3 * s)], (240, 120, 150), 2 * s,
                   a * 0.7)
    # mouth
    mx, my = T([(0, 76)])[0]
    if expr in ("happy", "wink"):
        c.poly([(mx - 13 * s, my - 4 * s), (mx + 13 * s, my - 4 * s), (mx + 6 * s, my + 10 * s), (mx - 6 * s, my + 10 * s)],
               fill=(236, 92, 120), outline=NAVY, width=3 * s, a=a)
    elif expr == "surprised":
        c.ellipse((mx - 7 * s, my - 6 * s, mx + 7 * s, my + 10 * s), fill=(236, 92, 120), outline=NAVY, width=3 * s, a=a)
    elif expr == "worried":
        c.arc((mx - 10 * s, my, mx + 10 * s, my + 14 * s), 200, 340, NAVY, 3.5 * s, a)
    else:
        c.arc((mx - 10 * s, my - 10 * s, mx + 10 * s, my + 6 * s), 30, 150, NAVY, 3.5 * s, a)

    # ---- side locks framing the face, cyan at the tips ----
    for sx in (-1, 1):
        lock = _T(x, y, s, sx)(path(((94, -40), (116, 10), (114, 90), (104, 152)),
                                    ((104, 152), (98, 128), (94, 98), (92, 60)),
                                    ((92, 60), (90, 20), (86, -10), (80, -30))))
        c.poly(lock, fill=HAIR, outline=NAVY, width=4 * s, a=a)
        tip = _T(x, y, s, sx)(path(((110, 112), (109, 128), (106, 140), (104, 152)),
                                   ((104, 152), (99, 136), (96, 122), (94, 108))))
        c.poly(tip, fill=HAIR_TIP, a=a * 0.9)

    # ---- bangs ----
    tips = [(112, 22), (82, 4), (46, 10), (6, 6), (-34, 10), (-74, 4), (-110, 20)]
    valleys = [(100, -26), (64, -34), (26, -40), (-14, -40), (-54, -34), (-94, -26)]
    edge = []
    for i in range(len(valleys)):
        (tx0, ty0), (vx, vy), (tx1, ty1) = tips[i], valleys[i], tips[i + 1]
        # each lock: from a tip up into the valley and back down to the next tip, bowed like a strand
        edge += bez((tx0, ty0), (tx0 - 4, ty0 - 24), (vx + 8, vy + 2), (vx, vy), 6)[1:]
        edge += bez((vx, vy), (vx - 8, vy + 2), (tx1 + 10, ty1 - 30), (tx1, ty1), 6)[1:]
    bangs = T(path(((-110, 22), (-130, -70), (-70, -128), (0, -126)),
                   ((0, -126), (70, -128), (130, -70), (112, 26))) + edge)
    c.poly(bangs, fill=HAIR, outline=NAVY, width=4.5 * s, a=a)
    for k, (sx_, ex_) in enumerate(((-60, -40), (-10, -6), (40, 30))):
        strand = T(bez((sx_ * 0.4, -118), (sx_ * 0.7, -90), (ex_, -50), (ex_ + (6 if k else -6), -26), 8))
        c.line(strand, HAIR_DARK, 3 * s, a * 0.8)
    # hair shine band
    c.arc(T([(-80, -110)])[0] + T([(80, 10)])[0], 200, 255, (120, 160, 255), 7 * s, a * 0.8)
    # ahoge
    ah = T(bez((6, -122), (20, -170), (60, -176), (52, -150), 10))
    c.line(ah, NAVY, 13 * s, a)
    c.line(ah, HAIR, 7 * s, a)

    # ---- headset ----
    c.arc(T([(-128, -142)])[0] + T([(128, 96)])[0], 198, 342, NAVY, 13 * s, a)
    c.arc(T([(-128, -142)])[0] + T([(128, 96)])[0], 200, 340, (230, 236, 250), 6 * s, a)
    for sx in (-1, 1):
        ex, ey = T([(sx * 124, 12)])[0]
        c.rrect((ex - 19 * s, ey - 30 * s, ex + 19 * s, ey + 30 * s), 16 * s, fill=WHITE, width=4 * s, a=a)
        c.circle((ex, ey), 10 * s, fill=CYAN, outline=NAVY, width=2.5 * s, a=a)
    mic = T(bez((-118, 36), (-112, 92), (-70, 100), (-40, 92), 12))
    c.line(mic, NAVY, 7 * s, a)
    c.line(mic, (230, 236, 250), 3 * s, a)
    c.circle(mic[-1], 8 * s, fill=PINK, outline=NAVY, width=2.5 * s, a=a)

    # ---- lantern hair clip ----
    lx_, ly_ = T([(74, -78)])[0]
    if lamp > 0.01:
        for k in range(4):
            c.circle((lx_, ly_), (22 + k * 14) * s, fill=(255, 236, 150), a=0.12 * lamp * a)
    c.rrect((lx_ - 11 * s, ly_ - 20 * s, lx_ + 11 * s, ly_ - 13 * s), 3 * s, fill=NAVY, outline=None, a=a)
    c.rrect((lx_ - 12 * s, ly_ - 14 * s, lx_ + 12 * s, ly_ + 16 * s), 8 * s, fill=YELLOW, width=3.5 * s, a=a)
    c.rrect((lx_ - 6 * s, ly_ - 7 * s, lx_ + 6 * s, ly_ + 9 * s), 4 * s, fill=mix((255, 250, 220), WHITE, lamp),
            outline=None, a=a)
