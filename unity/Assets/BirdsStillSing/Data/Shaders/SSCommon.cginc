// Light for everything in the game. The scripts count z towards the viewer, Unity away from him,
// so positions and normals are turned round once (Flip) and all the maths below uses the scripts' numbers.
#ifndef STILL_SINGING_COMMON
#define STILL_SINGING_COMMON
#include "UnityCG.cginc"
#define NL 6
#define NP 8
float _SSTime, _SSShK;
float3 _SSCam, _SSSunDir, _SSSunCol, _SSSky, _SSGnd, _SSFogC, _SSFogR;
float4 _SSLP[NL];   // lights: place, reach
float4 _SSLC[NL];   // lights: colour
float4 _SSPP[NP];   // rings of song: centre, radius now
float4 _SSPC[NP];   // rings of song: colour, width
sampler2D _SSShadow; float4x4 _SSShadowM;
sampler2D _SSTex;   // the grain of things: r blotches, g wood, b sand, a cloth

float3 Flip(float3 v) { return float3(v.xy, -v.z); }

float Sun(float3 P, float3 N)
{
    if (_SSShK <= 0) return 1;
    float3 s = mul(_SSShadowM, float4(Flip(P + N * .035), 1)).xyz * .5 + .5;
    if (s.x < 0 || s.x > 1 || s.y < 0 || s.y > 1 || s.z > 1) return 1;
    float r = 0, t = 1.4 / 2048.;
    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) r += step(s.z - .0012, tex2Dlod(_SSShadow, float4(s.xy + float2(i, j) * t, 0, 0)).r);
    return lerp(1, r / 9., _SSShK);
}
// a ring of light with a glow behind it
float3 Pulses(float3 P)
{
    float3 c = 0;
    for (int i = 0; i < NP; i++)
    {
        float w = _SSPC[i].w;
        if (_SSPC[i].x + _SSPC[i].y + _SSPC[i].z > 0)
        {
            float d = distance(P, _SSPP[i].xyz) - _SSPP[i].w;
            float r = d > 0 ? exp(-d * d / (w * w)) : exp(-d * d / (w * w * 9)) * .55 + exp(d / (w * 7)) * .22;
            c += _SSPC[i].rgb * r;
        }
    }
    return c;
}
float3 Fog(float3 c, float3 P) { return lerp(c, _SSFogC, saturate((distance(P, _SSCam) - _SSFogR.x) / (_SSFogR.y - _SSFogR.x)) * _SSFogR.z); }

float _Glow, _Spec, _Gloss, _Metal, _Fade; float4 _Tint, _Rim;
// what this point is like: highlight, its size, metal, a coat of glaze or varnish, light that comes through, fluff
static float gSpec, gGloss, gMetal, gCoat, gThin, gFuzz;
void Same() { gSpec = _Spec; gGloss = _Gloss; gMetal = _Metal; gCoat = gThin = gFuzz = 0; }

float3 Shade(float3 base, float glow, float3 P, float3 N, float3 Vw, float3 pu)
{
    float to = dot(N, _SSSunDir);
    float3 L = lerp(_SSGnd, _SSSky, N.y * .5 + .5), S = 0; float sh = Sun(P, gThin > 0 && to < 0 ? -N : N);
    float w = saturate((to + .22) / 1.22); w = lerp(w * w, w, .5);
    L += _SSSunCol * (w + gThin * saturate(-to)) * sh;
    float3 H = normalize(_SSSunDir + Vw);
    S += _SSSunCol * sh * pow(max(dot(N, H), 0), gGloss) * gSpec * step(0, to);
    float3 R = reflect(-Vw, N);
    // gold: a dark horizon and two bright bands
    float bd = .42 + 1.15 * smoothstep(-.12, .30, R.y) * (1 - .62 * smoothstep(.34, .62, R.y)) + .75 * smoothstep(.72, .95, R.y) + .35 * smoothstep(.35, .8, -R.y);
    float3 env = lerp(_SSGnd, _SSSky, smoothstep(-.25, .45, R.y)) * 1.5 * bd + _SSSunCol * sh * (smoothstep(.55, .98, dot(R, _SSSunDir)) * 1.4 + .10) + pu * .8;
    for (int i = 0; i < NL; i++)
    {
        float3 q = _SSLP[i].xyz - P; float r = length(q), a = saturate(1 - r / _SSLP[i].w);
        if (a > 0)
        {
            a *= a; q /= max(r, .001);
            L += _SSLC[i].rgb * a * saturate((dot(N, q) + .4) / 1.4);
            H = normalize(q + Vw); S += _SSLC[i].rgb * a * pow(max(dot(N, H), 0), gGloss) * gSpec;
            env += _SSLC[i].rgb * a * (smoothstep(.3, .95, dot(R, q)) * 1.3 + .12);
        }
    }
    L += pu;
    float3 c = base * L; float f = 1 - max(dot(N, Vw), 0);
    c = lerp(c, base * env, gMetal);
    c += S * lerp(1, base, gMetal);
    c += env * gCoat * (.035 + .8 * f * f * f * f);
    c += base * L * gFuzz * f * f;
    c += _Rim.rgb * f * f * f * (L + .15);
    c += base * glow * _Glow;
    return c;
}
#endif
