using System;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The bar over every menu page: who is playing and at what level, the chips with a way to more, and the settings.</summary>
    public sealed class TopBar
    {
        public const float Height = 64f;
        private const float AvatarSize = 44f;

        private readonly GameController _g;
        private readonly RectTransform _host;
        private readonly Dyn _body;
        private CountUpText _balance;
        private RectTransform _coin;
        private int _bankroll = -1;

        public TopBar(GameController g, RectTransform host)
        {
            _g = g;
            _host = host;
            _body = new Dyn(host);
        }

        public void Show(bool on) => _host.gameObject.SetActive(on);
        public void Invalidate() => _body.Invalidate();

        public void Refresh(AppState s)
        {
            var bankroll = _g.Bankroll;
            // A reward often pays XP and chips at once: the rebuilt bar goes on counting from what the old one showed.
            var shown = _balance != null ? _balance.Shown : bankroll;
            _body.Update($"{s.DisplayName}|{s.AvatarColor}|{s.Meta.Xp}|{Loc.Code}", host => Build(host, s, shown));
            _balance.SetValue(bankroll);
            if (bankroll > _bankroll && _bankroll >= 0) CoinShower.Play(_host, _coin);
            _bankroll = bankroll;
        }

        private void Build(RectTransform host, AppState s, int chips)
        {
            var row = Ui.HStack(host, Theme.Sm, Ui.Pad(Theme.Md, 0), TextAnchor.MiddleLeft, false, "Row").Fill();
            Player(row, s);
            Balance(row, chips);
            var gear = Ui.Node("Settings", row);
            gear.Size(Theme.MinTarget, Theme.MinTarget);
            W.Art(gear, "gear", 36).rectTransform.PinCentre(Vector2.zero, new Vector2(36, 36));
            gear.MakePressable(_g.GoSettings);
        }

        /// <summary>The avatar in a gold ring with the level on it, the name, and the way to the next level. Opens the profile.</summary>
        private void Player(RectTransform row, AppState s)
        {
            var who = Ui.HStack(row, Theme.Sm, null, TextAnchor.MiddleLeft, false, "Player");
            who.FlexW();
            who.Ensure<LayoutElement>().preferredWidth = 0;
            who.MinSize(null, Theme.MinTarget);
            LevelAvatar(who, s, AvatarSize);
            var col = Ui.VStack(who, Theme.Xs, null, TextAnchor.MiddleLeft, true, "Name");
            col.FlexW();
            col.Ensure<LayoutElement>().preferredWidth = 0;
            col.gameObject.AddComponent<RectMask2D>(); // a name too long for a narrow phone is cut at the bar's end, not drawn over the chips
            Ui.Text(col, s.DisplayName, new TextStyle(15, FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            W.Bar(col, LevelShare(s.Meta));
            who.MakePressable(_g.GoStats);
        }

        /// <summary>How far the player is from this level to the next, 0..1.</summary>
        public static float LevelShare(MetaProgress m)
        {
            var from = Levels.XpToReach(m.Level);
            return (m.Xp - from) / (float)(Levels.XpToReach(m.Level + 1) - from);
        }

        public static RectTransform LevelAvatar(Transform parent, AppState s, float size)
        {
            var host = Ui.Node("LevelAvatar", parent);
            host.Size(size, size);
            var ring = W.Dot(host, size, Theme.Gold);
            ring.rectTransform.Fill();
            var name = s.DisplayName.Trim();
            var initial = name.Length == 0 ? "?" : name.Substring(0, 1).ToUpperInvariant();
            W.Avatar(host, initial, Theme.AvatarColorOf(s.AvatarColor), size - 5f).PinCentre(Vector2.zero, new Vector2(size - 5f, size - 5f));
            var tag = Ui.Card(host, Theme.GoldBottom, Theme.RadiusPill, null, 0, Ui.Pad(6, 0), 0, false, "Level");
            tag.gameObject.AddComponent<FaceLight>().Top = Theme.GoldTop;
            tag.Pin(new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f), new Vector2(0, 2), Vector2.zero);
            tag.FitContent(true, true);
            Ui.Text(tag, s.Meta.Level.ToString(), Type.Caption, Theme.GoldInk, TextAlignmentOptions.Center, false);
            return host;
        }

        /// <summary>The chips, on a dark pill with a green plus: the whole pill opens the shop.</summary>
        private void Balance(RectTransform row, int chips)
        {
            var pill = Ui.Card(row, Theme.BarTrack, Theme.RadiusPill, Theme.GoldDark, 1.5f, Ui.Pad(Theme.Sm, 0, 6, 0), 0, false, "Balance");
            var shell = (RectTransform)pill.parent;
            shell.MinSize(null, Theme.MinTarget - 8f);
            pill.MinSize(null, Theme.MinTarget - 11f);
            pill.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            var line = Ui.HStack(pill, 6, null, TextAnchor.MiddleLeft, false);
            _coin = W.Art(line, "coin", 26).rectTransform;
            var text = Ui.Text(line, "", Type.Numeral(22), Theme.TextPrimary, TextAlignmentOptions.Center, false);
            _balance = CountUpText.Make(text, chips);
            var plus = Ui.Card(line, Theme.PlayBottom, Theme.RadiusSm, null, 0, null, 0, false, "Plus");
            plus.gameObject.AddComponent<FaceLight>().Top = Theme.PlayTop;
            plus.Size(26, 26);
            Cross(plus);
            // The pill is drawn 40 tall; the target round it is the full 48.
            var hit = Ui.Node("Hit", shell).Fill(0, -4, 0, -4);
            hit.IgnoreLayout();
            hit.MakePressable(_g.GoShop);
        }

        private static void Cross(RectTransform on)
        {
            foreach (var size in new[] { new Vector2(14, 4), new Vector2(4, 14) })
            {
                var arm = Ui.Box(on, Theme.TextPrimary, 2, "Arm");
                arm.rectTransform.IgnoreLayout();
                arm.rectTransform.PinCentre(Vector2.zero, size);
            }
        }
    }
}
