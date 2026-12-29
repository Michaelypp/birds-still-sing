using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BirdsStillSing
{
    /// <summary>3. Every line you learn, the machine learns too: in two days, in one hearing, before you finish, before you begin.</summary>
    public class Ch3Class : Chapter
    {
        Hall hall;
        List<int> order;
        Heron heron;
        Transform desk2;
        Cage cage2;
        Parrot par, prof2;
        Material windows;
        Hud.Stat weekLabel;
        readonly List<Text> pops = new List<Text>();
        bool ok;
        const string Mint = Parrot.Mint;
        /// <summary>The phrase the player is asked to remember, for tests.</summary>
        public int[] recalling;
        public Parrot Par => par;

        public override void Build()
        {
            S.bloom = .7f;
            S.vig = .5f;
            S.shSize = 9;
            S.shAt = M.V(1, 1, 0);
            S.drift = .09f;
            Matrix4x4 I = Matrix4x4.identity;
            var g = new Geo();
            var seats = new List<Hall.Seat>();
            const string W = "#6b4a33", W2 = "#84603f";
            g.Box(60, .2f, 14, "#4b3a30", M.At(0, -2.4f, 0), .01f);
            g.Box(13.5f, .28f, 3.6f, W2, M.At(1.2f, -.26f, 0), .06f);
            g.Box(13.0f, 2.0f, .3f, W, M.At(1.2f, -1.35f, 1.2f), .04f);
            for (int r = 0; r < 8; r++)
            {
                float z = -5.6f - r * 3.1f, y = -1.2f + r * 1.32f;
                g.Box(50, 3, 3.1f, r % 2 == 1 ? "#51403a" : "#4a3a35", M.At(0, y - 2.0f, z - .2f), .02f);
                g.Box(44, .20f, 1.7f, W2, M.At(0, y + .02f, z), .05f);
                g.Box(44, .9f, .16f, W, M.At(0, y - .45f, z + .75f), .03f);
                int n = 9 + r;
                for (int i = 0; i < n; i++)
                    seats.Add(new Hall.Seat { m = M.At((i - (n - 1) / 2f) * 2.75f + (r % 2 == 1 ? .4f : 1.1f), y + .19f, z, 0, 0, 0, .60f) });
            }

            g.Box(70, 30, .4f, "#8d8a7c", M.At(0, 9, -32), .01f);
            for (int i = -4; i <= 4; i++)
                g.Box(3.1f, 11.5f, .3f, "#5d5a50", M.At(i * 6.2f, 12.6f, -31.7f), .05f);
            g.Box(1.6f, 2.7f, 1.1f, W, M.At(-4.3f, -1.05f, .6f), .06f);
            g.Box(1.9f, .16f, 1.4f, W2, M.At(-4.3f, .36f, .6f, .22f), .04f);
            g.Box(.62f, .07f, .8f, "#f3ead2", M.At(-4.3f, .50f, .6f, .22f), .02f);
            S.Mesh(R, g, S.Mat("#ffffff", .15f, 16), true, "hall");
            var w = new Geo();
            for (int i = -4; i <= 4; i++)
                for (int j = 0; j < 4; j++)
                    w.Plane(2.6f, 2.55f, "#fff6dc", M.At(i * 6.2f, 8.2f + j * 2.8f, -31.5f), 1);
            windows = S.Mat(glow: 1.5f);
            S.Mesh(R, w, windows, false, "windows");
            hall = Add(new Hall(S, seats.ToArray(), .03f));
            seatCount = Mathf.Max(1, seats.Count);
            order = Enumerable.Range(0, seats.Count).OrderBy(i => (long)i * 7919 % 104729).ToList();
            CageAndBird(null, -1.0f);
            heron = Add(new Heron(S, R));
            heron.root.localPosition = M.V(-5.9f, -1.35f, -1.0f);
            heron.root.localScale = Vector3.one * 1.45f;
            desk2 = S.Node(R, 11, 0, .1f, "the new classmate");
            cage2 = Add(new Cage(S, desk2, "#c9d6dc"));
            par = Add(new Parrot(S, cage2.root, 1, .95f));
            par.root.localPosition = M.V(0, Cage.Perch + .56f, 0);
            par.yaw = par.yawT = -2.5f;
            prof2 = Add(new Parrot(S, R, 4, 1.5f));
            prof2.root.localPosition = M.V(-4.3f, 2.0f, .3f);
            prof2.root.gameObject.SetActive(false);
            prof2.yaw = prof2.yawT = -.4f;
            Mood(0);
            S.Cut(.9f, 2.7f, 14.2f, .75f, 1.95f, 0, 32);
            au.Music(G.content.Music("class"));
            ring = 13;
            weekLabel = ui.AddStat(S.w * .04f, S.h * .03f);
            Week(1);
            soft = true;
        }

        bool itKnows;
        float done;

        // who hears you hum: nobody but the class (0) until the machine is there. 1.0 repeats it, 2.0 finishes it for you, 3 and 4 hand it in after your first note. 5.0 has no use for it
        int Pupil => desk2.localPosition.x > 8 ? 0 : par.v;
        protected override float AnswerAfter => Pupil == 0 ? .45f : Pupil == 1 ? .8f : Pupil == 2 ? .22f : .6f;

        protected override void Noticed(int i)
        {
            if (Pupil == 0)
                heron.Talk();
            if ((Pupil == 3 || Pupil == 4) && age >= done)
            {
                done = age + 2.2f;
                Go(HandIn(i));
            }
        }

        protected override IEnumerator Answer(int[] a)
        {
            int v = Pupil, x = a[a.Length - 1];
            if (v == 0)
                foreach (int i in a)
                {
                    if (!Murmurs)
                        yield break;
                    au.Note("flock", i, .34f, i % 2 == 1 ? .35f : -.3f);
                    hall.HopAll(.3f);
                    fx.Pulse(M.V(-3 + i * 1.6f, 1.2f, -8), Canary.Note[i], .4f, 9, 13, .5f);
                    yield return .3f;
                }
            else if (v == 1)
            {
                // it is still learning: the last note is a little off, until you have taught it
                for (int k = 0; k < a.Length; k++)
                {
                    if (!Murmurs)
                        yield break;
                    bool off = k == a.Length - 1 && !itKnows;
                    ParSing(off ? (a[k] + 1) % 5 : a[k], "toy", .5f, false, .6f);
                    if (off)
                        par.tiltT = .35f;
                    yield return .36f;
                }

                yield return .5f;
                if (!itKnows)
                    par.tiltT = 0;
            }
            else if (v == 2)
                foreach (int i in new[] { x + 1, x + 4, x > 2 ? 0 : 4 })
                {
                    if (!Murmurs)
                        yield break;
                    ParSing(i % 5, "toy", .5f, true, .6f);
                    yield return .15f;
                }
        }

        IEnumerator HandIn(int i)
        {
            yield return .06f;
            foreach (int d in new[] { 0, 2, 1, 3, 0 })
            {
                if (!Murmurs)
                    yield break;
                ParSing((i + d) % 5, "perfect", .45f, false, .6f);
                yield return .07f;
            }

            var e = APlus(false, .42f + M.Rnd() * .1f, .3f + M.Rnd() * .08f);
            yield return 1.3f;
            if (e)
                UnityEngine.Object.Destroy(e.gameObject);
        }

        // 0 a morning with people in it, 1 only machines
        void Mood(float k)
        {
            S.Sky("#1d2326", "#30383a", "#141718");
            S.Sun(-.62f, .62f, .5f, "#ffe2b4", M.Lerp(2.5f, .22f, k), .9f);
            S.Amb("#8fa0a4", "#5b4a3c", M.Lerp(.95f, .22f, k));
            S.Fog("#97a39f", 16, 62, M.Lerp(.62f, .30f, k));
            if (k > .5f)
                S.Fog("#1a2a2e", 16, 62, .75f);
            S.lamp[0].Set(0, 3.8f, 6, 13, "#ffe9c8", M.Lerp(.75f, .35f, k));
            S.lamp[1].Set(4.6f, 2.0f, 1.6f, 7, Mint, M.Lerp(0, .5f, k));
            S.lamp[2].Set(0, 9, -14, 34, "#9ff5e2", M.Lerp(0, .55f, k));
            windows.SetFloat("_Glow", M.Lerp(1.5f, .12f, k));
        }

        void Week(int n)
        {
            weekLabel.Set("", G.content.T("c_w", "n", n));   // 第 {n} 周
        }

        protected override void Each(float dt, float t)
        {
        }

        Vector3 ParMouth()
        {
            return Stage.W(par.root, .3f, .5f, 0);
        }

        void ParSing(int i, string voice = "toy", float v = .8f, bool chord = false, float k = 1)
        {
            par.Sing(i);
            au.Note(voice, i, v, .45f);
            if (chord)
            {
                au.Note(voice, (i + 2) % 5, .4f, .5f, i >= 3 ? 1 : 0);
                au.Note("low", i % 5, .5f);
            }

            fx.Pulse(ParMouth(), Mint, k, 9, 9, .3f);
            cage2.Pluck(i, .6f);
        }

        void Seeds(float x, int n = 18)
        {
            for (int i = 0; i < n; i++)
                fx.AddSpark(x + (M.Rnd() - .5f) * 1.6f, 4.6f + M.Rnd() * 1.6f, .4f + M.Rnd(), 0, -.4f, 0, .06f, "#ffcf6a", 1.4f, 1.5f, 5, .2f, 0, .1f);
            au.Play("seed", .8f, 1, x * .1f);
        }

        void Turn(int n)
        {
            while (n-- > 0 && order.Count > 0)
            {
                hall.Turn(order[order.Count - 1]);
                order.RemoveAt(order.Count - 1);
            }

            au.Layer("class", .09f * Birds);
        }

        /// <summary>How many of the seats still have a bird in them, 1 to 0.</summary>
        float Birds => order.Count / (float)seatCount;
        int seatCount = 1, sungInAll;

        protected override void Sing(int i, float v = 1)
        {
            base.Sing(i, v);
            sungInAll++;
        }

        /// <summary>The rows behind sing the phrase after you, in two voices. The more seats are taken by machines, the more it is they who sing.</summary>
        IEnumerator Chorus(int[] a, float v = 1, float gap = .32f)
        {
            for (int k = 0; k < a.Length; k++)
            {
                float b = Birds;
                int i = a[k] - 1, h = (i + 2) % 5, up = i >= 3 ? 1 : 0;
                if (b > .05f)
                {
                    float q = v * Mathf.Sqrt(b);
                    au.Note("flock", i, .85f * q, -.25f);
                    au.Note("flock", h, .42f * q, .3f, up);
                }

                if (b < .95f)
                {
                    float q = v * (1 - b);
                    au.Note("perfect", i, .45f * q, .3f);
                    au.Note("perfect", h, .25f * q, -.3f, up);
                }

                hall.HopAll(.62f * v);
                fx.Pulse(M.V(M.Lerp(-7, 7, a.Length > 1 ? k / (a.Length - 1f) : .5f), 1.2f, -8), b > .5f ? Canary.Note[i] : Mint, .75f * v, 15, 15, .5f);
                yield return gap * (k == a.Length - 1 ? 2 : 1);
            }
        }

        Text APlus(bool big = false, float x = -1, float y = 0)
        {
            if (x < 0)
            {
                x = big ? .5f : .08f + M.Rnd() * .84f;
                y = big ? .30f : .10f + M.Rnd() * .62f;
            }

            pops.Add(ui.Pop("A+", x * S.w, y * S.h, (M.Rnd() - .5f) * 34, big ? 2.1f : .8f + M.Rnd() * .7f, M.Ui("#e5482d", .92f)));
            if (pops.Count > 60)
            {
                if (pops[0])
                    UnityEngine.Object.Destroy(pops[0].gameObject);
                pops.RemoveAt(0);
            }

            au.Play("stamp", .55f, .95f + M.Rnd() * .1f);
            return pops[pops.Count - 1];
        }

        void Drop()
        {
            foreach (var p in pops)
                if (p)
                    UnityEngine.Object.Destroy(p.gameObject);
            pops.Clear();
        }

        // the machine fills in what is left
        IEnumerator Finish(int[] a, int k, float gap)
        {
            for (; k < a.Length; k++)
            {
                ParSing(a[k] - 1, "perfect", .7f, true, .9f);
                ui.Lit(k, true);
                yield return gap;
            }
        }

        IEnumerator Next(int n, Action mid = null)
        {
            canSing = false;
            float e = S.expo;
            Ease(.35f, k => S.expo = M.Lerp(e, 0, k));
            yield return .4f;
            Week(n);
            au.Play("tick", .8f);
            mid?.Invoke();
            bird.yawT = -1.0f;
            bird.LookAt(.4f, .2f);
            yield return .25f;
            Ease(.5f, k => S.expo = k);
            yield return .5f;
        }

        int[] Vary(int[] a, int k)
        {
            var o = new int[a.Length];
            for (int i = 0; i < a.Length; i++)
                o[i] = (a[i] - 1 + (k * 3 + i * k) % 5) % 5 + 1;
            return o;
        }

        IEnumerator Timed(int[] a, float lim)
        {
            ui.Staff(a);
            float W = S.w, u = ui.u;
            var back = ui.Extra("time");
            Hud.Put(back, W / 2 - 180 * u, S.h * .29f, 360 * u, 7 * u);
            Hud.Put(ui.Plate(back, new Color(0, 0, 0, .4f), 3).rectTransform, 0, 0, 360 * u, 7 * u);
            var f = ui.Plate(back, Hud.Gold, 3);
            canSing = true;
            notes.Clear();
            int k = 0;
            float t = 0;
            want = -1;
            while (t < lim && k < a.Length)
            {
                t += G.dt;
                Hud.Put(f.rectTransform, 0, 0, Mathf.Max(7, 360 * (1 - t / lim)) * u, 7 * u);
                if (t > lim * .6f)
                    f.color = M.Ui("#ff6a45");
                if (notes.Count > 0)
                {
                    int x = notes[0];
                    notes.RemoveAt(0);
                    if (x == a[k] - 1)
                        ui.Lit(k++);
                    else
                    {
                        ui.Bad();
                        au.Play("no", .4f);
                    }
                }

                yield return null;
            }

            canSing = false;
            UnityEngine.Object.Destroy(back.gameObject);
            ok = k >= a.Length;
            if (ok)
            {
                APlus(true);
                Seeds(0);
                yield return .9f;
                Drop();
                ui.StaffOff();
                yield break;
            }

            au.Play("no", .9f, .8f);
            ui.Bad();
            var e = ui.Pop(ui.T("c_late"), W / 2, S.h * .36f, 0, .78f, M.Ui("#e5482d"));   // 时间到
            yield return 1.3f;
            UnityEngine.Object.Destroy(e.gameObject);
            ui.StaffOff();
        }

        void TabHint()
        {
            ui.HintRaw("Tab " + ui.T("c14"), true);   // 补全
        }

        public override IEnumerator Run()
        {
            var c = G.content;
            int[] w1 = c.Song("week1"), w2 = c.Song("week2"), w3 = c.Song("week3"), w4 = c.Song("week4");
            Func<Vector3> prof = () => Stage.W(heron.head, .1f, .35f, 0), px = () => Stage.W(par.root, 0, .95f, 0);
            Func<Lesson> taught = () => new Lesson { voice = "reed", pan = -.5f, on = i =>
            {
                heron.Talk();
                fx.Pulse(prof(), "#cfe3ea", .9f, 9, 9, .4f);
            }
            };
            Func<string, IEnumerator> say = k => ui.Talk(prof, k, "b", heron.Talk), ps = k => ui.Talk(px, k, "m", par.Talk);
            // week one
            yield return .5f;
            bird.LookAt(.8f, .3f);
            yield return say("c1");   // 今天学这一句。
            Lesson l = taught();
            l.help = true;
            yield return Learn(w1, l);
            yield return .2f;
            ui.StaffOff();
            Seeds(0);
            bird.Hop(.18f);
            yield return .25f;
            yield return Chorus(w1, .8f);
            yield return .2f;
            yield return ui.Say("c2");   // 这一句，我练了整整一个星期。
            Ease(1.3f, k => desk2.localPosition = M.V(M.Lerp(11, 4.7f, k), 0, .1f));
            yield return say("c3");   // 很好。来认识一下新同学。
            bird.yawT = -.35f;
            bird.LookAt(-.4f, 0);
            par.Hop();
            yield return ps("c4");   // 你好！我是学舌 1.0。我正在学习。
            yield return .3f;
            ui.Staff(w1);
            yield return .3f;
            ParSing(w1[0] - 1);
            ui.Lit(0, true);
            yield return .55f;
            ParSing(w1[1] - 1);
            ui.Lit(1, true);
            yield return .55f;
            ParSing(1);
            ui.Bad();
            au.Play("no", .6f);
            yield return .55f;
            hall.HopAll(.5f);
            au.Note("flock", 4, .4f, 0, 1);
            au.Note("flock", 3, .4f, 0, 1, .13f);
            au.Note("flock", 3, .4f, 0, 1, .26f);
            par.tiltT = .35f;
            yield return .5f;
            yield return ps("c5");   // 好像不太对。
            yield return ps("c6");   // 你可以再唱一遍给我听吗？
            par.tiltT = .2f;
            yield return Learn(w1, new Lesson { demo = false, help = true, good = x =>
            {
                par.Talk();
                par.tiltT = -par.tiltT;
            }
            });
            yield return .5f;
            par.tiltT = 0;
            ui.Unlit();
            for (int k = 0; k < w1.Length; k++)
            {
                ParSing(w1[k] - 1);
                ui.Lit(k, true);
                yield return .42f;
            }

            par.Hop();
            yield return .15f;
            ui.StaffOff();
            yield return Chorus(w1);
            itKnows = true;
            yield return ps("c7");   // 谢谢你教我！
            yield return ui.Say("c8");   // 我其实挺喜欢它的。
            // week two
            yield return Next(2);
            yield return Learn(w2, taught());
            yield return .25f;
            bird.Hop(.12f);
            ui.Unlit();
            for (int k = 0; k < w2.Length; k++)
            {
                ParSing(w2[k] - 1, "toy", .8f, true);
                ui.Lit(k, true);
                yield return .19f;
            }

            Seeds(4.7f, 26);
            bird.LookAt(-.6f, .1f);
            yield return .2f;
            ui.StaffOff();
            yield return Chorus(w2, 1.15f, .26f);
            yield return ui.Say("c9");   // 这一句，我练了两天。
            yield return ui.Say("c10");   // 它听了一遍。
            // week three: two point zero
            yield return Next(3, () =>
            {
                par.Set(2);
                Turn(14);
            });
            yield return ps("c11");   // 学舌 2.0 已上线。
            l = taught();
            l.stopAt = 3;
            yield return Learn(w3, l);
            canSing = false;
            yield return Finish(w3, 3, .11f);
            APlus(true);
            Seeds(4.7f, 30);
            bird.shy = .4f;
            yield return .2f;
            yield return Chorus(w3, 1.15f, .22f);
            yield return .2f;
            ui.StaffOff();
            Drop();
            yield return ui.Say("c12");   // 1.0 的笼子空了。没人提起这件事。
            bird.shy = 0;
            // week four: due in three seconds
            yield return Next(4, () =>
            {
                par.Set(3);
                Turn(22);
            });
            yield return say("c13");   // 本周作业。三秒内交。
            float lim = c.Num("deadline");
            for (int won = 0; won < 2; won++)
            {
                yield return Timed(w4, lim);
                if (!ok)
                    break;
                lim -= .9f;
                yield return .4f;
            }

            wantsTab = true;
            int sung0 = sungInAll, tabs = 0, wk = 5, N = (int)c.Num("tabs");
            while (tabs < N)
            {
                Week(wk);
                int[] a = Vary(w4, tabs);
                ui.Staff(a);
                TabHint();
                inp.Forget("tab");
                while (!inp.Took("tab") && !inp.Used("click"))
                    yield return null;
                au.Play("tab");
                tabs++;
                ui.Hint(null);
                yield return Finish(a, 0, Mathf.Max(.014f, .05f - tabs * .005f));
                APlus(tabs == 1);
                Turn(6 + tabs * 2);
                au.Layer("machine", .05f + tabs * .022f);
                au.bpm = 104 + tabs * 7;
                Mood(tabs / (float)N * .55f);
                wk++;
                if (tabs == 1)
                {
                    yield return .3f;
                    ui.StaffOff();
                    busy = "s_play";
                    yield return ui.Say("c15");   // 大家都是这么交作业的。
                    busy = null;
                }
                else
                    yield return .12f;
            }

            // from here on it presses the key itself
            par.Set(4);
            heron.root.gameObject.SetActive(false);
            prof2.root.gameObject.SetActive(true);
            ui.StaffOff();
            wantsTab = false;
            yield return ui.Talk(px, "c16", "m", par.Talk, 1.3f);   // 不用按了，我来。
            float gap = .42f;
            for (int k = 0; k < 16; k++)
            {
                Week(wk++);
                ui.Staff(Vary(w4, k + 9));
                TabHint();
                yield return gap * .3f;
                au.Play("tab");
                for (int i = 0; i < 12; i++)
                    ui.Lit(i, true);
                ParSing(k * 2 % 5, "perfect", .5f, true);
                APlus();
                Turn(9);
                Mood(.55f + k / 16f * .45f);
                au.bpm = 160 + k * 8;
                yield return gap * .7f;
                gap = Mathf.Max(.07f, gap * .82f);
            }

            Turn(999);
            ui.Hint(null);
            ui.StaffOff();
            au.Music(null);
            Mood(1);
            Drop();
            par.Set(5);
            prof2.Set(5);
            yield return 1.2f;
            var z = ui.Sentence(ui.T("c_sung"), (sungInAll - sung0).ToString(), S.h * .08f);   // 你唱了 {n} 个音
            yield return 1.8f;
            UnityEngine.Object.Destroy(z.gameObject);
            yield return ui.Say("c17");   // 期末，我全是 A。
            yield return ui.Say("c18");   // 教室里还会喘气的，只剩我一个。
            S.To(.2f, 2.0f, 7.4f, .1f, 1.6f, 0, 32, .9f);
            recent.Clear();
            yield return ui.Say("c19");   // 我想把第一周那句再唱一遍。
            // no numbers, nobody who sings it first: do you remember? Whoever hums it before being asked does
            int had = Begun(w1);
            ok = had == w1.Length;
            for (int n = 0; n < 2 && !ok; n++)
            {
                ui.Staff(w1, true);
                canSing = true;
                want = -1;
                recalling = w1;
                notes.Clear();
                var got = new List<int>();
                for (int i = 0; n == 0 && i < had; i++)
                {
                    got.Add(w1[i]);
                    ui.Lit(i);
                }

                float t = 0;
                while (got.Count < w1.Length && t < 14)
                {
                    t += G.dt;
                    if (notes.Count > 0)
                    {
                        t = 0;
                        got.Add(notes[0] + 1);
                        notes.RemoveAt(0);
                        ui.Lit(got.Count - 1);
                    }

                    yield return null;
                }

                canSing = false;
                ok = got.SequenceEqual(w1);
                yield return .6f;
                if (!ok)
                {
                    ui.Bad();
                    au.Play("no", .5f);
                    yield return .7f;
                }

                if (got.Count == 0)
                    break;
            }

            recalling = null;
            ui.StaffOff();
            G.save.recall = ok ? 1 : 0;
            G.Store();
            if (ok)
            {
                fx.Burst(bird.Mouth(), 22, "#ffcf6a", 1.4f, 1.6f);
                bird.Hop(.1f);
            }

            yield return ui.Say(ok ? "c20" : "c21");   // 还记得。 / 想不起来了。
            yield return .5f;
        }
    }
}
