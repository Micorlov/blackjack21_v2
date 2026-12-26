using System;
using System.Linq;
using Blackjack.Core;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        static void CustomTable(GameController g,Overlays o)
        {
            o.Page((safe,close) =>
            {
                var host = new Dyn(Ui.VStack(Body(safe,close,"Practice table"),Theme.Md));
                int hands = 2, decks = 6, rev = 0, seed = 0;
                bool soft17 = false;
                string[] moves = null;
                void NewDeal()
                {
                    seed = g.PracticeSeed();
                    moves = Enumerable.Repeat("",hands).ToArray();
                    Deal();
                }
                void Setup() => host.Update((++rev).ToString(),h =>
                {
                    Title(h,"Hands");
                    var sizes = Ui.HStack(h,Theme.Sm);
                    foreach (int n in new[]{1,2,3})
                        Button(sizes,n.ToString(),() => { hands = n; Setup(); },n==hands).FlexW();
                    Title(h,"Decks");
                    var counts = Ui.HStack(h,Theme.Sm);
                    foreach (int n in new[]{1,2,6,8})
                        Button(counts,n.ToString(),() => { decks = n; Setup(); },n==decks).FlexW();
                    Title(h,"Dealer on soft 17");
                    var options = Ui.HStack(h,Theme.Sm);
                    Button(options,Move('S'),() => { soft17 = false; Setup(); },!soft17).FlexW();
                    Button(options,Move('H'),() => { soft17 = true; Setup(); },soft17).FlexW();
                    Note(h,"100 practice chips per hand. Play each seat in order against one dealer. Split is available in single-hand play.");
                    Button(h,Loc.T("gameDeal"),NewDeal,true,"CustomDeal");
                });
                void Deal() => host.Update((++rev).ToString(),h =>
                {
                    var rng = new System.Random(seed);
                    var r = hands == 1 ? ClubGames.Play(new Shoe(rng,Shoe.Build(decks,rng)),moves[0],soft17) :
                        SharedTable.Play(seed,moves,decks,soft17);
                    Line(h,decks+" deck"+(decks == 1 ? "" : "s"),soft17 ? "Hits soft 17" : "Stands on 17");
                    Board(g,h,r);
                    if (r.Phase == RoundPhase.Settlement)
                    {
                        Line(h,"Practice result",r.RoundNet.ToString("+0;-0;0"));
                        Button(h,L("Next"),NewDeal,true);
                        Button(h,"Change rules",Setup);
                    }
                    else Actions(h,r,m => { moves[hands == 1 ? 0 : r.ActiveHandIndex] += m; Deal(); });
                });
                Setup();
            });
        }

        static void Eliminate(GameController g,Overlays o)
        {
            o.Page((safe,close) =>
            {
                var host = new Dyn(Ui.VStack(Body(safe,close,"Elimination"),Theme.Md));
                int rev = 0;
                var game = new Knockout(g.PracticeSeed());
                var names = new[]{"You","Mia · CPU","Sam · CPU","Priya · CPU"};
                string moves = "";
                void Draw() => host.Update((++rev).ToString(),h =>
                {
                    var r = game.Play(moves);
                    bool settled = r.Phase == RoundPhase.Settlement;
                    if (settled) game.Finish(moves);
                    int[] order = Enumerable.Range(0,4).OrderByDescending(i => i != game.Out).ThenByDescending(i => game.Scores[i]).ToArray();
                    Line(h,"Practice chips","Round "+(game.Round+(settled ? 0 : 1))+" / 6");
                    foreach (int i in order) Line(h,names[i],i==game.Out ? "Out" : game.Scores[i].ToString(),i == 0);
                    if (game.Finished) Title(h,game.Out == 0 ? "Eliminated" : order[0] == 0 ? "You win" : names[order[0]]+" wins");
                    Board(g,h,r);
                    if (!settled) Actions(h,r,m => { moves += m; Draw(); });
                    else Button(h,game.Finished ? "Play again" : L("Next"),() =>
                    {
                        if (game.Finished) game = new Knockout(g.PracticeSeed());
                        moves = "";
                        Draw();
                    },true);
                    Note(h,"Same six deals for everyone. The lowest score exits after hand three. Ties favor the earlier seat, starting with you.");
                });
                Draw();
            });
        }
    }
}
