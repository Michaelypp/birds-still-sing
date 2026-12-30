// Everything that is not rock: birds, cages, machines, furniture. Every point of a shape carries its colour in uv0 (linear light, w is glow).
Shader "BirdsStillSing/Lit"
{
    Properties
    {
        _Tint ("Tint", Vector) = (1,1,1,1)
        _Rim ("Rim light", Vector) = (0,0,0,0)
        _Glow ("Glow", Float) = 1
        _Spec ("Highlight", Float) = 0
        _Gloss ("Highlight size", Float) = 24
        _Metal ("Metal", Range(0,1)) = 0
        _Fade ("Colour lost", Range(0,1)) = 0
        _Wob ("String swing", Float) = 0
        _WobY ("String from, to", Vector) = (0,1,0,0)
        _Bob ("Hop", Float) = 0
        _Double ("Two sided", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        _ITint ("Tint per bird", Vector) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull [_Cull]
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "SSCommon.cginc"
            float _Wob, _Bob, _Double; float4 _WobY;
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _ITint)
            UNITY_INSTANCING_BUFFER_END(Props)
            struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct F { float4 pos : SV_POSITION; float4 c : TEXCOORD2; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            F vert(A i)
            {
                F o; UNITY_SETUP_INSTANCE_ID(i);
                float3 p = i.v.xyz;
                if (_Wob != 0) p.x += sin(saturate((p.y - _WobY.x) / (_WobY.y - _WobY.x)) * 3.14159) * _Wob * sin(_SSTime * 62);
                if (_Bob != 0) { float3 at = float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, -unity_ObjectToWorld._m23); float ph = frac(sin(dot(at, float3(12.99, 78.23, 37.72))) * 43758.5); p.y += _Bob * max(0, sin(_SSTime * (5 + ph * 2) + ph * 40)); }
                float3 w = mul(unity_ObjectToWorld, float4(p, 1)).xyz;
                o.pos = mul(UNITY_MATRIX_VP, float4(w, 1));
                o.w = Flip(w); o.n = Flip(mul((float3x3)unity_ObjectToWorld, i.n));
                o.c = i.c; o.c.rgb *= UNITY_ACCESS_INSTANCED_PROP(Props, _ITint).rgb;
                return o;
            }
            float4 frag(F i) : SV_Target
            {
                float3 N = normalize(i.n), Vw = normalize(_SSCam - i.w);
                if (_Double > 0 && dot(N, Vw) < 0) N = -N;
                float3 base = max(i.c.rgb, 0); float g = dot(base, float3(.3, .6, .1));
                base = lerp(base, g * float3(.92, .97, 1.05), _Fade) * _Tint.rgb;
                Same();
                return float4(Fog(Shade(base, max(i.c.a, 0), i.w, N, Vw, Pulses(i.w)), i.w), 1);
            }
            ENDCG
        }
    }
}
