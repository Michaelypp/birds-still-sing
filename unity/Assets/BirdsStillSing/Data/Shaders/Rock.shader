// Rock is black until somebody sings. The light runs along contour lines, and what has been seen stays faintly visible.
// uv0 of every point: r brightness, g 1 where there is air in front of it and 0 inside the rock, b distance to the edge (.5 = on it), a height for the lines
Shader "BirdsStillSing/Rock"
{
    Properties
    {
        _Tint ("Tint", Vector) = (1,1,1,1)
        _Spec ("Highlight", Float) = .25
        _Gloss ("Highlight size", Float) = 14
        _Freq ("Lines per unit", Float) = 1.9
        _Line ("Line strength", Float) = 1
        _Rough ("How crooked the lines are", Float) = 1
        _Gold ("Colour that stays", Vector) = (1,.46,.07,1)
        _Mem ("What has been seen", 2D) = "black" {}
        _MemR ("Area of that map", Vector) = (0,0,1,1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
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
            #include "SSCommon.cginc"
            float _Freq, _Line, _Rough; float4 _Gold, _MemR; sampler2D _Mem;
            struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : TEXCOORD0; };
            struct F { float4 pos : SV_POSITION; float4 c : TEXCOORD2; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float2 o : TEXCOORD3; };
            F vert(A i) { F o; float3 w = mul(unity_ObjectToWorld, float4(i.v.xyz, 1)).xyz; o.pos = mul(UNITY_MATRIX_VP, float4(w, 1)); o.w = Flip(w); o.n = Flip(mul((float3x3)unity_ObjectToWorld, i.n)); o.c = i.c; o.o = i.v.xy; return o; }
            float4 frag(F i) : SV_Target
            {
                float3 N = normalize(i.n), Vw = normalize(_SSCam - i.w); float air = smoothstep(.35, .75, i.c.g);
                Same();
                float big = tex2Dlod(_SSTex, float4(i.o / 12, 0, 2.4)).r;
                // close up it is broken stone in layers: how high it is here, a little to the right, a little higher up
                float2 u = i.o * .36, l = float2(i.o.x * .045 + big * .03, i.o.y * .17 + big * .11), e = float2(.007, 0); float4 grit = tex2D(_SSTex, u);
                float bed = tex2D(_SSTex, l).g, crack = smoothstep(.02, .10, abs(grit.r - .5));
                N = normalize(N - float3(tex2D(_SSTex, u + e).r - grit.r, tex2D(_SSTex, u + e.yx).r - grit.r + (tex2D(_SSTex, l + e.yx).g - bed) * .22, 0) * 4.5 * air);
                float3 base = float3(1, .82, .72) * max(i.c.r, 0) * _Tint.rgb * (.16 + .62 * big + .42 * bed + .22 * grit.b) * (.62 + .38 * crack);
                float h = i.c.a * _Freq + (big - .5) * _Rough, fw = max(fwidth(h), 1e-4), f = abs(frac(h - .5) - .5) / fw;
                float ln = (1 - smoothstep(.55, 1.7, f)) * clamp(1.6 - fw * 1.5, .12, 1);
                float f5 = abs(frac(h / 5 - .5) - .5) / (fw / 5);   // every fifth line is a strong one
                ln = max(ln * .62, (1 - smoothstep(.8, 2.2, f5)) * clamp(1.6 - fw * .4, .2, 1)) * air;
                float ew = max(fwidth(i.c.b), 1e-4), edge = i.c.b < .01 ? 0 : (1 - smoothstep(1.2, 3.2, abs(i.c.b - .5 + (big - .5) * .09 * step(.01, i.c.b)) / ew)) * saturate(i.c.g * 3);
                float3 pu = Pulses(i.w); float2 q = (i.w.xy - _MemR.xy) / _MemR.zw;
                float m = (q.x < 0 || q.y < 0 || q.x > 1 || q.y > 1) ? 0 : tex2Dlod(_Mem, float4(q, 0, 0)).r;
                float df = (.35 + .65 * saturate(dot(N, normalize(float3(-.3, .5, .8))))) * air;
                float3 c = (Shade(base, 0, i.w, N, Vw, pu) - base * pu) * lerp(.25, 1, air);
                c += pu * (ln * _Line + edge * 1.5 + df * .10 + base * 1.2 * air) + _Gold.rgb * m * (ln * .34 + edge * .95 + df * .022);
                return float4(Fog(c, i.w), 1);
            }
            ENDCG
        }
    }
}
