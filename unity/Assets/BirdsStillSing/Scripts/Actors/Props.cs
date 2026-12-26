using System;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Things that stand around.</summary>
    public static class Props
    {
        public static Geo Pot(Geo g, Matrix4x4 m, string c = "#b5593a", float r = .34f, float h = .5f)
        {
            return g.Lathe(Geo.Soft(new[] { .01f, 0, r * .70f, 0, r * .76f, .03f, r * .95f, h * .82f, r * 1.06f, h * .84f, r * 1.06f, h, r * .92f, h, r * .88f, h * .90f, .01f, h * .88f }, 3), 22, c, m);
        }

        public static Geo Blade(Geo g, Matrix4x4 m, float len, float w, string c, float bend = .25f)
        {
            const int n = 7;
            var p = new float[(n + 1) * 4];
            int k = 0;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                p[k++] = w * M.Sin(M.PI * Mathf.Min(1, t * .62f + .30f)) * (1 - t * t * .9f) + bend * t * t * len;
                p[k++] = t * len;
            }

            for (int i = n; i >= 0; i--)
            {
                float t = i / (float)n;
                p[k++] = -w * M.Sin(M.PI * Mathf.Min(1, t * .62f + .30f)) * (1 - t * t * .9f) + bend * t * t * len;
                p[k++] = t * len;
            }

            return g.Slab(p, .025f, c, m);
        }

        public static Geo Leaf(Geo g, Matrix4x4 m, float s, string c)
        {
            return g.Slab(new[] { 0, 0, .30f * s, .16f * s, .38f * s, .42f * s, .20f * s, .74f * s, 0, 1.0f * s, -.20f * s, .74f * s, -.38f * s, .42f * s, -.30f * s, .16f * s }, .02f, c, m);
        }

        public static void City(Stage S, Transform parent, int seed = 3, string win = "#ffe6b0", string[] body = null, float lit = .55f, float glow = 0, float y0 = -12, float high = 1, int n = 16)
        {
            var g = new Geo();
            var r = new Rng(seed);
            if (body == null)
                body = new[] { "#c98f6a", "#b9805f", "#d6a27a", "#a87460" };
            for (int i = 0; i < n; i++)
            {
                float W = r.R(3, 6), H = r.R(6, 17) * high, z = -r.R(18, 42), x = (i / (float)n - .5f) * 62 + r.R(-2, 2);
                g.Box(W, H, 3, body[r.I(body.Length)], M.At(x, y0 + H / 2, z), .02f);
                int nx = Mathf.FloorToInt(W / .8f), ny = Mathf.FloorToInt(H / 1.15f);
                for (int a = 0; a < nx; a++)
                    for (int b = 0; b < ny; b++)
                    {
                        if (r.F() > lit)
                            continue;
                        g.Plane(.34f, .52f, win, M.At(x + (a - (nx - 1) / 2f) * .8f, y0 + .9f + b * 1.15f, z + 1.52f), glow);
                    }

                if (r.F() > .5f)
                    g.Box(W * .3f, .9f, 1.2f, body[0], M.At(x, y0 + H + .4f, z), .02f);
            }

            S.Mesh(parent, g, S.Mat(), false, "city");
        }

        /// <summary>The blue and white tracksuit every pupil in China has worn.</summary>
        public static Geo Jacket(Geo g, Matrix4x4 m)
        {
            const string B = "#2f6fae", W = "#f3efe4";
            g.Slab(new[] { -.62f, 0, .62f, 0, .66f, 1.05f, -.66f, 1.05f }, .10f, W, m);
            g.Slab(new[] { -.66f, 1.02f, .66f, 1.02f, .62f, 1.55f, .26f, 1.72f, -.26f, 1.72f, -.62f, 1.55f }, .11f, B, m);
            for (int s = 1; s >= -1; s -= 2)
            {
                g.Slab(Turned(new[] { .60f, 1.56f, .92f, 1.30f, 1.04f, .22f, .76f, .18f, .64f, 1.02f }, s), .10f, B, m);
                g.Slab(Turned(new[] { .71f, .60f, .755f, .60f, .82f, 1.35f, .78f, 1.36f }, s), .115f, W, m);
            }

            g.Box(.02f, 1.6f, .02f, "#c7c2b4", m * M.At(0, .82f, .06f), .005f);
            g.Slab(new[] { -.24f, 1.70f, .24f, 1.70f, .17f, 1.86f, -.17f, 1.86f }, .13f, W, m);
            return g.Box(.62f, .07f, .02f, B, m * M.At(0, .42f, .055f), .005f);
        }

        // one side of a jacket, the right way round for either side
        static float[] Turned(float[] q, int s)
        {
            int n = q.Length / 2;
            var o = new float[q.Length];
            for (int i = 0; i < n; i++)
            {
                int k = s > 0 ? n - 1 - i : i;
                o[i * 2] = q[k * 2] * s;
                o[i * 2 + 1] = q[k * 2 + 1];
            }

            return o;
        }

        public static Geo Towel(Geo g, Matrix4x4 m, string a, string b)
        {
            g.Slab(new[] { -.4f, 0, .4f, 0, .4f, 1.3f, -.4f, 1.3f }, .04f, a, m);
            foreach (float y in new[] { .12f, .24f, 1.0f })
                g.Box(.81f, .05f, .05f, b, m * M.At(0, y, 0), .005f);
            return g;
        }

        public static Geo Mug(Geo g, Matrix4x4 m, string c = "#f5f1e6", string rim = "#2f6fae")
        {
            Vector3 a = M.Rgb(c), b = M.Rgb(rim);
            g.Lathe(new[] { .01f, 0, .25f, 0, .27f, .02f, .27f, .50f, .29f, .53f, .27f, .54f, .245f, .50f, .24f, .06f, .01f, .05f }, 26, a, m, 0, k => k == 4 || k == 5 ? b : a);
            return g.Tube(new[] { M.V(.26f, .42f, 0), M.V(.40f, .40f, 0), M.V(.43f, .28f, 0), M.V(.38f, .16f, 0), M.V(.26f, .13f, 0) }, .028f, 7, c, m);
        }

        /// <summary>Abacus, typewriter, film camera, cassette, brick phone.</summary>
        public static Geo Relic(int k)
        {
            var g = new Geo();
            const string W = "#6b4326", K = "#23262b";
            switch (k)
            {
                case 0:
                    g.Box(1.9f, .10f, .16f, W, M.At(0, .06f, 0), .03f).Box(1.9f, .10f, .16f, W, M.At(0, 1.10f, 0), .03f).Box(.10f, 1.1f, .16f, W, M.At(-.9f, .58f, 0), .03f).Box(.10f, 1.1f, .16f, W, M.At(.9f, .58f, 0), .03f).Box(1.8f, .06f, .12f, W, M.At(0, .78f, 0), .02f);
                    for (int i = 0; i < 8; i++)
                    {
                        float x = -.72f + i * .205f;
                        g.Cyl(.012f, .012f, 1.0f, 5, "#b98f5a", M.At(x, .08f, 0));
                        for (int j = 0; j < 5; j++)
                            g.Ball(.085f, .052f, .085f, "#8f3f24", M.At(x, .17f + j * .108f + ((i * 3 + j) % 4 == 0 ? .05f : 0), 0), 0, 9, 6);
                        g.Ball(.085f, .052f, .085f, "#8f3f24", M.At(x, .92f + i % 3 * .04f, 0), 0, 9, 6);
                    }

                    break;
                case 1:
                    g.Box(1.7f, .34f, 1.2f, K, M.At(0, .18f, 0), .08f).Box(1.5f, .42f, .5f, "#30353c", M.At(0, .52f, -.32f), .10f).Cyl(.13f, .13f, 1.75f, 14, "#15171a", M.At(-.875f, .82f, -.36f, 0, 0, -M.PI / 2)).Box(1.0f, .72f, .02f, "#efe8d6", M.At(0, 1.16f, -.42f, -.15f), .005f);
                    for (int r = 0; r < 3; r++)
                        for (int i = 0; i < 9; i++)
                            g.Cyl(.055f, .055f, .05f, 8, "#d9cdb0", M.At(-.62f + i * .155f + r * .04f, .36f + (2 - r) * .035f, .48f - (2 - r) * .17f));
                    break;
                case 2:
                    g.Box(1.4f, .85f, .5f, K, M.At(0, .44f, 0), .07f).Box(1.42f, .24f, .52f, "#b9b2a4", M.At(0, .80f, 0), .05f).Cyl(.30f, .28f, .38f, 24, "#15171a", M.At(.05f, .42f, .24f, M.PI / 2)).Cyl(.20f, .20f, .05f, 20, "#5a6f86", M.At(.05f, .42f, .62f, M.PI / 2)).Box(.34f, .18f, .3f, "#b9b2a4", M.At(.05f, .98f, 0), .04f).Cyl(.07f, .07f, .08f, 10, "#d9d2c2", M.At(-.48f, .92f, 0));
                    break;
                case 3:
                    g.Box(1.5f, .95f, .20f, "#d8b45a", M.At(0, .48f, 0), .05f).Box(1.16f, .42f, .22f, "#f2ead6", M.At(0, .58f, 0), .02f).Box(.62f, .22f, .23f, K, M.At(0, .55f, 0), .03f);
                    for (int s = -1; s <= 1; s += 2)
                        g.Ring(.085f, .028f, 14, 6, "#ffffff", M.At(s * .27f, .55f, .115f, M.PI / 2));
                    g.Box(.9f, .13f, .24f, "#b78f3a", M.At(0, .10f, 0), .02f);
                    break;
                default:
                    g.Box(.55f, 1.45f, .42f, K, M.At(0, .73f, 0), .08f).Box(.36f, .22f, .03f, "#8fb06a", M.At(0, 1.10f, .21f), .01f).Cyl(.045f, .03f, .75f, 8, "#15171a", M.At(.17f, 1.42f, 0));
                    for (int r = 0; r < 4; r++)
                        for (int i = 0; i < 3; i++)
                            g.Box(.09f, .07f, .03f, "#d9cdb0", M.At(-.12f + i * .12f, .78f - r * .13f, .215f), .01f);
                    break;
            }

            return g;
        }
    }

    /// <summary>The phone is a small lit room with mum in it.</summary>
    public class Phone
    {
        public readonly Transform root, room, glass;
        public readonly Material walls;
        public readonly Canary mum;

        public Phone(Stage S, Transform parent, float x, float y, float z)
        {
            var r = new Rng(3);
            root = S.Node(parent, x, y, z, "Phone");
            const float W = 2.15f, H = 4.0f;
            const string B = "#0d1014";
            S.Mesh(root, new Geo().Box(W + .16f, .12f, .24f, B, M.At(0, .06f, 0), .05f).Box(W + .16f, .12f, .24f, B, M.At(0, H + .06f, 0), .05f).Box(.12f, H, .24f, B, M.At(-W / 2 - .02f, H / 2 + .06f, 0), .05f).Box(.12f, H, .24f, B, M.At(W / 2 + .02f, H / 2 + .06f, 0), .05f).Box(1.3f, .12f, 1.1f, "#39424e", M.At(0, -.03f, -.2f), .04f), S.Mat("#ffffff", 1.2f, 60), true, "frame");
            room = S.Node(root, 0, 0, 0, "room");
            var w = new Geo();
            const string c = "#f0cfa0";
            w.Plane(W, H, c, M.At(0, H / 2 + .06f, -1.5f)).Plane(1.6f, H, c, M.At(-W / 2, H / 2 + .06f, -.75f, 0, M.PI / 2, 0)).Plane(1.6f, H, c, M.At(W / 2, H / 2 + .06f, -.75f, 0, -M.PI / 2, 0)).Plane(W, 1.6f, "#a8703f", M.At(0, .10f, -.75f, -M.PI / 2)).Plane(W, 1.6f, "#fbe9c8", M.At(0, H + .02f, -.75f, M.PI / 2)).Plane(1.25f, 1.35f, "#fffbe6", M.At(.18f, 2.75f, -1.48f), 1);
            w.Box(1.4f, .07f, .06f, "#c98f55", M.At(.18f, 2.04f, -1.45f), .01f).Box(1.4f, .07f, .06f, "#c98f55", M.At(.18f, 3.46f, -1.45f), .01f).Box(.07f, 1.45f, .06f, "#c98f55", M.At(.18f, 2.75f, -1.45f), .01f).Box(.07f, 1.45f, .06f, "#c98f55", M.At(-.50f, 2.75f, -1.45f), .01f).Box(.07f, 1.45f, .06f, "#c98f55", M.At(.86f, 2.75f, -1.45f), .01f);
            Props.Pot(w, M.At(.62f, .12f, -1.15f, 0, 0, 0, .8f), "#b5593a", .3f, .42f);
            for (int i = 0; i < 6; i++)
            {
                float rz = r.R(-.25f, .25f), len = .7f + r.R(0, .4f);
                Props.Blade(w, M.At(.62f, .45f, -1.15f, 0, i, rz), len, .05f, "#6f9a4a", .1f);
            }

            w.Box(1.9f, .10f, .5f, "#8a5a34", M.At(0, .72f, -.70f), .03f);
            walls = S.Mat(glow: 0);
            S.Mesh(room, w, walls, false, "walls");
            mum = new Canary(S, room, .98f, -1.75f, "#fff0dc");
            mum.root.localPosition = M.V(-.05f, 1.28f, -.72f);
            mum.fade = mum.fadeT = .20f;
            Glasses(S, mum);
            glass = S.Mesh(root, new Geo().Plane(W, H, "#05070b", M.At(0, H / 2 + .06f, .02f)), S.Mat("#ffffff", 2, 90), true, "screen off");
        }

        /// <summary>Mum's glasses.</summary>
        public static void Glasses(Stage S, Canary b)
        {
            var g = new Geo();
            for (int s = 1; s >= -1; s -= 2)
                g.Ring(.092f, .010f, 24, 5, "#5a2c18", M.At(.262f, .200f, .168f * s, 0, -s * .72f, -M.PI / 2));
            g.Tube(new[] { M.V(.328f, .205f, .100f), M.V(.350f, .222f, 0), M.V(.328f, .205f, -.100f) }, .010f, 5, "#5a2c18", Matrix4x4.identity);
            S.Mesh(b.head, g, S.Mat(), true, "glasses");
        }
    }
}
