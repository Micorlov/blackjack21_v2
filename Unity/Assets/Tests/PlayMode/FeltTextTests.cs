using System.Collections;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Blackjack.PlayTests
{
    public class FeltTextTests
    {
        [UnityTest]
        public IEnumerator FeltRulesStayCurvedAndMoveContinuouslyWhenResized()
        {
            Loc.Use("en");
            var stage = Shots.Create(1080, 2400, 3);
            try
            {
                var felt = new FeltView();
                felt.Build(stage.Root.Safe);
                var host = (RectTransform)felt.Canvas.parent;
                host.sizeDelta = new Vector2(360, 310);
                felt.Refresh(new AppState { Round = new RoundState { Stake = TableCatalog.Tables[0] } });
                yield return null;

                var labels = felt.Canvas.GetComponentsInChildren<ArcText>()
                    .Select(rule => rule.GetComponent<TMP_Text>()).ToArray();
                Assert.AreEqual(2, labels.Length);
                float HeightOf(TMP_Text label) => label.transform.localPosition.y * felt.Metrics.Scale;
                var previous = labels.Select(HeightOf).ToArray();

                // Shrink through the compact layout one unit at a time, as the betting panel opens.
                for (int height = 309; height >= 250; height--)
                {
                    host.sizeDelta = new Vector2(360, height);
                    felt.Tick();
                    Canvas.ForceUpdateCanvases();
                    for (int i = 0; i < labels.Length; i++)
                    {
                        var label = labels[i];
                        float y = HeightOf(label);
                        Assert.Less(Mathf.Abs(y - previous[i]), 2f, $"{label.name} at {height}");
                        previous[i] = y;

                        // The outermost letter must already tilt on the frame TMP rebuilds it.
                        var info = label.textInfo;
                        var first = info.characterInfo[0];
                        var vertices = info.meshInfo[first.materialReferenceIndex].vertices;
                        var bottom = vertices[first.vertexIndex + 3] - vertices[first.vertexIndex];
                        Assert.Less(bottom.y, -0.1f, $"{label.name} at {height}");
                    }
                }
            }
            finally { Shots.Destroy(stage); }
        }
    }
}
