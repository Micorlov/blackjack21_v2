# Short video scripts — Blackjack 21 Big Cards Offline (2026-12-05)

Three 9:16 scripts, 15–30 s, from real gameplay only (`play-assets/trailer.mp4` phone region and `play-assets/screen-*.png`,
or a fresh release-build recording once the phone is free). Captions are burned in, Sora Bold 72 px in a dark pill,
always between 250 px and 1520 px from the top. Voices alternate between consecutive posts: the last Orlov Games post on
the shared channels (Omaha, 2026-12-05) used `en-US-AvaNeural`, so video 1 is Andrew, video 2 Ava, video 3 Andrew.
Voice and music go on with `~/Documents/GitHub/omaha_poker/play_store/growth/add_voice_music.py` (timed beats, never
faster than +12%, synthesized music ducked under the voice, -14 LUFS). Each video must pass `short-ad-qa` (all gates +
85/100) before Michael posts it.

## Where these may go (short-ad-qa section 3)

Blackjack with virtual chips is a **social casino** game.

| Platform | Allowed? | Notes |
|---|---|---|
| YouTube Shorts | Yes, **18+** | Expect "Age-restricted" in Studio. Not made for kids. No link to real-money gambling. |
| Facebook Reels / Instagram Reels | Yes, **adults 18+ only** | Meta "Social Casino Games" policy. Set the Page's age restriction to 18+ before posting. |
| Facebook groups | Only where the group rules allow app or self promotion | Same Meta policy; the group admins decide. |
| **TikTok** | **NO, never** | Social casino is "gambling-like"; Omaha posts were removed on 2026-12-05. |

