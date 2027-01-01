# blackjack21_v2

A Unity (Android and iPhone) blackjack game with a multi-seat table and a friends race: big cards, Maya as the dealer, ten tables, six event modes, four city backdrops, and a shop that never asks for money.

> **Contributor rule:** every change to this project must update this file in the same
> commit. See [CLAUDE.md](CLAUDE.md) for the exact requirements.

## Features

- **Friends → Live matches** opens a live room for the current friends group. Use
  Invite friends to create a group or join one by link or code. One member creates
  a one-hand Duel for two people or a five-hand Tournament for two to four. Everyone
  opens Live matches and taps Join match. The host starts once two seats are filled.
  Other group members can watch scores and readiness. Use the same build for all players.
- Everyone plays an identical deal against Maya at the same time. Each hand stakes
  100 points. The highest cumulative net wins and tied leaders share first place.
  Confirm an automatic blackjack with Ready. Missing the 60-second deadline costs
  100 points. Once all seats finish or time expires, any player can advance. Reopen
  the page to reconnect. After ten minutes without a new round the room can be replaced.
  Final standings include hand replays. This mode leaves wallets, stats and XP untouched.

- **Club → Passport** controls relaxed, normal and fast table pacing. It also shows
  Miami wins (10 on Bronze or Heads-Up), Las Vegas blackjacks (5 on Silver), Monaco
  sweeps (5 on Trio) and Dubai wins (10 on VIP). Each stamp unlocks a card back.
  A reshuffle fans the cards or shows a label when reduced motion is on.
- **Play with friends** opens from Friends or Club. Finish a five-hand duel or choose
  a saved round in Beat my hand. Send the code through WhatsApp or copy it. The recipient
  copies the message and taps Paste challenge. The duel compares wins. Single-hand codes
  carry the two player cards, dealer upcard and normalized result per 100 chips. The
  remaining cards come from a new practice shoe. Challenge scores are casual and replayable.
- **Group play** lets you send the whole group a free daily gift (50 chips per recipient,
  collectible once per sender per device until midnight UTC). Share my profile publishes
  level, medals, best week and any completed ten-hand cup score. Submit by Monday UTC.
  The group board shows this week’s leaders and last week’s trophies, including ties.
  Those standings depend on client submissions and carry no cash or chip prizes.
- **Maya’s challenge** awards a medal for three or more wins in Daily five. **Maya’s
  academy** compares recent replay decisions with six-deck basic strategy against the
  dealer. It assumes funds for all actions, includes automatic stands and omits side
  wagers, insurance and the sweep pot. **VIP & cards** has seven free tiers with
  one-time rewards and card backs. Winning rounds add player cards to the album.
- **Multi-hand** offers one to three hands, one, two, six or eight decks, and either
  dealer rule for soft 17. Two or three hands share one shoe and dealer. Doubling is
  available on each hand and splitting is limited to single-hand play. **Elimination**
  removes the lowest of four seats after the third deal, then settles after six.
  These games use practice chips and leave ordinary balances and scores unchanged.
- **Private table** allows two group members to play one live practice round together.
  Both open Play with friends → Private table. One invites, the other joins, and the host
  acts first. Both see the same dealer and moves. A hand accepts moves for 30 minutes.
  Firestore restricts access and move ownership. Clients reconstruct the game from the
  seed and move log, so players should treat this as a friendly practice mode.
- **Cloud save** offers one manual backup per Google account. Confirm before replacing
  the cloud copy or local progress. Backups include chips, Club progress, streak, hand
  history, stats and duels. Privacy choices, notifications and identities stay local.
  Account deletion removes private hands and the backup. The new Club screens use
  English text alongside the existing localized controls.

- **Club** in the lobby tracks XP, six titles, three daily goals, eight medals, five table
  milestones and weekly divisions. Collect banked play chips in the Club. A round earns
  10 XP, plus 15 for a positive net and 5 for finishing on 20 or 21. Every 100 XP earns
  100 chips times your new level. Every third straight win pays a minimum bet and the
  fifth win at each table pays five minimum bets once. Goals pay 50 and one point on
  the free 28-day season pass. Weeks start Monday UTC. Progress starts with this update.
- **Daily five** offers the same five free deals to everyone each UTC day. Challenge a
  friend from the result. The weekly cup plays ten fixed rounds against four computer
  strategies. Tying or beating the highest score earns 250 chips. Each positive round
  scores once. Both modes save decisions on this device. Practice deals unlimited free
  rounds with hints. All three skip insurance and leave real table totals untouched.
- **Share card** opens the Android share sheet from the last replay frame or a daily
  or cup result. It includes the score and a Play Store QR code. It leaves out account
  details and the chip balance. If image sharing fails, the game offers the score as text.
- **Bonus games** use their own deck. Your first profitable round earns an invitation,
  then another two to four wins after each invitation is used. Opening one consumes it.
  Winning adds the qualifying round’s profit to the Club. All twelve games rotate before
  repeating. You can also try each of them for free without prizes from the Club.
- **Style** previews table tints, card backs and simplified court cards. Reduce card
  motion or enable visible-card hints. **Meet Maya** includes her postcards, optional
  playful replies, a cards-only mode and a best-win memory you can clear.

- **Heads-Up duel** — The first to three points wins. The side that wins more hands in
  a round earns one point. Pushes and a split with one win each leave the score unchanged.
  Insurance only affects chips. Normal bets and payouts apply. The score stays on this device
  when you switch tables or restart the game. Deal again after a finished duel to start a
  rematch. Stats → All time shows duels won and played.
- **Stats → Hand history** keeps the last 20 completed rounds on this device, starting with
  your first round after the update. Filter by net chip gains or losses. All includes zero-net
  rounds. The chart appears with at least three matching rounds and runs from oldest to newest.
  Tap a row to step through your cards, splits, doubles, Maya’s reveal and draws, then see the
  final stakes, any insurance and sweep winnings, and net chips. Replays cannot change play
  or rewards. They show your hands and the dealer’s cards only.
- **Settings → At the table → Four-color deck** changes diamonds to blue and clubs to green
  at every seat and in replays. The default red and black deck and all card values stay the same.

- **Meet Maya** on the welcome screen or in the lobby. Tap her portrait to hear her introduction
  and stories. At the table, tap her or the three dots to hear a comment or replay the result.
  The character follows the deal and reacts after the hole card turns. English captions remain
  available with voice or sound turned off. All dialogue runs locally.
- **Table talk** — After the tutorial, Maya greets you in the lobby, comments when
  you pause to think and reacts to the revealed result. She notices a close loss, a
  winning double, a first win and three straight wins. In Heads-Up she calls match
  point and the final score of a 3–0 win. She leaves the last five seconds of the
  turn timer clear of new automatic comments. In Club → Meet Maya, choose Friendly
  rivalry, Playful or Cards only. Cards only keeps the totals and result calls.
- **Maya’s jokes** — Tap Maya or the three dots while placing bets to hear a joke. In the
  lobby or on the welcome screen, tap again after her introduction. She shuffles 20 jokes
  across screens and saves each punchline for the pause in her delivery, even on mute.
  After the tutorial, she can tell one while you linger before your first bet or pause
  for 1.5 seconds after Next Hand. She waits two hands before volunteering another
  joke and can share a short remark in between. A new deal cuts her short.
- **City tables** use the existing stakes and seat counts. Bronze and Heads-Up use Miami,
  Silver uses Las Vegas, Trio uses Monaco and VIP uses Dubai. Maya wears black satin in every
  venue. The balance stays in the header while playing.
- **Venue lighting** gives each city warm pools of light, soft rays through a cool haze and deep
  blue shadows. The table rail casts a warm reflection across the felt. The welcome portrait
  background and lobby previews use the same color grading.

- **Terms acceptance, once, worldwide** (`AcceptScreen`). On a fresh install it is the welcome screen itself: the line
  "By continuing you agree to the Terms & Privacy Policy." with its Terms and Privacy links sits under
  the reports choice, and tapping either answer is the acceptance — there is no separate screen before the welcome screen.
  A player who is already past the welcome screen without having accepted (an update from before 1.8.9) gets the ACCEPT
  screen instead: "READY TO PLAY?" over the dimmed table, with the Terms of Service and Privacy Policy as red underlined links
  that open `https://blackjack21-v2.web.app/privacy-policy.html` (the site has no separate Terms page, so both links use it;
  the in-app Terms page still exists in Settings). Either way the ad SDK and therefore Google's consent form (EEA, UK,
  Switzerland only) wait for the acceptance, so the welcome screen shows no banner; it is kept in PlayerPrefs
  (`termsAcceptedV1`).
