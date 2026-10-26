"""Character concept sheet for the CS Deep Research mascot.

Usage: python character_sheet.py out.png
"""
import sys

from PIL import Image, ImageDraw

from engine import Canvas, W, H, S, NAVY, WHITE, PINK, YELLOW, font, panel
from character import character, HAIR, HAIR_TIP, COAT, SKIN, TIE, IRIS


def icon(size, bg=(66, 136, 255)):
    """Head-and-shoulders avatar, drawn big and scaled down to check it still reads."""
    big = 640
    im = Image.new("RGB", (big * S, big * S), bg)
    c = Canvas(im)
    c.circle((big / 2, big / 2), big / 2 - 4, fill=bg, outline=None)
    character(c, big / 2, big / 2 + 34, 1.32, 0.3, expr="happy", body=False, blink=False)
    mask = Image.new("L", im.size, 0)
    ImageDraw.Draw(mask).ellipse([0, 0, im.size[0] - 1, im.size[1] - 1], fill=255)
    out = Image.new("RGBA", im.size, (0, 0, 0, 0))
    out.paste(im, (0, 0), mask)
    return out.resize((size * S, size * S), Image.LANCZOS)


def main(out):
    img = Image.new("RGB", (W * S, H * S), (238, 245, 255))
    c = Canvas(img)
    c.text("CS Deep Research  ·  Character concept", (90, 80), font("bold", 44), NAVY, anchor="lm")
    c.text("An original chibi researcher: support headset, deep-blue hair with cyan tips, a lantern clip for "
           "finding insight.", (90, 128), font("semi", 22), (80, 92, 130), anchor="lm")

    # three poses
    poses = [("Researching", dict(expr="focused", pose="hold", glass=True, lamp=1.0, look=(8, 0))),
             ("Found it!", dict(expr="happy", pose="cheer", lamp=0.6)),
             ("Over here", dict(expr="wink", pose="point"))]
    for i, (name, kw) in enumerate(poses):
        cx = 240 + i * 345
        panel(c, (cx - 165, 180, cx + 165, 760), shadow=8)
        character(c, cx, 334, 0.84, 0.4, **kw)
        c.text(name, (cx, 726), font("bold", 24), NAVY)

    # expressions
    exprs = [("Happy", "happy"), ("Curious", "normal"), ("Focused", "focused"), ("Surprised", "surprised"),
             ("Worried", "worried"), ("Wink", "wink")]
    for i, (name, e) in enumerate(exprs):
        cx = 1200 + (i % 3) * 230
        cy = 290 + (i // 3) * 250
        panel(c, (cx - 100, cy - 110, cx + 100, cy + 120), shadow=6)
        character(c, cx, cy - 6, 0.62, 0.3, expr=e, body=False, blink=False, look=(6, -4) if e == "normal" else (0, 0))
        c.text(name, (cx, cy + 96), font("bold", 20), NAVY)

    # avatar at small sizes
    c.text("Avatar at 128 / 64 / 32 px", (1100, 810), font("bold", 22), NAVY, anchor="lm")
    x = 1100
    for size in (128, 64, 32):
        m = icon(size)
        img.paste(m, (x * S, 840 * S), m)
        x += size + 28

    # palette
    sw = [("Hair", HAIR), ("Tips", HAIR_TIP), ("Coat", COAT), ("Eyes", IRIS), ("Tie", TIE), ("Lantern", YELLOW),
          ("Skin", SKIN), ("Ink", NAVY)]
    for i, (name, col) in enumerate(sw):
        x = 90 + i * 118
        c.rrect((x, 830, x + 100, 890), 12, fill=col, outline=NAVY, width=3)
        c.text(name, (x, 912), font("bold", 16), NAVY, anchor="lm")
        c.text(f"#{col[0]:02X}{col[1]:02X}{col[2]:02X}", (x, 936), font("mono", 14), (90, 100, 130), anchor="lm")
    c.text("Original design: no whale fins, tail or maid outfit, so it stays clear of community DeepSeek fan art.",
           (90, 1000), font("semi", 18), (90, 100, 130), anchor="lm")

    img.reduce(S).save(out)
    print("wrote", out)


if __name__ == "__main__":
    main(sys.argv[1])
