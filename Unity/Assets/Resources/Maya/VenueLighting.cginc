// Gamma-space lighting for the illustrated rooms. Positions use the original
// portrait texture, measured from its top left, even when the UI crops it.
static const float3 amber = float3(1, .71, .35);
static const float3 ice = float3(.48, .74, 1);

float brightness(float3 rgb)
{
    return dot(rgb, float3(.25, .65, .10));
}

// Sample the filtered artwork at two scales. Lower the threshold at the
// wider scale to retain the spill from small windows and individual bulbs.
float glowRing(float2 uv, float lod, float threshold)
{
    float2 stepUV = _MainTex_TexelSize.xy * exp2(lod) * .72;
#ifdef CITY_PREVIEW
    // Keep every tap, including its bilinear footprint, in this atlas row.
    float start = floor(uv.y * 4) * .25;
    uv.y = clamp(uv.y, start + 2.6 * stepUV.y, start + .25 - 2.6 * stepUV.y);
#endif
    float4 samples;
    samples.x = brightness(tex2Dlod(_MainTex, float4(uv + stepUV, 0, lod)).rgb);
    samples.y = brightness(tex2Dlod(_MainTex, float4(uv - stepUV, 0, lod)).rgb);
    stepUV.y = -stepUV.y;
    samples.z = brightness(tex2Dlod(_MainTex, float4(uv + stepUV, 0, lod)).rgb);
    samples.w = brightness(tex2Dlod(_MainTex, float4(uv - stepUV, 0, lod)).rgb);
    return dot(smoothstep(threshold, 1, samples), float4(.25, .25, .25, .25));
}

float3 emission(float2 uv, float3 rgb)
{
    // Include saturated neon tubes as well as white-hot bulbs.
    float peak = max(max(rgb.r, rgb.b), rgb.g);
    float core = smoothstep(.68, .96, lerp(brightness(rgb), peak, .36));
    float bloom = .22 * glowRing(uv, 2, .48) + .19 * glowRing(uv, 4, .36);
    return .22 * core * float3(1, .87, .55) + amber * bloom;
}

// Angular falloff splits each cone into soft shafts. The light cools and
// fades with travel. Shape is angular width, reach and intensity.
float3 shaft(float2 p, float2 source, float2 dir, float3 shape, float3 tint, float seed)
{
    float2 d = (p - source) * float2(1, 1.78);
    float t = dot(d, dir);
    float u = saturate(t / shape.y);
    float a = (d.y * dir.x - d.x * dir.y) / (max(t, 0) + .014);
    float cone = exp(-a * a / (shape.x * shape.x));
    float rays = .62 + .38 * sin(a * 34 + seed) * sin(a * 13 - seed * 1.7);
    float fade = smoothstep(0, .16, u) * (1 - smoothstep(.05, 1, u));
    return lerp(tint, ice, .6 * u) * (cone * rays * fade * shape.z);
}

float3 atmosphere(float2 p, float venue)
{
    float2 side = float2(min(p.x, 1 - p.x), p.y);
    float3 rays;
    if (venue < .5) // Miami sunset and the two shell lights
        rays = shaft(p, float2(.291,.144), float2(-.64,-.768), float3(.34,.34,.37), amber, .7)
             + shaft(p, float2(.291,.144), float2(.96,-.28), float3(.30,.30,.28), amber, 2.9)
             + shaft(side, float2(.04,.106), float2(0,1), float3(.30,.22,.23), amber, 4.1);
    else if (venue < 1.5) // Vegas pyramid and candle lamps
        rays = shaft(p, float2(.174,.121), float2(0,-1), float3(.16,.126,.35), ice, 1.3)
             + shaft(side, float2(.075,.193), float2(0,-1), float3(.32,.20,.28), amber, 3.6);
    else if (venue < 2.5) // Monaco sconces
        rays = shaft(side, float2(.148,.120), float2(.22,.976), float3(.36,.21,.32), amber, .4)
             + shaft(side, float2(.293,.110), float2(-.18,.984), float3(.30,.22,.29), amber, 5.2);
    else // Dubai floor lanterns and tower
        rays = shaft(side, float2(.233,.174), float2(0,-1), float3(.30,.21,.32), amber, 2.2)
             + shaft(p, float2(.810,.150), float2(0,-1), float3(.23,.25,.27), ice, 4.8);

    // The chandelier sits above the dealer in all four rooms.
    rays += shaft(side, float2(.403,.026), float2(-.52,.854), float3(.24,.36,.19), amber, 2);
    float horizon = 1 - smoothstep(0, .066, abs(p.y - .15));
    return rays * (1 - smoothstep(.19, .25, p.y)) + ice * .071 * horizon * smoothstep(.07, .22, side.x);
}

#ifdef CITY_PREVIEW
float3 previewAir(float2 uv)
{
    // Atlas rows run from Miami at the top to Dubai at the bottom.
    float row = (1 - uv.y) * 4;
    float2 p = float2(uv.x, frac(row) * .14);
    float2 source = row < 1 ? float2(.705,.046) : row < 2 ? float2(.63,.12)
                  : row < 3 ? float2(.824,.067) : float2(.795,.119);
    float2 dir = row < 1 ? float2(-.91,.415) : float2(-.39,-.921);
    return shaft(p, source, dir, float3(.32,.20,.35), amber, 2.5)
         + ice * .07 * (1 - smoothstep(0,.038,abs(p.y-.108)));
}
#endif

float3 grade(float3 rgb, float2 frame, float strength)
{
    float luma = brightness(rgb);
    float shadows = 1 - smoothstep(.07, .47, luma);
    float lights = smoothstep(.47, .94, luma);
    float3 color = lerp(luma.xxx, rgb, .94);
    color += shadows * (float3(.003,.019,.061) - color * float3(.33,.19,.05));
    color += lights * float3(.075,.025,-.035);
    float2 edge = frame * 2 - 1;
    color *= 1 - .16 * smoothstep(.48, 2, dot(edge,edge));
    return lerp(rgb, color, strength);
}

float3 lightFelt(float2 p, float3 rgb)
{
    // Falloff from the curved rail follows the felt pattern. No bloom taps
    // are needed across the large, dark center of the playing surface.
    float x = abs(2 * p.x - 1);
    float r = max(0, p.y - .26 - .116 * pow(x, 8)) / .74;
    float sheen = .52 * smoothstep(0, .08, r) * exp(-7 * r);
    rgb *= 1 + sheen * float3(1, .93, .75);
    rgb += amber * (.055 * exp(-21 * r));
    return grade(rgb, float2(p.x, (p.y - .26) / .74), .66);
}
