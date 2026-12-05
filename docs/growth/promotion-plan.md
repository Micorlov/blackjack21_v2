# Google Play promotion plan: Blackjack 21 Big Cards Offline

Written 2026-12-05. Plan only: nothing here has been launched, and no money has been spent.

## The goal, stated honestly

The ask is **+20,000% users (×201)**. That is reachable only from a very small base (e.g. 50 → 10,000 installs).
Step 0 is to read the real baseline from Play Console (Statistics → User acquisition, last 28 days) and write it
in the table below; every target is a multiple of it.

Baseline read from Play Console on 2026-12-05 (last 28 days, Nov 7 – Dec 4; listing page Nov 5 – Dec 2; change vs the
previous 28 days in brackets):

| Metric (28 days) | Baseline | Gate 1 (×5) | Gate 2 (×30) | Gate 3 (×200) |
|---|---|---|---|---|
| Device impressions | 17.9K (−31%) | | | |
| Store listing visitors | 792 (−38%) | | | |
| Unique install clicks / listing CTR | 159 / 20% (−14%) | CTR ≥ 25% | ≥ 30% | ≥ 30% |
| Device acquisitions | **132** (−53%): Explore 116, paid & direct 7, not attributed 9 | 660 | 3,960 | **26,400** |
| Device first opens | 57 (−62%) | | | |
| Monthly active devices | 138 (−22%) | | | |
| 7-day device retention | 8 devices (−69%) | | | |
| Rating | 5.00 (very few ratings) | ≥ 4.3 | ≥ 4.4 | ≥ 4.4 |
| Top countries (acquisitions) | US 21 (−76%), Türkiye 8, Israel 6, Russia 6 | | | |
| Ad revenue per user (28 days) | not measurable before ~2026-12-23 (`ad_paid` shipped 2026-11-25); Firebase shows 68 users / $13.88 | known | ≥ CPI ÷ 1.2 | ≥ CPI ÷ 1.2 |

Reading it: almost all installs come from Play Explore (browse/search), and every number fell month on month.
Only 57 of 132 acquisitions show a first open, and 7-day retention is 8 devices; activation and retention leak more
than the listing does. Fix those before paying for traffic. Not pulled yet: search terms, Firebase D1, AdMob revenue.

## What the checks found (2026-12-05)

Details in `docs/growth/reports/2026-12-05.md`. Every agent works from these facts:

- **Measure activation in Firebase, from `terms_shown`.** Play's "first opens" (57) undercounts; Firebase's first_open
  (257) is inflated by Play pre-launch robots and test phones. From the 2026-12-05 build, test devices send no
  analytics, the ACCEPT screen logs `terms_shown` / `terms_accepted`, and every screen change logs a screen_view.
  Numbers from before that build are not comparable. EEA/UK users who decline consent are missing from GA4 but not
  from Play.
- **Tiny numbers.** ~10 real first opens a day: report 28-day windows with sample sizes; store experiments rarely
  conclude.
- **One listing change at a time, with its live date.** The sweep-pot short description is in review; experiment 1
  waits until it is live.
- **Open fixes:** the public page says "Teen" while the description says 18+; the trailer may say "No ads" (the app
  shows ads); the invite reward is paid on join, not after the friend's 10th hand, and is granted client-side
  (farmable); "play offline" is not yet verified on a phone in airplane mode; `docs/growth/README.md` still has
  Flutter-era paths.
- **Real players who reach the table stay:** 19,510 hands by 158 users, ~22 min average engagement.

×200 never comes from organic ASO alone at this size. It needs paid acquisition that pays back through AdMob revenue,
which means the funnel (conversion, retention, ad revenue per user) has to be fixed **before** money goes in.

## Positioning (what we already have that competitors don't)

- **Big cards, large type** — built for players 60+. Almost every blackjack app on Play targets 20–35-year-olds.
- **Offline, free, play money** — no wifi, no purchases.
- **The sweep pot** — beat the dealer *and* four rivals, best hand takes the forfeited chips.

One audience, one promise: *"Blackjack you can actually read."*

## Blockers to clear first (week 0)

1. **Comeback Boost disclosure** — already disclosed in the app in all 10 locales and the en-US listing (commit
   `5aff758`). Left to check: that build is the one live in production, and every locale's listing says it.
2. **Simulated gambling policy.** Google Ads treats social casino apps as restricted: ads target 18+ only, and some
   countries require certification or don't allow them. Check the current Google Ads "Gambling and games" policy per
   country before choosing launch countries.
3. **Real AdMob units** must never serve on test devices (CLAUDE.md); keep that true while making creatives.

## Phases

### Phase 1 — Convert the traffic we already get (weeks 1–3) · organic, $0

