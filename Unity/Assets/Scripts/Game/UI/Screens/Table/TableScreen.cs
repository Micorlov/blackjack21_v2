using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The table: header, dealer portrait, the felt, and the action panel for whichever phase is live.</summary>
    public sealed class TableScreen : ScreenView
    {
        private const float HeaderHeight = 56f;
        private const float PanelShare = 0.62f;
        private const float SheetShare = 0.72f;
        private MayaStage _stage;
        private LayoutElement _portrait;
        private CountUpText _balance;
        private Image _soundIcon;
        private const float HeaderIcon = 20f;
        private static readonly Color HeaderRing = Theme.Gold.WithAlpha(0.3f);

        private RectTransform _headerHost, _bannerHost, _panelScroll, _panelHost, _coachHost, _menuHost, _chatHost;
        private ScrollRect _panelScrollRect;
        private Dyn _header, _coach, _menu, _chat, _nameplate;
        private FeltView _felt;
        private TablePanels _panels;
        private RectTransform _content;
        private LayoutElement _reserve;
        private float _betPeak, _handPeak, _shownHeight = -1f, _lastPreferred = -1f;
        private RoundPhase _lastPhase;
        private int _lastShuffle = -1;
        private int _steadyFrames;
        /// <summary>Frames a phase and its controls' height must hold before that height is trusted.</summary>
        private const int SteadyFrames = 3;
        private string _peakKey;
        /// <summary>How fast the controls' room eases to a new height (per second): a gentle zoom, not a snap.</summary>
        private const float PanelEase = 10f;
        private AppState _state;

        // The hand's room outlives the screen (the betting controls differ by table, the hand's do not), so a table entered
        // later starts from the room a hand has already needed instead of shrinking the felt when the player's turn arrives.
        private static readonly Dictionary<string, float> HandPeaks = new Dictionary<string, float>();

        public TableScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("TableScreen", parent).Fill();
            _stage = MayaStage.Build(Root, G, true, HeaderHeight);
            _content = Ui.VStack(Root, 0, null, TextAnchor.UpperCenter, true, "Content").Fill();
            _headerHost = Ui.Box(_content, Theme.NavSurface, 0, "Header").rectTransform;
            _header = new Dyn(_headerHost);
            _portrait = Ui.Node("PortraitSpace", _content).Ensure<LayoutElement>();
            _bannerHost = Ui.Node("Banner", _content).IgnoreLayout();
            _bannerHost.PinTop(28, HeaderHeight);
            _nameplate = new Dyn(_bannerHost);

            _felt = new FeltView();
            _felt.Build(_content);

            // The bottom panel is content-sized but capped, and scrolls from the bottom if it ever outgrows the cap.
            _panelScroll = W.Scroll(_content, null, 0, true, true, out _panelScrollRect);
            _panelScroll.Ensure<LayoutElement>().flexibleHeight = 0;
            _panelHost = Ui.VStack(_panelScrollRect.content, 0, Ui.Pad(14, 8, 14, 12), TextAnchor.UpperCenter, true, "Panel");
            _coachHost = Ui.VStack(_panelHost, 0, null, TextAnchor.UpperLeft, true, "Coach");
            _coach = new Dyn(_coachHost);
            var phaseHost = Ui.VStack(_panelHost, 0, null, TextAnchor.UpperLeft, true, "Phase");
            _panels = new TablePanels(G, Overlays, phaseHost);
            // Holds the controls' room while the result sheet lies over the felt, so the table never grows and shrinks back.
            _reserve = Ui.Node("PanelReserve", _content).Ensure<LayoutElement>();
            _reserve.flexibleHeight = 0;
            _reserve.preferredHeight = 0;

            // Align with Back without taking space from the table name and balance.
            var sound = Ui.Node("TableSound", Root);
            var corner = Loc.IsRtl ? Vector2.one : Vector2.up;
            sound.Pin(corner, corner, new Vector2(Loc.IsRtl ? -Theme.Xs : Theme.Xs, -HeaderHeight), Vector2.one * Theme.MinTarget);
            sound.MakePressable(G.ToggleSound);
            W.Dot(sound, Theme.Xxxl, Theme.Panel.WithAlpha(.92f)).rectTransform.PinCentre(Vector2.zero, Vector2.one * Theme.Xxxl);
            _soundIcon = W.Icon(sound, "volume_up", HeaderIcon, Theme.Gold);
            _soundIcon.rectTransform.PinCentre(Vector2.zero, Vector2.one * HeaderIcon);

            _menuHost = Ui.Node("Menu", Root).Fill();
            _menu = new Dyn(_menuHost);
            _chatHost = Ui.Node("Chat", Root).Fill();
            _chat = new Dyn(_chatHost);
        }

        private const float MinPortrait = 96f;
        private bool _betShort;
        private float _nextAdCheck;

        public override void Refresh(AppState s)
        {
            _state = s;
            var r = s.Round;
            _soundIcon.sprite = Icons.Get(s.SoundOn ? "volume_up" : "volume_off");
            _soundIcon.color = s.SoundOn ? Theme.Gold : Theme.Ivory;
            if (_lastShuffle >= 0 && _lastShuffle != G.ShuffleCount)
                ShuffleFan.Show(Root, s.Club);
            _lastShuffle = G.ShuffleCount;
            _header.Update($"{r.Stake?.Key}|{s.TableChatOpen}|{s.TableMenuOpen}|{Loc.Code}", h => BuildHeader(h, s));
            _balance.SetValue(r.Chips);
            _nameplate.Update($"{r.Stake?.Key}|{r.Duel.You}|{r.Duel.Maya}|{Loc.Code}", h => BuildNameplate(h, r));
            _stage.Refresh(r);
            _felt.Refresh(s);
            _coach.Update($"{s.TutorialRoundsSeen}|{s.TutorialDismissed}|{r.Phase}|{Loc.Code}|{r.Stake?.Key}", h => CoachCard.Build(h, s, G, Overlays));
            _panels.Refresh(s);
            _menu.Update($"menu{s.TableMenuOpen}{s.SoundOn}", h => { if (s.TableMenuOpen) BuildMenu(h); });
            _chat.Update($"chat{s.TableChatOpen}|{string.Join(",", s.ChatMessages.Select(m => m.Id))}", h => { if (s.TableChatOpen) BuildChat(h, s); });
        }

        public override void Tick()
        {
            _felt.Tick();
            if (_state == null) return;
            _stage.CheckForComment(Overlays.Any);
            // A rewarded video can finish loading after the table is drawn; the broke button switches to it when it does.
            if (Time.unscaledTime >= _nextAdCheck)
            {
                _nextAdCheck = Time.unscaledTime + 5f;
                _panels.Refresh(_state);
            }
            // The controls are capped at a share of the screen and scroll from the bottom if they ever outgrow it. Their
            // room is held per stretch of play: one height while betting and one for the whole hand (the tallest each has
            // needed at this table and coach), so the felt never rescales mid-hand. Between the two it eases rather than
            // snaps, a slow zoom in as the cards come out and back out for the next bet.
            var total = _content.rect.height;
            var phase = _state.Round.Phase;
            var settled = phase == RoundPhase.Settlement;
            var betting = phase == RoundPhase.Betting;
            var preferred = LayoutUtility.GetPreferredHeight(_panelScrollRect.content);
            var coached = !_state.TutorialDismissed && _state.TutorialRoundsSeen < Tutorial.Rounds;
            var handKey = $"{coached}|{total:0}";
            var key = $"{_state.Round.Stake?.Key}|{handKey}";
            if (key != _peakKey)
            {
                _peakKey = key;
                _betPeak = 0f;
                _handPeak = HandPeaks.TryGetValue(handKey, out var known) ? known : 0f;
                _shownHeight = _lastPreferred = -1f;
                _steadyFrames = 0;
            }
            // The rebuy buttons of a short stack leave with it, and so does the room they took.
            var shortStack = _state.Round.Chips < (_state.Round.Stake?.Min ?? 0);
            if (betting && shortStack != _betShort)
            {
                _betShort = shortStack;
                _betPeak = 0f;
                _steadyFrames = 0;
            }
            // Right after a phase change the layout still reports the old controls, and replaced controls are destroyed only
            // at the end of the frame, so a height only counts once the phase and the height have held for a few frames.
            _steadyFrames = phase == _lastPhase && Mathf.Approximately(preferred, _lastPreferred) ? _steadyFrames + 1 : 0;
            _lastPhase = phase;
            _lastPreferred = preferred;
            var steady = _steadyFrames >= SteadyFrames;
            if (steady && betting) _betPeak = Mathf.Max(_betPeak, preferred);
            else if (steady && !settled) _handPeak = Mathf.Max(_handPeak, preferred);
            // The player's own turn comes after the seats' and is the tallest, so the first hand measures it up front
            // instead of the felt shrinking when that turn arrives.
            if (!betting && !settled && _handPeak <= 0f && _state.Round.Hands.Count > 0 && _state.Round.DealerHand.Count > 0)
                _handPeak = MeasureOwnTurn(_state);
            if (steady && betting) _betPeak = Mathf.Max(_betPeak, preferred);
            else if (steady && !settled) _handPeak = Mathf.Max(_handPeak, preferred);
            HandPeaks[handKey] = _handPeak;
            var cap = total * PanelShare;
            var held = betting ? _betPeak : _handPeak;
            var target = Mathf.Min(held > 0f ? held : preferred, cap);
            _shownHeight = _shownHeight < 0f ? target : Mathf.Lerp(_shownHeight, target, 1f - Mathf.Exp(-PanelEase * Time.unscaledDeltaTime));
            if (Mathf.Abs(_shownHeight - target) < 0.5f) _shownHeight = target;
            // While it eases taller the controls (anchored to the bottom) are revealed from the top for a moment.
            var room = _shownHeight;
            // Layout 07 gives Maya 15% of the remaining felt without resizing the controls.
            var playHeight = total - HeaderHeight - room;
            var basePortrait = Mathf.Min(_content.rect.width * .54f, (total - HeaderHeight) * .30f,
                playHeight * .39f);
            var portrait = Mathf.Lerp(Mathf.Max(Theme.Space48, basePortrait), playHeight, .15f);
            // On a small phone the felt comes first: below this its names and totals run into each other.
            portrait = Mathf.Min(portrait, Mathf.Max(MinPortrait, playHeight - FeltView.ReadableHeight));
            _stage.Layout(_content.rect.width, portrait);
            _portrait.preferredHeight = portrait;
            _bannerHost.PinTop(24, HeaderHeight + portrait + Theme.Xs);
            _bannerHost.gameObject.SetActive(!_stage.ShowingCaption);
            var layout = _panelScroll.Ensure<LayoutElement>();
            layout.preferredHeight = settled ? Mathf.Min(preferred, total * SheetShare) : room;
            var height = layout.preferredHeight;
            // Holds the hand's room while the result sheet lies over the felt.
            var reserve = settled ? _shownHeight : 0f;
            if (!Mathf.Approximately(_reserve.preferredHeight, reserve))
            {
                _reserve.preferredHeight = reserve;
                LayoutRebuilder.MarkLayoutForRebuild(_content);
            }
            // The result sheet lies over the felt, as on the design: the table keeps its size behind it.
            if (layout.ignoreLayout != settled)
            {
                layout.ignoreLayout = settled;
                LayoutRebuilder.MarkLayoutForRebuild(_content);
            }
            if (!settled) return;
            _panelScroll.anchorMin = new Vector2(0, 0);
            _panelScroll.anchorMax = new Vector2(1, 0);
            _panelScroll.pivot = new Vector2(0.5f, 0);
            _panelScroll.anchoredPosition = Vector2.zero;
            _panelScroll.sizeDelta = new Vector2(0, height);
        }

        /// <summary>How tall the controls are on the player's own turn, built once out of sight and thrown away.</summary>
        private float MeasureOwnTurn(AppState s)
        {
            var own = s with { Round = s.Round with { Phase = RoundPhase.Playing } };
            var probe = Ui.VStack(_panelScrollRect.content.parent, 0, Ui.Pad(14, 8, 14, 12), TextAnchor.UpperCenter, true, "TurnProbe");
            probe.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
            probe.anchorMin = probe.anchorMax = new Vector2(0, 1);
            probe.pivot = new Vector2(0, 1);
            probe.sizeDelta = new Vector2(_panelScrollRect.content.rect.width, 0);
            CoachCard.Build(Ui.VStack(probe, 0, null, TextAnchor.UpperLeft, true, "Coach"), own, G, Overlays);
            new TablePanels(G, Overlays, Ui.VStack(probe, 0, null, TextAnchor.UpperLeft, true, "Phase")).Refresh(own);
            LayoutRebuilder.ForceRebuildLayoutImmediate(probe);
            var height = LayoutUtility.GetPreferredHeight(probe);
            Object.Destroy(probe.gameObject);
            return height;
        }

        // ---- header ---------------------------------------------------------------------------------

        private void BuildHeader(RectTransform host, AppState s)
        {
            var r = s.Round;
            var stake = r.Stake;
            var row = Ui.HStack(host, Theme.Xs, Ui.Pad(Theme.Xs, Theme.Xs), TextAnchor.MiddleCenter, false, "HeaderRow");
            row.Fill();
            W.IconButton(row, W.BackIcon, G.ExitTable);

            var col = Ui.VStack(row, 0, null, TextAnchor.MiddleCenter, true);
            col.FlexW();
            Ui.Text(col, stake == null ? "" : LobbyScreen.TitleOf(stake), Type.Title, Theme.Ivory, TextAlignmentOptions.Center, false).Shrink();
            if (stake != null)
                Ui.Text(col, $"${TableCatalog.FormatChips(stake.Min)} – ${TableCatalog.FormatChips(stake.Max)}", Type.Numeral(Type.Floor, bold: false),
                    Theme.Gold, TextAlignmentOptions.Center, false);

            W.ChipDisc(row, Theme.ChipYellow, 24);
            var chips = Ui.Text(row, "", Type.Title, Theme.Gold, TextAlignmentOptions.Right, false).Shrink();
            _balance = CountUpText.Make(chips, s.Round.Chips, "$");
            W.IconButton(row, "chat", G.ToggleTableChat);
            W.IconButton(row, "more_vert", G.ToggleTableMenu);
            _headerHost.Size(null, HeaderHeight);
        }

        // Turn guidance stays with the controls. Maya’s captions replace her name.
        private static void BuildNameplate(RectTransform host, RoundState r)
        {
            var line = Ui.HStack(host, 0, null, TextAnchor.MiddleCenter, false, "PhaseLine");
            line.Fill();
            var row = FeltBits.Pill(line, Theme.ShellBlack.WithAlpha(.95f), out _, Theme.Gold.WithAlpha(0.35f), "Phase", Theme.Md, Theme.Xxs);
            var duel = r.Stake?.Key == "headsup";
            Ui.Text(row, duel ? DuelLabel(r.Duel) : "Maya", Type.Caption, duel ? Theme.Gold : Theme.Ivory,
                TextAlignmentOptions.Center, false);
        }

        public static string DuelLabel(DuelScore d) =>
            $"{Loc.T("orderYou")}  {d.You} – {d.Maya}  Maya";

        // ---- menu and chat ----------------------------------------------------------------------------

        private void BuildMenu(RectTransform host)
        {
            var scrim = Ui.Box(host, Color.clear, 0, "Scrim");
            scrim.rectTransform.Fill();
            scrim.raycastTarget = true;
            scrim.rectTransform.MakePressable(G.ToggleTableMenu);

            var card = Ui.Card(host, Theme.TileFoot, Theme.RadiusXl, Theme.Gold, 2, Ui.Pad(Theme.Sm), 0, true, "TableMenu");
            card.gameObject.AddComponent<FaceLight>().Top = Theme.PageLit;
            var outer = (RectTransform)card.parent;
            // Under its own button, which a right-to-left language puts on the left.
            outer.anchorMin = outer.anchorMax = outer.pivot = Loc.IsRtl ? Vector2.up : Vector2.one;
            outer.anchoredPosition = new Vector2(Loc.IsRtl ? Theme.Md : -Theme.Md, -HeaderHeight);
            outer.sizeDelta = new Vector2(260, 0);
            outer.FitContent();
            outer.GetComponent<Image>().raycastTarget = true;
            MenuRow(card, "style", Loc.T("howToPlayLabel"), () => { G.ToggleTableMenu(); HowToPlaySheet.Show(Overlays); });
            MenuRow(card, _state.SoundOn ? "volume_up" : "volume_off", Loc.T("soundEffectsLabel"), G.ToggleSound, _state.SoundOn);
            MenuRow(card, "chat", Loc.Or("tableChat", "Table chat"), G.ToggleTableChat);
            W.Divider(card, Color.white.WithAlpha(0.12f));
            MenuRow(card, "close", Loc.Or("leaveTable", "Leave Table"), G.ExitTable, null, Theme.LoseOnFelt);
        }

        private static void MenuRow(RectTransform menu, string icon, string label, System.Action onTap, bool? on = null, Color? ink = null)
        {
            var row = Ui.HStack(menu, Theme.Md, Ui.Pad(Theme.Sm, 0), TextAnchor.MiddleLeft, false, "Menu_" + icon);
            row.MinSize(null, 52);
            W.Icon(row, icon, 22, ink ?? Theme.Gold);
            Ui.Text(row, label, Type.Title, ink ?? Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
            if (on.HasValue) W.Switch(row, on.Value, null);
            row.MakePressable(onTap);
        }

        private void BuildChat(RectTransform host, AppState s)
        {
            var scrim = Ui.Box(host, Theme.Scrim.WithAlpha(0.5f), 0, "Scrim");
            scrim.rectTransform.Fill();
            scrim.raycastTarget = true;
            scrim.rectTransform.MakePressable(G.ToggleTableChat);

            var sheet = Ui.Card(host, Theme.TileFoot, Theme.RadiusXxl, Theme.Gold, 2, Ui.Pad(Theme.Lg, Theme.Sm, Theme.Lg, Theme.Xxl), 0, true, "Sheet");
            sheet.gameObject.AddComponent<FaceLight>().Top = Theme.PageLit;
            var outer = (RectTransform)sheet.parent;
            outer.anchorMin = new Vector2(0, 0); outer.anchorMax = new Vector2(1, 0); outer.pivot = new Vector2(0.5f, 0);
            outer.offsetMin = outer.offsetMax = Vector2.zero;
            outer.FitContent();
            outer.GetComponent<Image>().raycastTarget = true;
            sheet.GetComponent<Image>().raycastTarget = true;

            W.Grip(sheet);
            sheet.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            Ui.Spacer(sheet, 10);

            var atTable = Roster.TableSeats(s.Friends, s.Round.Stake?.Key).Count + 1;
            var head = Ui.HStack(sheet, Theme.Sm, null, TextAnchor.LowerLeft, false);
            Ui.Text(head, Loc.Or("tableChat", "Table chat"), 28, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Left, false);
            Ui.Text(head, Loc.Or("atTheTable", "{n} at the table", ("n", atTable)), 13, Theme.TextFaint, FontKind.Text, TextAlignmentOptions.Left, false);
            Ui.Spacer(sheet, 12);

            var list = Ui.VStack(sheet, 10, null, TextAnchor.UpperLeft, true, "Messages");
            if (s.ChatMessages.Count == 0)
                Ui.Text(list, Loc.Or("noTableTalk", "No table talk yet — say GG below."), 15, Theme.TextFaint, FontKind.Text, TextAlignmentOptions.Center, true);
            foreach (var m in s.ChatMessages) ChatBubble(list, m);
            Ui.Spacer(sheet, 6);

            // Two rows: five in one squeezed the longer texts against the edges of their pills on a narrow phone.
            var first = Ui.HStack(sheet, Theme.Sm, null, TextAnchor.MiddleCenter, false);
            Ui.Spacer(sheet, Theme.Sm);
            var second = Ui.HStack(sheet, Theme.Sm, null, TextAnchor.MiddleCenter, false);
            for (var i = 0; i < GameController.Reactions.Length; i++)
            {
                var reaction = GameController.Reactions[i];
                var pills = i < 3 ? first : second;
                var pill = Ui.Card(pills, Theme.Gold.WithAlpha(0.1f), Theme.RadiusPill, Theme.Gold.WithAlpha(0.35f), 1, Ui.Pad(14, 10), 0, true, "Reaction");
                var shell = (RectTransform)pill.parent;
                shell.MinSize(Theme.MinTarget, Theme.MinTarget);
                pill.MinSize(null, Theme.MinTarget - 2f);
                pill.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
                Ui.Text(pill, reaction, 13, Theme.Gold, FontKind.Bold, TextAlignmentOptions.Center, false);
                shell.MakePressable(() => G.SendChatMessage(reaction));
                shell.GetComponent<Image>().raycastTarget = true;
            }
        }

        private static void ChatBubble(RectTransform parent, ChatMessage m)
        {
            var self = m.Name == "You";
            var row = Ui.HStack(parent, 0, null, self ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, false);
            var bubble = Ui.Card(row, self ? Theme.Gold.WithAlpha(0.14f) : Color.white.WithAlpha(0.07f), Theme.RadiusMd,
                self ? Theme.Gold.WithAlpha(0.3f) : Color.white.WithAlpha(0.1f), 1, Ui.Pad(13, 9), 2, false, "Bubble");
            Ui.Text(bubble, m.Name, 12, self ? Theme.Gold : Theme.TextMuted, FontKind.Bold, TextAlignmentOptions.Left, false);
            Ui.Text(bubble, m.Text, 15, Theme.TextPrimary, FontKind.Text, TextAlignmentOptions.Left, true);
        }
    }
}
