using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    public sealed class DealerShadow : MaskableGraphic
    {
        internal static void Bloom(VertexHelper vh,Vector2 center,float w,float h,Color tint,float alpha,int sides=20)
        {
            int first=vh.currentVertCount;
            tint.a=alpha;
            vh.AddVert(center,tint,Vector2.zero);
            tint.a=0;
            for(int j=0;j<sides;j++)
            {
                float a=j*(2*Mathf.PI/sides);
                vh.AddVert(center+new Vector2(w*Mathf.Cos(a),h*Mathf.Sin(a)),tint,Vector2.zero);
            }
            for(int j=0;j<sides;j++) vh.AddTriangle(first,first+1+j,first+1+(j+1)%sides);
        }

        Vector2 left,right,hand,deck;
        public void SetAnchors(Vector2 a,Vector2 b,Vector2 c,Vector2 d)
        {
            raycastTarget=false;
            left=a;right=b;hand=c;deck=d;
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float size=rectTransform.rect.width;
            void Cast(Vector2 position,float radius,float alpha)
            {
                float ground=Mathf.Clamp(position.y-.051f,-.463f,-.423f);
                var point=new Vector2(position.x,ground)*size;
                var ink=new Color(.08f,.019f,.032f);
                DealerShadow.Bloom(vh,point,size*radius,size*.035f,ink,alpha*.7f);
                DealerShadow.Bloom(vh,point,size*radius*.83f,size*.015f,ink,alpha);
            }
            Cast(left,.111f,.45f);Cast(right,.111f,.45f);
            Cast(Vector2.Lerp(left,hand,.6f),.178f,.32f);
            Cast(Vector2.Lerp(right,deck,.6f),.178f,.32f);
            Cast((hand+deck)*.5f,.19f,.51f);
        }
    }
}
