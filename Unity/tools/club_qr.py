"""Run uv run Unity/tools/club_qr.py after a Play Store URL change."""
# /// script
# dependencies = ["qrcode[pil]==8.2"]
# ///
from pathlib import Path
import re
import qrcode

assets = Path(__file__).resolve().parents[1] / 'Assets'
url = re.search(r'const string PlayStoreUrl = "([^"]+)"', (assets / 'Scripts/Core/InviteLink.cs').read_text())[1]
qr = qrcode.QRCode(box_size=6, border=4)
qr.add_data(url, optimize=0)
qr.make_image().save(assets / 'Plugins/Android/BlackjackExtras.androidlib/src/main/res/drawable-nodpi/club_invite.png')
