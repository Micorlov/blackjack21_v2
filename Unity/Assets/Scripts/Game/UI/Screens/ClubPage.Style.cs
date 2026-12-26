using System;
using Blackjack.Core;
using Blackjack.Game.Services;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        public static Color Cloth(int index) => index switch
        {
            1 => new Color(.56f, 1f, .63f), 2 => new Color(.52f, .74f, 1f),
            3 => new Color(1f, .47f, .73f), _ => Color.white,
        };

        private static void Style(GameController g, Overlays o, Action done)
        {
            o.Page((safe, close) =>
            {
                var host = new Dyn(Ui.VStack(Body(safe, close, L("Style")), Theme.Md));
                int rev = 0;
                void Update(Func<ClubProgress, ClubProgress> change) { g.ChangeClub(change); Draw(); }
                void Draw() => host.Update((++rev).ToString(), h =>
                {
                    var c = g.Club;
                    var demo = W.Panel(h, Ui.Pad(Theme.Md), Theme.Sm, Theme.Gold);
                    var background = W.Raw(demo, Resources.Load<Texture2D>("Maya/Miami"), "ClothSample");
                    background.rectTransform.Size(null, Theme.Space48 * 3);
                    background.uvRect = new Rect(.15f, .26f, .7f, .4f);
                    background.color = Cloth(c.Felt);
                    var row = Ui.HStack(background.transform, Theme.Xs, align: TextAnchor.MiddleCenter).Fill();
                    foreach (var card in new[] { new PlayingCard("A","♠"), new PlayingCard("Q","♥"), new PlayingCard("8","♦"), new PlayingCard("5","♣") })
                        CardViews.Face(row, card, Theme.Space48, Theme.Space48 * 1.45f, false, g.State.FourColorDeck);
                    CardViews.Back(row, Theme.Space48, Theme.Space48 * 1.45f, false);
                    void Select(string label, int selected, Action<int> choose)
                    {
                        var options = Ui.HStack(h, Theme.Sm);
                        W.CircleIconButton(options, "chevron_left", () => choose((selected + 3) % 4), iconColor: Theme.Gold);
                        Ui.Text(options, label + " · " + (selected + 1) + "/4", Type.Title, Theme.TextPrimary,
                            TextAlignmentOptions.Center).rectTransform.FlexW();
                        W.CircleIconButton(options, "chevron_right", () => choose((selected + 1) % 4), iconColor: Theme.Gold);
                    }
                    Select(L("Felt"), c.Felt, n => Update(p => p with { Felt = n }));
                    Select(L("Back"), c.Back % 4, n => Update(p => p with { Back = n }));
                    void Switch(string label, bool enabled, Action click)
                    {
                        var item = Ui.HStack(h, Theme.Md).MinSize(null, Theme.MinTarget);
                        Ui.Text(item, label, Type.Body, Theme.Ivory).rectTransform.FlexW();
                        W.Switch(item, enabled, null);
                        item.MakePressable(click);
                    }
                    Switch(Loc.T("fourColorDeck"), g.State.FourColorDeck, () => { g.ToggleFourColorDeck(); Draw(); });
                    Switch(L("Simple"), c.SimpleFaces, () => Update(p => p with { SimpleFaces = !p.SimpleFaces }));
                    Switch(L("Motion"), c.ReducedMotion, () => Update(p => p with { ReducedMotion = !p.ReducedMotion }));
                    Switch(L("Coach"), c.Coach, () => Update(p => p with { Coach = !p.Coach }));
                    Button(h, L("Reset"), () =>
                    {
                        if (g.State.FourColorDeck) g.ToggleFourColorDeck();
                        Update(p => p with { Felt = 0, Back = 0, SimpleFaces = false, ReducedMotion = false });
                    });
                });
                Draw();
            }, done);
        }

        private static void Stories(GameController g, Overlays o, Action done)
        {
            var sound = g.Services.Sound as UnitySoundService;
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, Loc.T("meetMaya"));
                var page = new Dyn(Ui.VStack(h, Theme.Md));
                int rev = 0;
                void Draw() => page.Update((++rev).ToString(), host =>
                {
                    var c = g.Club;
                    var header = W.Panel(host, Ui.Pad(Theme.Lg), Theme.Sm);
                    for (int i = 0; i < 3; i++)
                    {
                        int mode = i;
                        Button(header, L("Talk" + i), () =>
                        {
                            if (sound) sound.SilenceVoice();
                            g.CheckShoes = false;
                            g.ChangeClub(p => p with { Talk = mode });
                            Draw();
                        }, c.Talk == i);
                    }
                    if (c.Talk == 2) return;
                    if (c.Highlight > 0)
                    {
                        Line(host, L("Best") + " · " + ReviewPage.Room(c.HighlightRoom), Prize(c.Highlight), true);
                        Button(host, L("Forget"), () =>
                        {
                            g.ChangeClub(p => p with { Highlight = 0, HighlightRoom = "" });
                            Draw();
                        });
                    }
                    int count = c.Talk == 1 ? 32 : 31;
                    Button(host, L("Story"), () => Postcards(Math.Min(c.Story, count - 1), count), true, "Postcards",
                        $"{Math.Min(c.Story, count)} / {count}");
                    Button(host, L("Chat"), Chat, false, "MayaChat");
                });

                void Speak(string key)
                {
                    if (sound && g.State.SoundOn && g.State.VoiceOn) sound.Comment(key);
                }

                void Stop() { if (sound) sound.SilenceVoice(); Draw(); }

                void Postcards(int index, int count)
                {
                    o.Page((s, back) =>
                    {
                        var card = new Dyn(Ui.VStack(Body(s, back, L("Story")), Theme.Md));
                        void Read(int n)
                        {
                            card.Update(n.ToString(), panel =>
                            {
                                var chapter = MayaMoments.Chapters[n];
                                var key = chapter.Key;
                                var choice = g.Club.Window;
                                if (key == "storyFriday" && choice != 0) key = choice == 1 ? "storyLamp" : "storySign";
                                int cell = chapter.Art == 6 && choice == 2 ? 7 : chapter.Art;
                                Line(panel, chapter.Title, $"{n + 1} / {count}");
                                Progress(panel, (float)(n + 1) / count);
                                var art = W.Raw(panel, Resources.Load<Texture2D>("Maya/MayaPostcards"), "Postcard");
                                art.uvRect = new Rect((cell % 2) * .5f + .004f, (3 - cell / 2) * .25f + .003f, .492f, .244f);
                                art.rectTransform.Size(null, Theme.Space48 * 4);
                                art.rectTransform.MakePressable(() => Speak(key));
                                var text = W.Panel(panel, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold);
                                Ui.Text(text, DealerActor.Caption(key), Type.Title, Theme.Ivory);
                                Speak(key);
                                void Advance(int window = 0)
                                {
                                    g.ChangeClub(p => p with { Story = Math.Max(p.Story, n + 1), Window = window == 0 ? p.Window : window });
                                    if (n + 1 == count) back(); else Read(n + 1);
                                }
                                if (key == "storyWindow")
                                {
                                    var answers = Ui.HStack(panel, Theme.Sm);
                                    Button(answers, L("Lamp"), () => Advance(1)).FlexW();
                                    Button(answers, L("Sign"), () => Advance(2)).FlexW();
                                }
                                var actions = Ui.HStack(panel, Theme.Sm);
                                if (n > 0) Button(actions, L("Previous"), () => Read(n - 1)).FlexW();
                                Button(actions, L(n + 1 == count ? "Done" : "Next"), () => Advance(), true, "StoryNext").FlexW();
                            });
                        }
                        Read(index);
                    }, Stop);
                }

                void Chat()
                {
                    o.Page((s, back) =>
                    {
                        var host = Body(s, back, L("Chat"));
                        var source = s.GetComponentInParent<AppRoot>()?.GetComponentInChildren<DealerActor>();
                        if (source)
                        {
                            var preview = Ui.HStack(host, align: TextAnchor.MiddleCenter);
                            W.Raw(preview, source.texture, "MayaPortrait").rectTransform.Size(Theme.Space48 * 4, Theme.Space48 * 4);
                        }
                        var dialog = new Dyn(Ui.VStack(host, Theme.Md));
                        int turns = 0;
                        void Reply(string key)
                        {
                            dialog.Update((++turns).ToString(), panel =>
                            {
                                var bubble = W.Panel(panel, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold);
                                Ui.Text(bubble, DealerActor.Caption(key), Type.Title, Theme.Ivory);
                                ((RectTransform)bubble.parent).MakePressable(() => Speak(key));
                                Speak(key);
                                void Ask(string question, string next) => Button(panel, L(question), () => Reply(next));
                                if (key == "mayaVegas") { Ask("Next", "mayaBow"); Ask("All52", "mayaQueen"); }
                                if (key == "mayaQueen") g.CheckShoes = true;
                                if (key == "mayaPostcards") { Ask("Who", "mayaWriting"); Ask("Write", "mayaLastLine"); }
                                if (key == "mayaHeart") Ask("Spade", "mayaSpade");
                                if (key == "mayaCoffees") Ask("Coffee", "mayaCoffee");
                                if (key != "mayaVegas") Ask("Vegas", "mayaVegas");
                                if (key != "mayaSand") Ask("Miami", "mayaSand");
                                if (key != "mayaPostcards") Ask("Story", "mayaPostcards");
                                if (g.Club.Talk == 1)
                                {
                                    if (key != "mayaHeart") Ask("Heart", "mayaHeart");
                                    if (key != "mayaCoffees") Ask("After", "mayaCoffees");
                                }
                            });
                        }
                        Reply("mayaVegas");
                    }, Stop);
                }
                Draw();
            }, done);
        }
    }
}
