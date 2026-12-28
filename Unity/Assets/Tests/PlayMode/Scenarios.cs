using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.UI;
using UnityEngine;

namespace Blackjack.PlayTests
{
    /// <summary>One state of the app to draw: a screen, a table phase, or a dialog/sheet open on top of one.</summary>
    internal sealed class Scenario
    {
        public readonly string Name;
        public readonly string Locale;
        public readonly Func<AppState> State;
        public readonly Action<GameController, Overlays> Open;

        public Scenario(string name, Func<AppState> state, Action<GameController, Overlays> open = null, string locale = "en")
        {
            Name = name;
            State = state;
            Open = open;
            Locale = locale;
        }

        public override string ToString() => Name;
    }

    /// <summary>
    /// Every screen and state the app can show, in one place: the screenshot test draws each of them and
    /// <c>RulesAudit</c> checks each of them against the design rules on several phone sizes.
    /// </summary>
    internal static class Scenarios
    {
        private static PlayingCard C(string rank, string suit = "♠") => new PlayingCard(rank, suit);

        private static AppState Table(RoundState round, bool tutorialDone = true) => new AppState
        {
            Screen = AppScreen.Table,
            DisplayName = "Michael",
            Round = round,
            TutorialDismissed = tutorialDone,
        };

        /// <summary>A level-4 player partway through the day: one mission ready to claim, one claimed, a card back bought.</summary>
        private static MetaProgress Progress()
        {
            var day = Points.DayKeyOf(DateTime.Now);
            var target = Missions.ForDay(day)[0].Target;
            return new MetaProgress
            {
                Xp = 720, LevelPaid = 4, MissionDay = day, MissionProgress = new[] { target, 1, 0 }, MissionClaimed = new[] { false, false, false },
                Achievements = new[] { "hands10", "bj1" }, SeasonIndex = Season.IndexOf(DateTime.Now), SeasonPoints = 520, SeasonTierPaid = 3,
                OwnedBacks = new[] { "blue" }, CardBack = "blue", WeekKey = WeeklyGoal.KeyOf(DateTime.Now), WeekHands = 64,
            };
        }

        private static RoundState History() => new RoundState
        {
            Chips = 1475,
            History = new[] { RoundResult.Win, RoundResult.Loss, RoundResult.Push, RoundResult.Win, RoundResult.Win, RoundResult.Loss, RoundResult.Win, RoundResult.Loss, RoundResult.Push, RoundResult.Win },
            Stats = new StatsSummary(42, 21, 17, 4, 3, 2, 6),
            Session = new SessionSummary(9, 5, 340),
        };

        private static RoundState Betting() => new RoundState
        {
            Chips = 1250, Stake = TableCatalog.Tables[0], Bet = 125,
            NpcSeats = new[] { new NpcSeat(25), new NpcSeat(50), new NpcSeat(25), new NpcSeat(100) },
        };

        private static RoundState EmptyTable(int chips = 1250) => new RoundState
        {
            Chips = chips, Stake = TableCatalog.Tables[0],
            NpcSeats = new[] { new NpcSeat(25), new NpcSeat(25), new NpcSeat(25), new NpcSeat(25) },
        };

        private static RoundState RoomRound(string key, int chips, int bet)
        {
            var stake = TableCatalog.ByKey(key) ?? GameEvents.ByKey(key).Table;
            return new RoundState
            {
                Chips = chips, Stake = stake, Bet = bet,
                NpcSeats = Enumerable.Range(1, stake.Opponents).Select(i => new NpcSeat(stake.Min * i)).ToArray(),
            };
        }

        private static AppState EventTable(string key)
        {
            var e = GameEvents.ByKey(key);
            return Table(RoomRound(key, e.Stack, 100)) with { Meta = Progress() with { Tournament = GameEvents.Start(e, 1475) with { HandsLeft = e.Hands - 3, Wins = 2 } } };
        }

        // ---- The table states, first drawn for docs/design-concepts/the-seat ----------

