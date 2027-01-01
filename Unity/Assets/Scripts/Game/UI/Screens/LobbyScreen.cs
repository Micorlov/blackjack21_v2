using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The home of the game, on one screen: the coach over her table, everything that pays down both sides of her, the tables
    /// and the events as two rows of pictures to swipe through, and one green button into the one in the middle.
    /// </summary>
    public sealed class LobbyScreen : ScreenView
    {
        private const float RailIcon = 56f, RailWidth = 92f;
        private const float TourRest = 0.8f; // seconds a table stays in the middle before Maya speaks of it
        private const float RoomWidth = 164f, RoomHeight = 214f;

        private Dyn _left, _right, _tabs, _rooms, _play;
        private RectTransform _room;
        private MayaStage _maya;
        private float _restedAt;
        private RoomCarousel _carousel;
        private AppState _state;
        private float _nextCheck;
        private string _recommended;
        private int _selectedRoom;
        private int _selectedEvent = 1; // opens with a card on both sides
        private LobbyTab _tab;

        // In rising order of stakes, so the way up is always to the right.
        private static readonly TableStake[] Rooms = TableCatalog.Tables.OrderBy(t => t.Min).ThenBy(t => t.Opponents).ToArray();

        private int Selected
        {
            get => _tab == LobbyTab.Events ? _selectedEvent : _selectedRoom;
            set { if (_tab == LobbyTab.Events) _selectedEvent = value; else _selectedRoom = value; }
        }

        public LobbyScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.VStack(parent, 0, null, TextAnchor.UpperCenter, true, "Lobby").Fill();
            var hero = Ui.Node("Hero", Root).FlexH();
            // Her room runs on behind the top bar.
            _room = Ui.Node("Maya room", hero).Fill();
            _room.offsetMax = new Vector2(0, W.PhotoOverhang + TopBar.Height);
            _room.IgnoreLayout();
            _maya = MayaStage.BuildHost(_room, G);
            _left = Rail(hero, Loc.IsRtl);
            _right = Rail(hero, !Loc.IsRtl);

            _tabs = new Dyn(Ui.VStack(Root, 0, Ui.Pad(Theme.Xl, 0, Theme.Xl, Theme.Sm), TextAnchor.UpperCenter, true, "LobbyTabs"));
            var rooms = Ui.Node("Rooms", Root);
            rooms.Size(null, RoomHeight);
            _rooms = new Dyn(rooms);
            var play = Ui.VStack(Root, 0, Ui.Pad(Theme.Xl, Theme.Md, Theme.Xl, Theme.Xl), TextAnchor.UpperCenter, true, "Play");
            _play = new Dyn(play);
        }

        private static Dyn Rail(RectTransform hero, bool right)
        {
            var rail = Ui.VStack(hero, Theme.Sm, null, TextAnchor.LowerCenter, false, right ? "RailRight" : "RailLeft");
            var side = right ? 1f : 0f;
            rail.anchorMin = new Vector2(side, 0);
            rail.anchorMax = new Vector2(side, 1);
            rail.pivot = new Vector2(side, 0.5f);
            rail.sizeDelta = new Vector2(RailWidth, -Theme.Md);
            rail.anchoredPosition = new Vector2(right ? -Theme.Sm : Theme.Sm, Theme.Xs);
            return new Dyn(rail);
        }

        public override void Refresh(AppState s)
        {
            _state = s;
            var now = DateTime.Now;
            var bonusReady = DailyBonus.IsReady(s.LastDailyBonusClaimAt, now);
            var bonusLabel = bonusReady ? Loc.Or("dailyBonus", "Daily bonus") : DailyBonus.CountdownLabel(s.LastDailyBonusClaimAt.Value, now);
            var missions = G.MissionsToClaim;
            _left.Update($"{bonusReady}|{bonusLabel}|{missions}|{Loc.Code}", host =>
            {
                RailItem(host, "missions", Loc.T("tabMissions"), missions > 0 ? missions.ToString() : null, () => G.GoRewards());
                RailItem(host, "gift", bonusLabel, bonusReady ? "!" : null, () => DailyBonusDialog.Show(G, Overlays), bonusReady);
            });

            var meta = G.CurrentMeta();
            var video = G.RewardedOfferAvailable;
            var bank = G.Club.Bank;
            _right.Update($"{video}|{bank > 0}|{Loc.Code}", host =>
            {
                RailItem(host, "crown", Loc.T("clubClub"), bank > 0 ? "!" : null, () => ClubPage.Show(G, Overlays));
                RailItem(host, "season", Loc.T("sectionSeason"), null, () => G.GoRewards(RewardsTab.Season));
                // Rewarded video: player-initiated, off the table and away from every gameplay button.
                if (video) RailItem(host, "video", "+" + TableCatalog.FormatChips(AdReward.Chips), null, G.WatchAdForChips);
            });

            var level = meta.Level;
            var recommended = TableRecommendation.For(s.Round.Chips, level).Key;
            if (recommended != _recommended)
            {
                _recommended = recommended;
                _selectedRoom = Array.FindIndex(Rooms, t => t.Key == recommended);
                if (_carousel != null && _tab == LobbyTab.Tables) _carousel.Select(_selectedRoom);
            }
            _tab = s.LobbyTab;
            _tabs.Update($"{_tab}|{Loc.Code}", host => TabPills.Row(host,
                (Loc.T("lobbyTables"), _tab == LobbyTab.Tables, () => G.SetLobbyTab(LobbyTab.Tables)),
                (Loc.T("lobbyEvents"), _tab == LobbyTab.Events, () => G.SetLobbyTab(LobbyTab.Events))));
            var here = s.FriendsAreLive ? s.Friends : Array.Empty<Friend>();
            var plays = GameEvents.All.Select(e => meta.PlaysLeft(e, Points.DayKeyOf(now))).ToArray();
            var sig = $"{_tab}|{level}|{Loc.Code}|{string.Join(",", plays)}|{string.Join(",", s.Friends.Select(f => f.Id + f.TableKey))}|"
                      + string.Join(",", Rooms.Select(t => Roster.AtTable(here, t.Key).Count));
            _rooms.Update(sig, host =>
            {
                _carousel = RoomCarousel.Make(host, RoomWidth, Theme.Xs);
                var tables = _tab == LobbyTab.Events ? GameEvents.All.Select(e => e.Table).ToArray() : Rooms;
                for (var i = 0; i < tables.Length; i++)
                {
                    var table = tables[i];
                    var index = i;
                    var card = _carousel.Add("Table_" + table.Key);
                    var seats = Roster.TableSeats(s.Friends, table.Key);
                    if (_tab == LobbyTab.Events)
                    {
                        var e = GameEvents.All[i];
                        BuildCard(card, table, seats, "+" + TableCatalog.FormatChips(e.TopPrize), plays[i] <= 0, null, () => OnCard(index));
                        if (plays[i] > 0) W.Badge(card, plays[i].ToString(), Theme.Xs);
                        continue;
                    }
                    var locked = !Levels.IsUnlocked(table.Key, level);
                    var atTable = Roster.AtTable(here, table.Key);
                    BuildCard(card, table, seats, atTable.Count > 0 && !locked ? Roster.PresenceLabel(atTable) : Limits(table), locked, "lock", () => OnCard(index));
                }
                _carousel.Select(Selected);
                _carousel.Changed = i => { Selected = i; _restedAt = Time.unscaledTime; BuildPlay(); };
            });
            BuildPlay();
        }

        public override void Tick()
        {
            _maya.Layout(_room.rect.width, _room.rect.height);
            Tour();
            if (_state == null || Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + 5f; // short: a rewarded video can finish loading a few seconds after the lobby opens
            Refresh(_state);
        }

        /// <summary>Maya welcomes the player once, then says once what each table is when it comes to rest in the middle.</summary>
        private void Tour()
        {
            if (_state == null || Overlays.Any || G.FullscreenAd || G.Club.Talk == 2 || _maya.Speaking) { _restedAt = Mathf.Max(_restedAt, Time.unscaledTime - TourRest / 2); return; }
            if (Time.unscaledTime - _restedAt < TourRest) return;
            if ((G.Club.Toured & 1) == 0) { Mark(0); _maya.Tell("hostTour"); return; }
            if (_tab != LobbyTab.Tables) return;
            var key = Rooms[_selectedRoom].Key;
            var bit = 1 + Array.FindIndex(TableCatalog.Tables, t => t.Key == key);
            if ((G.Club.Toured >> bit & 1) != 0) { _maya.CheckLobby(); return; }
            Mark(bit);
            G.Services.Analytics.LogEvent(AnalyticsEvent.MayaIntroduced, new Dictionary<string, object> { ["stake"] = key });
            _maya.Tell("table" + char.ToUpperInvariant(key[0]) + key.Substring(1));
        }

        private void Mark(int bit) => G.ChangeClub(c => c with { Toured = c.Toured | 1 << bit });

        // A tap on the card in the middle opens it; a tap on a neighbour brings it to the middle.
        private void OnCard(int index)
        {
            if (index == Selected) { Open(); return; }
            Selected = index;
            _restedAt = Time.unscaledTime;
            _carousel.Select(index);
            BuildPlay();
        }

        // A table is sat down at; an event first says what it is.
        private void Open()
        {
            if (_tab == LobbyTab.Events) EventDialog.Show(G, Overlays, GameEvents.All[_selectedEvent]);
            else G.EnterTable(Rooms[_selectedRoom]);
        }

        /// <summary>An illustrated button at the side of the photo: its picture, its name on a dark pill, and what waits there.</summary>
        private static void RailItem(RectTransform host, string art, string label, string badge, Action onTap, bool lively = false)
        {
            var item = Ui.VStack(host, 0, null, TextAnchor.UpperCenter, false, "Rail_" + art);
            item.Size(RailWidth, null);
            var img = W.Art(item, art, RailIcon);
            if (lively) img.gameObject.AddComponent<Idle>().Breathe = 0.1f;
            if (badge != null) W.Badge(img.rectTransform, badge, 4);
            var pill = Ui.Card(item, Theme.BarTrack.WithAlpha(0.86f), Theme.RadiusMd, null, 0, Ui.Pad(Theme.Xs, Theme.Xxs), 0, true, "Label");
            Ui.Text(pill, label, Type.Caption, Theme.TextPrimary, TextAlignmentOptions.Center);
            item.MakePressable(onTap);
        }

        private void BuildPlay()
        {
            if (_tab == LobbyTab.Events)
            {
                var e = GameEvents.All[_selectedEvent];
                var left = G.CurrentMeta().PlaysLeft(e, Points.DayKeyOf(DateTime.Now));
                _play.Update($"{e.Key}|{left > 0}|{Loc.Code}", host =>
                {
                    if (left > 0) W.PlayButton(host, Loc.T("playNow"), GameController.EventLine(e), Open);
                    else W.LockedButton(host, TitleOf(e.Table), Loc.T("tournamentTomorrow"), Open);
                });
                return;
            }
            var table = Rooms[_selectedRoom];
            var open = Levels.IsUnlocked(table.Key, G.Level);
            _play.Update($"{table.Key}|{open}|{Loc.Code}", host =>
            {
                if (open) W.PlayButton(host, Loc.T("playNow"), $"{TitleOf(table)} · {Limits(table)}", Open);
                // A locked room keeps the button's place, and says what opens it.
                else W.LockedButton(host, Loc.T("tableOpensAt", ("level", Levels.UnlockLevel(table.Key))), $"{TitleOf(table)} · {Limits(table)}", Open);
            });
        }

        public static string TitleOf(TableStake table) => table.Key switch
        {
            "bronze" => Loc.T("gameBronzeTable"), "silver" => Loc.T("gameSilverTable"), "vip" => Loc.T("gameVipTable"),
            "trio" => Loc.T("gameTrioTable"), "headsup" => Loc.T("gameHeadsUpTable"), "duo" => Loc.T("gameDuoTable"),
            "club" => Loc.T("gameClubTable"), "gold" => Loc.T("gameGoldTable"), "diamond" => Loc.T("gameDiamondTable"),
            "penthouse" => Loc.T("gamePenthouseTable"), "tournament" => Loc.T("tournamentTitle"),
            "highhand" => Loc.T("gameHighHandTable"), "showdown" => Loc.T("gameShowdownTable"),
            _ => GameEvents.ByKey(table.Key) != null ? Loc.T("event_" + table.Key) : table.Name,
        };

        private static string Limits(TableStake table) => $"${TableCatalog.FormatChips(table.Min)} – ${TableCatalog.FormatChips(table.Max)}";

        /// <summary>One room or event as a picture of its own table: the name at the head, who sits there and a line at the foot; dimmed while it is closed.</summary>
        private static void BuildCard(RectTransform card, TableStake table, IReadOnlyList<Friend> seats, string line, bool closed, string seal, Action onTap)
        {
            var cloth = Theme.ClothOf(table.Key);
            var frame = Ui.Box(card, Color.white, Theme.RadiusXl, "Frame");
            frame.rectTransform.Fill();
            frame.gameObject.AddComponent<Mask>();
            var art = Ui.Box(frame.transform, closed ? new Color(0.42f, 0.4f, 0.44f) : Color.white, 0, "Picture");
            art.sprite = Gfx.Art("room_" + table.Key);
            art.type = Image.Type.Simple;
            var fit = art.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = 0.8f;
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;

            var head = Ui.Box(frame.transform, cloth.Dark, 0, "Head");
            head.rectTransform.PinTop(42);
            head.gameObject.AddComponent<FaceLight>().Top = cloth.Lit;
            var title = Ui.Text(head.transform, TitleOf(table), new TextStyle(24, FontKind.Display), Theme.TextPrimary, TextAlignmentOptions.Center, false).Shrink();
            title.rectTransform.Fill(Theme.Sm, 0, Theme.Sm, 0);

            if (closed)
            {
                if (seal != null) W.Art(frame.transform, seal, 64).rectTransform.PinCentre(new Vector2(0, 2), new Vector2(64, 64));
            }
            else
            {
                var faces = Ui.HStack(frame.transform, -Theme.Sm, null, TextAnchor.MiddleCenter, false, "Faces");
                faces.PinBottom(36, 38);
                if (seats.Count == 0) W.Portrait(faces, Gfx.Dealer, 36, true);
                foreach (var f in seats) W.Face(faces, f, 36, true);
            }

            var foot = Ui.Box(frame.transform, Theme.BarTrack.WithAlpha(0.9f), 0, "Foot");
            foot.rectTransform.PinBottom(34);
            Ui.Text(foot.transform, line, Type.Numeral(15), Theme.GoldOnFelt, TextAlignmentOptions.Center, false).Shrink().rectTransform.Fill(Theme.Xs, 0, Theme.Xs, 0);

            var edge = Ui.Box(card, Theme.Gold, 0, "Edge");
            Ui.StyleRing(edge, closed ? Theme.BorderStrong : Theme.Gold, Theme.RadiusXl, 2.5f);
            edge.rectTransform.Fill();
            card.MakePressable(onTap);
        }
    }
}
