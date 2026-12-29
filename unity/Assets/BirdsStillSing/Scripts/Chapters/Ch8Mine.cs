using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>8. The mine. There is light only where somebody has already been, and where somebody sings.</summary>
    public class Ch8Mine : Chapter
    {
        /// <summary>The way through, for the dust in the draught and for tests.</summary>
        public static readonly Vector2[] Path = { P2(-2, 0), P2(12, .3f), P2(22, -.4f), P2(24.5f, -7), P2(27, -14), P2(36, -20), P2(46, -19), P2(54, -23), P2(66, -27), P2(79, -28), P2(88, -36), P2(98, -40), P2(108, -37), P2(116, -33), P2(128, -33), P2(141, -32), P2(154, -31), P2(178, -31) };

        static Vector2 P2(float x, float y)
        {
            return new Vector2(x, y);
        }

        class Cart
        {
            public Transform n;
            public Parrot pr;
            public float v;
        }

        class Old
        {
            public float x, y;
            public bool seen;
            public Hud.Tag tag;
            public Fx.Halo lamp;
        }

        class Wave
        {
            public float x, y, r, max, k;
        }

        struct Light
        {
            public float d, x, y, z, r, k;
            public string c;
        }

        Cave cave;
        Vector2 p, v;
        Fx.Halo halo;
        float cool, gas, lampK, fy, rest, wing, motes;
        Cage gc;
        readonly List<Vector2> lamps = new List<Vector2>();
        readonly List<Cart> carts = new List<Cart>();
        readonly List<Old> olds = new List<Old>();
        readonly List<Wave> waves = new List<Wave>();
        readonly List<Light> near = new List<Light>();
        readonly List<Sleeper> all = new List<Sleeper>();
        Hud.Tag tag1, tag3, tag4, parTag;
        Sleeper first, gasB;
        readonly List<Sleeper> choir = new List<Sleeper>();
        Parrot par, edge;
        Transform line;
        int carry, seen, woke;
        float reach;
        bool on, keyed, speaking, left, leftSaid;
        readonly Queue<KeyValuePair<Sleeper, string>> queue = new Queue<KeyValuePair<Sleeper, string>>();
        const float ParX = 70.6f;
        public Vector2 At => p;
        public bool Flying => on;
        public Sleeper First => first;
        public Sleeper InBadAir => gasB;
        public List<Sleeper> Choir => choir;
        public Parrot Par => par;
        public int Woken => woke;
        public Cave Rock => cave;
        /// <summary>0 alone, 1 it has woken up, 2 it hangs from your leg.</summary>
        public int Carry => carry;
        public override string State => echoing ? "s_echo" : on ? "" : base.State;
        /// <summary>How long nothing has happened, and which place the story is waiting at (1 to 7), whether the light is under way and how often a place has called, for tests.</summary>
        public float Lost => lost;
        public int Goal => goal;
        public bool Leading => lead.k > 0;

        public int Calls
        {
            get;
            private set;
        }

        public override void Build()
        {
            S.Sky("#020203", "#030303", "#020202");
            S.Amb("#0d0b0c", "#070606", 1);
            S.Fog("#020202", 24, 60, 1);
            S.bloom = 1.05f;
            S.vig = .55f;
            S.drift = 0;
            S.expo = 1.05f;
            reach = G.content.Num("ringReach");
            cave = Add(new Cave(S, new[] { T(-4, .2f, 34, .2f, 4.3f, 4.1f), T(23.5f, -2, 27, -14, 2.7f, 2.9f), T(27, -14, 36, -20, 2.9f, 3.3f), T(36, -20, 46, -19, 3.4f, 3.5f), T(46, -19, 56, -24, 3.2f, 3.6f), T(56, -24, 79, -28, 4, 3.6f), T(79, -28, 88, -36, 3.3f, 3.2f), T(88, -36, 98, -40, 3.2f, 3.7f), T(98, -40, 109, -37, 3.6f, 3.4f), T(109, -37, 118, -33, 3.4f, 4.4f), T(138, -33, 156, -31, 4.0f, 4.6f), T(156, -31, 190, -30, 6, 17) }, new[] { T(67.5f, -27, 12.5f, 7.4f), T(127, -33.5f, 16, 9.4f) }, -18, -58, 176, 14));
            cave.Build(R, fade: true);
            bird = Add(new Canary(S, R, .84f, -.4f));
            bird.fade = bird.fadeT = .72f;
            halo = fx.AddHalo(0, 0, 0, 2.0f, "#ffb648", .16f);
            lead = fx.AddHalo(0, 0, 0, .7f, "#ffe0a0", 1.7f);
            lead.k = 0;
            LitPart();
            Birds();
            Relics();
            for (int i = 0; i < 34; i++)
            {
                float x = M.Lerp(83, 112, i / 33f);
                fx.AddHalo(x + M.Rnd() * 2, WayY(x) + (M.Rnd() - .5f) * 6, -1 + M.Rnd() * 2, 2.6f + M.Rnd() * 1.6f, "#7a5a9a", .035f);
            }

            left = G.save.left >= 0 && G.save.runs > 0;
            if (left)
                fx.AddHalo(109, -38.6f, 0, 1.1f, "#ffd27a", .35f);
            edge = Add(new Parrot(S, R, 5, 2.2f));
            edge.root.localPosition = M.V(155.0f, -30.2f, 0);
            S.Cut(p.x + 2, p.y + 1.1f, 15, p.x + 1.4f, p.y + .6f, 0, 42);
            au.Music(G.content.Music("mine"));
        }

        static float[] T(params float[] q)
        {
            return q;
        }

        /// <summary>Height of the way at x.</summary>
        static float WayY(float x)
        {
            for (int k = 1; k < Path.Length; k++)
                if (Path[k].x > x)
                    return M.Lerp(Path[k - 1].y, Path[k].y, (x - Path[k - 1].x) / (Path[k].x - Path[k - 1].x));
            return Path[Path.Length - 1].y;
        }

        // rails, carts, signs and the door that does not open
        void LitPart()
        {
            fy = cave.Floor(12, 0) + .18f;
            gc = Add(new Cage(S, R));
            gc.TakeApart(true);
            gc.Open(1);
            gc.pivot.localScale = Vector3.one * .84f;
            float gy = cave.Floor(1, 0) + 3.62f * .84f + .1f;
            gc.pivot.localPosition = M.V(1, gy, -.2f);
            p = P2(1, gy - 3.62f * .84f + (Cage.Perch + .53f) * .84f);
            var g = new Geo();
            foreach (float z in new[] { -1.35f, .35f })
                g.Box(33, .12f, .12f, "#8fa3aa", M.At(19, fy + .08f, z), .03f);
            for (float x = 3; x < 35; x += 1.3f)
                g.Box(.28f, .10f, 2.5f, "#3a3230", M.At(x, fy, -.5f), .03f);
            g.Box(1.2f, 8.8f, 5, "#48555c", M.At(33.6f, .3f, -.8f), .12f);
            for (int i = 0; i < 5; i++)
                g.Ring(.26f, .05f, 24, 6, "#8fa3aa", M.At(32.96f, 2.0f, -2.2f + i * .75f, 0, 0, M.PI / 2));
            for (int k = 0; k < 4; k++)
                g.Box(.1f, .3f, 5, "#5f6f77", M.At(32.95f, -2.6f + k * .42f, -.8f), .02f);
            var sb = new Geo();
            sb.Box(5.6f, .95f, .12f, "#142024", M.At(8, 3.0f, -1.6f), .04f).Box(4.4f, .95f, .12f, "#142024", M.At(21.0f, -2.35f, -1.6f), .04f).Box(5.6f, .95f, .12f, "#142024", M.At(29.9f, 2.2f, -1.6f), .04f);
            for (int s = -1; s <= 1; s += 2)
            {
                g.Tube(new[] { M.V(8 + s * 2.2f, 3.4f, -1.6f), M.V(8 + s * 2.2f, 5.2f, -1.6f) }, .03f, 5, "#5f6f77", Matrix4x4.identity);
                g.Tube(new[] { M.V(29.9f + s * 2.2f, 2.6f, -1.6f), M.V(29.9f + s * 2.2f, 5.2f, -1.6f) }, .03f, 5, "#5f6f77", Matrix4x4.identity);
            }
            S.Mesh(R, g, S.Mat("#ffffff", .5f, 26), false, "rails and door");
            S.Mesh(R, sb, S.Mat(), false, "signs");
            Material lm = S.Mat(Parrot.Mint);
            for (float x = 6; x < 34; x += 6.5f)
            {
                S.Mesh(R, new Geo().Box(1.7f, .12f, .4f, "#e9fffa", M.At(x, 3.55f, -1.4f), .03f, 3), lm, false, "lamp");
                lamps.Add(P2(x, 3.2f));
            }

            for (int i = 0; i < 4; i++)
            {
                Transform n = S.Node(R, 5 + i * 7.5f, fy + .55f, -.5f, "cart");
                var q = new Geo().Box(1.8f, .85f, 1.3f, "#59666d", M.At(0, .1f, 0), .10f);
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2)
                        q.Cyl(.22f, .22f, .10f, 14, "#2a3136", M.At(a * .55f, -.38f, b * .75f, M.PI / 2));
                for (int k = 0; k < 7; k++)
                    q.Ball(.28f, .22f, .28f, k % 3 != 0 ? "#23211f" : "#caa04a", M.At(-.6f + k * .2f, .55f + k % 2 * .1f, (k % 3 - 1) * .3f), 0, 8, 6);
                S.Mesh(n, q, S.Mat("#ffffff", .4f), false, "coal");
                var pr = Add(new Parrot(S, n, 5, 1.4f));
                pr.root.localPosition = M.V(0, 1.25f, 0);
                carts.Add(new Cart { n = n, pr = pr, v = 2.4f });
            }

            tag1 = ui.AddTag(ui.T("w1"), M.V(8, 3.0f, -1.5f), "sign");   // 本区已 100% 自动化
            tag3 = ui.AddTag(ui.T("w3"), M.V(29.9f, 2.2f, -1.5f), "sign");   // 应届生入口 · 需五年经验
            tag4 = ui.AddTag(ui.T("w4") + " ↓", M.V(21.0f, -2.35f, -1.5f), "sign");   // 未探明 · 无数据
        }

        Sleeper Bird(float x, float y, string tint, bool toLeft, bool counts = true)
        {
            cave.Ledge(R, x, y);
            var s = Add(new Sleeper(this, S, fx, ui, x, y, tint, toLeft ? M.PI + .5f : -.5f, counts));
            s.cave = cave;
            all.Add(s);
            return s;
        }

        void Birds()
        {
            first = Bird(47.5f, -20.4f, G.save.friend ? "#c9f08a" : "#f2c6a0", true, false);
            gasB = Bird(99, -41.6f, "#d8a0ff", true);
            float[] x = { 115.5f, 119.2f, 122.4f, 127.5f, 130.8f, 134.6f, 138.4f }, y = { -34.6f, -39.0f, -29.6f, -40.4f, -29.2f, -38.2f, -30.4f };
            string[] c = { "#8fd8ff", "#ffb0c0", "#fff0a0", "#a0ffd0", "#ffc08a", "#c0b4ff", "#ff9a8a" };
            for (int i = 0; i < 7; i++)
            {
                var b = Bird(x[i], y[i], c[i], i % 2 == 1 || i > 4);
                b.i = i;
                choir.Add(b);
            }
        }

        // everything that was once the newest thing
        void Relics()
        {
            Material rm = S.Mat("#ffffff", .4f, 20);
            float[] x = { 60, 63.4f, 66.8f, 74.4f, 77.2f }, a = { .10f, -.12f, .16f, -.2f, .35f };
            for (int k = 0; k < 5; k++)
            {
                float y = cave.Floor(x[k], -26);
                Transform n = S.Node(R, x[k], y - .05f, -.7f, "relic");
                n.localRotation = M.XYZ(0, a[k] * 1.5f, a[k]);
                S.Mesh(n, Props.Relic(k), rm, false);
                olds.Add(new Old { x = x[k], y = y + .7f, tag = ui.AddTag(G.content.Line("relics", k), M.V(x[k], y + (k == 4 ? 3.15f : 2.35f), -.5f), "lt", 0), lamp = fx.AddHalo(x[k], y + .6f, .6f, 1.25f, "#ffb95a", .42f) });
                olds[k].lamp.k = 0;
            }

            float[] bx = { 69.0f, 72.7f, 75.9f, 62.0f }, ba = { 1.9f, -1.7f, .4f, 2.3f };
            int[] bk = { 1, 2, 3, 2 };
            for (int k = 0; k < 4; k++)
            {
                Transform n = S.Node(R, bx[k], cave.Floor(bx[k], -26) + .35f, -1.7f, "an older version");
                n.localRotation = M.XYZ(.3f, ba[k], ba[k]);
                S.Mesh(n, Parrot.Body(bk[k]), rm, false);
            }

            float py = cave.Floor(ParX, -26);
            par = Add(new Parrot(S, R, 1, .95f));
            par.root.localPosition = M.V(ParX, py + .50f, -.2f);
            par.tiltT = par.tl = .42f;
            par.yaw = par.yawT = -2.2f;
            par.pow = par.powT = 0;
            parTag = ui.AddTag(G.content.Line("relics", 5), M.V(ParX, py + 3.0f, 0), "lt", 0);
            line = S.Mesh(R, new Geo().Tube(new[] { M.V(0, 0, 0), M.V(0, -1, 0) }, .012f, 4, "#caa04a", Matrix4x4.identity), S.Mat(), false, "string");
            line.gameObject.SetActive(false);
        }

        float LitK()
        {
            return M.Clamp(M.SS(36, 30, p.x) * M.SS(-7.5f, -3.5f, p.y));
        }

        // ---- singing. A note runs out as light. In bad air almost nothing comes; then the old machine sings it for you
        public override void OnNote(int i)
        {
            if (!canSing)
                return;
            keyed = inp.notes.Contains(i);
            Sing(i);
            notes.Add(i);
        }

        protected override void Sing(int i, float k = 1)
        {
            Vector3 q = bird.Mouth();
            float lit = LitK();
            bird.Sing(i);
            ui.Twang(i);
            sungN++;
            if (gas > .5f)
            {
                au.Play("cough", .7f);
                fx.Pulse(q, Canary.Note[i], .5f, 2.2f, 5, .2f);
                if (carry >= 2)
                    After(.26f, () =>
                    {
                        par.Sing(i);
                        au.Note("toy", i, 1);
                        Vector3 z = par.root.localPosition;
                        Ring(z.x, z.y, Parrot.Mint, 1.5f, reach);
                        Hear(z.x, z.y);
                    });
                return;
            }

            au.Note("bird", i, .85f * k);
            Puff(q, i, 4);
            Ring(q.x, q.y, Canary.Note[i], M.Lerp(1.75f, .4f, lit), reach * M.Lerp(1, .5f, lit));
            if (carry >= 2)
                After(.34f, () =>
                {
                    par.Sing(i);
                    au.Note("toy", i, .35f);
                    Vector3 z = par.root.localPosition;
                    Ring(z.x, z.y, Parrot.Mint, .55f, 10);
                });
            Hear(q.x, q.y);
        }

        void Ring(float x, float y, string c, float k, float max)
        {
            fx.Pulse(M.V(x, y, 0), c, k, max, 13, .42f);
            waves.Add(new Wave { x = x, y = y, max = max, k = Mathf.Min(.95f, k * .55f) });
        }

        /// <summary>Whoever sleeps close by hears a note. After three he wakes up.</summary>
        void Hear(float x, float y)
        {
            bool got = false, far = false;
            foreach (var b in all)
            {
                if (b.on || b == first || b.hit < 0)
                    continue;
                float d = M.Hypot(b.x - x, b.y - y);
                if (d < 15 && d >= Sleeper.Reach)
                {
                    far = true;
                    b.glim = Mathf.Max(b.glim, .35f);
                }

                if (d >= Sleeper.Reach)
                    continue;
                got = true;
                b.Count();
                b.glim = 1;
                b.b.Hop(.05f);
                au.Note("kal", new[] { 0, 2, 4 }[Mathf.Min(2, (int)b.hit - 1)], .5f, 0, 1, d / 13);
                if (b.hit >= 3)
                {
                    b.hit = -99;
                    var s = b;
                    After(d / 13, () => Awake(s));
                }
            }

            if (got && ui.HintKey == "w30")
                ui.Hint(null);
            if (far && !got && farTold < 2 && ui.HintKey == null && !speaking && ui.bubbles == 0)
            {
                farTold++;
                ui.Hint("w30");   // 太远了，它听不清
                After(2.6f, () =>
                {
                    if (ui.HintKey == "w30")
                        ui.Hint(null);
                });
            }
        }

        void Awake(Sleeper b)
        {
            b.Wake();
            if (b.i < 0)
            {
                au.Layer("c0", .2f);
                return;
            }

            float[] g = { .20f, .18f, .17f, .34f, .16f, .13f, .16f };
            woke++;
            au.Layer("c" + b.i, g[b.i]);
            au.Note("reed", b.i % 5, .8f);
            queue.Enqueue(new KeyValuePair<Sleeper, string>(b, G.content.Line("choir", b.i)));
        }

        protected override void Each(float dt, float t)
        {
            Fly(dt);
            bird.root.localPosition = M.V(p.x, p.y - (on ? rest * .06f : 0), 0);
            halo.p = M.V(p.x, p.y + .2f, .2f);
            gas = on ? M.SS(83, 85.5f, p.x) * (1 - M.SS(109.5f, 112, p.x)) : 0;
            halo.k = M.Lerp(1, .3f, gas);
            // what a ring of light has touched stays in the memory of the walls
            for (int i = waves.Count - 1; i >= 0; i--)
            {
                var q = waves[i];
                float r0 = q.r;
                q.r += 13 * dt;
                if (q.r > q.max)
                {
                    waves.RemoveAt(i);
                    continue;
                }

                cave.Remember(q.x, q.y, Mathf.Max(0, r0 - .6f), q.r + .2f, q.k * (1 - q.r / q.max * .7f));
            }

            if (on)
                cave.Remember(p.x, p.y, 0, 2.4f, .30f);
            foreach (var c in carts)
            {
                float x = c.n.localPosition.x + c.v * dt;
                if (x > 31)
                    c.v = -2.4f;
                if (x < 4.5f)
                    c.v = 2.4f;
                c.n.localPosition = M.V(x, fy + .55f, -.5f);
            }

            if (carry >= 2)
                Hang(dt);
            lampK = M.Damp(lampK, carry >= 2 ? 1 : carry == 1 ? .35f : 0, 2, dt);
            Lights();
            if (on)
                Look();
            Dust(dt);
            foreach (var r in olds)
            {
                float d = M.Hypot(r.x - p.x, r.y - p.y);
                r.tag.a = M.Damp(r.tag.a, M.SS(8.5f, 5.5f, d), 5, dt);
                if (d < 7 && !r.seen)
                {
                    r.seen = true;
                    seen++;
                    au.Play("ding", .3f, 1.35f, M.Clamp((r.x - p.x) / 14, -1, 1));
                }

                r.lamp.k = M.Damp(r.lamp.k, r.seen ? 1 : 0, 2.5f, dt);
            }

            parTag.a = M.Damp(parTag.a, carry == 0 ? M.SS(8, 5, ToPar()) : 0, 5, dt);
            tag1.a = tag3.a = tag4.a = M.Clamp(M.SS(42, 35, p.x) * M.SS(-7.5f, -3.5f, p.y));
            // the old machine is not quite off: now and then its eye flickers
            if (on && carry == 0 && (blinkIn -= dt) <= 0)
            {
                blinkIn = 2.8f;
                Vector3 q = par.root.localPosition;
                float d = ToPar();
                if (d < 34)
                {
                    par.pow = 1;
                    au.Play("beep", .34f * M.SS(34, 8, d), 1, M.Clamp((q.x - p.x) / 14, -1, 1));
                    fx.Pulse(q, Parrot.Mint, .5f, 6, 6, .4f);
                    cave.Remember(q.x, q.y, 0, 3, .4f);
                }
            }

            if (on)
            {
                bool talk = speaking || ui.bubbles > 0;
                foreach (var o in all)
                    o.Look(M.Hypot(o.x - p.x, o.y - p.y), dt, talk);
                Guide(dt);
            }

            // sleepers hum in their sleep so that you can find them
            if (on)
                foreach (var o in all)
                {
                    if (o.on)
                        continue;
                    float d = M.Hypot(o.x - p.x, o.y - p.y);
                    o.hum -= dt;
                    if (o.hum <= 0 && d < 34)
                    {
                        o.hum = 4.2f + M.Rnd() * 2;
                        au.Note("reed", o == first ? 2 : Mathf.Max(o.i, 1) % 5, .5f * M.SS(34, 4, d), M.Clamp((o.x - p.x) / 14, -1, 1));
                        fx.Pulse(o.P, o.tint, .42f, 9, 7, .5f);
                        o.glim = .6f;
                    }
                }

            if (queue.Count > 0 && Still)
                Go(Speak(queue.Dequeue()));
        }

        /// <summary>Nobody is talking right now.</summary>
        bool Still => !speaking && ui.bubbles == 0;

        IEnumerator Speak(KeyValuePair<Sleeper, string> q)
        {
            speaking = true;
            yield return ui.Talk(q.Key.Head, q.Value, "b", () => q.Key.b.Sing(2, .12f), raw: true, noskip: true);
            speaking = false;
        }

        float ToPar()
        {
            return M.Hypot(ParX - p.x, par.root.localPosition.y - p.y);
        }

        void Fly(float dt)
        {
            Vector2 a = Vector2.zero;
            if (on)
            {
                a = inp.Axis;
                if (inp.hold && ui.choosing == 0)
                {
                    Vector3 q = S.Project(M.V(p.x, p.y, 0));
                    float dx = inp.pointer.x - q.x, dy = q.y - inp.pointer.y, l = M.Hypot(dx, dy);
                    if (l > 24 * ui.u)
                        a = new Vector2(dx, dy) / Mathf.Max(l, 130 * ui.u);
                }

                if (a.magnitude > 1)
                    a.Normalize();
                cool -= dt;
                if (inp.Used("act") && cool <= 0)
                {
                    cool = .13f;
                    OnNote(NextOwn());
                }
            }

            float sp = G.content.Num("flySpeed");
            bool busy = a.magnitude > .05f, land = false;
            v.x += (a.x * sp - v.x) * Mathf.Min(1, dt * (busy ? 4.2f : 1.7f));
            v.y += ((busy ? a.y * sp : -1.1f) - v.y) * Mathf.Min(1, dt * (busy ? 4.2f : 1.5f));
            if (on && carry < 2 && p.x > 84)
                BadAir(dt);
            if (!on)
                v = Vector2.zero;
            p += v * dt;
            for (int k = 0; k < 3; k++)
            {
                float d = cave.D(p.x, p.y) + .5f;
                if (d <= 0)
                    break;
                Vector2 g = cave.Grad(p.x, p.y);
                p -= g * d;
                float n = Vector2.Dot(v, g);
                if (n > 0)
                    v -= g * n;
                if (g.y < -.6f)
                    land = true;
            }

            if (p.x > 32.5f && p.y > -5)
            {
                p.x = 32.5f;
                v.x = Mathf.Min(0, v.x);
            }

            p.x = M.Clamp(p.x, -6, 174);
            if (on && !busy && land)
            {
                rest = Mathf.Min(1, rest + dt * 4);
                v.x *= .8f;
            }
            else if (busy || !land)
                rest = 0;
            if (!on)
                return;
            bird.fly = M.Damp(bird.fly, rest > 0 ? 0 : 1, 8, dt);
            if (Mathf.Abs(v.x) > .5f)
                bird.yawT = v.x > 0 ? -.32f : M.PI + .32f;
            bird.pitch = M.Damp(bird.pitch, M.Clamp(v.y * .055f, -.45f, .5f) * (rest > 0 ? 0 : 1), 6, dt);
            bird.flapA = Mathf.Max(bird.flapA, busy ? .55f + Mathf.Max(0, a.y) * .5f : .1f);
            wing -= dt;
            if (busy && wing <= 0)
            {
                wing = .30f;
                au.Play("flap", .16f, 1.2f);
            }
        }

        // the old machine hangs from your leg
        void Hang(float dt)
        {
            Vector3 q = par.root.localPosition;
            q.x = M.Damp(q.x, p.x - .15f - v.x * .05f, 7, dt);
            q.y = M.Damp(q.y, p.y - 1.55f, 9, dt);
            q.z = M.Damp(q.z, .1f, 4, dt);
            par.tiltT = M.Clamp((q.x - p.x) * -.4f - v.x * .02f, -.6f, .6f);
            par.yawT = M.Cos(bird.yaw) > 0 ? -.75f : M.PI + .75f;
            float d = cave.D(q.x, q.y) + .4f;
            if (d > 0)
            {
                Vector2 g = cave.Grad(q.x, q.y);
                q.x -= g.x * d;
                q.y -= g.y * d;
            }

            par.root.localPosition = q;
            float ax = p.x, ay = p.y - .35f, dx = q.x - ax, dy = q.y + .42f - ay;
            line.gameObject.SetActive(true);
            line.localPosition = M.V(ax, ay, .05f);
            line.localRotation = M.XYZ(0, 0, Mathf.Atan2(dx, -dy));
            line.localScale = M.V(1, M.Hypot(dx, dy), 1);
        }

        void Near(float x, float y, float z, float r, string c, float k)
        {
            float d = M.Hypot(x - p.x, y - p.y), f = k * (1 - M.SS(15, 24, d));
            if (f > .003f)
                near.Add(new Light { d = d, x = x, y = y, z = z, r = r, c = c, k = f });
        }

        void Lights()
        {
            near.Clear();
            foreach (var l in lamps)
                Near(l.x, l.y, -.6f, 10, "#c9fff2", 5.0f);
            foreach (var o in all)
                if (o.k > .01f)
                    Near(o.x, o.y + .4f, 1.6f, 6.8f, o.tint, o.k * .62f);
            Vector3 q = par.root.localPosition;
            Near(q.x, q.y + .3f, 1.3f, G.content.Num("p1Light"), "#a8ffe8", lampK * .62f);
            Near(155, -30.2f, 1.5f, 11, "#bff5ea", 1.0f);
            Near(lead.p.x, lead.p.y, 1.4f, 6, "#ffd98a", lead.k * .7f);
            near.Sort((a, b) => a.d.CompareTo(b.d));
            S.lamp[0].Set(p.x, p.y + .5f, 2.2f, 5.2f, "#ffb95a", M.Lerp(.55f, .22f, gas));
            for (int i = 1; i < 6; i++)
                if (i <= near.Count)
                {
                    var l = near[i - 1];
                    S.lamp[i].Set(l.x, l.y, l.z, l.r, l.c, l.k);
                }
                else
                    S.lamp[i].Set(0, 0, 0, 1, "#000000", 0);
        }

        void Look()
        {
            // the hall with the old things, the one with the birds, and the edge
            float old = M.SS(53, 60, p.x) * (1 - M.SS(78, 86, p.x)), big = M.SS(112, 118, p.x) * (1 - M.SS(146, 152, p.x)), far = M.SS(150, 158, p.x), up = 0, dn = 0;
            float cz = 15 + old * 3.5f + big * 4.5f + far * 5;
            while (up < 8 && cave.D(p.x, p.y + up) < 0)
                up += .8f;
            while (dn < 8 && cave.D(p.x, p.y - dn) < 0)
                dn += .8f;
            // the camera leans towards whoever there is to meet, and keeps you above the strings at the bottom of the screen
            leanK = 0;
            lean = Vector2.zero;
            if (carry < 2)
                Lean(ParX, par.root.localPosition.y + .8f, carry > 0 ? .52f : .45f, 21);
            if (!first.on)
                Lean(first.x, first.y, .3f, 12);
            if (!gasB.on)
                Lean(gasB.x, gasB.y, .3f, 12);
            float wide = cz * Mathf.Tan(S.cam.fieldOfView * Mathf.PI / 360) * S.cam.aspect * .5f;
            float x = p.x + M.Clamp(lean.x, -wide, wide) + far * 3;
            float y = p.y + M.Clamp((up - dn) * .38f - .35f + lean.y, cz * -.24f - (carry < 2 ? old * 1.3f : 0), .7f) + v.y * .24f;
            S.pos = M.V(x + v.x * .22f + 1.0f, y + .5f, cz);
            S.look = M.V(x + v.x * .26f + .8f, y, 0);
            S.ease = 3.2f;
        }

        float leanK;
        Vector2 lean;

        void Lean(float x, float y, float k, float reach)
        {
            float w = k * M.SS(reach, reach * .55f, M.Hypot(x - p.x, y - p.y));
            if (w <= leanK)
                return;
            leanK = w;
            lean = new Vector2(x - p.x, y - p.y) * w;
        }

        // dust in the draught shows the way
        void Dust(float dt)
        {
            motes -= dt;
            if (motes > 0)
                return;
            motes = .09f;
            Place g = Way();
            float e = Mathf.Sign(OnPath(g.x, g.y) - OnPath(p.x, p.y)), x = p.x + (M.Rnd() - .5f + e * .15f) * 20;
            for (int k = 1; k < Path.Length; k++)
            {
                if (Path[k].x <= x)
                    continue;
                Vector2 d = (Path[k] - Path[k - 1]).normalized * 2 * e;
                float y = WayY(x) + (M.Rnd() - .5f) * 4;
                if (cave.D(x, y) < -.6f && p.y < 3)
                    fx.AddSpark(x, y, -.5f + M.Rnd() * 1.5f, d.x, d.y, 0, .035f, "#ffd89a", .75f, 3.0f, 0, 0, .25f);
                return;
            }
        }

        // ---- the way on. First the place calls, later a light flies ahead, and only after a good while there is a line, and it can be closed
        /// <summary>A place where the story is waiting for you.</summary>
        class Place
        {
            public int id;
            public float x, y;
            public string hint, voice = "kal", tint = "#ffd27a";
            public int[] tune = { 3, 5 };
        }

        int goal, farTold, sungN;
        float lost, best = 1e9f, callIn, leadIn, blinkIn = 2, choke;
        bool below, gated, noLine, echoing;
        string told;
        Fx.Halo lead;

        /// <summary>The hole in the floor, the first bird, the old machine, the hall, somebody asleep, the edge.</summary>
        Place Way()
        {
            if (p.y < -5.4f && p.x > 18)
                below = true;
            if (!below)
                return new Place { id = 1, x = 23.3f, y = -4.2f, hint = "n1" };   // 地上有个口子，往下飞
            if (!first.on && p.x < 58 && carry == 0)
                return new Place { id = 2, x = first.x, y = first.y, hint = "n2", voice = "reed", tune = G.content.Song("first"), tint = first.tint };   // {d}有谁在哼歌
            if (carry < 2)
                return new Place { id = 3 + carry, x = ParX, y = par.root.localPosition.y + .3f, hint = carry > 0 ? "n4" : "n3", voice = "toy", tune = G.content.Song("week1"), tint = Parrot.Mint };   // 1–5：把它会的那句唱给它听 / {d}那堆旧东西里，有盏灯还亮着
            if (p.x < 112 && woke == 0)
                return new Place { id = 5, x = 117, y = -34, hint = "n5" };   // 跟着 1.0 的灯，往右飞
            Sleeper b = null;
            float d = 1e9f;
            foreach (var q in choir)
            {
                float z = M.Hypot(q.x - p.x, q.y - p.y);
                if (!q.on && z < d)
                {
                    d = z;
                    b = q;
                }
            }

            if (b != null && woke < 2 && p.x < 142)
                return new Place { id = 6, x = b.x, y = b.y, hint = "n6", voice = "reed", tune = new[] { b.i % 5 + 1 }, tint = b.tint };   // {d}还有鸟睡着，飞近了唱三声
            return new Place { id = 7, x = 154, y = -30.4f, hint = "n7", tint = "#bff5ea" };   // 一直往右，那边还有一点光
        }

        // the middle of the tunnels as one long line: where on it is a place, and what is at a distance s
        static readonly float[] Len = Lengths();

        static float[] Lengths()
        {
            var l = new float[Path.Length];
            for (int i = 1; i < l.Length; i++)
                l[i] = l[i - 1] + (Path[i] - Path[i - 1]).magnitude;
            return l;
        }

        static float OnPath(float x, float y)
        {
            float near1 = 1e9f, s = 0;
            var q = new Vector2(x, y);
            for (int i = 1; i < Path.Length; i++)
            {
                Vector2 a = Path[i - 1], b = Path[i] - a;
                float k = M.Clamp(Vector2.Dot(q - a, b) / b.sqrMagnitude), d = (q - a - b * k).magnitude;
                if (d < near1)
                {
                    near1 = d;
                    s = M.Lerp(Len[i - 1], Len[i], k);
                }
            }

            return s;
        }

        static Vector2 Along(float s)
        {
            int i = 1;
            while (i < Path.Length - 1 && Len[i] < s)
                i++;
            return Vector2.Lerp(Path[i - 1], Path[i], (s - Len[i - 1]) / (Len[i] - Len[i - 1]));
        }

        /// <summary>From the bird to a place, straight if there is no rock between, else through the tunnels. Gives back how long it is, and in "at" where one is after u of it.</summary>
        float Route(Place g, out Func<float, Vector2> at)
        {
            Vector2 a = p, z = new Vector2(g.x, g.y);
            float l = Mathf.Max(.01f, (z - a).magnitude);
            bool free = l < 18;
            for (int k = 1; k < 12 && free; k++)
            {
                Vector2 q = Vector2.Lerp(a, z, k / 12f);
                if (cave.D(q.x, q.y) > -.2f)
                    free = false;
            }

            if (free)
            {
                at = u => Vector2.Lerp(a, z, u / l);
                return l;
            }

            float s0 = OnPath(a.x, a.y), s1 = OnPath(z.x, z.y), m = Mathf.Abs(s1 - s0), e = Mathf.Sign(s1 - s0);
            Vector2 b = Along(s0), c = Along(s1);
            float d0 = Mathf.Max(.01f, (b - a).magnitude), d1 = Mathf.Max(.01f, (z - c).magnitude);
            at = u => u < d0 ? Vector2.Lerp(a, b, u / d0) : u < d0 + m ? Along(s0 + e * (u - d0)) : Vector2.Lerp(c, z, (u - d0 - m) / d1);
            return d0 + m + d1;
        }

        /// <summary>A few notes from over there, a ring of light on the rock, a glow at the edge of the screen.</summary>
        void Call(Place g)
        {
            Calls++;
            float d = M.Hypot(g.x - p.x, g.y - p.y), v = M.Lerp(.62f, .26f, M.Clamp(d / 45)), pan = M.Clamp((g.x - p.x) / 14, -1, 1);
            Vector3 z = M.V(g.x, g.y, 0);
            for (int k = 0; k < g.tune.Length; k++)
            {
                int n = g.tune[k] - 1;
                After(k * .32f + .01f, () =>
                {
                    au.Note(g.voice, n, v, pan);
                    fx.Pulse(z, g.tint, 1.0f, 10, 9, .5f);
                    if (g.voice == "toy")
                    {
                        par.Sing(n);
                        par.pow = Mathf.Max(par.pow, 1.1f);
                    }
                });
            }

            cave.Remember(g.x, g.y, 0, 7, .75f);
            ui.Edge(S.Project(z), g.tint);
        }

        /// <summary>A small light flies ahead and shows the rock on its way.</summary>
        IEnumerator Lead(Place g)
        {
            float L = Route(g, out Func<float, Vector2> at), end = Mathf.Min(L, 25), u = 1.5f;
            while (u < end && on)
            {
                u += G.dt * 9.5f;
                Vector2 q = at(Mathf.Min(u, L));
                lead.p = M.V(q.x, q.y + M.Sin(u * .9f) * .35f, .5f);
                lead.k = M.Clamp(Mathf.Min((end - u) * .5f, u * .4f));
                cave.Remember(q.x, q.y, 0, 3.0f, .55f);
                if (M.Rnd() < .7f)
                    fx.AddSpark(q.x, lead.p.y, .5f, (M.Rnd() - .5f) * .5f, (M.Rnd() - .5f) * .5f, 0, .05f, "#ffd98a", 1.2f, 1.1f);
                yield return null;
            }

            lead.k = 0;
        }

        /// <summary>How long has nothing happened? Coming closer counts as something. The times are in content.json (hintCall, hintLight, hintLine).</summary>
        void Guide(float dt)
        {
            Place g = Way();
            float d = Route(g, out _), line = G.content.Num("hintLine");
            if (g.id != goal)
            {
                goal = g.id;
                lost = 0;
                best = d;
            }

            if (d < best - 4)
            {
                best = d;
                lost = 0;
            }

            if (told != null && ui.HintKey != told)
                told = null;
            if (told != null && (inp.Took("shut") || lost < line || !G.save.tips))
            {
                if (lost >= line)
                    noLine = true;
                ui.Hint(null);
                told = null;
            }

            if (!G.save.tips || echoing || speaking || ui.saying || ui.bubbles > 0)
                return;
            lost += dt;
            callIn -= dt;
            leadIn -= dt;
            if (lost > G.content.Num("hintCall") && callIn <= 0)
            {
                callIn = 5;
                Call(g);
            }

            if (lost > G.content.Num("hintLight") && leadIn <= 0)
            {
                leadIn = 7;
                Go(Lead(g));
            }

            if (lost > line && !noLine && ui.HintKey == null)
            {
                float x = g.x - p.x, y = g.y - p.y;
                ui.Hint(g.hint, false, true, Mathf.Abs(x) > Mathf.Abs(y) * .8f ? (x < 0 ? "d_l" : "d_r") : y > 0 ? "d_u" : "d_d");   // 左边 / 右边 / 上面 / 下面
                told = g.hint;
            }
        }

        // nobody gets through the bad air alone
        void BadAir(float dt)
        {
            v.x -= (p.x - 84) * 11 * dt;
            if (p.x > 88)
            {
                p.x = 88;
                v.x = Mathf.Min(0, v.x);
            }

            if ((choke -= dt) <= 0)
            {
                choke = 1.7f;
                au.Play("cough", .6f);
                bird.Hop(.06f);
            }

            if (!gated)
            {
                gated = true;
                Go(Gate());
            }
        }

        IEnumerator Gate()
        {
            yield return ui.Say("w28");   // 空气太坏，我一个人过不去。
            Call(new Place { x = ParX, y = par.root.localPosition.y + .3f, voice = "toy", tune = G.content.Song("week1"), tint = Parrot.Mint });
            yield return 1.5f;
            yield return ui.Say("w29");   // 后面有谁在哼一句很耳熟的调子。
            if (carry == 0)
                lost = Mathf.Max(lost, G.content.Num("hintLight"));
        }

        // ---- the story
        bool echoed;

        /// <summary>Somebody has a phrase and the player sings it back, in his own time, or flies away. It is sung again when he is stuck or asks for it.</summary>
        IEnumerator Echo(int[] a, Action<int> sing, Func<bool> leave)
        {
            echoing = true;
            ui.Staff(a, false, true);
            want = a[0] - 1;
            int k = 0, bad = 0;
            float idle = 9;
            notes.Clear();
            inp.Forget("hear");
            echoed = false;
            while (k < a.Length)
            {
                idle += G.dt;
                bool ask = inp.Took("hear");
                if (idle > 5.5f || ask)
                {
                    idle = 0;
                    if (ask || k == 0 || bad > 0)
                    {
                        bad = 0;
                        if (!ask)
                        {
                            k = 0;
                            ui.Unlit();
                        }

                        for (int i = 0; i < a.Length; i++)
                        {
                            sing(a[i] - 1);
                            ui.Flash(i);
                            yield return .42f;
                        }

                        notes.Clear();
                    }
                }

                if (leave())
                {
                    ui.StaffOff();
                    want = -1;
                    ui.Next(-1);
                    echoing = false;
                    yield break;
                }

                want = a[k] - 1;
                ui.Next(k == 0 && idle < 3 ? -1 : a[k] - 1);
                if (notes.Count > 0)
                {
                    idle = 0;
                    int n = notes[0];
                    notes.RemoveAt(0);
                    if (n == a[k] - 1)
                        ui.Lit(k++);
                    else
                    {
                        ui.Miss(k, n + 1);
                        if (keyed)
                        {
                            ui.Bad();
                            au.Play("no", .4f);
                            bad++;
                        }
                    }
                }

                yield return null;
            }

            want = -1;
            ui.Next(-1);
            yield return .12f;
            ui.Yes();
            yield return .5f;
            ui.StaffOff();
            echoing = false;
            echoed = true;
        }

        void Mate()
        {
            bird.fadeT = Mathf.Max(0, bird.fadeT - .3f);
        }

        Vector3 ParTop()
        {
            return Stage.W(par.root, 0, .95f, 0);
        }

        /// <summary>The old machine speaks when nobody else does. Until it comes along it waits for you: whoever flies past hears the next line when he is back.</summary>
        IEnumerator Says(string key)
        {
            bool mate = carry >= 2;
            yield return Until(() => Still && (mate || ToPar() < 10));
            if (mate)
                yield return ui.Talk(() => Stage.W(par.root, 0, -.1f, 0), key, "m", par.Talk, noskip: true, below: true);
            else
                yield return ui.Talk(ParTop, key, "m", par.Talk, noskip: true);
        }

        IEnumerator Hello()
        {
            yield return Until(() => p.x > 7);
            Cart c = carts[0];
            foreach (var q in carts)
                if (Mathf.Abs(q.n.localPosition.x - p.x) < Mathf.Abs(c.n.localPosition.x - p.x))
                    c = q;
            ui.Hint(null);
            yield return ui.Talk(() => Stage.W(c.pr.root, 0, .5f, 0), "w2", "m", c.pr.Talk, noskip: true);   // 您好！本区暂无岗位。祝您生活愉快！
        }

        IEnumerator Door()
        {
            yield return Until(() => p.x > 28.5f || p.y < -6);
            if (p.y < -6)
                yield break;
            yield return ui.Say("w27");   // 门打不开。得有人已经在里面干了五年。
            yield return ui.Say("w5");   // 亮的地方，都满了。
        }

        /// <summary>The first one. It can be woken whenever you come by.</summary>
        IEnumerator FirstBird()
        {
            Sleeper F = first;
            while (!F.on)
            {
                yield return Until(() => !echoing && M.Hypot(F.x - p.x, F.y - p.y) < 7.5f);
                ui.Hint("w9");   // 1–5：把它的调子唱回去
                yield return Echo(G.content.Song("first"), i =>
                {
                    F.b.Sing(i, .3f);
                    F.glim = 1;
                    au.Note("reed", i, .8f);
                    fx.Pulse(F.b.Mouth(), F.tint, .8f, 7, 7, .4f);
                }

                , () => M.Hypot(F.x - p.x, F.y - p.y) > 11);
                if (ui.HintKey == "w9")
                    ui.Hint(null);
                if (!echoed)
                    continue;
                F.Wake();
                Mate();
                au.Layer("c0", .18f);
                yield return .6f;
                yield return ui.Talk(F.Head, G.save.friend ? "w11" : "w10", "b", () => F.b.Sing(2, .12f), noskip: true);   // 是你啊。先笑，后听懂的那个。 / 我以为下面只有我一个。
            }
        }

        public override IEnumerator Run()
        {
            yield return .8f;
            bird.Hop(.15f);
            bird.LookAt(.5f, .4f);
            yield return .5f;
            // the cage stays, the five bars come along
            for (int i = 0; i < 5; i++)
            {
                var s = gc.strings[i];
                au.Note("bar", i, .8f);
                s.hit = 1.5f;
                fx.Burst(Stage.W(s.n, 0, 1.2f, 0), 8, Canary.Note[i], 1.2f, 1.5f);
                Ease(.9f, k =>
                {
                    s.n.localPosition = M.V(s.x, k * 7, s.z + k * 5);
                    s.n.localScale = Vector3.one * (1 - k * .9f);
                    if (k >= 1)
                        s.n.gameObject.SetActive(false);
                }

                , k => k * k);
                yield return .16f;
            }

            yield return .5f;
            ui.Lyre(true);
            for (int i = 0; i < 5; i++)
            {
                ui.Twang(i);
                yield return .06f;
            }

            yield return ui.Say("w0");   // 笼子留在了原地。五个音跟着我走了。
            on = true;
            G.free = true;
            canSing = true;
            bird.Flap(1.2f);
            v = P2(3, 5);
            ui.Hint("w7");   // 方向键 / WASD / 按住鼠标：飞
            Go(Hello());
            Go(Door());
            Go(FirstBird());
            yield return Until(() => p.y < -5.4f && p.x > 18);
            ui.Hint("w8", true);   // 空格：唱，光会走到前面去
            yield return ui.Say("w6");   // 黑的地方，没人去过。
            int sung = sungN;
            yield return Until(() => sungN > sung + 3 || p.x > 33);
            if (ui.HintKey == "w8")
                ui.Hint(null);
            yield return Until(() => seen >= 2 || ToPar() < 9);
            yield return ui.Say("w12");   // 这里的每一样，都当过未来。
            // one point zero
            yield return Until(() => !echoing && ToPar() < 7.5f);
            carry = 1;
            par.powT = .55f;
            par.flick = .35f;
            yield return .5f;
            yield return Says("w13");   // 你……好。我是学舌 1.0。我正在……
            par.tiltT = .1f;
            yield return Says("w14");   // 他们停止支持我了。
            par.Hop();
            yield return Says("w15");   // 你也是？
            yield return .4f;
            yield return Says("w16");   // 我只会一句。你教的。
            do
            {
                yield return Until(() => ToPar() < 10);
                yield return Echo(G.content.Song("week1"), i =>
                {
                    par.Sing(i);
                    au.Note("toy", i, .9f);
                    fx.Pulse(ParTop(), Parrot.Mint, .8f, 7, 7, .4f);
                }

                , () => ToPar() > 14);
            }
            while (!echoed);
            par.flick = 0;
            par.powT = 1.25f;
            par.Hop();
            au.Play("spark", .8f);
            Mate();
            fx.Burst(ParTop(), 20, Parrot.Mint, 1.2f, 1.8f);
            if (G.save.recall == 0)
                yield return ui.Say("w17");   // 我忘了的那句，它还记得。
            yield return Says("w18");   // 我的灯还能亮一会儿。带上我吧。
            carry = 2;
            // bad air
            yield return Until(() => p.x > 84.5f);
            yield return Says("w19");   // 这里空气不好，你唱不动。
            yield return Says("w20");   // 我替你唱。
            if (left)
            {
                yield return Until(() => p.x > 104);
                if (!leftSaid)
                {
                    leftSaid = true;
                    yield return ui.Say(ui.T("w26") + G.content.Line("leave", G.save.left), 3, true);   // 上次有只鸟在这儿留了一句：
                }
            }

            yield return Until(() => p.x > 111);
            ui.Hint("w25");   // 飞近睡着的鸟，唱你自己的歌，三声就醒
            int w0 = woke;
            yield return Until(() => woke > w0 + 1 || p.x > 142);
            ui.Hint(null);
            // the edge of what is known
            yield return Until(() => p.x > 148.5f && Still);
            yield return ui.Talk(() => Stage.W(edge.root, 0, .55f, 0), "w21", "m", edge.Talk, noskip: true);   // 前方没有数据。请原路返回。
            yield return ui.Say("w22");   // 它的灯，只照得到有人去过的地方。
            yield return Says("w23");   // 我也看不见。
            yield return Says("w24");   // 你先唱。我跟着学。
            float wt = 0;
            while (p.x < 158 && wt < 9)
            {
                wt += G.dt;
                yield return null;
            }

            G.save.woke = woke;
            G.Store();
            on = false;
            canSing = false;
            G.free = false;
            float x0 = p.x;
            Ease(1.6f, k => p.x = x0 + k * 7);
            bird.fly = 1;
            yield return 1.0f;
        }
    }
}
