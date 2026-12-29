using System.Collections;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>2. The first flight, sitting down.</summary>
    public class Ch2Flight : Chapter
    {
        struct Cloud
        {
            public float x, y, z, s;
        }

        readonly Cloud[] cl = new Cloud[90];
        CrowdMesh cm;
        readonly Goose[] geese = new Goose[7];
        float gx = -16, lookIn, hour;
        bool canFlap;
        int flaps, told;
        float lampT;
        Hud.Tag tag;
        public bool CanFlap => canFlap;

        public override void Build()
        {
            S.bloom = .7f;
            S.vig = .6f;
            S.shSize = 7;
            S.drift = .07f;
            Matrix4x4 I = Matrix4x4.identity;
            var g = new Geo();
            for (int k = -2; k <= 2; k++)
                g.Hole(3.5f, 7, .98f, 1.38f, "#cfd6da", M.At(-.35f + k * 3.5f, 2.15f, -2.7f), .5f, "#eef2f4");
            g.Box(20, .5f, 1.4f, "#aeb9c0", M.At(0, 6.0f, -2.4f), .1f);
            g.Box(20, 1.2f, .5f, "#8d9aa4", M.At(0, -1.7f, -2.7f), .1f);
            g.Box(24, .2f, 12, "#4d5966", M.At(0, -3.1f, 1), .02f);
            const string C = "#2f4a66", C2 = "#3b5c7d";
            g.Box(.95f, 6.2f, 3.3f, C, M.At(-3.15f, 1.6f, 0, 0, 0, .13f), .30f);
            g.Box(1.05f, 1.6f, 2.2f, C2, M.At(-3.55f, 4.2f, 0, 0, 0, .13f), .35f);
            g.Box(5.6f, .95f, 3.5f, C, M.At(-.15f, -.62f, 0), .30f);
            g.Box(4.2f, .35f, .42f, "#aab4bb", M.At(-.2f, 1.0f, -1.95f), .12f);
            g.Box(.9f, 6.2f, 3.3f, C, M.At(4.75f, 1.6f, 0, 0, 0, .10f), .30f);
            g.Box(.10f, 1.3f, 2.3f, C2, M.At(4.26f, .5f, 0, 0, 0, .10f), .04f);
            g.Box(.05f, .9f, .62f, "#f4ead2", M.At(4.20f, 1.0f, .3f, 0, 0, .08f), .02f);
            g.Box(.06f, .25f, .62f, "#d5533c", M.At(4.185f, 1.2f, .3f, 0, 0, .08f), .02f);
            g.Box(.12f, .1f, 2.2f, "#c3ccd2", M.At(4.28f, 2.35f, 0, 0, 0, .10f), .04f);
            g.Lathe(new[] { 1.545f, .70f, 1.60f, .70f, 1.61f, .72f, 1.61f, .94f, 1.60f, .96f, 1.545f, .96f }, 60, "#22303f", I);
            g.Box(.62f, .40f, .10f, "#dfe6ea", M.At(-.18f, .83f, 1.60f), .05f);
            g.Box(.30f, .22f, .06f, "#d5533c", M.At(-.18f, .83f, 1.67f), .03f);
            g.Box(2.0f, .24f, .06f, "#22303f", M.At(-2.2f, .45f, 1.1f, 0, .6f, .42f), .02f);
            g.Box(1.6f, .24f, .06f, "#22303f", M.At(1.9f, .42f, 1.15f, 0, -.6f, -.42f), .02f);
            S.Mesh(R, g, S.Mat("#ffffff", .25f, 20), true, "cabin");
            CageAndBird(null, -1.15f);
            var r = new Rng(9);
            var ball = new Geo().Ball(1, .62f, .8f, "#ffffff", I, 0, 14, 10).Build("cloud");
            S.Keep(ball);
            cm = S.Crowd(ball, S.Mat(), 90);
            for (int i = 0; i < 90; i++)
            {
                int b = i / 9;
                float x = (b - 5) * 9 + r.R(-3.2f, 3.2f), y = -4.5f + r.R(-1, 1.1f) + i % 3 * .5f, z = -14 - r.R(0, 22), s = r.R(1.4f, 3.6f);
                cl[i] = new Cloud { x = x, y = y, z = z, s = s };
            }

            Material gm = S.Mat(rim: "#fff0d8", rimK: .4f);
            for (int i = 0; i < 7; i++)
            {
                geese[i] = Add(new Goose(S, R, gm, i * 1.3f));
                geese[i].root.localScale = Vector3.one * .85f;
                geese[i].root.localPosition = M.V(-40, 0, -9);
            }

            Day(0);
            S.Cut(.6f, 2.35f, 10.6f, .45f, 1.72f, 0, 31);
            au.Music(G.content.Music("fly"));
            soft = true;
        }

        // there are rules on board. Twice the sign lights up, then they give up
        protected override void Noticed(int i)
        {
            if (lampT > 0 || told > 1)
                return;
            lampT = 5;
            au.Play("ding", .5f);
            Go(ui.Notice(told++ > 0 ? "f_no2" : "f_no"));   // 请勿鸣叫 / 说的就是你
            Ease(1.4f, k => bird.shy = .7f * (1 - k));
        }

        // 0 noon, .5 night over the ocean, 1 morning
        static readonly string[, ] K = {{"#3f8fd6", "#bfe2f5", "#eaf6fb", "#fff0d0", "#8fa6b8"}, {"#5b3f7a", "#ff9d6a", "#ffcf9a", "#ff9a5c", "#8a6f7c"}, {"#070d1f", "#182a4a", "#0c1428", "#8fb0e0", "#33425c"}, {"#2f5f9a", "#ffc9a0", "#f7dcc0", "#ffc58a", "#8f8c98"} };
        static readonly float[] Ks = { 2.6f, 2.0f, .35f, 2.2f };

        void Day(float h)
        {
            float x = M.Clamp(h) * 3;
            int i = Mathf.Min(2, Mathf.FloorToInt(x));
            float f = M.SS(0, 1, x - i);
            System.Func<int, Vector3> m = c => Vector3.Lerp(M.Rgb(K[i, c]), M.Rgb(K[i + 1, c]), f);
            S.SkyV(m(0), m(1), m(2));
            S.stars = M.SS(.55f, .66f, h) * (1 - M.SS(.78f, .92f, h));
            float k = M.Lerp(Ks[i], Ks[i + 1], f);
            S.SunV(-.35f, M.Lerp(.55f, .35f, h), -.62f, m(3) * (k * 1.15f), .92f);
            Vector3 a = m(4);
            S.skyLight = a * .95f;
            S.groundLight = M.V(a.x * .55f, a.y * .52f, a.z * .55f) * .95f;
            S.fogCol = m(1);
            S.fogRange = M.V(14, 60, .75f);
            S.lamp[0].Set(1.5f, 4.6f, 5, 13, "#fff0d8", M.Lerp(.55f, .85f, S.stars));
        }

        protected override void Each(float dt, float t)
        {
            for (int i = 0; i < 90; i++)
            {
                cl[i].x -= dt * (2.2f + (36 + cl[i].z) * .05f);
                if (cl[i].x < -46)
                    cl[i].x += 90;
                cm.Set(i, M.At(cl[i].x, cl[i].y, cl[i].z, 0, 0, 0, cl[i].s));
            }

            Day(hour);
            lampT -= dt;
            if (tag != null)
                tag.a = ui.Announcing && (ui.cap > 1 || S.w < S.h) ? 0 : 1;
            for (int k = 0; k < 7; k++)
            {
                int sd = k % 2 == 1 ? 1 : -1, r = (k + 1) / 2;
                float x = gx - r * 2.1f, y = 2.5f + r * .55f * sd * .7f + M.Sin(t * .8f + k) * .1f, z = -8.5f - r * .8f * sd;
                if (k == 0)
                {
                    x = M.Lerp(x, 2.25f, lookIn);
                    y = M.Lerp(y, 2.0f, lookIn) + M.Sin(t * 1.3f) * .06f;
                    z = M.Lerp(z, -4.6f, lookIn);
                    geese[0].root.localScale = Vector3.one * (.85f + lookIn * .1f);
                }

                geese[k].root.localPosition = M.V(x, y, z);
            }

            if (canFlap && inp.Acted())
            {
                flaps++;
                bird.Flap(1.3f);
                bird.Hop(.62f);
                au.Play("flap", 1);
                cage.Kick((M.Rnd() - .5f) * .16f, .05f);
                After(.17f, () =>
                {
                    au.Play("clang", .35f, 1.3f);
                    au.Note("bar", (int)(M.Rnd() * 5), .4f);
                    S.shake = .25f;
                    for (int i = 0; i < 3; i++)
                        fx.AddSpark(0, 2.1f, .3f, M.Rnd() - .5f, .3f, .4f, .05f, "#ffd98a", .8f, 1.8f, .8f, 1, .8f);
                });
            }
        }

        static string Clock(float m)
        {
            m = (m % 1440 + 1440) % 1440;
            return ((int)m / 60).ToString("00") + ":" + ((int)m % 60).ToString("00");
        }

        public override IEnumerator Run()
        {
            yield return .7f;
            if (G.save.tips && G.content.Num("hum") > 0)
                ui.Hint("hum");   // 1–5：无聊就哼两声
            yield return ui.Pa("fa1");   // 女士们、先生们，欢迎乘坐候鸟航空 16 次航班，前往美国加利福尼亚。
            yield return ui.Pa("fa2");   // 请收起小桌板，系好安全带，并确认您的笼门已经锁好。
            ui.PaOff();
            ui.Hint(null);
            bird.LookAt(.4f, .5f);
            yield return .4f;
            tag = ui.AddTag(ui.T("ftag"), () => Stage.W(cage.root, -.95f, 3.05f, .95f), "price", 1, 1);   // 活体动物 · F-1 · 单程
            au.Play("clink", .5f);
            yield return .5f;
            bird.LookAt(0, 0);
            yield return ui.Say("f1");   // 我第一次飞，是坐在笼子里飞的。
            canFlap = G.free = true;
            ui.Hint("f2", true);   // 空格：扑腾
            float t = 0;
            while (flaps < 3 && t < 10)
            {
                t += G.dt;
                yield return null;
            }

            ui.Hint(null);
            // that was me
            S.shake = .5f;
            cage.Kick(.07f, .03f);
            yield return .25f;
            yield return ui.Pa("fa3");   // 我们遇到一点气流，请留在您的笼子里。
            ui.PaOff();
            yield return .3f;
            Ease(7, k => gx = M.Lerp(-16, 9, k), k => k);
            yield return 3.0f;
            bird.LookAt(-.5f, .4f);
            bird.yawT = .5f;
            Ease(1.5f, k => lookIn = k);
            yield return 1.7f;
            G.free = false;
            yield return ui.Talk(() => Stage.W(geese[0].root, 1.0f, .95f, 0), "f3");   // 你飞得挺高啊。
            yield return .7f;
            Ease(1.8f, k => lookIn = 1 - k);
            Ease(3.2f, k => gx = M.Lerp(9, 30, k), k => k * k);
            yield return 1.2f;
            bird.yawT = -1.15f;
            bird.LookAt(0, 0);
            // twelve hours, four of them backwards
            var H = ui.AddStat(S.w * .07f, S.h * .09f);
            var Q = ui.AddStat(S.w * .84f, S.h * .09f, TextAnchor.UpperRight);
            int tk = 0;
            Ease(9, k =>
            {
                hour = k;
                if (!H.box || !Q.box)
                    return;
                H.Set(ui.T("fhome"), Clock(720 + 720 * k));   // 家
                Q.Set(ui.T("fme"), Clock(720 - 240 * k));   // 我
                int n = Mathf.FloorToInt(k * 48);
                if (n != tk)
                {
                    tk = n;
                    au.Play("tick", .35f);
                }
            }

            , k => k);
            yield return 5.5f;
            yield return ui.Say("f6");   // 落地的时候，比起飞还早四个小时。
            yield return ui.Say("f4");   // 从那天起，家里永远比我早十六个小时。
            yield return ui.Say("f5");   // 我在今天。他们在明天。
            yield return .4f;
            canFlap = false;
            S.shake = .7f;
            au.Play("lift", .7f);
            cage.Kick(.12f, .06f);
            yield return 1.0f;
            UnityEngine.Object.Destroy(H.box.gameObject);
            UnityEngine.Object.Destroy(Q.box.gameObject);
            G.free = false;
            yield return ui.Pa("fa4");   // 欢迎来到加利福尼亚，当地时间早上八点。感谢您选择候鸟航空。
            yield return ui.Pa("fa5");   // 打开行李架时请小心，里面的东西可能在飞行中移了位。
            ui.PaOff();
            yield return .35f;
            yield return ui.Say("f7");   // 我也是。
            yield return .3f;
        }
    }
}
