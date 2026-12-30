using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>4. You have to laugh before you understand: whatever you press comes out three quarters of a second late.</summary>
    public class Ch4Party : Chapter
    {
        class Dot
        {
            public float a, y, r, s;
            public Fx.Halo h;
        }

        class Smoke
        {
            public float x, y, z, v, ph;
            public Fx.Halo h;
        }

        class Guest
        {
            public Transform p;
            public Cage c;
            public Canary q;
            public string tint;
            public float y;
        }

        Hall hall;
        Transform ball;
        readonly List<Dot> dots = new List<Dot>();
        readonly List<Guest> group = new List<Guest>();
        Transform qn;
        Cage qc;
        Canary q;
        float beat, lastBeat, dim = 1, last = -99;
        int n2;
        readonly List<float> wait = new List<float>();
        readonly List<int> heard = new List<int>();
        Hud.Tag spin;
        bool quiet, friend, seen, good;
        readonly List<Smoke> smoke = new List<Smoke>();
        readonly List<Fx.Halo> eyes = new List<Fx.Halo>();
        Transform cup, cones;
        Material brew, room, sign, warmth;
        readonly Material[] tiles = new Material[2], beams = new Material[4];
        readonly Transform[] heads = new Transform[4];
        float smokeK = .30f, stare, sick, shiver;
        bool drank;
        public bool Quiet => quiet && !friend;
        public float QuietX => qn.localPosition.x;
        /// <summary>The joke that has just been told to the end, for tests.</summary>
        public int told = -1;
        /// <summary>While a joke is told the sign says what the key does. When somebody quiet drifts past it says nothing.</summary>
        /// <summary>While a joke is told a click is a laugh, wherever it lands.</summary>
        public override bool Plucks => base.Plucks && !telling;
        public override string State => ui.choosing > 0 ? "s_pick" : waiting ? "s_act" : telling ? "s_laugh" : quiet ? "" : "s_play";
        bool telling;

        public override void Build()
        {
            S.Sky("#1a0d2b", "#2c1546", "#0f0719");
            S.Amb("#6a4a92", "#2c1738", .75f);
            S.Sun(-.4f, .8f, .5f, "#d9b8ff", .85f, .8f);
            S.Fog("#231038", 13, 40, .95f);
            S.bloom = 1.0f;
            S.vig = .6f;
            S.shSize = 9;
            S.drift = .12f;
            Matrix4x4 I = Matrix4x4.identity;
            var r = new Rng(21);
            var seats = new List<Hall.Seat>();
            var ln = new Geo();
            for (int i = 0; i < 58; i++)
            {
                float z = -r.R(4.5f, 22), x = r.R(-1, 1) * (7 - z * .75f), y = r.R(-2.6f, 6.5f) + (z < -12 ? 1 : 0);
                if (z > -7 && Mathf.Abs(x) < 3.2f)
                    continue;
                float s = r.R(.55f, .8f), ry = r.R(0, 6), yaw = -M.PI / 2 + r.R(-1.5f, 1.5f);
                seats.Add(new Hall.Seat { m = M.At(x, y, z, 0, ry, 0, s), turned = true, yaw = yaw });
                ln.Tube(new[] { M.V(x, y + Cage.Top * s, z), M.V(x, 17, z) }, .012f, 3, "#c9a06a", I);
            }

            S.Mesh(R, ln, S.Mat(), false, "strings");
            hall = Add(new Hall(S, seats.ToArray(), .16f, "#d59a4a", 8));
            // somebody's living room
            S.Set(R, "party", room = S.SetMat(), false);
            Transform n0 = S.Node(R, 4.9f, 8.6f, -24.8f, "neon sign");
            n0.localRotation = M.XYZ(0, 0, .05f);
            n0.localScale = Vector3.one * 1.25f;
            S.Set(n0, "party_sign", sign = S.SetMat(), false);
            cones = S.Set(R, "party_cones", null, false);
            for (int i = 0; i < 2; i++)
                S.Set(R, "party_tiles" + i, tiles[i] = S.SetMat(), false);
            for (int i = 0; i < 4; i++)
            {
                heads[i] = S.Node(R, new[] { -9.0f, -3.6f, 4.4f, 9.8f }[i], 11.4f, -9.6f, "spotlight");
                beams[i] = S.Beam(heads[i], "party_beam" + i);
            }

            warmth = S.Beam(R, "party_glow");
            var b = new Geo();
            const int N = 9;
            for (int j = 0; j < N; j++)
            {
                float t = (j + .5f) / N * M.PI;
                int m = Mathf.Max(5, Mathf.FloorToInt(20 * M.Sin(t) + .5f));
                for (int i = 0; i < m; i++)
                {
                    float a = i / (float)m * M.TAU + j;
                    b.Box(.155f * 1.05f, .155f * 1.05f, .02f, "#ffffff", M.At(M.Sin(t) * M.Cos(a) * .66f, M.Cos(t) * .66f, M.Sin(t) * M.Sin(a) * .66f) * M.At(0, 0, 0, 0, M.PI / 2 - a, 0) * M.At(0, 0, 0, -(M.PI / 2 - t), 0, 0), .004f);
                }
            }

            b.Ball(.62f, .62f, .62f, "#8a7aa8", I);
            Transform bn = S.Node(R, -1.4f, 6.4f, -4.5f, "mirror ball");
            ball = S.Mesh(bn, b, S.Mat("#ffffff", 2, 60, .9f));
            S.Mesh(R, new Geo().Tube(new[] { M.V(-1.4f, 7, -4.5f), M.V(-1.4f, 14, -4.5f) }, .02f, 4, "#888888", I), S.Mat(), true, "string");
            string[] col = { "#ff6ab8", "#6ad8ff", "#ffd06a", "#b98aff" };
            for (int i = 0; i < 46; i++)
            {
                float a = r.R(0, M.TAU), y = r.R(-3.6f, 8), rr = r.R(8, 18), s = r.R(.14f, .34f);
                dots.Add(new Dot { a = a, y = y, r = rr, s = s, h = fx.AddHalo(0, 0, 0, 1, col[i % 4], .28f, 1) });
            }

            for (int i = 0; i < 26; i++)
            {
                float u = i / 25f, s3 = M.Sin(u * M.PI * 3);
                fx.AddHalo(M.Lerp(-10, 10, u), 6.7f + s3 * s3 * .7f - Mathf.Abs(M.Sin(u * M.PI * 2)), -3.2f, .22f, "#ffc66a", .9f);
            }

            // smoke, and somewhere in it everybody's eyes
            string[] haze = { "#7a52e0", "#e04f9a", "#4f86e0", "#b79ae8" };
            for (int i = 0; i < 34; i++)
            {
                float z = r.R(-8, 4.5f), x = r.R(-12, 12), y = i % 3 == 0 ? r.R(-2.8f, -1.2f) : r.R(-1, 4.6f), v = r.R(.15f, .55f) * (i % 2 == 1 ? 1 : -1), ph = r.R(0, 9), size = r.R(3.0f, 5.6f), shape = 3 + r.F() * .98f;
                smoke.Add(new Smoke { x = x, y = y, z = z, v = v, ph = ph, h = fx.AddHalo(0, 0, z, size, haze[i % 4], .115f, shape) });
            }

            foreach (var a in seats)
            {
                Vector3 p = a.m.MultiplyPoint3x4(M.V(0, Cage.Perch + .78f, 0));
                float s = a.m.m11;
                for (int k = -1; k <= 1; k += 2)
                {
                    var h = fx.AddHalo(p.x + k * .13f * s, p.y, p.z + .34f * s, .085f * s, "#fff4d8", 2.2f);
                    h.k = 0;
                    eyes.Add(h);
                }
            }

            cup = S.Node(R, 9, 0, 0, "cup");
            cup.localScale = Vector3.one * 1.3f;
            Vector3 red = M.Rgb("#d42f2c"), white = M.Rgb("#f4efe6"), inside = M.Rgb("#d9d2c6");
            S.Mesh(cup, new Geo().Lathe(new[] { .01f, 0, .165f, 0, .175f, .02f, .196f, .17f, .206f, .19f, .212f, .33f, .222f, .35f, .242f, .52f, .262f, .535f, .262f, .555f, .236f, .555f, .216f, .50f, .165f, .05f, .01f, .05f }, 30, red, I, 0, k => k < 9 ? red : k < 12 ? white : inside), S.Mat("#ffffff", .9f, 50, 0, "#ffb0a0", .3f), true, "red cup");
            brew = S.Mat(glow: 1.5f);
            S.Mesh(cup, new Geo().Cyl(.222f, .222f, .012f, 26, "#ffffff", M.At(0, .455f, 0), 1), brew, false, "what is in it");
            cup.gameObject.SetActive(false);
            CageAndBird(null, -.75f);
            LineUp(cage);
            Add4(4.35f, .55f, -.4f, -2.7f, "#c9b6f2");
            Add4(7.3f, -.35f, -1.5f, -2.6f, "#f2b6d2");
            Add4(-4.5f, .25f, -1.0f, -.3f, "#b6d6f2");
            qn = S.Node(R, -14, -.6f, 1.9f, "somebody quiet");
            qc = Add(new Cage(S, qn, "#8f8a86"));
            q = Add(new Canary(S, qc.root, 1, -.9f, "#b8c4b4"));
            q.fade = q.fadeT = .85f;
            q.root.localPosition = M.V(0, Cage.Perch + .53f, 0);
            LineUp(qc);
            qn.localScale = Vector3.one * .86f;
            qn.gameObject.SetActive(false);
            S.Cut(.7f, 1.9f, 14.6f, .8f, 1.75f, 0, 32);
            au.Music(G.content.Music("party"));
            canSing = true;
            ring = 7;
            soft = true;
        }

        int lost;
        float lostT;

        /// <summary>You may sing all through the party. The translator listens, but it has no word for it.</summary>
        public override void OnNote(int i)
        {
            base.OnNote(i);
            if (State != "s_play")
                return;
            humT = 1.6f;
            if (spin != null || lostT > 0 || lost > 2)
                return;
            lost++;
            lostT = 7;
            Go(NoWord());
        }

        Hud.Tag Translator(string key)
        {
            return ui.AddTag(ui.T(key), () => Stage.W(bird.root, .15f, 1.15f, 0), "device");
        }

        IEnumerator NoWord()
        {
            var e = spin = Translator("p4");   // 翻译中…
            ui.Spinner(e);
            yield return 1.0f;
            if (spin != e)
                yield break;
            e.Off();
            e = spin = Translator("p23");   // 无法翻译
            au.Play("tick", .7f, .8f);
            yield return 1.3f;
            if (spin != e)
                yield break;
            e.Off();
            spin = null;
        }

        void Add4(float x, float y, float z, float yaw, string tint)
        {
            Transform p = S.Node(R, x, y, z, "guest");
            var c = Add(new Cage(S, p, "#d08c44"));
            var b = Add(new Canary(S, c.root, 1, yaw, tint, "#ffffff"));
            b.fade = b.fadeT = 1;
            b.root.localPosition = M.V(0, Cage.Perch + .53f, 0);
            LineUp(c);
            group.Add(new Guest { p = p, c = c, q = b, tint = tint, y = y });
        }

        void LineUp(Cage c)
        {
            S.Mesh(c.root, new Geo().Tube(new[] { M.V(0, Cage.Top + .02f, 0), M.V(0, Cage.Top + 14, 0) }, .018f, 4, "#c9a06a", Matrix4x4.identity), S.Mat(), false, "string");
        }

        protected override void Each(float dt, float t)
        {
            float k = dim;
            beat += dt * 116 / 60;
            lostT -= dt;
            float b = Mathf.Pow(1 - beat % 1, 2) * k;
            bool hit = Mathf.Floor(beat) != Mathf.Floor(lastBeat);
            lastBeat = beat;
            ball.localRotation = M.XYZ(0, t * .5f, 0);
            hall.jump = Mathf.Max(hall.jump, b * .5f);
            foreach (var d in dots)
            {
                d.a += dt * .16f;
                d.h.p = M.V(M.Cos(d.a) * d.r, d.y, -4 + M.Sin(d.a) * d.r * .8f - 5);
                d.h.s = d.s;
                d.h.k = k * (.6f + b * .5f) * (M.Sin(d.a) > .55f ? 0 : 1);
            }

            // the room moves with the music
            room.SetFloat("_Glow", .25f + .75f * k);
            sign.SetFloat("_Glow", k * (M.Sin(t * 11) > .985f ? .3f : 1));
            for (int i = 0; i < 2; i++)
                tiles[i].SetFloat("_Glow", k * (i == (int)beat % 2 ? .9f + b * 1.1f : .12f));
            cones.localPosition = M.V(0, 0, b * .05f);
            for (int i = 0; i < 4; i++)
            {
                heads[i].localRotation = M.XYZ(.42f + .26f * M.Sin(t * .43f + i * 1.9f), 0, .42f * M.Sin(t * .61f + i * 2.3f));
                beams[i].SetFloat("_K", k * (.55f + .45f * b));
            }

            warmth.SetFloat("_K", .35f + .65f * k);
            S.lamp[0].Set(M.Sin(t * .7f) * 7, 4.5f, 3.5f, 13, "#ff4f9e", (1.0f + b * .6f) * k);
            S.lamp[1].Set(M.Cos(t * .55f) * 7, 3.0f, 4.0f, 13, "#4fb8ff", (1.0f + b * .5f) * k);
            S.lamp[2].Set(.3f, 3.6f, 6.5f, 10, "#ffe6c0", .8f * (.35f + .65f * k));
            S.lamp[3].Set(0, 7, -10, 26, "#9a5aff", .9f * k);
            for (int i = 0; i < group.Count; i++)
            {
                var a = group[i];
                var p = a.p.localPosition;
                a.p.localPosition = M.V(p.x, a.y + M.Sin(beat * M.PI + i) * .05f * k, p.z);
                if (hit && k > .9f)
                    a.q.Hop(.07f);
            }

            if (G.free && inp.Acted())
            {
                wait.Add(G.content.Num("laughDelay"));
                if (spin == null)
                {
                    spin = Translator("p4");   // 翻译中…
                    ui.Spinner(spin);
                }
            }

            for (int i = 0; i < wait.Count; i++)
                wait[i] -= dt;
            if (wait.Count > 0 && wait[0] <= 0)
            {
                wait.RemoveAt(0);
                Out();
                if (wait.Count == 0 && spin != null)
                {
                    spin.Off();
                    spin = null;
                }
            }

            if (quiet)
                Listen();
            foreach (var p in smoke)
            {
                p.x += p.v * dt * (1 + S.sway);
                if (Mathf.Abs(p.x) > 12)
                    p.x = -12 * Mathf.Sign(p.x);
                p.h.p = M.V(p.x, p.y + M.Sin(t * .3f + p.ph) * .5f, p.z);
                p.h.k = smokeK * (.75f + .25f * M.Sin(t * .5f + p.ph * 3)) * (.35f + .65f * k) * M.SS(12, 9, Mathf.Abs(p.x));
            }

            S.Fog("#231038", M.Lerp(18, 8.5f, smokeK), M.Lerp(78, 27, M.SS(0, .8f, smokeK)), .95f);
            for (int i = 0; i < eyes.Count; i++)
                eyes[i].k = stare * (M.Sin(t * .7f + i / 2 * 2.4f) > .96f ? 0 : 1);
            Func<int, float> hue = i => .55f + .45f * M.Sin(t * 1.6f + i * 2.1f);
            brew.SetVector("_Tint", new Vector4(hue(0), hue(1) * .7f, hue(2), 1));
            sick = Mathf.Max(0, sick - dt * .06f);
            bird.Tint(M.Lerp(1, .62f, sick), M.Lerp(1, 1.02f, sick), M.Lerp(1, .50f, sick));
            bird.roll = M.Sin(t * 1.5f) * .10f * S.sway + (shiver > 0 ? M.Sin(t * 44) * .07f : 0);
            shiver = Mathf.Max(0, shiver - dt);
        }

        void Out()
        {
            bird.Sing(3, .7f);
            bird.Hop(.14f);
            au.Play("laugh1", .95f);
            Ha(bird, "#ffd98a", 1.0f);
            last = G.time;
        }

        void Ha(Canary b, string c, float up, string word = null)
        {
            Vector3 q0 = Stage.W(b.root, .15f, up, 0);
            float y = 0;
            var e = ui.AddTag(word ?? G.content.Laugh, () => M.V(q0.x, q0.y + y, q0.z), "pop");
            e.text.color = M.Ui(c);
            Ease(1, k =>
            {
                y = k * .8f;
                e.a = 1 - k * k;
                if (k >= 1)
                    e.Off();
            }

            , k => k);
        }

        void Listen()
        {
            foreach (int x in notes)
                heard.Add(x + 1);
            notes.Clear();
            int[] s = G.content.Song("quiet");
            int h = heard.Count;
            if (h < s.Length)
                return;
            for (int i = 0; i < s.Length; i++)
                if (heard[h - s.Length + i] != s[i])
                    return;
            friend = true;
        }

        IEnumerator Joke(int k)
        {
            var g = group[k % 3];
            string[] w = G.content.Joke(k).Split(' ');
            var e = ui.NewBubble(() => Stage.W(g.q.root, .1f, 1.0f, 0), "mask");
            G.free = telling = true;
            last = -99;
            bird.yawT = g.p.localPosition.x > 0 ? -.35f : -2.8f;
            string s = "";
            for (int i = 0; i < w.Length; i++)
            {
                s = i == 0 ? w[0] : s + " " + w[i];
                ui.SetBubble(e, s, s.Length);
                g.q.Sing(1, .12f);
                au.Play("peep", .4f, .8f + k % 3 * .16f + i % 3 * .07f, g.p.localPosition.x * .1f);
                yield return .15f + Mathf.Min(.12f, w[i].Length * .012f);
            }

            told = k;
            if (k == 0)
                ui.Hint("p3", true);   // 他们笑的时候，按空格一起笑
            yield return .92f;
            float L = G.time;
            e.Off();
            au.Play("laugh", 1);
            hall.HopAll(1.3f);
            foreach (var a in group)
            {
                a.q.Sing(3, .8f);
                a.q.Hop(.16f);
                Ha(a.q, a.tint, 1.0f);
            }

            yield return .75f;
            good = Mathf.Abs(last - L) < G.content.Num("laughWindow");
            telling = false;
            ui.Hint(null);
        }

        // everybody has stopped laughing. You have not started
        IEnumerator Hang()
        {
            float k0 = dim;
            Ease(.25f, k => dim = M.Lerp(k0, .28f, k));
            au.All(0);
            foreach (var a in group)
                a.q.LookAt(0, 0);
            yield return .9f;
            au.Play("cricket", 1);
            bird.shy = 1;
            yield return 1.2f;
        }

        public override IEnumerator Run()
        {
            yield return .4f;
            yield return ui.Say("p1");   // 课可以不上。
            yield return ui.Say("p2");   // 但他们说，大学主要是来认识人的。
            int[] give = { 12, 14, 17 };
            int k = 0;
            bool once = false, any = false;
            float win = G.content.Num("jokesToWin");
            while (n2 < win)
            {
                yield return Joke(k++);
                if (good)
                {
                    int m = give[Mathf.Min(2, n2)];
                    n2++;
                    bird.fadeT = Mathf.Min(.92f, n2 * .32f);
                    au.Play("ding", .8f);
                    var e = ui.AddTag(G.content.T("p7", "n", m), () => Stage.W(bird.root, 0, 1.35f, 0), "note");   // 你们已互相关注 +{n}
                    After(1.7f, e.Off);
                    any = true;
                    yield return 1.5f;
                }
                else
                {
                    yield return Hang();
                    if (!once)
                    {
                        G.free = false;
                        yield return ui.Say("p5");   // 慢了半拍。
                        yield return ui.Say("p6");   // 得在听懂之前就开始笑。
                        once = true;
                    }

                    Ease(.5f, z => dim = M.Lerp(.28f, 1, z));
                    au.All(1);
                    bird.shy = 0;
                    yield return .4f;
                }

                if (!drank && (n2 >= 1 || k >= 3))
                {
                    drank = true;
                    yield return Drink();
                }

                if (!seen && (n2 >= 2 || k >= 5))
                {
                    seen = true;
                    yield return Someone();
                }
            }

            G.free = false;
            canSing = false;
            yield return .5f;
            Ease(2.6f, z => dim = 1 - z * .93f);
            au.All(0);
            bird.yawT = -.8f;
            S.To(.25f, 1.75f, 8.4f, .1f, 1.6f, 0, 32, .8f);
            yield return 1.6f;
            yield return ui.Say("p9");   // 那晚我认识了四十三个人。
            bird.shy = .5f;
            yield return ui.Say("p10");   // 没有一个会念我的名字。
            if (G.save.friend)
            {
                bird.shy = 0;
                yield return ui.Say("p11");   // 好吧，有一个。
            }

            yield return .4f;
            au.Music(null);
            if (any)
                G.Store();
        }

        // the cup flies in a small bow
        void Slide(Vector3 a, Vector3 b, float d, float up = .25f)
        {
            cup.localPosition = a;
            Ease(d, k =>
            {
                Vector3 p = Vector3.Lerp(a, b, k);
                cup.localPosition = M.V(p.x, p.y + M.Sin(k * M.PI) * up, p.z);
                cup.localRotation = M.XYZ(0, 0, M.Sin(k * M.PI) * -.18f);
            });
        }

        void GuestAt(Guest g, float x)
        {
            var p = g.p.localPosition;
            g.p.localPosition = M.V(x, p.y, p.z);
        }

        void Hic()
        {
            au.Play("hic", .9f, .95f + M.Rnd() * .15f);
            bird.Hop(.10f);
            bird.Sing(4, .12f);
            Vector3 m = bird.Mouth();
            string[] col = { "#ff8ad0", "#9ad8ff", "#d8ff9a" };
            for (int i = 0; i < 6; i++)
                fx.AddSpark(m.x, m.y, m.z, .2f + M.Rnd() * .5f, .5f + M.Rnd() * .6f, (M.Rnd() - .5f) * .5f, .05f + M.Rnd() * .06f, col[i % 3], 1.2f, 1.7f, -.35f, 1.2f, shape: 1);
        }

        IEnumerator Later()
        {
            yield return 4.5f;
            Hic();
            yield return 9;
            Hic();
            S.swayT = 0;
        }

        // somebody holds out a cup. Nobody says what is in it, and everybody waits for what you say
        IEnumerator Drink()
        {
            Guest g = group[0];
            Func<Guest, Func<Vector3>> over = o => () => Stage.W(o.q.root, .1f, 1.0f, 0);
            Func<Vector3> me = () => Stage.W(bird.root, .1f, 1.05f, 0);
            const float X = 4.35f, Near = 3.72f;
            G.free = false;
            Ease(3, k => smokeK = M.Lerp(.30f, 1, k));
            bird.yawT = -.9f;
            yield return 1.0f;
            au.Play("cough", .75f);
            bird.Hop(.05f);
            bird.shy = .45f;
            yield return .55f;
            au.Play("cough", .5f, 1.1f);
            yield return .75f;
            bird.shy = 0;
            bird.yawT = -.35f;
            Ease(1.0f, k => GuestAt(g, M.Lerp(X, Near, k)));
            g.c.Kick(.10f, .02f);
            yield return .35f;
            cup.gameObject.SetActive(true);
            au.Play("clink", .7f);
            Slide(M.V(2.55f, 1.15f, 1.2f), M.V(1.72f, 1.02f, 1.15f), .9f);
            g.q.Sing(2, .2f);
            yield return .7f;
            yield return ui.Talk(over(g), "p13", "mask", () => g.q.Sing(1, .12f));   // Yo, you should try this. 哟，你得尝尝这个。
            bird.LookAt(-.2f, -.3f);
            yield return Press("p14");   // 空格：接过来
            au.Play("clink", .8f, 1.15f);
            Slide(cup.localPosition, M.V(.78f, .86f, .40f), .7f, .12f);
            cage.Kick(-.05f);
            bird.LookAt(0, -.6f);
            Ease(1.2f, k => GuestAt(g, M.Lerp(Near, X, k)));
            yield return .9f;
            yield return Press("p15");   // 空格：抿一口
            // the sip
            Ease(.35f, k =>
            {
                bird.pitch = -.42f * k;
                cup.localRotation = M.XYZ(0, 0, .40f * k);
            });
            yield return .45f;
            au.Play("gulp");
            bird.nod = .5f;
            yield return .5f;
            Ease(.3f, k =>
            {
                bird.pitch = -.42f * (1 - k);
                cup.localRotation = M.XYZ(0, 0, .40f * (1 - k));
            });
            yield return .35f;
            Slide(cup.localPosition, M.V(1.45f, .90f, .95f), .5f, .08f);
            yield return .35f;
            float d0 = dim;
            Hic();
            shiver = .9f;
            sick = 1;
            S.swayT = 1;
            au.Hush(1);
            bird.Flap(.7f);
            Ease(.9f, k => dim = M.Lerp(d0, .30f, k));
            yield return .55f;
            au.Play("mute");
            bird.shy = .8f;
            yield return .7f;
            Ease(1.2f, k => stare = k);
            foreach (var a in group)
            {
                a.q.LookAt(0, -.05f);
                a.q.Hop(.03f);
            }

            yield return .7f;
            bird.shy = .4f;
            bird.LookAt(.8f, .1f);
            yield return .5f;
            bird.LookAt(-.8f, .1f);
            yield return ui.Say("p21");   // 所有人都看着我。
            bird.LookAt(0, .1f);
            yield return ui.Talk(over(group[2]), "p16", "mask", () => group[2].q.Sing(2, .12f), .7f);   // So? 怎么样？
            shiver = .4f;
            for (int i = 0; i < 2; i++)
            {
                au.Play("tick", .8f, .9f);
                yield return .38f;
            }

            string[] think = { ui.T("p17"), ui.T("p18") };   // 好难喝。 / 我想回家。
            yield return ui.Choose(think, i => new Vector2(38, 68 + i * 12));
            G.Heard('t', think[ui.chosen]);
            // what you think goes through the translator
            spin?.Off();
            spin = Translator("p4");   // 翻译中…
            ui.Spinner(spin);
            bird.shy = .6f;
            yield return 1.15f;
            spin.Off();
            spin = null;
            bird.shy = 0;
            bird.Sing(3, .3f);
            yield return ui.Talk(me, "p19", "b", () => bird.Sing(1, .12f));   // Oh yeah. That's good. 嗯，好喝。
            yield return ui.Talk(me, "p20", "b", () => bird.Sing(1, .12f), .6f);   // That's pretty good. 挺好喝的。
            // that was the right answer
            Ease(.25f, k =>
            {
                stare = 1 - k;
                dim = M.Lerp(.30f, 1, k);
            });
            au.Hush(0);
            au.Play("woo");
            au.Play("laugh", .45f, at: .25f);
            hall.HopAll(1.7f);
            S.shake = .4f;
            foreach (var a in group)
            {
                a.q.Sing(4, .9f);
                a.q.Hop(.2f);
                Ha(a.q, a.tint, 1.0f, G.content.Cheer);
            }

            string[] col = { "#ff6ab8", "#6ad8ff", "#ffd06a", "#b98aff" };
            for (int i = 0; i < 4; i++)
                fx.Burst(M.V((i - 1.5f) * 2.6f, 3.6f, .5f), 14, col[i], 1.3f, 2.6f, .075f, 1.7f);
            bird.fadeT = Mathf.Min(.92f, bird.fadeT + .12f);
            foreach (var a in group)
                a.q.LookAt(0, 0);
            yield return 1.2f;
            Slide(cup.localPosition, M.V(2.7f, 1.2f, 1.3f), .7f, .2f);
            Ease(2.5f, k => smokeK = M.Lerp(1, .55f, k));
            yield return .7f;
            cup.gameObject.SetActive(false);
            S.swayT = .45f;
            Go(Later());
            yield return .5f;
        }

        // somebody who isn't laughing drifts past. Nobody tells you what to do
        IEnumerator Hum(int[] s)
        {
            foreach (int n in s)
            {
                q.Sing(n - 1);
                au.Note("reed", n - 1, 1, -.4f);
                fx.Pulse(q.Mouth(), "#bfe6a8", 1.0f, 6, 6, .3f);
                cage.strings[n - 1].hit = 1.0f;
                cage.wob[n - 1] = .02f;
                yield return .5f;
            }
        }

        void QuietAt(float x)
        {
            qn.localPosition = M.V(x, -.6f, 1.9f);
        }

        IEnumerator Someone()
        {
            G.free = false;
            qn.gameObject.SetActive(true);
            friend = false;
            heard.Clear();
            notes.Clear();
            quiet = true;
            au.Hush(1);
            float d0 = dim;
            Ease(1.2f, z => dim = M.Lerp(d0, .42f, z));
            foreach (var g in group)
                g.q.yawT += M.PI;
            bird.yawT = -2.6f;
            float x = -11.5f, h = 1.6f;
            int c = 0;
            int[] s = G.content.Song("quiet");
            while (!friend && x < 12.5f)
            {
                x += (Mathf.Abs(x + 3.1f) < 1.6f ? .55f : 2.6f) * G.dt;
                QuietAt(x);
                h -= G.dt;
                if (h <= 0 && x < 1 && x > -7)
                {
                    h = 2.7f;
                    c++;
                    Go(Hum(s));
                    if (c == 2)
                        Go(ui.Say("p12"));   // 她在哼什么。
                }

                yield return null;
            }

            if (friend)
            {
                G.save.friend = true;
                G.Store();
                q.fadeT = 0;
                q.Tint(.62f, .98f, .42f);
                fx.Burst(q.Mouth(), 20, "#c8f0a0", 1.2f, 1.5f);
                q.yawT = -.5f;
                q.Hop(.14f);
                float a = x;
                Ease(1.0f, z => QuietAt(M.Lerp(a, -3.4f, z)));
                yield return 1.1f;
                bird.fadeT = Mathf.Max(0, bird.fadeT - .2f);
                yield return ui.Talk(() => Stage.W(q.root, .1f, .95f, 0), "p8", "b", () => q.Sing(2, .12f));   // 你也是先笑，再听懂的吧。
                if (drank)
                    yield return ui.Talk(() => Stage.W(q.root, .1f, .95f, 0), "p22", "b", () => q.Sing(1, .12f));   // 那杯水，我也不喜欢。
                yield return .5f;
                bird.Hop(.1f);
                Ease(3, z => QuietAt(M.Lerp(-3.4f, -13, z * z)));
                yield return 1.3f;
            }

            quiet = false;
            au.Hush(0);
            Ease(.8f, z => dim = M.Lerp(.42f, 1, z));
            foreach (var g in group)
                g.q.yawT -= M.PI;
            yield return .6f;
        }
    }
}
