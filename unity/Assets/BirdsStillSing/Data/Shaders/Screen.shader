// The last step: glow, exposure, dark corners, tone, grain
Shader "BirdsStillSing/Screen"
{
    Properties { _MainTex ("Scene", 2D) = "black" {} _BloomTex ("Glow", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment Screen
            #include "UnityCG.cginc"
    sampler2D _MainTex, _BloomTex; float _Bloom, _Expo, _Vig, _Sat, _Grain, _T, _Asp; float3 _Warm;
    struct F { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    F vert(appdata_img v) { F o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    float3 Aces(float3 x) { return saturate((x * (2.51 * x + .03)) / (x * (2.43 * x + .59) + .14)); }
    float4 Screen(F i) : SV_Target
    {
        float3 c = tex2D(_MainTex, i.uv).rgb + tex2D(_BloomTex, i.uv).rgb * _Bloom; c *= _Expo * _Warm;
        float2 q = (i.uv - .5) * float2(min(_Asp, 1.9) * .72, 1); c *= 1 - _Vig * smoothstep(.28, .95, length(q) * 1.25);
        c *= .92; float mx = max(max(c.r, c.g), max(c.b, 1e-4)); c = lerp(Aces(c), c / mx * Aces(mx.xxx).r, .62);   // keeps gold golden when it gets bright
        c = lerp(dot(c, float3(.3, .59, .11)).xxx, c, _Sat); c = pow(max(c, 0), 1 / 2.2);
        c += (frac(sin(dot(i.uv * float2(913, 717) + _T, float2(12.9898, 78.233))) * 43758.5453) - .5) * _Grain; c = saturate(c);
        #ifndef UNITY_COLORSPACE_GAMMA
        c = lerp(c / 12.92, pow((c + .055) / 1.055, 2.4), step(.04045, c));   // exactly what the graphics card undoes. A plain 2.2 here turns everything dark into black
        #endif
        return float4(c, 1);
    }
            ENDCG
        }
    }
}
