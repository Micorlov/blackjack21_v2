using System;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        static readonly string[] Tiers = { "Bronze","Silver","Gold","Platinum","Ruby","Diamond","Black" };

        static void MayaLine(RectTransform safe, RectTransform panel, GameController g, string key)
        {
            var source = safe.GetComponentInParent<AppRoot>()?.GetComponentInChildren<DealerActor>();
            if (source)
            {
                var row = Ui.HStack(panel,align:TextAnchor.MiddleCenter);
                W.Raw(row,source.texture,"ChallengeMaya").rectTransform.Size(Theme.Space48*3,Theme.Space48*3);
            }
            Note(panel,DealerActor.Caption(key));
            if (g.Club.Talk != 2 && g.State.SoundOn && g.State.VoiceOn && g.Services.Sound is UnitySoundService sound)
                sound.Comment(key);
        }

        static void Collection(GameController g, Overlays o, Action done)
        {
            o.Page((safe,close) =>
            {
                var host = new Dyn(Ui.VStack(Body(safe,close,"VIP & collection"),Theme.Md));
                int rev = 0;
                void Draw() => host.Update((++rev).ToString(),h =>
                {
                    var c = g.Club;
                    Title(h,"VIP · "+Tiers[c.VipTier]);
                    Note(h,"Each tier unlocks a card back and a one-time Club bank reward.");
                    for (int i=0;i<7;i++)
                    {
                        int k = i;
                        var row = W.Panel(h,Ui.Pad(Theme.Md),Theme.Sm);
                        Line(row,Tiers[i],"Level "+ClubProgress.VipLevels[i],i<=c.VipTier);
                        if (i>c.VipTier) continue;
                        var sample = Ui.HStack(row,Theme.Md,align:TextAnchor.MiddleCenter);
                        var img = Ui.Box(sample,Color.white,0);
                        img.sprite = Gfx.CardBack(i+8);
                        img.rectTransform.Size(Theme.Space48,Theme.Space48*1.45f);
                        Equip(g,row,i+8,Draw);
                        if ((c.VipClaims & (1<<i)) == 0)
                            Button(row,L("Collect")+" "+Prize(50*(i+1)),() => { g.ChangeClub(p => p.ClaimVip(k)); Draw(); },true);
                    }
                    Title(h,"Winning cards");
                    Note(h,"Win a round at any city table to add every card in your hands.");
                    foreach (var suit in BlackjackRules.Suits)
                    {
                        var panel = W.Panel(h,Ui.Pad(Theme.Md),Theme.Sm);
                        var cards = BlackjackRules.Ranks.Select(rank => new PlayingCard(rank,suit))
                            .Where(card => (c.Album & ClubProgress.Mark(card)) != 0).ToArray();
                        Goal(panel,new[]{"Spades","Hearts","Diamonds","Clubs"}[Array.IndexOf(BlackjackRules.Suits,suit)],cards.Length,13);
                        for (int n=0;n<cards.Length;n+=4)
                        {
                            var line = Ui.HStack(panel,Theme.Xs);
                            foreach (var card in cards.Skip(n).Take(4))
                                CardViews.Face(line,card,Theme.Space48,Theme.Space48*1.45f,false,g.State.FourColorDeck);
                        }
                    }
                });
                Draw();
            },done);
        }

        static void Academy(GameController g,Overlays o)
        {
            o.Page((safe,close) =>
            {
                var host = Body(safe,close,"Maya’s academy");
                Note(host,"Basic strategy for six decks, assuming enough chips for every move. The sweep pot, side bets and insurance are excluded. Automatic stands count as stands.");
                var decisions = g.Round.Reviews.SelectMany(Blackjack.Core.Academy.Explain).ToArray();
                if (decisions.Length == 0) { Note(host,"Finish a hand with a decision first."); return; }
                int correct = decisions.Count(d => d.Actual == d.Guide);
                Goal(host,"Recent accuracy · "+(100*correct/decisions.Length)+"%",correct,decisions.Length);
                foreach (var review in g.Round.Reviews)
                {
                    var tips = Blackjack.Core.Academy.Explain(review).ToArray();
                    if (tips.Length == 0) continue;
                    var panel = W.Panel(host,Ui.Pad(Theme.Md),Theme.Sm);
                    Title(panel, ReviewPage.Room(review.Table)+" · #"+review.Number);
                    foreach (var tip in tips)
                    {
                        Line(panel,"You · "+Move(tip.Actual),"Maya · "+Move(tip.Guide),tip.Actual == tip.Guide);
                        Note(panel,tip.Reason);
                    }
                    Button(panel,"Replay",() => ReviewPage.Replay(o,review,g.State.FourColorDeck));
                }
            });
        }
    }
}
