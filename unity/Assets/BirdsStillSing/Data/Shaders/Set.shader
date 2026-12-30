// The places of the story (Tools~/sets.py): one shape per scene. uv0 of every point: colour, and in w what the piece is made of; the numbers are in Tools~/kit.py
Shader "BirdsStillSing/Set"
{
    Properties
    {
        _Tint ("Tint", Vector) = (1,1,1,1)
        _Rim ("Rim light", Vector) = (0,0,0,0)
        _Glow ("Lamps", Float) = 1
        _MemK ("Stays visible where somebody has sung", Range(0,1)) = 0
        _Mem ("What has been seen", 2D) = "black" {}
        _MemR ("Area of that map", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex vert
            #pragma fragment frag
            #include "SSCommon.cginc"
            float _MemK; float4 _MemR; sampler2D _Mem;
            struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : TEXCOORD0; };
            struct F { float4 pos : SV_POSITION; float4 c : TEXCOORD2; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD3; };
            F vert(A i)
            {
                F o; float3 p = i.v.xyz; o.o = p;
                // leaves in the wind: the last digit says how far they go
                float a = floor(i.c.a * 255 + .5), k = a - floor(a / 8) * 8;
                if (a > 79.5 && a < 87.5) p.xz += float2(sin(_SSTime * 1.3 + p.x * 1.9 + p.y * 1.3), cos(_SSTime * 1.1 + p.z * 2.3 + p.y) * .6) * .0055 * k;
                float3 w = mul(unity_ObjectToWorld, float4(p, 1)).xyz;
                o.pos = mul(UNITY_MATRIX_VP, float4(w, 1)); o.w = Flip(w); o.n = Flip(mul((float3x3)unity_ObjectToWorld, i.n)); o.c = i.c;
                return o;
            }
            float4 frag(F i) : SV_Target
            {
                float3 N = normalize(i.n), Vw = normalize(_SSCam - i.w), O = i.o;
                float a = floor(i.c.a * 255 + .5), id = floor(a / 8), k = a - id * 8;
                float3 g = abs(cross(ddx(O), ddy(O)));   // which way this piece looks
                float2 q = g.x > g.y && g.x > g.z ? O.zy : g.y > g.z ? O.xz : O.xy, u1 = q * .23, u2 = q * 1.1;
                if (id > .5 && id < 3.5)   // wood: along the grain, and across
                {
                    float al = id < 1.5 ? O.x : id < 2.5 ? O.y : O.z;
                    float2 o = id < 1.5 ? O.yz : id < 2.5 ? O.xz : O.xy, go = id < 1.5 ? g.yz : id < 2.5 ? g.xz : g.xy;
                    float ac = go.x > go.y ? o.y : o.x, nc = go.x > go.y ? o.x : o.y;
                    u1 = float2(al * .11 + nc * .37, ac * .42 + nc * .21);
                }
                if (id > 15.5 && id < 16.5) { u1 = q * .043 + _SSTime * float2(.004, .002); u2 = float2(q.x * .8 - q.y * .6, q.x * .6 + q.y * .8) * .171 - _SSTime * float2(.006, .009); }
                if (id > 4.5 && id < 5.5) u2 = q * 2.4;
                float4 t1 = tex2D(_SSTex, u1), t2 = tex2D(_SSTex, u2);
                float3 b = max(i.c.rgb, 0); float h = 0, glow = 0;   // at the rim of a shape the colour is guessed, and may come out below nothing
                gSpec = .04; gGloss = 14; gMetal = gCoat = gThin = gFuzz = 0;
                if (id < .5) b *= .94 + .12 * t1.r;
                else if (id < 3.5) { b *= .73 + .54 * t1.g; gSpec = .05 + .07 * k; gGloss = 10 + 8 * k; gCoat = .06 * k; h = t1.g * .010; }   // wood
                else if (id < 4.5) { b *= .88 + .18 * t1.r + .12 * (t2.b - .5); h = (t2.b * .5 + t1.r) * .016; }                              // plaster
                else if (id < 5.5) { b *= .86 + .22 * t2.a; gFuzz = .4; gSpec = 0; h = t2.a * .004; }                                       // cloth
                else if (id < 6.5) { b *= .94 + .12 * t1.r; gSpec = .5; gGloss = 38; gCoat = .25; }                                        // painted metal
                else if (id < 7.5) { b *= .84 + .32 * t1.g; gSpec = 1; gGloss = 55; gMetal = .85; }                                        // bare metal
                else if (id < 8.5) { b *= .98 + .04 * t1.r; gSpec = 1; gGloss = 90; gCoat = .8; }                                          // glaze
                else if (id < 9.5) { b *= .95 + .10 * t2.b; gSpec = 0; gThin = .25; }                                                      // paper
                else if (id < 10.5) { b *= .86 + .28 * t1.r; gSpec = .2; gGloss = 22; gThin = .9; }                                        // leaves
                else if (id < 11.5) { gSpec = 2; gGloss = 150; gCoat = 1; }                                                               // glass
                else if (id < 12.5) { b *= .60 + .80 * t2.b; gSpec = 0; gFuzz = .6; h = t2.b * .02; }                                       // carpet
                else if (id < 13.5) { b *= .97 + .06 * t2.b; gSpec = .28; gGloss = 18; gCoat = .2; h = t2.b * .0025; }                      // leather, plastic
                else if (id < 14.5) { b *= lerp(1, lerp(float3(.55, .42, .36), float3(1.5, 1.45, 1.35), step(.5, t1.r)), smoothstep(.62, .70, t2.b) * .6); gSpec = .3; gGloss = 30; gCoat = .2; }   // stone with chips
                else if (id < 15.5) { glow = .25 + .25 * k; gSpec = 1.4; gGloss = 110; gCoat = .5; }                                      // a screen
                else if (id < 16.5) { N = normalize(N + float3((t1.r - .5) * .30 + (t2.r - .5) * .34, 0, (t1.b - .5) * .10 + (t2.r - .5) * .30)); gSpec = 2.5; gGloss = 160; gCoat = 1; }   // water
                else if (id < 24.5) glow = exp2(k * .62 - 1.4);                                                                           // a lamp
                else glow = 1.7 * smoothstep(-.25, .25, sin(_SSTime * (.031 + .012 * k) + k * 2.1) + .6);                                 // windows at night: now and then somebody goes to bed
                float3 X = ddx(i.w), Y = ddy(i.w), r1 = cross(Y, N), r2 = cross(N, X); float hx = ddx(h), hy = ddy(h), d = dot(X, r1);
                N = normalize(abs(d) * N - sign(d) * (hx * r1 + hy * r2) + N * 1e-9);
                float3 c = Shade(b * _Tint.rgb, glow, i.w, N, Vw, Pulses(i.w));
                // in the mine: what has been seen stays faintly visible, like the rock behind it
                float m = tex2Dlod(_Mem, float4((i.w.xy - _MemR.xy) / _MemR.zw, 0, 0)).r * _MemK;
                c += b * float3(1, .55, .16) * m * (.10 + .22 * saturate(dot(N, normalize(float3(-.3, .5, .8)))));
                return float4(Fog(c, i.w), 1);
            }
            ENDCG
        }
    }
}
