using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>9. There is nothing out there for the light to fall on. Sing anyway.</summary>
    public class Ch9Dawn : Chapter
    {
        class Far
        {
            public Fx.Halo h;
            public float d, k, w, ph;
            public int n;
            public bool on;
        }

        Cave cave;
        Material land;
        Vector2 p = new Vector2(-3, .5f), pT = new Vector2(2.4f, .9f);
        Fx.Halo halo;
        readonly List<Sleeper> mates = new List<Sleeper>();
        Parrot par;
        float parX, room, sun = .12f, lit, spread;
        readonly List<Far> far = new List<Far>();
        readonly List<float> waves = new List<float>();
        Phone phone;
        int count, join;
        /// <summary>How many of the lights out there are on.</summary>
        public int LightsOn => far.FindAll(f => f.on).Count;

        public override void Build()
        {
            var r = new Rng(77);
            S.Sky("#020205", "#050509", "#020203");
            S.Amb("#121019", "#0a080b", 1);
            S.Fog("#020203", 60, 200, 1);
            S.bloom = 1.1f;
            S.vig = .5f;
            S.drift = .12f;
            ring = 40;
            cave = Add(new Cave(S, new float[0][], new[] { new[] { 37f, 1, 40, 46 } }, -30, -30, 9, 30));
            cave.Build(R, true);
            Material seen = S.SetMat(cave: cave);
            S.Set(R, "cliff", seen, false);
            // the land behind is there the whole time. It takes a little light to see it
            S.Set(R, "ridges", land = S.SetMat(), false);
            bird = Add(new Canary(S, R, .84f, -.32f));
            bird.fly = 1;
            bird.fade = bird.fadeT = .12f;
            halo = fx.AddHalo(0, 0, 0, 2.2f, "#ffb648", .18f);
            float[] at = { -2.4f, 1.6f, 5.4f, -7.6f, 9.2f, -11.4f, 13.2f, -15.4f, 17.4f };
            string[] tint = { "#c9f08a", "#f2c6a0", "#8fd8ff", "#ffb0c0", "#fff0a0", "#a0ffd0", "#ffc08a", "#c0b4ff", "#ff9a8a" };
            int n = Mathf.Clamp(G.save.woke + 2, 3, 9);
            for (int i = 0; i < n; i++)
            {
                float x = cave.Edge(at[i]) + 1.0f;
                cave.Ledge(R, x - .3f, at[i], 3.0f);
                S.Set(S.Node(R, x, at[i] - .02f, 0, "nest"), "nest", seen, false);
                var o = Add(new Sleeper(this, S, fx, ui, x, at[i], tint[i], -.35f));
                o.on = true;
                o.k = 1;
                mates.Add(o);
            }

            par = Add(new Parrot(S, R, 1, .95f));
            par.pow = par.powT = 1.1f;
            parX = cave.Edge(-4.9f) + 1.1f;
            cave.Ledge(R, parX - .3f, -5.0f, 3.0f);
            par.root.localPosition = M.V(parX, -4.5f, .1f);
            par.yaw = par.yawT = -.45f;
            string[] col = { "#ffc65a", "#ffb04a", "#ffd98a", "#ffe9b8", "#ff9a5a", "#c9f0a0", "#a8e4ff" };
            for (int i = 0; i < 460; i++)
            {
                float z = -Mathf.Pow(r.F(), .7f) * 85 + 6, w = 26 - z * .75f, x = r.R(-1, 1) * w + 8, y = r.R(-1, 1) * w * .56f + 2;
                if (z > -14 && x < 10)
                    continue;
                string c = col[Mathf.Min(6, Mathf.FloorToInt(Mathf.Pow(r.F(), 1.7f) * 7))];
                var h = fx.AddHalo(x, y, z, r.R(.35f, .75f) * (1 - z * .012f), c, .55f);
                h.k = 0;
                far.Add(new Far { h = h, d = M.Hypot(x - 14, y - 3, z * .7f), ph = r.R(0, 9), n = r.I(5) });
            }

            far.Sort((a, b) => a.d.CompareTo(b.d));
            phone = new Phone(S, R, 8.4f, -1.2f, -1.5f);
            Add(phone.mum);
            phone.root.localRotation = M.XYZ(0, -.34f, 0);
            phone.root.localScale = Vector3.one * 1.12f;
            phone.glass.gameObject.SetActive(false);
            phone.root.gameObject.SetActive(false);
            S.Cut(1.6f, .9f, 17, 1.4f, .1f, 0, 40);
            au.Music(null);
        }

        public override void OnNote(int i)
        {
            if (!canSing)
                return;
            Vector3 q = bird.Mouth();
            count++;
            bird.Sing(i);
            ui.Twang(i);
            au.Note("bird", i, .85f);
            Puff(q, i, 6);
            fx.Pulse(q, Canary.Note[i], 1.6f, 34, 15, .55f);
            cave.Remember(q.x, q.y, 0, 12, .5f);
            waves.Add(0);
            string[] v = { "reed", "mar", "kal" };
            for (int k = 0; k < Mathf.Min(join, mates.Count); k++)
            {
                int j = k;
                var m = mates[k];
                After(.10f + k * .045f, () =>
                {
                    m.b.Sing(i, .3f);
                    m.glim = 1;
                    m.b.Hop(.06f);
                    if (j % 3 == 0)
                        au.Note(v[j / 3 % 3], (i + (j > 0 ? 2 : 0)) % 5, .5f, -.4f, j > 5 ? 1 : 0);
                });
            }
        }

        protected override void Each(float dt, float t)
        {
            if (canSing && inp.Acted())
                OnNote(NextOwn());
            p.x = M.Damp(p.x, pT.x, 1.1f, dt);
            p.y = M.Damp(p.y, pT.y + M.Sin(t * 1.3f) * .16f, 2.0f, dt);
            bird.root.localPosition = M.V(p.x, p.y, 0);
            bird.flapA = Mathf.Max(bird.flapA, .35f);
            halo.p = M.V(p.x, p.y + .2f, .2f);
            S.lamp[0].Set(p.x, p.y + .5f, 2.2f, 7, "#ffb95a", .75f);
            // the first grey over the mountains: enough to see where one is, not yet a morning
            float l = room, g0 = .16f + .84f * M.SS(.15f, 1.05f, sun) + .12f * M.SS(0, 300, lit);
            S.SkyTone(M.V(.0008f + .0012f * g0, .0008f + .0016f * g0, .0018f + .0050f * g0), M.V(.0016f + .0150f * g0 * g0, .0016f + .0120f * g0 * g0, .0032f + .0290f * g0));
            land.SetVector("_Tint", Vector3.one * (.5f + 2.6f * g0));
            phone.root.gameObject.SetActive(l > .02f);
            phone.walls.SetFloat("_Glow", l * sun * 2.4f);
            Vector3 w = Stage.W(phone.root, 0, 2.7f, .3f), q = Stage.W(phone.root, .1f, 3.0f, -.7f);
            S.lamp[1].Set(w.x, w.y, w.z + 1, 6 + sun * 14, "#ffbf70", l * (.15f + sun * 1.9f));
            S.lamp[2].Set(q.x, q.y, q.z, 4.2f, "#ffe2b0", l * (.35f + sun * 1.3f));
            S.lamp[3].Set(parX + .3f, -4.0f, 1.4f, 5.5f, "#a8ffe8", par.pow * .5f);
            for (int i = 0; i < 2; i++)
                S.lamp[4 + i].Set(mates[i].x, mates[i].y + .4f, 1.6f, 7, mates[i].tint, .5f);
            for (int i = waves.Count - 1; i >= 0; i--)
            {
                waves[i] += dt * 26;
                if (waves[i] >= 110)
                    waves.RemoveAt(i);
            }

            foreach (var f in far)
            {
                f.k = M.Damp(f.k, f.on ? 1 : 0, 1.4f, dt);
                if (f.k < .004f)
                {
                    f.h.k = 0;
                    continue;
                }

                float g = 0;
                foreach (float a in waves)
                {
                    float d = Mathf.Abs(f.d + 6 - a);
                    if (d < 5)
                        g = Mathf.Max(g, 1 - d / 5);
                }

                f.w = Mathf.Max(M.Damp(f.w, 0, 2.4f, dt), g);
                f.h.k = f.k * (.50f + .20f * M.Sin(t * 1.4f + f.ph) + f.w * 2.2f);
            }

            if (spread > 0)
            {
                lit = Mathf.Min(far.Count, lit + dt * spread);
                string[] v = { "reed", "kal", "bird" };
                for (int i = 0; i < lit && i < far.Count; i++)
                {
                    var f = far[i];
                    if (f.on)
                        continue;
                    f.on = true;
                    f.w = 1;
                    if (i % 7 == 0)
                        au.Note(v[i % 3], f.n, .16f, M.Clamp(f.h.p.x / 40, -1, 1), i % 2);
                }
            }
        }

        public override IEnumerator Run()
        {
            Canary mum = phone.mum;
            Func<Vector3> mp = () => Stage.W(phone.root, 0, 4.25f, 0), bp = () => Stage.W(bird.root, .1f, 1.05f, 0);
            Func<string, IEnumerator> says = k => ui.Talk(mp, k, "mum", () => mum.Sing(2, .12f));
            yield return 1.6f;
            ui.Lyre(true, .57f);
            ui.Hint("e1", true);   // 空格 / 1–5：唱
            canSing = true;
            G.free = true;
            while (count < 3)
                yield return null;
            ui.Hint(null);
            busy = "s_play";
            yield return .6f;
            yield return ui.Say("e2");   // 唱出去了，什么也没照到。
            busy = null;
            join = 1;
            int c = count;
            ui.Hint("e1", true);   // 空格 / 1–5：唱
            while (count < c + 1)
                yield return null;
            ui.Hint(null);
            busy = "s_play";
            yield return ui.Say("e3", .8f);   // 再唱。
            busy = null;
            ui.Hint("e1");   // 空格 / 1–5：唱
            c = count;
            int need = Mathf.Max(6, Own.Length);
            while (count < c + need)
            {
                join = Mathf.Min(mates.Count, 1 + Mathf.CeilToInt((count - c) / (float)need * mates.Count));
                yield return null;
            }

            ui.Hint(null);
            busy = "s_play";
            yield return .8f;
            busy = null;
            canSing = false;
            G.free = false;
            ui.Lyre(false);
            yield return .6f;
            par.Hop();
            yield return ui.Talk(() => Stage.W(par.root, 0, .95f, 0), "e4", "m", par.Talk);   // 电量不足。没关系，我记住了。
            par.powT = 0;
            yield return 3.0f;
            // tomorrow is calling
            S.To(4.4f, 1.4f, 16.5f, 4.5f, 1.1f, 0, 40, .7f);
            room = .03f;
            au.Play("buzz", .8f, 1, .4f);
            Ease(1.8f, k => room = Mathf.Max(.03f, k * .6f));
            bird.LookAt(-.1f, .1f);
            yield return 1.6f;
            au.Play("buzz", .8f, 1, .4f);
            ui.Hint("m_ans", true);   // 空格：接
            waiting = true;
            while (!ui.Skip())
                yield return null;
            waiting = false;
            ui.Hint(null);
            au.Play("ding", .5f);
            Ease(.8f, k => room = .6f + k * .4f);
            yield return .7f;
            yield return says("e5");   // 你那边几点了？
            yield return ui.Choose(new[] { ui.T("e6") }, i => new Vector2(30, 70));   // 天还没亮。
            yield return ui.Talk(bp, "e6", "b", null, .9f);   // 天还没亮。
            yield return .5f;
            Ease(4.5f, k => sun = .12f + k * .95f);
            yield return 1.0f;
            yield return says("e7");   // 我这边亮了。
            yield return says("e8");   // 刚亮的。
            bird.fadeT = 0;
            yield return .5f;
            mum.nod = .8f;
            yield return says("e9");   // 刚才那首我听见了。挺好的。
            yield return says("e10");   // 真的。
            yield return 1.0f;
            // somebody answers
            au.Music(G.content.Music("dawn"));
            au.All(.15f);
            int[] song = Own;
            foreach (int n in song)
            {
                lit = Mathf.Min(4, lit + .5f);
                for (int i = 0; i < lit; i++)
                {
                    far[i].on = true;
                    far[i].w = 1;
                }

                au.Note("reed", n - 1, .55f, .6f);
                yield return .42f;
            }

            yield return .5f;
            au.All(1);
            spread = 9;
            S.To(6, 4, 30, 8, 3.2f, 0, 42, .28f);
            pT = new Vector2(2.5f, 2.6f);
            yield return 2.4f;
            canSing = true;
            G.free = true;
            ui.Lyre(true, .57f);
            join = 9;
            ui.Hint("e1", true);   // 空格 / 1–5：唱
            c = count;
            float t = 0;
            while (t < 26 && (count < c + 9 || t < 9))
            {
                t += G.dt;
                spread = 14 + t * 6 + (count - c) * 8;
                if (count > c + 1)
                    ui.Hint(null);
                yield return null;
            }

            ui.Hint(null);
            ui.Lyre(false);
            spread = 90;
            S.To(9, 7, 46, 10, 5, -10, 44, .22f);
            yield return 1.2f;
            canSing = false;
            G.free = false;
            over = true;
            Ease(3, k => room = 1 - k);
            yield return 1.4f;
            var F = G.content.List("facts");
            Func<int, string> fact = i => G.content.Pick(F[i]);
            yield return ui.Big(ui.T("e11"), null, 46, 3.0f);   // 天还没亮。
            yield return ui.Big(ui.T("e12"), null, 31, 4.0f);   // 鸟都是在天亮之前开始唱的。
            yield return ui.Big(fact(0), fact(1), 31, 7.0f);
            yield return ui.Big(fact(2), fact(3), 31, 7.5f);
            G.save.sung = mates.Count + 1 + far.Count;
        }
    }
}