| Work | Skill / agent |
|---|---|
| Keyword research for "blackjack", "21", "big cards", "large print card games", "offline card games for seniors"; title and short description in all 10 locales | `android-aso` · **aso-specialist** |
| Store listing experiments: one change at a time (icon, first screenshot, short description), 50/50, run until Play reports a result | `android-aso` · **aso-specialist** |
| Custom store listings per country/language and one for the ad campaign | **aso-specialist** |
| Screenshots and feature graphic refresh when an experiment wins | `play-listing-refresh` · **creative-producer** |
| Draft replies to new reviews in a weekly batch (Michael approves each); fix what 1–3★ reviews name | **growth-lead** |

### Phase 2 — Make each player bring the next one (weeks 2–6) · product changes

| Work | Skill / agent |
|---|---|
| Invite link with a two-sided reward (`InviteLink` already exists): chips for both after the friend's 10th hand | **retention-virality** |
| Share a big win / sweep pot as an image to WhatsApp (the 60+ audience lives there) | **retention-virality** |
| In-app review prompt tuning (already in 1.8.11): measure the review rate and the rating | **retention-virality** |
| D1/D7 funnel from `docs/growth/README.md`; fix the biggest drop first | **growth-lead** |

Every code change follows CLAUDE.md: build, install on the phone, README changelog, local commit.

### Phase 3 — Content that brings people in (weeks 3–12) · $0–low

| Work | Skill / agent |
|---|---|
| 3 short vertical videos a week from real gameplay (sweep-pot moments, "can you read these cards?") for YouTube Shorts and Facebook Reels (not TikTok: it bans casino-style games) | `game-commercial-reel`, `video-editing`, reelscope MCP · **creative-producer** |
| Facebook groups and pages for seniors' card games, solitaire and brain games (the audience's own channels) — posts drafted, Michael posts | **creative-producer** |
| "More games" cross-promo between Orlov Games apps (already in Settings) | **growth-lead** |

### Phase 4 — Paid acquisition (from week 6) · budget Michael sets

Paid is what creates volume, so it is gated on **quality**, not on Gate 1's ×5: listing CTR at or above the baseline,
D1 retention measured on complete cohorts, rating ≥ 4.3, and 28-day ad revenue per user known (from about 2026-12-23,
since `ad_paid` shipped 2026-11-25). At ~10 first opens a day, store experiments rarely conclude; don't wait on them.

| Work | Skill / agent |
|---|---|
| Google Ads **App campaign** (installs), 18+, start in 1–2 low-CPI English countries, daily budget Michael approves | **ua-campaigns** |
| Use the creatives that already won organically; landing on the campaign's custom store listing | **ua-campaigns** + **creative-producer** |
| Kill rule: CPI above 28-day ad revenue per user × 1.2 for 7 days → pause. Scale +20% a week while under | **ua-campaigns** |
| Meta App Ads (Facebook 55+ audience) only after Google Ads is profitable | **ua-campaigns** |

Gates 2 and 3 are reached by scaling Phase 4 country by country while the payback rule holds.

## The agents

Defined in `.claude/agents/` (this repo). They plan, draft and build; they never spend money, post publicly, send
for review or reply to users without Michael's explicit yes in chat.

| Agent | Job | Skills it loads |
|---|---|---|
| `growth-lead` | Weekly report from Play Console + Firebase, picks the week's work, keeps this plan's table current | `android-aso` (to judge listing numbers), `dataviz` (charts) |
| `aso-specialist` | Keywords, listing copy in 10 locales, store listing experiments, custom store listings | `android-aso`, `aso:aso`, `app-store-optimization`, `aso-optimizer` |
| `creative-producer` | Screenshots, trailers, short videos and post drafts from real gameplay | `play-listing-refresh`, `game-commercial-reel`, `video-editing`, `design`, `short-ad-qa`, reelscope MCP |
| `retention-virality` | In-game invite, share, review and retention changes in the Unity code | `invite-to-play`, `graphify` |
| `ua-campaigns` | Google Ads / Meta campaign plans, policy checks, budget and kill rules | none fits; Google's and Meta's own policy pages |

Use: *"Use the growth-lead agent to write this week's report"*, or ask for any agent by name.

## Skills used

Installed and used: `android-aso`, `play-listing-refresh`, `game-commercial-reel`, `video-editing`, `aso:aso`,
`app-store-optimization`, `aso-optimizer`, `design`, `short-ad-qa`, `invite-to-play`, `dataviz`, plus the reelscope MCP
for short-video trends.
The public registry (claude-plugins.dev) was unavailable on 2026-12-05 (HTTP 402), so no new skill was installed.
