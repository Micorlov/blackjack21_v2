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
    /// The home of the game, on one screen: the coach over her table, everything that pays down both sides of her, the rooms
    /// as pictures to swipe through, and one green button into the room in the middle.
    /// </summary>
    public sealed class LobbyScreen : ScreenView
    {
        private const float RailIcon = 56f, RailWidth = 92f;
        private const float RoomWidth = 164f, RoomHeight = 214f;

        private Dyn _left, _right, _rooms, _play;
        private RoomCarousel _carousel;
        private AppState _state;
        private float _nextCheck;
        private string _recommended;
        private int _selected;

        // The three stake rooms in rising order with a special one at each end, so the room a player is sent to always has a neighbour on both sides.
        private static readonly TableStake[] Rooms = new[] { "headsup", "bronze", "silver", "vip", "trio" }
            .Select(key => TableCatalog.Tables.First(t => t.Key == key)).ToArray();

        public LobbyScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.VStack(parent, 0, null, TextAnchor.UpperCenter, true, "Lobby").Fill();
            var hero = Ui.Node("Hero", Root).FlexH();
            W.HeroPhoto(hero, W.PhotoOverhang + TopBar.Height);
            _left = Rail(hero, Loc.IsRtl);
            _right = Rail(hero, !Loc.IsRtl);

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
            var tournaments = meta.TournamentsLeft(Points.DayKeyOf(now));
            var video = G.RewardedOfferAvailable;
            _right.Update($"{tournaments}|{video}|{Loc.Code}", host =>
            {
                RailItem(host, "season", Loc.T("sectionSeason"), null, () => G.GoRewards(RewardsTab.Season));
                RailItem(host, "trophy", Loc.T("sectionTournament"), tournaments > 0 ? tournaments.ToString() : null, () => TournamentDialog.Show(G, Overlays));
                // Rewarded video: player-initiated, off the table and away from every gameplay button.
                if (video) RailItem(host, "video", "+" + TableCatalog.FormatChips(AdReward.Chips), null, G.WatchAdForChips);
            });

            var level = meta.Level;
            var recommended = TableRecommendation.For(s.Round.Chips, level).Key;
            if (recommended != _recommended)
            {
                _recommended = recommended;
                _selected = Array.FindIndex(Rooms, t => t.Key == recommended);
                if (_carousel != null) _carousel.Select(_selected);
            }
            var here = s.FriendsAreLive ? s.Friends : Array.Empty<Friend>();
            var sig = $"{level}|{Loc.Code}|{string.Join(",", s.Friends.Select(f => f.Id + f.TableKey))}|"
                      + string.Join(",", Rooms.Select(t => Roster.AtTable(here, t.Key).Count));
            _rooms.Update(sig, host =>
            {
                _carousel = RoomCarousel.Make(host, RoomWidth, Theme.Xs);
                for (var i = 0; i < Rooms.Length; i++)
                {
                    var table = Rooms[i];
                    var index = i;
                    BuildRoom(_carousel.Add("Table_" + table.Key), table, Roster.AtTable(here, table.Key), Roster.TableSeats(s.Friends, table.Key), level, () => OnRoom(index));
                }
                _carousel.Select(_selected);
                _carousel.Changed = i => { _selected = i; BuildPlay(level); };
            });
            BuildPlay(level);
        }

        public override void Tick()
        {
            if (_state == null || Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + 5f; // short: a rewarded video can finish loading a few seconds after the lobby opens
            Refresh(_state);
        }

        // A tap on the room in the middle sits down; a tap on a neighbour brings it to the middle.
        private void OnRoom(int index)
        {
            if (index == _selected) { G.EnterTable(Rooms[index]); return; }
            _selected = index;
            _carousel.Select(index);
            BuildPlay(G.Level);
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

        private void BuildPlay(int level)
        {
            var table = Rooms[_selected];
            var open = Levels.IsUnlocked(table.Key, level);
            _play.Update($"{table.Key}|{open}|{Loc.Code}", host =>
            {
                if (open) W.PlayButton(host, Loc.T("playNow"), $"{TitleOf(table)} · {Limits(table)}", () => G.EnterTable(table));
                // A locked room keeps the button's place, and says what opens it.
                else W.LockedButton(host, Loc.T("tableOpensAt", ("level", Levels.UnlockLevel(table.Key))), $"{TitleOf(table)} · {Limits(table)}", () => G.EnterTable(table));
            });
        }

        public static string TitleOf(TableStake table) => table.Key switch
        {
            "bronze" => Loc.T("gameBronzeTable"), "silver" => Loc.T("gameSilverTable"), "vip" => Loc.T("gameVipTable"),
            "trio" => Loc.T("gameTrioTable"), "headsup" => Loc.T("gameHeadsUpTable"), _ => table.Name,
        };

        private static string Limits(TableStake table) => $"${TableCatalog.FormatChips(table.Min)} – ${TableCatalog.FormatChips(table.Max)}";

        /// <summary>One room as a picture of its own table: the name at the head, who sits there and the limits at the foot, a lock over it until it opens.</summary>
        private void BuildRoom(RectTransform card, TableStake table, IReadOnlyList<Friend> here, IReadOnlyList<Friend> seats, int level, Action onTap)
        {
            var locked = !Levels.IsUnlocked(table.Key, level);
            var cloth = Theme.ClothOf(table.Key);
            var frame = Ui.Box(card, Color.white, Theme.RadiusXl, "Frame");
            frame.rectTransform.Fill();
            frame.gameObject.AddComponent<Mask>();
            var art = Ui.Box(frame.transform, locked ? new Color(0.42f, 0.4f, 0.44f) : Color.white, 0, "Picture");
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

            if (locked)
            {
                var closed = W.Art(frame.transform, "lock", 64);
                closed.rectTransform.PinCentre(new Vector2(0, 2), new Vector2(64, 64));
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
            var line = here.Count > 0 && !locked ? Roster.PresenceLabel(here) : Limits(table);
            Ui.Text(foot.transform, line, Type.Numeral(15), Theme.GoldOnFelt, TextAlignmentOptions.Center, false).Shrink().rectTransform.Fill(Theme.Xs, 0, Theme.Xs, 0);

            var edge = Ui.Box(card, Theme.Gold, 0, "Edge");
            Ui.StyleRing(edge, locked ? Theme.BorderStrong : Theme.Gold, Theme.RadiusXl, 2.5f);
            edge.rectTransform.Fill();
            card.MakePressable(onTap);
        }
    }
}
