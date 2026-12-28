// The private room's table, drawn analytically per pixel so it is crisp at any size: an oval wider than the screen whose
// far side is a curved wooden rail with a brass inlay, and inside it the room's cloth under a lamp, running down and
// fading into the dark of the controls below. No loops: every layer is a closed-form distance plus a hash for its grain.
Shader "Blackjack/Felt"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Canvas ("Canvas size (units)", Vector) = (384, 600, 0, 0)
        _Rail ("Rail top y, half width, half height, rail width", Vector) = (30, 284, 400, 18)
        _Table ("Table centre x", Vector) = (192, 0, 0, 0)
        _Lit ("Cloth under the lamp", Vector) = (0.11, 0.43, 0.31, 1)
        _Mid ("Cloth", Vector) = (0.07, 0.33, 0.25, 1)
        _Dark ("Cloth at the rail", Vector) = (0.04, 0.2, 0.15, 1)
        _Base ("Dark around the table", Vector) = (0.05, 0.04, 0.05, 1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            fixed4 _Color;
            float4 _ClipRect;
            float4 _Canvas;
            float4 _Rail;
            float4 _Table;
            float4 _Lit;
            float4 _Mid;
            float4 _Dark;
            float4 _Base;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color * _Color;
                return OUT;
            }

            // Coverage of a line of the given width centred on distance 0, antialiased to a pixel.
            float Line(float d, float width)
            {
                float aa = max(fwidth(d), 1e-4);
                return saturate((width * 0.5 - abs(d)) / aa + 0.5);
            }

            // A value in -1..1 for a grain cell.
            float Grain(float2 cell)
            {
                float2 q = frac(floor(cell) * float2(0.1031, 0.1030));
                q += dot(q, q.yx + 33.33);
                return frac((q.x + q.y) * q.x) * 2.0 - 1.0;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 p = float2(IN.texcoord.x * _Canvas.x, (1.0 - IN.texcoord.y) * _Canvas.y);
                float2 radii = _Rail.yz;
                float2 q = p - float2(_Table.x, _Rail.x + radii.y);
                // Distance to the oval's outer edge, positive inside.
                float f = length(q / radii);
                float d = f * (1.0 - f) / max(length(q / (radii * radii)), 1e-5);
                float aa = max(fwidth(d), 1e-4);
                float width = _Rail.w;
                float3 col = _Base.rgb;

                // The cloth: darkest at the rail, brightest under a lamp a third of the way down.
                float inside = d - width;
                if (inside > -1.0)
                {
                    float2 lamp = float2(_Table.x, _Canvas.y * 0.42);
                    float t = smoothstep(0.0, 1.0, 1.0 - saturate(length((p - lamp) / float2(radii.x * 0.95, _Canvas.y * 0.62))));
                    float3 felt = t < 0.5 ? lerp(_Dark.rgb, _Mid.rgb, t * 2.0) : lerp(_Mid.rgb, _Lit.rgb, t * 2.0 - 1.0);
                    felt *= lerp(0.45, 1.0, smoothstep(0.0, 26.0, inside));                 // the rail's shadow
                    felt *= 1.0 + Grain(p * 1.4) * 0.03;                                    // nap
                    felt = lerp(felt, float3(1, 1, 1), Line(inside - 24.0, 1.5) * 0.13);    // the printed line
                    felt = lerp(felt, _Base.rgb, smoothstep(0.86, 1.0, p.y / _Canvas.y));   // away into the controls
                    col = lerp(col, felt, saturate(inside / aa + 0.5));
                }

                // The rail in section, from its outer edge in: wood, a sheen where it rounds over, wood, then the brass inlay.
                if (d > -1.0 && inside < 1.0)
                {
                    const float3 wood = float3(0.4196, 0.2510, 0.1569);      // #6B4028
                    const float3 deep = float3(0.1333, 0.0706, 0.0471);      // #22120C
                    const float3 brass = float3(0.7255, 0.5412, 0.2902);     // #B98A4A
                    float u = d / width * 18.0;
                    float3 rail = lerp(deep, wood, smoothstep(0.5, 3.5, u));
                    rail = lerp(rail, lerp(wood, float3(1.0, 0.953, 0.886), 0.28), saturate(1.0 - abs(u - 5.5) / 2.0));
                    rail = lerp(rail, deep, smoothstep(7.5, 12.5, u));
                    rail *= 1.0 + Grain(float2(p.x / 15.0 + floor(u * 1.6) * 3.7, u * 1.6)) * 0.08;
                    rail = lerp(rail, float3(0, 0, 0), smoothstep(12.5, 13.0, u));
                    rail = lerp(rail, brass, saturate(1.0 - abs(u - 14.4) / 0.9));
                    // The lamp hangs over the middle: the rail darkens as it turns down the sides.
                    float up = saturate(-(q.y / radii.y) / max(f, 1e-4));
                    rail *= lerp(0.16, 1.0, pow(up, 1.5));
                    col = lerp(col, rail, saturate(d / aa + 0.5) * saturate(-inside / aa + 0.5));
                }

                fixed4 color = fixed4(col, 1.0) * IN.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif
                return color;
            }
            ENDCG
        }
    }
}
