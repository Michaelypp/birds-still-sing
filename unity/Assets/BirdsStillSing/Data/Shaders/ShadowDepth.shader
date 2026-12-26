// What the sun sees, written as a distance
Shader "Hidden/BirdsStillSing/ShadowDepth"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite On ZTest LEqual
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4x4 _SSShadowM;
            struct F { float4 pos : SV_POSITION; float d : TEXCOORD0; };
            F vert(float4 v : POSITION) { F o; float4 w = mul(unity_ObjectToWorld, float4(v.xyz, 1)); o.pos = mul(UNITY_MATRIX_VP, w); o.d = mul(_SSShadowM, w).z * .5 + .5; return o; }
            float4 frag(F i) : SV_Target { return float4(i.d, 0, 0, 1); }
            ENDCG
        }
    }
}
