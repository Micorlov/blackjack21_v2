#!/usr/bin/env python3
"""Render the silent 1080x1920 picture of video-01 ("Can you read these cards?") from real app footage:
play-assets/screen-hero.png (still, slow zoom) + the phone region of play-assets/trailer.mp4 (frames in tf/).
Captions and end card are drawn here; voice + music are added afterwards by add_voice_music.py."""
import glob, subprocess, sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont

S = sys.argv[1]                      # scratch dir holding tf/ frames
OUT = sys.argv[2]
REPO = "/Users/micorlov/Documents/GitHub/blackjack21_v2"
FONT = f"{REPO}/Unity/Assets/Resources/Fonts/Sora-Bold.ttf"   # the app's own UI font (read only)
FF = "/Users/micorlov/.local/bin/ffmpeg"
W, H, FPS = 1080, 1920, 30
TOTAL = 24.5

hero = Image.open(f"{REPO}/play-assets/screen-hero.png").convert("RGB").crop((37, 430, 1307, 2688))  # drop baked headline
tf = sorted(glob.glob(f"{S}/tf/*.png"))   # trailer abs 14.8 s onward, 30 fps
icon = Image.open(f"{REPO}/play-assets/icon-512.png").convert("RGBA")

# beats: (start, end, kind, args)
BEATS = [
    (0.0, 4.6, "still", None),
    (4.6, 9.8, "phone", (0.0, (160, 700), 1050)),       # trailer 14.8 -> 20.0: 14 hard, hit, 17 (trailer cuts to a new hand at 20.0)
    (9.8, 16.6, "phone", (5.2, (160, 996), 1254)),      # trailer 20.0 -> 26.8: dealer draws, busts, sweep
    (16.6, 19.6, "phone", (12.0, (450, 996), 1037)),    # trailer 26.8 -> 29.5: result panel close-up
    (19.6, TOTAL, "end", None),
]
# captions: (start, end, text) - same words as the voiceover beats
CAPS = [
    (0.0, 2.0, "Can you read\nthese cards?"),
    (2.0, 4.6, "Big, clear cards,\nmade for easy reading"),
    (4.7, 7.6, "Your total is\nalways on screen"),
    (7.6, 9.8, "Take a card...\nseventeen"),
    (9.8, 12.8, "Four players and the\ndealer, one table"),
    (12.8, 16.6, "The dealer busts, and\nyou sweep the pot!"),
    (16.7, 19.6, "Play chips only,\njust for fun"),
]

font_cap = ImageFont.truetype(FONT, 72)


def text_block(draw, xy_center_top, text, font, fill, stroke=0, spacing=14):
    bbox = draw.multiline_textbbox((0, 0), text, font=font, align="center", spacing=spacing, stroke_width=stroke)
    w = bbox[2] - bbox[0]
    x = xy_center_top[0] - w // 2 - bbox[0]
    draw.multiline_text((x, xy_center_top[1] - bbox[1]), text, font=font, fill=fill, align="center",
                        spacing=spacing, stroke_width=stroke, stroke_fill=(0, 0, 0))
    return bbox[3] - bbox[1]


