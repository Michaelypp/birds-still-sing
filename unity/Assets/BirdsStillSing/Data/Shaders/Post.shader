// The picture: bright parts are blurred step by step (pass 0 down, pass 1 up). Screen.shader lays them over it
Shader "Hidden/BirdsStillSing/Post"
{
    Properties { _MainTex ("", 2D) = "black" {} _Base ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Base; float2 _Px; float _K;
    struct F { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    F vert(appdata_img v) { F o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    float4 Down(F i) : SV_Target
    {
        float3 c = 0; for (int k = 0; k < 4; k++) c += min(tex2D(_MainTex, i.uv + float2(k < 2 ? -1 : 1, (k == 0 || k == 2) ? -1 : 1) * _Px).rgb, 24);
        c *= .25; float l = max(c.r, max(c.g, c.b)); if (_K > 0) c *= smoothstep(_K, _K * 2.6, l); return float4(c, 1);
    }
    float4 Up(F i) : SV_Target
    {
        float3 c = 0; float w = 0; for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) { float g = (x == 0 ? 2 : 1) * (y == 0 ? 2 : 1); c += tex2D(_MainTex, i.uv + float2(x, y) * _Px).rgb * g; w += g; }
        return float4(c / w * _K + tex2D(_Base, i.uv).rgb, 1);
    }
    ENDCG
    SubShader
    {
        Tags { "Queue"="Geometry" }
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment Down
            ENDCG }
        Pass { CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment Up
            ENDCG }
    }
}
