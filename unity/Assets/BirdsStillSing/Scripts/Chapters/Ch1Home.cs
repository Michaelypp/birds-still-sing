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
            Add(new Flock(S, 13, M.V(3, 4.6f, -31), M.V(11, 1.1f, 5)));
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

        /// <summary>The window at home; cloth gets the washing on the line. open: here the bars are gone and the window stands open. plain: no mug and no tools.</summary>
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
            S.Clouds("#fff3dc", .55f, 1, .5f, .3f);
            Material w = S.SetMat(rim: "#ffe7b0", rimK: .12f);
            S.Set(R, "home", w);
            S.Set(R, "roofs", null, false);
            S.Set(R, open > 9 ? "bars_shut" : "bars_open", w);
            if (!plain)
                S.Set(R, "tools", w);

            // the washing swings, every piece by itself
            Material wet = S.SetMat(rim: "#fff0d0", rimK: .25f);
            foreach (var (x, name) in new[] { (-4.6f, "jacket"), (4.9f, "towel_red"), (6.3f, "towel_blue"), (-6.9f, "towel_gold"), (3.05f, "socks") })
            {
                Transform q = S.Node(R, x, 4.5f + .0031f * x * x, -2.6f, "washing");
                S.Set(q, name, wet);
                cloth.Add(q);
            }

            var r = new Rng(4);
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
