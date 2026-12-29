using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>1. The parents build the cage, one bar for every thing they gave up. The five bars are the five notes.</summary>
    public class Ch1Home : Chapter
    {
        readonly List<Transform> cloth = new List<Transform>();

        public override void Build()
        {
            Balcony(S, R, fx, cloth);
            CageAndBird(null, -.85f, .86f);
            bird.root.localPosition = M.V(0, .03f + .44f, 0);
            cage.TakeApart(false);
            cage.perch.gameObject.SetActive(false);
            S.Cut(.5f, 2.0f, 10.4f, .25f, 1.28f, 0, 30);
            S.drift = .09f;
            au.Music(G.content.Music("home"));
            Numbers(true);
            ring = 9;
            soft = true;
        }

        /// <summary>The window at home; cloth gets the washing on the line. open: here the bars are gone and the window stands open. plain: no mug on the ledge.</summary>
        public static void Balcony(Stage S, Transform R, Fx fx, List<Transform> cloth, float open = 99, bool plain = false)
        {
            S.Sky("#ffcf93", "#ffdcae", "#f0b07c");
            S.Amb("#c4a898", "#9a6a48", 1.0f);
            S.Sun(-.62f, .60f, -.36f, "#ffcf8e", 3.0f, .92f);
            S.Fog("#ffd4a0", 13, 62, .93f);
            S.lamp[0].Set(2.5f, 3.6f, 8, 17, "#ffe9cc", 1.05f);
            S.lamp[1].Set(0, 1.4f, 1.2f, 4, "#ffb648", .35f);
            S.bloom = .75f;
            S.expo = .92f;
            S.shSize = 7.5f;
            Props.City(S, R, win: "#fff0c8", glow: .25f);
            Matrix4x4 I = Matrix4x4.identity;
            var g = new Geo();
            const string W = "#e9eee0";
            const float half = 1.62f;
            bool gap = open < 9;
            for (int k = 0; k <= 22; k++)
                if (Mathf.Abs(-8 + k * .72f - open) > half)
                    g.Box(.07f, 9, .07f, W, M.At(-8 + k * .72f, 3, -4.1f), .02f);
            foreach (float y in new[] { .62f, 2.9f, 5.2f })
                if (!gap || y > 5)
                    g.Box(17, .09f, .09f, W, M.At(0, y, -4.06f), .02f);
                else
                {
                    float a = open - half, b = open + half;
                    g.Box(a + 8.5f, .09f, .09f, W, M.At((a - 8.5f) / 2, y, -4.06f), .02f);
                    g.Box(8.5f - b, .09f, .09f, W, M.At((b + 8.5f) / 2, y, -4.06f), .02f);
                }

            // the two halves of the open window
            for (int s = -1; gap && s <= 1; s += 2)
            {
                float x = open + s * half;
                Matrix4x4 q = M.At(x, 0, -4.1f, 0, s * -2.05f, 0);
                g.Box(.12f, 5.2f, .12f, "#dfe5d6", M.At(x, 2.6f, -4.08f), .02f);
                g.Box(1.6f, .10f, .09f, W, q * M.At(-s * .80f, .08f, 0), .02f);
                g.Box(1.6f, .10f, .09f, W, q * M.At(-s * .80f, 5.1f, 0), .02f);
                g.Box(.10f, 5.1f, .09f, W, q * M.At(-s * 1.58f, 2.6f, 0), .02f);
                for (int k = 1; k < 3; k++)
                    g.Box(.06f, 5.1f, .06f, W, q * M.At(-s * k * .53f, 2.6f, 0), .02f);
            }

            g.Box(18, .34f, 1.5f, "#d9c3a0", M.At(0, -.22f, -3.7f), .05f);
            g.Box(18, 5, .3f, "#c9a883", M.At(0, -2.9f, -3.0f), .02f);
            g.Lathe(new[] { .01f, -.14f, 1.9f, -.14f, 2.02f, -.10f, 2.05f, -.03f, 2.0f, .02f, .01f, .02f }, 60, "#8d5632", M.At(0, -.12f, 0));
            g.Cyl(.16f, .22f, 3, 14, "#70432a", M.At(0, -3.2f, 0));
            g.Box(26, .1f, 12, "#b98e66", M.At(0, -3.2f, 1), .01f);
            Material m = S.Mat("#ffffff", .15f, 18);
            S.Mesh(R, g, m, true, "window and table");
            var pl = new Geo();
            var r = new Rng(4);
            Props.Pot(pl, M.At(3.1f, -.05f, -3.55f), "#b5593a", .42f, .62f);
            for (int i = 0; i < 9; i++)
            {
                float x = 3.1f + r.R(-.2f, .2f), z = -3.55f + r.R(-.15f, .15f), ry = r.R(0, 6), rz = r.R(-.22f, .22f), len = r.R(1.1f, 1.9f), bend = r.R(-.12f, .12f);
                Props.Blade(pl, M.At(x, .5f, z, 0, ry, rz), len, .085f, i % 2 == 1 ? "#5f8a4a" : "#86a85a", bend);
            }

            Props.Pot(pl, M.At(4.5f, -.05f, -3.4f), "#e8dcc2", .34f, .44f);
            for (int i = 0; i < 26; i++)
            {
                float a = r.R(0, M.TAU), l = r.R(.1f, .75f), y = .55f + r.R(-.35f, .45f) - l * .25f, rx = r.R(-1, 1), ry = r.R(0, 6), rz = r.R(-1.2f, 1.2f), s = r.R(.26f, .42f);
                Props.Leaf(pl, M.At(4.5f + M.Cos(a) * l * .7f, y, -3.4f + M.Sin(a) * l * .5f, rx, ry, rz), s, i % 3 != 0 ? "#6e9a4f" : "#a6bf63");
            }

            pl.Box(1.5f, .5f, .75f, "#f2ede2", M.At(-3.7f, .18f, -3.5f), .05f);
            for (int i = 0; i < 24; i++)
            {
                float x = -4.3f + i % 8 * .17f + r.R(-.03f, .03f), z = -3.7f + i / 8 * .2f, a = r.R(-.05f, .05f), b = r.R(-.22f, .22f), c = r.R(1.05f, 1.5f), d = r.R(-.1f, .1f);
                pl.Tube(new[] { M.V(x, .40f, z), M.V(x + a, .85f, z), M.V(x + b, c, z + d) }, q => .028f * (1.1f - q), 5, i % 3 != 0 ? "#7fae58" : "#5f9348", I);
            }

            if (!plain)
                Props.Mug(pl, M.At(-2.15f, -.05f, -3.3f, 0, 2.4f, 0));
            S.Mesh(R, pl, S.Mat(rim: "#ffe7b0", rimK: .3f), true, "plants");
            S.Mesh(R, new Geo().Tube(new[] { M.V(-9, 4.75f, -2.6f), M.V(0, 4.5f, -2.6f), M.V(9, 4.75f, -2.6f) }, .022f, 5, "#7a5b40", I), m, true, "clothes line");
            Material cm = S.Mat(rim: "#fff0d0", rimK: .25f);
            void Hang(float x, Geo w, Material c)
            {
                Transform q = S.Node(R, x, 4.55f + Mathf.Abs(x) * .025f, -2.6f, "washing");
                S.Mesh(q, w, c);
                cloth.Add(q);
            }

            Hang(-4.6f, Props.Jacket(new Geo(), M.At(0, -1.95f, 0)), cm);
            Hang(4.9f, Props.Towel(new Geo(), M.At(0, -1.32f, 0), "#f3b9a8", "#e27d6b"), cm);
            Hang(6.3f, Props.Towel(new Geo(), M.At(0, -1.32f, 0), "#f6f0de", "#6b9ac2"), cm);
            Hang(-6.9f, Props.Towel(new Geo(), M.At(0, -1.32f, 0), "#ffe3a1", "#f3ad3c"), cm);
            for (int i = 0; i < 16; i++)
                fx.AddHalo(r.R(-6, 6), r.R(-.5f, 4.5f), r.R(-2, 3), r.R(.02f, .05f), "#ffe3ad", .35f);
        }

        /// <summary>The wind in the washing.</summary>
        public static void Swing(List<Transform> cloth, float t)
        {
            for (int i = 0; i < cloth.Count; i++)
                cloth[i].localRotation = M.XYZ(M.Sin(t * .7f + i) * .05f, 0, M.Sin(t * .9f + i * 1.7f) * .035f);
        }

        protected override void Each(float dt, float t)
        {
            Swing(cloth, t);
            if (M.Rnd() < dt * .8f)
                fx.AddSpark(-6 + M.Rnd() * 12, 4, -1 + M.Rnd() * 3, .2f, -.12f, 0, .03f, "#ffe9bd", .6f, 6, 0, .1f, .3f);
            Blink(t);
        }

        void MumRing(float k = 1.1f)
        {
            fx.Pulse(M.V(6.5f, 2.2f, 2.5f), "#ff9f6a", k, 9, 8.5f, .5f);
        }

        void Hum(int i, float v = .9f)
        {
            au.Note("mum", i, v, .5f);
            MumRing(.7f + .45f * v);
            bird.LookAt(.9f, .15f);
        }

        bool alone;

        // at home somebody hums along with everything you sing, until the cage is shut
        protected override IEnumerator Answer(int[] a)
        {
            foreach (int i in a)
            {
                if (!Murmurs || alone)
                    yield break;
                Hum(i, .45f);
                yield return .34f;
            }
        }

        protected override float AnswerAfter => .45f;

        void Drop(int i)
        {
            var s = cage.strings[i];
            s.n.gameObject.SetActive(true);
            s.n.localPosition = M.V(s.x, 6, s.z);
            Ease(.42f, k => s.n.localPosition = M.V(s.x, 6 * (1 - k), s.z), k => k * k);
            After(.42f, () =>
            {
                s.n.localPosition = M.V(s.x, 0, s.z);
                au.Play("clang", .8f, .8f + i * .08f);
                au.Note("bar", i, .9f);
                cage.Pluck(i, 1.4f);
                cage.Kick((i - 2) * .05f, .03f);
                S.shake = .35f;
                fx.Burst(cage.At(i, .1f), 18, "#ffc25a", 1.4f, 2.2f);
            });
        }

        // everything else closes by itself, and faster than you would like
        IEnumerator Close()
        {
            for (int k = 0; k < 13; k++)
            {
                Transform q = cage.more[k < 7 ? k * 2 : 25 - k * 2];
                q.gameObject.SetActive(true);
                q.localPosition = M.V(0, 5, 0);
                Ease(.16f, e => q.localPosition = M.V(0, 5 * (1 - e), 0), e => e * e);
                yield return Mathf.Max(.045f, .16f - k * .011f);
                au.Play("clang", .34f + k * .02f, .9f + k * .05f);
                S.shake = Mathf.Min(.5f, .15f + k * .03f);
                if (k == 3)
                {
                    bird.Hop(.1f);
                    bird.yawT = .6f;
                }

                if (k == 8)
                    bird.yawT = -.85f;
            }

            yield return .1f;
            cage.perch.gameObject.SetActive(true);
            float y0 = bird.root.localPosition.y;
            bird.Hop(.3f);
            Ease(.3f, e => bird.root.localPosition = M.V(0, y0 + (.62f + .46f - y0) * e, 0));
            yield return .22f;
            cage.dome.gameObject.SetActive(true);
            cage.dome.localPosition = M.V(0, 4, 0);
            Ease(.34f, e => cage.dome.localPosition = M.V(0, 4 * (1 - e), 0), e => e * e * e);
            yield return .34f;
            au.Play("latch");
            au.Play("clang", 1, .62f);
            S.shake = .8f;
            cage.Kick(.10f, .05f);
            cage.Whole();
            for (int i = 0; i < 5; i++)
                fx.Burst(M.V((i - 2) * .6f, 3.2f, .4f), 8, "#ffd27a", 1.6f, 2);
            bird.Hop(.05f);
        }

        // a small tag beside the bar with number i: what they gave for it
        Hud.Tag Price(int i)
        {
            for (int n = 0; n < 5; n++)
            {
                var b = G.content.Bar(n);
                if ((int)(double)b["s"] - 1 != i)
                    continue;
                int d = i - 2;
                return ui.AddTag(G.content.Pick(b["t"]), () => cage.At(i, 1.6f - Mathf.Abs(d) * .42f), "price", 1, .5f - (d == 0 ? 0 : Mathf.Sign(d)) * .58f);
            }

            return null;
        }

        public override IEnumerator Run()
        {
            yield return .6f;
            yield return ui.Say("h1");   // 我小时候唱歌特别好听。
            yield return ui.Say("h2");   // 至少我妈是这么说的。
            for (int n = 0; n < 5; n++)
            {
                var b = G.content.Bar(n);
                int i = (int)(double)b["s"] - 1;
                Hum(i);
                Point(i);
                if (n == 0)
                    ui.Hint("h3");   // 妈妈哼了一个音，跟着唱
                canSing = true;
                notes.Clear();
                float w = 0;
                while (true)
                {
                    if (notes.Count > 0)
                    {
                        int k = notes[0];
                        notes.RemoveAt(0);
                        if (k == i)
                            break;
                        au.Play("no", .5f);
                        w = 3.2f;
                    }

                    w += G.dt;
                    if (w > 4.2f)
                    {
                        w = 0;
                        Hum(i);
                    }

                    yield return null;
                }

                canSing = false;
                Point(-1);
                want = -1;
                ui.Hint(null);
                bird.LookAt(0, .5f);
                bird.Hop(.08f);
                yield return .30f;
                Drop(i);
                yield return .55f;
                int s = i;
                // one thing after the other: what they are making, and what it cost them
                if (n == 0)
                    yield return ui.Say("h4");   // 他们开始给我做一样东西。
                string what = G.content.Pick(b["t"]), said = G.content.Pick(b["q"]);
                var tag = ui.AddTag(what + "\n" + said, () => cage.At(s, 2.72f), "price", 1, .5f, 1);
                bird.yawT = i > 2 ? -.35f : -1.35f;
                yield return Read(what.Length + said.Length);
                if (n == 4)
                    yield return .5f;
                tag.Off();
                bird.yawT = -.85f;
            }

            bird.LookAt(.9f, .15f);
            yield return ui.Say("h5");   // 妈妈说：连起来唱一遍。
            // sung in one go, every note brings back what it was made of
            var paid = new List<Hud.Tag>();
            yield return Learn(G.content.Song("home"), new Lesson { voice = "mum", pan = .5f, on = i => MumRing(), gap = .5f, rit = true, help = true, good = i => paid.Add(Price(i)) });
            yield return 1.6f;
            ui.StaffOff();
            Numbers(false);
            au.All(.25f);
            foreach (var q in paid)
                q?.Off();
            alone = true;
            yield return Close();
            yield return .9f;
            S.To(.4f, 2.2f, 8.6f, .15f, 1.72f, 0, 30, .8f);
            yield return ui.Say("h6");   // 他们给我买了他们买得起的、最好的笼子。
            yield return ui.Say("h7");   // 金的。
            yield return .5f;
            au.Play("latch", 1, .8f);
            S.shake = .3f;
            bird.Hop(.08f);
            Ease(2.2f, k => cage.pivot.localPosition = M.V(0, Cage.Top + k * 6.5f, 0), k => k * k);
            cage.Kick(.12f);
            yield return 1.2f;
        }
    }
}