        private static RoundState SeatRound(RoundPhase phase, IReadOnlyList<Hand> hands, IReadOnlyList<PlayingCard> dealer,
            IReadOnlyList<NpcSeat> seats, int chips = 900, bool holeRevealed = false, int? acting = null) => new RoundState
        {
            Chips = chips, Stake = TableCatalog.Tables[0], Bet = 100, LastBet = 100, Phase = phase,
            DealerHand = dealer, HoleRevealed = holeRevealed, Hands = hands, NpcSeats = seats, ActingSeat = acting,
        };

        private static IReadOnlyList<NpcSeat> SeatsMidRound() => new[]
        {
            new NpcSeat(50, new[] { C("10", "♣"), C("4", "♦"), C("3") }, "STAND", true),
            new NpcSeat(100, new[] { C("K", "♣"), C("6", "♥"), C("9") }, "BUST", true),
            new NpcSeat(25, new[] { C("9", "♣"), C("4", "♦") }),
            new NpcSeat(50, new[] { C("A", "♦"), C("8") }),
        };

        private static Scenario[] Seat() => new[]
        {
            new Scenario("seat_01_betting", () => Table(SeatRound(RoundPhase.Betting, new[] { Hand.Empty }, Array.Empty<PlayingCard>(),
                new[] { new NpcSeat(50), new NpcSeat(100), new NpcSeat(25), new NpcSeat(50) }, 1000))),
            new Scenario("seat_02_insurance", () => Table(SeatRound(RoundPhase.Insurance,
                new[] { new Hand(new[] { C("10"), C("9", "♦") }, 100) }, new[] { C("A"), C("5", "♥") },
                new[]
                {
                    new NpcSeat(50, new[] { C("6", "♦"), C("6", "♥") }), new NpcSeat(100, new[] { C("Q", "♣"), C("5", "♦") }),
                    new NpcSeat(25, new[] { C("10", "♥"), C("10", "♣") }), new NpcSeat(50, new[] { C("7", "♣"), C("9", "♥") }),
                }) with { InsuranceBet = 50 })),
            new Scenario("seat_03_seat_playing", () => Table(SeatRound(RoundPhase.Npcs,
                new[] { new Hand(new[] { C("8"), C("3", "♥") }, 100) }, new[] { C("6", "♦"), C("9", "♣") },
                new[]
                {
                    new NpcSeat(50, new[] { C("10", "♣"), C("4", "♦") }, "HIT"), new NpcSeat(100, new[] { C("K", "♣"), C("6", "♥") }),
                    new NpcSeat(25, new[] { C("9", "♣"), C("4", "♦") }), new NpcSeat(50, new[] { C("A", "♦"), C("8") }),
                }, acting: 0))),
            new Scenario("seat_04_your_turn", () => Table(SeatRound(RoundPhase.Playing,
                new[] { new Hand(new[] { C("8"), C("3", "♥") }, 100) }, new[] { C("6", "♦"), C("9", "♣") }, SeatsMidRound()))),
            new Scenario("seat_05_double", () => Table(SeatRound(RoundPhase.Playing,
                new[] { new Hand(new[] { C("8"), C("3", "♥"), C("K", "♦") }, 200, HandStatus.Stood, true) },
                new[] { C("6", "♦"), C("9", "♣") }, SeatsMidRound(), 800))),
            new Scenario("seat_06_split", () => Table(SeatRound(RoundPhase.Playing,
                new[] { new Hand(new[] { C("8"), C("3", "♦") }, 100), new Hand(new[] { C("8", "♥") }, 100) },
                new[] { C("5", "♣"), C("9", "♥") }, SeatsMidRound(), 800))),
            new Scenario("seat_07_dealer", () => Table(SeatRound(RoundPhase.Dealer,
                new[] { new Hand(new[] { C("8"), C("3", "♥"), C("K", "♦") }, 200, HandStatus.Stood, true) },
                new[] { C("6", "♦"), C("K", "♣") }, SeatsMidRound(), 800, true))),
            new Scenario("seat_08_result", () => Table(SeatRound(RoundPhase.Settlement,
                new[] { new Hand(new[] { C("8"), C("3", "♥"), C("K", "♦") }, 200, HandStatus.Stood, true) },
                new[] { C("6", "♦"), C("K", "♣"), C("9") }, SeatsMidRound(), 1400, true) with
            {
                Message = "You sweep the table", MessageType = MessageType.Win, SweepAmount = 200, RoundNet = 400,
                RoundStake = 200, RoundHandNet = 200,
                SweepInfo = new SweepInfo(200, 200, 400, "You", 21, true,
                    new[] { new SweepContributor("Jordan", 100, "bust"), new SweepContributor("Sam", 100, "lost") }),
            })),
            new Scenario("seat_09_blackjack", () => Table(SeatRound(RoundPhase.Npcs,
                new[] { new Hand(new[] { C("A"), C("K", "♥") }, 100, HandStatus.Blackjack) }, new[] { C("9", "♣"), C("7") },
                new[]
                {
                    new NpcSeat(50, new[] { C("Q", "♣"), C("K", "♦") }, "STAND", true), new NpcSeat(100, new[] { C("2", "♣"), C("K", "♦") }, "HIT"),
                    new NpcSeat(25, new[] { C("8", "♥"), C("9") }), new NpcSeat(50, new[] { C("5", "♥"), C("K") }),
                }, 1300, acting: 1))),
            new Scenario("seat_10_bust", () => Table(SeatRound(RoundPhase.Npcs,
                new[] { new Hand(new[] { C("10", "♣"), C("6", "♣"), C("9", "♦") }, 100, HandStatus.Busted) }, new[] { C("10", "♥"), C("7") },
                new[]
                {
                    new NpcSeat(50, new[] { C("Q", "♣"), C("4", "♦"), C("8") }, "BUST", true), new NpcSeat(100, new[] { C("10"), C("10", "♦") }, "STAND", true),
                    new NpcSeat(25, new[] { C("9", "♥"), C("5") }, "HIT"), new NpcSeat(50, new[] { C("K", "♦"), C("8", "♣") }),
                }, 1450, acting: 2))),
            // Six dealer cards and the widest box label ("26 · bust"): the row must leave the box room on the felt.
            new Scenario("seat_11_dealer_long_bust", () => Table(SeatRound(RoundPhase.Dealer,
                new[] { new Hand(new[] { C("4", "♣"), C("3", "♣"), C("Q", "♥") }, 100, HandStatus.Stood) },
                new[] { C("5"), C("A", "♦"), C("8"), C("A"), C("A"), C("10") }, SeatsMidRound(), 1000, true))),
        };

