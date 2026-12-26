# Menus: what the strongest blackjack apps do, and what ours do now

Studied on 2026-12-26 from their Google Play screenshots and public gameplay videos: Blackjack by Tripledot, Blackjackist
(KamaGames), House of Blackjack, MobilityWare Blackjack, World Tournament, and the casino lobbies of Funstage. Only the
layouts and habits were taken; every picture here is our own (`tool/make_menu_art.py`, modelled and rendered in Blender).

| What they share | What we had | What we have now |
|---|---|---|
| Balance, level and settings always on screen | Balance on the home screen only | `TopBar` over every menu: level ring, XP bar, balance with a green "+", gear |
| One giant green PLAY | Gold button like all the others | Green `W.PlayButton`; green is kept for going to a table |
| Rooms as a carousel of pictures with stakes and a lock | A list of rows | `RoomCarousel`: ten rendered rooms, a neighbour showing on each side; a Tables / Events switch puts six events on the same carousel |
| Rendered icons with red badges | Line icons | 15 rendered icons, badges on what waits (missions, bonus, tournament, video) |
| A shop tab | Card backs at the bottom of Rewards | `ShopScreen`: free chips (video, bonus, invite) and card backs. Chips are never sold for money |
| Missions with thick bars and COLLECT | One long page of text rows | Rewards in three tabs: missions, season track, achievements |
| Framed popups with a ribbon, an X and a prize in rays | Flat dark cards | `Overlays.Dialog`: gold frame, crimson ribbon, X, spring-open, `W.Prize` |
| Short settings | One very long page | One page of switches, longer lists in sub-pages (`SettingsPages`) |

Rules this adds: **green** means "go to a table", **gold** means "collect / next step", **crimson** marks what is the
player's own or ready to collect. The menus themselves added no mechanic; the rooms and events that followed are in
`Core/TableCatalog.cs` and `Core/GameEvents.cs`, on an unchanged rules engine.