def caption_layer(text):
    layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    bbox = d.multiline_textbbox((0, 0), text, font=font_cap, align="center", spacing=14, stroke_width=3)
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    assert tw <= W - 80, f"caption too wide: {text!r} {tw}"
    top = 268  # safe zone starts ~250 px from the top
    d.rounded_rectangle((W // 2 - tw // 2 - 34, top - 26, W // 2 + tw // 2 + 34, top + th + 30), 24, fill=(8, 20, 15, 215))
    text_block(d, (W // 2, top), text, font_cap, (255, 255, 255), stroke=3)
    assert top + th + 30 < 1520
    return layer


CAP_LAYERS = [(a, b, caption_layer(t)) for a, b, t in CAPS]


def blurred_bg(img):
    bg = img.resize((W, int(W * img.height / img.width))) if img.width / img.height < W / H else img.resize((int(H * img.width / img.height), H))
    l, t = (bg.width - W) // 2, (bg.height - H) // 2
    bg = bg.crop((l, t, l + W, t + H)).filter(ImageFilter.GaussianBlur(28))
    return Image.blend(bg, Image.new("RGB", (W, H), (4, 14, 10)), 0.55)


def frame_still(t):
    p = t / 4.6
    z = 1.0 + 0.22 * (p * p * (3 - 2 * p))           # eased zoom toward the hero hand
    cw, ch = hero.width / z, hero.width / z * H / W
    e = (z - 1) / 0.22
    cx0 = hero.width / 2 + (645 - hero.width / 2) * e    # drift toward the hero cards (5 + 9)
    cy0 = hero.height / 2 + (1050 - hero.height / 2) * e
    l = min(max(cx0 - cw / 2, 0), hero.width - cw)
    tp = min(max(cy0 - ch / 2, 0), hero.height - ch)
    return hero.resize((W, H), Image.LANCZOS, box=(l, tp, l + cw, tp + ch))


def frame_phone(t, start, args):
    off, (y0, y1), hh = args
    idx = min(int((off + (t - start)) * FPS), len(tf) - 1)
    src = Image.open(tf[idx]).convert("RGB")
    img = src.crop((0, y0, src.width, y1))
    ww = int(img.width * hh / img.height)
    img = img.resize((ww, hh), Image.LANCZOS).filter(ImageFilter.UnsharpMask(2, 60, 2))
    canvas = blurred_bg(src)
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, ww - 1, hh - 1), 24, fill=255)
    canvas.paste(img, ((W - ww) // 2, 470), mask)
    return canvas


END_BG = blurred_bg(hero)


def end_card():
    c = END_BG.copy().convert("RGBA")
    d = ImageDraw.Draw(c)
    ic = icon.resize((330, 330), Image.LANCZOS)
    m = Image.new("L", ic.size, 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, 329, 329), 72, fill=255)
    c.paste(ic, ((W - 330) // 2, 290), m)
    y = 660
    y += text_block(d, (W // 2, y), "Blackjack 21\nBig Cards Offline", ImageFont.truetype(FONT, 92), (255, 255, 255), stroke=2) + 60
    f = ImageFont.truetype(FONT, 62)
    label = "Free on Google Play"
    bw = d.textlength(label, font=f)
    d.rounded_rectangle((W // 2 - bw // 2 - 44, y - 22, W // 2 + bw // 2 + 44, y + 92), 57, fill=(1, 135, 95))
    text_block(d, (W // 2, y), label, f, (255, 255, 255))
    y += 150
    y += text_block(d, (W // 2, y), "Search: Blackjack 21 Big Cards", ImageFont.truetype(FONT, 50), (233, 196, 106)) + 50
    text_block(d, (W // 2, y), "Virtual chips only. No real money. 18+", ImageFont.truetype(FONT, 38), (220, 220, 220))
    assert y + 50 < 1520, y
    return c.convert("RGB")


END = end_card()


def render(t):
    for a, b, kind, args in BEATS:
        if a <= t < b or (kind == "end" and t >= a):
            if kind == "still":
                f = frame_still(t)
            elif kind == "phone":
                f = frame_phone(t, a, args)
            else:
                f = END
            break
    f = f.convert("RGBA")
    for a, b, layer in CAP_LAYERS:
        if a <= t < b:
            f.alpha_composite(layer)
    return f.convert("RGB")


ff = subprocess.Popen([FF, "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{W}x{H}", "-r", str(FPS),
                       "-i", "-", "-c:v", "libx264", "-preset", "slow", "-crf", "21", "-pix_fmt", "yuv420p",
                       "-movflags", "+faststart", OUT], stdin=subprocess.PIPE)
n = int(TOTAL * FPS)
for i in range(n):
    ff.stdin.write(render(i / FPS).tobytes())
ff.stdin.close()
sys.exit(ff.wait())
