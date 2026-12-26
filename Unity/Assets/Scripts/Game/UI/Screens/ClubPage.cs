using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        private static RectTransform Body(RectTransform safe, Action close, string title)
        {
            var page = Ui.VStack(safe, Theme.Sm, Ui.Pad(Theme.Lg, Theme.Md)).Fill();
            var header = Ui.HStack(page, Theme.Md);
            W.CircleIconButton(header, "chevron_left", close, iconColor: Theme.Gold);
            Ui.Text(header, title, Type.H2, Theme.Ivory).rectTransform.FlexW();
            W.Scroll(page, Ui.Pad(0, Theme.Sm), Theme.Md, true, false, out var sr).FlexH();
            return sr.content;
        }

        private static RectTransform Button(Transform parent, string label, Action tap, bool gold = false,
            string name = "ClubAction", string sub = null) =>
            W.SeatButton(parent, label, sub, gold ? W.Finish.Gold : W.Finish.Felt, tap,
                height: sub == null ? W.SeatButtonShort : W.SeatButtonTall, name: name);

        private static void Note(Transform parent, string text) =>
            Ui.Text(parent, text, Type.Body, Theme.TextMuted, TextAlignmentOptions.Left);

        private static void Title(Transform parent, string text) =>
            Ui.Text(parent, text, Type.Title, Theme.Gold, TextAlignmentOptions.Left);

        private static void Line(Transform parent, string text, string amount, bool done = false)
        {
            var row = Ui.HStack(parent, Theme.Sm);
            Ui.Text(row, text, Type.Body, Theme.TextPrimary).rectTransform.FlexW();
            Ui.Text(row, amount, Type.Body.WithFont(FontKind.SoraBold), done ? Theme.Win : Theme.Gold,
                TextAlignmentOptions.Right, false);
        }

        private static void Progress(Transform parent, float ratio)
        {
            var track = Ui.Box(parent, Theme.Border, Theme.RadiusSm, "Progress").rectTransform.Size(null, Theme.Sm);
            var fill = Ui.Box(track, Theme.Win, Theme.RadiusSm).rectTransform.Fill();
            fill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1);
        }

        internal static string Prize(int value) => "+" + TableCatalog.FormatChips(value);
        private static string L(string key) => Loc.T("club" + key);
        private static string Level(ClubProgress c) => L("Level") + " " + c.Level + " · " + L("Rank" + c.Title);
        private static string Scores(string scores) => string.Join("   ", scores.Select(s => s.ToString()));

        public static void Lobby(RectTransform host, GameController g, Overlays o)
        {
            var c = g.Club;
            var section = Ui.VStack(host, Theme.Xs, Ui.Pad(0, Theme.Xs));
            var row = Ui.HStack(section, Theme.Sm);
            Button(row, L("Club") + "  " + c.Level, () => Show(g, o), false, "OpenClub",
                c.Bank > 0 ? L("Collect") + " " + Prize(c.Bank) : $"{c.Xp % 100} / 100 XP").FlexW();
            Button(row, L("Daily"), () => Play(g, o, ClubMode.Daily), true, "OpenDaily",
                c.Daily.Length < 5 ? $"{c.Daily.Length} / 5" : Scores(c.Daily)).FlexW();
            if (c.BonusValue > 0)
                Button(section, L("Bonus") + "  " + Prize(c.BonusValue), () => Bonus(g, o), false, "LobbyBonus");
        }

        public static void Show(GameController g, Overlays o)
        {
            o.Page((safe, close) =>
            {
                var content = Body(safe, close, L("Club"));
                var page = new Dyn(Ui.VStack(content, Theme.Md));
                int rev = 0;
                void Draw() => page.Update((++rev).ToString(), h =>
                {
                    var c = g.Club;
                    var career = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold, Theme.FeltDark);
                    Title(career, Level(c));
                    Progress(career, c.Xp % 100 / 100f);
                    Line(career, $"{c.Xp} / {c.Level * 100} XP", Prize(100 * (c.Level + 1)));
                    if (c.LastXp != 0) Note(career, L("Last") + $"  +{c.LastXp} XP" + (c.LastPrize > 0 ? " · " + Prize(c.LastPrize) : ""));
                    if (c.Bank > 0) Button(career, L("Collect") + "  " + Prize(c.Bank),
                        () => { g.CollectClub(); Draw(); }, true, "CollectClub");
                    Title(h, "Play");
                    FriendsLink(h, g, o, Draw);
                    var more = Ui.HStack(h, Theme.Sm);
                    Button(more, "Multi-hand", () => CustomTable(g,o), false, "Multi", "Custom rules").FlexW();
                    Button(more, "Elimination", () => Eliminate(g,o), false, "Elimination", "Six rounds").FlexW();
                    var games = Ui.HStack(h, Theme.Sm);
                    Button(games, L("Practice"), () => Play(g, o, ClubMode.Practice, Draw), false, "Practice").FlexW();
                    Button(games, L("Cup"), () => Play(g, o, ClubMode.Cup, Draw), true, "Cup", $"{c.Cup.Length} / 10").FlexW();
                    Title(h, "My club");
                    var perks = Ui.HStack(h, Theme.Sm);
                    Button(perks, "VIP & cards", () => Collection(g,o,Draw), false, "Album", Tiers[c.VipTier]).FlexW();
                    Button(perks, "Passport", () => Passport(g, o, Draw), false, "Passport", "Table pace").FlexW();
                    Button(h, "Maya’s academy", () => Academy(g,o), false, "Academy");
                    var tools = Ui.HStack(h, Theme.Sm);
                    Button(tools, L("Style"), () => Style(g, o, Draw), false, "Style").FlexW();
                    Button(tools, Loc.T("meetMaya"), () => Stories(g, o, Draw), false, "Stories").FlexW();
                    if (c.BonusValue > 0)
                        Button(h, L("Bonus") + "  " + Prize(c.BonusValue), () => Bonus(g, o, Draw), true);
                    Button(h, L("Arcade"), () => Arcade(g, o), false, "Arcade");
                    var goals = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Sm);
                    Title(goals, L("Goals") + "   ·   " + c.Goals + "/3");
                    Goal(goals, L("Rounds"), c.Rounds, 5);
                    Goal(goals, L("Wins"), c.Wins, 3);
                    Goal(goals, L("Twenty"), c.Twenties, 2);
                    Note(goals, L("GoalNote"));
                    Button(h, L("Pass"), () => Rewards(g, o), false, "Season",
                        $"{c.SeasonPoints} / 84  ·  {L("Day")} {c.Day % 28 + 1}/28");
                    Button(h, "Cloud save", () => Cloud(g,o,Draw), false, "Cloud");
                    Button(h, L("Awards"), () => Awards(g, o), false, "Awards");
                    Button(h, Loc.T("reviewTitle"), () => ReviewPage.Show(o, g.Round.Reviews, g.State.FourColorDeck));
                });
                Draw();
            });
        }

        private static void Goal(Transform parent, string label, int have, int need)
        {
            Line(parent, label, Math.Min(need, have) + " / " + need, have >= need);
            Progress(parent, (float)have / need);
        }

        private static void Rewards(GameController g, Overlays o)
        {
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, L("Pass"));
                var c = g.Club;
                var league = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md);
                Title(league, L("League") + " · " + L("League" + c.League));
                Goal(league, L("Wins"), c.WeekWins, c.League == 0 ? 5 : c.League == 1 ? 12 : 25);
                Line(league, L("BestWeek"), c.BestWeek.ToString());
                Note(league, L("LeagueNote"));
                var pass = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md);
                Title(pass, L("Day") + $" {c.Day % 28 + 1}/28");
                Note(pass, L("PassNote"));
                foreach (int milestone in ClubProgress.Pass)
                {
                    var reached = c.SeasonPoints >= milestone;
                    Line(pass, $"{Math.Min(c.SeasonPoints, milestone)} / {milestone}", Prize(100 + milestone * 10), reached);
                    Progress(pass, (float)c.SeasonPoints / milestone);
                }
            });
        }

        private static void Awards(GameController g, Overlays o)
        {
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, L("Awards"));
                var c = g.Club;
                var rooms = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Sm);
                Title(rooms, L("Rooms"));
                Note(rooms, L("RoomNote"));
                for (int i = 0; i < TableCatalog.Tables.Length; i++)
                    Goal(rooms, ReviewPage.Room(TableCatalog.Tables[i].Key), c.RoomWins[i], 5);
                var medals = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md);
                Title(medals, L("Awards"));
                for (int i = 0; i < 8; i++)
                {
                    var row = Ui.HStack(medals, Theme.Md);
                    bool won = (c.Medals & (1 << i)) != 0;
                    var medal = W.Dot(row, Theme.Xxl, won ? Theme.Gold : Theme.Border);
                    W.Icon(medal.transform, won ? "check" : "remove", Theme.Lg, won ? Theme.GoldInk : Theme.TextMuted)
                        .rectTransform.PinCentre(Vector2.zero, Vector2.one * Theme.Lg);
                    Ui.Text(row, L("Medal" + i), Type.Body, won ? Theme.Gold : Theme.TextMuted).rectTransform.FlexW();
                }
                Line(medals, L("Cup"), c.CupsWon.ToString());
                Line(medals, L("Bonus"), c.BonusWins.ToString());
                Line(medals, L("Streak"), c.Streak.ToString());
            });
        }
    }
}
