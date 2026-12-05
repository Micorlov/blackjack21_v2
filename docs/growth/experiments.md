# Store listing experiments

Play Console → Grow users → Store listing experiments. Rules (from the aso-specialist brief):

- **One variable per experiment.** Run them one after another, not side by side, so a result has one cause.
- **50/50 split**, control vs one variant.
- **Never declare a winner before Play does.** Run at least 7 days (a full week of weekdays and weekend) and until
  Play shows a result. "Needs more data" is not a result; nor is a variant that "looks ahead".
- Metric: **retained first-time installers** (Play's default; it counts installers who kept the app for a day, so a
  misleading listing cannot win).
- Nothing starts without Michael's explicit yes in chat for that exact experiment. Starting one does not send the
  listing for review, but applying a winner does.

**Before experiment 1:** the listing edit sent for review on 2026-12-05 must have cleared, and the baseline in
`docs/growth/promotion-plan.md` (store listing visitors per 28 days) must be filled in. At 500+ installs the traffic
may be too low for Play to reach a result in weeks; if Play's estimate exceeds 8 weeks, choose 90% confidence and
the largest minimum detectable effect Play offers, and write that choice in the log below.

## Log

| # | Date proposed | Variable | Control (A) | Variant (B) | Status | Result |
|---|---|---|---|---|---|---|
| 1 | 2026-12-05 | en-US short description | Sweep-pot hook | Free + no-wifi hook | proposed | — |
| 2 | 2026-12-05 | First phone screenshot (order only) | Sweep-pot payoff first | Big-cards shot first | proposed | — |
| 3 | 2026-12-05 | App icon | Current dealer icon | Big-cards icon | proposed, needs art | — |

## 1. Short description: what the hook is (en-US, localized experiment)

- **Hypothesis:** visitors who reach a blackjack listing already know the game; a 60+ visitor's first doubts are
  "will it cost me" and "will it work without wifi". Naming *free* and *no wifi* will convert more first-time
  installers who keep the app than the competitive "beat 4 rivals" hook.
- **Variable:** short description only. Title, icon, screenshots, video and full description stay the same.
- **A (control, 79 chars):** `Offline blackjack 21 with big, easy-to-read cards. Beat 4 rivals and the dealer`
  (from `play-assets/listing-en-US.json`). Three versions are on record: this one, the README's "Free blackjack 21
  with a twist: beat the dealer, sweep the losers' chips." and the one the public page showed on 2026-12-05 ("Free
  blackjack 21 card game with big, easy-to-read cards. Play offline, no wifi"). The control is whatever is live
  when the experiment starts; confirm it in Play Console first and correct this line.
- **B (76 chars):** `Free blackjack 21 with big, easy-to-read cards. Play offline, no wifi needed`
- Both keep "blackjack 21", "offline" and "big, easy-to-read cards", so search ranking is not what is tested.
- **If B wins:** apply it to en-US and test the same hook in the other languages. **If A wins:** keep it; the sweep
  pot becomes the lead message in ads too.

## 2. First screenshot: payoff or readability (default graphics experiment)

- **Hypothesis:** in search results and on the listing the first screenshot is the second thing seen after the icon.
  For the 60+ audience, a first frame that *proves* the cards are readable (the zoomed big-cards shot) converts better
  than the sweep-pot payoff shot, which needs the game to be understood first.
- **Variable:** the order of the phone screenshots only: the big-cards shot moves to position 1, the rest keep their
  order. No new art, no caption changes.
- **A (control):** the current order (README, "Regenerating the store assets"): presenter-01 (sweep-pot payoff),
  presenter-02 (how the pot works), presenter-03 (big-cards hand), presenter-04 (coached hands), then screen-03,
  screen-05, screen-06, screen-07.
- **B:** presenter-03, presenter-01, presenter-02, presenter-04, then screen-03, screen-05, screen-06, screen-07.
- All files are in `play-assets/`; no new art is needed.

## 3. App icon: dealer or cards

- **Hypothesis:** the icon is the only image in a search result list. At 48 dp, a face (the dealer) reads as
  "another casino app"; two oversized cards (an ace and a king with large corner indices) say "big cards" before a
  word is read, and will lift the click-through from search and with it first-time installers.
- **Variable:** icon only.
- **A (control):** current icon `play-assets/icon-512.png` (the AI-made dealer).
- **B:** new 512×512 icon: an ace of spades and a king of hearts, fanned, corner indices at least a third of the card
  height, on the felt green `#175943`, with the dealer's brass/gold as the accent; no text, no "21" badge (icons
  must not carry promotional text). Needs creative-producer to make it; if it uses AI art it must be labelled as an
  AI-generated asset when saved.
- Run only after 1 and 2 are finished, so the icon result is not mixed with a listing that is still changing.
