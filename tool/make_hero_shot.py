"""Hero store shot: the real table capture in play-assets/screen-01.png, zoomed so the cards fill the frame,
under the same caption band style as tool/make_store_shots.py. Usage: hero.py SCREEN01 OUT"""
import sys
from PIL import Image, ImageDraw, ImageFont
W, H, BAND = 1344, 2688, 420
GOLD, WHITE = (232, 182, 76), (255, 255, 255)
src = Image.open(sys.argv[1]).convert("RGB")
assert src.size == (W, H), src.size
crop = src.crop((120, 790, 1224, 2652))            # dealer card + hero hand + action buttons
s = W / crop.width
big = crop.resize((W, int(crop.height * s)), Image.LANCZOS)
canvas = Image.new("RGB", (W, H), (7, 39, 29))
canvas.paste(big.crop((0, 0, W, min(big.height, H - BAND))), (0, BAND))
d = ImageDraw.Draw(canvas)
f = ImageFont.truetype("/System/Library/Fonts/Helvetica.ttc", 112, index=1)
for text, y, col in (("BIG CARDS", 70, WHITE), ("Free blackjack, offline", 214, GOLD)):
    w = d.textbbox((0, 0), text, font=f)[2]
    d.text(((W - w) // 2, y), text, font=f, fill=col)
canvas.save(sys.argv[2], optimize=True)
print(sys.argv[2], canvas.size)
