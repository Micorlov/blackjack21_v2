using System;
using Blackjack.Core;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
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
