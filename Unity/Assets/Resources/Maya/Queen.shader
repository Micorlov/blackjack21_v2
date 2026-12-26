Shader "Blackjack/Queen"
{
    Properties { [PerRendererData] _MainTex ("Portrait", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "BlackSatin.cginc"
            sampler2D _MainTex;
            half4 frag(v2f_img i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                float2 p = i.uv;
                if (p.y < .54 && (abs(p.x-.5) > .18 || p.y < .22))
                    c.rgb = blackSatin(c.rgb);
                return c;
            }
            ENDCG
        }
    }
}
