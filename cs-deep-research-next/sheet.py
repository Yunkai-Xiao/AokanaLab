"""Mascot concept sheet: hero pose, expressions, small-size logo marks, friends, palette.

Usage: python sheet.py out.png
"""
import sys

import numpy as np
from PIL import Image, ImageDraw

from engine import Canvas, W, H, S, NAVY, WHITE, PINK, YELLOW, MINT, font, panel
from mascot import octopus, fish, BODY, BODY_DARK, BODY_LIGHT


def sea(w, h, top=(84, 190, 255), bottom=(22, 70, 170)):
    v = np.linspace(0, 1, h, dtype=np.float32)[:, None]
    rgb = np.array(top, np.float32) * (1 - v) + np.array(bottom, np.float32) * v
    return Image.fromarray(np.repeat(rgb[:, None, :], w, 1).astype(np.uint8), "RGB")


def logo_mark(size, fg, bg):
    """Flat one-colour mark: dome, four arm bumps, two big eyes, the lamp. Built to survive 32 px."""
    big = 512
    im = Image.new("RGBA", (big, big), bg + (255,) if bg else (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx = big / 2
    d.ellipse([cx - 190, 70, cx + 190, 400], fill=fg)
    for i, x in enumerate((-135, -45, 45, 135)):
        d.rounded_rectangle([cx + x - 42, 300, cx + x + 42, 470 - abs(x) * 0.25], radius=42, fill=fg)
    eye_bg = bg if bg else (255, 255, 255)
    for sx in (-1, 1):
        d.ellipse([cx + sx * 80 - 44, 200, cx + sx * 80 + 44, 300], fill=eye_bg)
        d.ellipse([cx + sx * 80 - 22, 222, cx + sx * 80 + 6, 252], fill=fg)
    d.ellipse([cx - 40, 34, cx + 40, 114], fill=YELLOW)
    return im.resize((size, size), Image.LANCZOS)


def main(out):
    img = Image.new("RGB", (W * S, H * S), (238, 245, 255))
    c = Canvas(img)
    c.text("CS Deep Research  ·  Mascot concept", (90, 86), font("bold", 44), NAVY, anchor="lm")
    c.text("A deep-sea octopus with a head lamp: eight arms for parallel work, a lamp for finding insight in the dark.",
           (90, 136), font("semi", 22), (80, 92, 130), anchor="lm")

    # hero, in its element
    hx0, hy0, hx1, hy1 = 90, 190, 930, 880
    c.rrect((hx0 + 10, hy0 + 10, hx1 + 10, hy1 + 10), 26, fill=NAVY, outline=None)
    bg = sea((hx1 - hx0) * S, (hy1 - hy0) * S)
    mask = Image.new("L", bg.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, bg.size[0] - 1, bg.size[1] - 1], radius=26 * S, fill=255)
    img.paste(bg, (hx0 * S, hy0 * S), mask)
    c.rrect((hx0, hy0, hx1, hy1), 26, outline=NAVY, width=4)
    for i, (bx, by, r) in enumerate([(180, 300, 10), (220, 380, 6), (820, 260, 12), (860, 340, 7), (780, 420, 5)]):
        c.circle((bx, by), r, fill=None, outline=WHITE, width=2.5, a=0.8)
    octopus(c, 470, 500, 1.4, 0.6, expr="happy", lamp=1.0, lamp_dir=(0.55, 1.0), glass=True, beam=0.62)
    for k, (fx, fy, col) in enumerate([(700, 760, YELLOW), (780, 800, MINT), (650, 820, PINK)]):
        fish(c, fx, fy, 0.9, 0.3 + k, col, facing=-1, phase=k)
    c.text("Small models: a school of fish it trains, with people's help", (hx0 + 30, hy1 - 32), font("semi", 20),
           WHITE, anchor="lm", stroke=3)

    # expressions
    labels = [("Happy", "happy", (0, 0), 0.0), ("Curious", "normal", (10, -6), 0.8),
              ("Focused", "focused", (0, 4), 0.0), ("Surprised", "surprised", (0, 0), 0.0)]
    for i, (name, expr, look, lamp) in enumerate(labels):
        cx = 1150 + (i % 2) * 340
        cy = 330 + (i // 2) * 280
        panel(c, (cx - 150, cy - 130, cx + 150, cy + 130), shadow=6)
        octopus(c, cx, cy - 22, 0.55, 0.15, expr=expr, look=look, lamp=lamp, lamp_dir=(0.5, 1), beam=0.28)
        c.text(name, (cx, cy + 110), font("bold", 22), NAVY)

    # small-size marks
    c.text("Logo mark at 128 / 64 / 32 px", (1000, 770), font("bold", 22), NAVY, anchor="lm")
    x = 1000
    for fg, bgc in ((BODY, None), (WHITE, BODY)):
        for size in (128, 64, 32):
            m = logo_mark(size * S, fg, bgc)
            img.paste(m, (x * S, 800 * S), m)
            x += size + 24
        x += 20

    # palette
    sw = [("Deep blue", BODY), ("Shadow", BODY_DARK), ("Glow", BODY_LIGHT), ("Ink", NAVY), ("Lamp", YELLOW),
          ("Blush", PINK)]
    for i, (name, col) in enumerate(sw):
        x = 90 + i * 140
        c.rrect((x, 920, x + 120, 980), 12, fill=col, outline=NAVY, width=3)
        c.text(name, (x, 1000), font("bold", 16), NAVY, anchor="lm")
        c.text(f"#{col[0]:02X}{col[1]:02X}{col[2]:02X}", (x, 1024), font("mono", 14), (90, 100, 130), anchor="lm")

    img.reduce(S).save(out)
    print("wrote", out)


if __name__ == "__main__":
    main(sys.argv[1])
