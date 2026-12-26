using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>One mesh per card, with the lower pips turned toward the opposite player.</summary>
    public sealed class CardPips : RawImage
    {
        public int Count { get; internal set; }
        internal bool Compact { get; set; }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            var centre = rect.center;
            if (Compact) centre += new Vector2(.10f * rect.width, -.085f * rect.height);
            float size = Count == 1 ? .49f : Count <= 3 ? .225f : Count <= 6 ? .165f : .145f;
            float half = rect.width * size * .5f;
            float span = rect.height * (Compact ? .21f : Count == 10 ? .22f : .245f);

            void Pip(float x, float y)
            {
                var point = centre + new Vector2(x * rect.width, y * span);
                float d = y < 0 ? -half : half;
                int start = mesh.currentVertCount;
                mesh.AddVert(point + new Vector2(-d, -d), color, Vector2.zero);
                mesh.AddVert(point + new Vector2(-d, d), color, Vector2.up);
                mesh.AddVert(point + new Vector2(d, d), color, Vector2.one);
                mesh.AddVert(point + new Vector2(d, -d), color, Vector2.right);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }

            if (Count <= 3)
            {
                if (Count != 2) Pip(0, 0);
                if (Count > 1) { Pip(0, 1); Pip(0, -1); }
                return;
            }

            int rows = Count <= 5 ? 2 : Count <= 8 ? 3 : 4;
            for (int i = 0; i < rows; i++)
            {
                float y = 1f - 2f * i / (rows - 1);
                Pip(-.125f, y);
                Pip(.125f, y);
            }
            if (Count is 5 or 9) Pip(0, 0);
            if (Count is 7 or 8) Pip(0, .5f);
            if (Count == 8) Pip(0, -.5f);
            if (Count == 10) { Pip(0, 2f / 3f); Pip(0, -2f / 3f); }
        }
    }
}
