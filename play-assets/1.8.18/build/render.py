"""Renders the captioned store images from the raw app screens. Usage: render.py RAW_DIR [banner] [LOCALE...]
Raw screens come from StoreShots.cs.txt: copy it to Unity/Assets/Tests/PlayMode/StoreShots.cs, run that test with BJ_SHOTS=RAW_DIR, remove it.
Writes screens/*.jpg, banners/*.png and gallery.json (the upload order for each locale)."""
import concurrent.futures as cf, json, pathlib, subprocess, sys, tempfile, urllib.parse
from PIL import Image
HERE = pathlib.Path(__file__).resolve().parent; OUT = HERE.parent; RAW = pathlib.Path(sys.argv[1]).resolve()
CHROME = '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome'
CAPS = json.loads((OUT / 'captions.json').read_text())
SAME = {'en-GB': 'en-US', 'en-AU': 'en-US', 'en-IN': 'en-US', 'es-419': 'es-ES'}
NAMES = ['bigcards', 'lobby', 'sweep', 'highhand', 'headsup', 'split', 'events', 'friends']
GREEN, PLUM = ('#0e7a5c', '#042a21'), ('#5b1f6e', '#1c0a26')
COLORS = dict(bigcards=GREEN, lobby=PLUM, sweep=GREEN, highhand=PLUM, headsup=GREEN, split=GREEN, events=PLUM, friends=GREEN)

def ui(loc):
    code = loc.split('-')[0]
    return code if code in 'en es fr de pt ru zh ja ar'.split() else 'en'

def shoot(page, data, size, out):
    url = (HERE / page).as_uri() + '#' + urllib.parse.urlencode({'d': json.dumps(data)}, quote_via=urllib.parse.quote)
    with tempfile.TemporaryDirectory() as t:
        png = pathlib.Path(t) / 'o.png'
        subprocess.run([CHROME, '--headless=new', '--disable-features=MacAppCodeSignClone', f'--user-data-dir={t}/p', '--no-first-run', '--hide-scrollbars',
                        '--allow-file-access-from-files', '--virtual-time-budget=4000', f'--window-size={size[0]},{size[1]}', f'--screenshot={png}', url],
                       check=True, capture_output=True, timeout=90)
        im = Image.open(png).convert('RGB'); assert im.size == size, im.size
        im.save(out, quality=93, subsampling=0) if out.suffix == '.jpg' else im.save(out)
    return out.name

def screen(loc, w, i, name):
    raw = RAW / f'{ui(loc)}-{w}-{name}.png'; assert raw.exists(), raw
    pw = round(w * .84)
    return shoot('shot.html', dict(w=w, pw=pw, iw=pw - 16, ix=0, iy=0, c=COLORS[name], rtl=loc in ('ar', 'iw-IL'), t=CAPS[loc]['caps'][i],
                 img=raw.as_uri()), (w, 1920), OUT / 'screens' / f'{loc}-{w}-{i + 1}-{name}.jpg')

if __name__ == '__main__':
    (OUT / 'screens').mkdir(exist_ok=True); (OUT / 'banners').mkdir(exist_ok=True)
    args = sys.argv[2:]; locs = [a for a in args if a in CAPS] or [l for l in CAPS if l not in SAME]
    jobs = [(shoot, ('feature.html', dict(t=CAPS[l]['banner'], rtl=l in ('ar', 'iw-IL')), (1024, 500), OUT / 'banners' / f'{l}.png')) for l in locs]
    if 'banner' not in args: jobs += [(screen, (l, w, i, n)) for l in locs for w in (1080, 1200) for i, n in enumerate(NAMES)]
    with cf.ThreadPoolExecutor(4) as ex:
        for f in [ex.submit(fn, *a) for fn, a in jobs]: print(f.result(), flush=True)
    g = {}
    for l in CAPS:
        s = SAME.get(l, l); shots = lambda w: [f'screens/{s}-{w}-{i + 1}-{n}.jpg' for i, n in enumerate(NAMES)]
        g[l] = dict(icon=['icon.png'], featureGraphic=[f'banners/{s}.png'], phoneScreenshots=shots(1080), sevenInchScreenshots=shots(1200), tenInchScreenshots=shots(1200))
    (OUT / 'gallery.json').write_text(json.dumps(g, indent=1) + '\n')
