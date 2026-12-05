#!/bin/zsh
# Renders play-assets/presenter-shots.html to play-assets/presenter-01..04.png with headless Chrome.
set -e
cd "${0:A:h}/../play-assets"
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
for n in 1 2 3 4; do
  out="$PWD/presenter-0$n.png"
  "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 \
    --user-data-dir="${TMPDIR:-/tmp}/presenter-render" --allow-file-access-from-files \
    --window-size=1344,2688 --screenshot="$out" "file://$PWD/presenter-shots.html?n=$n" >/dev/null 2>&1
  [[ -s $out ]] || { echo "render failed: $n" >&2; exit 1; }
  echo "$out"
done
