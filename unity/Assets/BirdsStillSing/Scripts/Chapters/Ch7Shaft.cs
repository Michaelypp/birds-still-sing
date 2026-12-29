using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>7. Graduation. The lift goes down, past everybody who went before.</summary>
    public class Ch7Shaft : Chapter
    {
        class Cap
        {
            public Transform n;
            public float v, w;
            public bool on;
        }

        class Layer
        {
            public float y0, a, hold, min;
            public Hud.Tag tag;
        }

        Transform top, well;
        Material rock;
        readonly List<Cap> caps = new List<Cap>();
        readonly Transform[] walls = new Transform[5];
        readonly List<Layer> lay = new List<Layer>();
        float deep, vy;

        const float ROUND = 60, LINES = 1.6f;

        // the end of a round runs over into its beginning
        static float Loop(Func<float, float, float> f, float x, float y)
        {
            return M.Lerp(f(x, y), f(x, y - ROUND), M.SS(ROUND - 8, ROUND, y));
        }

        /// <summary>A wall that goes round: after ROUND it begins again, and nobody sees where. This is the piece of it from y0 up.</summary>
        static void Wall(Stage S, Transform parent, float y0, float h, Material m, float w)
        {
            var g = new Geo();
            int nx = 26, ny = Mathf.RoundToInt(h * 1.65f);
            Func<float, float, float>
                bumps = (x, y) => M.Noise2(x * .55f, y * .55f) * 1.6f + M.Noise2(x * 1.7f, y * 1.7f) * .5f + M.Noise2(x * 4, y * 4) * .16f,
                bends = (x, y) => M.Noise2(x * .35f, y * .3f) * 1.5f,
                stripes = (x, y) => .75f + .5f * M.Noise2(3, y * 2.3f);
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = (i / (float)nx - .5f) * w, y = y0 + j / (float)ny * h, e = .08f, z = Loop(bumps, x, y), a = -(Loop(bumps, x + e, y) - z) / e, b = -(Loop(bumps, x, y + e) - z) / e, l = M.Hypot(a, b, 1), k = M.Clamp(z * .5f);
                    // 55 lines to a round, every fifth one strong
                    g.Vert(x, y - y0, z, a / l, b / l, 1 / l, M.V(M.Lerp(.060f, .115f, k) * Loop(stripes, x, y), 1, 0), y * 55 / ROUND / LINES + Loop(bends, x, y) + z * .35f, Matrix4x4.identity);
                }

            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i;
                    g.Quad(a, a + 1, a + nx + 2, a + nx + 1);
                }

            S.Mesh(parent, g, m, false, "rock");
        }

        public override void Build()
        {
            Dusk(0);
            S.bloom = .9f;
            S.vig = .6f;
            S.shSize = 8;
            S.drift = .1f;
            top = S.Node(R, 0, 0, 0, "above ground");
            var g = new Geo();
            const string W = "#3a2c25";
            Matrix4x4 I = Matrix4x4.identity;
            Func<float, float> half = y => M.Lerp(4.6f, .9f, (y + 4) / 11.6f);
            for (int s = -1; s <= 1; s += 2)
            {
                g.Tube(new[] { M.V(s * 4.6f, -4, -1.2f), M.V(s * .9f, 7.6f, -1.2f) }, .16f, 8, W, I).Tube(new[] { M.V(s * 4.6f, -4, 1.6f), M.V(s * .9f, 7.6f, .4f) }, .16f, 8, W, I);
                for (int k = 0; k < 4; k++)
                {
                    float y = -2 + k * 2.4f, x = half(y);
                    g.Tube(new[] { M.V(s * x, y, -1.2f), M.V(s * x, y, 1.3f) }, .07f, 6, W, I);
                }
            }

            for (int k = 1; k < 4; k++)
            {
                float y = 1.8f + k * 1.9f, x = half(y);
                g.Tube(new[] { M.V(-x, y, -1.2f), M.V(x, y, -1.2f) }, .09f, 6, W, I);
            }

            g.Ring(.75f, .07f, 32, 8, "#6b5443", M.At(0, 7.4f, .1f, M.PI / 2));
            for (int k = 0; k < 6; k++)
            {
                float a = k / 6f * M.TAU;
                g.Tube(new[] { M.V(0, 7.4f, .1f), M.V(M.Cos(a) * .75f, 7.4f + M.Sin(a) * .75f, .1f) }, .03f, 5, "#6b5443", I);
            }

            g.Lathe(new[] { 4.05f, -5.2f, 4.05f, -4.02f, 4.25f, -4.0f, 34, -4.0f }, 64, "#4a3b30", I);
            S.Mesh(top, g, S.Mat("#ffffff", .15f), true, "headframe");
            S.Mesh(top, new Geo().Slab(new[] { -40, 0, -30, 4.5f, -21, 2.4f, -12, 6.4f, -3, 3.0f, 8, 5.6f, 17, 2.8f, 27, 6.0f, 40, 0 }, .4f, "#5a4338", M.At(0, -5, -26)), S.Mat(), false, "hills");
            var q = new Geo();
            const int A = 72, B = 60;
            for (int j = 0; j <= B; j++)
                for (int i = 0; i <= A; i++)
                {
                    float a = i / (float)A * M.TAU, r = 4.1f + M.Noise2(i % A * .5f, j * .8f) * .55f, C = M.Cos(a), D = M.Sin(a), b = .6f + M.Noise2(j * 1.7f, 3) * .9f;
                    q.Vert(C * r, -4 - j * 1.5f, D * r, -C, .1f, -D, M.V(.10f * b, 1, 0), j * .8f + M.Noise2(i % A * .4f, j * .5f) * 1.2f, I);
                }

            for (int j = 0; j < B; j++)
                for (int i = 0; i < A; i++)
                {
                    int a = j * (A + 1) + i;
                    q.Quad(a, a + 1, a + A + 2, a + A + 1);
                }

            well = S.Mesh(top, q, S.Rock(1.1f, twoSided: true), false, "well");
            CageAndBird(null, -.9f);
            bird.fade = bird.fadeT = .8f;
            S.Mesh(cage.root, new Geo().Tube(new[] { M.V(0, Cage.Top, 0), M.V(0, Cage.Top + 40, 0) }, .022f, 5, "#8a7258", I), S.Mat(), false, "cable");
            Mesh cap = new Geo().Box(.62f, .05f, .62f, "#1b1d24", M.At(0, .12f, 0), .015f).Lathe(new[] { .20f, -.02f, .24f, .12f }, 14, "#1b1d24", I).Tube(new[] { M.V(0, .15f, 0), M.V(.30f, .13f, .30f), M.V(.31f, -.12f, .31f) }, .014f, 5, "#e0a83a", I).Build("graduation cap");
            S.Keep(cap);
            Material cm = S.Mat(twoSided: true);
            var rr = new Rng(12);
            for (int i = 0; i < 16; i++)
            {
                float x = rr.R(-7, 7), z = rr.R(-4, 2.5f);
                Transform n = S.Node(top, x, -6, z, "cap");
                S.Mesh(n, cap, cm);
                caps.Add(new Cap { n = n, w = rr.R(-3, 3) });
            }

            rock = S.Rock(LINES, 1.0f);
            for (int k = 0; k < 5; k++)
            {
                walls[k] = S.Node(R, 0, -100, -3.4f, "wall " + k);
                Wall(S, walls[k], (ROUND - 12 * k) % ROUND, 12, rock, 22);
            }

            S.Cut(.9f, 2.2f, 13.5f, .5f, 1.9f, 0, 33);
            au.Music(G.content.Music("shaft"));
        }

        // 0 evening above ground, 1 dark
        void Dusk(float k)
        {
            S.Sky("#7f9fce", "#ffb27a", "#a86a58", 1 - k * .55f);
            S.Sun(-.6f, .34f, -.55f, "#ffb070", 2.2f * (1 - k), .9f);
            S.Amb("#b48f8a", "#6a4a42", M.Lerp(.85f, .05f, k));
            S.Fog(k > .5f ? "#050404" : "#e09a78", 14, 60, k > .5f ? .9f : .75f);
            S.lamp[0].Set(1.5f, 3.4f, 6, 12, "#ffe0c0", M.Lerp(.85f, .10f, k));
            S.lamp[1].Set(0, 1.7f, 1.0f, 5.5f, "#ffb648", M.Lerp(.2f, .62f, k));
        }

        public override void OnNote(int i)
        {
            if (!canSing)
                return;
            base.OnNote(i);
            foreach (var l in lay)
            {
                float d = Mathf.Abs(l.y0 + deep - 1.6f);
                if (d < 6.2f)
                {
                    var q = l;
                    After(d / 9, () =>
                    {
                        q.a = 1;
                        q.hold = 2.2f;
                        q.min = .16f;
                    });
                }
            }
        }

        protected override void Each(float dt, float t)
        {
            foreach (var c in caps)
                if (c.on)
                {
                    c.v = Mathf.Max(-1.5f, c.v - 5.2f * dt);
                    var q = c.n.localPosition;
                    c.n.localPosition = M.V(q.x + M.Sin(t + c.w) * .3f * dt, q.y + c.v * dt, q.z);
                    c.n.localRotation = c.n.localRotation * M.XYZ(c.w * dt, 0, c.w * .7f * dt);
                }

            deep += vy * dt;
            top.localPosition = M.V(0, deep, 0);
            if (vy > .1f && M.Rnd() < dt * 6)
                cage.Kick((M.Rnd() - .5f) * .02f);
            for (int k = 0; k < 5; k++)
            {
                float y = -18.4f - k * 12 + deep;
                while (deep > 8 && y > 14)
                    y -= ROUND;
                walls[k].localPosition = M.V(0, y, -3.4f);
            }

            foreach (var l in lay)
            {
                l.hold -= dt;
                if (l.hold < 0)
                    l.a = Mathf.Max(l.min, l.a - dt * .7f);
                l.tag.a = l.a;
            }

            if (canSing && inp.Acted())
                OnNote(NextOwn());
        }

        IEnumerator CutTo(Action f)
        {
            Ease(.3f, k => S.expo = 1 - k);
            yield return .34f;
            f();
            Ease(.5f, k => S.expo = k);
            yield return .1f;
        }

        public override IEnumerator Run()
        {
            yield return .4f;
            int[] fan = { 0, 2, 3, 4, 2, 4 };
            float[] when = { 0, .14f, .28f, .42f, .62f, .62f };
            for (int i = 0; i < 6; i++)
                au.Note("flock", fan[i], .8f, 0, 0, when[i]);
            au.Note("flock", 0, .8f, 0, 1, .62f);
            for (int i = 0; i < caps.Count; i++)
            {
                var c = caps[i];
                c.on = true;
                c.v = 7.5f + i % 5 * .9f;
                var q = c.n.localPosition;
                c.n.localPosition = M.V(q.x, -5, q.z);
            }

            string[] col = { "#ffcf5a", "#ff7a5a", "#7ad0ff", "#ffffff" };
            for (int i = 0; i < 60; i++)
                fx.AddSpark(-7 + M.Rnd() * 14, 7 + M.Rnd() * 3, -2 + M.Rnd() * 4, 0, -.8f, 0, .07f, col[i % 4], .8f, 5, 0, .1f, 1.2f);
            var b = ui.AddTag(ui.T("g1"), M.V(0, 5.0f, 1), "price");   // 恭喜毕业！祝你鹏程万里！
            yield return 3.6f;
            yield return ui.Say("g2");   // 他们说，天高任鸟飞。
            yield return .3f;
            var s = ui.AddTag(ui.T("g3"), () => Stage.W(cage.root, 0, 2.75f, 1.4f), "num");   // 新人通道 ↓
            au.Play("lift", 1);
            S.shake = .5f;
            cage.Kick(.08f);
            yield return 1.1f;
            b.Off();
            // down
            Ease(2.4f, k => vy = k * 3.1f);
            Ease(4.6f, k => Dusk(k));
            S.To(.55f, 2.6f, 9.5f, .3f, 1.6f, 0, 36, .8f);
            au.Play("lift", .7f, .8f);
            yield return 1.5f;
            yield return CutTo(() =>
            {
                s.Off();
                S.Cut(2.3f, -6.2f, 1.5f, 1.15f, 8, -.1f, 66);
                S.drift = .05f;
            });
            yield return .4f;
            yield return ui.Say("g4");   // 电梯只有一个方向。
            yield return 1.2f;
            yield return CutTo(() =>
            {
                well.gameObject.SetActive(false);
                S.Cut(.6f, 1.9f, 12.4f, .4f, 1.7f, 0, 33);
                S.drift = .1f;
            });
            yield return .5f;
            ui.Hint("g5", true);   // 空格：唱一声，看看四周
            canSing = true;
            G.free = true;
            // who was here before: a wall of names, left and right, large and small. The last one stands alone
            var L = G.content.List("strata");
            vy = 3.1f;
            float y0 = -deep - 5.5f, gap = G.content.Num("shaftGap");
            int N = L.Count - 1;
            float[] side = { 5.0f, 3.9f, 5.9f, 4.5f }, big = { 34, 23, 27, 30 };
            bool tall = S.w < S.h;
            for (int i = 0; i <= N; i++)
            {
                bool last1 = i == N;
                int k = i / 2 % 4;
                float x = (last1 ? 3.9f : side[k]) * (i % 2 == 1 ? 1 : -1) * (tall ? 1 : Mathf.Min(1, S.cam.aspect / 1.55f));
                var o = new Layer { y0 = y0 - i * gap - (last1 ? 3 : 0) };
                o.tag = ui.AddTag(G.content.Pick(L[i]), () => M.V(x, o.y0 + deep, -1.6f), "lay", 0, .5f, .5f, (last1 ? 64 : big[k]) * (tall ? .76f : 1));
                lay.Add(o);
            }

            float end = -lay[N].y0 + .55f, idle = 0;
            bool told = false;
            while (deep < end)
            {
                idle += G.dt;
                if (lay.Exists(l => l.a > .5f))
                {
                    idle = 0;
                    if (!told)
                    {
                        told = true;
                        ui.Hint(null);
                    }
                }

                if (idle > 6)
                {
                    ui.Hint("g5", true);   // 空格：唱一声，看看四周
                    told = false;
                    idle = 0;
                }

                if (M.Rnd() < G.dt * .5f)
                    au.Play("lift", .12f, 1.3f);
                yield return null;
            }

            ui.Hint(null);
            // here the lift stops for a moment
            var last = lay[N];
            last.a = 1;
            last.hold = 5;
            canSing = false;
            G.free = false;
            Ease(.7f, k => vy = 3.1f * (1 - k));
            yield return .5f;
            au.Play("lift", .6f, .75f);
            cage.Kick(.04f);
            bird.LookAt(.7f, .05f);
            yield return 2.9f;
            bird.LookAt(0, 0);
            Ease(1.4f, k => vy = 3.1f * k);
            yield return 1.6f;
            yield return ui.Say("g6");   // 以前，矿工下井会带一只金丝雀。
            yield return ui.Say("g7");   // 不是为了听它唱歌。
            yield return ui.Say("g8", 2.6f);   // 是为了知道，它什么时候不唱了。
            Ease(1.2f, k => vy = 3.1f * (1 - k));
            yield return 1.2f;
            au.Play("lift", 1, .7f);
            S.shake = .7f;
            cage.Kick(.05f);
            yield return 1.0f;
        }
    }
}
