// Aurora curtains for the night sky over Cedar Lake. Drawn additively on a wide arc mesh around
// the northern horizon (uv.x runs along the arc, uv.y up the sky). Folded curtains drift and ripple,
// fine vertical rays shimmer, the base glows teal-green and the tops fade into violet.
// _Intensity (0..1) is driven by AuroraSky: dark by day, strong on story nights.
Shader "PhewaValley/AuroraSky"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 2)) = 1
        _Low ("Lower colour", Color) = (0.2, 1, 0.6, 1)
        _High ("Upper colour", Color) = (0.55, 0.35, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent-50" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Intensity; float4 _Low, _High;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            float hash(float x) { return frac(sin(x * 127.1) * 43758.5453); }
            float noise1(float x) { float i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(hash(i), hash(i + 1), f); }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y, u = i.uv.x, v = i.uv.y;
                // Two folded curtains whose lower edge wanders along the arc.
                float band1 = .22 + .1 * sin(u * 9 + t * .05 + sin(u * 23 - t * .07) * .9) + .04 * sin(u * 41 + t * .11);
                float band2 = .34 + .08 * sin(u * 6.5 - t * .04 + 2) + .05 * sin(u * 31 + t * .09);
                float c1 = smoothstep(band1 - .03, band1 + .02, v) * exp(-(v - band1) * 4.2);
                float c2 = smoothstep(band2 - .03, band2 + .02, v) * exp(-(v - band2) * 5.5) * .7;
                // Shimmering vertical rays.
                float rays = .55 + .45 * noise1(u * 260 + t * .6 + noise1(u * 13 - t * .1) * 6);
                rays *= .7 + .3 * sin(u * 90 + t * .8 + sin(u * 7) * 3);
                float glow = (c1 + c2) * rays;
                // Pulse slowly, fade at the ends of the arc and at the very top.
                glow *= .75 + .25 * sin(t * .21 + u * 3);
                glow *= smoothstep(0, .12, u) * smoothstep(1, .88, u) * smoothstep(1, .7, v);
                float3 col = lerp(_Low.rgb, _High.rgb, saturate((v - band1) * 2.2));
                return fixed4(col * glow * _Intensity, 1);
            }
            ENDCG
        }
    }
}
