using System;
using Blackjack.Core;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        public static void SideOptions(GameController g, Overlays o)
        {
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, "Side bet");
                Note(h, "Optional · 25 play chips for this deal only. Pays separately, even if you split or lose. Odds show profit.");
                void Pick(SideGame game) { g.ChooseSide(game); close(); }
                Button(h, "No side bet", () => Pick(SideGame.None), g.Round.Side == SideGame.None);
                Button(h, "Perfect Pairs", () => Pick(SideGame.Pairs), g.Round.Side == SideGame.Pairs);
                Note(h, "Your first two cards must match in rank.");
                Line(h, "Same suit", "25 to 1");
                Line(h, "Same color, different suits", "12 to 1");
                Line(h, "Mixed colors", "6 to 1");
                Button(h, "21+3", () => Pick(SideGame.Three), g.Round.Side == SideGame.Three);
                Note(h, "Your first two cards and Maya’s face-up card. Only the highest match pays.");
                Line(h, "Suited trips", "100 to 1");
                Line(h, "Straight flush", "40 to 1");
                Line(h, "Three of a kind", "30 to 1");
                Line(h, "Straight", "10 to 1");
                Line(h, "Flush", "5 to 1");
            });
        }

        static void Passport(GameController g, Overlays o, Action done)
        {
            o.Page((safe, close) =>
            {
                var host = new Dyn(Ui.VStack(Body(safe, close, "Passport & pace"), Theme.Md));
                int revision = 0;
                void Draw() => host.Update((++revision).ToString(), h =>
                {
                    Title(h, "Table pace");
                    Note(h, "Changes how quickly seats and Maya play. Voice calls still finish. Your timer stays the same.");
                    var speeds = new[] { "Normal", "Relaxed", "Fast" };
                    foreach (int i in new[] {1, 0, 2})
                        Button(h, speeds[i], () => { g.ChangeClub(c => c with { Speed = i }); Draw(); }, g.Club.Speed == i);
                    Title(h, "City stamps");
                    string[] names = {"Miami", "Las Vegas", "Monaco", "Dubai"};
                    string[] goals = {"Bronze or Heads-Up wins", "Silver blackjacks", "Trio sweeps", "VIP wins"};
                    for (int i = 0; i < 4; i++)
                    {
                        var panel = W.Panel(h, Ui.Pad(Theme.Md), Theme.Sm);
                        bool earned = g.Club.Stamps[i] >= ClubProgress.Targets[i];
                        var row = Ui.HStack(panel, Theme.Md);
                        var sample = Ui.Box(row, Color.white, 0, "CityBack");
                        sample.sprite = Gfx.CardBack(i+4);
                        sample.rectTransform.Size(Theme.Space48, Theme.Space48*1.45f);
                        var text = Ui.VStack(row, Theme.Xs).FlexW();
                        Title(text, names[i]);
                        Note(text, earned ? "Stamped" : goals[i]);
                        Goal(panel, "Progress", g.Club.Stamps[i], ClubProgress.Targets[i]);
                        if (earned) Equip(g, panel, i+4, Draw);
                    }
                });
                Draw();
            }, done);
        }

        static void Equip(GameController g, Transform h, int style, Action draw) =>
            Button(h, g.Club.Back == style ? "In use" : "Use this back", () =>
            {
                g.ChangeClub(c => c with { Back = style });
                draw();
            }, g.Club.Back == style);
    }
}
