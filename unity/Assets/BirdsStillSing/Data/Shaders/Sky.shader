// A big ball round the camera: three colours, a glow with a sun in it, a few stars
Shader "BirdsStillSing/Sky"
{
    Properties { _Top ("Top", Vector) = (0,0,0,1) _Mid ("Middle", Vector) = (0,0,0,1) _Bot ("Bottom", Vector) = (0,0,0,1) _GlowD ("Where the glow is", Vector) = (0,0,-1,0) _GlowC ("Glow", Vector) = (0,0,0,1) _Stars ("Stars", Float) = 0 _Sharp ("Narrower horizon", Float) = 1 _Cl ("Clouds, how many", Vector) = (0,0,0,0) _Cq ("Clouds: size, cover, softness, speed", Vector) = (1,.5,.25,.004) }
    SubShader
    {
        Tags { "RenderType"="Background" "Queue"="Background" }
        Pass
        {
            Cull Off ZWrite Off ZTest LEqual
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment frag
            #include "SSCommon.cginc"
            float4 _Top, _Mid, _Bot, _GlowD, _GlowC, _Cl, _Cq; float _Stars, _Sharp;
            struct F { float4 pos : SV_POSITION; float3 w : TEXCOORD0; };
            F vert(float4 v : POSITION) { F o; float3 w = mul(unity_ObjectToWorld, float4(v.xyz, 1)).xyz; o.pos = mul(UNITY_MATRIX_VP, float4(w, 1)); o.w = Flip(w); return o; }
            float H3(float3 p) { return frac(sin(dot(p, float3(127.1, 311.7, 74.7))) * 43758.5453); }
            float4 frag(F i) : SV_Target
            {
                float3 d = normalize(i.w - _SSCam); float y = d.y;
                float3 c = y > 0 ? lerp(_Mid.rgb, _Top.rgb, 1 - exp(-y * 3.2 * _Sharp)) : lerp(_Mid.rgb, _Bot.rgb, 1 - exp(y * 3.2 * _Sharp));
                float g = max(dot(d, _GlowD.xyz), 0); c += _GlowC.rgb * (pow(g, 9) * .35 + pow(g, 90) * .6 + smoothstep(.9992, .9996, g) * 4);
                float2 u = float2(d.x * .34, d.y * 1.25) / max(-d.z, .25) * _Cq.x + float2(_SSTime * _Cq.w, 0);
                float n = tex2D(_SSTex, u).r * .55 + tex2D(_SSTex, u * 2.7 + .4).r * .30 + tex2D(_SSTex, u * 6.3 + .7).r * .15;
                float up = tex2D(_SSTex, u + float2(0, .035)).r * .55 + tex2D(_SSTex, u * 2.7 + float2(.4, .49)).r * .30 + .075;
                c = lerp(c, _Cl.rgb * (.62 + .38 * saturate(.5 + (n - up) * 5) * 2) + _GlowC.rgb * pow(g, 14) * .25, smoothstep(_Cq.y, _Cq.y + _Cq.z, n) * smoothstep(-.01, .05, d.y) * _Cl.w);
                if (_Stars > 0) { float3 s = d * 90, k = floor(s); float h = H3(k); c += float3(.9, .95, 1) * step(.985, h) * smoothstep(.5, .0, length(frac(s) - .5)) * _Stars * (.5 + .5 * sin(_SSTime * 2 + h * 900)); }
                return float4(c, 1);
            }
            ENDCG
        }
    }
}