- **Ads through Google AdMob** — two kinds only: a banner, and a video the player chooses to watch. **No full-screen ad ever
  opens on its own**: not between hands, mid-hand, on app open or on exit. **Rewarded video for chips:** a card in the Shop, a "+500" button on the home screen while a video can play, and a route in
  the Out of chips sheet each pay **500 play chips** for a video watched through, with a **30-minute cooldown** and at most
  **5 per local day** (`AdReward`). **Out of chips means the video and nothing else:** while a video can play, the table's
  button under the chips and the Out of chips sheet each show one gold "Watch a video for 500 chips" button; the free rebuy,
  daily bonus and invite routes appear only when no video can play (none loaded, cooling down, or the daily cap is reached),
  so a player is never left without a way back. **Below the table minimum the video is a rebuy instead**: it tops the stack up to
  1,000 chips. When the stack falls under **3 minimum bets** between hands, a dismissible sheet offers
  the same video once per dip ("No thanks" closes it; nothing plays unless tapped). **Banner:** one adaptive banner at the
  bottom of every screen; the layout reserves its height, so it never covers table buttons, room cards or Settings
  switches. Each paid impression is logged to Firebase as `ad_paid` with its value. Consent comes first where the law requires it (Google's User Messaging Platform), the Teen ad treatment and
  rating cap are unchanged, and Settings offers **Privacy choices**. The game simply carries on when no ad is loaded.
- **Guest play** — Choose **Allow** or **Not now** for optional usage and crash reports.
  Both choices open the coached Bronze table with no bet placed. Google sign-in remains optional in Settings.
  Returning players without a previous choice see the question once in the lobby.
- **Activation measurement** — first-hand, ten-hand and tutorial milestones, entry-choice events,
  plus an export-based funnel and day-one retention report. See [growth measurement](docs/growth/README.md) and the
  [promotion plan](docs/growth/promotion-plan.md).

- **Blackjack table** — Four opponents sit in an arc on Bronze, Silver and VIP. Trio has
  one opponent on each side. Heads-Up keeps the player and Maya centered. Each bet
  sits below its hand, and the lower seats move outward to make room for a split.
- **Drawn for large type** — the game is for players in their sixties and up, so the table is
  big by default. Player cards are 96.8 units wide (72.6 when split), dealer cards are 66,
  and opponent cards are 48.3 or 52.9. The controls use 64-unit chips and 20–24 unit
  action labels. `RulesAudit` checks the 12-unit text minimum on five screen sizes.
  Short screens reduce the gaps between hands before scaling down the cards.
- **Cards and chips** use the original blackjack ranks and suits. The deck has a navy back with
  a gold spade. Warm white faces have a fine gold edge, traditional pip counts and illustrated
  court profiles. A card back chosen in the Club wins over one bought in the shop.
- **Menus** — every page around the table (lobby, rewards, shop, friends, stats, settings, dialogs) wears the "Private room" look
  of the poker trainer: near-black pages, gold for the next step, green for the way to a table, condensed headlines and figures.
  Practice bots and the lobby host have AI-generated portraits, and Settings → About says so. The table itself is Maya's: her
  portrait, the city behind her, the printed deck and the clay chips. Portrait only
- **Hero acts last** — every opponent seat (Mia, Jordan, Sam and Priya, right to left across the felt)
  plays before you, then you decide with their busts and totals on the table, then the dealer. A bust,
  surrender or natural on your side goes straight to the dealer; the seats have already played and their
  forfeited bets reach the sweep pot. A dealer natural still ends the hand before anyone acts. The seats
  keep the casino layout (first base on the right of the felt)
- **Deal again from the result** — past the three coached hands, the result sheet's button is **DEAL $X AGAIN**: one tap
  starts the next hand at the same stake (Next Hand, then rebet and deal). A **Change bet** link under it goes to betting
  as before. The low-chips offer still comes on that tap exactly as on Next Hand; when it opens, nothing
  is dealt. When the stake no longer fits (stack or table limits) the sheet shows READY FOR NEXT HAND
- **Skip to my turn** — while the seats before you are playing, a **SKIP TO MY TURN** button under the turn order plays
  them out at once (same shoe, same hit-below-17 rule as the paced turns, so only the waiting changes) and hands you the
  turn. The paced turns stay the default; each tap is logged as `seats_skipped`
- **Menus like the big blackjack apps** (`docs/design-concepts/menus/`) — a bar with the player's level, XP, balance and
  the settings gear stays over every menu; five tabs with rendered 3D icons and red badges (Shop, Rewards, Home, Friends,
  Stats). Home has a **Tables / Events** switch over a carousel of pictures: the rooms with their limits, who sits there and a
  lock until the level opens them, or the events with their hands and top prize. One large green **Play now** goes with the
  card in the middle, and buttons at the sides open missions, the daily bonus, the season and the free-chips video. A ready daily bonus opens by itself once at launch for a returning player. Popups have a gold frame, a ribbon with their name, an X, and the prize
  in front of turning rays. Settings is one short page; language, notifications, privacy and about open pages of their own.
  The table's ⋮ menu holds How to play, Sound effects, Table chat and Leave Table.
- **Twelve tables, four seatings** — the lobby lists Bronze ($25-$500), Silver ($100-$1,000) and VIP ($500-$5,000), the
  classic 5-seat rooms (you plus four opponents, sweep pot), then two smaller rooms: **Trio Table** ($50-$1,000), you plus
  two opponents (Mia and Jordan, first and third base) with the sweep pot, and **Heads-Up** ($100-$2,000), you against the
  dealer alone with no sweep pot at all (no pill, no pot call-out, no pot line on the result sheet). Five more rooms:
  **Corner Table** ($25-$1,000, you and one opponent), **Night Club** ($250-$2,500, five seats), **Gold Table**
  ($1,000-$10,000, five seats), **Diamond Room** ($2,500-$25,000, you and two opponents) and **Penthouse** ($5,000-$50,000,
  you against the dealer, no sweep pot). From $1,000 up the tray holds $500 to $25,000 chips, and a stack too small for the
  room is offered another table instead of a rebuy or a video. The hero still acts
  last among the seats in every room that has any, then the dealer. A room is a `TableStake` with `Opponents` and
  `SweepPot`; the lobby only ever *recommends* from the classic three. The lobby cards
  and a "Table types" section of How to play describe them in all nine languages. The five newer rooms are not shown to
  friends as table presence yet: the deployed `firestore.rules` do not know their keys, so the game reports no room
- **Turn timer** — your turn stands automatically after 20 seconds, as at a casino table; a gold bar
  and the seconds left sit above the action buttons and turn red for the last five. Each split hand
  gets a fresh clock (hitting does not restart it). The clock never runs on a coached tutorial hand
  and pauses while the app is in the background or the table chat or menu is open. On by default;
  Settings → At the table → Turn timer switches it off
- **"Closest to 21" sweep pot** — seats that bust or lose to the dealer forfeit their bets to
  the best surviving hand; every settled hand names who took the pot, or says there was none.
  The pill above the dealer only ever quotes chips that have actually been forfeited — while
  every seat is still in, the pill stays off the felt altogether (its room is reserved, so the
  dealer's cards do not move when it appears)
- **High-hand rooms** — **High Hand** ($50-$1,000, you and four opponents) and **Showdown** ($500-$5,000, you and two
  opponents, opens at level 5): the highest hand that has not gone over 21 takes every bet on the table, even when the
  dealer busts. Lower hands lose their bet to it, yours included; if the dealer holds the highest hand the dealer wins,
  and a tie at the top counts for you. The rule is on the felt, in How to play, and Maya says it in the lobby
- **Maya hosts** — she greets a new player by voice on the welcome screen, welcomes them to the lobby once, and
  explains each table once, when it comes to rest in the middle. Captions show with voice off; the "Off" table-talk
  setting silences her. What she has said is kept in the club progress (`Toured`)
- **A natural plays for the pot too** — being dealt 21 no longer ends the round on the spot.
  The seats play their hands and the dealer finishes its own, so bets can be forfeited and the
  blackjack takes the sweep pot as well as its 3:2. There is nothing to decide with 21, so the
  hero is never asked to act; the hand is marked `Blackjack!` from the deal and the table plays
  on around it. A *dealer* natural still ends everything before anyone acts — no bet can be
  forfeited to a pot when no seat has played
- **Live rooms** use one Firestore document at `liveRooms/{code}` and one listener per
  open page. A move updates one player’s field and the round timestamp. Firestore checks
  membership, append-only updates, deadlines and history. Each client replays decisions
  using a common seed to compute points. This is a friendly competition. A modified
  client could inspect the deal, so never use this protocol for stakes or paid prizes.
  Closing, replacing a room or deleting a participant account removes the match.
  To run the Unity SDK test, start the Auth and Firestore emulators on loopback ports
  9186 and 8186 with project `demo-bj-live` and this repo’s rules. Set `BJ_MATCH_QA=1`
  and run the PlayMode filter `LiveIntegration`. Both clients use synthetic identities.
- **Club data** uses additional fields on the existing group member, one private
  `privateTables/{host}` hand per host and an owner-only `clubBackups/{uid}` document.
  Deploy the matching `firestore.rules` before distributing this build. Verify locally
  with the emulator and `node --test --test-concurrency=1 firestore-tests/*.test.cjs`.
- **Delete account and data** — Settings → Privacy → *Delete account and data* (a destructive dialog) removes the
  signed-in user's own online records and Firebase account and every reference to their uid, using only writes the
  security rules allow a user on their own data: it stops all online writes and drains queued ones, has a Google user
  sign in again first, clears their uid from other members' `invitedBy` (to `"deleted"`), then in one atomic Firestore
  transaction tombstones groups they created (`createdBy` → `"deleted"`) and deletes their member rows, `players/{uid}`
  and `leaderboard/{uid}`, verifies, and deletes the Auth user. A step that goes silent is never called "cancelled":
  before the first change it means nothing was deleted and sync resumes; afterwards the outcome is reported as
  **unknown**, sync stays paused, and running it again (idempotent) settles it. *Account ID* (Settings → Privacy) shows
  the uid so a deletion request can name it. The save on the phone is not reset; the next launch starts a new anonymous
  guest. `hosting/delete-account.html` is the matching web request page (email, answered within 30 days).
  **Needs `firestore.rules` deployed first** (see `deploy-staging/` in the release package).
- **Age and consent** — the game is for adults aged 18+. Google's UMP determines whether to show a consent form.
  Ads wait for `CanRequestAds` and have a content rating cap of MA. Personalisation depends on consent.
  The answer is mapped to Firebase consent mode
  (`analytics_storage`, `ad_storage`, `ad_user_data`, `ad_personalization`, from the IAB TCF purpose consents UMP stores).
  Firebase Analytics, Crashlytics, play time and the game's install and error reports require an explicit opt-in.
  The Android manifest disables automatic collection by default. The game ignores older automatic defaults
  and keeps explicit choices. Change the opt-in under Settings → Privacy → Usage & crash reports.
  Regional consent also applies and can be reviewed separately under Privacy choices.
  Guest accounts, leaderboard scores and ads operate separately from optional reports.
- **Enforced table limits** — each table's posted `$min – $max` is a real rule: the betting tray
  only offers chips a table can legally take (no $1,000 chip at a $500 table), a chip that would
  push the bet past the maximum is refused, and DEAL stays locked until the bet reaches the minimum
- **Live friends groups** — invite friends with a one-tap link (`blackjack21-v2.web.app/join/CODE`)
  over WhatsApp, the system share sheet, or a copied link; everyone who taps it (or types the
  6-character code by hand) shares one Firestore-backed group and appears live in the friends
  list, leaderboard, and table seats (guests get anonymous Firebase accounts, so no sign-in is
  required). Tapping the link on Android opens the app straight to the join (App Links, verified
  via `hosting/.well-known/assetlinks.json`); without the app it opens a landing page
  with a "Get it on Google Play" link. The Friends screen also pre-fills
  the join field from the clipboard on first visit. The friends standings list only ever shows real
  people who joined — never the practice bots. The table itself always seats 4 opponents (hero + 4
  = 5 players in the room): real friends fill seats first (a friend actually seated at this table
  goes first of all), and practice bots pad any seats a small group leaves empty
- **Referral rewards that pay the inviter** — inviting and joining are both rewarded: a joiner gets
  +200 welcome chips the moment they join, and the inviter gets +100 chips per real friend who
  joins their link, with a toast and (when enabled) a local notification ("Maya joined your
  table!"). Credit is derived live from who invited whom, never a counter that can drift, and each
  join pays exactly once even across a relaunch. Taking the sweep pot puts one gold "Invite a friend, you both
  get chips" link on the result sheet (not during the coached first hands); it opens WhatsApp with the win as the hook
  ("I just took the sweep pot (150 chips)…") and the usual join link. Firebase logs `invite_shared` (channel and source:
  `invite` or `sweep_win`), `invite_opened` when a valid link reaches the app, and `invite_reward_granted` (role
  `friend` or `inviter`, chips) so the invite funnel can be measured
- **Real table presence** — a lobby table card shows real friends actually seated there right now
  ("Maya is here", with her avatar) and lets you tap straight in to join them — replacing the old
  hardcoded "2 friends here" placeholder text
- **Play-day streak** — playing at least one hand a day builds a streak that adds up to +250 chips
  on top of the daily bonus (+50 per consecutive day, capped at 5 days), with a local "your streak
  ends tonight" reminder if the day is about to lapse unplayed
- **Friends standings at the table** — while the other seats and the dealer play, the action
  panel shows your group's hourly race (your row always visible). Only once real friends have
  joined; with practice bots at the seats there is nothing to rank
- **Hourly & daily points** — net chips won roll into real per-hour and per-day buckets that reset
  on the clock and sync to the group after every hand and once a minute
- **Overtake alerts** — when a friend's score passes yours, you get an in-app toast plus a local
  notification ("Maya just passed you on the hourly leaderboard"). Honors the Settings →
  leaderboard-notifications toggle. These are local notifications (app running); remote push
  needs an APNs entitlement a free personal Apple team cannot sign
- **Daily chips claim with a 7-day streak** — claiming opens a gold overlay with a D1–D7 streak
  ladder: days 1–6 pay +250 chips, day 7 pays +1,000, and the ladder then restarts. A claim made
  within 48 hours of the last one keeps the streak alive; later than that resets it to day 1. The
  last claim time and streak day are persisted (`shared_preferences`) so restarting the app can't
  re-arm the claim early or forget the streak. The Shop's Daily bonus card shows the upcoming
  day's reward, or a live "Next in 23h 59m" countdown while on cooldown (so does the button on the home screen), and a scheduled local
  notification quoting the right amount fires the moment it unlocks — even if the app is closed.
  Honors the Settings → Daily reminder toggle
- **Rebuy, on a cooldown** — dropping below a table's minimum offers a Rebuy to 1,000 chips, once
  every 4 hours (with a live countdown while cooling down), whenever no rewarded video can play; with a video ready the
  video is the only offer. Replaces the old free, unlimited
  "Reset bankroll to 1,000" in Settings — without a real cost to running out of chips, there was no
  reason to ever claim the daily bonus or invite anyone to race you
- **Comeback Boost (disclosed, optional)** — short-stacked (under six minimum bets) or on a two-loss streak, your opening
  two cards are the best of 3 candidate pairs from the real shoe instead of one blind draw. It is a Settings switch
  ("Comeback Boost", **on by default**, saved with the other toggles) with a one-line explanation, and has its own
  line in How to play. Off deals your cards straight from the shuffled shoe; nothing else is rigged either way.
- **Social table** — friends, lobby, leaderboard, seat plates with avatars, and a table-chat
  bottom sheet over the dimmed felt: named message bubbles (yours right-aligned in gold) plus
  quick-reply chips (GG, Nice hand, Ouch, One more, Dealer luck) that post a real "You" bubble
  and float the reaction over the table — canned replies only, so there is nothing to moderate
- **Progress that survives a relaunch** — your bankroll, all-time stats, recent-hand history,
  live hourly/daily points and settings are written to disk after every settled
  hand and every settings change, then restored before the app publishes anything to your
  friends' group. Point buckets still roll over on the clock, so a relaunch can never resurrect
  a finished hour's score, and the rebuy offer now appears whenever your stack falls below the
  table minimum rather than only at exactly zero
- **Three-hand tutorial** — a new player's first three hands are coached by a card above the
  action panel ("COACH · HAND 1 OF 3" with progress dots; at the result it moves onto the result sheet
  so it never covers the seats), one lesson per hand: playing a hand (bet → hit/stand → result), reading the
  dealer's up-card and what a push is (taught at the result only when the hand actually pushed; any
  other result repeats the hand-vs-dealer lesson), then the bigger moves (double/split/surrender) and the
  sweep pot. The card changes with the phase, explains insurance whenever the dealer shows an
  Ace, and quotes the real minimum of whichever table you walked into. "Skip" turns it off; the
  progress is saved, so a relaunch resumes at the right lesson and a player who already has
  hands on the clock is never re-tutored
- **How to play guide** — a full rules reference (goal, card values, every move, dealer rules,
  payouts, the sweep pot, chips and limits) in a bottom sheet, reachable from Settings, the table's ⋮ menu
  and from "Full rules" on the tutorial card without leaving a hand in progress. Settings
  also replays the three-hand tutorial
- **Stats** — the player's level, VIP club and next unlock, then this session and all time (hands, wins, win rate, blackjacks, streaks) plus the
  last ten hands as a colour-and-glyph strip
- **Sound effects** play for chips, deals, turns, wins, losses, pushes and blackjack.
- **Dealer voice** — Maya calls each opponent’s first name and final total in seat order,
  for example “Mia, eighteen.” She announces the sweep pot or “No sweep pot” before
  calling your name and total. In Heads-Up she skips the pot call. She updates your
  total after a hit, double or split. Guests hear “You have” followed by the number.
  If Android has no offline audio for a name, Maya says the number and the caption keeps the name.
- **Bust reactions** — When a player goes over 21, Maya calls their first name and teases
  them. She shuffles 40 lines independently of the cards, with no repeats until all 40
  have played. The reactions also cover hits, doubles and both split hands. Guests hear
  “You bust” before the joke. Muting speech leaves the caption visible.
- **Sweep pot lesson** — on the third tutorial hand at tables with a sweep pot, Maya explains
  where the chips come from and how you win, including ties for the best total. Tap her to
  replay the explanation while the tip is visible. Dealing or skipping ends it immediately.
- **Spoken results** follow the outcome tone. Maya reacts to a win, loss, push, sweep or natural.
  When you win the hand and the sweep pot, Maya shouts one of 20 cheers, including
  on a natural blackjack. She uses all 20 before repeating one. Tap her at the end
  of the hand to replay the same cheer.
  When you beat Maya but another player wins the sweep pot, she explains that the other
  hand was higher. She names Mia, Jordan, Sam or Priya and says “another player” for
  other names. Muting her voice keeps the caption. Tying for the highest winning hand
  still gives you the pot.
  The result sheet shows the exact payout. A sweep adds a drum flourish after the voice.
- **Dealer totals** — Maya says “I have fourteen” as the hole card turns over, then calls
  her running total after each draw. She names a blackjack or bust. She waits at least two
  seconds after the reveal and lets each total finish before drawing the next card.
- **Hand-total circle** — your live card total appears beside your bet, ringed in gold
  until you bust, when it turns red.
- **Speech and captions** — all spoken lines, including amounts assembled from recorded words,
  use Maya’s voice channel, captions and mouth animation. Game calls interrupt optional
  comments. Most calls that would start more than three seconds late are dropped.
  Split busts and the dealer reveal can wait longer so both hands get their calls.
- **Voice toggle** — every spoken call-out above (hand totals, results, the sweep pot, and the
  opponents’ totals and busts) can be switched off without silencing the tones, from the onboarding
  screen before the first hand and from Settings → Sound & haptics afterwards. It sits under
  "Sound effects", so muting sound mutes the voice too and the Settings row dims while it is off
- **Table mute** — tap the speaker below the back arrow to stop effects and speech immediately.
  Tap again to restore sound. The choice is saved and the separate voice preference stays intact.
- **Haptics** — Android taps confirm bets, clearing a bet, moves and sound changes. Turn alerts
  and win patterns also work while muted. Switch vibration off in Settings → Sound & haptics.
- **Respectful review requests** — after a *big win* (you take the Sweet Pot, hold a natural blackjack, or
  net at least 5x your stake, 3:2 and the pot included) the game can request Google Play's in-app review
  card (Android only; Play decides whether it shows). Never in the first 24 hours after install. Completed
  requests wait 30 days, with a three-request cap; requests that could not be made wait seven days. Only the
  official Play API is used: no pre-question, no reward, no rating gate. Attempts, outcomes and cooldowns
  survive relaunch. A failure does nothing: the store page never opens on its own.
- **Evening gift at 8 PM** — a daily local notification at 20:00 on the device clock. Its text rotates through five
  play-money variants by local date ("Your free $500 chips are waiting!", "The dealer is on a losing streak", "The sweep pot is
  up for grabs", "Keep your streak alive", "The table is open"), each localized in all nine languages. Tapping it opens the app and credits +500 play chips once per local calendar date, with a
  toast; a second tap the same day does nothing. It is separate from the daily-bonus ladder and the play
  streak (a tap never claims the ladder). Re-armed on launch, on every resume (so a new day or a time-zone
  change moves it to the next 20:00) and when the Settings → Daily reminder switch changes; off cancels it.
  The Android notification permission is requested once, after a won hand (at least 5 hands played), never
  at first launch; the Daily reminder switch asks it too. Play chips only, no real money.
- **Invite landing page** — https://blackjack21-v2.web.app serves the invite link and the privacy
  policy, auto-deployed by GitHub Actions on every push to `main`
- **Branded link preview** — sharing the invite URL (WhatsApp, iMessage, Facebook, etc.) shows a
  custom casino-themed card: an Ace of Spades and King of Hearts fanned on a felt table, the
  "Blackjack 21: Sweep the Pot" title, and a real description, instead of a generic placeholder
- **Multi-language gameplay** — Settings, core table controls and labels, results, the three-hand
  coaching and reference rules support English, Spanish, French, German, Portuguese, Russian,
  Chinese, Japanese and Arabic (9 locales, `Unity/Assets/Resources/Locales/*.json`). Arabic
  renders right-to-left with letter shaping. The reporting question and buttons
  are translated too. Lobby, social, legal documents and some accessibility copy remain English.
- **"More games: Video Poker" link** — Settings has a row (card icon, "Free video poker,
  no ads", translated into all nine languages) that opens the developer's Video Poker game on
  Google Play in the Play app, tagged `utm_source=blackjack21` so those installs can be traced
  back here. If nothing on the device can open the link, a SnackBar says so instead of the tap
  silently doing nothing
- **Admin panel: time played per player** — `admin.html` shows each player's total time in the
  game (Overview leaderboard, and a sortable column on the Players tab), from foreground time the
  app reports to `leaderboard/{uid}.playSeconds` while usage reports are enabled.
- **Rewards tab** (`RewardsScreen`: missions, season and achievements, a tab each). The rules
  are plain C# in `Core/Meta.cs` and `Core/Strategy.cs`; `GameController.Meta.cs` pays the chips and shows the toasts.
  Everything is saved in the `meta` block of the save blob; a save from before it starts with XP for the hands already
  played (15 per hand), without paying those levels in one go.
  - **Daily missions** — three a day, one easy, one medium and one harder, drawn from the local date so they stay the same
    across launches: play, win, double, make 21, take the sweep pot, split, win chips, play tournament hands, get a blackjack,
    a 3-win streak, hands at Silver or VIP, win a side bet. A finished mission waits for a tap to claim its chips (200–700)
    plus 40 XP; a new day starts them over.
  - **Weekly goal** — 150 hands Monday to Sunday pays 2,000 chips once, automatically.
  - **XP and levels** — 10 XP a hand, +10 for a win, +15 for a blackjack, +10 for the sweep pot. Level *L* needs 50·L·(L−1)
    XP in total and pays 100·L chips. **Silver opens at level 3, Night Club 4, VIP 6, Gold 9, Diamond Room 15 and
    Penthouse 20** (Bronze, Corner, Trio and Heads-Up are open from the start); a locked room shows "Opens at level N" and the lobby never recommends it. The Stats tab says what the next unlock is.
  - **VIP club** — from the level: Bronze (1–4), Silver (5–9), Gold (10–19, daily bonus +25%), Platinum (20–29, +50%),
    Diamond (30+, +100%); Silver adds 10%. The daily bonus, its Shop card and its reminder all quote the boosted amount.
  - **Achievements** — 20, from hands played, wins, blackjacks, sweep pots, win streaks, level, missions, tournaments won
    and side bets won; each pays 100–3,000 chips once, with a toast, and the tab lists them with progress.
  - **Season track** — four-week seasons (counted from 5 Jan 2026): every XP point also moves a 15-tier track that pays
    150–850 chips a tier; the last tier also gives the gold card back. The track restarts with each season.
  - **Shop** (`ShopScreen`, its own tab) — chips are never sold for money: they come from the rewarded video (+500 chips,
    30-minute cooldown, 5 a day), the daily bonus and inviting a friend. **Card backs** (blue and green 2,000 chips, black and purple 5,000; emerald
    at level 10; gold from the season) recolour every card back dealt.
  - **Events** (`GameEvents.cs`) — six short games on the same engine, each with its own chips and its own plays per day:
    **Sprint** (5 hands, 800/300/100, 3 a day), **Tournament** (below), **Grand Tournament** (20 hands from 2,500 chips at a
    $50–$1,000 table, 5,000/2,000/750, once a day), **Duel** (8 hands against one player for 600, 3 a day), **Double Up**
    (turn 1,000 into 2,000 within 12 hands for 1,000, 3 a day) and **Hot Streak** (each win in a row raises the prize:
    50/200/500/1,000/2,000; a push is safe, a loss ends it, 3 a day). The table shows the hand, the place or the goal.
  - **Tournaments** — up to 3 a day: 10 hands against the four practice seats at a $25–$500 table, everyone on a fresh
    1,000-chip stack while the player's own bankroll waits aside (chips earned meanwhile go to it). Each seat's stack moves
    by its own hands against the dealer; a stack under the minimum ends the run early. 1st/2nd/3rd pay 2,000/750/250.
    Leaving the table, or the app closing mid-run, forfeits the prize and returns the bankroll; once the run
    has ended the prize is paid either way. Tournament chips never reach
    the friends' race, and the room is reported to Firestore as no room.
- **Side bets** (betting panel switch, off by default) — Perfect Pairs (mixed 6:1, coloured 12:1, perfect 25:1) and 21+3
  (flush 5, straight 10, three of a kind 30, straight flush 40, suited three of a kind 100), each staked at the table
  minimum and settled the moment the cards are dealt, with a toast for a win. They sit out a hand the stack cannot cover.
- **Hint button** — on the player's turn, "Hint" names the basic-strategy move for this table's rules (multi-deck, dealer
  stands on all 17s, double after split, late surrender) in a toast. It never plays the move.
- **Toasts queue** — several rewards from one hand each get their own toast in turn (up to four waiting) instead of
  replacing each other.

## Getting Started

The game is a Unity 6000.3.25f1 project in `Unity/` (Android, IL2CPP ARM64 + ARMv7). Everything — every screen,
dialog and the felt — is built in code at runtime, so the scene is empty and there are no prefabs.

```bash
# once per checkout: fetch Firebase (~760 MB, not committed) and configure the project
Unity/tools/install_firebase.sh

# then fetch the Google Mobile Ads plugin (~2 MB, not committed); without it the game simply has no ads
Unity/tools/install_admob.sh

# build the development APK (signed with the debug key) -> Unity/Builds/Android/blackjack21-unity.apk
/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -quit \
  -projectPath Unity -executeMethod Blackjack.EditorTools.BuildTools.BuildAndroid -logFile /tmp/build.log

adb -s <serial> install -r Unity/Builds/Android/blackjack21-unity.apk
```

Keep `-r`: it upgrades in place so the player's save survives. The build is signed with
`~/.android/debug.keystore`, the key the old Flutter build used, so it upgrades that install too (saved
Flutter data does not carry over).

### iPhone build

The iOS build is offline: no Firebase or AdMob, so sign-in, friends, notifications and ads are hidden. Build it in a
worktree without those SDKs. `IosStoreBuild` exports an Xcode project with automatic signing:

```bash
IOS_BUNDLE_ID=com.micorlov.blackjack21-v2 IOS_BUILD_NUMBER=<n> IOS_ORIENTATION=portrait \
IOS_ICON=Assets/IosIcon/icon-1024.png IOS_PRE=Blackjack.EditorTools.BuildTools.Configure IOS_OUT=<absolute dir> \
/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity -batchmode -nographics -quit \
  -projectPath Unity -buildTarget iOS -executeMethod IosStoreBuild.Build -logFile /tmp/build-ios.log
```

Build the `Unity-iPhone` scheme in Xcode for the phone, then install it over USB or Wi-Fi with
`xcrun devicectl device install app --device <udid> <path to Blackjack21.app>`. Installing over the old version keeps the save.

For a preview, `Unity/tools/iphone_preview.sh` exports to `Unity/Builds/ios-preview/xcode` under its own
bundle id, so it installs beside the released game and leaves that game's save alone.

## Project Structure

```
Unity/
├── Assets/
│   ├── Scripts/Core/          # rules engine as plain C# (Blackjack.Core, no UnityEngine): cards, shoe,
│   │                          #   round engine, settlement, progression, RTL (ArabicShaper, Bidi)
│   ├── Scripts/Game/          # GameController (paced NPC/dealer turns, audio/haptic cues, bonus, social),
│   │   │                      #   services behind interfaces with Null implementations
│   │   └── UI/                # runtime UI toolkit + every screen (onboarding, lobby, table, shop, rewards,
│   │                          #   stats, friends, settings), dialogs, overlays, the felt shader view
│   ├── Scripts/GameFirebase/  # Firebase-backed services, compiled only when FIREBASE_SDK is defined
│   ├── Scripts/GameAds/       # AdMob service with consent, compiled only when ADMOB_SDK is defined
│   ├── Scripts/Editor/        # BuildTools (configure + Android build), ProjectSetup, audio import
│   ├── Editor/                # IosStoreBuild: exports the offline iPhone Xcode project
│   ├── IosIcon/               # 1024 px iOS app icon
│   ├── Resources/             # Locales (9 JSON files), Sfx, Fonts, Maya (voice, deck, venues), Portraits, Felt shader
│   ├── Plugins/Android/       # BlackjackExtras.androidlib: permissions, invite-link intent filter, GoogleIdToken.java (Google account picker)
│   └── Tests/                 # EditMode (NUnit) and PlayMode (offscreen screenshots)
├── tools/                     # install_firebase.sh, install_admob.sh, unpack_unitypackage.py
docs/design-concepts/the-seat/ # the design reference: ten table states, the overview and the PDF
hosting/                       # Firebase Hosting: invite landing page, privacy policy, assetlinks.json
play-assets/  tool/            # Google Play listing artwork and the store upload scripts
firestore.rules  firestore.indexes.json  firebase.json  .firebaserc
admin.html  push-admin.html  dashboard.html   # admin pages (deploy-admin.yml publishes the first two)
```

`tool/gen_voice.py` and `tool/make_icons.py` were written for the removed Flutter tree and still target
its `assets/` and `android/` output paths. The legacy voice generator does not produce Maya’s voice or lip sync.

### Unity internals

- `Unity/Assets/Scripts/Core/` — the rules engine as plain C# (`Blackjack.Core` assembly, no Unity
  references). Every step is a pure function from one immutable `RoundState` to the next; timing is left
  to the caller (`GameController`). `Meta.cs` holds missions, levels, achievements, the season, card backs and
  tournaments; `GameEvents.cs` the events and how each one ends and pays; `Strategy.cs` the basic-strategy hint and the side bets.
- `Unity/Assets/Tests/EditMode/` — 310 NUnit tests (rules, betting, settlement, progression, controller,
  RTL, contrast, turn order, turn timer). `Unity/Assets/Tests/PlayMode/` holds the scenario registry (`Scenarios.cs`), the
  screenshot test (`ScenarioShots`) and the design-rules audit (`RulesAudit` + `rules-baseline.txt`).
- `Unity/Assets/Scripts/Game/UI/Type.cs` — the type ramp (`Type.Display` … `Type.Caption`, `Type.Numeral`)
  and `Type.Floor` (12); `TextFloor` keeps a label at the floor however its parents are scaled;
  `Core/Contrast.cs` is the WCAG luminance/ratio maths the audit uses. A `FloorScope` on the felt gives
  every label created under it a `TextFloor` automatically (the hero area opts out until its redesign).
- Turn order lives in `RoundEngine`: `SeatsActingIn(phase)` puts the hero last
  (every seat acts in `RoundPhase.Npcs`, before the hero; `RoundPhase.NpcsAfter` is kept but empty), and
  `FeltMetrics.SeatSlot(i)` places each seat on the curve of the felt in that order (first base on the
  right in every language). The turn clock is `GameController.TurnTimer.cs` (`RoundState.TurnDeadline`)
  and `TurnTimerView` draws it.
- Private-room art: `Resources/Shaders/Felt.shader` (the rail and the lamp-lit cloth; the room's colours come from
  `Theme.ClothOf`), `Game/UI/Gfx.Seat.cs` (cards, backs, crowns, chips, portraits, each baked once and cached) and
  `Game/UI/ArcText.cs`. `W.Portrait`, `W.Face` and `W.HeroPhoto` (`Widgets.cs`) draw the people; `FaceLight`
  (`Game/UI/Ui.cs`) lights the filled buttons from above.
- The felt (`Game/UI/Screens/Table/`): `FeltView` owns the canvas, cloth and print and lays out
  `DealerView`, four `SeatView`s (portrait, cards over its lower half, name and total) and
  `HeroView`; `FeltBits` holds the shared pills, chip stacks, bet rings and glows; `FeltEffects` flies
  chips from each seat's ring to yours, and pins the ribbons and the result float. Every row comes from
  `FeltMetrics` (`Y()`, `X()`, `SeatSlot`). `TablePanels` builds the controls from `W.SeatButton` (gold,
  light, wood and loss finishes) and `W.OutlineChip` in `Game/UI/Widgets.Seat.cs`; `TurnTimerView`
  is the turn row.

Firebase (Auth, Firestore, Analytics, Crashlytics — SDK 13.17.0) is **not committed**: it is ~760 MB of
native libraries. `Unity/tools/install_firebase.sh` downloads Google's official zip, verifies its SHA-256,
unpacks the four `.unitypackage`s into `Unity/Assets` with `tools/unpack_unitypackage.py` (Unity's own
importer hangs headless once the External Dependency Manager starts); the Firebase console
`Assets/google-services.json` (public client keys) is committed. `BuildTools.Configure` then defines
`FIREBASE_SDK`, which switches on the `Blackjack.Game.Firebase` assembly (`FirebaseSocialService`,
`FirebaseAnalyticsService`, `FirebaseRegistration`). Without the SDK the game runs on the offline Null
services. Firestore collections and fields (`players`, `groups/{code}/players`, `leaderboard`,
`config/features`) are unchanged, so a group created on an older build still works.

Google Analytics: the Firebase project `blackjack21-v2` is linked to the GA4 property `blackjack21-v2`
(property ID 559173540) in the Google Analytics account "Default Account for Firebase" (account
265592677, owned by micorlov@gmail.com), with an Android and an iOS data stream. The link is made in
the Firebase console (Project settings → Integrations → Google Analytics), not in code: the game sends
events through `FirebaseAnalyticsService` as before, and they now appear in that property. Events
reach it only from builds that include the Firebase SDK and only while Settings → analytics is on.

What is reported (`AnalyticsEvent` in `Interfaces.cs`; most of it is read off state changes in `GameController.Reports.cs`):
- `screen_view` for every screen and tab, and for every page, dialog and sheet opened over it (`page_club`, `sheet_rewarded_offer`).
- `player_move` (the move, the total, the dealer's card, what basic strategy says), `insurance_answered`, `bet_rejected`.
- `hand_played` with the bet, totals, result, net, chips and seconds; `hands_milestone` at 3, 25, 50 and 100 hands.
- `table_entered`, `table_left` (hands, net and seconds of the visit), `table_locked`, `maya_introduced`.
- `ad_offer_shown`, `ad_video_started`, `ad_video_closed`, `ad_video_unavailable`, `ad_reward_earned`, `ad_paid`.
- `setting_changed`, `mission_completed`, `unlock_achievement`, `level_up`, `bonus_game_finished`, `club_bank_collected`.
- User properties: `player_level`, `club_level`, `hands_played`, `signed_in`, `friends_group`, `game_language`, `sound`, `cpu_bits`.
  Crash reports carry the same values and the open screen.

GA4 shows a parameter in its standard reports only after it is registered there (Admin → Custom definitions).

The adb build sends nothing, so tests do not count as players. To check reports from it, run
`adb shell setprop debug.firebase.analytics.app com.micorlov.blackjack21_v2` and restart the game: the events go to
GA4's DebugView only. Turn it off with the value `.none.`.

Not yet verified: Google sign-in (needs an interactive account on a device) and Play in-app review
(the card only appears in a build installed from Google Play, e.g. the internal testing track).

### Regenerating the store assets

Screenshots and the trailer come from a real session, never a mockup. Capture on a device or an
emulator (`emulator -avd <name>`), install the release APK, then:

```bash
adb exec-out screencap -p > play-assets/raw/<name>.png      # one per screen listed in the script
python3 tool/make_store_shots.py                             # composes screen-*/tab*-*.png

adb shell screenrecord --bit-rate 16000000 --time-limit 180 /sdcard/trailer.mp4   # play a few hands
adb pull /sdcard/trailer.mp4 /tmp/trailer-raw.mp4
python3 tool/make_trailer.py /tmp/trailer-raw.mp4 play-assets/trailer.mp4
```

`play-assets/trailer.mp4` is the listing video: 1920×1080, about 36 seconds, loudness-normalised to
−16 LUFS. The dealer from the app icon (`play-assets/src/icon-master.png`) presents it. She opens and
closes it full frame, and in between she stands beside a phone that plays the recording and explains
each beat in a speech bubble: betting, the five-seat table, the goal of 21, hit or stand, beating the
dealer and sweeping the pot. Her voice is Kokoro `af_heart`, made through `tool/gen_voice.py`, so the
Kokoro install that file's docstring describes is needed. The bed is the game's own `Sfx/` clips. The
bubbles repeat every spoken line because Play autoplays the trailer muted. It is landscape because
Play shows the trailer in a 16:9 banner above the listing, where a portrait video is a thin strip.
The `SCENES` table in the script holds the recording timestamps for each beat, so a new recording
needs those times re-read (a 1 fps contact sheet of the capture is the quickest way).

Tablet captures come from the same emulator with `adb shell wm size 1200x1920` (and
`1600x2560`) plus a matching `wm density`; reset both with `wm size reset` / `wm density reset`
afterwards. The feature graphic is rendered from its HTML with headless Chrome at 1024×500.

`play-assets/presenter-01..04.png` are the first four phone screenshots and tell the game's twist, the
sweep pot: 01 is the payoff ("Beat the dealer. Take the table." over the real sweep result), 02 explains it
in three steps with crops of that same result screen (players who bust or lose to the dealer drop their bet
in the pot, you beat the dealer, the highest hand at the table takes it all), 03 is the big-cards hand and 04
the coached first hands. The icon's dealer presents each one with a tip that is true for the screen shown,
so the store images continue the story the icon starts. `tool/make_presenter_shots.sh` renders them from
`play-assets/presenter-shots.html` with headless Chrome (crops, positions and step art sit in its `SHOTS`
table). Her cutout, `play-assets/src/presenter.png`, was lifted from `icon-master.png` with Apple Vision's
subject lifting and its bottom edge faded. The phone set on Play is presenter-01..04 followed by `screen-03`,
`screen-05`, `screen-06` and `screen-07`, and the en-US short description reads "Free blackjack 21 with a
twist: beat the dealer, sweep the losers' chips." with a "THE TWIST: SWEEP THE POT" section under the full
description's opening paragraph.

Store *text* and *images* both go through the Play Developer API and need no browser:

```bash
python3 tool/play_images.py --language en-US    # feature graphic, icon, phone + tablet shots
python3 tool/play_images.py --all-languages --only icon,featureGraphic
```

The icon and the feature graphic are stored **per locale**, not once per app. A locale with no
screenshots of its own falls back to the default listing, but a locale that already has an icon
keeps showing that icon forever. So an upload naming only `--language en-US` leaves the Hebrew,
Russian, Arabic and every other listing on the previous artwork — use `--all-languages` whenever
the icon or the feature graphic changes.

Play rejects a screenshot whose long side is more than twice its short side, which is why the
phone set is composed at 1344x2688 rather than at the device's own 1344x2992.

Only three things still need the Console UI: the developer name, the app category and tags, and
the listing video (which must be a public YouTube link, so the MP4 is uploaded to YouTube first
and the watch URL then goes into the default listing's Video field in the Console; the API route is
blocked by the same `edits.commit` 403 as the images). Setting it on the default listing changes
every language, since no other locale carries its own video. Saving asks for an AI asset
declaration: the icon, the feature graphic and the trailer are labelled as AI-generated, and the
screenshots, which are real captures, are not.

### Publishing to Google Play

`tool/play_upload.py` does the whole release without touching the Play Console UI — the browser
route is a dead end here, because a release bundle is ~58 MB and browser file-upload automation
is capped well below that.

```bash
python3 tool/play_upload.py --aab <path-to>.aab --track internal --release-name "1.0.0 (1)" --notes-file tool/release_notes_en-US.txt
```

Pass `--version-code N` instead of `--aab` to put a bundle that is already on Play onto a second
track — Play rejects a re-upload of a version code it already has. Now that the app has been
published, `alpha` accepts `--status completed` too; the draft-only restriction that once limited
`completed` to `internal` no longer applies.

Bump `VersionName` / `VersionCode` in `Unity/Assets/Scripts/Editor/BuildTools.cs` before building — Play
rejects a bundle whose version code is already on the account. `BuildAndroid` writes the development APK
(debug key, for `adb install -r`); `BuildAndroidRelease` writes `Unity/Builds/Android/blackjack21-unity.aab`
signed with the Play **upload key**, read from environment variables so no password is in the repo:

```bash
export BJ21_UPLOAD_KEYSTORE=~/keys/blackjack21-v2-upload.jks
export BJ21_UPLOAD_ALIAS=upload BJ21_UPLOAD_STORE_PASS=... BJ21_UPLOAD_KEY_PASS=...   # never commit them
# ~/keys/blackjack21-v2-upload.env holds them as BLACKJACK21_V2_KEYSTORE(_PASSWORD), _KEY_ALIAS and _KEY_PASSWORD
Unity -batchmode -nographics -quit -projectPath Unity \
  -executeMethod Blackjack.EditorTools.BuildTools.BuildAndroidRelease -logFile /tmp/build-release.log
```

The release manifest carries `com.google.android.gms.permission.AD_ID`, which AdMob needs. Play fails the
commit with a 400 unless **App content → Advertising ID** in Play Console says the app uses one, so change
that declaration (along with **Ads** and **Data safety**) before the first release with ads. Analytics stays
off the ID through `google_analytics_adid_collection_enabled=false` in the `BlackjackExtras` manifest.

`BuildAndroid` compiles with `ADMOB_TEST_ADS`, which swaps in Google's public sample ad units, because real
ads on the developer's own phone break AdMob policy. Only `BuildAndroidRelease` requests the real units.

The AdMob app ID sits in two places that must stay equal: `GoogleMobileAdsSettings.asset`, and the
`BlackjackExtras` manifest. The plugin only writes the first into the build when Unity's active target is
already Android at startup, which the batch command does not guarantee, and the SDK crashes at launch without
it. Ads serve only once AdMob approves the account and the app, which needs `hosting/app-ads.txt` deployed. The
EEA/UK/Swiss consent message lives in AdMob under **Privacy & messaging**; without a published message for this
app, the consent check fails and no ads start anywhere.
Keep `tool/release_notes_en-US.txt` under **500 characters**; Play rejects anything longer.

Auth is a Google Cloud service account, `play-publisher@gen-lang-client-0324046629.iam.gserviceaccount.com`,
added under **Users and permissions** on the *Orlov Games* developer account (id `6720418432540497347`). Its
key is **not in the repo**: it lives at `~/.config/play/key.json`, so every run needs
`--key ~/.config/play/key.json` — `tool/play_upload.py` still defaults to `android/play-service-account.json`,
which no longer exists (the earlier `play-publisher@blackjack21-v2` key was deleted along with the Flutter
`android/` folder on 2026-10-14).

`~/.config/play/key.json` is gone too (checked 2026-12-28). 1.8.17 and 1.8.18 were uploaded with
`play-console-mcp@video-poker-6d665.iam.gserviceaccount.com`, a key that belongs to the video poker project; Michael
approved it for 1.8.18 only, so ask before using it again. The API has no field for the **AI asset declaration**: after
uploading images, open Store listings → Default listing → Next in Play Console, label them, save, and send that change
for review from Publishing overview.

Its **account permissions** grant "Release apps to testing tracks" but **not** "Release to production,
exclude devices, and use Play App Signing". With only that, an internal/alpha/beta release works while a
`--track production` run uploads the bundle, stages the release, and then fails the final commit with
`HttpError 403 … The caller does not have permission`. Play discards the whole edit when that happens, so
nothing lands and the version code stays free to retry.

Production was unblocked on 2026-10-15 by granting the permission **per app rather than account-wide**:
**Users and permissions → play-publisher → App permissions → Add app → Blackjack 21 Big Cards Offline →
Release to production, exclude devices, and use Play App Signing → Apply → Save changes**. Scoping it to
this app leaves the account's other apps (e.g. `com.eightballs.pool`) on testing-track access only. Take
care in that picker: `com.blackjackcoach.app` also matches a search for "Blackjack".

It can release to production as of 1.3.0 (4). Until then it could not: a `--track production` run
uploaded the bundle and staged the release, then failed on the final commit with `HttpError 403 …
The caller does not have permission`, discarding the whole edit — Play untouched, the version code
still free. The fix was ticking **Release to production, exclude devices, and use Play App
Signing** under **Users and permissions → play-publisher → App permissions**, alongside the
testing-track permissions it already had. A 403 on commit, with the upload itself succeeding, is
what that box being unticked looks like from the API.

**Managed publishing is off** for this app now, so a committed release goes to review by itself and
publishes when review passes — there is no longer a **Publish** button to remember in Publishing
overview. Anything else already sitting in **Changes in review** rides along with it.

### Verifying the invite deep link (Android App Links)

`hosting/.well-known/assetlinks.json` lists the local debug keystore's SHA-256 fingerprint and, since
2026-11-20, both Play app-signing keys, so an invite link opens the app directly on an `adb install`ed
build and on a Play-distributed one. If Play's signing key ever changes, repeat these steps:

1. Play Console → **Setup → App signing** → copy the **App signing key certificate**'s SHA-256 (not
   the upload key — Play re-signs the bundle with this one).
2. Add it to the `sha256_cert_fingerprints` array in `hosting/.well-known/assetlinks.json`, alongside
   the existing debug entry.
3. `firebase deploy --only hosting` (or merge to `main`; the workflow deploys `hosting/`).
4. Verify: `adb shell pm get-app-links com.micorlov.blackjack21_v2` should report the domain
   `verified`. Until it does, tapping a link still works — it just opens the web app (which
   auto-joins) instead of the installed app directly.

### Listing for 1.8.18

Everything is in `play-assets/1.8.18/`; the sources are in its `build/` folder.

1. `python3 build/store_text.py` writes the texts, release notes and captions, and checks Google's length limits. If `video.txt` holds the trailer link, it goes into every listing.
2. Copy `build/StoreShots.cs.txt` to `Unity/Assets/Tests/PlayMode/StoreShots.cs`, run that test with `BJ_SHOTS=<raw folder>`, then delete the copy.
3. `python3 build/render.py <raw folder>` writes `screens/` (not committed, 108 MB), `banners/` and `gallery.json`, the upload order for each language.
4. `python3 build/trailer.py <takes folder> trailer.mp4` cuts the trailer from screen recordings of the real game (1080x2400, recorded offline). Voice: edge-tts `en-US-BrianNeural`. Music: synthesized, no licence needed. It is on YouTube, unlisted, on the Michael Orlov channel: https://www.youtube.com/watch?v=qULuMUohlsw. `short-ad-qa`: 95/100; its one failed gate is the 1080x1920 size, which is for Shorts, while this trailer is 1920x1080 for the store page.

## Dependencies

| Package | Why |
|---|---|
| Unity 6000.3.25f1 | Engine; built-in render pipeline, Gamma colour space, uGUI + TextMeshPro |
| `com.unity.mobile.notifications` | Local daily-bonus and friends-activity notifications (Android channels) |
| `com.unity.test-framework` | EditMode and PlayMode tests |
| Firebase Unity SDK 13.17.0 | Auth, Firestore, Analytics, Crashlytics — fetched by `Unity/tools/install_firebase.sh` |
| External Dependency Manager | Bundled with Firebase; resolves the Android Gradle dependencies of both SDKs |
| Google Mobile Ads Unity plugin 11.6.0 | AdMob banner and rewarded ads, plus consent (UMP) — fetched by `Unity/tools/install_admob.sh` |
| `androidx.credentials` 1.3.0 + `googleid` 1.1.1 | Native Google sign-in: Credential Manager's account picker returns the ID token Firebase signs in with (Gradle dependencies of `BlackjackExtras.androidlib`) |
| `com.google.android.play:review` 2.0.2 | Google Play in-app review card — a Gradle dependency of `BlackjackExtras.androidlib` |

## Assets

- Rebuild the offline Android invite QR with `uv run Unity/tools/club_qr.py` whenever
  InviteLink.PlayStoreUrl changes. ClubShare serves only temporary scorecards from the
  app cache and removes cards older than a day when generating a new one.

- Club dialogue uses 43 existing English voice clips from the owner’s pokervsdeller project,
  under Maya/ClubVoice with captions and facial timing in ClubSpeech.json. MayaPostcards.png
  holds eight illustrations. The bonus logic in Core/BonusRound.cs adapts that project’s games.

- `Unity/Assets/Resources/CourtProfiles.png` contains the jack, queen and king in three equal
  cells from left to right. `CardViews.cs` places each profile and the corner indices.
  `CardPips.cs` draws each number card’s suit symbols in one mesh. `Gfx.Seat.cs` draws the
  paper and the back. Run the PlayMode `DeckTests` with `BJ_SHOTS` set to a folder to export
  the standard deck, compact four-color deck and a sample hand with the back.

- [Miami sunset dealer icon](play-assets/miami-21/README.md) contains the artwork and small-size
  previews for a separate blackjack app. The current game's launcher and store icon are unchanged.

- `Unity/Assets/Resources/Maya/` contains the portrait atlases, fitted body, motion data, city
  artwork, shaders and 192 English table clips with 50 Hz mouth and expression tracks. Adapted from
  the owner’s `pokervsdeller/Unity` project. See [model and motion credits](Unity/Assets/Licenses/DealerPerformance.md).
  `Scripts/Game/UI/Maya/MayaStage.cs` connects the portrait, captions, camera and table events.
  `Guests.png` holds four pairs of background card players. The stage samples each pair down
  to the brass table rim and keeps that edge aligned with the chairs as the room resizes.
  Maya’s dress uses the `BlackSatin.cginc` shader function.
  `LivingRoom.shader` uses `VenueLighting.cginc` to simulate emission, bloom and light shafts in
  the 2D artwork. Its light positions use the original texture coordinates. Keep mipmaps enabled
  on the four city textures and the `Rooms` atlas for the two bloom radii.

- `Unity/Assets/Resources/Locales/*.json` — the 9 UI languages (en, es, fr, de, pt, ru, zh, ja, ar),
  with right-to-left layout for `ar`.
- `Unity/Assets/Resources/Sfx/` holds only nonverbal effects. Table clips live in `Maya/Voice/` with additional dialogue in `Maya/ClubVoice/`.
  The 20 `sweepWin*` clips share one rotation for ordinary and blackjack sweeps.
  The five `sweepHigher*` clips cover the four practice names and a generic winner.
  Each of the 20 `joke*` clips has a pause between the first sentence and the punchline.
  Keep that pause the longest in the clip so the caption and expression change together.
  The 20 `name*` and 40 `tease*` clips join at runtime, including recorded names for all
  four practice seats. Common Hebrew spellings reuse the English recordings. For other
  first names, Android can use an installed offline voice. Its sound may differ from Maya.
  When unavailable, the caption still names the player and Maya says “Bust” before the joke.
  Each clip needs a caption and a matching track in `Maya/SpeechTiming.json`. Words used in
  amounts and totals are 32 kHz mono PCM with their own pauses. Each word ends on a 20 ms
  boundary so the joined animation stays aligned with the joined audio.
- `Unity/Assets/Resources/Fonts/` — Sora (Regular/SemiBold/Bold static instances), Instrument Serif
  Italic, Space Mono, and Cinzel Bold (a static 700 instance cut from the OFL variable font in
  `google/fonts`, used only for print on the felt; licence in `Unity/Assets/Licenses/Cinzel-OFL.txt`).
- `Unity/Assets/Resources/Locales/*.json` — the 10 UI languages (en, he, ar, es, fr, de, pt, ru, ja, zh),
  416 keys each; `ar` and `he` render right-to-left.
- `Unity/Assets/Resources/Sfx/` — sound effects and the spoken call-outs (`Sfx/num/` holds the spoken
  amounts, so adding a clip is just adding the file).
- `Unity/Assets/Resources/Fonts/` — Hanken Grotesk (Regular, Bold) for reading and Big Shoulders Bold (condensed) for
  headlines, figures and card ranks; both OFL, licences in `Unity/Assets/Licenses/`.
  OS fonts are added as fallbacks per language.
- `Unity/Assets/Resources/Portraits/` — AI-generated portraits shared with the blackjack trainer: `emily` (the host),
  `calder` (the dealer) and `anna`, `ben`, `carla`, `iris` (the practice bots). None is a real person.
- `Unity/Assets/Resources/Menu/` — the menus' rendered icons, chip piles, twelve room pictures and six event pictures, all original, made by
  `tool/make_menu_art.py` (Blender, run headless; the command is at the top of the script).
  Maya's lobby and high-hand lines in `Maya/ClubVoice` come from `tool/make_maya_lines.py` (Kokoro and `tool/bake_speech.py`).
- `Unity/Assets/Icons/` — launcher (adaptive foreground/background, legacy) and notification icons.
- `hosting/` — `privacy-policy.html` is the Privacy Policy URL the Play listing requires, served at
  `https://blackjack21-v2.web.app/privacy-policy.html`; `delete-account.html` is the account-deletion
  request page (`/delete-account.html`, the URL for Play's Data safety "delete account" field);
  `index.html` is the invite landing page;
  `og-image.jpg` is the 1200×630 link-preview banner.
- `play-assets/` — Play Store listing artwork; see **Regenerating the store assets**.

## Testing

EditMode (rules, betting, settlement, progression, controller, RTL — no graphics needed):

```bash
/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity -batchmode -nographics \
  -projectPath Unity -runTests -testPlatform EditMode -testResults /tmp/unity-results.xml
```

Firestore rules (`firestore.rules`) are tested on the **local emulator only**, with synthetic users and
nothing deployed: `firestore-tests/rules.test.cjs` covers deleting your own records, and refuses
cross-user, creator, admin and unauthenticated deletes. It needs a JDK 21 and Node:

```bash
cd /tmp && mkdir -p bj-rules-run && cd bj-rules-run && npm init -y && npm i @firebase/rules-unit-testing firebase
# a firebase.json whose "firestore.rules" points at this repo's firestore.rules, emulators on localhost
NODE_PATH=/tmp/bj-rules-run/node_modules npx firebase-tools emulators:exec --only firestore \
  --project demo-bj21-rules --config <that firebase.json> "node --test firestore-tests/rules.test.cjs"
```

A QA-only APK for the deletion test points Firebase at the Auth and Firestore emulators on this Mac
(`BuildTools.BuildAndroidEmulatorQA`, env `BJ_QA_CLEARTEXT=1`, define `BJ_FIREBASE_EMULATOR`); it never
ships and never touches the live project.

`firestore-tests/legacy-payloads.test.cjs` replays every shipped client's real writes and queries (run it against the
previous rules and the new ones: both must pass), `rules.test.cjs` and `rules.hardening.test.cjs` are the adversarial
suites (set `RULES_FILE` for the legacy replay to test another rules file).

PlayMode tests render offscreen (needs graphics, so no `-nographics`); set `BJ_SHOTS` to the output
folder:

```bash
BJ_SHOTS=/tmp/shots /Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity -batchmode \
  -projectPath Unity -runTests -testPlatform PlayMode -testResults /tmp/play-results.xml
```

- `ScenarioShots` writes one PNG per entry of `Tests/PlayMode/Scenarios.cs` — every screen, the ten
  Seat table states plus a long dealer bust, every dialog and sheet, and the Arabic views.
- `RulesAudit` draws every scenario on five phone sizes (1080×2340, 720×1600, 1080×1920, 1600×2560, and 1080×2400 at
  density 3.0, a 360×800 dp phone whose UI the density floor draws larger) and
  checks the design rules in `CLAUDE.md`: no character under 12 units on screen (the felt's scale
  included), no tap target under 48×48, text at 4.5:1 and control outlines at 3:1 against the pixels
  really behind them, no text cut off by the screen edge and no page wider than the phone. Known violations are listed in `Tests/PlayMode/rules-baseline.txt`; a new one fails
  the test, and so does a fixed one whose line is still there. `BJ_SHOTS/rules-report.txt` lists every
  violation with its worst value. `BJ_RULES_BASELINE=write` rewrites the baseline from a full run;
  `BJ_SCENARIO=seat_` narrows either test to matching scenario names. The baseline is empty: any violation
  fails the test. The registry includes Arabic Seat states (`rtl_ar_*`).

A Core change is not done until the EditMode suite passes. Check on a device or emulator
(`adb -s <serial> logcat --pid=$(adb -s <serial> shell pidof com.micorlov.blackjack21_v2)`): the Firebase
lines show the SDK initialising and the anonymous sign-in.

## Changelog

### 2027-01-01
- chore: Submitted Android 1.8.19 (31) from `dc3e30e` through Google Play Console for a 100% production rollout after approval with [Maya release notes in 17 locales](play-assets/1.8.19/release-notes.json).
- feat: Maya speaks up during pauses, between hands and after results with 27 more recorded lines from `pokervsdeller`, including Heads-Up duel reactions.

### 2026-12-28
- chore: 1.8.18 (30) sent to Google Play production as a full rollout, together with the store name "Blackjack 21 Big Cards Offline" and the new texts and images in 17 languages. The privacy policy dated December 28 is live.
- fix: After a split, the cards no longer cover the total of each hand.
- fix: In the result panel, a long headline such as "You sweep the table" gets smaller instead of running into the amount.
- docs: Store listing for 1.8.18 in `play-assets/1.8.18/`: the new name, texts in 17 store languages, 8 screenshots for phone and tablet, the feature graphic and a 35-second trailer. The trailer is on YouTube (unlisted), and its link was added to all 17 store languages. That restarted the Google review of 1.8.18 the same evening.
- fix: Leaving a table in the middle of a hand plays the hand out (you stand) instead of taking the bet. Closing the app in the middle of a hand gives the bet back.
- fix: Leaving or closing the app after an event has ended still pays its prize, once.
- fix: The table menu and chat no longer reopen at the next table.
- fix: After the low-chips offer, the next hand deals again.
- fix: The turn clock waits while a dialog or a page covers the table.
- fix: In events, a dealer blackjack also takes the bets of seats that had no cards yet.
- fix: Stats fits a 360 dp phone; ten results in a row pushed the whole page past the right edge.
- fix: Friends connects by itself when the game was opened offline. An invite link also works for a player who is already in a group.
- fix: Signing out clears the friends group and starts a new guest. An account deletion that was given up no longer goes through later.
- fix: The group code field keeps what you type while the page updates. The Club friends page follows group and sign-in changes.
- fix: Save to cloud and the private table stop waiting after 20 seconds without an answer.
- fix: Choosing a card back in the Store replaces a Club back, and "In use" shows the right one.
- fix: Reminders work on Android 12 and older, where there is no permission to ask for.
- fix: Maya's voice welcome waits until the terms are accepted.
- fix: Arrows, the table menu and the sound button point and sit the right way in Arabic. The Club XP text matches its bar.
- fix: The accept screen, Stats, Friends, the leave and chat buttons, the invite message and the sign-in notices are translated. They were in English in all eight other languages.
- test: 15 tests for interrupted hands, events and sign-in (`InterruptionTests`). `RulesAudit` also reports a page that is wider than the phone.
- feat: The app is called Blackjack 21 Big Cards inside: welcome screen, legal pages and share texts. The home-screen label is "21 Big Cards".
- feat: Maya's table joined with the new rooms, events, missions, levels, season and shop. The table is Maya's, the menus are the "Private room" look.
- feat: The iPhone build works offline and leaves out friends, ads, notifications, usage reports and Google Play links.
- chore: `Unity/tools/iphone_preview.sh` exports an iPhone preview (or runs the tests with `tests`, the visual audit with `visual`) that installs beside the released game.
- feat: Two rooms with a new rule, High Hand and Showdown: the highest hand takes every bet on the table, even when the dealer busts.
- feat: Maya greets new players by voice and explains each table in the lobby, once. 16 new recorded lines with lip sync (`tool/make_maya_lines.py`), two room pictures.
- fix: The Android build also runs on phones with a 32-bit Android. The Unity builds were 64-bit only, so Play did not offer the game to them.
- chore: `Unity/tools/iphone_preview.sh android` builds the debug-signed Android APK.
- fix: One side-bet button at the table instead of two, so the felt keeps its room and its texts no longer overlap.
- fix: The iPhone welcome screen shows a taller Maya instead of an empty gap.
- fix: Ads never open on their own; only the banner and videos the player chooses remain.
- fix: Club progress saved before the new rooms keeps its table wins.
- feat: Usage reports cover the whole game: every page, move, bet, table visit, setting, mission and ad video, plus player traits. The privacy policy lists them. Still only for players who allow reports.
- fix: On small phones the felt keeps full-size cards, and its texts no longer overlap before the deal.
- fix: Maya's head is no longer cut off in the lobby, and the welcome screen has no empty gap.
- fix: A gap between the two buttons at the top of Friends.
- fix: The Daily five challenge has its button back, on the Club page; joining the two versions had left it without one.
- fix: The result sheet no longer cuts off its headline when a pot win and a coach card show together.
- fix: The third coached hand no longer explains the sweep pot at tables that have none or follow the High Hand rule.
- fix: The quick replies in Table chat sit in two rows, so long ones keep clear of the button edges.
- fix: Back arrows point the right way in Arabic.
- test: The screen tests and the design audit draw the online screens that Android players see (friends, invites, cloud save), not the offline preview.

### 2026-12-26
- feat: Added live group duels, tournaments, spectator standings and result replays.
  Tested concurrent clients and deployed only the liveRooms rules to blackjack21-v2.
- fix: Increased contrast for the betting prompt and red ranks on overlapping seat cards.
- feat: Added one-round side bets, adjustable pace, reshuffle animation and city passports.
- feat: Added friend challenges, weekly standings, profiles, daily gifts and private hands.
- feat: Added VIP rewards, a card album, Maya’s challenge and replay coaching.
- feat: Added multi-hand practice, configurable rules, elimination and manual cloud saves.
- feat: Share replay, daily and cup results as Android images. Completed Club translations
  across nine locales, fixed the postcard texture and added Club logic and PlayMode tests.
- feat: Added Club progression, daily and weekly challenges, practice, strategy hints and 12 bonus games.
- feat: Added table styles, voiced postcard chapters, chat choices and a cards-only preference.
- feat: Redrew all 52 cards with a lighter face, countable pips and navy court portraits with gold accents. The back has a woven navy pattern and a gold spade.
- feat: Mute sound from any table and feel stronger taps when betting and playing a hand.
- feat: Maya celebrates your sweep pot wins with 20 different cheers, captions and lip sync.
- feat: Play a first-to-three duel against Maya at Heads-Up and track your match record.
- feat: Replay the last 20 rounds from Stats, filter gains and losses, and see net chips by round.
- feat: Switch to a four-color deck in Settings.
- feat: Maya has 20 new quips when someone busts and 10 new jokes between hands, all voiced with captions and lip sync.
- feat: Redrew the eight card players beside Maya with distinct faces, evening wear and clearer cards and chips.
- fix: Kept “Blackjack pays 3 to 2” and the dealer rule curved and steady as the betting panel resizes.
- feat: Maya explains when you beat the dealer but a higher hand wins the sweep pot.
- chore: Removed Hebrew from the language picker. Devices set to Hebrew and players with Hebrew selected now use English by default.
- feat: Start playing without a Google prompt and choose whether to share usage and crash reports.
- fix: Moved the upper opponents closer to Maya, brought the lower pair inward and aligned chips under each hand. Player cards are 10% larger and opponent cards are 15% larger.
- feat: Maya tells ten voiced jokes between hands or on tap, with lip sync and timed punchlines.
- feat: Maya now addresses players by first name when announcing their hand totals, including in Heads-Up.
- feat: Maya calls out players who go over 21 by name with 20 playful lines, captions and lip sync.
- fix: Applied layout 07 to all five tables. The felt is 15% shorter, giving Maya more room above the cards.
- chore: Added a separate blackjack icon with Maya and a gold 21 against a Miami sunset.
- fix: Made Maya about 15% larger at all five tables and shortened the felt slightly. Hand announcements now leave room for the sweep pot on compact screens.
- feat: Added golden highlights, cool shadows, a soft vignette and light shafts to the lobby and all five tables, with reflections along the rail and felt.
- fix: Maya now voices every call at the table and explains how to win the sweep pot during the tutorial.
- fix: Betting chips now have ivory centers, beveled rims and shaded edges. Stacked chips cast soft shadows on the felt and show individually rotated edge markings.
- feat: Added Maya in black satin, voiced reactions with lip sync, city panoramas, a new lobby and redesigned blackjack tables. Renamed the practice player to Mia so she is distinct from the dealer.

### 2026-12-11
- docs: the second vertical ad now shows the app icon in a banner ("Free on Google Play") during all gameplay; the banner is shared in `marketing/brand_banner.py` and is a fixed rule for every promo video
- docs: second vertical ad, "12 against a 2: hit or stand?" (20.7 s, one real hand from build 1.8.13), with its build script and YouTube/Facebook post drafts in `marketing/2026-12-11/`. Passes the automatic quality gates; not posted

### 2026-12-06
- docs: growth agents now work from the 2026-12-05 checks (measure from `terms_shown`, open listing/invite fixes, consoles) and each loads the skills the promotion plan names

### 2026-12-05
- fix: **growth numbers count players, not test devices.** Usage reports are off on Play's pre-launch robots (Firebase
  Test Lab's `firebase.test.lab` setting) and in the adb test build, which had inflated first opens and uninstalls. The
  ACCEPT screen now logs `terms_shown` / `terms_accepted`, the missing step between `first_open` and
  `onboarding_entry_selected`, and every screen change (and the screen the app opens on) logs a `screen_view`, so
  engagement is no longer 91% "(not set)". Crash reports are unchanged.
- feat: **ask for an invite right after a sweep-pot win.** The result sheet shows "Invite a friend, you both get chips"
  when the player takes the pot, and the WhatsApp message names the win; strings in all ten languages. New Firebase
  events `invite_opened` and `invite_reward_granted`, and `invite_shared` now carries `source` and covers the share
  sheet and copied link too. The existing two-sided reward (+200 joiner, +100 inviter) is unchanged.
- fix: Hebrew had no "More games" label and sublabel (`moreGamesLabel`, `moreGamesSublabel`), which failed the
  every-key locale test.
- docs: growth baseline from Play Console filled into the promotion plan (132 acquisitions / 28 days, 20% listing CTR).
- docs: first growth-agent outputs: week-0 report and the numbers checklist (`docs/growth/reports/`), ASO keywords and
  10-locale listing drafts (`docs/growth/aso/`), proposed store experiments, and a first Short with scripts and post
  drafts (`marketing/2026-12-05/`). Nothing uploaded, posted or sent for review.
- docs: Google Play promotion plan (`docs/growth/promotion-plan.md`) and five growth agents in `.claude/agents/`
  (growth-lead, aso-specialist, creative-producer, retention-virality, ua-campaigns). Plan only; nothing launched.
- feat: the store listing now leads with the sweep pot: new first screenshots (the payoff, a three-step
  "how the sweep pot works", big cards, coached hands) presented by the icon's dealer, and an en-US short and full
  description that open with the twist. The four new shots are labelled AI-generated in Play (they carry the
  icon's AI-made dealer art). Sent for review together with the 1.8.15 rollout, which restarted that review.
- feat: **five more rooms**: Corner Table, Night Club, Gold Table, Diamond Room and Penthouse, up to $50,000 a hand, each with
  its own picture, cloth colour (violet, black, teal, royal blue) and opening level; $5,000, $10,000 and $25,000 chips.
- feat: **five more ways to play** beside the tournament: Sprint, Grand Tournament, Duel, Double Up and Hot Streak, behind a
  new **Tables / Events** switch on the home screen. The tournament moved there from the side buttons. The rules engine
  (`RoundEngine`, `Settlement`, `Shoe`) is unchanged; an event only decides when to stop and what to pay.
- feat: a stack too short for a high-limit room offers "Choose another table"; the "Silver or VIP" mission is now "Silver or
  higher" and counts the new rooms too.
- test: `EventTests.cs` plays every event to its end and checks the player's own chips come back with the prize; the new rooms,
  events and result sheets are in the screenshot scenarios and the rules audit.
- feat: **new menus, in the manner of the strongest blackjack apps** (what was studied and why: `docs/design-concepts/menus/`).
  A level and balance bar over every menu, five tabs with rendered icons and badges, rooms as a carousel of pictures, a green
  Play now, framed popups with a ribbon and an X, and a table menu with How to play, sound, chat and Leave Table. No rule, price,
  reward or limit changed.
- feat: **Shop tab** (`ShopScreen`) with every way to free chips and the card backs, moved out of Rewards.
- feat: Rewards is three pages: missions, season track, achievements (nearest to done first).
- feat: Settings is one short page; language, notifications, privacy and about have their own (`SettingsPages`). The note
  about AI portraits moved from the lobby to About.
- feat: 27 original rendered pictures in `Resources/Menu`, made by `tool/make_menu_art.py`; new texts `tabMissions`,
  `tabAchievements`, `collect`, `dayN`, `you` in all 10 languages.
- fix: headlines and buttons in Hebrew, Arabic, Russian, Chinese and Japanese are bold like the Latin ones; they fell back to a
  thin system font (`Fonts`).
- feat: the daily bonus popup greets a returning player at launch when the bonus is ready (once per launch, closed with the X).
- feat: chips fly to the balance and it counts up when a reward is collected or a table was left with a win.
- test: RulesAudit waits for a fade to end before it reads the screen; a busy machine could catch the table's banner halfway.
- fix: **Hebrew and Arabic names read correctly on a screen in another language.** They were drawn backwards, and Arabic
  letters unjoined, in the language list and for any player with such a name (`Bidi`, `UiText`).

### 2026-12-25
- feat: **the whole game has a new look, "Private room"**, the design of the poker trainer and the blackjack trainer: new
  table, cards, portraits, buttons, lobby, first screen, dialogs and fonts. It replaces The Seat, including the table art
  listed further down under this date. Rules, payouts, betting and turn order are unchanged.
- feat: practice bots, the dealer and the lobby host have AI-generated portraits, with a line in the lobby that says so (new
  text `aiPortraits` in all 10 languages). Friends keep their initial.
- feat: each room has its own cloth colour, on the table and on its lobby card.
- fix: in Hebrew and Arabic a card's rank stays at the left, so a fanned hand never hides it under the next card.
- refactor: Sora, Instrument Serif, Space Mono and Cinzel are gone; Hanken Grotesk and Big Shoulders replace them.
- feat: **the table looks like a real one.** The felt has a fine nap and falls into shade beside the padded rail, the leather
  catches the light and has a grain, the wooden edge has streaks, the shoe shows the deck at its mouth, and chips have a
  moulded rim and edge spots on top (`Felt.shader`, `Gfx.Seat.cs`).
- feat: **card backs carry a keyline and a spade medallion**, in every colour the player can choose.
- feat: **the first screen opens with a blackjack**, an ace and a king, in place of the gold "21" square.
- feat: gold and leather buttons are lit from above; the leather rim is brighter to keep its 3:1.
- fix: **cards cast a shadow again.** The shadow's fade ended almost at the card's own edge, so none of it showed.
- fix: **bet rings are whole ellipses of one even line.** They were cut flat at the left and right and drawn thicker there.
- fix: chip stacks have smooth edges, and small or turned cards, suits and chips no longer shimmer (mip maps).
- fix: the crown, tiara and cap on a large J, Q or K no longer touch the suit in the corner.
- fix: Daily bonus day cells are one size with round dots; the sheets' grip is a short bar again, not a full-width line; Stats
  tiles line up in equal columns; the leaderboard keeps clear of its tabs and has no stray line under its last row; an
  outline button's fill reaches its bottom edge and its label sits in the middle.
- feat: **no more full-screen ads between hands.** The game keeps the banner and the optional video for 500 chips; tapping
  Next Hand or Deal again never opens an ad. The interstitial unit, its pacing rules (`AdPacing`) and the `break_ad_shown`
  event are gone. The in-app privacy policy and `hosting/privacy-policy.html` no longer mention that ad (the hosted page is
  not deployed yet).
- feat: the offline iPhone build (from the `ios-store` branch) works with the current code; Settings hides both Google Play "more games" links on iOS; Rewards leaves out the video row there, since that build has no ads

### 2026-12-05
- fix: **a declined EEA/UK/CH consent stays declined** before Google's consent check answers, or when it fails, whatever the phone's region setting says. 1.8.16 (28).
- fix: **consent-mode defaults in the manifest**: analytics_storage granted, ad_storage, ad_user_data and ad_personalization_signals denied until the game sends the real answer. 1.8.15 (27).

### 2026-12-03
- docs: **1.8.14 (26) sent to Play production** (full rollout, en-US release notes; managed publishing off, so it goes live on approval).
- chore: **bumped to 1.8.14 (26)** for Play: Rewards, tournaments, side bets, Hint, skip-to-turn, deal again, court art.
- fix: **no empty strip between the tab bar and the banner after a cold start.** The banner's room was sized on the first
  frame, while the canvas scale was still 1, and refitted only when the banner's height changed, so on a phone whose ad
  filled at the reserved height the room stayed ~2.8x the banner (`AppRoot.Update` now refits when the scale changes too).
  The Friends tab's "Group code" box, seen drawn apart on its first open after such a launch, no longer is.
- fix: **a long dealer hand no longer covers the table-limits placard**; the dealer's cards keep clear of it, as they do of
  the dealer's total box, and tighten their overlap when room runs out.
- fix: **a dealer bust is called a bust** in the panel under the felt ("Dealer busts with 22."); it said "Dealer stands on 22."
- fix: **the table-limits placard's two lines no longer overlap** on a small felt. `TextFloor` raised a one-line label's font
  but not its fixed line box; it now grows the box with the font.
- fix: **the felt keeps its size from the first hand on.** The player's own turn (the tallest controls) is measured off
  screen as soon as a hand is dealt, and the room learned is kept across tables (`TableScreen.MeasureOwnTurn`), so the
  felt no longer shrinks when your first turn arrives or on the first hand at each new table or tournament.
- fix: **losing side bets are announced** ("Side bets: no win · -$50"); the stakes used to leave the balance unexplained,
  since the result sheet counts only the main bet. Side-bet toasts show "$" like every other amount.
- fix: **the result sheet no longer cuts the felt's balance line in half**; the line steps aside while the sheet (which
  shows the balance) is up.
- fix: **Settings' avatar colours fit narrow phones.** Six 48-unit swatches with fixed 12-unit gaps were wider than a
  ~407-unit screen and pushed every Settings card past the right margin; the gaps are now flexible.
- feat: **Skip to my turn.** A button during the opponents' turns plays the seats before you at once and gives you the
  turn; Firebase showed half of new players leaving between hand 1 and hand 10, with ~6-15 s of waiting per hand.
- feat: **one tap from install to the table.** On a fresh install the separate ACCEPT screen is gone: Play now / Continue
  with Google on the welcome screen is the acceptance (the consent line and links were already there). Only 53% of
  first opens reached that choice in Nov 2026. Updaters who never accepted still get the ACCEPT screen.
- feat: **one tap between hands.** After the coached hands the result sheet deals the same stake again directly
  (was READY FOR NEXT HAND, then DEAL AGAIN); "Change bet" keeps the old route. Break ads are unchanged.
- fix: the Settings "More games" row had no Hebrew text (`moreGamesLabel`, `moreGamesSublabel`); it is translated now.
- fix: **sizes meet Android's guidelines on narrow phones too.** The canvas scaled by screen pixels from a 412×892
  reference, so on a 360 dp phone one unit was only 0.89 dp: 48-unit targets were 42.5 dp and 12-unit text 10.6 sp.
  `DensityFloorScaler` keeps the same scale but never below the display density, so a unit is always at least one dp and
  the design rules' 48 units / 12 units are at least Android's 48 dp / 12 sp. Phones 412 dp wide or more are unchanged.
  `RulesAudit` gains a fifth phone (1080×2400 at density 3.0) to hold the narrower layout to every rule.
- fix: **the dealer's "Place your bets" call steps below the table-limits placard** when a small felt grows the
  placard's text (the 12-unit floor) far enough to reach it.
- feat: **court cards have art.** J, Q and K show a drawn plumed cap, tiara or crown over the suit on a warmer face lit
  gold behind the emblem, in place of a letter in a box; the corner index now always draws over the art
  (`Sprites.Court`, `CardViews.Court`).
- fix: **the felt keeps one size through a hand.** The controls' room is held at one height while betting and one for the
  whole hand (the tallest each has needed at this table and coach), and the result sheet keeps the hand's room instead of
  letting the felt jump larger behind it (`TableScreen.Tick`). The table no longer rescales between the seats' turns, yours,
  the dealer's and the result; between betting and the hand it eases over a few tenths of a second instead of snapping.
  A height counts only once the phase and the height have held for three frames: right after a phase change the layout
  still reports the old controls, and that stale height would otherwise become the hand's.
- fix: **nothing on the felt overlaps on a squeezed table.** The dealer's cards stay below the chip tray, the sweep pot
  pill stays below the dealer's cards, and the upper seats sit high enough that their cards end above the name pill of
  the seat below. "You lead" moves to its own small pill under the sweep pot (and the pot's decorative chips shrink to 18),
  so the pot row stays clear of the upper seats' name pills. While a hand is out the felt print ("Blackjack pays 3 to 2", "Dealer stands on all 17s") fades back
  to 40% so totals and pills read cleanly over it.
- fix: **the coached hands keep a larger table.** The coach card puts the lesson's title, its three progress dots and the
  "Full rules" / "Skip" links on one row (the "Coach · Hand 1 of 3" line is gone; the dots show which hand it is), so the
  felt and its cards get that row back on the first three hands. Skipping the coach now also lets the felt grow at once.
- fix: **the screen no longer jumps when the banner ad arrives.** Its height is reserved as soon as the ad service starts
  (after ACCEPT; Android's own AdMob `AdSize` gives the anchored adaptive height for the screen width, and nothing is
  requested), not seconds
  later when consent answers and the ad fills. Consent that ends without ads lets the room go; after a failed fill
  (offline) the room comes back only with an ad, so the 30-second retries never bounce the screen.
- feat: **lobby tables are marked by their chip.** Each room shows the chip its minimum bet is made of in place of a
  coloured dot, the balance wears a gold chip, and the ranges use thousands separators ("$100 – $1,000").
- fix: **the welcome screen's faint spade and diamond are drawn whole**, inside the screen, instead of cut off at the
  edges where they read as stray shapes.
- feat: **Rewards tab** with daily missions, a weekly goal (150 hands, 2,000 chips), XP and levels (Silver opens at level 3,
  VIP at 6), a VIP club that raises the daily bonus, 20 achievements, a four-week season track, and a store whose chips
  come only from a rewarded video, plus card backs bought with chips or earned (`Core/Meta.cs`, `RewardsScreen`).
- feat: **tournaments** against the practice seats, 10 hands on a fresh 1,000-chip stack, up to 3 a day, prizes 2,000 /
  750 / 250; the bankroll waits aside and comes back, with the prize, when the run ends.
- feat: **side bets** (Perfect Pairs and 21+3), off by default, and a **Hint** button that names the basic-strategy move.
- feat: toasts queue instead of replacing each other.

### 2026-11-26
- chore: **bumped to 1.8.12 (24).** Held, not uploaded, until Play's target audience is set to 18+.
- feat: **ads are no longer age-restricted.** The owner moved the game to an 18+ audience, so `AdMobService` drops the
  Teen ad treatment and raises the content cap from T to MA; ads may be personalised wherever the player's consent allows.
  The UMP consent flow (EEA, UK, Switzerland) and the consent-mode signals are unchanged. The in-app privacy text in
  `LegalContent.cs` still describes the 13+ / Teen setup and must be updated before this ships.
- fix: **the between-hands ad count survives a restart** (PlayerPrefs `bj_hands_since_ad`), so short sessions no
  longer reset the 5-hand count; the 4-minute gap is still per session.

### 2026-11-25
- chore: **bumped to 1.8.10 (22).**
- fix: **every paid ad impression is now counted in Firebase** as `ad_paid` (`ad_format`, `value` in currency units,
  `currency`, `precision`, `ad_platform=AdMob`), from the banner, interstitial and rewarded `OnAdPaid` callbacks, through
  the same switch and consent as every other event. Firebase's own `ad_impression` only started with the AdMob link on
  Nov 20, and GA4 showed far fewer than AdMob served; the manual event is named `ad_paid` so it never double-counts
  that one. Values arrive only once AdMob's impression-level ad revenue setting is on. No placement, cap or load change.

### 2026-11-23
- chore: **bumped to 1.8.9 (21).**
- feat: **first-launch ACCEPT screen** for the Terms of Service and Privacy Policy, shown once worldwide before anything else;
  Google's consent form (EEA, UK, Switzerland) now follows it instead of racing it. New `AcceptScreen`, `AppRoot.ShowAccept`,
  PlayMode scenarios `accept_terms` and `rtl_he_accept_terms`. Its three strings fall back to English in other languages.
- fix: **usage and crash reports are on by default everywhere**: the first-screen "Allow / Not now" question from 1.8.8
  (`AnalyticsAskSheet`, `ShouldAskAnalytics` and their tests) is removed, and the manifest now sets
  `firebase_analytics_collection_enabled=true` explicitly. Only the Settings switch and, in the EEA/UK/CH, Google's
  consent answer turn collection off.
- fix: **the between-hands ad is back to its 1.8.5 (versionCode 17) behaviour**, on Michael's decision and accepting the
  AdMob accidental-click risk: it opens at once on the Next Hand tap, with no 1 s delay and no invisible input blocker
  (`AdBreakActive` is gone), and the cap is again **5 hands and 4 minutes** (1.8.8 had 3 hands and 90 s). Restored from
  `ddfeba5`, the tree before 1.8.6 (`9fa3dbc`) added the delay. Tests no longer play whole hands.

### 2026-11-21
- chore: **1.8.8 (20) sent to Play production** as a full rollout, signed with the upload key, replacing 1.8.7 (19) in
  review (Play restarted the review). Carries the video-only Out of chips offer and the first-screen analytics question.
  Play's quick check flagged the required `android.hardware.screen.portrait` feature (the game is portrait-only, as 1.8.7
  was; no device lost) and it was waived. The PlayMode audit was not run on this build.
- feat: **the first screen asks about usage and crash reports.** A sheet on the welcome screen explains what the reports
  are for and what they never carry, with "Allow" (gold) and "Not now" (same size, outlined). Either answer is kept and can
  be changed in Settings; "Not now" stops collection at once. Skipped where Google's consent form already asks. Strings in
  all ten languages; two PlayMode scenarios (English, Hebrew) put the sheet through `RulesAudit`, and two EditMode tests
  cover when it is asked and that both answers stick.

### 2026-11-20
- chore: **bumped to 1.8.8 (20)** for the next Play release, carrying the video-only Out of chips offer; release notes in
  `tool/release_notes_en-US.txt`. The README's upload-key path now points at `~/keys/blackjack21-v2-upload.jks`, where
  the key is; the old `~/AndroidKeys/...` path no longer exists.
- feat: **out of chips offers the rewarded video and nothing else.** With a video loaded and off cooldown, the table's
  broke button is "Watch a video for 500 chips" and the Out of chips sheet shows only that route and one gold button. The
  free rebuy, daily bonus and invite routes are now the fallback for when no video can play. The table rechecks every
  5 seconds, so the button switches to the video by itself when one finishes loading or its cooldown ends. This removes the two-button
  sheet added earlier today (gold rebuy plus outline video), on which one tap on the outline button did a rebuy on the
  Samsung. Not in 1.8.7 (19), which was already in review; it ships with the next release.
- test: two PlayMode scenarios draw the video-only table button and sheet, so `RulesAudit` checks them.
- docs: `TASKS.md` records the first pass through the post-1.8.7 plan: the phone runs the current build, C# exceptions are
  proven to reach Crashlytics and Firestore, the `IN2025` traffic is named (automated runs outside Play) with a GA4
  comparison that excludes it, and the missing Play ratings are explained (the 1.8.2 review prompt was a stub). Two items
  were added: an unexplained rebuy from the outline "Watch a video" button, and a later re-measure of review prompts.
- docs: `CLAUDE.md` says what to do when adb loses the phone to a second adb server.
- docs: `TASKS.md` now holds the plan for everything still open after 1.8.7: device checks, the measurements to repeat once
  1.8.7 is live, and the items waiting on Google or Michael.
- chore: **Play's current app-signing key registered in Firebase** (SHA-1 `5F:47:26:BE…`, SHA-256 `F4:57:DB:FA…`), so
  Google sign-in keeps working on installs Play signs with it. `google-services.json` was not refreshed: the app reads only
  `default_web_client_id` from it, which is unchanged.
- fix: **the rewarded video can be chosen on the Out of chips sheet while a rebuy is ready.** The sheet has one gold button,
  for the first available route, and the free rebuy comes first, so the video row had no button at all unless the rebuy was
  cooling down (AdMob: 353 rewarded requests and 5 impressions in a week). When the video is ready but not first it now gets
  its own outline button under the gold one. Not seen on a device with an ad loaded; the PlayMode audit runs without ads.
- fix: **invite links can open the Play-installed app.** `hosting/.well-known/assetlinks.json` listed only the debug key; it now
  also lists both Play app-signing keys (the current one, `F4:57:DB:FA…`, and the previous one, `9B:24:EB:B2…`, which still
  signs every install). Live once `main` is pushed, since the hosting workflow deploys `hosting/`.
- docs: `tool/release_notes_en-US.txt` rewritten for 1.8.7, exactly as sent to Play (the invite-link line is left out until
  the new `assetlinks.json` is deployed).
- chore: **1.8.7 (19) sent to Play production** as a full rollout, signed with the upload key; in Google review on
  2026-11-20, and live after approval since managed publishing is off.
- fix: **a Google account that already has a player can sign in from a guest again.** Linking the account onto the guest fails
  with "This credential is already associated with a different user account", and the fallback that then signs into the
  existing account never ran: the SDK reports the collision as `FirebaseAccountLinkException`, which is not a
  `FirebaseException`, so `IsError` did not see its code. `IsError` now reads the code from both types, and the sign-in
  warning in the log names the exception type and code. This hit every reinstall and every second device.
- feat: **Google sign-in is now measurable.** `GameController.SignInGoogle` logs `login` (`method=google`) when it succeeds and
  `sign_in_failed` (`method=google`, `reason` = `canceled`, `failed` or `unavailable`) when it does not, so the Firebase Events
  report shows the success rate. Same 1.8.7 (19) build; covered by one EditMode test (286 in all).
- fix: **Google sign-in works on devices.** It failed at once ("Google sign-in failed") because Firebase's generic browser
  OAuth provider, which the Unity port used, does not support `google.com` on Android. Sign-in, linking a guest and the
  re-authentication before deletion now use Android's Credential Manager account picker (`GoogleIdToken.java`) for a Google
  ID token and hand it to Firebase as a Google credential. Also registered the debug keystore's SHA-1 `CF:7C:EA:D8…` and
  SHA-256 on the Firebase Android app (they were missing), and **Google Play's app-signing key** (SHA-1 `4C:00:D6:A2…`, which
  signs every copy installed from Play and was also missing, so sign-in could not work in the Play version), and refreshed
  `Assets/google-services.json`. The app-signing key is in Play Console → Setup → App signing; register it again if it ever changes.
- chore: version 1.8.7, versionCode 19.

### 2026-11-17 (comeback disclosure, translations, ads, rotating reminder)
- feat: **Comeback Boost is now a visible Settings switch** (on by default, saved as `comebackOn`, old saves stay on), with a one-line
  explanation and a How to play section; off means a straight deal (`Comeback.TriesFor(..., enabled)` returns 1). Localized in all 10 languages.
- feat: **rotating 8 PM reminder**: five title/body pairs (`eveningTitle1..5`, `eveningBody1..5`) picked by local date
  (`EveningGift.VariantFor`), one notification per day, the next 7 days scheduled ahead (not repeating, so a player away more than a week
  stops hearing from us; every launch/resume/language change re-arms). The +$500 once-per-date reward is unchanged. Play-money wording only.
- fix: the daily-bonus and streak reminders and the whole Settings screen (Privacy, Usage & crash reports, Privacy choices, Account ID,
  Delete account) are now localized; the stale Daily reminder sublabel is retranslated; chip-gift, Out of chips, lobby and nav strings
  that were English-only now exist in all 10 languages. Still English-only: Stats, Friends and table-chat labels.
- feat: **more ads, policy-safe**: between-hands ad every **3 hands and 90 s** (was 5 hands and 4 min); a lobby "Watch an ad for free chips"
  card (**500 chips, 30-minute cooldown, 5 per day**, was a 1-hour cooldown with no daily cap); a dismissible low-chips offer under
  3 minimum bets. Banner, UMP, Teen treatment, the 1 s delay and the input block are unchanged.
- feat: friends' table presence is now reported for every room, including Trio and Heads-Up (the rules were deployed to `blackjack21-v2`).
- test: EditMode tests for Comeback on/off/default/persistence, the ad constants, between-hands-only, the rewarded cap and day reset,
  the low-chips offer, missing ads/consent, the reminder rotation and locale coverage; a Firestore rules test for `trio`/`headsup`.
- docs: `tool/release_notes_en-US.txt` rewritten for 1.8.6.

### 2026-11-17 (trio and heads-up rooms)
- feat: **Trio Table** (`trio`, $50-$1,000, you + 2 opponents, sweep pot) and **Heads-Up** (`headsup`, $100-$2,000, you vs the
  dealer, no sweep pot), listed after Bronze/Silver/VIP in the lobby. `TableStake` gains `Opponents` and `SweepPot`;
  `RoundEngine.RollNpcSeats` and `Roster.TableSeats` take the room's seat count; `TablePot.Live` and `Settlement` pool nothing
  when the room has no pot; `FeltMetrics.SeatSlot(index, seatCount)` puts two opponents level on first and third base.
  The turn-order row, the pot pill and the spoken pot call-out are skipped heads-up. Review prompt, evening gift, ad pacing and
  stats are not tied to a seat count and work unchanged (a heads-up blackjack or 5x win still asks for a review).
- feat: lobby cards, table titles and a "Table types" How-to-play section, translated in en/de/es/fr/pt/ru/zh/ja/ar/he
  (`gameTrioTable`, `gameHeadsUpTable`, `lobbyTrioNote`, `lobbyHeadsUpNote`, `guideRoomsTitle`, `guideRoomsBody`).
- chore: `firestore.rules` accepts `trio`/`headsup` as `tableKey`; until that is deployed the app reports presence only for the
  classic rooms (an unknown key would be refused and drop the score write). Rules are not deployed by this change.
- test: `RoomTests.cs` (22 tests): catalog and stakes, classic rooms unchanged, seat counts, act order, heads-up with no pot,
  trio sweep, felt slots, controller flow, gift and review hooks (266 EditMode tests).
### 2026-11-17 (evening gift and big-win review)
- docs: `docs/engagement-research.md`, a research report on playtime and retention (no code). It records that Comeback dealing is undisclosed in the app and recommends disclosing it or removing it, plus a GA4 and A/B plan.
- feat: **8 PM evening gift** (1.8.6, same release): a daily local notification at 20:00 device time; tapping it
  credits +500 play chips once per local date (separate from the claim ladder), shows a toast, and reschedules the
  next 8 PM. Rescheduled on launch/resume/time-zone change and by the Daily reminder switch (off cancels).
  Notification permission is now requested after a won hand instead of only from Settings, never on first launch.
  Settings sublabel reworded (English). The dev APK alone carries a QA hook (`BJ_QA_NOTIF`) for a one-minute test
  notification; the release bundle does not.
- feat: **review request after a big win** instead of the fifth win: Sweet Pot, natural blackjack or net >= 5x stake;
  never in the first 24 hours; the 30-day/7-day cooldowns and the three-request cap are unchanged. Logs
  `[Review] big win: requesting the Google Play in-app review`.
- test: `ReviewPrompt` big-win/first-day/cooldown/cap, `EveningGift` next-fire and date key, permission timing, and
  controller tests for the tap, the switch and the ladder staying separate (244 EditMode tests).
### 2026-11-17
- fix: **you now act last among the seats** (1.8.6, same release). Since 1.8.5 Maya and Jordan played before you and
  Sam and Priya after, so you decided before two rivals and could not see their busts when going for the "Closest to
  21" sweep pot. Now all four opponents play first, then you, then the dealer; `SeatsActingIn(Npcs)` covers every seat,
  `NpcsAfter` is empty and `TableCatalog.SeatsBeforeHero` is gone. Seat placement on the felt is unchanged; the
  turn-order strip puts "You" last and the note above the action buttons now reads "you play last" (was "you play third", all 10 languages). Turn-order tests rewritten.
- fix: **Analytics and Crashlytics are on again** outside Europe. 1.8.4/1.8.5 switched them off in the manifest and
  defaulted the switch off; the manifest flags are gone, `AnalyticsOn` defaults to true, and a save with no explicit
  choice loads as on (it used to reset to off, and 1.8.4/1.8.5 wrote that off back to the save). An explicit opt-out is kept.
- feat: **Google UMP consent form** in the EEA, UK and Switzerland. The under-age tag (and Child treatment) is no longer
  forced there and for an empty region, which suppressed the form; UMP decides, ads start only when `CanRequestAds`, and the
  answer is passed to Firebase consent mode. The Settings switch opens the privacy options form there instead of locking;
  privacy policy and in-app text updated.
- fix: **no accidental interstitial clicks**: the between-hands ad no longer opens in the Next Hand tap; it follows
  about a second later (only when due and loaded) with input blocked until it closes.
- chore: version 1.8.6, versionCode 18. R8 and library updates not attempted (see `BJ186_REPORT.md`).
### 2026-11-13
- feat: **Google Play in-app review.** The review request is real now: from the fifth won hand, a winning
  settlement asks Play for its review card, at most once per 30 days and three times in all. Not yet
  verified in a build or on a device.

### 2026-11-08
- feat: **Deletion removes every reference to the uid.** `firestore.rules` lets a creator tombstone their own group
  (`createdBy` → `"deleted"`) and an inviter clear their own uid from others' `invitedBy`, nothing else; the client
  uses chunked transactions and one atomic final transaction after draining queued writes, with an **unknown** outcome
  when a step goes silent (sync stays paused, retry is idempotent), and an *Account ID* row for web requests.
- feat: **Firestore rules hardened** (default deny, per-collection validators for keys, types, bounds and immutability,
  admin = verified Google address, bounded leaderboard lists, member rows only in existing groups, bounded diagnostics),
  proven backward compatible by replaying the real write/query shapes of Flutter 1.2.0–1.6.1 and Unity 1.8.0–1.8.2 against
  the old and new rules (`firestore-tests/legacy-payloads.test.cjs`).
- feat: **Teen/EEA handling**: under-age tag for UMP and Child ad treatment in the EEA/UK/Switzerland/unknown region, Teen
  elsewhere; Analytics, Crashlytics and the install/error records are opt-in (default off, forced off in those regions).
- fix: dates in the policy, deletion page, in-app text and README now say 8 November 2026 (an earlier pass wrote the 9th).
- chore: version 1.8.4, versionCode 16.
- feat: **Delete account and data** in Settings → Privacy, with a destructive confirmation. It deletes the user's own
  group row, `players` and `leaderboard` documents and the Firebase account, after stopping every online write,
  re-authenticating Google users first, with a 30 s timeout per step and a clear message on failure. The save on the
  device is kept. Rules: `firestore.rules` now lets a member delete **only their own** group row (undeployed here).
- feat: `hosting/delete-account.html`, a web deletion-request page (email request, answered within 30 days), linked from
  the privacy policy.
- feat: ads for ages 13+: every ad request uses Google's **teen** age treatment (no personalised ads or remarketing) and a
  Teen max content rating. Privacy policy and in-app Terms/Privacy now say 13+ (not 18+), describe deletion, the teen ad
  treatment, and that consent covers ads only.
- fix: the Settings "Usage & crash reports" text now says the switch does not cover the leaderboard, install and error
  records; removed the unused stale `LegalContent.AppVersionLabel`.
- test: 10 EditMode tests for the deletion flow (ordering, failures, timeouts, no write-back); 16 Firestore-rules tests on
  the local emulator, run against the old and new rules; deletion exercised on an Android emulator against the Auth and
  Firestore emulators.
- fix: **Privacy policy wording** (`hosting/privacy-policy.html` and the in-app copy in `Game/LegalContent.cs`) now matches
  what the code does: an automatic anonymous guest account and a cloud leaderboard record (name, chips, points, play
  time, app version, platform, device-region country) for guests too, the Google email/profile scopes, local-only full
  saves, the Analytics/Crashlytics switch not covering the Firestore install/error records, and consent gating ads only.
  Source only: the hosted page changes when `hosting/` is deployed, the in-app text only in a signed build above vc 14.
- chore: versionCode 13 → 14 (`BuildTools.VersionCode` + `ProjectSettings.asset`) so the AdMob release can be
  uploaded as a new bundle; no gameplay or ad code changed. The ad flow was re-checked on an emulator with
  Google's sample ads (banner, interstitial after hand 5, rewarded +500 chips, offline launch).

### 2026-11-07
- feat: **AdMob ads.** A "Watch a video" route in the Out of chips sheet pays 500 chips once an hour, and
  a full-screen ad can appear between hands, at most every 5 hands and 4 minutes and never during the
  tutorial. Consent is asked first where required, with **Ad privacy choices** in Settings. Development
  builds show Google's sample ads; only Play releases request real ones.
- docs: the in-app and hosted privacy policies, the store listing and the trailer script no longer say
  the game has no ads, and `hosting/app-ads.txt` authorises the AdMob account for app verification.

### 2026-10-17
- docs: new landscape Play/YouTube trailer (`play-assets/trailer.mp4`, built by `tool/make_trailer.py`).
  The dealer from the app icon now presents it and explains the game in her own voice and in speech
  bubbles, over a fresh recording of The Seat table from the `blackjack-qa` emulator. It replaces the
  31-second portrait promo, which still showed the previous table design and appeared on the listing
  as a thin strip with black bars either side. `tool/make_promo.py` and `play-assets/promo-vertical.mp4`
  are removed. It is published on YouTube as https://www.youtube.com/watch?v=EnIneRy0u84 and set as
  the listing video for all 10 listing languages through Play Console. The change was sent for review
  with the icon, feature graphic and trailer labelled as AI-generated assets.

### 2026-10-15 (store screenshots)
- docs: the Play listing's phone, 7-inch and 10-inch screenshots are re-captured from the 1.8.2 build
  (The Seat look) and replace the ones that still showed the previous design. They came from the
  `blackjack-qa` emulator (phone 1080×2340, tablets at `wm size` 1200×1920 and 1600×2560), composed with
  `tool/make_store_shots.py` and uploaded through Play Console → Store listings → Default listing, then
  saved and sent for review together with the 1.8.2 (12) rollout. Only `en-US` carries screenshots in the
  API, but the Console propagates the change to every listing language. The Console route was needed
  because `tool/play_images.py` uploaded the images but its `edits.commit` was refused with `403 The
  caller does not have permission` for the `play-publisher` service account (see **Publishing to Google
  Play** for its permissions); the owner account is the Chrome profile at `/console/u/1/` (`u/0` is a
  different Google account with no developer account). The Friends shot shows the invite code as dots
  because the emulator build is not signed in.

### 2026-10-15 (privacy policy)
- fix: the hosted Privacy Policy (`hosting/privacy-policy.html`, the URL on the Play listing) no longer
  claims the app uses "no analytics or crash-reporting SDK". It now matches the in-app policy: it names
  Firebase Analytics (Google Analytics for Firebase) and Crashlytics, lists what is reported, points
  at Settings → Privacy, and lists Google Analytics under data sharing. Last-updated date is now
  October 15, 2026.

### 2026-10-15 (Google Analytics link)
- chore: linked the Firebase project to Google Analytics account 265592677 (new GA4 property
  `blackjack21-v2`, ID 559173540, Android + iOS streams). Console-side only — no game code or build
  change, so the app already on the phone starts reporting into it.

### 2026-10-15 (1.8.2 release)
- fix: the coached lesson no longer floats over the result screen's seats — at the result it is drawn
  inside the result sheet (`CoachCard.Build(..., onSheet: true)`), so the nameplates and the hero's
  cards stay readable (BUG-03).
- fix: the settled pot pill ("YOU TAKE $150") quotes the sweep pot, as it did all round, instead of the
  pot plus the winner's own bet, so it agrees with the "Sweep pot" line on the sheet (BUG-04).
- fix: the second coached hand teaches "push" at the result only when the hand pushed; any other result
  shows the hand-vs-dealer lesson, so a "Dealer wins" sheet no longer carries a "Push" card (BUG-05;
  `Tutorial.TipFor` and `Tutorial.Active` take a `pushed` flag).
- test: `CoreExtrasTests` covers the push-aware lesson; `Scenarios.cs` gains `table_settlement_coach`
  (a coached loss), so `RulesAudit` holds the new sheet layout to the design rules.
- chore: release 1.8.2 (12); `tool/release_notes_en-US.txt` reads "What's new in 1.8.2".
- Not changed, still open in `BUGS.md`: BUG-02 and BUG-06 are rules decisions, BUG-07/08/09 need a check
  on a real phone (the screenshot harness piles the seat pills in the middle of the felt, so it cannot
  judge them), BUG-10 and BUG-11 are notes.

### 2026-10-15 (1.8.1 release)
- chore: release 1.8.1 (11) to Google Play **production**, carrying the sound, dealer-box and bot-push
  fixes. Production moves 1.6.1 (8) → 1.8.1 (11), so the new table design reaches everyone.
- docs: correct the Play publishing credentials and record the app-level production permission the
  service account needed (see **Publishing to Google Play**).
- docs: correct the Play publishing credentials — the service account is now
  `play-publisher@gen-lang-client-0324046629.iam.gserviceaccount.com` with its key at `~/.config/play/key.json`;
  the old `play-publisher@blackjack21-v2` key went with the deleted Flutter `android/` folder.

### 2026-10-15 (bot push fix)
- fix: a bot seat that ties the dealer is a push — its bet returns, its pill reads "$0", and it no longer
  counts toward the sweep pot (`Settlement` and `TablePot.SeatLost` treated an equal total as a loss;
  new `TablePot.SeatPushed`).
- test: `SettlementTests` covers a bot push in the sweep pot and the live pot (BUG-01).

### 2026-10-14 (dealer box fix)
- fix: with a long dealer hand the "Dealer 26 · bust" box no longer runs off the right edge of the felt —
  `DealerView` measures the box first and tightens the card overlap to leave it room.
- test: `RulesAudit` gains an on-screen rule (no glyph cut off by the screen edge), and `Scenarios.cs` a
  six-card dealer bust (`seat_11_dealer_long_bust`) that reproduces the clipped box.

### 2026-10-14 (sound fix)
- fix: the game was silent — the empty Main scene and the camera `GameBootstrap` builds in code have no
  `AudioListener`, and Unity mixes nothing without one, so every tone and spoken call-out played into
  nothing. `GameBootstrap.Launch` now adds a listener to the camera when the scene has none.

### 2026-10-14 (Google Play 1.8.0)
- chore: **released 1.8.0 (10) to the Google Play internal track** — the first Play release from the Unity
  port and the first with The Seat; the last production build is still 1.6.1 (8). `BuildTools` gains
  `BuildAndroidRelease`, which builds an `.aab` signed with the upload key from `BJ21_UPLOAD_*` environment
  variables, and the version moves to 1.8.0 (10).
- fix: the release bundle no longer requests `AD_ID` again (the Unity port had lost the Flutter build's
  removal, which made Play reject the release); `LauncherManifest.xml` removes it.
- docs: `tool/release_notes_en-US.txt` now reads "What's new in 1.8.0".

### 2026-10-14 (settings fix)
- fix: the switch rows in Settings (sound and haptics, the turn timer, notifications, privacy) no longer
  sit on a white strip — the row's tap area was given a default white image before its clear one.
- test: `settings_middle` and `settings_bottom` scroll the Settings list before the design-rules audit,
  which only reads what is on screen; content below the fold is now held to the rules too.

### 2026-10-14 (The Seat, phase 6: portrait, right-to-left, reference)
- chore: portrait only — `BuildTools.Configure` switches every landscape and upside-down rotation off, so
  the Seat (drawn for a phone held upright) can never be turned sideways.
- test: Hebrew and Arabic Seat scenarios (your turn, a split, a seat playing, the result) join the
  registry and pass the design rules: the table keeps casino order in every language (first base on the
  right) while the text, panels, pills and turn order mirror.
- docs: `docs/design-concepts/the-seat/` (the ten screens, the overview and the PDF) is tracked as the
  design reference. The Play screenshots were not refreshed in this change: the rule for them is a real
  session on a device (see **Regenerating the store assets**); they were refreshed later on 2026-10-15.

### 2026-10-14 (The Seat, phase 5: the rest of the app)
- feat: the lobby, stats, friends, settings, onboarding, the navigation bar, dialogs and sheets move into
  The Seat's language — the room backdrop behind every screen, leather-dark panels with warm keylines,
  ivory type, serif titles, brass-gold buttons, a gold active tab. Sizes move onto the type ramp and
  radii and padding onto the tokens; the lobby's silver mark and Google's blue become tokens.
- fix: every on/off row in Settings (and the voice row on the first screen) is now one 48-unit target —
  the 52x30 switch alone was too small to hit; table-chat reactions are 48 tall; the Join button is
  96 wide; invite outlines and outline pills reach 3:1; avatar initials pick ivory or ink for 4.5:1 and
  never drop under 12 units, and the green, blue and violet avatar colours are a shade deeper for it.
- test: the design-rules baseline is empty — every screen, table state and dialog passes the type
  floor, 48x48 targets and contrast on all four phone sizes. Any new violation now fails `RulesAudit`.

### 2026-10-14 (The Seat, phase 4: table controls)
- feat: the controls under the felt follow The Seat. Your turn shows a turn row (gold label, the clock's
  bar, the seconds), DOUBLE / SPLIT / SURRENDER at 52 units with what each costs or why it is off ("+$100",
  "pairs only", "keep $50", "not after split"), and leather STAND / gold HIT at 64 units on a pressed lip.
  Betting shows the bet, ALL IN as a 48-unit pill, the house chips and CLEAR / DEAL. While others play:
  who is playing and that you play third, the turn order in casino order (done names struck through, the
  acting one in gold), and 48-unit quick-chat chips ("GG", "Nice hand", Chat). The dealer's turn says
  what it has and why it draws. Insurance is an offer card over INSURE / NO THANKS (declining stays the
  gold primary: insurance is a losing bet).
- feat: the result is a sheet over the felt (the table keeps its full size behind it): the outcome in the
  serif with the net figure, then You bet / Hand vs dealer / Sweep pot / Balance and READY FOR NEXT HAND.
  Ribbons pop over the felt print for a double, a split, a blackjack and a bust, and the round's result
  floats up from your bet ring. The coach card's Rules and Skip links are full 48-unit targets.
- fix: a split no longer leaves the first card at the old 88-unit size beside its new 66-unit partner; the
  dealer's box never covers a card or runs off the felt; the rail follows the table on wide screens; the
  pot no longer recomputes every frame of the result; flying chips take the colour of the bet; the felt
  material is freed on a language change. 22 new strings in all 10 languages. Baseline 67 → 48.

### 2026-10-14 (The Seat, phase 3: seats, hero and chips on the curve)
- feat: the felt is laid out as The Seat — one 384x520 design canvas (`FeltMetrics`) that squeezes only the
  gaps above your hand on a short phone (so nothing shrinks and the bet stays clear of your cards) before
  it scales. The dealer's cards sit under the chip tray with a "Dealer 6 + ?" box beside them ("16 ·
  draws", "25 · bust"); the placard, discard holder and shoe take their places; "Blackjack pays 3 to 2 /
  Dealer stands on all 17s" is printed along the curve; "Place your bets" shows while the table bets.
- feat: the four opponents sit on the curve in casino order (Maya and Jordan on your right, Sam and Priya
  on your left), each a name/total pill over a fan of cards turned toward the dealer and a bet ring with
  its chips; the seat acting glows and its pill turns gold; a seat that busts is cleared to an empty
  dashed ring; at the result each pill shows what that seat won or lost. Names sit above every card.
- feat: your hand is 88 units wide under a gold total badge ("11 hard", "21 doubled", "21 blackjack",
  "25 bust", "21 you win"); a double is dealt sideways across the hand; a split lays both hands side by
  side at the dealer's card size, the one in play lit and the other dimmed, each with its own ring and a
  "Hand 1 11" label. Your bet stands in a ring as chip stacks; your balance is racked on the rail.
- feat: the table header is an Instrument Serif title with Space Mono stakes and gold-ringed 48-unit
  round buttons; the five-segment track is now one sentence-case phase pill. 20 new strings in all 10
  languages.
- fix (rules): seat pills are 80% black (the design's 66% washed ivory text out over cards), the felt
  print is solid, the card red is a shade deeper, the idle split hand counts as inactive, and the room's
  lamps are dimmer behind the title. Design-rules baseline: 111 → 67.

### 2026-10-14 (The Seat, phase 2: felt art)
- feat: the table is drawn as The Seat — a dark room with out-of-focus lamps behind it, a wooden edge on
  the dealer's side, the green felt with a dashed arc of betting spots, and a padded leather rail with a
  stitched seam curving across the bottom (`Felt.shader`, all closed-form, no loops or noise).
- feat: classic cards (rank and suit in the corner, a large centre pip, a framed court panel (replaced by drawn court art on 2026-12-03), the
  mirrored index on the 88-wide hero cards) on 256x372 art, with red cross-hatched backs; casino chips
  with white edge spots in the house colours (25 green, 50 orange, 100 black, 500 purple, 1000 yellow),
  labelled by figure in whichever of ivory or ink reads better; the dealer's racked chip tray, the shoe
  and the discard holder.
- feat: `ArcText` bends a label along an arc after shaping, for the felt print ("Blackjack pays 3 to 2",
  "Dealer stands on all 17s", in Cinzel for Latin-script languages and Sora elsewhere) and the table
  placard ("Min $25 / Max $500"); 4 new strings in all 10 languages. Both are placed by the phase 3 layout.
- fix: card shadows follow the design's size (they were wide enough to grey the index of the card
  beneath), and a chip's figure no longer sits on its white ring. Design-rules baseline: 125 → 111.

### 2026-10-14 (turn timer fixes)
- fix: switching to another app on your turn no longer comes back to a hand stood by "Time's up" — the
  clock banks its seconds the moment the app is backgrounded, not on the next frame (a phone runs none
  while away).
- fix: leaving the table during the dealer's turn settles the hand at once, and re-entering a table
  cancels any dealer beat left over, so it can never draw a card into the next round.

### 2026-10-14 (The Seat, phase 1: casino turn order and turn timer)
- feat: seats act in casino order — Maya and Jordan before you, Sam and Priya after you, then the dealer
  (new `RoundPhase.NpcsAfter`); your bust, surrender or natural no longer skips the seats on your left.
- feat: 20-second turn timer that stands your hand, with a gold countdown bar; fresh clock per split
  hand, none on tutorial hands, paused in the background or with the chat/menu open; Settings →
  At the table → Turn timer (on by default, saved as `turnTimerOn`). 5 new strings in all 10 languages.
- fix: leaving the table after your turn while the seats on your left are still playing now plays them
  and the dealer out and settles the bet, instead of leaving the round stranded.
- fix: every label on the felt keeps the 12-unit floor however far the felt scales down (`FloorScope`);
  a seat hides its bankroll while it shows STAND/BUST so the two no longer overlap. The design-rules
  baseline drops from 221 to 125 entries.
- test: the audit no longer treats a label's fallback-font sub-mesh or a hollow outline as an opaque
  cover, and ignores control outlines scrolled off screen; `TextFloor` re-reads its authored size
  safely and ignores mid-animation scales.

### 2026-10-14 (The Seat, phase 0: design rules)
- test: `RulesAudit` checks every screen, table state and dialog on four phone sizes for the design rules
  (12-unit text floor, 48×48 targets, 4.5:1 text and 3:1 outline contrast) against a shrinking
  `rules-baseline.txt`; `ScenarioShots` replaces the separate table/screen screenshot tests with one
  registry (`Scenarios.cs`) that adds the ten Seat states, the table menu, a toast and the sign-out dialog.
- feat: Seat design tokens (room, wood, leather, stitch, brass, ivory, felt print) and felt/panel-safe
  variants of the faint and loss colours; the type ramp (`Type.cs`) with `Ui.Text` overloads; Cinzel
  Bold for felt print; `TextFloor` for scaled labels; `Core/Contrast.cs`.
- fix: `Ui.Shrink` no longer shrinks a label below 12 units.

### 2026-10-14 (Flutter removed)
- chore: delete the Flutter app (`lib/`, `test/`, `android/`, `ios/`, `web/`, `macos/`, `windows/`, `linux/`,
  `assets/`, `integration_test/`, `pubspec.*`) — the Unity build is now the only game. It stays in git
  history before this commit. Static hosting content (invite landing page, privacy policy, `assetlinks.json`,
  link-preview image) moved to `hosting/` and `firebase.json` serves it; the hosting workflow no longer builds
  Flutter. Entries below describe the Flutter app as it was.

### 2026-10-14
- feat: Unity port — Firebase: Auth (anonymous + Google via `FederatedOAuthProvider`), Firestore friends groups
  and leaderboards with the Flutter collections/fields, Analytics and Crashlytics, the install ping and error
  log. SDK is fetched by `Unity/tools/install_firebase.sh` and guarded by the `FIREBASE_SDK` define.
- chore: stop tracking `Unity/.utmp` (CMake/Gradle scratch that was committed by mistake) and ignore it.
- feat: Unity port — Hebrew and Arabic: Arabic letter shaping and a bidirectional reorderer in the tested Core,
  a text component that wraps and reorders per line, mirrored rows and alignment, and a full UI rebuild when the
  language changes. Labels shrink to fit instead of using ellipsis.
- feat: Unity port — Android build: `Blackjack.EditorTools.BuildTools.BuildAndroid` builds an IL2CPP ARM64 APK
  (`com.micorlov.blackjack21_v2`, 1.7.0 / versionCode 9, signed with the debug key so it upgrades the Flutter app
  in place) with the invite-link filter, vibration/notification permissions, notification icons and launcher
  icons; verified installing and playing a hand on an emulator.
- feat: Unity port — all screens built in code (onboarding, lobby, table with the tilted felt drawn by a shader,
  stats, friends, settings, legal pages, daily-bonus dialog, out-of-chips and how-to-play sheets, table chat,
  coach cards, confetti and chip flights) on a runtime UI toolkit; reviewed through offscreen PlayMode
  screenshots (`Unity/Assets/Tests/PlayMode`).
- feat: Unity port — the game controller (`Blackjack.Game`): paced NPC/dealer turns, voice and haptic cueing
  with the Flutter timings, daily bonus and play-streak reminders, rebuy, tutorial, referral rewards, the
  friends-group/sign-in flow behind an `ISocialService` seam, and a Flutter-compatible save blob. Runs on a
  fake clock in tests (124 EditMode tests). UI toolkit (runtime sprites, TextMeshPro fonts, builders) and a
  PlayMode screenshot harness added; screens come next.
- feat: Unity port — progression logic (daily bonus, play streak, points and ranking, rebuy, referrals,
  invite links, review prompt, table presence and seats, play-time tracker), the save record, spoken
  numbers and tutorial coach mapping are now in `Blackjack.Core` (105 tests); locale JSON converted from
  the ARB files and the sfx/voice clips and fonts copied into `Unity/Assets`.
- feat: start the Unity port in `Unity/` — the blackjack rules engine (shoe, comeback dealing, betting
  limits, insurance, split/double/surrender, opponent seats, dealer play, sweep-pot settlement) is now
  plain C# with 49 passing EditMode tests. The Flutter app is unchanged and remains the shipping build.

### 2026-10-03
- feat: **admin panel — Time Played column.** The Overview leaderboard and the Players tab
  (sortable) now show how long each player has spent in the game, e.g. `4h 12m` or `3d 5h`. The
  app counts foreground time with a monotonic clock (`lib/utils/play_time.dart`, so device clock
  changes and screen-off sleep never count) and adds it to a new `leaderboard/{uid}.playSeconds`
  total as a server-side increment: folded into the existing score report (every action plus the
  60-second heartbeat, so no extra writes) and flushed on its own when the app is backgrounded —
  `AppLifecycleBridge` now treats `hidden` like `paused`, since a backgrounded web tab or desktop
  window never reaches `paused` and would otherwise keep counting.
  Counting starts with this release, so players who have not opened the new build yet show `—`,
  and a guest who reinstalls gets a new anonymous uid and starts again from zero.

### 2026-09-30
- feat: **admin panel — Analytics, Health, and Feature Toggles tabs.** `admin.html` gains three
  tabs matching the layout of the `video-poker-game` admin: new-players-per-week/month, app
  version × platform, country and chip-balance histograms (Analytics); fatal-error and
  cold-start-install breakdowns by version and platform (Health); remote on/off switches for the
  Play review prompt and referral chip rewards (Feature Toggles). Backed by three new Firestore
  surfaces the app now writes: `leaderboard/{uid}` gains `appVersion`/`platform`/`country` (every
  score report) and a one-time `createdAt` stamp (`SocialService.ensureCreatedAtStamped`, called
  once per cold start); `errors/{id}` and `installs/{id}` mirror fatal crashes and cold-start
  pings (`lib/services/error_reporter.dart`, wired into `main.dart`'s existing
  `FlutterError.onError`/`PlatformDispatcher.onError` handlers — Crashlytics has no
  client-readable API, so this is the admin panel's only view into what's breaking in the field);
  `config/features` holds the toggles themselves (`lib/services/feature_flags.dart`, read once at
  boot after the anonymous sign-in completes — the rules require a signed-in reader — and fails
  open so a missing doc or offline read never silently disables a feature). The install ping
  likewise waits for the first signed-in auth state; web and emulator runs on 2026-10-01 caught
  both racing sign-in and getting `permission-denied` before this ordering was added. New
  Firestore rules restrict `config/features` writes and `errors`/`installs` reads to the admin
  account, while any signed-in client may write the latter two (append-only, no update/delete).

### 2026-09-29
- fix: **the Play Store showed the old app icon in every language except English.** Play stores
  the listing icon and feature graphic per locale, and the September 18 upload named only
  `en-US`, so the Hebrew listing (and the eight other locales) kept serving the previous
  artwork in Play search. `tool/play_images.py` gained `--all-languages`, and the current icon
  and feature graphic were pushed to all ten locales.

### 2026-09-18
- feat: **new app icon — blonde dealer with A♦ K♠ in a casino hall.** The photoreal artwork was
  cropped to a 1194×1194 square and dropped in as `play-assets/src/icon-master.png` (composed
  master convention, used edge to edge); `tool/make_icons.py` regenerated every Android launcher
  bitmap and adaptive layer, the iOS/macOS sets, the web favicon/PWA icons and the 512 Play icon.
  The Play Store listing icon was replaced through `tool/play_images.py --only icon` (edit
  committed to the en-US listing); the in-app launcher icon ships with the next release build.

### 2026-09-12 — Big Cards activation follow-up
- feat: Make native Play now enter the coached beginner table without sign-in or spending chips.
- feat: Translate core table controls, outcomes and coaching/rules across all ten existing locales.
- fix: Replace permanent review lockout with persisted attempt/outcome cooldowns and a request cap.
- feat: Track activation milestones and provide a tested export-based funnel and day-one report.
- chore: Stage three English 1080×1920 screenshots separately from the live naming change.
- test: Cover review migration/retry/cancellation, first-session entry and multilingual small-screen layouts.
- chore: Use a null-aware membership-map entry to satisfy the current analyzer without changing behavior.

### 2026-09-12
- feat: **admin Players tab — Group Code + UID columns** — Players table now also fetches the
  `players` collection and joins it so each row shows the player's active group code and Firebase
  UID alongside the existing chips/hourly/daily/last-active/period-key columns.

### 2026-09-11 (3)
- feat: **admin Players tab — Last active date filter** — dropdown lets admin filter players by
  last-active window: 7 days, 30 days, 3 months (default), or All time. Leaderboard fetch limit
  raised from 500 → 2000 so older players are included in the result set.

### 2026-09-11 (2)
- chore: **Admin Center deployed to GitHub Pages** — `deploy-admin.yml` publishes `admin.html`
  (as `index.html`) and `push-admin.html` to the `gh-pages` branch under `/admin/` on every push
  to `main` that touches either file. Admin pages are kept entirely separate from the Flutter web
  app and its service worker. URLs: `https://micorlov.github.io/blackjack21_v2/admin/` and
  `.../admin/push-admin.html`.

### 2026-09-11
- docs: **admin.html** — new web-only admin panel (dark theme, green accent) with Google Sign-In
  gate (`micorlov@gmail.com`). Four tabs: Overview (live leaderboard stats), Players (full
  `leaderboard` collection, sortable/searchable), Groups (`groups` collection with member counts),
  Live Group (real-time `onSnapshot` listener for any group code). Read-only; backed by Firebase
  Firestore project `blackjack21-v2`.
- docs: **push-admin.html** — web-only Push Center page. Documents the current push notification
  state: local notifications (ID 210 daily bonus, ID 211 streak reminder) work via
  `flutter_local_notifications`; remote FCM is not configured (`firebase_messaging` absent).
  Includes an infrastructure checklist, local notification cards, a 5-step FCM setup guide, and a
  locked Compose preview. No APK rebuild required — static HTML files only.

### 2026-09-10
- feat: **new app icon.** A fully composed mark — the dealer holding the ace of spades and king
  of hearts, a gold "21" and ring on green felt, chip stacks in the corners — replaces the old
  dealer-on-felt icon across Android (legacy + adaptive), iOS, macOS, web/PWA and the Play Store
  listing icon. `tool/make_icons.py` gained a second master convention for this
  (`play-assets/src/icon-master.png`, used edge to edge with no felt/keying step) alongside the
  existing dealer-cutout one it still uses for `play-assets/feature-graphic.html`'s dealer bust —
  see `play-assets/src/README.md`.
- chore: **released 1.6.1 (8) to Google Play production at 100%**, carrying the new icon; the
  Play Store listing icon was refreshed to match via `tool/play_images.py --only icon`.

### 2026-09-09
- feat: **'More games: Video Poker' link in Settings** — a new row under Settings → About opens
  the developer's Video Poker game on Google Play (via `url_launcher`, external app, with a
  SnackBar fallback when the link cannot be opened). Its label and subtitle are localized in all
  ten ARB files; `_LinkRowData` gained an optional `leading` icon for it

### 2026-09-08 (3)
- chore: **released 1.6.0 (7) to Google Play production at 100%**, and rebuilt the listing around
  it: all 14 images uploaded through the Play Developer API (feature graphic, icon, eight phone
  screenshots, two 7-inch and two 10-inch tablet shots), the promo published to YouTube and
  attached as the listing video, the developer name changed to Orlov Games, and the category moved
  from Card to Casino with Blackjack and Card tags. `tool/play_images.py` is new and does the
  image half of that without a browser
- fix: **store screenshots are composed at 1344x2688, not 1344x2992.** Play rejects any screenshot
  taller than twice its width, so the first set would have been refused on upload

### 2026-09-08 (2)
- chore: **new Play Store listing, in eleven languages.** Title, short and full description
  rewritten around the words people actually search ("blackjack", "21", "card game") and pushed
  through the Play Developer API for en-US plus Arabic, German, Spanish, French, Hebrew,
  Japanese, Portuguese, Russian and Chinese. Each locale says plainly that the game itself is in
  English. Nothing claims offline play, because the game needs a connection
- feat: **new store art** — eight captioned phone screenshots, 7-inch and 10-inch tablet sets, a
  feature graphic carrying the new name, and a 31-second vertical promo cut from a real recorded
  session. All of it is generated by `tool/make_store_shots.py` and `tool/make_promo.py` from
  device captures, so it can be regenerated after any UI change instead of redrawn

### 2026-09-08
- feat: **the game is now Blackjack 21: Sweep the Pot.** "21 Sweet Pot" led with an invented
  brand in front of the word people actually search for, and the icon, feature graphic and
  onboarding screen all still said "Blackjack 21" — so the store title, the app and the art
  disagreed with each other. The in-app brand is "Blackjack 21" (launcher label, onboarding,
  legal copy, web title and link-preview card); the store listing carries the full
  "Blackjack 21: Sweep the Pot". Package id, Firebase project and the `blackjack21-v2.web.app`
  host are untouched, so no sign-in, deep link or saved game moves
- feat: **one in-app rating ask, on a hand worth asking about** — Play's own review sheet, after
  ten hands, on a sweep, a natural, or a third straight win. Once per player, persisted, never on
  a loss
- fix: **Settings → About shows the version you are running.** It was hardcoded at 1.2.0 (3)
  while the app shipped 1.5.0 (6), which made every bug report point at the wrong build

### 2026-09-06
- chore: **Released to Google Play as 1.5.0 (version code 6), at 100% rollout.** Carries the
  natural-plays-for-the-pot change and the result-card headline fix below. The store
  screenshots were left as they are: the phone was disconnected when the release was cut, so
  the result-card shot may still show the old sweep wording until it is retaken.

### 2026-09-05 (9)
- fix: **the result card no longer has its headline cut off.** The two sweep lines were the
  longest copy in the game at thirty and thirty-five characters, while every other outcome
  ("Dealer wins", "Blackjack! You win") is a handful of words. The card is laid out around the
  short ones — the headline shares its row with the round's net figure, so it gets about half
  the card's width — and at 115% system text the long line wrapped to three lines, at 130% to
  four. That grew the card past the panel's height cap, and because the panel scrolls from the
  bottom so the CTA stays in reach, what fell off the top was the headline itself. The sweep
  lines are now "You sweep the table" and "Blackjack — you sweep"; what the sweep paid and who
  paid it is still spelled out in the pot card below. The card's own padding and gaps were
  trimmed a few pixels each as well, so it now clears the panel at 100%, 115% and 130% text
  with room to spare rather than overflowing by 93px at the top end.

### 2026-09-05 (9)
- feat: **A blackjack plays for the sweep pot.** Being dealt 21 used to end the round in the
  same beat: the opponent seats were dealt cards that were thrown away, none of them played,
  the dealer never finished its hand, and no bet could be forfeited — so the best hand in the
  game was the one hand that could never win the pot this table is played for. It now runs the
  table like any other round, the hero simply having nothing to decide, and the 21 takes the
  pot on top of its 3:2. A dealer natural still ends the round before anyone acts.
- feat: **The natural is called by name.** "Blackjack! You win, versus the dealer", or
  "Blackjack! You win, and take the sweep pot" when it sweeps — replacing the generic "Big win"
  line, which named neither the hand nor the pot. The result card says "Blackjack — you sweep"
  where the sweep line used to overwrite the blackjack entirely (and the plain sweep headline is
  now "You sweep the table", short enough not to wrap off the card at 130% system text).
- fix: `test/outcome_call_out_test.dart` no longer fails a third of its runs. It asserted the
  dealer's *last* spoken line opened with "Dealer has", which is only ever said on the reveal —
  every card after it is the bare running total, so any deal where the dealer drew to a standing
  hand rather than busting failed.

### 2026-09-05 (8)
- chore: **Released to Google Play as 1.4.0 (version code 5), at 100% rollout.** The store
  listing carries four new phone screenshots taken from this build: a hand in play with every
  seat's cards showing, the sweep-pot result card, the betting tray, and the lobby.
- fix: the release bundle no longer requests `com.google.android.gms.permission.AD_ID`.
  Firebase Analytics contributes it through `play-services-measurement`, but the game shows no
  ads and the Play listing declares that it does not use an advertising ID — a mismatch Play
  rejects the release for. The manifest removes the permission with `tools:node="remove"`;
  analytics still works, it simply cannot read the advertising ID.

### 2026-09-05 (7)
- feat: **The table is drawn for players over sixty.** Everything on the screen is a size up
  and it is the default, not a setting: header title 24px and a shorter stake line
  (`$100–$1,000 · 3:2`) that no longer gets shrunk to fit; the phase banner at 18px; the bet
  figure at 28px with `ALL IN` a real pill; 64px chips (the tray closes its gaps before it
  scrolls, so five chips still fit a 375-wide phone); CLEAR/DEAL at 20px, HIT/STAND at 24px,
  DOUBLE/SPLIT at 20px; the insurance, waiting and result panels to match. On the felt: 66x96
  cards for the dealer and the hero, 46–52px avatars, the dealer total at 24px, the balance at
  24px, the running total at 32px, bet and total circles at 78px.
- fix: **The hand no longer shrinks while it is being played.** The felt scales itself to fit
  the height it is given, and mid-round it asked for 615 units against ~400 available on a
  384x832 phone — every card and figure was drawn at two-thirds size for the whole hand, and
  a bigger font would only have shrunk it further. Three things bought the room: the hero's
  bet circle, total circle and name plate share one row instead of stacking; the bot seats'
  card fans are gone (a 27px card was unreadable, and ~18px once scaled), replaced by the
  hand's total, `BUST`, `STAND`/`HIT` and the bet written on the plate, which also means one
  seat height in every phase so plates never jump; and the felt's monospaced figures take a
  1.15 line height (Space Mono's natural line box is 1.48x, which alone made a two-line plate
  outgrow its slot). The budget is now 314 units for betting and 512 mid-round, so that phone
  draws betting at 1.0 and the hand at 0.93–0.97 instead of 0.65; `referenceWidth` is 384.
- fix: the result card's showdown line ("YOU 14 · DEALER 19") has the full width of the card
  instead of sharing the message's column beside the net figure, where a phone cut it to
  "YOU 14 · DEALE…" — the dealer's half of the comparison the card exists to make. The net
  figure itself keeps its natural size up to 55% of its row and scales down past that rather
  than overflowing a 320-wide screen at 130% text. The result card may take 68% of the
  screen (other panels stay at 62%), so its headline is not scrolled off the top on the phone;
  during settlement the felt is a recap the card repeats, so it is the felt that gives way.
- feat: **You can see what everyone else is holding.** Each seat's hand is fanned beside its
  name at 42x60 — in the room the avatar occupies until the deal — so showing it costs the
  felt one 12-unit band rather than the 38 a row above the plate used to take, and the cards
  land at about 37px on the phone against roughly 18px before. The seat's total sits on the
  name line (red when it is over 21) with `STAND`/`BUST` under it.
- refactor: the empty `NO SWEEP POT` pill stays off the felt until a seat forfeits a bet; its
  30-unit slot is reserved so the dealer's cards do not move when it appears. The bot seats'
  `+$45` points figure is gone from the plate (it mirrored the rank strip removed in (6), and
  beside a `STAND` badge it forced the stack to half size). `ActionPillButton` gained a
  `horizontalPadding`. `FeltMetrics` exposes `cardHeight` and `seatBandGap`.
- test: `test/felt_metrics_test.dart` (the budget as arithmetic); the layout sweep gains the
  384x832 phone and assertions that seats draw no cards, that `BUST`/`STAND`/`19` appear on
  the plates, that the empty pill is hidden mid-round and `NO SWEEP` still shows at settlement,
  and that the hero's cards draw at ≥ 90% size on that phone.

### 2026-09-05 (6)
- refactor: **The app got simpler.** Removed outright: the Shop (chip packs, card backs, the
  Ocean/Ember felts, the avatar frame, the simulated "watch an ad" reward), the Weekend Cup,
  the three daily missions, XP and levels, achievements and the Awards tab, the rank strip
  ticker above every screen, the stories rail and overlay, the world leaderboard (hourly and
  daily global top lists), the referral-count milestone tiers, "Gift 100" between friends, and
  the one-time "Four things to know" tips screen. The lobby is now the player's name and
  balance, the daily bonus, and the three tables; the bottom bar has four tabs (Home, Stats,
  Friends, Settings). Saved games written by the previous build still load — the dropped keys
  are ignored, and the bankroll, stats and settings beside them restore as before.
- feat: **A calmer dark theme.** Surfaces lost their green cast and sit a step lighter; gold is
  a single flat fill rather than a three-stop gradient under a glow; section headings are
  sentence-case body type instead of letter-spaced mono capitals; buttons weigh w700 with no
  tracking; the nav bar is opaque and quiet instead of blurred and gold-lit; the daily-bonus
  card is a plain panel with one small gold button. The felt keeps its greens. All WCAG AA
  pairings still hold (`test/theme_contrast_test.dart`).
- refactor: `GameState` lost 22 fields and `GameNotifier` about 350 lines with the features
  above; `game_data.dart` keeps one felt and one card back. Deleted: `shop_screen`,
  `cup_screen`, `tips_screen`, `world_leaderboard_screen`, `rank_strip`, `level_up_sheet`,
  `achievement_toast`, `story_overlay`, `missions_card`, and the `cup`, `xp`, `missions`,
  `achievements` and `world_standings` utils with their tests.

### 2026-09-05 (5)
- refactor: **The design system stopped drifting.** `AppAlpha` names the ten opacity steps that
  were already doing the work — the app had 36 distinct alpha values, with 0.1/0.12/0.14/0.15 all
  serving the same role in different files, because a bare number gives the next person nothing to
  match against. `AppColors` gained `textBody`, `scrim`, `ringOcean` and `ringEmber` for hexes that
  were repeated as literals across five, eight and two files. Every `BorderRadius.circular(999)`
  is now `AppRadius.pill`, and the radii that map exactly onto tokens use them.
- refactor: **Four copies of the same button became one.** `OutlinePillButton` replaces the
  friends screen's two private pills and the shop's, and `CircleIconButton` replaces the table
  header's and the Cup screen's. The world-standings tab bar now uses the shared `TabPillRow`
  rather than its own copy, which had drifted to 13px type, a border that fails 3:1 contrast, and
  no minimum touch height — its tabs were about 44px against the 48dp floor the shared one keeps.
- fix: **No type below 12px anywhere.** The ramp documented a 12px floor and eleven places broke
  it at 10 or 11 — the dealer's pot pill, the sweep banner, the settlement breakdown, the bet
  label, the rank strip, the tutorial card. All raised, and the layout sweep confirms nothing
  overflows as a result.

### 2026-09-05 (4)
- feat: **The app can finally tell a broken build from a quiet week.** It shipped with no
  analytics and, more seriously, no error handlers at all: a framework error printed a red box in
  debug and did nothing in release, an error off the main isolate vanished outright, and the
  catch blocks in the social, save and notification services each `debugPrint`ed their failures
  into a console no player has. Firebase Crashlytics now takes both handler slots, and Firebase
  Analytics records counts of what happens — hands played and their result, daily bonuses,
  missions, achievements, levels, screens opened, invites shared.
- feat: **A privacy switch that actually switches something.** Settings → Privacy turns usage and
  crash reporting off, and the toggle reaches the SDKs' own collection flags rather than just
  stopping this app from calling them. Nothing logged carries a display name, a group code, an
  account identifier or anything typed.
- fix: **The Privacy Policy no longer says something untrue.** It claimed "no analytics SDK";
  it now describes exactly what is collected, names the two SDKs, and points at the switch.
  **Michael: the Play Console data-safety form needs updating to match before the next release.**
- chore: `firebase_auth` 6.5.6 → 6.6.1 and `cloud_firestore` 6.7.1 → 6.9.0, forced by the
  `firebase_core` 4.14.0 that the new packages pull in — 6.5.6 fails to compile against it.

### 2026-09-05 (3)
- feat: **Achievements finally do something.** The seven badges were recomputed from stats on
  every build, paid nothing and announced nothing — a player could cross their hundredth hand and
  find out days later by opening a tab. Each now carries a one-time chip reward (100–1,000),
  lands as a gold banner the moment it is earned, and is recorded in the save so it pays exactly
  once. The Awards list shows the reward and, for the ones that count toward something, how far
  along you are.
- feat: **Levels.** Every hand earns experience — more for a win, a blackjack, a sweep, and a
  bigger table — and experience only ever accumulates, so an hour of bad cards still leaves
  something behind. Levelling up interrupts the felt with a sheet listing what it unlocked, and
  the lobby header carries the level in place of "Welcome back". The Ember felt (level 5), the
  Crimson card back (level 8) and the gold avatar frame (level 3) are now things to reach rather
  than things that were always free.
- feat: **Three daily missions.** Drawn from the day's date, so every device agrees without
  storing anything; all reachable in one sitting; reset at midnight with nothing taken away for
  missing a day. They sit under the daily bonus on the lobby with a progress bar and a claim
  button each.
- feat: **A real way out of being broke.** Running dry used to show one "Rebuy in 3h 21m" pill in
  the betting panel: a player who found it on cooldown was finished, while a daily bonus, a
  finished mission and a referral reward might all have been waiting unmentioned. There is now a
  sheet listing every route back with its live state, and exactly one primary button — the one
  that is actually available right now.
- test: `test/achievements_test.dart`, `test/xp_test.dart` and `test/missions_test.dart` cover the
  new pure logic; `test/game_store_test.dart` covers the new persisted fields and, specifically,
  that an existing save with none of them restores as "nothing earned yet" so the rewards are
  paid rather than silently marked claimed.

### 2026-09-05 (2)
- feat: **Winning looks like winning.** Sweeping the table or hitting a natural 21 now bursts
  confetti over the felt and flies each beaten seat's chips across to your plate — the sweep pot
  is what this game is built around and the felt used to mark it with nothing but a changed
  number, while the audio side had a tone, a call-out and a drum flourish. Both layers are
  hand-painted (`lib/widgets/confetti_burst.dart`, `lib/screens/table/chip_flight_layer.dart`),
  ignore pointers so the READY button stays tappable underneath, and do not run at all under the
  system's reduce-motion setting. Reserved for blackjacks and sweeps: confetti on every $50 win
  would stop meaning anything by the tenth hand.
- feat: **The numbers count.** The bankroll, the round's net and the daily-bonus reward roll to
  their new value with a rate-capped haptic tick instead of switching between frames — a $400 win
  and a $50 loss used to look identical. `CountUpText` counts down as well as up, and arrives
  instantly under reduced motion. Covered by `test/count_up_text_test.dart`.
- feat: **A real chip, and a heavier celebration.** `ChipDisc` draws the rim, edge spots and inner
  ring that make a circle read as a casino chip; the daily-bonus dialog uses it in place of a flat
  gold disc, and the chips in flight are the same object. Blackjacks and sweeps get a short roll
  of haptic taps building to one heavy hit rather than the single tap a chip press gets.
- feat: dealt cards land with a few degrees of tilt that unwinds, so a card reads as dealt rather
  than as a rectangle appearing.
- fix: **The standings card stopped advertising to people playing alone.** With an empty group it
  opened on a page saying "No friends here yet — you play alone" under a gold invite button; the
  world race is real whether or not you have invited anyone, so that is the page it opens on
  instead, and the empty one is not built.
- refactor: the reaction float and the waiting pulse route their durations through `AppMotion`
  (`float`, `pulse`) like every other animation, so they collapse under reduced motion too.

### 2026-09-05
- fix: **The dealer's cards no longer land on top of the other players.** The felt reserved 164
  units for a dealer cluster that needs about 178 — 220 once the gold "TABLE SWEEP" banner
  appears — so from the fourth card on, the dealer's hand was painted over the two upper seat
  plates and their card fans. The band is now sized for what it holds, grows with the system font
  setting (most of the cluster is type), and a dealer who keeps drawing fans their cards instead
  of running off the table. `test/table_layout_test.dart` gained a five-card settled-with-sweep
  scenario and an assertion that no dealer card covers a seat.
- fix: **The dealer says BUST.** A revealed 23 used to be shown as a bare number while every
  losing seat got a red BUST tag — the one bust that pays the whole table was the only one the
  felt did not name.
- fix: **The sweep result stopped truncating.** "You win the sweep p…" is now "Sweep pot: yours",
  and the line wraps to two rather than clipping when a winner's display name is long.
- fix: **The Weekend Cup header no longer overflows** on a 320-wide phone at large text.
- feat: **One-tap rebet, and an ALL IN button.** Once you have dealt a hand, DEAL becomes
  "DEAL $50 AGAIN" and re-stakes it in a single tap; ALL IN puts the whole stack (capped at the
  table maximum) on the felt instead of twenty taps on a chip.
- feat: **The table gives you something to look at while the bots play.** The swipeable standings
  card moved out of the betting panel — where it ate a quarter of the screen at the moment you
  are choosing a chip, and, with an empty group, spent it saying "you play alone" — into the
  stretch where the other seats and the dealer are playing and you have nothing to do.
- feat: **One gold button per screen.** Insurance now leads with NO THANKS rather than INSURE;
  HIT and STAND are the same size, so the felt stops pointing at the card that busts on a hard 19;
  the lobby's recommended table carries a gold PLAY button, and the tournament card, the shop and
  the empty-state invites step down to outlines and text links. New `OutlinePillButton` replaces
  four hand-rolled copies of the same secondary button.
- feat: **The lobby stopped inventing friends.** The stories rail of four fictional players is
  hidden until real people are in your group, and table chat no longer types messages from
  "Maya T." at someone playing alone.
- feat: **Fonts ship with the app, and the splash is the app's own colour.** Sora, Instrument
  Serif and Space Mono are bundled instead of downloaded on first run, so the first frame is
  already right; Android's launch window is the felt black with the wordmark, not the template's
  white flash.
- test: layout sweeps now measure with the real bundled faces rather than a Roboto stand-in,
  which caught the two overflows fixed above.

### 2026-09-04 (7)
- fix: **The gold "TABLE SWEEP" banner no longer beats the hole card to the punch either.** Same
  root cause as the tone fix below: a natural blackjack reveals the dealer's hole card and sets
  `sweepAmount` in the same beat, but the banner had no entrance animation of its own, so it popped
  in fully formed while `FlipRevealCard` was still mid-turn. `DealerArea` is now a `StatefulWidget`
  that gates the banner's first render on the flip's actual duration (500ms via `AppMotion`, or
  instant under reduced motion) whenever `holeRevealed` just flipped true in the same update; a
  widget that mounts already past the reveal (hot reload, returning to a settled table) shows it at
  once, since there is no fresh flip to wait for.

### 2026-09-04 (6)
- feat: **Invite friends with one link instead of a 4-step manual instruction.** The WhatsApp
  invite used to send only a 6-character code and "Open the app → Friends → Join → type it in" —
  no link at all, and nothing on any platform could open one. It now shares
  `https://blackjack21-v2.web.app/join/CODE`: tapping it opens the app straight to the join
  (Android App Links, `flutter_deeplinking_enabled` + an `autoVerify` intent-filter in
  `AndroidManifest.xml`, verified via the new `hosting/.well-known/assetlinks.json`), or the playable
  web app if it isn't installed, which joins automatically and offers a Play Store banner. Added a
  system share sheet (`share_plus`) and a Copy link button alongside WhatsApp, and the Friends
  screen now pre-fills the join field from the clipboard on first visit. New pure module
  `lib/utils/invite_link.dart` builds and parses the link; `lib/main.dart` gained route generation
  (`onGenerateInitialRoutes`/`onGenerateRoute`) and a new `AppLifecycleBridge` widget to receive it
  on both cold start and while the app is already running.
- fix: **Referrals now credit the inviter, not the joiner.** `joinGroupByCode` used to increment
  the *joiner's* referral count — so creating a group and having five friends join it earned
  nothing, while joining five groups yourself earned the top referral tier. The joiner now gets
  +200 welcome chips on joining; the inviter gets +100 chips per real friend who joins their link,
  with a toast and (when the Settings "Social" notification toggle is on) a local notification.
  Firestore rows gained a write-once `invitedBy` field (validated server-side in `firestore.rules`
  — never the writer's own uid, always the group's actual creator), and referral credit is now
  derived live from who invited whom rather than a counter that could drift or reset on relaunch.
  New pure module `lib/utils/referrals.dart`.
- feat: **Real table presence — lobby cards show who is actually there.** `tableFriendsHereLabel`'s
  hardcoded "2 friends here" / "1 friend here" strings are gone. Friends' rows now carry a
  `tableKey` (written by `enterTable`/`exitTable` and every score report), so a lobby table card
  shows real friends currently seated there, with avatars, and tapping it seats you with them —
  `tableSeats()` puts a friend actually at this stake first. New pure module
  `lib/utils/table_presence.dart`.
- feat: **Play-day streak.** Playing at least one hand a day now builds a streak (separate from the
  daily-*claim* streak) worth up to +250 extra daily-bonus chips, and a scheduled local
  notification warns when today's streak is about to lapse unplayed. The app also finally responds
  to being backgrounded and resumed at all (`AppLifecycleBridge` + `GameNotifier.onAppResumed` /
  `onAppPaused`) — previously nothing did, so a resume waited out whatever was left of the
  60-second heartbeat and a background could lose a save still waiting out its debounce. New pure
  module `lib/utils/play_streak.dart`.
- feat: **Rebuy replaces the free, unlimited "Reset bankroll."** Dropping below a table's minimum
  now offers a Rebuy to 1,000 chips once every 4 hours, with a live countdown, instead of an
  unlimited free reset available from both the table and Settings. New pure module
  `lib/utils/rebuy.dart`.
- fix: **Signing in with Google no longer strands a guest's friends group.** `_completeGoogleSignIn`
  used `signInWithCredential`, which replaces the anonymous session with a brand-new uid — a guest
  who had already created or joined a group lost it silently the moment they signed in. It now
  links the Google credential onto the existing anonymous user (`linkWithCredential`), falling back
  to `signInWithCredential` plus re-adopting the device's group under the new uid only when that
  Google account already has its own separate identity elsewhere.

### 2026-09-04 (5)
- fix: **The win/blackjack/lose/push tone no longer beats the hole card to the punch.** A natural
  blackjack — on the initial deal, or right after an insurance decision — reveals the dealer's hole
  card and settles the round in the same beat, but `FlipRevealCard` still takes 500ms to visually
  turn the card over. `GameNotifier._settle()` played the outcome tone immediately in that case, so
  the "you win" chime landed before the card had turned face-up. `_settle()` now takes a
  `holeCardJustRevealed` flag (set only by those two fast paths) and holds the tone back 500ms —
  long enough for the flip to finish — through a new `_playOutcomeTone()` helper; the normal
  dealer-turn path, where the hole card has been showing for seconds already, is unaffected.

### 2026-09-04 (4)
- feat: **Translated the Settings screen into all 10 target languages.** Added
  `lib/l10n/app_{es,fr,de,pt,ru,zh,ja,he,ar}.arb`, so the Language picker (Settings → Language)
  now lists Spanish, French, German, Portuguese, Russian, Chinese, Japanese, Hebrew, and Arabic
  alongside English, instead of only English. These are a first LLM-generated translation pass of
  the Settings screen's strings only — the rest of the app's screens, the data files
  (`game_data.dart`, `tutorial_data.dart`), and the dealer's spoken voice are still English-only.

### 2026-09-04 (3)
- feat: **Win call-outs name the dealer.** The spoken result for a plain win changed from
  "Player wins" to "You win, versus the dealer", and the sweep-pot win from "Player wins the
  sweep pot" to "You win, versus the dealer, and take the sweep pot" — the old wording didn't say
  who was beaten, which reads as ambiguous now that "Closest to 21" lets you also sweep the other
  seats. `tool/gen_voice.py`'s `VOICE_LINES` for `player_win.wav`/`player_pot.wav` updated and both
  clips re-cut with Kokoro (`am_michael`, the shipping voice).

### 2026-09-04 (2)
- feat: **Localization infrastructure + Settings language picker.** Added Flutter's standard
  `flutter_localizations`/`intl`/ARB pipeline (`l10n.yaml`, `lib/l10n/app_en.arb`, generated
  `AppLocalizations`), wired into `MaterialApp` with a persisted `languageOverride` setting
  (`GameState`/`SavedGame`/`GameNotifier.setLanguage`, saved the same way as `soundOn`/`voiceOn`).
  The Settings screen is now fully extracted to localized strings and has a new Language section;
  the picker lists whichever locales have a translated `.arb` file, so it grows as more languages
  are added — only English exists today. First slice of a larger effort to translate the whole
  app and the dealer's spoken call-outs into Spanish, French, German, Portuguese, Russian,
  Chinese, Japanese, Hebrew and Arabic; the remaining screens, data files, and the voice pipeline
  are not converted yet.

### 2026-09-04
- chore: **1.3.0 (4) is on production, in review.** The first attempt uploaded the 59.6 MB bundle
  and staged the release, then failed the edit's commit with `403 … The caller does not have
  permission` — the `play-publisher` service account held "Release apps to testing tracks", and
  production is not a testing track. Play discarded that edit whole, so version code 4 survived
  for the retry. Granted the account **Release to production, exclude devices, and use Play App
  Signing** in Play Console, re-ran the same upload, and production now reads **1.3.0 (4), full
  rollout, completed**, with the three pending store-listing edits riding along in the same review.
  Managed publishing is off, so it publishes when review passes rather than waiting on a click.

### 2026-09-03 (25)
- chore: **cut 1.3.0 (4).** `pubspec.yaml` reads `1.3.0+4` and `tool/release_notes_en-US.txt` is
  rewritten for it (431 of Play's 500 characters).

### 2026-09-03 (24)
- feat: **going over 21 is called a bust, on both sides of the table.** "Player busts" and "Dealer
  busts" replace "You have twenty three" and "Dealer has twenty two" — the number left you to work
  out what had just happened to the round. On your bust the table passes straight to the dealer,
  and your own hand is called before the dealer's, not after it.
- feat: **a push says "Push".** It was the one outcome with a tone and no words, which is
  indistinguishable from a call-out that was missed. New clip `player_push.wav`.
- refactor: **"Dealer has" is said once.** The dealer names itself on the reveal and then just
  counts — "Dealer has fourteen… eighteen… twenty two" — instead of repeating the whole phrase
  card after card.

### 2026-09-03 (23)
- feat: **the dealer says what it holds, and waits for itself.** "Dealer has fourteen" as the hole
  card turns over, then its new total after every card it draws, with a natural called by name —
  "Dealer has blackjack", and the settlement result queued behind it. Its cards come 600ms apart
  and the sentences run longer than that, so the beats between them are now floors: the dealer
  waits out its own call-out before touching the next card, and the commentary can never fall a
  card behind. Two new clips, `dealer_has.wav` and `blackjack.wav`.
- feat: **"No sweep pot" is now said out loud.** The pill has always shown it; the voice used to
  say nothing at all, which was indistinguishable from a call-out that had been missed. Every
  hero turn is announced the same way now: what the table is playing for, a beat, then your hand.
  New clip `no_sweep_pot.wav`.

### 2026-09-03 (22)
- feat: **your turn is announced in one order now — pot, beat, hand.** "Sweep pot, one hundred
  dollars" lands on the turn cue, then a one-second pause, then "You have sixteen" as the last
  thing said before you hit or stand. The pause is measured from when the pot line actually
  finishes, so it is the same beat whatever the figure. With no pot to call the hand total follows
  the turn cue directly rather than after a stretch of silence.

### 2026-09-03 (21)
- feat: **"You have sixteen" is said when it is your turn, not at the deal.** It used to be
  announced as the cards landed, across the opponent seats calling out their own "Stand" and
  "Bust", so the one number you needed arrived in the middle of somebody else's turn. It now waits
  for every seat to finish and lands with the turn cue, ahead of the sweep-pot call-out. A hand
  that never reaches you — a natural, or a dealer blackjack — settles without it, as the result
  call-out already says what happened.

### 2026-09-03 (20)
- fix: **the table no longer talks over itself.** "You have sixteen" was cut off mid-word by a
  seat's "Bust": the hand total starts 350ms after the cards land and runs over a second, the
  first seat acts 520ms in, and the seat lines were filed under the sound effects, so they played
  on the tone channel where the voice queue could not hold them back. They are voice lines now,
  queued like every other spoken call-out, so each one is heard whole.

### 2026-09-03 (19)
- feat: **the dealer waits two seconds before playing.** The hole card flipped and the dealer
  started drawing 520ms later — while the spoken call-out of the hand you had just finished
  ("You have twenty", or the sweep-pot figure) was still playing. The reveal beat is now 2s, long
  enough to outlast those lines, so you hear your own hand, see the dealer's cards, and only then
  watch the dealer act. Draw and settle pacing are unchanged.

### 2026-09-03 (18)
- test: **landscape and tablet are covered now.** The redesign's largest rewrite — the felt's
  fixed 393px canvas becoming a constraint-driven layout with a side rail — shipped verified only
  by a throwaway probe that was then deleted, i.e. by nothing. `table_layout_test` gained five
  landscape and large-screen devices, so the whole existing matrix of round phases and text scales
  now runs against them: 1,384 tests, up from 1,094.
- fix: **the table overflowed in landscape at large text.** Adding that coverage immediately found
  it — 60 failures, all on short landscape phones at 1.3x text, where the coach card's header ran
  12px past the side rail in every round phase. The rail's minimum width goes 280 → 320: shrinking
  the "Full rules"/"Skip" links to fit would have taken their tap targets under 48dp, and the felt
  scales where text does not.

### 2026-09-03 (17)
- fix: **the back button no longer quits the game.** Navigation is an enum on the state, not a
  `Navigator` stack, so Android Back had nothing to pop and closed the app from wherever you
  were. It was fixed for the table first, which left the identical trap everywhere else — backing
  out of the Weekend Cup, Stats, Friends, Shop or Settings dropped you on your home screen. Back
  is now handled once for the whole app and peels one layer at a time: an open story, then the
  chat sheet, then the table menu, then the screen, then the app. Found by installing on a real
  phone; `test/back_button_test.dart` now covers every screen so a new one cannot miss the rule.

### 2026-09-03 (16)
- fix: **the dealer's turn is something you can watch.** `_playDealer` drew the whole hand in one
  synchronous loop and settled in the same frame, so `RoundPhase.dealer` never survived to be
  rendered: the hole-card flip and every draw fired at once, the result panel landed on top of
  them, and the "Dealer is playing…" indicator was unreachable code. The dealer is now paced like
  the NPC seats already were (520/600/480ms). Same cards in the same order — only the timing.
- feat: **the table says what is happening.** The five small phase pills are now a headline
  banner — "Place your bet", "Sam is playing", "Your turn · hand 2 of 2", "Dealer is playing" —
  gold-filled when the table is waiting on you, over a five-segment progress track.
- fix: **chips were below the minimum touch target on every device.** A `SizedBox(height: 46)` +
  scaling `FittedBox` meant the 60px chips always rendered at 46×46. They now stay full size and
  the tray scrolls if it will not fit. Header icon buttons went 46 → 48dp too.
- feat: cards are drawn, not typed — suits are painted vector shapes instead of Unicode glyphs
  that depended on a runtime-fetched font, and chips are rendered as real chips with edge spots,
  an inner ring and a rim highlight.
- feat: **the felt honours your text size.** It previously disabled scaling outright, so every
  live number in the game — dealer total, bet, hand total, balance, seat stacks — ignored the
  system setting. The fixed 393px canvas is gone, replaced by a constraint-driven layout with
  fractional seat positions, a scale cap (a tablet rendered everything at ~2×), landscape support
  with a side rail, and tablet gutters.
- fix: **onboarding replayed on every cold launch.** Nothing recorded that the sign-in gate had
  been passed, so returning players met it forever. Existing saves default to "done".
- fix: **the notification permission no longer fires on frame 1**, over a blank grey window,
  before the player knows what the app is. It is asked when a notification setting is switched
  on, and the switch reverts if the OS says no instead of sitting there lit and lying.
- feat: Terms and Privacy exist, in-app and offline, linked from the line that already claimed
  you had agreed to them; Settings gains an About panel with them and the version.
- fix: practice bots no longer pose as real friends — with working "Gift 100" buttons — in the
  friends list, lobby top players, Weekend Cup counts or shop highlights. Each is now a designed
  empty state with the invite CTA.
- fix: resetting your bankroll and signing out now ask first; sign-in, invite and join show that
  they are working instead of sitting idle through the whole round trip.
- feat: accessibility, where there was none — the codebase contained zero `Semantics` widgets.
  Cards announce themselves ("Ace of spades") instead of reading a suit glyph twice, buttons
  declare their role and why they are disabled, the stats history strip encodes results by glyph
  as well as colour, the toast is a live region, and every animation honours reduced motion.
- fix: SURRENDER was the largest button in its row and styled like the constructive ones; it is
  now the smallest with a destructive outline. HIT and STAND are debounced, so a fast double-tap
  no longer draws two cards.
- fix: the group-code field built a new `TextEditingController` on every rebuild — leaking one
  each time and forcing the caret to the end, so a typo mid-code could not be corrected.

### 2026-09-03 (15)
- refactor: **the app has a design system.** Colour, type, spacing, radii and motion were
  previously decided at each call site — 14 different text sizes between 10 and 48px, seven
  corner radii, and 31 raw colour literals outside `theme/`. `lib/theme/` now holds the tokens:
  `app_spacing` (a 4/8dp scale, radii, and the 48dp touch minimum), `app_motion` (durations
  chosen by what is moving, plus one reduced-motion helper), a named type ramp in
  `app_text_styles`, and `app_palette` mapping raw values to semantic roles.
- fix: **losses were nearly invisible on the table.** The loss red `#C1503F` scored **1.76:1**
  against the felt — below even the 3:1 floor for non-text, on the number telling you how much
  you just lost. Outcome colours now come in two forms: a fill colour, and an accessible variant
  for text on the felt (loss 4.53:1, win 5.75:1, push 4.53:1). Control outlines got the same
  treatment, since `border` sat at 1.71:1 and was the only thing defining some tappable edges.
- test: contrast is now enforced rather than audited. `test/theme_contrast_test.dart` checks every
  text-on-surface pairing in both themes against WCAG AA, including against the felt specifically
  — a token change that regresses a pairing fails the build instead of reaching players.
- feat: a light theme exists and is contrast-tested. It is not switched on yet: the screens still
  read colours straight from `AppColors`, so `themeMode` stays pinned to dark until they are
  migrated to the palette, rather than shipping light chrome around dark hand-styled panels.

### 2026-08-15 (14)
- chore: **bumped the app to 1.2.0 (3) and shipped it to Google Play.** `1.1.0 (2)` had been the
  build on both tracks since August 6, thirteen commits back — three features (the neural-voice
  re-cut, the hand-total circle, the voice on/off option) and six fixes (sweep pot, voice queue,
  five overflowing screens, the navigation-bar gap, Google Sign-In `DEVELOPER_ERROR`, the startup
  hang) had accumulated behind it, which is a minor bump rather than a patch.
- chore: uploaded the signed 58.9 MB bundle to **Internal testing**, then promoted the same
  version code to **Closed testing – Alpha** with `--version-code 3` — Play rejects a re-upload of
  a version code it already holds, so one build reaches both tracks. Both now read `1.2.0 (3)`,
  status `completed`, confirmed by reading the tracks back off the API.
- docs: rewrote `tool/release_notes_en-US.txt` for 1.2.0. The first draft ran 591 characters and
  would have been rejected — Play caps release notes at **500 per language** — so it ships at 467.
- docs: corrected **Publishing to Google Play**, which still claimed only `internal` accepts
  `--status completed` "while the app is still a draft". The app is published; `alpha` took
  `completed` without complaint. Added the version-bump and 500-character rules to the same section.
- note: managed publishing is on (see [2026-08-15 (12)](#2026-08-15-12)), so both releases land
  under **Changes ready to publish** once review clears, and reach testers only after
  **Publish** is clicked in the console. The API commit does not do that step.

### 2026-08-15 (13)
- fix: **the table no longer talks over itself.** The spoken call-outs were scheduled from three
  independent timers — the hand total 350ms after a card lands, the settlement result 700ms after
  its tone, the sweep-pot figure 700ms after the turn cue — and every one of them drove the same
  voice channel by stopping whatever was already playing. The windows overlap: "You have twenty
  five" runs 1.7s, so the result call-out 350ms behind it cut the total off after four syllables.
  Every bust, every double and every natural blackjack hit this, which is what made the table
  sound like it was saying the wrong thing.
- fix: `services/sound_player.dart` now treats the voice channel as a queue instead of a race. A
  line waits for the one in front of it rather than cutting it short, and a line held more than
  `SoundPlayer.kMaxVoiceWait` (3s) past its cue is dropped instead — by then the moment it
  described has passed. Pre-recorded lines are re-wrapped in the same canonical header as the
  stitched number words, so a clip's length is known from its byte count and whatever follows can
  be timed off it.
- fix: **the second split hand is announced when it becomes the active one.** `_advanceHand` said
  nothing when play moved from the first split hand to the second, so the last number spoken was
  the first hand's total while the circle on screen showed the second's.
- fix: muting now silences call-outs already handed to the queue. `toggleSound` and `toggleVoice`
  cancel their pending timers, but a queued line lives in `SoundPlayer` and only `silenceVoice()`
  can drop it.
- refactor: the sweep-pot drum flourish is scheduled from the moment the pot call-out actually
  finishes, reported back by the queue, rather than the fixed `_kPotVoiceLength` offset that
  constant is gone. With voice off it still follows the settlement tone directly.
- test: added `test/voice_queue_test.dart` — every clip is 44.1kHz mono 16-bit (the format the
  channel's byte-count arithmetic assumes), `SoundPlayer.wavDuration` matches each real clip to
  within a millisecond, and every reachable hand total 4-31 outlasts the 350ms gap between the
  two call-outs, so the overlap the queue exists to absorb cannot be quietly optimized away.

### 2026-08-15 (12)
- chore: **published the pending tester-list change, which is why Testers Community reported the
  app was unreachable.** Their support mail said their users could not access 21 Sweet Pot. The
  cause was on our side and had nothing to do with countries or the release: the two Closed
  testing – Alpha tester edits from [2026-08-15 (3)](#2026-08-15-3) ("Add 1 email list: Testers
  Community", "Remove email list") had cleared Google's review but were still sitting in
  Publishing overview under **Changes ready to publish**. Managed publishing is on, so the track
  was still serving the tester configuration published on **August 8** — the 135 community
  addresses were never live, and the console showed **Installed audience: 0**. Clicked **Publish
  2 changes**; the queue is now empty and the app reads *Last published on August 15, 2026*.
  Changes reach Google Play within about an hour. The track itself was never the problem: Active,
  1.1.0 (2) "available to selected testers", 177 countries / regions.
- note: the track attaches testers via **Email lists** (one list, "Testers Community", 135 users),
  not via **Google Groups**. Testers Community's mail flags the email-list route as a common
  setup mistake, because a scraped CSV snapshot never picks up members who join their pool later.
  Switching is a separate change — Play Console treats email lists and Google Groups as mutually
  exclusive options, so selecting Groups drops the 135-address list and needs its own review and
  publish cycle.

### 2026-08-15 (11)
- fix: **the table no longer promises a sweep pot that does not exist.** With every opponent
  seat still in — all four standing, the dealer's hole card down, nothing forfeited — the pill
  above the dealer used to read `TABLE POT $275` (every chip on the felt, including your own
  bet) and the call-out said "Sweep pot, two hundred seventy five dollars", naming money no
  one could win. `TablePot` now only ever counts forfeited bets: the pill reads `NO SWEEP POT`
  with no figure until a seat busts or loses to a revealed dealer hand, then switches to
  `SWEEP POT $x`, and the call-out stays silent until there is a pot to call. Settlement is
  unchanged (`YOU TAKE`/`JORDAN TAKES`/`DEALER TAKES`/`NO SWEEP`).
- test: `pot_outcome_test.dart` covers the mid-round pill and the call-out gate in both states

### 2026-08-15 (10)
- feat: **the spoken call-outs can now be switched off.** A "Voice call-outs" toggle appears in
  two places: on the onboarding screen, as a pill under the sign-in buttons, so a player can
  silence the table before the first hand instead of hearing it once and then hunting for the
  setting; and in Settings → Sound & haptics, with a sublabel naming what it covers. It gates
  every spoken clip — hand totals, settlement results, the sweep-pot figure, and the NPC
  "Stand"/"Bust" lines — while leaving the tones alone. The switch sits under "Sound effects"
  (voice needs the same output), so the Settings row greys out and stops taking taps while
  sound is off. Turning it back on answers in the voice itself, "You have twenty one". The
  sweep drum flourish, previously timed to follow the pot call-out, now follows the settlement
  tone directly when voice is off rather than landing after a stretch of silence.
- feat: `GameState.voiceOn` and `SavedGame.voiceOn` persist the choice in the `gameStateV1`
  blob. Schema version is unchanged: a save written before this toggle existed has no `voiceOn`
  key and restores as on, which is what that player has been hearing all along.
- refactor: `settings_screen.dart`'s toggle rows moved into a `_ToggleRow` widget with optional
  `sublabel` and `enabled`, so a row can explain itself and dim when the switch it depends on
  is off.
- test: `test/onboarding_screen_test.dart` covers the new toggle's default and its flip;
  `test/game_store_test.dart` covers the round-trip and the missing-key default.

### 2026-08-15 (9)
- feat: **the hand-total circle now says "You have [total]" instead of the bare number.**
  `tool/gen_voice.py` gained a `num/you_have.wav` clip ("You have", Kokoro `am_michael`, 0.64s,
  tail 0.5%) and an `--only` flag so a single clip can be regenerated without re-cutting the
  other 37; `_announceHandTotal` in `state/game_notifier.dart` now prepends `'you_have'` to the
  spoken number words.

### 2026-08-15 (8)
- fix: **no screen runs off the edge any more.** A whole-app layout sweep found five places
  where a row was drawn around short sample data and overflowed on a real account: the
  Settings account row pushed a Google display name straight off the panel (on *every* phone
  size — 2.8px on a 412-wide screen, 95px on a 320-wide one), the lobby's Daily Bonus card
  shoved its Claim button off the card at a large font scale, the Weekend Cup title ran past
  the screen edge, the shop's chip-pack tiles clipped their price line off the bottom, and the
  felt's pot pill pushed the pot figure off the table when the sweep winner had a long name.
  Each one now flexes, shrinks or ellipsises instead of overflowing.
- test: added `test/screen_overflow_test.dart` — 250 tests pumping every screen, dialog, sheet
  and overlay across five device sizes and both text scales, with long-name/high-bankroll data,
  asserting no `RenderFlex` overflows anywhere.
- test: added `test/support/real_fonts.dart`, which gives layout tests real font metrics by
  registering the Flutter SDK's bundled Roboto under the families `google_fonts` requests.
  `flutter test`'s fallback font makes every glyph a full em wide — about twice the shipped
  faces — which reported 94 overflows where only 19 were real.

### 2026-08-15 (7)
- feat: **the table now speaks in a human voice.** All 37 spoken clips — the four result
  call-outs, the two NPC lines and the 31 number words — were re-cut in Kokoro's `am_michael`,
  a local neural voice, replacing macOS `say`'s Samantha. Same lines, same timing, same
  format contract (mono 16-bit 44.1kHz, peak-normalised to -6.5 dBFS, faded out); every clip
  still passes `test/sfx_assets_test.dart`'s truncation guard, with tails at 1.2% of peak or
  below against the old set's 2.5%. `player_pot.wav` came out at 1442ms against the previous
  1510ms, still inside `_kPotVoiceLength`'s 1520ms, so the drum flourish is unchanged and
  starts 78ms after the line ends.
- feat: added `tool/gen_voice.py`, which regenerates the whole spoken set from one command
  instead of hand-trimming each file. Two engines: Kokoro (what ships) and macOS `say` (for
  auditions). The `say` path fingerprints the fallback voice and aborts when the requested
  voice matches it — `say -v Alex` on a machine without Alex returns success and audio in the
  fallback voice rather than failing, which nearly shipped the set in the voice it replaced.
  Clips are generated on the build machine and bundled, so Android and iOS stay byte-identical.

### 2026-08-15 (6)
- feat: **added a hand-total circle showing the hero's live card total, spoken aloud as it
  changes.** `screens/table/hero_hand_area.dart` gains a new gold-ringed circle next to the bet
  circle displaying `BlackjackRules.handValue(hand.cards)` (red-ringed on bust) — the same number
  the "Soft 19"/"Hard 17" text already names, now visible at a glance. `state/game_notifier.dart`
  speaks the total via the existing `SoundPlayer.playWords`/`spokenAmountWords` number-clip
  pipeline (English), 350ms after `deal.wav` so the tone finishes first, gated on `soundOn` exactly
  like the other voice call-outs: after the opening two-card deal, and again after every hit,
  double, and split.

### 2026-08-15 (5)
- fix: **the Android system navigation bar no longer covers the app's own controls.** The shell draws
  edge-to-edge (`SafeArea(bottom: false)` in `lib/main.dart`) and nothing consumed the bottom system
  inset, so on Android 15+ the gesture pill / three-button row was painted straight over the UI. Five
  surfaces were affected: the bottom-nav labels (`widgets/bottom_nav_bar.dart`), the table's
  bet/deal/hit/stand panel (`screens/table/table_action_panel.dart`, sitting 28px under the bar — its
  buttons were partly untappable), the table chat sheet (`screens/table/table_chat_panel.dart`), the
  Weekend Cup's last leaderboard row (`screens/cup_screen.dart`), and the onboarding terms line
  (`screens/onboarding_screen.dart`, a `Positioned` **sibling** of that screen's `SafeArea`, so the
  `SafeArea` never reached it). Each surface now insets its own content while its background still
  bleeds to the screen edge.
- test: added `test/system_inset_test.dart` — pumps a 412x915 viewport with a 48px bottom
  `FakeViewPadding` and asserts the onboarding terms line, all five tab labels, and the table betting
  panel stay above the system bar. All three cases fail against the pre-fix code.

### 2026-08-15 (4)
- chore: **submitted the app to Testers Community, starting the 14-day closed-testing clock.** Filed
  it as "21 Sweet Pot" on the Starter plan (15 testers, 1 of 3 credits spent) with the opt-in link
  `https://play.google.com/apps/testing/com.micorlov.blackjack21_v2`, the `play-assets/icon-512.png`
  icon, and a tester note that no login is needed because guest play works. Their dashboard now
  tracks it as Day 0 / 16. Testers opt in within 6 hours, so the Play Console tester-list change
  ([2026-08-15 (3)](#2026-08-15-3)) has to clear Google's review *and* be published before then, or
  early testers hit "Item not found".
- note: the iOS app icon (`ios/Runner/Assets.xcassets/AppIcon.appiconset/`) is still the stock
  Flutter logo — only the Android launcher icons and `play-assets/` were ever branded. Harmless for
  the Play Store track, but any iOS/TestFlight build ships with the Flutter logo.

### 2026-08-15 (3)
- chore: **added the Testers Community tester pool to the Closed testing – Alpha track.** Created a
  developer-account email list named "Testers Community" holding the 135 addresses from
  `https://www.testerscommunity.com/testers-emails.csv`, ticked it on the track's Testers tab, and
  sent the change to Google for review. The track's country targeting already covered all 177
  available countries/regions, so no change was needed there. Managed publishing is on, so once
  Google approves, the change still has to be published manually from Publishing overview before
  testers can install the app — until then the Play Store shows them "Item not found".

### 2026-08-15 (2)
- fix: **Google Sign-In failed on release builds (`DEVELOPER_ERROR`).** The Firebase Android app
  only had the debug keystore's SHA-1 registered, so any build signed with the real upload keystore
  (`~/.android-keys/blackjack21_v2_upload.jks`) had no matching OAuth client and Google rejected the
  sign-in. Registered the upload keystore's SHA-1 and SHA-256 fingerprints on the Firebase Android
  app and pulled the refreshed `google-services.json` into the project. Google Play App Signing uses
  a separate certificate for Play-distributed installs — its fingerprint still needs to be added the
  same way, from Play Console → Setup → App integrity → App signing, or this will resurface for
  users who install from Play rather than a sideloaded build.

### 2026-08-15
- fix: **startup no longer hangs forever on a stalled Firebase/Google Sign-In init.** Both calls
  used to be awaited with no timeout, so a wiped install where `GoogleSignIn.instance.initialize()`
  never resolved left the player stuck on the launch splash with no UI and no error. Each init now
  has an 8-second timeout and failures are swallowed with a debug log — the game still plays offline
  against bots and guest play still works even if Firebase/Google Sign-In never come up. Updated the
  table-shot integration test to dismiss the "skip tips" primer before reaching the lobby.

### 2026-08-06 (6)
- feat: **renamed the app to "21 Sweet Pot"** (was "Blackjack 21" / "Blackjack21 V2"). Updated the
  Android launcher label, iOS `CFBundleDisplayName`, the in-app title/onboarding logo text, the
  WhatsApp invite copy, the settings notification-preview strings, the web `<title>`/PWA
  manifest/Open Graph & Twitter card metadata, and the privacy-policy page. Left the package id
  (`com.micorlov.blackjack21_v2`), the Firebase project, and the `blackjack21-v2.web.app` hosting
  domain unchanged — those are internal identifiers, not the display name, and renaming them would
  mean standing up a new Play Store listing from scratch
- chore: bumped the app to **1.1.0 (2)** and shipped it to Google Play's internal testing track —
  the first release since 1.0.0 (1) to include the All-Screens design doc work, the felt-sizing
  fix, and this rename

### 2026-08-06 (5)
- fix: **the betting-phase felt renders ~30% larger.** Before the deal nothing on the felt has
  cards, yet every seat slot still reserved its empty 38px card row and the rows sat at their
  mid-round positions — so the whole canvas asked for 490px of height, got ~300 on a phone, and
  scaled everything down to ~0.62x (the "plates are too small" report). The betting phase now uses
  a compact layout: card rows dropped, seat rows pulled up under the dealer, canvas height 372px.
  The spread layout returns at deal time, under the dealing animation, and holds steady for the
  whole hand so plates never jump mid-round. This is the "reduce the felt's required height" lever
  the 2026-08-03 (7) known-limitation note called for, applied to the phase where players linger

### 2026-08-06 (4)
- feat: **daily bonus streak** — claiming now opens a design-matched overlay with a D1–D7 ladder:
  days 1–6 pay +250, day 7 pays +1,000, a claim within 48h keeps the streak, later resets it.
  Streak day persists across launches and the reminder notification quotes the right amount
- feat: **Weekend Cup screen** — the lobby card now opens a real tournament screen (live countdown
  to Monday 00:00, your standing, prize table, top of the table from real group standings, "Play a
  Cup hand" CTA); joining the Cup finally persists across launches
- feat: **new-player tips screen** — one-time "Four things to know" primer after onboarding for
  players with no hands played; skipping it as an experienced player also disables the tutorial
- feat: **table chat redesigned as a bottom sheet** — dimmed felt, named bubbles with your own
  right-aligned in gold, and design quick-replies (GG / Nice hand / Ouch / One more / Dealer luck)
  that post a real "You" message; chat log grows to the last 6 lines
- fix: **table felt themes actually restyle the table** — the Appearance choice (and the Shop's
  Table Felt section) now repaints the screen background and the felt ellipse (Casino Green /
  Deep Ocean / Ember); previously only the swatch check-mark moved. Felt picked in the Shop and
  the avatar color picked in Settings are now persisted too
- fix: the tutorial coach card badge reads "COACH · HAND x OF 3" with progress dots, per the design
- test: streak logic (6 cases), reward ladder (2), and Weekend Cup timing/labels (9) are unit-tested
  in `test/daily_bonus_test.dart` and the new `test/cup_test.dart`
- docs: all of the above ships from the claude.ai/design "Blackjack 21 — All Screens" document
  (screens 10–15 were the proposed additions)

### 2026-08-06 (3)
- feat: **closed testing is live.** Google approved the submission and Closed testing — Alpha went
  **Active** at 1:19 AM with 1.0.0 (1) "available to selected testers" in 177 countries. Testers
  opt in at `play.google.com/apps/testing/com.micorlov.blackjack21_v2`, then install from
  `play.google.com/store/apps/details?id=com.micorlov.blackjack21_v2`. The 14-day production clock
  does not start until 12 of them have actually opted in — invited is not opted in.

### 2026-08-06 (2)
- feat: **Blackjack 21 was submitted to Google Play** — 16 changes sent for review. The store listing is
  complete (category Card, contact email and website, short and full description, 512px icon,
  1024×500 feature graphic, four phone screenshots), internal testing has a tester list, and closed
  testing — Alpha targets 176 countries plus rest-of-world with all four tester lists (113 addresses)
  attached. Play warns the game is excluded from Korea pending its GRAC rating, which is expected for
  a simulated-gambling title. Production is still locked: it needs 12 testers opted in to the closed
  test for 14 days, then an application.
- feat: added `play-assets/` — the store icon, the feature graphic and its HTML source, and four
  phone screenshots captured off the Android emulator. Screenshots are cropped to 2:1 because Play
  rejects anything taller, and the emulator's 1344×2992 frame is 2.23:1.
- chore: granted the `play-publisher` service account "Manage store presence" as well, so the store
  listing text and every image go up over the API. Uploading the images was never the problem —
  committing the edit was, and that is the permission the commit needs.

### 2026-08-06
- feat: the first signed release bundle is on Google Play. `1.0.0 (1)` (versionCode 1, 58.3 MB) is
  live on the **internal testing** track and staged as a **draft** on **closed testing — Alpha**.
  Neither track is reachable yet: internal testing still needs a tester list, and closed testing
  needs testers plus countries. Production is not an option on this account — Play answers "You
  don't have access to production yet", which a personal developer account only clears by running
  a closed test with 12 testers for 14 days and then applying.
- feat: added `tool/play_upload.py` + `tool/release_notes_en-US.txt`, which upload a bundle and roll
  out a track over the Android Publisher API. This replaces the Play Console UI for releases, and
  it is not a convenience: a 58 MB bundle is far past what browser file-upload automation carries,
  so the console route could not deliver the .aab at all. See **Project Structure → Publishing to
  Google Play**.
- chore: created the `play-publisher` service account in the `blackjack21-v2` Cloud project, enabled
  the Google Play Android Developer API on it, and granted it "Release apps to testing tracks" and
  "Manage testing tracks and edit tester lists" for this app. Its key is gitignored at
  `android/play-service-account.json`.

### 2026-08-05 (2)
- test: covered the three leaderboard utilities that had no tests at all —
  `utils/leaderboard.dart`, `utils/world_standings.dart`, and `utils/flags.dart` (34 new cases in
  `test/leaderboard_test.dart`, `test/world_standings_test.dart`, `test/flags_test.dart`). These
  pin the ranking order, the hourly/daily/all-time score labels, stale point buckets rolling to
  zero, the world list's filler-bot padding, and the platform-stable id→flag hash.
- docs: recorded that the `bj21_test` Android emulator, not the app, caused the "app crashed"
  report — see **Testing → Android emulator** below. No app code changed.

### 2026-08-05
- chore: created the "Blackjack 21" listing in Google Play Console (`com.micorlov.blackjack21_v2`)
  and completed all nine app-content policy declarations (privacy policy, sign-in details, ads,
  content rating, target audience, data safety, government apps, financial features, health).
  The content rating questionnaire honestly declares simulated gambling (it's a blackjack betting
  game), which rates the app Teen/18+ depending on region — expected and unavoidable for this
  genre, not a bug. Store listing title/descriptions saved; app icon, feature graphic, and
  screenshots generated and handed off for manual upload (browser automation can't reach local
  files outside its shared session folder); the release AAB upload has the same constraint

### 2026-08-04
- feat: set up the Android build for Google Play submission — branded the app icon and label
  (previously the default Flutter logo/"blackjack21_v2"), added core library desugaring
  (required by `flutter_local_notifications`), and wired a real release signing config
  (`android/key.properties`, gitignored) so `flutter build appbundle --release` produces a
  properly signed `.aab` instead of debug-signing the release build
- docs: added `web/privacy-policy.html`, a static privacy policy page hosted at
  `blackjack21-v2.web.app/privacy-policy.html` — required for the Play Store listing; none existed
  before despite the onboarding screen's "Terms & Privacy Policy" disclaimer text

### 2026-08-03 (7)
- fix: the web app's text was still too small on a phone browser for this app's 60+ players. The
  previous entry's zoom pinned the canvas to the 393 design width, so a 430-wide phone browser
  zoomed by only 1.09 — invisible in practice, which is why it read as "no change" on a phone even
  though desktop looked right. `WebViewportScaler` now bounds the zoom by *canvas floors* instead:
  it never hands the app a canvas narrower or shorter than 320x560, the smallest size
  `table_layout_test.dart` already proves the layout survives. A phone browser now zooms ~1.33x
  (header, phase pills, bet amount, chip buttons, CLEAR/DEAL, lobby and every panel are all a third
  larger); desktop is mathematically unchanged, since height already drove the scale there.
  Added `test/web_viewport_scaler_test.dart` (calibration + canvas-floor guarantees) and a
  `web-zoom-323x560` entry to the table layout suite, so the exact canvas a phone browser produces
  is now covered across every round phase at both 1.0x and 1.3x system text scale
- known limitation: the felt itself (seat plates, dealer, hero hand) is **not** affected by this
  zoom and renders at the same size as before. The felt scales by
  `min(width / 393, height / requiredHeight)`, and on every viewport that matters it is the
  *height* term that wins — the bottom action panel may take up to 62% of the screen, so the felt
  is routinely left with far less height than the ~490 design px its contents ask for. The surplus
  width is then spent widening the canvas (`width / scale`), which only pushes the two seat columns
  further apart, and the plates stay small.
  **Do not try to fix this by growing the seat slots on a wide canvas.** A wide canvas is a
  *symptom* of being height-starved, not evidence of spare room: growing the slots raises
  `requiredHeight`, which lowers the very scale it was meant to raise. That was tried on
  2026-08-03 and made the felt ~18% smaller on a 1280x800 browser; it was reverted unshipped.
  The only lever that helps is *reducing* the felt's required height — e.g. laying the four seats
  out in one row instead of two on wide viewports, which would trade the wasted width for scale
  across the whole felt. That is a real redesign and is not done

### 2026-08-03 (6)
- fix: the web app rendered at native 1:1 CSS-pixel size, so on a desktop browser it sat as a small
  mobile-width column pinned to the top-left corner with most of the window left empty — text and
  the onboarding art read far smaller than on the phone app. Added
  `widgets/web_viewport_scaler.dart`, which scales the whole app up on web (native platforms are
  untouched) using the same design-canvas + `Transform.scale` technique `TableFelt` already uses
  for the table: it derives a scale from the viewport width (capped so a very short window can't
  starve non-scrolling screens of height, and capped overall at 2.5x so it doesn't blow up on
  ultra-wide monitors), then overrides `MediaQuery`'s size so every screen still lays out against
  its normal ~393px-wide design metrics. Also centered `OnboardingScreen`'s content horizontally
  (it was relying on `Stack`'s default top-left alignment, which only looked centered because the
  viewport used to be exactly as wide as the content) and made it scroll instead of overflow if a
  short/wide web window leaves it less height than it needs

### 2026-08-03 (5)
- fix: "Continue with Google" silently did nothing on web — `GoogleSignIn.authenticate()` throws
  `UnimplementedError` there (confirmed via an unminified stack trace: "authenticate is not
  supported on the web. Instead, use renderButton to create a sign-in widget"), and that error
  type wasn't caught by the existing `GoogleSignInException` handler, so it failed silently.
  Added `widgets/google_signin_button.dart` — a platform-conditional wrapper that renders Google's
  own Identity Services button on web (`google_sign_in_web`'s `renderButton`) instead of our
  custom one, since GIS requires its own DOM-rendered button. The result now arrives through
  `GoogleSignIn.instance.authenticationEvents`, which `GameNotifier` subscribes to on web only
  (mobile keeps calling `authenticate()` directly, unchanged). Also fixed a real misconfiguration
  found along the way: the OAuth client's Authorized JavaScript origins was missing
  `https://blackjack21-v2.web.app` entirely

### 2026-08-03 (4)
- feat: the web app now shares with a proper branded link preview instead of the generic Flutter
  "A new Flutter project." card — `web/index.html` gained Open Graph and Twitter Card meta tags
  (title, description, `og:image`) pointing at a new casino-themed banner
  (`web/og-image.jpg`, an Ace of Spades and King of Hearts fanned on a felt table, gold "Blackjack
  21" title, and feature badges). The favicon and PWA/home-screen icons
  (`web/favicon.png`, `web/icons/Icon-*.png`) were also replaced with a matching spade-and-"21"
  mark, and `web/manifest.json`'s name/description now say "Blackjack 21" instead of the
  Flutter template defaults

### 2026-08-03 (3)
- test: cover `OnboardingScreen`'s web-only guest-mode hiding — added an injectable `isWeb`
  constructor param (defaults to the real `kIsWeb`) so `test/onboarding_screen_test.dart` can
  pump both branches directly, instead of only being reachable via the web test runner

### 2026-08-03 (2)
- refactor: drop the custom `<meta name="viewport">` tag from `web/index.html` — verified on
  a real mobile viewport that Flutter Web's own bootstrap script replaces any existing viewport
  tag at runtime, so the custom one never took effect and was dead code

### 2026-08-03
- feat: add a web version — Flutter Web is now a supported platform. Registered a Firebase Web
  app (`flutterfire configure`), wired the auto-created Google OAuth web client into
  `web/index.html` so "Continue with Google" works in the browser, and added a mobile viewport
  meta tag so it renders correctly on phone browsers too. "Play as Guest" is hidden on web only,
  since guest mode has no Firebase account behind it — web visitors must sign in with Google
- chore: deploy the web build to Firebase Hosting automatically via GitHub Actions
  (`.github/workflows/firebase-hosting-merge.yml`) on every push to `main`, authenticated with a
  scoped service account set up through `firebase init hosting:github`

### 2026-08-02 (9)
- fix: a friends group with fewer than 4 real members left the table looking sparse — only as
  many seats were dealt and rendered as there were real friends, so two friends meant a
  three-player room (hero + 2) instead of a full table. The room now always seats 4 opponents:
  real friends fill seats first, and practice bots pad whatever is left, so hero + 4 seats = 5
  players every time. The friends list, rank strip, and leaderboards are unaffected — they still
  show only real friends, never the padding bots (new `tableSeats()` helper in
  `lib/utils/table_seats.dart`, covered by `test/table_seats_test.dart`)

### 2026-08-02 (8)
- feat: a first-run tutorial coaches the first three hands from a card above the action panel —
  one lesson per hand (play a hand → read the dealer → bigger moves and the sweep pot), with the
  text changing by phase, an insurance explanation whenever the dealer shows an Ace, and the real
  table minimum quoted in place. Skippable from the card, replayable from Settings → Help, and
  saved to disk so a relaunch resumes at the right lesson
- feat: a "How to play" guide sheet (goal, card values, moves, dealer rules, payouts, the sweep
  pot, chips and limits) opens from Settings → Help, or from "Full rules" on the tutorial card
  without disturbing a hand in progress
- chore: `tutorialRoundsSeen` and `tutorialDismissed` join the saved-game blob; a save written
  before the tutorial existed falls back to hands played, so existing players are never re-tutored

### 2026-08-02 (7)
- fix: the felt's scale factor was capped at 1.0x, so on phones with more room than the
  393pt-wide design assumes (e.g. an iPhone 15 Pro Max, per the previous entry) the felt sat
  pinned at its native design size instead of growing into the extra space, leaving visible
  black margin around the table. The cap is removed — the felt now scales up to fill whatever
  space the `Expanded` felt slot actually gives it, same as it already scaled down on smaller
  phones

### 2026-08-02 (6)
- fix: the felt (dealer badge, seat plates, avatars, bet chip badges) rendered noticeably small
  on real phones during the betting phase — its whole canvas is scaled to fit the space the
  `Expanded` felt slot is actually given, but that slot's required height always reserved room
  for the hero's card row even before any cards were dealt, forcing the felt to scale down (as
  low as ~0.66x on an iPhone 15/16) for space it wasn't using yet. The betting-phase reservation
  now drops the unused card row, landing the felt at ~0.85x on standard phones and a full 1.0x
  (no shrink at all) on an iPhone 15 Pro Max

### 2026-08-02 (5)
- fix: upgraded Flutter from stable 3.44.8 to beta 3.47.0-0.3.pre to fix a crash on iOS 26 —
  the engine's `VSyncClient`/`CADisplayLink` initialization caused a null-pointer `SIGSEGV`
  immediately on launch on devices running iPhone OS 26.3.1

### 2026-08-02 (4)
- feat: the daily chips claim now runs on a real, persisted 24-hour cooldown instead of a
  once-ever flag — restarting the app can't re-arm it early, the lobby's Daily Bonus card shows
  a live countdown while it's on cooldown, and a scheduled local notification ("Your daily chips
  are ready!") fires the moment it unlocks, even with the app closed. Off by default is no longer
  possible to get stuck in — the Settings → Daily reminder toggle now defaults on
- test: added `test/daily_bonus_test.dart` covering the cooldown/readiness/countdown logic in
  `utils/daily_bonus.dart`

### 2026-08-02 (3)
- feat: the table standings panel is now swipeable across three pages — FRIENDS, WORLD · THIS
  HOUR, and WORLD · TODAY — so the race against real players worldwide is one swipe away
- feat: the FRIENDS page lists only real people who joined through a WhatsApp invite code; the
  practice bots no longer pad it. With no friends yet the page says so and offers the WhatsApp
  invite button inline
- feat: every player now publishes their score to a global `leaderboard` collection, read back
  live as the world top list for the current hour and day (composite indexes in
  `firestore.indexes.json`, rules in `firestore.rules`)
- fix: notifications are asked for only where a plugin is actually registered (iOS/Android, never
  under `flutter test`), via a web-safe conditional-import check in `notification_support.dart` —
  touching the plugin under test threw a `LateInitializationError` no `on` clause could catch

### 2026-08-02 (2)
- feat: the game finally remembers you. Chips, all-time stats, recent-hand history, the live
  hourly/daily point buckets, every settings toggle and your shop cosmetics now persist to
  `shared_preferences` through the new `lib/services/game_store.dart`, and are restored before
  `_initSocial()` publishes your row — so friends never see the placeholder $1,000 stack that a
  relaunch used to invent. Saved buckets are re-rolled against the current hour/day on load, so
  a finished period's score cannot come back from disk. This was the #1 item in
  [FEATURE_PLAN.md](FEATURE_PLAN.md): every restart previously wiped the bankroll the whole
  friends race is scored on
- fix: the rebuy offer appears whenever the stack is below the table minimum, not only at
  exactly $0. With a bankroll that survives relaunch, a player stranded at $10 on the
  `$25 – $500` Bronze table could otherwise never bet again
- test: added `test/game_store_test.dart` — 12 tests covering the save/load round trip, missing
  and wrong-typed keys falling back to `GameState` defaults, unreadable history entries being
  dropped rather than guessed (a wrong result would silently change whether comeback dealing
  fires), history trimming keeping the newest hands, and unknown-schema and corrupted blobs
  degrading to "nothing saved" instead of throwing

### 2026-08-02
- docs: added [FEATURE_PLAN.md](FEATURE_PLAN.md) — a prioritized roadmap of 30 candidate
  features, each scored by three independent judges on player value, feasibility under the
  free-Apple-team/Firebase-free-tier constraints, and fit with the friends-race identity.
  Phased so persistence lands first (chips and stats currently reset on every launch), then
  the fake social surfaces are replaced with real ones, then the sweep-pot moments get their
  celebration

### 2026-08-01 (3)
- feat: every seat plate at the table now shows that friend's live points next to their chip
  stack, green when up and red when down, for the same period (hourly/daily) the rank strip is
  showing — tap the strip to flip both together
- feat: the betting panel is more compact (single-line bet readout, smaller chip tray and
  buttons) and gains a friends table: everyone in the race ranked by the current
  hourly/daily points, with your own row in gold

### 2026-08-01 (2)
- feat: the app is now social-first — invite friends into a live group over WhatsApp with a
  6-character code; group members appear in the friends list, leaderboard, and table seats with
  real hourly/daily points synced through Firestore after every hand
- feat: an always-visible rank strip above every screen (table included) shows your live position
  vs your friends' hourly or daily points and the next player to catch; tap flips the period
- feat: overtake alerts — a toast plus a local notification the moment a friend's hourly or daily
  score passes yours (gated by the existing leaderboard-notifications setting)
- feat: comeback dealing — when short-stacked or two losses down, the opening hand is the best of
  three candidate pairs from the real shoe, keeping sessions alive longer
- feat: Google sign-in on the onboarding screen (restores on relaunch); guests play under an
  anonymous Firebase identity so they can join groups too

### 2026-08-01
- fix: the two right-hand friend seats now line up in one straight column. The bottom-right seat
  was anchored to the right edge of the felt but collapsed toward the *left* of its slot whenever
  its plate shrank to fit, so it sat indented from the seat above it
- docs: the delivery rule now installs with `xcrun devicectl device install app` instead of
  `flutter install`. `flutter install` uninstalls the app first, and because the app is signed
  with a free personal Apple team, iOS dropped the developer-trust entry on every uninstall —
  which is why the phone showed "Untrusted Developer" after each delivery. `devicectl` upgrades
  in place, so the trust survives
- fix: a table's posted limits are now enforced instead of being decoration. The betting tray
  hides chips worth more than the table maximum (the Bronze `$25 – $500` table no longer offers a
  $1,000 chip), a chip that would take the bet over the maximum is greyed out and refused with a
  "Table maximum is $500" toast, and DEAL is disabled — with a "Table minimum" hint — until the
  bet reaches the table minimum
- test: added `test/table_limits_test.dart` covering `chipDenomsFor`, the maximum guard in
  `placeBet`, and the minimum guard in `dealRound`
- fix: the pot is only ever called a sweep pot now. The dealer pill's call-out always opens
  with "Sweep pot …" instead of switching to "Table pot …" while every seat is still in, and
  a swept hand says "Player wins the sweep pot" rather than "Player wins the pot"
  (`player_pot.wav` re-recorded in the same Samantha voice, 1.14s → 1.51s, so the drum
  flourish waits for the longer line). The now-unused `num/table_pot.wav` clip was removed
- fix: a friend seat's cards now stay the same size no matter how many it holds. A long hand
  overlaps its cards more tightly instead of shrinking them, and the card row keeps its space
  between hands so the plate no longer rides up under the dealer's cards during settlement.
- feat: the table pot is now read aloud once every opponent seat has played and the figure has
  stopped moving — "Table pot, three hundred seventy five dollars", or "Sweep pot …" when a
  seat has already forfeited its bet and the pill switches figures. Amounts are arbitrary
  multiples of the table minimum, so instead of pre-recording sentences each number word is
  its own clip in `assets/sfx/num/`; `spoken_amount.dart` picks the words and
  `SoundPlayer.playWords` joins them into one WAV in memory.
- feat: taking the sweep pot is now followed by a drum flourish (`pot_celebration.wav`) once
  the "Player wins the pot" call-out finishes — a synthesized roll, downbeat and major triad.
- refactor: the pot figure moved out of `TableCalc` into `models/table_pot.dart`, so the pill
  and the spoken call-out read the same number instead of each computing its own.
- fix: the losing call-out now says "Player lost" rather than "Player loses".
- test: added `test/spoken_amount_test.dart` covering the number-to-words reading and
  asserting every word any reachable pot amount can produce has a clip on disk — a missing
  one is silent at runtime. `test/sfx_assets_test.dart` now walks `assets/sfx/` recursively so
  the number words get the same truncation guard as everything else.
- feat: settled hands are now announced out loud. After the outcome tone the table says
  "Big win" on a blackjack, "Player wins the pot" when you take the sweep pot, and otherwise
  "Player wins" or "Player loses"; a push stays tone-only. Four new clips in `assets/sfx/`,
  and `SoundPlayer` gained a second `AudioPlayer` so the tone and the call-out play on
  separate channels instead of cutting each other off.
- test: added `test/sfx_assets_test.dart`, which reads every WAV in `assets/sfx/` and fails
  any clip that is still sounding above 10% of its peak in its final 10ms — the truncation
  that made the "Stand" line unintelligible, caught at the asset level where the app cannot
  detect it.
- docs: added a mandatory Delivery Rule to `CLAUDE.md` — every fix and every feature is now
  installed on Michael's iPhone and committed to the local git repo automatically, with the
  install result and commit subject reported back. Also recorded the project Language Rule
  (Hebrew in, English out).
- fix: a friend's seat plate no longer changes size with the number of cards in their hand. The
  card fan and the name plate shared one `FittedBox`, so a long hand (six cards plus a BUST
  badge) overflowed the seat's width, got scaled down, and left a shorter card row — which meant
  that seat's plate was scaled down less than everyone else's and rendered ~8.5% larger in both
  dimensions. The card row is now pinned to one card's height, so card count can't drive plate
  size. Measured on device: all four plates are within 1px of each other, was 40px apart.
- test: added `integration_test/table_shot_test.dart`, a driver test that walks from onboarding
  to a dealt round and holds the table still, so seat layout can be checked against real fonts
  and real device metrics instead of the widget-test fallback font.
- fix: all four friend seat plates are now exactly the same size. The far pair was drawn in a
  narrower slot (186 vs 196) and scaled to 0.9 as a perspective hint, which made two
  identically-built plates read as two different components. Both rows now use one 196-wide
  slot at full scale, and the lower row moved from y=250 to y=262 so the now-taller upper row
  still clears it.
- fix: an opponent's "Stand" call-out is now audible as an actual word. `npc_stand.wav` was
  0.21s long and ended mid-syllable at 47% of full amplitude — the clip had been truncated,
  so all that played was the front of "Sta…" plus a hard cut. Regenerated from the same
  voice (macOS `say`, Samantha) at the full 0.53s, peak-matched to `npc_bust.wav` (-6.5 dBFS)
  and given a 15ms fade-out so it decays instead of clipping.
- fix: friend seat plates now line their two rows up straight — the name and hand total share
  one text baseline, and the chip stack and bet share the next. They were previously two
  independent columns of different heights, centred against each other, so the 14px name sat
  off-line from the 17px total and the small bet label drifted away from the stack figure.

### 2026-07-31 (5)
- fix: a surrendered hand's net loss never showed up — `_settle()`'s `surrendered` branch
  updated `lossesDelta`/history but never touched `sessionNetDelta`, so the settlement
  panel's "Hand vs dealer" row read `+$0` and the Stats screen's "Net chips this session"
  stat silently over-counted, even though the player actually lost half their bet
  (confirmed live: chips went 900→950 on a $100 bet, but the panel showed no loss at all).
  `sessionNetDelta` now subtracts the other half of the bet, matching the refund
  `playerSurrender()` already pays out.
- test: extended `test/surrender_dealer_play_test.dart` to assert `chips` and
  `roundHandNet` reflect the real -$50 loss on a $100 surrender

### 2026-07-31 (4)
- fix: surrendering left the dealer's hand un-played — `_advanceHand()` only routed to
  `_playDealer()` when a hero hand had stood or busted, so a `surrendered` hand (the only
  status reachable with a single hero hand at that point) skipped it entirely. The table's
  "closest to 21" sweep pot still settles the NPC seats against `dealerVal` in `_settle()`,
  so those seats were unfairly judged against the dealer's un-played opening two cards
  instead of a completed hand. The dealer now always plays out once every hero hand is
  resolved, since the NPC seats are always live by that point.
- test: added `test/surrender_dealer_play_test.dart`, seeding a low (5-value) dealer
  opening hand and a live NPC seat, then asserting the dealer's hand reaches 17+ after
  `playerSurrender()`

### 2026-07-31 (3)
- fix: the Stats screen rendered completely blank on every launch — its "session" and
  "all time" stat-tile rows used `Row(crossAxisAlignment: CrossAxisAlignment.stretch)`
  directly inside the screen's `SingleChildScrollView`, which gives a `Row` unbounded
  height and throws `BoxConstraints forces an infinite height`, failing the whole
  screen's layout; wrapped both rows in `IntrinsicHeight` so the equal-height stat tiles
  resolve correctly
- test: added a bottom-nav smoke test (`test/widget_test.dart`) that visits Stats,
  Friends, Shop, and Settings and asserts no exception, so a screen that's never
  reached by the existing scenario-based tests can't silently break again

### 2026-07-31 (2)
- feat: NPC seats now get sound + haptic feedback when they stand or bust — a spoken
  "Stand"/"Bust" voice line (`assets/sfx/npc_stand.wav`, `assets/sfx/npc_bust.wav`, synthesized
  with macOS `say`) plus a matching haptic tap, gated by the existing sound/haptics settings
  toggles, wired into `GameNotifier._npcDecide`

### 2026-07-31
- fix: the result panel no longer clips the dealer's total — the showdown line read
  `YOU 20 · DEALER …` because the row split its width by a fixed 1:4 ratio and the share
  reserved for the mini card strip went unused; the line is now laid out first and the
  card strip shrinks into whatever is left
- test: added a `foldable-540x720` device to the layout matrix and a showdown-line check
  asserting the label is never starved of room the card strip did not use
- fix: a settled hand now always names who took the table pot — the result panel shows a
  pot-outcome row on every hand (including "No sweep pot" when no seat forfeited a bet), and
  the felt pill resolves to `YOU TAKE` / `<NAME> TAKES` / `DEALER TAKES` / `NO SWEEP` instead
  of staying on the live `TABLE POT $x`
- test: added `test/pot_outcome_test.dart` and a `settlement-no-sweep` layout scenario
  covering the pot-outcome labels and card
- docs: added the mandatory doc-update rule (`CLAUDE.md`) and rewrote this README with
  Features, Project Structure, Dependencies, Assets, and Changelog sections
- feat: added sound effects (`audioplayers` + `assets/sfx/`) and haptic feedback wired
  through `game_notifier`, with a settings toggle
