using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The controls under the felt, one panel per phase: the chip row while betting, the insurance offer,
    /// the hero's moves with the turn clock, the turn order and quick chat while others play, and the result
    /// sheet. Each is rebuilt only when what it shows changes.
    /// </summary>
    public sealed class TablePanels
    {
        private const float DebounceSeconds = 0.25f;
        private const float ChipSize = 52f;
        private const float AllInWidth = 88f;
        private const int QuickReactions = 2;

        private static readonly Color InfoFill = Theme.Panel;
        private static readonly Color InfoBorder = Color.white.WithAlpha(0.08f);
        private static readonly Color ChipBorder = Theme.TextPrimary.WithAlpha(0.45f);

        private readonly GameController _g;
        private readonly Overlays _overlays;
        private readonly Dyn _dyn;
        private float _lastAction = -10f;

        public TablePanels(GameController g, Overlays overlays, RectTransform host)
        {
            _g = g;
            _overlays = overlays;
            _dyn = new Dyn(host);
        }

        public void Refresh(AppState s)
        {
            var r = s.Round;
            switch (r.Phase)
            {
                case RoundPhase.Betting: _dyn.Update(BettingSignature(s, _g), h => Betting(h, s)); break;
                case RoundPhase.Insurance: _dyn.Update($"ins{r.InsuranceBet}|{Loc.Code}", h => Insurance(h, s)); break;
                case RoundPhase.Playing: _dyn.Update(PlayingSignature(s), h => Playing(h, s)); break;
                case RoundPhase.Npcs:
                case RoundPhase.NpcsAfter:
                case RoundPhase.Dealer: _dyn.Update(WaitingSignature(s), h => Waiting(h, s)); break;
                case RoundPhase.Settlement: _dyn.Update(SettlementSignature(s), h => Settlement(h, s)); break;
            }
        }

        private Action Debounced(Action a) => () =>
        {
            if (Time.unscaledTime - _lastAction < DebounceSeconds) return;
            _lastAction = Time.unscaledTime;
            a();
        };

        private static string Money(int amount) => "$" + TableCatalog.FormatChips(amount);

        private static RectTransform Column(RectTransform host, string name) =>
            Ui.VStack(host, Theme.Sm, null, TextAnchor.UpperCenter, true, name);

        private static RectTransform Pair(RectTransform parent, float gap = Theme.Md) =>
            Ui.HStack(parent, gap, null, TextAnchor.MiddleCenter, true, "Buttons");

        // ---- betting --------------------------------------------------------------------------------

        private static bool Coached(AppState s) => !s.TutorialDismissed && s.TutorialRoundsSeen < Tutorial.Rounds;

        private static string BettingSignature(AppState s, GameController g)
        {
            var r = s.Round;
            var rebuyReady = Core.Rebuy.IsReady(s.LastRebuyAt, DateTime.Now);
            // Only when short does the video decide the button; a video finishing its load must redraw it then.
            var video = r.Chips < (r.Stake?.Min ?? TableCatalog.StartingChips) && g.RewardedOfferAvailable;
            var t = s.Meta.Tournament;
            return $"bet{Coached(s)}|{r.Side}|{r.Bet}|{r.Chips}|{r.Stake?.Key}|{r.LastBet}|{s.FriendsAreLive}|{rebuyReady}|{video}|{s.Meta.SideBetsOn}"
                   + $"|{t?.HandsLeft}|{(t == null ? "" : string.Join(",", t.BotStacks))}|{Loc.Code}";
        }

        /// <summary>The last stake can go on again: there is one, the stack covers it, and it is inside this table's limits.</summary>
        private static bool CanRebet(RoundState r) =>
            r.LastBet > 0 && r.LastBet <= r.Chips - r.SideCost && r.LastBet >= (r.Stake?.Min ?? 0) && (r.Stake?.Max == null || r.LastBet <= r.Stake.Max);

        private void Betting(RectTransform host, AppState s)
        {
            var r = s.Round;
            var stake = r.Stake;
            var tableMin = stake?.Min ?? 0;
            int? tableMax = stake?.Max;
            var belowMin = r.Bet < tableMin;
            var dealDisabled = !(r.Bet > 0 && r.Bet <= (r.Chips - r.SideCost)) || belowMin;
            var canAllIn = (r.Chips - r.SideCost) >= tableMin && r.Bet < (r.Chips - r.SideCost) && (tableMax == null || r.Bet < tableMax);
            var canRebet = r.Bet == 0 && CanRebet(r);

            var col = Column(host, "Betting");
            var line = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleLeft, false, "BetLine");
            Ui.Text(line, Loc.T("gameBet"), Type.Body, Theme.TextMuted, TextAlignmentOptions.Left, false);
            Ui.Text(line, Money(r.Bet), Type.Numeral(26), Theme.TextPrimary, TextAlignmentOptions.Left, false);
            var hint = Ui.Text(line, belowMin ? Loc.T("gameMinimum", ("amount", Money(tableMin))) : "", Type.Numeral(Type.Floor, bold: false),
                Theme.TextMuted, TextAlignmentOptions.Left, false);
            hint.rectTransform.FlexW();
            W.OutlineChip(line, Loc.T("gameAllIn"), _g.BetAllIn, ChipBorder, Color.clear, Theme.TextPrimary, 14, FontKind.Bold,
                AllInWidth, canAllIn);

            var chips = Ui.HStack(col, 0, null, TextAnchor.MiddleCenter, true, "Chips");
            foreach (var d in TableCatalog.ChipDenomsFor(stake))
            {
                var disabled = r.Bet + d > (r.Chips - r.SideCost) || (tableMax != null && r.Bet + d > tableMax);
                var amount = d;
                Ui.Spacer(chips, 0, 1);
                W.ChipButton(chips, d, Theme.ChipColor(d), disabled, () => _g.PlaceBet(amount), ChipSize);
            }
            Ui.Spacer(chips, 0, 1);

            // The first coached hands keep to the bet and the deal, which leaves the felt its room.
            var coached = Coached(s);
            if (!coached || s.Meta.SideBetsOn) SideBetSwitch(col, s);

            var buttons = Pair(col);
            W.SeatButton(buttons, Loc.T("gameClear"), null, W.Finish.Wood, _g.ClearBet).FlexW();
            var deal = canRebet
                ? W.SeatButton(buttons, Loc.T("gameRebet", ("amount", Money(r.LastBet))), null, W.Finish.Gold, _g.RebetAndDeal)
                : W.SeatButton(buttons, Loc.T("gameDeal"), null, W.Finish.Gold, _g.DealRound, !dealDisabled);
            deal.FlexW();

            // In an event its standing takes the practice line's place, so the felt keeps its room.
            if (s.Meta.Tournament is { } run) EventStanding(col, run, r.Chips);
            // Practice bots fill the empty seats; say so once, quietly.
            else if (!coached && !s.FriendsAreLive && TableCatalog.OpponentsFor(stake?.Key) > 0)
            {
                var wrap = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, false, "Practice");
                Ui.Text(wrap, Loc.T("gamePracticeBots"), Type.BodySm, Theme.TextMuted, TextAlignmentOptions.Center, false);
                if (_g.OnlineFeatures) W.TextLink(wrap, Loc.T("gameInvite"), _g.ShareInviteWhatsApp, Theme.Gold, 15);
            }

            // Below the table minimum the rebuy must appear before the stack hits zero.
            if (r.Chips >= (stake?.Min ?? TableCatalog.StartingChips)) return;
            // A video or a rebuy cannot buy a seat here, but the stack may still be good for another room.
            if (TableCatalog.IsHighLimit(stake) && r.Chips >= TableCatalog.Tables[0].Min)
            {
                W.SeatButton(col, Loc.T("chooseTable"), null, W.Finish.Gold, _g.ExitTable, true, W.SeatButtonShort);
                return;
            }
            var ready = Core.Rebuy.IsReady(s.LastRebuyAt, DateTime.Now);
            if (_g.NeedsTableRebuy && _g.RewardedOfferAvailable)
            {
                W.SeatButton(col, RewardedOfferSheet.RebuyAction, null, W.Finish.Gold, _g.WatchAdForRebuy, true, W.SeatButtonShort);
                if (ready) W.TextLink(col, RewardedOfferSheet.FreeAction, _g.Rebuy, Theme.Gold, 15);
                return;
            }
            W.SeatButton(col, ready ? RewardedOfferSheet.FreeAction : Loc.T("gameChipOptions"), null, W.Finish.Gold,
                ready ? (Action)_g.Rebuy : () => OutOfChipsSheet.Show(_g, _overlays), true, W.SeatButtonShort);
            if (ready) W.TextLink(col, Loc.T("gameChipOptions"), () => OutOfChipsSheet.Show(_g, _overlays), Theme.Gold, 15);
        }

        /// <summary>Perfect Pairs and 21+3 together, each at the table minimum, settled on the deal. Off until the player turns it on.</summary>
        private void SideBetSwitch(RectTransform col, AppState s)
        {
            var on = s.Meta.SideBetsOn;
            var label = on ? Loc.T("sideBetsOn", ("amount", Money(_g.SideBetStake))) : Loc.T("sideBetsOff");
            W.OutlineChip(col, label, _g.ToggleSideBets, on ? Theme.Gold : ChipBorder, on ? Theme.Gold.WithAlpha(0.14f) : Color.white.WithAlpha(0.06f),
                on ? Theme.Gold : Theme.TextPrimary, 14, FontKind.Bold);
        }

        /// <summary>How the event stands: the hand it is on with the place or the target, or the wins in a row so far.</summary>
        private static void EventStanding(RectTransform col, TournamentRun run, int stack)
        {
            var e = GameEvents.ByKey(run.EventKey);
            if (e == null) return;
            var (hand, hands) = (("hand", (object)(e.Hands - run.HandsLeft + 1)), ("hands", (object)e.Hands));
            var line = e.Goal switch
            {
                EventGoal.WinStreak => Loc.T("eventStatusStreak", ("wins", run.Wins), ("target", e.Target)),
                EventGoal.ReachTarget => Loc.T("eventStatusTarget", hand, hands, ("target", TableCatalog.FormatChips(e.Target))),
                _ => Loc.T("eventStatusPlace", hand, hands, ("place", Tournament.Place(stack, run.BotStacks))),
            };
            Ui.Text(col, line, Type.Body, Theme.Gold, TextAlignmentOptions.Center);
        }

        // ---- insurance ------------------------------------------------------------------------------

        private void Insurance(RectTransform host, AppState s)
        {
            var col = Column(host, "Insurance");
            var info = Ui.Card(col, InfoFill, Theme.RadiusMd, InfoBorder, 1, Ui.Pad(Theme.Md, Theme.Sm), Theme.Xs, true, "Offer");
            Ui.Text(info, Loc.T("gameInsuranceOffer", ("amount", Money(s.Round.InsuranceBet))), Type.Body, Theme.TextPrimary);
            // Declining carries the primary weight and insuring is the considered opt-in: insurance is a losing bet.
            var buttons = Pair(col);
            W.SeatButton(buttons, Loc.T("gameInsure"), Money(s.Round.InsuranceBet), W.Finish.Wood, _g.TakeInsurance, s.Round.Chips >= s.Round.InsuranceBet).FlexW();
            W.SeatButton(buttons, Loc.T("gameNoThanks"), null, W.Finish.Gold, _g.DeclineInsurance).FlexW();
        }

        // ---- playing --------------------------------------------------------------------------------

        private static string PlayingSignature(AppState s)
        {
            var r = s.Round;
            return $"play{RoundEngine.CanDouble(r)}{RoundEngine.CanSplit(r)}{RoundEngine.CanSurrender(r)}|{r.ActiveHandIndex}|{r.Hands.Count}"
                   + $"|{r.ActiveHand.Bet}|{r.ActiveHand.Doubled}|{r.ActiveHand.Cards.Count}|{s.Club.Coach}|{Loc.Code}";
        }

        private void Playing(RectTransform host, AppState s)
        {
            var r = s.Round;
            var hand = r.ActiveHand;
            var split = r.Hands.Count > 1;
            var col = Column(host, "Playing");
            var label = hand.Doubled
                ? Loc.T("turnDoubled", ("total", BlackjackRules.HandValue(hand.Cards)))
                : split ? Loc.T("turnHandOf", ("hand", r.ActiveHandIndex + 1), ("total", r.Hands.Count)) : Loc.T("gameYourTurn");
            if (s.Club.Coach) label = Loc.T("clubCoach") + " · " + ClubPage.Move(ClubGames.Suggest(r));
            var turn = TurnTimerView.Build(col, _g, label, hand.Doubled ? Loc.T("turnStandsAutomatically") : "");
            // Basic strategy on request, at the end of the turn row so it costs the felt no extra row. It names a move, never makes one.
            W.OutlineChip(turn.transform, Loc.T("hintButton"), _g.ShowHint, ChipBorder, Color.white.WithAlpha(0.06f), Theme.TextPrimary, 14, FontKind.Bold);

            var moves = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, true, "Moves");
            var bet = Money(hand.Bet);
            var canDouble = RoundEngine.CanDouble(r);
            var canSplit = RoundEngine.CanSplit(r);
            var canSurrender = RoundEngine.CanSurrender(r);
            W.SeatButton(moves, Loc.T("gameDouble"), Loc.T("actionAdd", ("amount", bet)), W.Finish.Wood, Debounced(_g.PlayerDouble),
                canDouble, W.SeatButtonShort).FlexW(1.2f);
            W.SeatButton(moves, Loc.T("gameSplit"),
                canSplit ? Loc.T("actionAdd", ("amount", bet)) : split ? Loc.T("actionOnceOnly") : Loc.T("actionPairsOnly"),
                W.Finish.Wood, Debounced(_g.PlayerSplit), canSplit, W.SeatButtonShort).FlexW(1f);
            W.SeatButton(moves, Loc.T("gameSurrender"),
                canSurrender ? Loc.T("actionKeep", ("amount", Money(hand.Bet / 2))) : split ? Loc.T("actionNotAfterSplit") : Loc.T("actionTwoCardsOnly"),
                W.Finish.Loss, Debounced(_g.PlayerSurrender), canSurrender, W.SeatButtonShort).FlexW(1f);

            // Equal halves, deliberately: neither move is right for every hand, so neither gets extra weight.
            var buttons = Pair(col);
            W.SeatButton(buttons, Loc.T("gameStand"), null, W.Finish.Light, Debounced(_g.PlayerStand)).FlexW();
            W.SeatButton(buttons, Loc.T("gameHit"), null, W.Finish.Gold, Debounced(_g.PlayerHit)).FlexW();
        }

        // ---- waiting --------------------------------------------------------------------------------

        private static string StandingsSignature(AppState s) =>
            s.FriendsAreLive ? string.Join(",", s.Friends.Select(f => f.Id + f.HourlyScore)) + s.HeroHourlyPoints : "";

        private static string WaitingSignature(AppState s)
        {
            var r = s.Round;
            var seats = string.Join(",", r.NpcSeats.Select(n => n.Done ? "d" : "-"));
            var dealer = r.Phase == RoundPhase.Dealer ? TableCalc.DealerTotalLabel(r) : "";
            return $"wait{r.Phase}|{r.ActingSeat}|{seats}|{dealer}|{StandingsSignature(s)}|{Loc.Code}";
        }

        private static string ActingName(AppState s)
        {
            var seats = Roster.TableSeats(s.Friends, s.Round.Stake?.Key);
            var seat = s.Round.ActingSeat;
            return seat == null || seat.Value >= seats.Count ? Loc.Or("theTable", "The table") : seats[seat.Value].FirstName;
        }

        private void Waiting(RectTransform host, AppState s)
        {
            var r = s.Round;
            var col = Column(host, "Waiting");
            if (r.Phase == RoundPhase.Dealer) DealerNote(col, r);
            else TurnTimerView.Build(col, _g, Loc.T("gameSeatPlaying", ("name", ActingName(s))),
                r.Phase == RoundPhase.Npcs ? Loc.T("turnYouPlayLast") : "");
            TurnOrder(col, s);
            if (r.Phase == RoundPhase.Npcs && r.NpcSeats.Count > 0)
                W.WoodButton(col, Loc.Or("skipToMyTurn", "SKIP TO MY TURN"), Debounced(_g.SkipToMyTurn), 14, 17);
            QuickChat(col);
            if (s.FriendsAreLive) Standings(col, s);
        }

        /// <summary>What the dealer is doing and why: it must draw to 16 and stands on all 17s.</summary>
        private static void DealerNote(RectTransform col, RoundState r)
        {
            var info = Ui.Card(col, InfoFill, Theme.RadiusMd, InfoBorder, 1, Ui.Pad(Theme.Md, Theme.Sm), Theme.Xxs, true, "DealerNote");
            info.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            var total = BlackjackRules.HandValue(r.DealerHand);
            var line = !r.HoleRevealed ? Loc.T("gameDealerPlaying")
                : RoundEngine.DealerShouldHit(r.DealerHand) ? Loc.T("dealerMustDraw", ("total", total))
                : total > 21 ? Loc.T("dealerBusts", ("total", total))
                : Loc.T("dealerStandsOn", ("total", total));
            Ui.Text(info, line, Type.Body, Theme.TextPrimary, TextAlignmentOptions.Center);
            Ui.Text(info, Loc.T("dealerRule"), Type.Caption.WithFont(FontKind.Text), Theme.TextMuted, TextAlignmentOptions.Center);
        }

        /// <summary>Who plays in what order, the hero last, just before the dealer.</summary>
        private static void TurnOrder(RectTransform col, AppState s)
        {
            var r = s.Round;
            if (r.NpcSeats.Count == 0) return; // heads-up: nobody to wait for but the dealer
            var seats = Roster.TableSeats(s.Friends, r.Stake?.Key);
            var row = Ui.HStack(col, Theme.Xs, null, TextAnchor.MiddleCenter, false, "Order");
            var heroDone = r.Phase == RoundPhase.NpcsAfter || r.Phase == RoundPhase.Dealer;
            for (var i = 0; i < r.NpcSeats.Count; i++)
            {
                var name = i < seats.Count ? seats[i].FirstName : "";
                OrderChip(row, name, r.NpcSeats[i].Done, r.ActingSeat == i, false);
            }
            OrderChip(row, Loc.T("orderYou"), heroDone, false, true);
        }

        private static void OrderChip(RectTransform row, string name, bool done, bool now, bool me)
        {
            var fill = now ? Theme.Gold : Color.clear;
            var border = now ? Theme.Gold : me ? Theme.Gold.WithAlpha(0.6f) : Theme.TextPrimary.WithAlpha(0.3f);
            var ink = now ? Theme.GoldInk : me ? Theme.Gold : done ? Theme.TextFaint : Theme.TextMuted;
            var pill = FeltBits.Pill(row, fill, out _, border, "Turn", Theme.Sm, Theme.Xs);
            Ui.Text(pill, done && !now ? "<s>" + name + "</s>" : name, new TextStyle(Type.Floor, FontKind.Bold), ink,
                TextAlignmentOptions.Center, false);
        }

        /// <summary>Two canned reactions and the way into the table chat, each a full 48-unit target.</summary>
        private void QuickChat(RectTransform col)
        {
            var row = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, false, "QuickChat");
            foreach (var reaction in GameController.Reactions.Take(QuickReactions))
            {
                var label = reaction;
                W.OutlineChip(row, label, () => _g.SendChatMessage(label), ChipBorder, Color.white.WithAlpha(0.08f), Theme.TextPrimary);
            }
            W.OutlineChip(row, Loc.T("chatShort"), _g.ToggleTableChat, ChipBorder, Color.white.WithAlpha(0.08f), Theme.TextPrimary);
        }

        private static void Standings(RectTransform parent, AppState s)
        {
            var hero = Points.Rolled(s.HeroHourlyPoints, s.HeroHourKey, Points.HourKeyOf(DateTime.Now));
            var rows = new List<(string name, int points, bool self)> { (Loc.T("orderYou"), hero, true) };
            rows.AddRange(s.Friends.Select(f => (f.FirstName, f.HourlyScore, false)));
            rows = rows.OrderByDescending(x => x.points).ToList();
            var visible = rows.Select((x, i) => (rank: i + 1, row: x)).ToList();
            var selfIdx = visible.FindIndex(e => e.row.self);
            if (visible.Count > 5)
                visible = selfIdx >= 5 ? visible.Take(4).Append(visible[selfIdx]).ToList() : visible.Take(5).ToList();

            var card = Ui.Card(parent, InfoFill, Theme.RadiusMd, Color.white.WithAlpha(0.1f), 1, Ui.Pad(Theme.Md, Theme.Sm), Theme.Xxs, true, "Standings");
            Ui.Text(card, Loc.Or("friendsThisHour", "Friends this hour"), Type.Caption, Theme.TextMuted);
            foreach (var e in visible)
            {
                var row = Ui.HStack(card, Theme.Xs, null, TextAnchor.MiddleLeft, false);
                Ui.Text(row, "#" + e.rank, Type.Numeral(13), Theme.TextMuted, TextAlignmentOptions.Left, false).rectTransform.Size(Theme.Xxxl);
                var name = Ui.Text(row, e.row.name, Type.Caption.WithFont(e.row.self ? FontKind.Bold : FontKind.Bold),
                    e.row.self ? Theme.Gold : Theme.TextPrimary, TextAlignmentOptions.Left, false);
                name.Shrink();
                name.rectTransform.FlexW();
                Ui.Text(row, (e.row.points >= 0 ? "+" : "-") + Money(Mathf.Abs(e.row.points)), Type.Numeral(Type.Floor),
                    e.row.points >= 0 ? Theme.Win : Theme.Lose, TextAlignmentOptions.Right, false);
            }
        }

        // ---- settlement -----------------------------------------------------------------------------

        private static string SettlementSignature(AppState s)
        {
            var r = s.Round;
            return $"set{s.Club.BonusValue}|{s.Club.Xp}|{r.Stats.HandsPlayed}|{r.Message}|{r.RoundNet}|{r.SweepAmount}|{r.Chips}"
                   + $"|{s.TutorialRoundsSeen}|{s.TutorialDismissed}|{Loc.Code}";
        }

        /// <summary>The result sheet: the outcome and the figure the player came for, then where it came from.</summary>
        private void Settlement(RectTransform host, AppState s)
        {
            var r = s.Round;
            var netColour = r.RoundNet > 0 ? Theme.Win : r.RoundNet < 0 ? Theme.Lose : Theme.TextPrimary;
            var resultKey = Guide.ResultKey(r.Message);

            var sheet = Ui.Card(host, Theme.Panel, Theme.RadiusXxl, InfoBorder, 1, Ui.Pad(Theme.Xl, Theme.Lg, Theme.Xl, Theme.Xl), Theme.Xs, true, "Sheet");
            var head = Ui.HStack(sheet, Theme.Md, null, TextAnchor.MiddleLeft, false, "Head");
            var title = Ui.Text(head, resultKey != null ? Loc.T(resultKey) : r.Message, Type.H2, netColour, TextAlignmentOptions.Left, false).Shrink();
            title.rectTransform.EqualW(); // the amount keeps its whole width, so a long headline shrinks instead of running into it
            var net = Ui.Text(head, "", Type.Numeral(36), netColour, TextAlignmentOptions.Right, false);
            CountUpText.Make(net, r.RoundNet, "$", true, () => { if (s.HapticsOn) _g.Services.Haptics.Selection(); });
            Ui.Spacer(sheet, Theme.Xs);

            if (r.Stake?.Key == "headsup")
            {
                var d = r.Duel;
                var label = !d.Finished ? "duelTarget" : d.You == DuelScore.Target ? "duelWon" : "duelLost";
                Ui.Text(sheet, Loc.T(label) + "  ·  " + TableScreen.DuelLabel(d), Type.Body.WithFont(FontKind.Bold),
                    Theme.Gold, TextAlignmentOptions.Center);
            }
            if (r.Side != SideGame.None)
                Line(sheet, SideWager.Label(r.Side), (r.SideReturn - r.SideCost).ToString("+0;-0;0"), Theme.Gold, null);
            Line(sheet, Loc.T("gameYouBet"), Money(r.RoundStake), Theme.TextPrimary, null);
            Line(sheet, Loc.T("gameAgainstDealer"), (r.RoundHandNet >= 0 ? "+" : "−") + Money(Mathf.Abs(r.RoundHandNet)),
                r.RoundHandNet > 0 ? Theme.Win : r.RoundHandNet < 0 ? Theme.Lose : Theme.TextPrimary, null);
            if (r.SweepAmount > 0) Line(sheet, Loc.T("gameSweepPot"), "+" + Money(r.SweepAmount), Theme.Gold, Theme.Gold);
            Line(sheet, Loc.T("gameBalance"), Money(r.Chips), Theme.TextPrimary, null, last: true);
            // A sweep-pot win is the moment worth showing a friend: one gold link, wrapped so long locales still fit.
            var coaching = Tutorial.Active(s.TutorialDismissed, true, s.TutorialRoundsSeen, r.Phase, r.MessageType == MessageType.Push) != null;
            if (InviteLink.OfferAfterHand(r.SweepAmount, coaching))
            {
                var invite = Ui.VStack(sheet, 0, Ui.Pad(Theme.Sm, Theme.Md), TextAnchor.MiddleCenter, true, "SweepInvite");
                invite.MinSize(null, Theme.MinTarget);
                Ui.Text(invite, Loc.T("sweepInvite"), Type.Body.WithFont(FontKind.Bold), Theme.Gold, TextAlignmentOptions.Center);
                invite.MakePressable(_g.ShareSweepWin);
            }
            // The coached lesson rides on the sheet rather than floating above it, where it lay over the seats.
            CoachCard.Build(sheet, s, _g, _overlays, onSheet: true);
            Ui.Spacer(sheet, Theme.Sm);
            if (s.Club.LastXp > 0)
            {
                var reward = s.Club.LastPrize > 0 ? "  ·  " + ClubPage.Prize(s.Club.LastPrize) : "";
                Ui.Text(sheet, $"{Loc.T("clubLevel")} {s.Club.Level}  ·  +{s.Club.LastXp} XP{reward}",
                    Type.BodySm, Theme.Gold, TextAlignmentOptions.Center);
            }
            if (s.Club.BonusValue > 0 && !coaching)
                W.SeatButton(sheet, Loc.T("clubBonus") + "  " + ClubPage.Prize(s.Club.BonusValue), null, W.Finish.Wood,
                    () => ClubPage.Bonus(_g, _overlays), height: W.SeatButtonShort, name: "BonusOffer");
            var rematch = r.Stake?.Key == "headsup" && r.Duel.Finished;
            // Past the coached hands the same stake goes straight back on in one tap; "Change bet" is the old way, to betting.
            var coachDone = s.TutorialDismissed || s.TutorialRoundsSeen >= Tutorial.Rounds;
            if (coachDone && !rematch && CanRebet(r))
            {
                W.SeatButton(sheet, Loc.T("gameRebet", ("amount", Money(r.LastBet))), null, W.Finish.Gold, Debounced(_g.NextHandAndRebet),
                    true, W.SeatButtonShort + Theme.Xs);
                W.TextLink(sheet, Loc.Or("changeBet", "Change bet"), Debounced(_g.NextHand), Theme.Gold, 15);
            }
            else W.SeatButton(sheet, Loc.T(rematch ? "duelRematch" : "gameNextHand"), null, W.Finish.Gold, _g.NextHand, true, W.SeatButtonShort + Theme.Xs);
        }

        private static void Line(RectTransform parent, string label, string value, Color valueColour, Color? labelColour, bool last = false)
        {
            var row = Ui.HStack(parent, Theme.Sm, Ui.Pad(0, Theme.Xs), TextAnchor.MiddleLeft, false, "Line");
            var l = Ui.Text(row, label, new TextStyle(14, FontKind.Text), labelColour ?? Theme.TextMuted, TextAlignmentOptions.Left, false);
            l.rectTransform.FlexW();
            Ui.Text(row, value, Type.Numeral(14), valueColour, TextAlignmentOptions.Right, false);
            if (!last) W.Divider(parent, Theme.TextPrimary.WithAlpha(0.08f));
        }
    }
}
