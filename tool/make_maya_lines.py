"""Records Maya's lobby and high-hand lines (Kokoro af_heart, her voice) and bakes their captions and lip sync.

Run:  uv run --with pocketsphinx==5.1.1 tool/make_maya_lines.py
Needs ffmpeg and the Kokoro install that tool/gen_voice.py describes (~/Documents/kokoro).
Output: Unity/Assets/Resources/Maya/ClubVoice/<clip>.wav and their tracks in Maya/ClubSpeech.json.
"""
import json
import subprocess
import tempfile
from pathlib import Path

from bake_speech import align

KOKORO = Path.home() / "Documents/kokoro"
MAYA = Path(__file__).resolve().parents[1] / "Unity/Assets/Resources/Maya"
LINES = {
    "hostHello": "Hi, I'm Maya, your dealer. I'm an AI, and every chip here is play money.",
    "hostSeat": "Pick a button below, and I'll take you to your first table.",
    "hostTour": "Welcome to the lobby. Swipe, and I'll tell you about each table.",
    "tableBronze": "The Bronze Table. Bets from twenty-five chips, with four other players. Start here.",
    "tableSilver": "The Silver Table. Bets start at one hundred, with four other players.",
    "tableVip": "The VIP Table. Five hundred to sit down. Bring a full stack.",
    "tableTrio": "The Trio Table. Just you and two others, from fifty chips a hand.",
    "tableHeadsup": "Heads-Up. Just you and me, from one hundred. Nowhere to hide.",
    "tableDuo": "The Corner Table. One other player, from twenty-five chips. Nice and quiet.",
    "tableClub": "The Night Club. Bets start at two hundred and fifty, with a full table.",
    "tableGold": "The Gold Table. A thousand chips a hand, for serious players.",
    "tableDiamond": "The Diamond Room. Two other players, from twenty-five hundred a hand.",
    "tablePenthouse": "The Penthouse. Just you and me, from five thousand a hand.",
    "tableHighhand": "High Hand. The highest hand takes every bet on the table, even if I bust.",
    "tableShowdown": "Showdown. Three players, higher bets, and the highest hand takes it all.",
    "higherHand": "A higher hand takes it all this time.",
}
SAY = {"tableVip": {"VIP": "vee eye pea"}}  # words the lip-sync dictionary does not know
SYNTH = """
import json, sys, soundfile
from kokoro_onnx import Kokoro
k = Kokoro("kokoro-v1.0.onnx", "voices-v1.0.bin")
for clip, text in json.load(sys.stdin).items():
    audio, rate = k.create(text, voice="af_heart", speed=0.95, lang="en-us")
    soundfile.write(f"{sys.argv[1]}/{clip}.wav", audio, rate)
"""

with tempfile.TemporaryDirectory() as raw:
    subprocess.run([KOKORO / ".venv/bin/python", "-c", SYNTH, raw], cwd=KOKORO, input=json.dumps(LINES), text=True, check=True)
    for clip in LINES:
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", f"{raw}/{clip}.wav", "-af", "loudnorm=I=-23:TP=-2",
                        "-ar", "32000", "-ac", "1", "-c:a", "pcm_s16le", MAYA / f"ClubVoice/{clip}.wav"], check=True)

path = MAYA / "ClubSpeech.json"
tracks = [t for t in json.loads(path.read_text())["tracks"] if t["clip"] not in LINES]
for clip, text in LINES.items():
    said = text
    for word, sound in SAY.get(clip, {}).items():
        said = said.replace(word, sound)
    said = said.replace("-", " ")
    tracks.append(align(MAYA / f"ClubVoice/{clip}.wav", said) | {"caption": text})
path.write_text('{"tracks":[\n' + ",\n".join(json.dumps(t, separators=(",", ":")) for t in tracks) + "\n]}\n")
