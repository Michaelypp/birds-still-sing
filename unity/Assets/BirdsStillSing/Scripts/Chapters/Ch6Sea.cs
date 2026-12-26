using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BirdsStillSing
{
    /// <summary>6. Three hundred applications. The answers fill the cage, and the only way out is to stay on top of them.</summary>
    public class Ch6Sea : Chapter
    {
        struct Sheet
        {
            public float x, y, z, a, tx, tz, f;
        }

        class Plane
        {
            public Transform m;
            public Vector3 p;
            public float t, d, a, c, y, r, h, v, w;
            public Hud.Tag name;
        }

        class Drop
        {
            public Vector3 p;
        }

        const int N = 1420;
        readonly Sheet[] p = new Sheet[N];
        CrowdMesh paper;
        Transform floor;
        Mesh plane;
        readonly Material[] planeM = new Material[5];
        readonly List<Plane> fly = new List<Plane>();
        Drop above;
        float lv = -2.3f, lvT = -2.3f, by = Cage.Perch + .53f, bv, under, op, load, held, turn = 1, rest;
        int sent, back, flaps, answers, fresh, shown = -1;
        float days;
        bool flood, top;
        Hud.Stat st, dy;
        RectTransform list;
        Image listBack;
        CanvasGroup listG;
        readonly List<Text> jobs = new List<Text>();
        int job;
        RectTransform cover;
        CanvasGroup coverG;
        /// <summary>True while the paper rises and the player has to stay above it.</summary>
        public bool Flood => flood && !top;
        public float Under => under;
        public bool Out => top;

        public override void Build()
        {
            S.Sky("#1a2430", "#5c6a74", "#27323c");
            S.Amb("#9fb0bd", "#59636e", .82f);
            S.Sun(-.45f, .70f, .42f, "#ffe9cf", 1.35f, .9f);
            S.Fog("#5f6e79", 11, 34, .96f);
            S.bloom = .7f;
            S.vig = .6f;
            S.shSize = 8;
            S.drift = .09f;
            S.lamp[0].Set(0, 1.6f, 1.4f, 5, "#ffc46a", .45f);
            // one sheet of paper, many times
            var sh = new Geo().Plane(.92f, 1.26f, "#f6f3ec", M.At(0, 0, 0, -M.PI / 2), 0, 3, 4, (x, y) => M.Sin(x * 2.4f) * .045f + y * y * .05f);
            for (int i = 0; i < 7; i++)
                sh.Plane(i == 0 ? .36f : .62f - i % 3 * .09f, i == 0 ? .055f : .024f, i == 0 ? "#5b6672" : "#a9b1b8", M.At(i == 0 ? -.14f : -(i % 3) * .045f, .052f, -.44f + i * .115f + (i > 0 ? .05f : 0), -M.PI / 2));
            Mesh sm = sh.Build("sheet");
            S.Keep(sm);
            paper = S.Crowd(sm, S.Mat("#ffffff", .1f, 10, twoSided: true), N);
            var r = new Rng(17);
            for (int i = 0; i < N; i++)
            {
                bool near = i < 420, mid = i < 720;
                var q = new Sheet();
                q.x = near ? r.R(-5.5f, 5.5f) : mid ? r.R(-7, 7) : r.R(-17, 17);
                q.z = near ? r.R(-4, 5) : mid ? r.R(4.5f, 11.5f) : r.R(-22, 5);
                q.y = r.R(-.16f, .12f);
                q.a = r.R(0, 6.28f);
                q.tx = r.R(-.34f, .34f);
                q.tz = r.R(-.34f, .34f);
                p[i] = q;
                float c = r.R(.80f, 1.02f);
                paper.Tint(i, M.V(c, c * .995f, c * r.R(.95f, 1)));
            }

            floor = S.Mesh(R, new Geo().Plane(80, 60, "#c9ced0", M.At(0, 0, 0, -M.PI / 2)), S.Mat(twoSided: true), false, "paper below");
            CageAndBird(null, -.9f);
            bird.fade = bird.fadeT = .85f;
            cage.TakeApart(true);
            days = G.content.Num("daysLeft");
            S.Cut(.8f, 2.6f, 12.4f, .55f, 1.35f, 0, 32);
            plane = new Geo().Slab(new[] { -.5f, 0, .55f, .02f, -.5f, .34f }, .02f, "#ffffff", Matrix4x4.identity).Slab(new[] { -.5f, 0, .55f, -.02f, -.5f, -.34f }, .02f, "#e6e9ea", Matrix4x4.identity).Build("paper plane");
            S.Keep(plane);
            // the letters are the only gold out here, one shade for each note
            for (int i = 0; i < 5; i++)
            {
                string c = "#" + ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.white, M.Ui(Canary.Note[i]), G.content.Num("planeGold")));
                planeM[i] = S.Mat(c, glow: 0, twoSided: true);
                planeM[i].SetVector("_Tint", M.Rgb(c, 1.22f));
            }

            cover = ui.Extra("paper over the eyes");
            coverG = cover.gameObject.AddComponent<CanvasGroup>();
            coverG.alpha = 0;
            Hud.Put(ui.Img(cover, null, M.Ui("#f1eee7")).rectTransform, 0, 0, S.w * 1.1f, S.h * 1.1f);
            for (int i = 0; i < 17; i++)
            {
                var l = ui.Img(cover, null, M.Ui("#dedad0")).rectTransform;
                l.localEulerAngles = new Vector3(0, 0, -8);
                Hud.Put(l, -S.w * .05f, S.h * (-.16f + i * .078f), S.w * 1.25f, 2.4f * ui.u);
            }

            st = ui.AddStat(S.w * .04f, S.h * .05f);
            dy = ui.AddStat(S.w * .04f, S.h * .21f);
            list = ui.Extra("what the letters are for");
            listG = list.gameObject.AddComponent<CanvasGroup>();
            listBack = ui.Plate(list, Hud.Veil(.42f), 8);
            au.Music(G.content.Music("sea"));
        }

        string JobName(int i)
        {
            var all = G.content.List("jobs");
            return G.content.Pick(all[Mathf.Min(all.Count - 1, i)]);
        }

        /// <summary>What the letters are for: from what you came here to do, down to anything at all. m: how many of them. This throw's jobs are bright, older ones fade.</summary>
        void Job(int m)
        {
            float h = 27 * ui.u * ui.cap;
            string s = JobName(job++);
            fresh++;
            jobs.Add(ui.Txt(list, m > 1 ? s + "<color=#ffffff90>  ×" + m + "</color>" : s, ui.hei, 18 * ui.cap, M.Ui("#eef2f4"), TextAnchor.MiddleLeft));
            while (jobs.Count > 11 - ui.cap * 2.6f)
            {
                UnityEngine.Object.Destroy(jobs[0].gameObject);
                jobs.RemoveAt(0);
            }

            float w = 0;
            for (int i = 0; i < jobs.Count; i++)
            {
                var t = jobs[i];
                w = Mathf.Max(w, t.preferredWidth);
                Hud.Put(t.rectTransform, 12 * ui.u, 7 * ui.u + i * h, 400 * ui.u, h);
                var g = t.GetComponent<CanvasGroup>();
                if (!g)
                    g = t.gameObject.AddComponent<CanvasGroup>();
                int old = jobs.Count - fresh - i;
                g.alpha = old <= 0 ? 1 : Mathf.Max(.12f, .5f - old * .08f);
            }

            float H = jobs.Count * h + 14 * ui.u;
            Hud.Put(list, S.w * .04f - 12 * ui.u, S.w < S.h ? S.h * .93f - H : S.h * .37f, w + 26 * ui.u, H);
            Hud.Put(listBack.rectTransform, 0, 0, w + 26 * ui.u, H);
        }

        void Numbers()
        {
            int k = sent * 1000000 + back * 1000 + Mathf.CeilToInt(days);
            if (k == shown)
                return;
            shown = k;
            st.Set(ui.T("a_sent") + " / " + ui.T("a_back"), sent + " <color=#ffffff73>/ " + back + "</color>");   // 已投 / 回复
            string s = Mathf.Max(0, Mathf.CeilToInt(days)) + " " + ui.T("a_day");   // 天
            dy.Set(ui.T("a_days"), days < 30 ? "<color=#ff8a66>" + s + "</color>" : s);   // 还能合法待业
        }

        float Surface(float x, float z, float t)
        {
            return lv + (M.Noise2(x * .45f + t * .22f, z * .45f - t * .1f) - .5f) * .55f + M.Sin(x * .6f + t * .7f) * .06f;
        }

        /// <summary>One of the sheets near the cage is thrown up.</summary>
        void Stir(float f, float reach = 99)
        {
            int i = (int)(M.Rnd() * 420);
            if (p[i].f <= 0 && Mathf.Abs(p[i].x) < reach)
                p[i].f = f;
        }

        protected override void Each(float dt, float t)
        {
            lv = M.Lerp(lv, lvT, Mathf.Min(1, dt * 2.2f));
            floor.localPosition = M.V(0, lv - .30f, 0);
            for (int i = 0; i < N; i++)
            {
                Sheet q = p[i];
                float y = Surface(q.x, q.z, t) + q.y;
                if (q.f <= 0)
                {
                    paper.Set(i, M.At(q.x, y, q.z, q.tx, q.a, q.tz));
                    continue;
                }

                q.f -= dt * 1.1f;
                p[i].f = q.f;
                float k = Mathf.Max(0, q.f), k1 = Mathf.Min(1, k);
                paper.Set(i, M.At(q.x + M.Sin(t * 1.7f + i) * .5f * k1, y + k * 3.2f, q.z, q.tx + M.Sin(t * 3 + i) * .7f * k1, q.a + k * 2, q.tz + M.Cos(t * 2.3f + i) * .7f * k1));
            }

            for (int i = fly.Count - 1; i >= 0; i--)
            {
                Plane f = fly[i];
                f.t += dt;
                float k = f.t / f.d;
                Vector3 q = Way(f, Mathf.Min(1, k)), z = Way(f, Mathf.Min(1, k) + .02f) - q;
                if (k >= 1)
                {
                    UnityEngine.Object.Destroy(f.m.gameObject);
                    f.name?.Off();
                    fly.RemoveAt(i);
                    if (f.v > 0)
                        au.Play("plop", .5f * f.v, .85f + M.Rnd() * .3f, M.Clamp(q.x / 9, -1, 1) * .6f);
                    for (int j = 0; j < (f.v > 0 ? 5 : 2); j++)
                        fx.AddSpark(q.x, lv + .2f, q.z, (M.Rnd() - .5f) * 1.4f, 1.2f, M.Rnd() - .5f, .05f, "#ffe2b0", .8f, .7f, 3);
                    continue;
                }

                f.m.localPosition = q;
                f.p = q + M.V(0, .46f, 0);
                f.m.localRotation = M.XYZ(0, -Mathf.Atan2(z.z, z.x), 0) * M.XYZ(0, 0, Mathf.Atan2(z.y, M.Hypot(z.x, z.z))) * M.XYZ(M.Sin(f.t * 5 + f.w) * .55f, 0, 0);
                if (f.name != null)
                    f.name.a = Mathf.Min(1, Mathf.Min(k * 12, (1 - k) * 5));
            }

            if (rest > 0)
            {
                rest -= dt;
                if (rest <= 0)
                    Face(.9f);
            }

            if (flood)
                Swim(dt, t);
            if (!top)
            {
                float h = Mathf.Max(0, lv + .6f);
                S.pos.y = 2.6f + h * 1.05f;
                S.look.y = 1.35f + h * .42f;
            }

            Numbers();
            op = M.Lerp(op, under, Mathf.Min(1, dt * 5));
            coverG.alpha = op * .93f;
            cover.anchoredPosition = new Vector2(-S.w * .05f + M.Sin(t * 5) * 6, S.h * .05f + M.Cos(t * 4) * 8);
            au.Muffle(op);
        }

        void Swim(float dt, float t)
        {
            float s = Surface(0, 0, t), deep = s + .1f - by, k = top ? 0 : load * G.content.Num("floodWeight");
            bv -= (deep > 0 ? 1.6f + 6.5f * k : 7.5f) * dt;
            bv *= Mathf.Exp(-(deep > 0 ? 2.6f : .6f) * dt);
            float sink = -(.4f + 1.5f * k);
            if (deep < 0 && by <= s + .30f && bv < sink)
                bv = sink;
            by += bv * dt;
            float lo = top ? s + .56f : Cage.Perch + .53f, hi = Cage.High + .28f + (top ? 9 : 0);
            if (by < lo)
            {
                by = lo;
                bv = Mathf.Max(0, bv);
            }

            if (by > hi)
            {
                by = hi;
                bv = Mathf.Min(0, bv);
            }

            held = inp.ActHeld || inp.hold ? held + dt : 0;
            bool again = false;
            if (held > .27f)
            {
                held = .001f;
                again = true;
            }

            if (inp.Took("act") || inp.Took("click") || again)
            {
                flaps++;
                bv = Mathf.Min(3.4f, Mathf.Max(bv, 0) + G.content.Num("floodPush") * 3.6f * (1 - .30f * k));
                bird.Flap(1.2f);
                op *= .72f;
                au.Play("flap", 1, .9f + M.Rnd() * .25f);
                if (deep > -.3f)
                {
                    au.Play("paper" + (1 + (int)(M.Rnd() * 4)), .8f);
                    for (int i = 0; i < 4; i++)
                        Stir(.5f + M.Rnd() * .4f, 2.5f);
                }
            }

            bird.root.localPosition = M.V(0, by, 0);
            bird.pitch = M.Lerp(bird.pitch, M.Clamp(bv * .12f, -.3f, .35f), .2f);
            under = top ? 0 : M.SS(.25f, .95f, deep);
        }

        /// <summary>The way of a paper plane, k from 0 to 1: outwards on a slight curve, fast at first, then it floats down like a petal.</summary>
        Vector3 Way(Plane f, float k)
        {
            float a = f.a + f.c * k, k1 = Mathf.Min(1, k), r = M.Lerp(Cage.Rad + .12f, f.r, 1 - Mathf.Pow(1 - k1, 1.6f));
            return M.V(Mathf.Cos(a) * r, M.Lerp(f.y, lv, k) + M.Sin(k1 * M.PI) * f.h, Mathf.Sin(a) * r);
        }

        // Angles go round the cage: 0 is right, a quarter turn is towards us, a half turn is left
        void Face(float a)
        {
            bird.yawT = -a - M.PI * 2 * Mathf.Round((-a - bird.yaw) / (M.PI * 2));
        }

        /// <summary>Towards the pointer, or else every time another way.</summary>
        float Aim(int n, bool click)
        {
            if (click)
            {
                Vector3 c = S.Project(M.V(0, 1.7f, 0));
                float x = (inp.pointer.x - c.x) / S.w, y = (inp.pointer.y - c.y) / S.h;
                if (M.Hypot(x, y) > .1f)
                    return Mathf.Atan2(y * 1.4f, x);
            }

            return n == 0 ? -.35f : n == 1 ? -2.2f : n == 2 ? -1.2f : n * 2.4f;
        }

        void Letter(float a, int i, float v, string name)
        {
            float near = Mathf.Max(0, Mathf.Sin(a)), q = M.Rnd();
            var f = new Plane { a = a, c = turn * (.15f + M.Rnd() * .5f), y = 1.5f + q * 1.3f, r = (4.2f + M.Rnd() * 7.5f) * (1 - .5f * near), h = 1.1f + q * 2.6f * (1 - .4f * near), d = 1.2f + q * .7f, v = v, w = M.Rnd() * 6 };
            if (name != null)
            {
                f.d *= 1.35f;
                f.r = Mathf.Max(f.r, 7);
                f.h = Mathf.Max(f.h, 2);
            }

            f.p = Way(f, 0);
            f.m = S.Mesh(R, plane, planeM[i % 5], true, "application");
            f.m.localPosition = f.p;
            if (name != null)
                f.name = ui.AddTag(name, () => f.p, "job", 0);
            fly.Add(f);
        }

        void Rustle(float v)
        {
            au.Play("paper" + (1 + (int)(M.Rnd() * 4)), v);
        }

        /// <summary>k letters for e jobs. One goes one way. Many go all ways: the bird turns on the spot and throws them like petals.</summary>
        IEnumerator Scatter(int k, int e, int n, bool click)
        {
            float a0 = Aim(n, click);
            rest = 0;
            fresh = 0;
            if (k < 4)
            {
                Face(a0);
                bird.Hop(.1f);
                bird.Flap(.6f);
                Rustle(.7f);
                au.Play("bar" + (n % 5 + 1), .2f);
                Letter(a0, n, 1, JobName(job));
                Job(1);
                rest = 1.1f;
                yield break;
            }

            int c = Mathf.Min(26, k);
            float T = .28f + c * .012f, all = M.PI * 2, d = turn = -turn;
            Func<int, float> at = i => a0 + d * all * i / c;
            Func<int, int> many = i => k / e + (i < k % e ? 1 : 0);
            // a few names fly along, where they can be read: to the right and away from us, not over the numbers on the left. All of them stand in the list
            var see = new List<int>();
            var name = new Dictionary<int, string>();
            for (int i = 0; i < c; i++)
                if (Mathf.Sin(at(i)) < .2f && Mathf.Cos(at(i)) > -.55f)
                    see.Add(i);
            int few = Mathf.Min(4, Mathf.Min(e, see.Count));
            for (int i = 0; i < few; i++)
                name[see[(int)((i + .5f) * see.Count / few)]] = JobName(job + (int)((i + .5f) * e / few));
            bird.Flap(1.4f);
            bird.Hop(.26f);
            cage.Kick(d * .04f);
            for (int i = 0; i < Mathf.Min(34, k * .4f); i++)
                Stir(.3f + M.Rnd() * .8f);
            float y0 = bird.yaw, y1 = -a0 + all * Mathf.Round((y0 + a0) / all), t = 0;
            int j = 0, s = 0;
            while (t < T)
            {
                t += G.dt;
                float g = Mathf.Min(1, t / T);
                bird.yaw = bird.yawT = M.Lerp(y0, y1, Mathf.Min(1, t / .1f)) - d * all * g;
                for (; s < c && s <= g * c; s++)
                {
                    bool loud = s % 4 == 0;
                    if (loud)
                        Rustle(s > 0 ? .3f : .7f);
                    int m = s * 5 / c;
                    if (s == 0 || m != (s - 1) * 5 / c)
                        au.Play("bar" + (d > 0 ? m + 1 : 5 - m), .18f, 1, Mathf.Cos(at(s)) * .5f);
                    while (j < e && j * c <= s * e)
                        Job(many(j++));
                    name.TryGetValue(s, out string w);
                    Letter(at(s) + (M.Rnd() - .5f) * .5f, s, loud ? s > 0 ? .4f : 1 : 0, w);
                }

                yield return null;
            }

            while (j < e)
                Job(many(j++));
            rest = .35f;
        }

        /// <summary>An answer comes down. They come in the order of the list, one above the other, so that they never cover each other.</summary>
        void Slip(float x = float.NaN, float v = 1.25f, int sheets = 2, int n = 1)
        {
            const float z = 2.2f;
            int i = answers++;
            back += n;
            float unit = S.Project(M.V(0, 1, z)).y - S.Project(M.V(0, 2, z)).y;
            above = new Drop { p = M.V(float.IsNaN(x) ? M.Lerp(G.content.lang == 1 ? -.3f : -1.6f, 6.2f, i * 37 % 100 / 100f) : x, Mathf.Max(5.6f, (above == null ? 0 : above.p.y) + 50 * ui.u * ui.cap / unit), z) };
            Go(Fall(i, above, v));
            for (int k = 0; k < sheets; k++)
                Stir(1.2f + M.Rnd());
        }

        IEnumerator Fall(int i, Drop q, float v)
        {
            float t = 0;
            var e = ui.AddTag(G.content.Line("slips", i), () => q.p, "note");
            float lean = M.Clamp(1100 * ui.u / e.box.sizeDelta.x, 1.6f, 5);
            while (q.p.y > lv + .1f && t < 9)
            {
                t += G.dt;
                q.p.y -= v * G.dt;
                q.p.x += M.Sin(t * 2.2f + i) * .5f * G.dt;
                e.turn = -M.Sin(t * 1.8f + i) * lean;
                yield return null;
            }

            float a = 1;
            au.Play("paper" + (1 + i % 4), .35f);
            while (a > 0)
            {
                a -= G.dt * 2;
                e.a = Mathf.Max(0, a);
                yield return null;
            }

            e.Off();
        }

        public override IEnumerator Run()
        {
            yield return .6f;
            yield return ui.Say("a1");   // 该找工作了。
            int n = 0;
            int[] plan = { 1, 1, 1, 4, 9, 18, 34, 52, 80, 100 }, more = { 3, 8, 14, 21, 28, 35, 43 };
            // the jobs are shared out among the ten times, however many there are
            int all = G.content.List("jobs").Count;
            Func<int, int> till = q => q < 3 ? q + 1 : 3 + Mathf.RoundToInt((all - 3) * more[q - 3] / 43f);
            while (n < plan.Length)
            {
                // the hint is there exactly as long as the key does something
                G.free = true;
                busy = null;
                ui.Hint(n < 3 ? "a2" : "a2b", true);   // 空格：投一份 / 空格：撒出去
                bool click = false;
                while (!(inp.Took("act") || (click = inp.Took("click")) || inp.Took("enter")))
                    yield return null;
                ui.Hint(null);
                busy = "s_send";
                int k = plan[n];
                sent += k;
                days -= n < 3 ? 1 : 3 + n * .8f;
                yield return Scatter(k, Mathf.Max(0, till(n) - job), n, click);
                n++;
                if (n == 1)
                    yield return 2.2f;
                else if (n == 2)
                {
                    yield return 1.7f;
                    G.free = false;
                    busy = null;
                    yield return ui.Say("a3");   // 石头扔进海里，至少还有个响。
                }
                else if (n == 3)
                {
                    yield return .9f;
                    Slip(1.2f);
                    lvT = -1.7f;
                    yield return 2.4f;
                }
                else if (n == 4)
                {
                    busy = null;
                    yield return Sponsor();
                }
                else
                {
                    lvT = M.Lerp(-1.6f, -.25f, (n - 4) / 6f);
                    int m = Mathf.Min(5, n - 2);
                    for (int i = 0; i < m; i++)
                    {
                        Slip(n: Mathf.Max(1, Mathf.RoundToInt(k * .7f / m)));
                        yield return .16f;
                    }

                    au.bpm = 92 + n * 7;
                    au.Layer("rush", n * .016f);
                }
            }

            ui.Hint(null);
            G.free = true;
            yield return 2.2f;
            busy = null;
            Ease(.8f, k =>
            {
                if (listG)
                    listG.alpha = 1 - k;
            });
            flood = true;
            au.Layer("rush", .22f);
            ui.Hint("a4", true);   // 空格：扑腾！
            float T = G.content.Num("floodSeconds"), roof = Cage.High + .35f, l0 = lvT, t = 0, s = 0;
            flaps = 0;
            while (t < T)
            {
                t += G.dt;
                float k = t / T;
                load = k;
                lvT = M.Lerp(l0, roof, Mathf.Pow(k, 1.15f) * G.content.Num("seaRise"));
                days = Mathf.Max(1, days - G.dt * days / (T - t + 1.5f) * 1.1f);
                back = Mathf.Min(299, back + (M.Rnd() < G.dt * 5 ? 1 : 0));
                s -= G.dt;
                if (s <= 0)
                {
                    s = M.Lerp(.9f, .22f, k);
                    Slip(v: M.Lerp(1.4f, 2.6f, k), sheets: 5, n: 0);
                }

                au.bpm = M.Lerp(150, 205, k);
                S.shake = Mathf.Max(S.shake, k * .16f);
                ui.Hint("a4", k < .25f || k > .8f || under > .5f);   // 空格：扑腾！
                yield return null;
            }

            // the paper is under the roof now. It waits for you
            ui.Hint("a4", true);   // 空格：扑腾！
            flaps = 0;
            lvT = roof + .1f;
            while (flaps < 6)
                yield return null;
            ui.Hint(null);
            days = 0;
            au.Music(null);
            top = true;
            au.Play("latch", 1);
            S.shake = .7f;
            under = 0;
            Ease(.7f, k => cage.Open(k), k => 1 - (1 - k) * (1 - k));
            bv = 5.2f;
            bird.Flap(1.4f);
            back = 300;
            for (int i = 0; i < 60; i++)
                Stir(1 + M.Rnd() * 1.6f);
            yield return .2f;
            S.Sky("#0b1220", "#22344c", "#141d2a");
            S.stars = .8f;
            S.To(.5f, 6.3f, 12.5f, .2f, 3.35f, 0, 32, 1.1f);
            S.Fog("#24364d", 11, 34, .96f);
            S.Amb("#5b708f", "#2b3648", .9f);
            S.Sun(-.45f, .70f, .42f, "#cfe0ff", .8f, .9f);
            S.lamp[0].Set(0, 4.2f, 1.4f, 6, "#ffc46a", .8f);
            G.free = false;
            yield return 2.2f;
            bird.pitch = 0;
            yield return .6f;
            yield return ui.Say("a5");   // 门没锁。
            bird.LookAt(0, -.6f);
            yield return ui.Say("a6");   // 一直都没锁。
            yield return .6f;
        }

        /// <summary>The one question. "No" is not an answer.</summary>
        IEnumerator Sponsor()
        {
            G.free = false;
            yield return .5f;
            yield return ui.Talk(() => M.V(3.6f, 3.6f, 0), "a_q", "m", null, .2f, keep: true);   // 您现在或将来是否需要签证担保？
            var e = ui.kept;
            Action<string> write = s =>
            {
                s = ui.Even(s, ui.hei, 20 * ui.cap, ui.BubbleMax);
                ui.SetBubble(e, s, s.Length);
            }

            ;
            while (true)
            {
                yield return ui.Choose(new[] { ui.T("a_yes"), ui.T("a_no") }, i => new Vector2(62 + i * 12, 56));   // 是 / 否
                if (ui.chosen == 0)
                    break;
                au.Play("no", .8f);
                write(ui.T("a_true"));   // 请如实填写。
                yield return 1.1f;
                write(ui.T("a_q"));   // 您现在或将来是否需要签证担保？
            }

            yield return .15f;
            au.Play("stamp", .9f);
            write(G.content.Line("slips", 0) + " " + ui.T("a_fast"));   // 用时 0.4 秒
            S.shake = .3f;
            bird.shy = .8f;
            yield return 2.0f;
            e.Off();
            bird.shy = 0;
            back++;
            G.free = true;
        }
    }
}
