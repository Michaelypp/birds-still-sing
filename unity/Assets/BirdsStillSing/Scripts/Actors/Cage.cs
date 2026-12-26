using System;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The cage is also an instrument: the five bars in front are the notes 1 to 5.</summary>
    public class Cage : IActor
    {
        public const float Rad = 1.5f, High = 2.35f, Top = 3.62f, Perch = .62f;
        public const string Gold = "#ff9f33";

        public class Str
        {
            public Transform n;
            public Material m;
            public float x, z, hit, lit;
        }

        /// <summary>pivot hangs at the top and swings; root is the floor.</summary>
        public readonly Transform pivot, root, perch;
        public readonly Str[] strings = new Str[5];
        public readonly float[] wob = new float[5];
        readonly Transform rest;
        readonly Stage S;
        readonly Material m;
        readonly string tint;
        float a, av, b, bv;
        /// <summary>Only after TakeApart: the other thirteen bars and the dome.</summary>
        public Transform[] more;
        public Transform dome;

        public static Geo Shape(int n = 18, float r = .021f, int seg = 6, Func<int, bool> skip = null, bool withDome = true, bool withBase = true, int d = 9, int rs = 54)
        {
            var g = new Geo();
            const string w = "#ffffff";
            Matrix4x4 I = Matrix4x4.identity;
            for (int k = 0; k < n; k++)
            {
                float a = k / (float)n * M.TAU, x = M.Sin(a) * Rad, z = M.Cos(a) * Rad;
                if (skip == null || !skip(k))
                    g.Tube(new[] { M.V(x, .08f, z), M.V(x, High, z) }, r, seg, w, I);
                if (!withDome)
                    continue;
                var p = new Vector3[d + 1];
                for (int i = 0; i <= d; i++)
                {
                    float u = i / (float)d, e = M.Cos(u * M.PI / 2) * .93f + .07f;
                    p[i] = M.V(M.Sin(a) * Rad * e, High + M.Sin(u * M.PI / 2) * 1.02f, M.Cos(a) * Rad * e);
                }

                g.Tube(p, r, seg, w, I);
            }

            if (withDome)
            {
                g.Ring(Rad, .034f, rs, seg, w, M.At(0, High, 0));
                g.Ball(.13f, .10f, .13f, w, M.At(0, High + 1.04f, 0), 0, 12, 8);
                g.Ring(.15f, .024f, 18, seg, w, M.At(0, Top - .08f, 0, M.PI / 2, 0, 0));
                g.Ring(Rad, .022f, rs, seg, w, M.At(0, 2.02f, 0));
            }

            if (withBase)
            {
                g.Lathe(new[] { .01f, -.10f, 1.50f, -.10f, 1.64f, -.05f, 1.68f, .02f, 1.66f, .08f, 1.60f, .095f, 1.56f, .06f, 1.52f, .03f, .01f, .03f }, rs, w, I);
                g.Ring(Rad, .030f, rs, seg, w, M.At(0, .10f, 0));
            }

            return g;
        }

        static bool Front(int k)
        {
            return k <= 2 || k >= 16;
        }

        public Cage(Stage stage, Transform parent, string color = Gold)
        {
            S = stage;
            tint = color;
            pivot = S.Node(parent, 0, Top, 0, "Cage");
            root = S.Node(pivot, 0, -Top, 0, "floor");
            m = S.Mat(tint, .8f, 46, 1);
            S.Mesh(root, Shape(skip: k => true, withDome: false), m, true, "base");
            rest = S.Mesh(root, Shape(skip: Front, withBase: false), m, true, "bars and dome");
            for (int i = 0; i < 5; i++)
            {
                float q = M.Rad((i - 2) * 20), x = M.Sin(q) * Rad, z = M.Cos(q) * Rad;
                var sm = S.Mat(tint, .8f, 46, 1);
                sm.SetVector("_WobY", new Vector4(.1f, High));
                var p = new Vector3[27];
                for (int k = 0; k <= 26; k++)
                    p[k] = M.V(0, .08f + (High - .08f) * k / 26f, 0);
                var n = S.Node(root, x, 0, z, "string " + (i + 1));
                S.Mesh(n, new Geo().Tube(p, .029f, 8, "#ffffff", Matrix4x4.identity), sm);
                strings[i] = new Str { n = n, m = sm, x = x, z = z };
            }

            perch = S.Mesh(root, new Geo().Cyl(.036f, .036f, Rad * 2 - .06f, 10, "#8a5a34", M.At(Rad - .03f, Perch, 0, 0, 0, M.PI / 2)), S.Mat(), true, "perch");
        }

        /// <summary>For building it bar by bar, or opening the roof.</summary>
        public void TakeApart(bool show)
        {
            rest.gameObject.SetActive(false);
            foreach (var s in strings)
                s.n.gameObject.SetActive(show);
            more = new Transform[13];
            for (int k = 3; k < 16; k++)
            {
                int kk = k;
                more[k - 3] = S.Node(root, 0, 0, 0, "bar");
                S.Mesh(more[k - 3], Shape(skip: j => j != kk, withBase: false, withDome: false), m);
                more[k - 3].gameObject.SetActive(show);
            }

            dome = S.Node(root, 0, 0, 0, "dome");
            S.Mesh(dome, Shape(skip: j => true, withBase: false), m);
            dome.gameObject.SetActive(show);
        }

        /// <summary>0 shut, 1 thrown back: the dome turns on its left edge.</summary>
        public void Open(float k)
        {
            float q = k * 2.05f, c = M.Cos(q), s = M.Sin(q);
            dome.localRotation = M.XYZ(0, 0, q);
            dome.localPosition = M.V(-Rad + Rad * c + High * s, High - (-Rad * s + High * c), 0);
        }

        public void Whole()
        {
            foreach (var n in more)
                n.gameObject.SetActive(false);
            dome.gameObject.SetActive(false);
            rest.gameObject.SetActive(true);
            foreach (var s in strings)
            {
                s.n.gameObject.SetActive(true);
                s.n.localPosition = M.V(s.x, 0, s.z);
            }
        }

        public void Pluck(int i, float k = 1)
        {
            wob[i] = Mathf.Max(wob[i], .055f * k);
            strings[i].hit = 1;
        }

        public void Kick(float v, float w = 0)
        {
            av += v;
            bv += w;
        }

        public Vector3 At(int i, float y = 1.2f)
        {
            return Stage.W(strings[i].n, 0, y, 0);
        }

        public void Tick(float dt, float t)
        {
            av += (-7.5f * a - .9f * av) * dt;
            a += av * dt;
            bv += (-7.5f * b - .9f * bv) * dt;
            b += bv * dt;
            pivot.localRotation = M.XYZ(b, 0, a);
            Vector3 c = M.Rgb(tint);
            for (int i = 0; i < 5; i++)
            {
                wob[i] *= Mathf.Exp(-3.6f * dt);
                var s = strings[i];
                s.hit *= Mathf.Exp(-3 * dt);
                s.m.SetFloat("_Wob", wob[i] < .0006f ? 0 : wob[i]);
                s.m.SetVector("_Tint", c * (1 + s.hit * 2.2f + s.lit * 1.6f));
            }
        }
    }
}
