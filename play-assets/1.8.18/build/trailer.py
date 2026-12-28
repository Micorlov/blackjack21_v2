"""Builds the store trailer. Usage: trailer.py TAKES_DIR OUT.mp4  (needs edge-tts and add_voice_music.py from the omaha_poker repo)
Each scene lasts as long as its voice line; the real gameplay clip is stretched or squeezed to fit."""
import json, pathlib, subprocess, sys, tempfile
from PIL import Image, ImageDraw
sys.argv, args = sys.argv[:1] + ['.'], sys.argv[1:]
from render import shoot, GREEN, PLUM, HERE
sys.path.insert(0, str(pathlib.Path.home() / 'Documents/GitHub/omaha_poker/play_store/growth'))
import add_voice_music as avm, asyncio
TAKES, OUT, VOICE = pathlib.Path(args[0]), pathlib.Path(args[1]), 'en-US-BrianNeural'
WINS = 2, 3, 4  # scenes that end on a result: hold it a moment
TABLE, LOBBY = 990, 1200  # top of the square cut from the 1080x2400 recording
S = [  # voice line, caption, take, start, end, crop top, colours
 ("Big cards. One look, and you know your hand.", ["Big cards.", "One look, and you know your hand."], 'h1', 48.2, 51.6, TABLE, PLUM),
 ("Four rivals sit with you. When they lose, their bets build a pot.", ["Rivals lose. The pot grows.", "Their bets go into the middle."], 'b3', 125.6, 130.2, TABLE, GREEN),
 ("Hit... twenty! Beat Maya with the best hand, and the whole pot is yours.", ["Best hand takes the pot.", "Beat Maya and it’s yours."], 'b3', 131.0, 141.0, TABLE, GREEN),
 ("New: the High Hand table. The highest hand takes every bet, even if the dealer busts.", ["Highest hand takes it all.", "Even if the dealer busts."], 'h1', 51.5, 60.4, TABLE, PLUM),
 ("Or face Maya alone. First to three wins.", ["You against Maya.", "First to three wins."], 'u2', 17.0, 23.4, TABLE, GREEN),
 ("Twelve tables, up to the Penthouse. New ones open as you level up.", ["Twelve tables.", "New ones open as you level up."], 'lob', 12.2, 20.2, LOBBY, PLUM),
 ("No internet? Keep playing.", ["Plays offline.", "No internet? Keep playing."], 'b3', 142.2, 146.0, TABLE, GREEN),
 ("Blackjack 21, Big Cards Offline. Free on Google Play.", ["Blackjack 21<br>Big Cards Offline", "Free on Google Play", "18+. Play chips only: no real money, no cash prizes. Contains ads."], None, 0, 0, 0, GREEN)]
ff = lambda *a: subprocess.run([avm.FF, '-v', 'error', '-y', *map(str, a)], check=True)
tmp = pathlib.Path(tempfile.mkdtemp()); t = 0; beats, parts = [], []
for i, (line, cap, take, a, b, top, col) in enumerate(S):
    asyncio.run(avm.speak(line, VOICE, '+0%', str(tmp / 'v.wav')))
    start = .12 if i == 0 else .3
    n = round((start + avm.duration(str(tmp / 'v.wav')) + (1.6 if take is None else 1.2 if i in WINS else .45)) * 30); dur = n / 30
    beats.append(dict(t=round(t + start, 2), text=line)); t += dur
    bg = tmp / f'{i}.png'; shoot('trailer.html', dict(t=cap, c=col, end=take is None, new=i == 3), (1920, 1080), bg)
    part = tmp / f'{i}.mp4'; parts.append(f"file '{part}'"); enc = ['-frames:v', n, '-r', 30, '-c:v', 'libx264', '-crf', 18, '-pix_fmt', 'yuv420p', part]
    if take is None: ff('-loop', 1, '-i', bg, *enc); continue
    im = Image.open(bg).convert('RGBA'); hole = Image.new('L', im.size, 255); ImageDraw.Draw(hole).rounded_rectangle((842, 42, 1877, 1037), 38, fill=0); im.putalpha(hole); im.save(bg)
    print(f'scene {i + 1}: {dur:.1f} s, clip speed x{(b - a) / dur:.2f}')
    ff('-ss', a, '-to', b, '-i', TAKES / f'{take}.mp4', '-loop', 1, '-i', bg, '-filter_complex',
       f'[0:v]crop=1080:1040:0:{top},scale=1040:-2,setpts=(PTS-STARTPTS)*{dur / (b - a)},fps=30,tpad=stop=-1:stop_mode=clone,pad=1920:1080:840:39[g];[g][1:v]overlay', *enc)
(tmp / 'l.txt').write_text('\n'.join(parts)); (tmp / 'b.json').write_text(json.dumps(beats))
ff('-f', 'concat', '-safe', 0, '-i', tmp / 'l.txt', '-c', 'copy', tmp / 'silent.mp4')
subprocess.run([sys.executable, avm.__file__, tmp / 'silent.mp4', tmp / 'b.json', OUT, '--voice', VOICE, '--seed', '18', '--bpm', '104'], check=True)
