using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>The menus' pictures: the rendered icons and rooms, the light rays, and the glow behind the pages.</summary>
    public static partial class Gfx
    {
        /// <summary>A picture from Resources/Menu as a sprite.</summary>
        public static Sprite Art(string name)
        {
            if (SpriteCache.TryGetValue("art" + name, out var cached)) return cached;
            var tex = Resources.Load<Texture2D>("Menu/" + name);
            if (tex == null) { Debug.LogError("No menu art named " + name); return null; }
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            SpriteCache["art" + name] = sprite;
            return sprite;
        }

        /// <summary>Twelve soft rays fading outward from the centre.</summary>
        public static Sprite Rays() => Bake("rays", 256, 256, (px, py) =>
        {
            float dx = px - 128f, dy = py - 128f;
            var dist = Mathf.Sqrt(dx * dx + dy * dy) / 128f;
            if (dist >= 1f) return Color.clear;
            var wave = 0.5f + 0.5f * Mathf.Cos(Mathf.Atan2(dy, dx) * 12f);
            var fade = (1f - dist) * (1f - dist);
            return Color.white.WithAlpha(fade * Mathf.Lerp(0.25f, 1f, Mathf.SmoothStep(0.35f, 0.65f, wave)));
        });

        /// <summary>The wine-red light at the head of every menu page, sinking into the dark of the room.</summary>
        public static Texture2D PageGlow() => RadialCircular("pageGlow", 128, 256, new Vector2(0f, -1f), 1.6f,
            new[] { Theme.PageLit, Theme.PageMid, Theme.ShellBlack }, new[] { 0f, 0.45f, 1f });
    }
}
