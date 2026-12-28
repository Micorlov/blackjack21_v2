using Blackjack.Game;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    /// <summary>What happens to chips, prizes and online play when the player leaves, the app closes or the network drops midway.</summary>
    public class InterruptionTests
    {
        private Rig _rig;

        [TearDown] public void TearDown() { _rig?.Dispose(); _rig = null; }

        private void Deal(TableStake stake, params string[] shoe)
        {
            _rig = new Rig(seed: 6);
            _rig.C.Set(s => s with { TutorialDismissed = true });
            _rig.C.EnterTable(stake);
            _rig.C.UseShoe(T.Stacked(shoe));
            _rig.C.PlaceBet(100);
            _rig.C.DealRound();
        }

        private static readonly TableStake HeadsUp = TableCatalog.ByKey("headsup");

        // ---- leaving mid-hand

        [Test]
        public void LeavingOnTheHerosTurn_standsAndSettles_ratherThanSwallowingTheBet()
        {
            Deal(HeadsUp, "10", "9", "10", "7");
            var before = _rig.Round.Chips + 100;
            var xp = _rig.C.State.Meta.Xp;
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            _rig.C.ToggleTableMenu();
            _rig.C.ExitTable();
            Assert.AreEqual(before + 100, _rig.Round.Chips, "19 beats 17");
            Assert.AreEqual(1, _rig.Round.Stats.HandsPlayed);
            Assert.Greater(_rig.C.State.Meta.Xp, xp, "the hand counts even if another is never played");
            Assert.IsFalse(_rig.C.State.TableMenuOpen, "the menu does not wait at the next table");
            _rig.Advance(10);
            Assert.AreEqual(1, _rig.Round.Stats.HandsPlayed, "settled once");
        }

        [Test]
        public void LeavingWhileTheOthersPlay_settlesTheHand()
        {
            Deal(T.Bronze, "10", "8", "10", "8", "10", "8", "10", "8", "10", "9", "10", "7");
            Assert.AreEqual(RoundPhase.Npcs, _rig.Round.Phase);
            _rig.C.ExitTable();
            Assert.AreEqual(1, _rig.Round.Stats.HandsPlayed);
            Assert.Greater(_rig.Round.RoundNet, 0);
        }

        [TestCase("K", -100)]
        [TestCase("6", 100)]
        public void LeavingOnTheInsuranceOffer_declinesItAndSettlesOnce(string hole, int net)
        {
            Deal(HeadsUp, "10", "9", "A", hole);
            var before = _rig.Round.Chips + 100;
            Assert.AreEqual(RoundPhase.Insurance, _rig.Round.Phase);
            _rig.C.ExitTable();
            Assert.AreEqual(before + net, _rig.Round.Chips);
            Assert.AreEqual(1, _rig.Round.Stats.HandsPlayed);
        }

        [Test]
        public void ASaveMadeMidHand_givesTheBetBack()
        {
            Deal(HeadsUp, "10", "9", "10", "7");
            var before = _rig.Round.Chips + 100;
            _rig.C.ToggleSound();
            _rig.C.OnAppPaused();
            Assert.AreEqual(before, _rig.Store.Saved.Chips);
        }

        // ---- events

        [Test]
        public void ClosingTheAppOnAnEventsLastResult_keepsThePrize()
        {
            _rig = new Rig(seed: 6);
            var c = _rig.C;
            var own = _rig.Round.Chips;
            var e = GameEvents.ByKey("double");
            c.StartEvent(e);
            c.Set(s => s with { TutorialDismissed = true, Round = s.Round with { Chips = 1900 } });
            c.UseShoe(T.Stacked("10", "9", "10", "7"));
            c.PlaceBet(100);
            c.DealRound();
            c.PlayerStand();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement));
            Assert.AreEqual(2000, _rig.Round.Chips);
            c.FlushSave();
            Assert.IsNull(_rig.Store.Saved.Meta.Tournament);
            Assert.AreEqual(own + e.Prizes[0], _rig.Store.Saved.Chips);
        }

        [Test]
        public void ADealerNatural_costsTheTournamentSeatsTheirBetsToo()
        {
            var run = new TournamentRun(5, 1000, new[] { 1000, 40 });
            var settled = new RoundState { DealerHand = T.Cards("K", "A"), NpcSeats = new[] { new NpcSeat(100), new NpcSeat(50) } };
            CollectionAssert.AreEqual(new[] { 900, 0 }, Tournament.AfterHand(run, settled).BotStacks);
        }

        // ---- the table

        [Test]
        public void TheTurnClockWaits_whileAPageCoversTheTable()
        {
            Deal(HeadsUp, "10", "9", "10", "7");
            _rig.Advance(1);
            _rig.C.OnOverlay("sheet_how_to_play");
            _rig.Advance(GameController.TurnSeconds + 5);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            _rig.C.OnOverlay(null);
            _rig.Advance(GameController.TurnSeconds);
            Assert.AreNotEqual(RoundPhase.Playing, _rig.Round.Phase);
        }

        [Test]
        public void DealAgain_stillDeals_afterTheLowChipsOfferWasDismissed()
        {
            _rig = new Rig(seed: 6);
            _rig.Ads.RewardedReady = true;
            _rig.C.Set(s => s with { Screen = AppScreen.Table, TutorialDismissed = true,
                Round = s.Round with { Stake = T.Bronze, Chips = T.Bronze.Min * 2, LastBet = T.Bronze.Min } });
            _rig.C.NextHandAndRebet();
            Assert.AreEqual(RoundPhase.Betting, _rig.Round.Phase, "the offer opens instead of a deal");
            _rig.C.NextHandAndRebet();
            Assert.AreNotEqual(RoundPhase.Betting, _rig.Round.Phase);
        }

        [Test]
        public void ChoosingABackInTheShop_replacesTheOnePickedInTheClub()
        {
            _rig = new Rig();
            _rig.C.ChangeClub(c => c with { Back = 2 });
            _rig.C.ChooseCardBack(CardBacks.Default);
            Assert.AreEqual(0, _rig.C.Club.Back);
        }

        // ---- online

        [Test]
        public void StartingOffline_connectsOnceTheNetworkIsBack()
        {
            _rig = new Rig(boot: true, online: false);
            Assert.IsFalse(_rig.C.State.SocialReady);
            _rig.Social.Online = true;
            _rig.Advance(61);
            Assert.IsTrue(_rig.C.State.SocialReady);
        }

        [Test]
        public void SigningOut_startsAFreshGuestSession()
        {
            _rig = new Rig(boot: true);
            _rig.C.Set(s => s with { SignedIn = true, DisplayName = "Alex" });
            _rig.Social.Online = false;
            _rig.C.SignOutUser();
            Assert.IsNull(_rig.C.State.GroupCode);
            Assert.IsNull(_rig.C.State.HeroUid);
            Assert.IsFalse(_rig.C.State.SocialReady);
            _rig.Social.Online = true;
            _rig.Advance(61);
            Assert.IsTrue(_rig.C.State.SocialReady);
        }

        [Test]
        public void AnInviteThatOpenedTheApp_isFollowed_evenFromAnotherGroup()
        {
            _rig = new Rig(boot: true, online: false);
            _rig.C.HandleIncomingLink(InviteLink.UriFor("K7Q2XM"));
            _rig.Social.Online = true;
            _rig.Advance(61);
            CollectionAssert.AreEqual(new[] { "K7Q2XM" }, _rig.Social.Joins);
            Assert.AreEqual("K7Q2XM", _rig.C.State.GroupCode);
        }

        [Test]
        public void AnInviteToAGroupThatIsGone_isTriedOnce()
        {
            _rig = new Rig(boot: true);
            _rig.Social.JoinAnswer = JoinResult.NotFound;
            _rig.C.Set(s => s with { PendingJoinCode = "K7Q2XM" });
            _rig.C.OnAppResumed();
            _rig.C.OnAppResumed();
            Assert.AreEqual(1, _rig.Social.Joins.Count);
        }

        [Test]
        public void ADeletionGivenUpOn_isRefusedWhenItWakesUpLater()
        {
            _rig = new Rig(boot: true);
            _rig.Social.StartCommit = false;
            _rig.Social.DeferCloud = true;
            DeleteOutcome? outcome = null;
            _rig.C.DeleteAccountAndData(o => outcome = o);
            _rig.Advance(26);
            Assert.AreEqual(DeleteOutcome.CloudFailed, outcome);
            Assert.IsFalse(_rig.Social.Commit(), "the player was told nothing was deleted");
        }
    }
}
