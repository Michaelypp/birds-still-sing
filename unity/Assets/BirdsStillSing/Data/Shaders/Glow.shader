// Lights without a body: halos, sparks, dust, out-of-focus discs, smoke. uv0 = colour, uv1 = corner of the quad, uv1.z = 0 soft, 1 disc, 3 to 4 smoke
Shader "BirdsStillSing/Glow"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One One Cull Off ZWrite Off
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct A { float4 v : POSITION; float4 c : TEXCOORD0; float3 q : TEXCOORD1; };
            struct F { float4 pos : SV_POSITION; float4 c : TEXCOORD1; float3 q : TEXCOORD0; };
            float _SSTime;
            F vert(A i) { F o; o.pos = mul(UNITY_MATRIX_VP, mul(unity_ObjectToWorld, float4(i.v.xyz, 1))); o.c = i.c; o.q = i.q; return o; }
            float4 frag(F i) : SV_Target
            {
                float r = length(i.q.xy); clip(1 - r); float a, k = 1 - r;
                if (i.q.z < .5) a = k * k * k + pow(max(k, 0), 14) * 2.5;
                else if (i.q.z < 2) a = smoothstep(1, .86, r) * (.5 + .5 * smoothstep(.55, .95, r));
                else { float s = frac(i.q.z) * 40; a = k * k * (3 - 2 * k) * (.62 + .38 * sin(i.q.x * 3.4 + s + _SSTime * .22) * sin(i.q.y * 2.9 - s * 1.3 + _SSTime * .17)); }
                return float4(i.c.rgb * a, 1);
            }
            ENDCG
        }
    }
}
