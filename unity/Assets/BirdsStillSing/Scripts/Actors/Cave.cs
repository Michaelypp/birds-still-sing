using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The mine as a map: tunnels (ax, ay, bx, by, radius a, radius b) and halls (x, y, rx, ry) joined softly and turned into one relief of rock.</summary>
    public class Cave : IActor
    {
        readonly float[][] tunnels, halls;
        readonly float x0, y0, x1, y1;
        public Material m;
        Texture2D tex;
        byte[] mem;
        int mw, mh;
        float dc;
        bool dirty;
        readonly Stage S;
        const float Cell = .5f;

        public Cave(Stage stage, float[][] tunnelList, float[][] hallList, float ax, float ay, float bx, float by)
        {
            S = stage;
            tunnels = tunnelList;
            halls = hallList;
            x0 = ax;
            y0 = ay;
            x1 = bx;
            y1 = by;
        }

        static float Smin(float a, float b, float k)
        {
            float h = M.Clamp(.5f + .5f * (b - a) / k);
            return M.Lerp(b, a, h) - k * h * (1 - h);
        }

        /// <summary>Distance to the rock. Below zero is air.</summary>
        public float D(float x, float y)
        {
            float d = 1e9f;
            foreach (var t in tunnels)
            {
                float bx = t[2] - t[0], by = t[3] - t[1], k = M.Clamp(((x - t[0]) * bx + (y - t[1]) * by) / (bx * bx + by * by));
                d = Smin(d, M.Hypot(x - t[0] - bx * k, y - t[1] - by * k) - M.Lerp(t[4], t[5], k), 2.2f);
            }

            foreach (var e in halls)
            {
                float ux = (x - e[0]) / e[2], uy = (y - e[1]) / e[3], l = M.Hypot(ux, uy), g = Mathf.Max(1e-6f, M.Hypot(ux / e[2], uy / e[3]));
                d = Smin(d, l < .05f ? -Mathf.Min(e[2], e[3]) * (1 - l) : l * (l - 1) / g, 2.6f);
            }

            return d + (M.Noise2(x * .33f + 5, y * .33f) - .5f) * 1.9f + (M.Noise2(x * 1.1f, y * 1.1f + 40) - .5f) * .7f;
        }

        public Vector2 Grad(float x, float y)
        {
            const float e = .12f;
            var g = new Vector2(D(x + e, y) - D(x - e, y), D(x, y + e) - D(x, y - e));
            float l = g.magnitude;
            return l > 0 ? g / l : Vector2.zero;
        }

        public float Floor(float x, float y)
        {
            for (int k = 0; k < 200; k++)
            {
                if (D(x, y) > -.02f)
                    return y;
                y -= .1f;
            }

            return y;
        }

        /// <summary>Where the rock begins, coming from the right.</summary>
        public float Edge(float y, float x = 12)
        {
            for (int k = 0; k < 400; k++)
            {
                if (D(x, y) > -.05f)
                    return x;
                x -= .1f;
            }

            return x;
        }

        /// <summary>cliff: nothing where the air is deep. fade: the right end of the map dissolves.</summary>
        public void Build(Transform parent, bool cliff = false, bool fade = false)
        {
            int nx = Mathf.RoundToInt((x1 - x0) / Cell), ny = Mathf.RoundToInt((y1 - y0) / Cell), W = nx + 1;
            var dd = new float[W * (ny + 1)];
            var zz = new float[W * (ny + 1)];
            var ee = new float[W * (ny + 1)];
            var left = new float[W * (ny + 1)];
            var at = new Vector2[W * (ny + 1)];
            var g = new Geo();
            Matrix4x4 I = Matrix4x4.identity;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = x0 + i * Cell, y = y0 + j * Cell, d = dd[j * W + i] = D(x, y);
                    // the edge of a cliff is seen against the sky: its points move onto one smooth line
                    if (cliff && d < -.4f && d > -1.7f)
                    {
                        Vector2 q = Grad(x, y) * (.4f + d);
                        x -= q.x;
                        y -= q.y;
                        d = -.4f;
                    }

                    at[j * W + i] = new Vector2(x, y);
                    ee[j * W + i] = d;
                    float n = M.Noise2(x * .42f + 9, y * .42f + 2) * 1.5f + M.Noise2(x * 1.3f, y * 1.3f + 7) * .55f, back = -3.0f - M.SS(0, 3.2f, -d) * 2.2f + n * .9f, front = 1.9f + Mathf.Min(d * .28f, 1.6f) + n * .5f;
                    zz[j * W + i] = M.Lerp(back, front, M.SS(-.55f, .75f, d));
                }

            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    int k = j * W + i;
                    float z = zz[k], zx = (zz[k + (i < nx ? 1 : 0)] - zz[k - (i > 0 ? 1 : 0)]) / (2 * Cell), zy = (zz[k + (j < ny ? W : 0)] - zz[k - (j > 0 ? W : 0)]) / (2 * Cell), l = M.Hypot(zx, zy, 1), x = at[k].x, y = at[k].y, b = .55f + .6f * M.Noise2(x * .8f, y * .8f + 3);
                    float f = left[k] = fade ? 1 - M.SS(x1 - 13, x1 - 3, x + (M.Noise2(x * .45f, y * .45f + 70) - .5f) * 9) : 1, e = M.Clamp(ee[k] * .25f + .5f, .02f, .98f);
                    g.Vert(x, y, z, -zx / l, -zy / l, 1 / l, new Vector3(.085f * b * f, (1 - M.SS(-.1f, .5f, ee[k])) * f, e), z * .62f + ee[k] * .22f + M.Noise2(x * .2f, y * .2f + 11) * 1.2f, I);
                }

            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int a = j * W + i;
                    float lo = Mathf.Min(Mathf.Min(dd[a], dd[a + 1]), Mathf.Min(dd[a + W], dd[a + W + 1]));
                    if (lo > 4.5f || cliff && lo < -1.3f || fade && left[a] + left[a + 1] + left[a + W] + left[a + W + 1] < .08f)
                        continue;
                    g.Quad(a, a + 1, a + W + 1, a + W);
                }

            mw = Mathf.CeilToInt((x1 - x0) / .5f);
            mh = Mathf.CeilToInt((y1 - y0) / .5f);
            mem = new byte[mw * mh];
            tex = new Texture2D(mw, mh, TextureFormat.R8, false, true)
            { name = "what has been seen", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            S.Keep(tex);
            tex.LoadRawTextureData(mem);
            tex.Apply(false);
            m = S.Rock(1.9f, 1, tex);
            m.SetVector("_MemR", new Vector4(x0, y0, x1 - x0, y1 - y0));
            S.Mesh(parent, g, m, false, "Rock");
        }

        /// <summary>Lets something else in the mine stay visible in the same way as the rock.</summary>
        public void Share(Material q)
        {
            q.SetTexture("_Mem", tex);
            q.SetVector("_MemR", new Vector4(x0, y0, x1 - x0, y1 - y0));
            q.SetFloat("_MemK", 1);
        }

        /// <summary>What a ring has touched is remembered.</summary>
        public void Remember(float x, float y, float r0, float r1, float k)
        {
            const float s = .5f;
            byte v = (byte)(M.Clamp(k) * 255);
            int j1 = Mathf.Min(mh - 1, Mathf.FloorToInt((y + r1 - y0) / s)), i1 = Mathf.Min(mw - 1, Mathf.FloorToInt((x + r1 - x0) / s));
            for (int j = Mathf.Max(0, Mathf.FloorToInt((y - r1 - y0) / s)); j <= j1; j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt((x - r1 - x0) / s)); i <= i1; i++)
                {
                    float q = M.Hypot(x0 + (i + .5f) * s - x, y0 + (j + .5f) * s - y);
                    if (q < r0 || q > r1)
                        continue;
                    int n = j * mw + i;
                    if (mem[n] < v)
                        mem[n] = v;
                }

            dirty = true;
        }

        public void Tick(float dt, float t)
        {
            dc += dt;
            if (dc > .12f)
            {
                float f = Mathf.Exp(-dc * .33f);
                dc = 0;
                for (int i = 0; i < mem.Length; i++)
                    if (mem[i] > 30)
                        mem[i] = (byte)Mathf.Max(30, mem[i] * f);
                dirty = true;
            }

            if (dirty)
            {
                tex.LoadRawTextureData(mem);
                tex.Apply(false);
                dirty = false;
            }
        }

        public void Ledge(Transform parent, float x, float y, float w = 2.4f)
        {
            var g = new Geo().Box(w, .55f, 2.6f, new Vector3(.12f, 1, 0), M.At(x, y - .28f, -.9f, 0, 0, (M.Noise2(x, y) - .5f) * .12f), .16f);
            for (int i = 0; i < g.c.Count; i++)
            {
                var c = g.c[i];
                c.a = g.p[i].y * 1.4f + g.p[i].z * .5f;
                g.c[i] = c;
            }

            S.Mesh(parent, g, m, false, "Ledge");
        }
    }

    /// <summary>A bird that has stopped singing, or one that sings again.</summary>
    public class Sleeper : IActor
    {
        /// <summary>How close a sleeping bird has to be to hear you.</summary>
        public const float Reach = 8.5f;
        public readonly Canary b;
        public readonly float x, y;
        public readonly string tint;
        public bool on;
        public float k, hit, hum, glim;
        public int i = -1;
        readonly Fx.Halo h;
        readonly Chapter ch;
        readonly Fx fx;
        public Cave cave;
        readonly Hud.Tag dots, note;
        float ready;

        /// <summary>counts: three small circles over the bird say how often it was sung to.</summary>
        public Sleeper(Chapter chapter, Stage S, Fx lights, Hud ui, float px, float py, string color, float yaw, bool counts = false)
        {
            ch = chapter;
            fx = lights;
            b = new Canary(S, null, .84f, yaw, "#6d6a68", "#ffffff");
            b.fade = b.fadeT = 1;
            b.sleep = 1;
            b.root.localPosition = M.V(px, py + .44f, 0);
            x = px;
            y = py + .5f;
            tint = color;
            h = fx.AddHalo(px, py + .55f, .3f, 1.5f, color, 0);
            h.c = M.Rgb(color);
            h.k = 0;
            hum = 1 + M.Rnd() * 3;
            note = ui.AddTag(color, () => Stage.W(b.root, .05f, 1.25f, 0), "awake", 0);
            if (counts)
                dots = ui.AddTag(color, () => Stage.W(b.root, .05f, 1.3f, 0), "dots", 0);
        }

        /// <summary>Another note has arrived. After three it wakes up.</summary>
        public void Count()
        {
            hit++;
            dots?.Count((int)hit);
        }

        /// <summary>What can be seen of it from d away: pale circles are too far, bright ones can hear you; an awake bird has a note over its head.</summary>
        public void Look(float d, float dt, bool busy)
        {
            if (dots != null)
                dots.a = M.Damp(dots.a, on ? 0 : d < Reach ? 1 : d < 15 ? .38f : 0, 8, dt);
            note.a = M.Damp(note.a, on && d < 17 && !busy ? .85f : 0, 3, dt);
            if (!on && d < Reach && (ready -= dt) <= 0)
            {
                ready = 1.5f;
                fx.Pulse(P, tint, .55f, 2.6f, 2.8f, .3f);
            }
        }

        public Vector3 P => b.root.localPosition;

        public Vector3 Head()
        {
            return Stage.W(b.root, .1f, 1.0f, 0);
        }

        public void Wake()
        {
            if (on)
                return;
            on = true;
            b.Hop(.2f);
            ch.Woke(this);
            cave?.Remember(x, y, 0, 8, .9f);
        }

        public void Tick(float dt, float t)
        {
            b.Tick(dt, t);
            k = M.Damp(k, on ? 1 : 0, 2, dt);
            b.sleep = 1 - k;
            Vector3 c = Vector3.Lerp(M.Rgb("#6d6a68"), M.Rgb(tint, 1.15f), k);
            b.Tint(c.x, c.y, c.z);
            h.k = k * .20f + glim * .5f;
            glim = M.Damp(glim, 0, 4, dt);
        }
    }
}
