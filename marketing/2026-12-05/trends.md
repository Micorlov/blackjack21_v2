# Short-video trends: card games, blackjack, solitaire, senior brain games (2026-12-05)

Source: reelscope (local), `trending_now` with posts from the last 30 days, sorted by x_to_median (views divided by
the author's usual views). The MCP tool was not loadable in this session, so the same reelscope core functions were
called from its venv.

**How much data there is:** YouTube Shorts only. TikTok and Instagram authors can only be added as seeds, and we had
none. YouTube started asking for a sign-in ("confirm you're not a bot") during the build, so these niches are only
partly built:

| Niche | Authors | Videos in window |
|---|---|---|
| blackjack | 15 | 47 |
| card games | 24 | 22 |
| solitaire | 18 | 17 (mostly off-topic) |
| senior brain games | 1 | 0 |
| large print card games | 0 | 0 |

Re-run `trending_now("senior brain games")` and `trending_now("large print card games")` after the bot check clears, or
seed them with known Facebook/YouTube creators for older players.

## What is working

| x median | Views | Video | Format and hook | Use for us? |
|---|---|---|---|---|
| 16.9x | 1.1k | [Two Nines vs a 7: Split or Stand?](https://www.youtube.com/shorts/CtEveWk3zLM) (Blackjack_Trainer) | **A question about one hand in the title and on screen**: show the hand, ask, then reveal the move. The whole series beats its median ([Two Fours vs a 5](https://www.youtube.com/shorts/SGqxQbwNf7g) 11.8x) | **Yes.** This is our "Can you read these cards?" / "14 vs a 10, hit or stand?" format. Real hands from our own game, a question in the first frame. |
| 6.7x | 1.02M | [Every blackjack player has experienced this EXACT moment](https://www.youtube.com/shorts/62s2UcCAaYA) (Degen Dalt) | Comedy skit about a moment every player knows ([dealer's worst nightmare](https://www.youtube.com/shorts/_rYBwkdU0f8), 556k) | The idea, not the format: "the moment you know the dealer will bust" is a feeling we can show with real footage. Skip the casino-bro tone. |
| 110x / 79x / 66x | 1–2k | [HUGE BLACKJACK BETS WENT CRAZY!](https://www.youtube.com/shorts/-Fxk6WXZTQo), [He Just Risked $5,000!](https://www.youtube.com/shorts/0f6Q5_4wPe0) (fusion_highlights) | Real-money stake hooks in all caps | **No.** Real-money framing breaks our honesty rules and Meta/YouTube policy for social casino games. The high multiples come from a tiny median. |
| 6.7x / 6.4x | 74k / 71k | [The Amazing $20 Card Trick](https://www.youtube.com/shorts/AvV-PEUMK3s) (CardMagicByJason) | "Watch closely" card reveal | Partly: a slow reveal of the dealer's hidden card works the same way. |
| 34x | 194k | [Let's take a tour of my coffee table](https://www.youtube.com/shorts/w9A-VZ4LjIY) (The Tabletop Family) | Warm, personal, family tone | Tone only. |
| 4.5x | 26k | [Stop Brain Rot and Play These Instead!](https://www.youtube.com/shorts/GEyErdk08ic) (The Tabletop Family) | "Play this instead of scrolling" | Yes for the brain-games groups: a card game as a calm, thinking alternative. No health or memory claims. |
| 1.0x | 5.8k | [How to Play 9 Card Golf!](https://www.youtube.com/shorts/o3xOSJ36AGQ) (The Tabletop Family) | Calm one-game rules explainer | **Yes**: our "one rule" script 3. |
| 0.9x / 0.8x | 5.4k / 4.8k | [Can you answer before we can?](https://www.youtube.com/shorts/rPc2Ki7MXx4), [You can play this with ANY age!](https://www.youtube.com/shorts/elHjt8GYl6Y) | Quiz the viewer; "anyone can play" | Yes: invite an answer in the comments. |

## What this means for our videos

1. **Ask about one hand in the first frame.** "Can you read these cards?" or "14 against a 10: hit or stand?" in big text
   at 0 s, the voice on the same words. This is the one blackjack format beating its median that is not about real
   money.
2. **Show the reveal, then the payoff.** The dealer's hidden card, the bust, then the sweep, with the result in big
   numbers. Keep it to one hand.
3. **Ask for a comment.** "What would you do?" in the pinned comment and the group posts. Quiz formats get comments,
   and Facebook groups for older players reward conversation more than links.
4. **Keep it calm for the 60+ audience.** Family and tabletop channels that speak plainly and warmly outperform the
   all-caps casino channels on views. No shouting captions, no stakes talk.
5. **Never use real-money hooks** ("$5,000", "huge bets", "all in"), even though that sub-genre shows big multiples:
   our game uses play chips, and those hooks are what platforms flag.

Raw dumps (not committed): reelscope DB at `~/tools/reelscope/data/reelscope.db`, niches `blackjack`, `card games`,
`solitaire`, `senior brain games`, `large print card games`.
