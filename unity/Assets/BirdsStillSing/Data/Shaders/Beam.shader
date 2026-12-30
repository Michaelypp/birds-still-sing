// Light that hangs in the air: the colours of the shape (uv0), added to what is behind them
Shader "BirdsStillSing/Beam"
{
    Properties { _K ("How much", Float) = 1 }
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
            struct A { float4 v : POSITION; float4 c : TEXCOORD0; };
            struct F { float4 pos : SV_POSITION; float4 c : TEXCOORD0; float2 w : TEXCOORD1; };
            float _SSTime, _K; sampler2D _SSTex;
            F vert(A i) { F o; float3 w = mul(unity_ObjectToWorld, float4(i.v.xyz, 1)).xyz; o.pos = mul(UNITY_MATRIX_VP, float4(w, 1)); o.c = i.c; o.w = w.xy; return o; }
            float4 frag(F i) : SV_Target { return float4(max(i.c.rgb, 0) * _K * (.55 + .9 * tex2D(_SSTex, i.w * .05 + _SSTime * float2(.004, -.003)).r), 1); }
            ENDCG
        }
    }
}
