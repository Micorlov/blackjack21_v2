using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>Fade a panorama into the navy behind labels, or darken the lower felt.</summary>
    public sealed class VenueImage : RawImage
    {
        public bool vertical;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            base.OnPopulateMesh(vh);
            var vertex = new UIVertex();
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                var tint = color;
                if (vertical) tint.a = vertex.position.y < 0 ? 1 : 0;
                else if (texture) tint.a = vertex.position.x < 0 ? .02f : .55f;
                else tint.a = vertex.position.x < 0 ? 1 : .02f;
                vertex.color = tint;
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}
