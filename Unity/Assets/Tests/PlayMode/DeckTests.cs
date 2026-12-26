using System.Collections;
using Blackjack.Core;
using Blackjack.Game.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Blackjack.PlayTests
{
    public class DeckTests
    {
        [UnityTest]
        public IEnumerator FaceAndBackGallery()
        {
            var stage = Shots.Create(1584, 408, 2);
            try
            {
                yield return null;
                var samples = new[] { new PlayingCard("A", "♠"), new PlayingCard("8", "♥"),
                    new PlayingCard("J", "♣"), new PlayingCard("Q", "♦"), new PlayingCard("K", "♠") };
                for (int i = 0; i <= samples.Length; i++)
                {
                    var card = i == samples.Length ? CardViews.Back(stage.Root.Safe, 96, 140) :
                        CardViews.Face(stage.Root.Safe, samples[i], 96, 140);
                    card.PinCentre(new Vector2((i - 2.5f) * 112, 0), new Vector2(96, 140));
                }
                yield return Shots.Capture(stage, "examples", 3, .1f);
                Assert.IsNotNull(stage.Root.Safe.Find("CardBack/Anim/Back").GetComponent<Image>().sprite);
            }
            finally { Shots.Destroy(stage); }
        }

        [UnityTest]
        public IEnumerator AllFacesRenderAtHandAndSeatSizes()
        {
            foreach (var compact in new[] { false, true })
            {
                float w = compact ? 48 : 96;
                float h = w * 1.45f;
                float dx = w * 1.125f, dy = w * 1.58f;
                var stage = Shots.Create((int)(26 * dx), Mathf.RoundToInt(8 * dy));
                try
                {
                    yield return null;
                    var grid = Ui.Node("Deck", stage.Root.Safe);
                    grid.PinCentre(Vector2.zero, new Vector2(dx * 13, dy * 4));
                    grid.localScale = Vector3.one * (2 / stage.Root.Canvas.scaleFactor);
                    for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 13; col++)
                    {
                        var card = new PlayingCard(BlackjackRules.Ranks[(col + 12) % 13], BlackjackRules.Suits[row]);
                        var face = CardViews.Face(grid, card, w, h, fourColor: compact);
                        face.PinCentre(new Vector2((col - 6) * dx, (1.5f - row) * dy), new Vector2(w, h));
                    }
                    yield return Shots.Capture(stage, compact ? "deck-compact" : "deck", 3, .1f);
                    for (int i = 0; i < 52; i++)
                    {
                        var face = grid.GetChild(i);
                        var rank = face.Find("Anim/Index/Rank").GetComponent<TMP_Text>();
                        Assert.IsFalse(rank.isTextOverflowing, rank.text);
                        Assert.AreEqual(!compact, face.Find("Anim/IndexBR") != null);
                        if (i % 13 < 10)
                        {
                            var pips = face.GetComponentInChildren<CardPips>();
                            var mesh = pips.canvasRenderer.GetMesh();
                            Assert.AreEqual(4 * (i % 13 + 1), mesh.vertexCount, rank.text);
                        }
                        else
                        {
                            var portrait = face.Find("Anim/Court").GetComponent<RawImage>();
                            Assert.IsNotNull(portrait.texture);
                            Assert.AreEqual((i % 13 - 10) / 3f, portrait.uvRect.x);
                        }
                    }
                }
                finally { Shots.Destroy(stage); }
            }
        }
    }
}
