#!/usr/bin/env python3
"""Render the silent 1080x1920 picture of video-02 ("12 against a 2: hit or stand?") from ONE real hand.
Usage: video-02-build.py RECORDING.mp4 SCRATCH_DIR OUT.mp4  (recording: 1080x2400 emulator screenrecord, 26 s)
The end card is video-01's last frame. Voice + music are added afterwards by add_voice_music.py."""
import glob, os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont, ImageOps

REC, S, OUT = sys.argv[1:4]
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, f"{HERE}/..")
from brand_banner import brand_banner
FONT = f"{HERE}/../../Unity/Assets/Resources/Fonts/Sora-Bold.ttf"
FF, W, H, FPS, TOTAL = "ffmpeg", 1080, 1920, 30, 20.7
SRC0 = 9.0  # first recording second used

os.makedirs(f"{S}/v2", exist_ok=True)
subprocess.run([FF, "-v", "error", "-y", "-ss", str(SRC0), "-i", REC, "-vf", f"fps={FPS}", f"{S}/v2/%04d.png"], check=True)
subprocess.run([FF, "-v", "error", "-y", "-sseof", "-0.5", "-i", f"{HERE}/../2026-12-05/video-01.mp4", "-frames:v", "1",
                f"{S}/end.png"], check=True)
frames, end = sorted(glob.glob(f"{S}/v2/*.png")), Image.open(f"{S}/end.png").convert("RGB")

# (ad start, ad end, recording start, speed): one hand, in order; only waiting time is slowed or skipped
CUTS = [(0.0, 5.2, 9.0, 0.5), (5.2, 8.4, 11.6, 1.0), (8.4, 12.2, 16.4, 1.0), (12.2, 16.2, 20.4, 1.0)]
# camera: (ad time, zoom, top of the window in recording pixels), eased in between
CAM = [(0.0, 1.0, -70), (2.6, 1.04, -40), (3.6, 1.3, 600), (7.9, 1.3, 600), (8.6, 1.0, -70), (12.2, 1.0, -70), (13.0, 1.0, 240)]
PAD = 100  # dark rows above the recording, so the game can sit lower than its own top edge
CAPS = [(0.0, 2.8, "12 against a 2.\nHit or stand?"), (2.8, 5.2, "Big cards.\nClear totals."),
        (5.2, 8.7, "Hit... a nine.\nTwenty-one!"),
        (8.7, 10.9, "The dealer has eight,\nand draws..."), (10.9, 12.4, "Nineteen."), (12.4, 16.2, "You win, and you\ntake the sweep pot!")]


def caption(text):
    layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d, font = ImageDraw.Draw(layer), ImageFont.truetype(FONT, 62)
    for y in range(460):  # fade the app header out behind the banner
        d.line((0, y, W, y), fill=(8, 12, 10, int(250 * min(1, (460 - y) / 50))))
    x0, y0, x1, y1 = d.multiline_textbbox((W // 2, 418), text, font=font, anchor="ma", align="center", spacing=8)
    assert x0 > 70 and x1 < W - 70 and y1 < 600, text
    d.rounded_rectangle((x0 - 36, y0 - 22, x1 + 36, y1 + 24), 24, fill=(8, 20, 15, 250))
    d.multiline_text((W // 2, 418), text, font=font, fill="white", anchor="ma", align="center", spacing=8)
    layer.alpha_composite(brand_banner())
    return layer


CAPS = [(a, b, caption(t)) for a, b, t in CAPS]


def camera(t):
    for (a, za, ya), (b, zb, yb) in zip(CAM, CAM[1:]):
        if t < b:
            p = max(0, (t - a) / (b - a)); p = p * p * (3 - 2 * p)
            return za + (zb - za) * p, ya + (yb - ya) * p
    return CAM[-1][1:]


def render(t):
    cut = next((c for c in CUTS if c[0] <= t < c[1]), None)
    if not cut:
        return end
    src = Image.open(frames[min(int((cut[2] - SRC0 + (t - cut[0]) * cut[3]) * FPS), len(frames) - 1)]).convert("RGB")
    src = ImageOps.expand(src, (0, PAD, 0, 0), (8, 12, 10))
    z, y0 = camera(t)
    y0 += PAD
    x0 = (W - W / z) / 2
    img = src.resize((W, H), Image.LANCZOS, box=(x0, y0, x0 + W / z, y0 + H / z)).convert("RGBA")
    img.alpha_composite(next(l for a, b, l in CAPS if a <= t < b))
    return img.convert("RGB")


ff = subprocess.Popen([FF, "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{W}x{H}", "-r", str(FPS), "-i", "-",
                       "-c:v", "libx264", "-preset", "slow", "-crf", "20", "-pix_fmt", "yuv420p", "-movflags", "+faststart", OUT],
                      stdin=subprocess.PIPE)
for i in range(int(TOTAL * FPS)):
    ff.stdin.write(render(i / FPS).tobytes())
ff.stdin.close()
sys.exit(ff.wait())
