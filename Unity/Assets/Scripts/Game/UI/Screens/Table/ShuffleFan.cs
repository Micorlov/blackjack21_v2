using Blackjack.Core;
using UnityEngine;
using TMPro;

namespace Blackjack.Game.UI
{
    public sealed class ShuffleFan : MonoBehaviour
    {
        float age;
        RectTransform[] cards;
        public static void Show(RectTransform root, ClubProgress style)
        {
            var holder = Ui.Node("Shuffling", root);
            holder.PinCentre(Vector2.zero, new Vector2(176,120));
            var fan = holder.gameObject.AddComponent<ShuffleFan>();
            holder.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            fan.cards = new RectTransform[style.ReducedMotion ? 0 : 6];
            for (int i=0; i<fan.cards.Length; i++)
            {
                var img = Ui.Box(holder, Color.white, 0);
                img.sprite = Gfx.CardBack(style.Back);
                fan.cards[i] = img.rectTransform;
                fan.cards[i].PinCentre(Vector2.zero,new Vector2(48,70));
            }
            var tag = Ui.Box(holder, Theme.NavSurface, Theme.RadiusMd);
            tag.rectTransform.PinCentre(new Vector2(0,-50),new Vector2(148,32));
            Ui.Text(tag.transform,"Shuffling",Type.Body,Theme.Gold,TextAlignmentOptions.Center).rectTransform.Fill();
        }
        void Update()
        {
            age += Time.unscaledDeltaTime;
            if (age >= .9f) { Destroy(gameObject); return; }
            for (int i=0; i<cards.Length; i++)
            {
                float spread = Mathf.Sin(Mathf.Clamp01((age - .03f*i)/.65f)*Mathf.PI);
                float x = (i%2 == 0 ? -1 : 1)*(48-i*3)*spread;
                cards[i].anchoredPosition = new Vector2(x, spread*i*2);
                cards[i].localRotation = Quaternion.Euler(0,0,-x*.45f);
            }
        }
    }
}
