# Menus redesign: progress

Branch `feat/menus` (from `feat/private-room`), worktree `../blackjack21_v2-menus`. Started 2026-12-26 02:04.

- [x] Round 1 (commit 55563d1): art, top bar, navigation, home, rewards, shop, stats, friends, settings, popups, table menu
- [x] Round 1 checks: RulesAudit passes on five phone sizes with an empty baseline, 302 EditMode tests pass
- [x] Round 2: real weight for non-Latin headlines, chips flying to the balance, daily bonus at launch, chat and toast restyled
- [ ] Round 3, branch `feat/rooms-and-modes`, worktree `../blackjack21_v2-rooms`: five rooms, five events, Tables / Events switch
  - [x] code, texts in 10 languages, tests written, README; compiles; engine-free tests pass outside Unity
  - [x] 11 new pictures rendered (`tool/make_menu_art.py -- room_duo room_club ...`)
  - [x] EditMode tests (310 pass), ScenarioShots looked at (also the home at 1080x1920 and 360x800 dp), RulesAudit passes
  - [ ] Not merged with `feat/more-games-link` (Maya, Blackjack Club, live duels, 1.8.17 (29)): the two lines split at
        bce66c7 and both rewrite the lobby and the table, so joining them is its own job
- [x] Android build (2026-12-27 01:15), played on an emulator as an offline guest: home, Events, a losing Hot Streak hand, locked rooms
- [ ] Installed on the phone (not connected; first decide about merging with `feat/more-games-link`)
