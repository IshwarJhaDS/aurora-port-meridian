Shader "PhewaValley/Lake"
{
    Properties
    {
        _Color ("Water colour", Color) = (0.025, 0.14, 0.17, 1)
        _Glossiness ("Smoothness", Range(0,1)) = 0.92
        _Metallic ("Reflectivity", Range(0,1)) = 0.2
        _WaveScale ("Ripple scale", Float) = 0.7
        _WaveStrength ("Ripple strength", Range(0,0.3)) = 0.08
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        #include "UnityCG.cginc"
        fixed4 _Color;
        half _Glossiness, _Metallic, _WaveScale, _WaveStrength;
        float _PhewaWet;
        UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
        struct Input { float3 worldPos; float3 viewDir; float4 screenPos; };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // World-space capillary ripples: consistent scale across the entire lake.
            float2 p = IN.worldPos.xz * _WaveScale;
            float t = _Time.y;
            float2 slope = float2(cos(p.x + p.y * .65 + t * 1.1),
                                  sin(p.y * 1.3 - p.x * .4 - t * .85));
            slope += .35 * float2(sin(p.y * 3.1 + t * 1.9), cos(p.x * 2.7 - t * 1.6));
            slope += .18 * float2(sin(p.x * 7.7 - p.y * 2.1 + t * 2.8), cos(p.y * 6.4 + p.x * 1.7 - t * 2.3));
            o.Normal = normalize(float3(slope * _WaveStrength * (1 + _PhewaWet), 1));
            float fresnel = pow(1 - saturate(dot(normalize(IN.viewDir), o.Normal)), 4);
            float glint = pow(max(0, sin(p.x * 2.3 + p.y * 1.7 + t * 1.4)), 18);
            float sceneDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(IN.screenPos)));
            float waterDepth = IN.screenPos.w;
            float depth = max(0, sceneDepth - waterDepth);
            float shallow = 1 - saturate(depth * .28);
            float3 deepColor = _Color.rgb * .68;
            float3 shallowColor = lerp(_Color.rgb, float3(.12, .36, .39), .38);
            float foam = 1 - smoothstep(.08, .9, depth);
            o.Albedo = lerp(deepColor, shallowColor, shallow) * lerp(1, 1.25, fresnel) + glint * .08 + foam * .18;
            o.Emission = glint * fresnel * .06;
            o.Smoothness = _Glossiness - .08 * _PhewaWet;
            o.Metallic = _Metallic;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Standard"
}