Every script avoids: "win real money", "cash out", "payout", "fair dealing" or "real odds" (Comeback dealing is still
undisclosed), and "no ads" (the app shows AdMob ads; the old trailer's "No ads" title card must not be reused).

---

## Script 1 — "Can you read these cards?" (built: `video-01.mp4`, 24.5 s, Andrew)

Angle: the one promise, *blackjack you can actually read*. Payoff: the sweep at 14.8 s.

| Time | Picture (real footage) | Caption (burned in) | Voiceover (`en-US-AndrewNeural`) |
|---|---|---|---|
| 0.0–2.0 | `screen-hero.png`, full table, big 5♠ 9♥ "14 hard" vs dealer 10, slow zoom toward the hand | **Can you read these cards?** | 0.15 "Can you read these cards?" |
| 2.0–4.6 | Zoom continues onto the hand | Big, clear cards, made for easy reading | 2.05 "Big, clear cards, made for easy reading." |
| 4.6–7.6 | Trailer phone 14.8–17.8 s: your 14 hard, dealer 9 | Your total is always on screen | 4.75 "Your total is always on screen." |
| 7.6–9.8 | Trailer 17.8–20.0 s: HIT, a 3 lands, badge turns 17 | Take a card... seventeen | 7.75 "Take a card... seventeen." |
| 9.8–12.8 | Trailer 20.0–23.0 s (new hand, wider shot): four rivals, dealer draws | Four players and the dealer, one table | 9.9 "Four players and the dealer, one table." |
| 12.8–16.6 | Trailer 23.0–26.8 s: dealer 24 bust, confetti, "You sweep the table +$600" | The dealer busts, and you sweep the pot! | 12.9 "The dealer busts, and you sweep the pot!" |
| 16.6–19.6 | Close-up of the result panel | Play chips only, just for fun | 16.75 "Play chips only, just for fun." |
| 19.6–24.5 | End card: icon, **Blackjack 21 Big Cards Offline**, "Free on Google Play", "Search: Blackjack 21 Big Cards", "Virtual chips only. No real money. 18+" | (end card text) | 19.75 "Blackjack 21 Big Cards Offline. Free on Google Play." |

Platforms: YouTube Shorts (18+), Facebook Reels, Instagram Reels (18+). Not TikTok.

**QA 97/100 – gates pass** (`short-ad-qa`, 2026-12-05): 1080x1920, 24.5 s, -14.5 LUFS, true peak -1.5 dBTP, no silence
in the first 3 s, 2.9 MB.
- Story 13/15: the trailer cuts from the 17 hand to a different hand at 9.8 s (masked by a crop change, but it is a
  new hand, not the same one).
- Real product 9/10: footage is the November trailer and screenshots, upscaled about 1.9x (slightly soft), and may
  predate the latest table-graphics change (bce66c7). Re-record from a release build when the phone is free.
Files: `video-01.mp4`, `video-01-beats.json` (voice timing), `video-01-build.py` (picture render; run with a scratch
dir of trailer frames: `ffmpeg -ss 14.8 -t 14.7 -i play-assets/trailer.mp4 -vf fps=30,crop=460:996:1337:42 DIR/tf/%04d.png`).
Music: synthesized by `omaha_poker/tools/generate_free_music.py --seed 5 --bpm 96` (no licence needed).

---

## Script 2 — "Where did +$600 come from?" (sweep-pot payoff, ~22 s, Ava)

Angle: open on the payoff, then rewind to show how the sweep pot filled. Footage: one real hand, the trailer's second
hand (phone region 20.0–29.5 s): Sam, Jordan and Maya bust for $100 + $200 + $100, the dealer busts on 24, your 20
sweeps the $400 pot, +$600 in all. Every number on screen belongs to that one hand.

| Time | Picture | Caption | Voiceover (`en-US-AvaNeural`) |
|---|---|---|---|
| 0.0–2.6 | Freeze on the result panel "You sweep the table **+$600**" (trailer 27 s), slow push in | **+$600 in play chips. How?** | 0.15 "Six hundred chips in one hand. How?" |
| 2.6–6.4 | Freeze on trailer 20.0 s, pan across "Sam bust", "Jordan bust", "Maya bust" | Three players went over 21 | 2.7 "Three players went over twenty-one." |
| 6.4–9.8 | Push in on "Sweep pot $400 · YOU LEAD" | Their chips drop into the sweep pot | 6.5 "Their chips drop into the sweep pot." |
| 9.8–13.0 | Trailer 20.0–23.2 s plays: dealer draws a 10, then a 10: "24 bust" | Now the dealer draws... and busts | 9.9 "Now the dealer draws... and busts." |
| 13.0–17.0 | Trailer 24.5–28.5 s: confetti, "YOU TAKE $400", "20 you win", panel | Best hand left takes the whole pot | 13.1 "Your twenty is the best hand left. You take the whole pot." |
| 17.0–22.0 | End card as script 1 | (end card text) | 17.2 "Blackjack 21 Big Cards Offline. Free on Google Play." |

Payoff lands at ~13.5 s (61%). No cut between hands: all footage is from the same hand.
Platforms: YouTube Shorts (18+), Facebook Reels, Instagram Reels (18+). Not TikTok.

---

## Script 3 — "One rule" (calm explainer, ~22 s, Andrew)

Angle: a slow, friendly lesson for someone who has never played. Calm music (`--bpm 84`), no hype words.
Footage: `screen-hero.png`, `screen-04.png` (coach panel), trailer 14.8–24.5 s.

| Time | Picture | Caption | Voiceover (`en-US-AndrewNeural`, rate +0%) |
|---|---|---|---|
| 0.0–3.2 | `screen-hero.png` hand, zoom on "14 hard" | **Blackjack has one rule** | 0.15 "Blackjack has one rule." |
| 3.2–7.4 | Hold on the hero cards, then the dealer's 10 | Get closer to 21 than the dealer | 3.3 "Get closer to twenty-one than the dealer..." |
| 7.4–10.0 | Same, push in on the total badge | ...without going over | 7.5 "...without going over." |
| 10.0–14.0 | Trailer 14.8–18.8 s: 14 vs dealer 9, HIT, 17 | 14? Take a card. 17. | 10.1 "Fourteen? Take a card. Seventeen." |
| 14.0–17.5 | `screen-04.png` coach panel ("COACH · HAND 3 OF 3") | The game coaches your first three hands | 14.1 "The game coaches your first three hands." |
| 17.5–22.0 | End card | (end card text) | 17.7 "Blackjack 21 Big Cards Offline. Free on Google Play." |

Claims checked against the listing: "first three hands are coached" and "big, easy-to-read cards" are both in
`play-assets/listing-en-US.json`. Platforms: YouTube Shorts (18+), Facebook Reels, Instagram Reels (18+). Not TikTok.
