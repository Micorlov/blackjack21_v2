"""The icon banner every Blackjack 21 video carries on all gameplay frames: app icon + store name + "Free on Google Play".
Use: frame.alpha_composite(brand_banner()) on a 1080x1920 RGBA frame. It fills y 250-380; captions start at y 400."""
import os
from PIL import Image, ImageDraw, ImageFont

REPO = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
FONT = f"{REPO}/Unity/Assets/Resources/Fonts/Sora-Bold.ttf"
ICON = f"{REPO}/play-assets/icon-512.png"


def brand_banner():
    layer = Image.new("RGBA", (1080, 1920), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    d.rounded_rectangle((90, 250, 990, 380), 28, fill=(8, 20, 15, 255), outline=(233, 196, 106), width=3)
    icon = Image.open(ICON).convert("RGB").resize((110, 110), Image.LANCZOS)
    mask = Image.new("L", (440, 440), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, 439, 439), 96, fill=255)
    layer.paste(icon, (102, 260), mask.resize((110, 110), Image.LANCZOS))
    name = ImageFont.truetype(FONT, 44)
    assert 236 + d.textlength("Blackjack 21 Big Cards Offline", font=name) < 975
    d.text((236, 290), "Blackjack 21 Big Cards Offline", font=name, fill="white", anchor="lm")
    d.rounded_rectangle((234, 320, 594, 369), 24, fill=(1, 135, 95))
    d.text((414, 344), "Free on Google Play", font=ImageFont.truetype(FONT, 31), fill="white", anchor="mm")
    return layer