        // ---- every other screen, dialog and sheet -------------------------------------------------------

        private static Scenario[] Screens() => new[]
        {
            new Scenario("onboarding", () => new AppState { Screen = AppScreen.Onboarding }),
            new Scenario("onboarding_returning", () => new AppState { Screen = AppScreen.Lobby },
                (g, o) => OnboardingScreen.ShowReportsChoice(o, g)),
            new Scenario("rtl_ar_onboarding", () => new AppState { Screen = AppScreen.Onboarding }, null, "ar"),
            new Scenario("accept_terms", () => new AppState { Screen = AppScreen.Onboarding },
                (g, o) => o.Page((safe, close) => AcceptScreen.Build(safe, g, close))),
            new Scenario("lobby_bonus_ready", () => new AppState { Screen = AppScreen.Lobby, DisplayName = "Michael", Round = History() }),
            new Scenario("lobby_claimed_friends", () => new AppState
            {
                Screen = AppScreen.Lobby, DisplayName = "Michael", Round = History(), FriendsAreLive = true,
                Friends = new[]
                {
                    new Friend("u1", "Maya T.", 2000, true, 120, 20, TableKey: "bronze"),
                    new Friend("u2", "Sam R.", 900, true, -30, 5, TableKey: "bronze"),
                    new Friend("u3", "Priya N.", 3000, true, 500, 80, TableKey: "vip"),
                },
                LastDailyBonusClaimAt = DateTime.Now.AddHours(-3), DailyBonusStreakDay = 3,
            }),
            // A high level, a long name and a stack in the millions: the bar over the menus at its fullest.
            new Scenario("lobby_veteran", () => new AppState
            {
                Screen = AppScreen.Lobby, DisplayName = "Alexandria M.", Round = History() with { Chips = 1284500 }, Meta = Progress() with { Xp = 48000 },
                LastDailyBonusClaimAt = DateTime.Now.AddHours(-3), DailyBonusStreakDay = 6,
            }, (g, o) => { ((Blackjack.Game.Services.NullAds)g.Services.Ads).RewardedReady = true; g.Force(g.State with { }); }),
            new Scenario("stats_recent", () => new AppState { Screen = AppScreen.Stats, Round = History(), StatsTab = StatsTab.Recent }),
            new Scenario("stats_alltime", () => new AppState { Screen = AppScreen.Stats, Round = History(), StatsTab = StatsTab.AllTime }),
            new Scenario("friends_empty", () => new AppState { Screen = AppScreen.Friends, Round = History() }),
            new Scenario("friends_live", () => new AppState
            {
                Screen = AppScreen.Friends, Round = History(), FriendsAreLive = true, GroupCode = "K7Q2XM",
                Friends = new[] { new Friend("u1", "Maya T.", 2000, true, 120, 20), new Friend("u2", "Sam R.", 900, false, -30, 5) },
                LeaderboardPeriod = LeaderboardPeriod.Daily, HeroDailyPoints = 75, HeroDayKey = Points.DayKeyOf(DateTime.Now),
            }),
            new Scenario("rewards", () => new AppState { Screen = AppScreen.Rewards, Round = History(), Meta = Progress() }),
            new Scenario("rewards_middle", () => new AppState { Screen = AppScreen.Rewards, Round = History(), Meta = Progress() }, (g, o) => ScrollToEnd.Start(0.5f)),
            new Scenario("rewards_bottom", () => new AppState { Screen = AppScreen.Rewards, Round = History(), Meta = Progress() }, (g, o) => ScrollToEnd.Start()),
            new Scenario("rewards_season", () => new AppState { Screen = AppScreen.Rewards, RewardsTab = RewardsTab.Season, Round = History(), Meta = Progress() }),
            new Scenario("rewards_season_bottom", () => new AppState { Screen = AppScreen.Rewards, RewardsTab = RewardsTab.Season, Round = History(), Meta = Progress() }, (g, o) => ScrollToEnd.Start()),
            new Scenario("rewards_achievements", () => new AppState { Screen = AppScreen.Rewards, RewardsTab = RewardsTab.Achievements, Round = History(), Meta = Progress() }),
            new Scenario("rewards_achievements_bottom", () => new AppState { Screen = AppScreen.Rewards, RewardsTab = RewardsTab.Achievements, Round = History(), Meta = Progress() }, (g, o) => ScrollToEnd.Start()),
            new Scenario("shop", () => new AppState { Screen = AppScreen.Shop, Round = History(), Meta = Progress() }),
            new Scenario("shop_video_ready", () => new AppState { Screen = AppScreen.Shop, Round = History(), Meta = Progress(), LastDailyBonusClaimAt = DateTime.Now.AddHours(-3) },
                (g, o) => { ((Blackjack.Game.Services.NullAds)g.Services.Ads).RewardedReady = true; g.Force(g.State with { }); }),
            new Scenario("shop_bottom", () => new AppState { Screen = AppScreen.Shop, Round = History(), Meta = Progress() }, (g, o) => ScrollToEnd.Start()),
            new Scenario("settings", () => new AppState { Screen = AppScreen.Settings, Round = History() }),
            // The rules hold below the fold too: the audit only reads what is on screen, so scroll there.
            new Scenario("settings_bottom", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => ScrollToEnd.Start()),
            new Scenario("settings_middle", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => ScrollToEnd.Start(0.45f)),
            new Scenario("settings_signedin", () => new AppState
                { Screen = AppScreen.Settings, Round = History(), SignedIn = true, DisplayName = "Michael Orlov", SoundOn = false }),

            new Scenario("settings_language", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => SettingsPages.Language(g, o)),
            new Scenario("settings_notifications", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => SettingsPages.Notifications(g, o)),
            new Scenario("settings_privacy", () => new AppState { Screen = AppScreen.Settings, Round = History(), HeroUid = "k3Jd92mXqLw8TtB1" }, (g, o) => SettingsPages.Privacy(g, o)),
            new Scenario("settings_about", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => SettingsPages.About(o)),

            new Scenario("table_betting", () => Table(Betting())),
            new Scenario("table_betting_coach", () => Table(Betting(), tutorialDone: false)),
            new Scenario("table_playing", () => Table(Betting() with
            {
                Chips = 1050, Bet = 100, Phase = RoundPhase.Playing,
                DealerHand = new[] { C("6", "♦"), C("K", "♣") },
                Hands = new[] { new Hand(new[] { C("A", "♥"), C("7") }, 100) },
                NpcSeats = new[]
                {
                    new NpcSeat(25, new[] { C("10"), C("9", "♦") }, "STAND", true),
                    new NpcSeat(50, new[] { C("10"), C("9", "♥"), C("5", "♣") }, "BUST", true),
                    new NpcSeat(25, new[] { C("8"), C("9", "♥") }, "STAND", true),
                    new NpcSeat(100, new[] { C("K", "♦"), C("Q") }, "STAND", true),
                },
            })),
            new Scenario("table_playing_coach", () => Table(Betting() with
            {
                Chips = 1050, Bet = 100, Phase = RoundPhase.Playing,
                DealerHand = new[] { C("6", "♦"), C("K", "♣") },
                Hands = new[] { new Hand(new[] { C("10", "♥"), C("6") }, 100) },
            }, tutorialDone: false)),
            new Scenario("table_settlement", () => Table(Betting() with
            {
                Chips = 1475, Bet = 100, Phase = RoundPhase.Settlement, HoleRevealed = true,
                DealerHand = new[] { C("10", "♦"), C("7", "♣") },
                Hands = new[] { new Hand(new[] { C("K"), C("Q", "♥") }, 100, HandStatus.Stood) },
                NpcSeats = new[]
                {
                    new NpcSeat(25, new[] { C("10"), C("9", "♦") }, "STAND", true),
                    new NpcSeat(50, new[] { C("10"), C("9", "♥"), C("5", "♣") }, "BUST", true),
                    new NpcSeat(25, new[] { C("8"), C("9", "♥") }, "STAND", true),
                    new NpcSeat(100, new[] { C("10", "♦"), C("6") }, "STAND", true),
                },
                Message = "You sweep the table", MessageType = MessageType.Win, SweepAmount = 150, RoundNet = 250,
                RoundStake = 100, RoundHandNet = 100,
                SweepInfo = new SweepInfo(150, 100, 250, "You", 20, true, new[]
                {
                    new SweepContributor("Jordan", 50, "bust"), new SweepContributor("Priya", 100, "lost"),
                }),
            })),
            new Scenario("table_settlement_coach", () => Table(Betting() with
            {
                Chips = 1062, Bet = 25, Phase = RoundPhase.Settlement, HoleRevealed = true,
                DealerHand = new[] { C("10", "♦"), C("A", "♣") },
                Hands = new[] { new Hand(new[] { C("10"), C("8", "♥") }, 25, HandStatus.Stood) },
                NpcSeats = new[]
                {
                    new NpcSeat(25, new[] { C("10"), C("9", "♦") }, "STAND", true),
                    new NpcSeat(50, new[] { C("10"), C("9", "♥"), C("5", "♣") }, "BUST", true),
                    new NpcSeat(25, new[] { C("8"), C("9", "♥") }, "STAND", true),
                    new NpcSeat(100, new[] { C("K", "♦"), C("Q") }, "STAND", true),
                },
                Message = "Dealer wins", MessageType = MessageType.Lose, SweepAmount = 0, RoundNet = -25,
                RoundStake = 25, RoundHandNet = -25,
            }, tutorialDone: false) with { TutorialRoundsSeen = 1 }),
            new Scenario("table_chat", () => Table(EmptyTable()) with
            {
                TableChatOpen = true,
                ChatMessages = new[] { new ChatMessage("Maya T.", "Nice hand!", 1), new ChatMessage("You", "GG", 2) },
            }),
            new Scenario("table_menu", () => Table(EmptyTable()) with { TableMenuOpen = true }),
            new Scenario("table_toast", () => Table(Betting()) with { Toast = "Table maximum is $500" }),

            new Scenario("dialog_daily_bonus",
                () => new AppState { Screen = AppScreen.Lobby, Round = History(), DailyBonusStreakDay = 3, LastDailyBonusClaimAt = DateTime.Now.AddHours(-30) },
                (g, o) => DailyBonusDialog.Show(g, o)),
            new Scenario("dialog_daily_bonus_claimed",
                () => new AppState { Screen = AppScreen.Lobby, Round = History(), DailyBonusStreakDay = 6, LastDailyBonusClaimAt = DateTime.Now.AddHours(-3) },
                (g, o) => DailyBonusDialog.Show(g, o)),
            new Scenario("dialog_tournament", () => new AppState { Screen = AppScreen.Lobby, Round = History(), Meta = Progress() }, (g, o) => EventDialog.Show(g, o, GameEvents.ByKey("tournament"))),
            new Scenario("dialog_event_duel", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, Round = History(), Meta = Progress() }, (g, o) => EventDialog.Show(g, o, GameEvents.ByKey("duel"))),
            new Scenario("dialog_event_double", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, Round = History(), Meta = Progress() }, (g, o) => EventDialog.Show(g, o, GameEvents.ByKey("double"))),
            new Scenario("dialog_event_streak", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, Round = History(), Meta = Progress() }, (g, o) => EventDialog.Show(g, o, GameEvents.ByKey("streak"))),
            new Scenario("de_dialog_event_streak", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, Round = History(), Meta = Progress() }, (g, o) => EventDialog.Show(g, o, GameEvents.ByKey("streak")), "de"),
            new Scenario("dialog_tournament_result", () => new AppState { Screen = AppScreen.Lobby, Round = History() }, (g, o) => EventResultDialog.Show(o, new EventResult(GameEvents.ByKey("tournament"), 1, 2000, 6))),
            new Scenario("dialog_event_missed", () => new AppState { Screen = AppScreen.Lobby, Round = History() }, (g, o) => EventResultDialog.Show(o, new EventResult(GameEvents.ByKey("double"), 2, 0, 3))),
            new Scenario("dialog_streak_result", () => new AppState { Screen = AppScreen.Lobby, Round = History() }, (g, o) => EventResultDialog.Show(o, new EventResult(GameEvents.ByKey("streak"), 2, 500, 3))),
            // The rooms and the event cards past the first one on the carousel, and the cloths and trays that came with them.
            new Scenario("lobby_events", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, DisplayName = "Michael", Round = History(), Meta = Progress() }),
            new Scenario("lobby_event_running", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, DisplayName = "Michael", Round = History(), Meta = Progress() with { Tournament = GameEvents.Start(GameEvents.ByKey("double"), 1475) } }),
            new Scenario("rtl_ar_lobby_events", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, DisplayName = "Michael", Round = History(), Meta = Progress() }, null, "ar"),
            new Scenario("de_lobby_events", () => new AppState { Screen = AppScreen.Lobby, LobbyTab = LobbyTab.Events, DisplayName = "Michael", Round = History(), Meta = Progress() }, null, "de"),
            new Scenario("table_duo", () => Table(RoomRound("duo", 1250, 100))),
            new Scenario("table_club", () => Table(RoomRound("club", 9000, 750))),
            new Scenario("table_gold", () => Table(RoomRound("gold", 64000, 6500))),
            new Scenario("table_diamond", () => Table(RoomRound("diamond", 180000, 17500))),
            new Scenario("table_highhand", () => Table(RoomRound("highhand", 1250, 100))),
            new Scenario("table_showdown", () => Table(RoomRound("showdown", 12500, 1000))),
            new Scenario("table_penthouse", () => Table(RoomRound("penthouse", 640000, 50000))),
            new Scenario("table_gold_short", () => Table(RoomRound("gold", 400, 0))),
            new Scenario("table_event_place", () => EventTable("sprint")),
            new Scenario("table_event_target", () => EventTable("double")),
            new Scenario("table_event_streak", () => EventTable("streak")),
            new Scenario("ru_table_event_place", () => EventTable("grand"), null, "ru"),
            new Scenario("sheet_rewarded_offer", () => Table(EmptyTable(12)), (g, o) => RewardedOfferSheet.Show(g, o)),
            new Scenario("dialog_confirm_sign_out",
                () => new AppState { Screen = AppScreen.Settings, Round = History(), SignedIn = true, DisplayName = "Michael Orlov" },
                (g, o) => ConfirmDialog.Show(o, Loc.T("signOutConfirmTitle"), Loc.T("signOutConfirmMessage"), Loc.T("signOut"), () => { }, null, true)),
            new Scenario("sheet_out_of_chips",
                () => Table(EmptyTable(12)) with { LastRebuyAt = DateTime.Now.AddHours(-1) },
                (g, o) => OutOfChipsSheet.Show(g, o)),
            // A video rebuy and the independent free rebuy can both be ready.
            new Scenario("table_out_of_chips_video",
                () => Table(EmptyTable(12)),
                (g, o) => { ((Blackjack.Game.Services.NullAds)g.Services.Ads).RewardedReady = true; g.Force(g.State with { }); }),
            new Scenario("sheet_out_of_chips_video",
                () => Table(EmptyTable(12)),
                (g, o) => { ((Blackjack.Game.Services.NullAds)g.Services.Ads).RewardedReady = true; OutOfChipsSheet.Show(g, o); }),
            new Scenario("sheet_out_of_chips_video_only",
                () => Table(EmptyTable(0)) with { LastRebuyAt = DateTime.Now.AddHours(-1) },
                (g, o) => { ((Blackjack.Game.Services.NullAds)g.Services.Ads).RewardedReady = true; RewardedOfferSheet.Show(g, o); }),
            new Scenario("sheet_how_to_play", () => new AppState { Screen = AppScreen.Settings, Round = History() },
                (g, o) => HowToPlaySheet.Show(o)),
            new Scenario("page_terms", () => new AppState { Screen = AppScreen.Onboarding },
                (g, o) => LegalPage.Show(o, LegalContent.Terms)),
        };

        private static Scenario[] RightToLeft() => new[]
        {
            // The table keeps casino order in every language (first base on the right); text and panels mirror.
            new Scenario("rtl_ar_seat_your_turn", () => Seat()[3].State(), null, "ar"),
            new Scenario("rtl_ar_seat_result", () => Seat()[7].State(), null, "ar"),
            new Scenario("rtl_ar_seat_split", () => Seat()[5].State(), null, "ar"),
            new Scenario("rtl_ar_seat_waiting", () => Seat()[8].State(), null, "ar"),
            new Scenario("rtl_ar_lobby", () => new AppState { Screen = AppScreen.Lobby, DisplayName = "Michael", Round = History() }, null, "ar"),
            new Scenario("rtl_ar_table", () => Table(Betting()), null, "ar"),
            // The longest words of the languages, on the two busiest pages.
            new Scenario("de_lobby", () => new AppState { Screen = AppScreen.Lobby, DisplayName = "Michael", Round = History(), Meta = Progress() }, null, "de"),
            new Scenario("ru_lobby", () => new AppState { Screen = AppScreen.Lobby, DisplayName = "Michael", Round = History() }, null, "ru"),
            new Scenario("ru_rewards", () => new AppState { Screen = AppScreen.Rewards, Round = History(), Meta = Progress() }, null, "ru"),
            new Scenario("rtl_ar_rewards", () => new AppState { Screen = AppScreen.Rewards, Round = History(), Meta = Progress() }, null, "ar"),
            new Scenario("rtl_ar_shop", () => new AppState { Screen = AppScreen.Shop, Round = History(), Meta = Progress() }, null, "ar"),
            new Scenario("rtl_ar_daily_bonus", () => new AppState { Screen = AppScreen.Lobby, Round = History() }, (g, o) => DailyBonusDialog.Show(g, o), "ar"),
            new Scenario("rtl_ar_settings", () => new AppState { Screen = AppScreen.Settings, Round = History() }, null, "ar"),
            new Scenario("rtl_ar_accept_terms", () => new AppState { Screen = AppScreen.Onboarding },
                (g, o) => o.Page((safe, close) => AcceptScreen.Build(safe, g, close)), "ar"),
            new Scenario("rtl_ar_howto", () => new AppState { Screen = AppScreen.Settings, Round = History() }, (g, o) => HowToPlaySheet.Show(o), "ar"),
        };

        public static IReadOnlyList<Scenario> All
        {
            get
            {
                var all = new List<Scenario>();
                all.AddRange(Seat());
                all.AddRange(Screens());
                all.AddRange(RightToLeft());
                // BJ_SCENARIO=seat_ narrows a run to the scenarios whose name contains it.
                var only = Environment.GetEnvironmentVariable("BJ_SCENARIO");
                return string.IsNullOrEmpty(only) ? all : all.FindAll(s => s.Name.Contains(only));
            }
        }
    }

    /// <summary>Scrolls every scroll view on screen to a point (0 = the bottom) once the layout has settled.</summary>
    internal sealed class ScrollToEnd : MonoBehaviour
    {
        private float _position;
        private int _frames;

        public static void Start(float position = 0f)
        {
            var go = new GameObject("ScrollToEnd");
            go.AddComponent<ScrollToEnd>()._position = position;
        }

        private void LateUpdate()
        {
            foreach (var scroll in FindObjectsByType<UnityEngine.UI.ScrollRect>(FindObjectsSortMode.None))
            {
                scroll.verticalNormalizedPosition = _position;
                scroll.velocity = Vector2.zero;
            }
            if (++_frames > 10) Destroy(gameObject);
        }
    }

    /// <summary>A scenario drawn on a stage of its own: the controller, the whole UI, and any dialog it opens.</summary>
    internal sealed class ScenarioRun
    {
        public Shots.Stage Stage { get; private set; }
        public GameController Controller { get; private set; }

        private static Overlays OverlaysOf(AppRoot app) =>
            (Overlays)typeof(AppRoot).GetField("_overlays", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(app);

        public static ScenarioRun Start(Scenario scenario, int width = Shots.Width, int height = Shots.Height, float density = 0f)
        {
            // The language is chosen before the UI exists, so nothing is built twice.
            Loc.Use(scenario.Locale);
            var run = new ScenarioRun { Stage = Shots.Create(width, height, density) };
            var go = new GameObject("Controller");
            run.Controller = go.AddComponent<GameController>();
            run.Controller.Init(new GameServices { Social = new Blackjack.Game.Services.NullSocial { ShowOnline = true } }, null, new System.Random(1), boot: false);
            var app = AppRoot.Attach(run.Stage.Root, run.Controller);
            run.Controller.Force(scenario.State());
            scenario.Open?.Invoke(run.Controller, OverlaysOf(app));
            return run;
        }

        public IEnumerator Settle() => Shots.Settle();

        public void Stop()
        {
            UnityEngine.Object.Destroy(Controller.gameObject);
            Shots.Destroy(Stage);
            Loc.Use("en");
        }
    }
}
