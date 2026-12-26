using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>10. Home. Three birds on the window ledge, and a place between them. Whatever you answer, they put their wings round you.</summary>
    public class Ch10Back : Chapter
    {
        const float Ledge = -.05f, Z = -3.42f, Out = M.PI / 2, Here = .52f, PotX = 1.36f, PotZ = -1.18f;
        // from far away over the roofs to the place on the ledge
        static readonly Vector3[] Way = { M.V(-12, 7.4f, -40), M.V(-7, 6.0f, -30), M.V(2.6f, 5.0f, -19), M.V(2.4f, 3.1f, -11), M.V(.7f, 1.7f, -6.2f), M.V(Here, .48f, Z) };
        static readonly Vector3[] Steam = { M.V(PotX, .42f, PotZ), M.V(-1.38f, .16f, -1.00f), M.V(-.72f, .16f, -.58f), M.V(.02f, .16f, -.44f), M.V(.62f, .16f, -.86f) };
        readonly List<Transform> cloth = new List<Transform>();
        Canary gran, mum, dad;
        Transform lid, ph;
        Material scr;
        Fx.Halo halo;
        float u, v, idle, steam, day, warm, puffs = .5f, glow = .55f;
        bool up = true, dark;
        int count;
        /// <summary>How far the way home is flown, 0 to 1.</summary>
        public float Flown => u;

        static Vector3 At(float x)
        {
            int n = Way.Length - 1;
            float q = M.Clamp(x) * n;
            int i = Mathf.Min(n - 1, Mathf.FloorToInt(q));
            float t = q - i;
            Vector3 a = Way[Mathf.Max(0, i - 1)], b = Way[i], c = Way[i + 1], d = Way[Mathf.Min(n, i + 2)];
            return .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * (t * t) + (3 * b - a - 3 * c + d) * (t * t * t));
        }

        Canary Sit(float x, float s, string tint, float fade)
        {
            var b = Add(new Canary(S, R, s, Out, tint));
            b.fade = b.fadeT = fade;
            b.root.localPosition = M.V(x, Ledge + .53f * s, Z);
            return b;
        }

        public override void Build()
        {
            Ch1Home.Balcony(S, R, fx, cloth, 0, true);
            S.shAt = M.V(0, .5f, -2);
            S.shSize = 6.5f;
            S.drift = .08f;
            S.bloom = .85f;
            gran = Sit(-1.66f, .92f, "#f4ece4", .62f);
            mum = Sit(-.56f, 1.0f, "#fff0dc", .20f);
            dad = Sit(1.66f, 1.12f, "#dcb486", .22f);
            Phone.Glasses(S, mum);
            Material wool = S.Mat(rim: "#ffe7c0", rimK: .25f);
            S.Mesh(dad.head, new Geo().Ball(.272f, .168f, .252f, "#46586e", M.At(-.045f, .362f, 0, 0, 0, .06f), 0, 24, 14).Ball(.175f, .028f, .185f, "#3a4a5e", M.At(.215f, .300f, 0, 0, 0, -.16f), 0, 18, 8).Ball(.03f, .02f, .03f, "#3a4a5e", M.At(-.055f, .532f, 0)), wool, true, "flat cap");
            S.Mesh(gran.head, new Geo().Ball(.115f, .105f, .115f, "#cfc8bf", M.At(-.135f, .385f, 0)).Ring(.085f, .018f, 18, 6, "#b5483e", M.At(-.105f, .335f, 0, 0, 0, .55f)), wool, true, "bun");
            S.Mesh(gran.tilt, new Geo().Ring(.318f, .074f, 36, 10, "#b8493f", M.At(.085f, .125f, 0, 0, 0, -.36f, 1.27f, 1, .92f)).Ring(.345f, .017f, 36, 6, "#f0cfa4", M.At(.095f, .165f, 0, 0, 0, -.36f, 1.27f, 1, .92f)), wool, true, "scarf");
            // dinner for four
            var g = new Geo();
            foreach (Vector2 p in new[] { new Vector2(-1.38f, -1.00f), new Vector2(-.72f, -.58f), new Vector2(.02f, -.44f), new Vector2(.62f, -.86f) })
            {
                g.Lathe(Geo.Soft(new[] { .01f, 0, .12f, 0, .13f, .03f, .24f, .15f, .275f, .25f, .265f, .262f, .235f, .20f, .01f, .16f }, 3), 30, "#f4f1e8", M.At(p.x, -.10f, p.y));
                g.Ring(.262f, .010f, 30, 5, "#3f74ad", M.At(p.x, .122f, p.y));
                g.Ball(.225f, .105f, .225f, "#fffaf0", M.At(p.x, .105f, p.y), 0, 20, 8);
            }

            g.Lathe(Geo.Soft(new[] { .01f, 0, .36f, 0, .43f, .05f, .45f, .30f, .44f, .36f }, 3), 34, "#5d6d7c", M.At(PotX, -.10f, PotZ)).Ring(.445f, .022f, 34, 6, "#7f909f", M.At(PotX, .26f, PotZ));
            for (int k = -1; k <= 1; k += 2)
                g.Tube(new[] { M.V(PotX + k * .44f, .20f, PotZ), M.V(PotX + k * .58f, .22f, PotZ), M.V(PotX + k * .58f, .12f, PotZ), M.V(PotX + k * .45f, .10f, PotZ) }, .024f, 6, "#39434d", Matrix4x4.identity);
            S.Mesh(R, g, S.Mat("#ffffff", .6f, 40), true, "bowls and pot");
            lid = S.Node(R, PotX, .27f, PotZ, "lid");
            S.Mesh(lid, new Geo().Lathe(Geo.Soft(new[] { .44f, 0, .43f, .035f, .26f, .095f, .06f, .12f, .05f, .17f, .085f, .20f, .01f, .215f }, 3), 34, "#74879a", Matrix4x4.identity), S.Mat("#ffffff", .8f, 50), true, "lid");
            // in my place there is a phone
            ph = S.Node(R, Here, Ledge, -3.18f, "phone");
            ph.localRotation = M.XYZ(-.16f, 0, 0);
            S.Mesh(ph, new Geo().Box(.46f, .84f, .055f, "#15191f", M.At(0, .42f, 0), .02f), S.Mat("#ffffff", 1.2f, 60), true, "case");
            scr = S.Mat(glow: 1);
            S.Mesh(ph, new Geo().Plane(.40f, .76f, "#ffdfa6", M.At(0, .42f, .031f), 1), scr, false, "screen");
            S.Mesh(ph, new Geo().Ball(.075f, .075f, .02f, "#ff9f33", M.At(0, .47f, .034f), 1).Ball(.05f, .05f, .02f, "#ff9f33", M.At(.055f, .545f, .034f), 1), scr, false, "me");
            bird = Add(new Canary(S, R, 1, -Out));
            bird.fade = bird.fadeT = .12f;
            bird.fly = 1;
            bird.root.localPosition = At(0);
            halo = fx.AddHalo(0, 0, 0, 1.3f, "#ffc65a", .7f);
            ring = 16;
            S.Cut(.2f, 1.75f, 5.7f, .05f, 1.42f, Z, 33);
            au.Music(null);
        }

        // 0 just before the sun, 1 full morning
        void Dawn(float k)
        {
            Func<string, string, Vector3> m = (a, b) => Vector3.Lerp(M.Rgb(a), M.Rgb(b), k);
            S.SkyV(m("#33476f", "#f7b877"), m("#eca27a", "#ffd79c"), m("#8f6058", "#f0b07c"));
            S.glowDir = M.V(.05f, M.Lerp(-.035f, .115f, k), -1);
            S.glowCol = M.Rgb("#ffb465", .25f + 1.35f * k);
            S.sharp = 1.3f;
            S.SunV(.10f, M.Lerp(.20f, .42f, k), -.80f, m("#ff8a4e", "#ffd090") * M.Lerp(.55f, 2.7f, k), .9f);
            float q = M.Lerp(.80f, 1.0f, k);
            S.skyLight = m("#6d7396", "#c9ad99") * q;
            S.groundLight = m("#4d4040", "#9a6a48") * q;
            S.fogCol = m("#b98078", "#ffd4a0");
            S.fogRange = M.V(12, M.Lerp(52, 62, k), .92f);
            S.lamp[0].Set(1.2f, 3.4f, 4.6f, 15, "#ffdcb0", M.Lerp(.85f, .95f, k));
            S.lamp[3].Set(0, .9f, -.6f, 3.6f, "#ffb878", .42f);
        }

        public override void OnNote(int i)
        {
            if (!canSing)
                return;
            idle = 0;
            count++;
            Vector3 p = bird.root.localPosition;
            float k = M.SS(-40, -5, p.z);
            bird.Sing(i);
            bird.Flap(1.1f);
            au.Note("bird", i, M.Lerp(.42f, .85f, k), M.Clamp(p.x / 14, -1, 1));
            au.Play("flap", .25f + .4f * k);
            fx.Pulse(p, Canary.Note[i], 1.5f, 15, 13, .6f);
            Puff(p, i, 6);
            v = Mathf.Min(.17f, v + .11f);
            if (count == 1)
                Go(ui.Talk(() => Stage.W(mum.root, 0, 1.0f, 0), "y4", "mum", () => mum.Sing(1, .12f), noskip: true));   // 听。
            foreach (var q in new[] { mum, dad, gran })
                if (M.Rnd() < .3f + .7f * u)
                    q.Hop(.03f + .09f * u);
        }

        protected override void Each(float dt, float t)
        {
            Ch1Home.Swing(cloth, t);
            Dawn(day);
            if (canSing && inp.Took("act"))
                OnNote(NextOwn());
            if (up)
            {
                v *= Mathf.Exp(-1.35f * dt);
                u = Mathf.Min(1, u + (v + (canSing ? .006f : 0)) * dt);
                Vector3 a = At(u), d = At(u + .01f) - a;
                a.y += M.Sin(t * 2.1f) * .12f * (1 - u);
                bird.root.localPosition = a;
                if (d.sqrMagnitude > 1e-7f)
                    bird.yawT = Mathf.Atan2(-d.z, d.x);
                bird.flapA = Mathf.Max(bird.flapA, .45f);
                bird.pitch = M.Clamp(d.y / Mathf.Max(.001f, d.magnitude), -.5f, .5f) * .5f;
            }

            Vector3 p = bird.root.localPosition;
            float far = M.SS(-6, -30, p.z);
            halo.p = M.V(p.x, p.y + .1f, p.z + .2f);
            halo.s = M.Lerp(.95f, 2.0f, far);
            halo.k = M.Lerp(.07f, .9f, far);
            S.lamp[2].Set(p.x, p.y + .4f, p.z + .9f, 5, "#ffb95a", .5f + .12f * warm);
            scr.SetVector("_Tint", new Vector4(glow, glow, glow, 1));
            S.lamp[1].Set(Here, .55f, -2.5f, 3.2f, "#ffd08a", glow * .55f);
            glow = Mathf.Max(dark ? 0 : .55f, glow - dt * 1.6f);
            steam -= dt;
            if (steam < 0)
            {
                steam = .16f;
                Vector3 q = Steam[(int)(M.Rnd() * Steam.Length)];
                fx.AddSpark(q.x + (M.Rnd() - .5f) * .2f, q.y, q.z, (M.Rnd() - .5f) * .06f, .30f + M.Rnd() * .16f, 0, .20f, "#ffeeda", .11f * (.6f + puffs), 2.6f, 0, .25f, .10f, grow: 1.7f, shape: 3 + M.Rnd() * .98f);
            }
        }

        // the phone falls over
        void Tip(float k)
        {
            ph.localRotation = M.XYZ(M.Lerp(-.16f, 1.48f, k), 0, 0);
            ph.localPosition = M.V(Here, Ledge + .03f * k, M.Lerp(-3.18f, -2.98f, k));
        }

        Canary Who(string by)
        {
            return by == "dad" ? dad : by == "gran" ? gran : mum;
        }

        IEnumerator Says(string by, string key, bool raw = false)
        {
            Canary b = Who(by);
            return ui.Talk(() => Stage.W(b.root, 0, .98f, 0), key, "mum", () => b.Sing(2, .12f), raw: raw, rate: b == dad ? .82f : b == gran ? 1.2f : 1);
        }

        // a sentence stands there; it comes from below. The letters shake, as if they wanted to fall. They stay
        IEnumerator Stand(Hud.Loose o, float below)
        {
            G.Heard('b', o.plain);
            o.box.anchoredPosition = new Vector2(0, -below);
            Ease(.45f, k =>
            {
                if (o.box)
                {
                    o.cloud.alpha = k;
                    o.box.anchoredPosition = new Vector2(0, -below * (1 - k));
                }
            });
            yield return .5f;
            float t = 0;
            while (t < 1.25f)
            {
                t += G.dt;
                float k = M.Sin(Mathf.Min(1, t / 1.25f) * M.PI) * 1.9f * ui.u;
                for (int i = 0; i < o.all.Count; i++)
                    o.Put(o.all[i], (M.Rnd() - .5f) * k, Mathf.Max(0, M.Sin(t * 9 + i * 1.9f)) * k * 1.6f, (M.Rnd() - .5f) * .05f * k / ui.u);
                if (M.Rnd() < G.dt * 9)
                    au.Play("tick", .22f, .7f + M.Rnd() * .5f);
                yield return null;
            }

            foreach (var q in o.all)
                o.Put(q);
            ui.Shine(o);
            au.Play("yes", .55f);
        }

        IEnumerator Rise(Hud.Loose o)
        {
            float a = 1;
            while (a > 0 && o.box)
            {
                a -= G.dt / 1.1f;
                o.cloud.alpha = M.Clamp(1 - (1 - a) * 2.2f);
                foreach (var q in o.all)
                {
                    o.See(q, a);
                    o.Put(q, 0, -(1 - a) * 26 * ui.u);
                }

                yield return null;
            }

            if (o.box)
                UnityEngine.Object.Destroy(o.box.gameObject);
        }

        // the five notes mum taught you, once from everybody
        IEnumerator Home()
        {
            yield return .8f;
            foreach (var w in new[] { (voice: "mum", b: mum, pan: -.2f), (voice: "reed", b: dad, pan: .25f), (voice: "bird", b: bird, pan: 0f) })
                foreach (int n in G.content.Song("home"))
                {
                    w.b.Sing(n - 1, .3f);
                    au.Note(w.voice, n - 1, w.voice == "reed" ? .34f : .5f, w.pan);
                    fx.Pulse(w.b.Mouth(), "#ffb868", .7f, 9, 7, .4f);
                    yield return .46f;
                }
        }

        public override IEnumerator Run()
        {
            // what I sang is still in the phone
            int[] song = Own;
            yield return .8f;
            for (int i = 0; i < Mathf.Min(5, song.Length); i++)
            {
                au.Note("bird", song[i] - 1, .26f, .1f);
                glow = 1.25f;
                fx.Pulse(Stage.W(ph, 0, .5f, .1f), "#ffd08a", .5f, 4, 5, .3f);
                mum.nod = .12f;
                yield return .44f;
            }

            au.Note("mum", song[Mathf.Min(4, song.Length - 1)] - 1, .55f, -.15f);
            mum.Sing(2, .4f);
            yield return .9f;
            yield return ui.Say("y1");   // 家里的窗户，一直开着。
            yield return ui.Say("y2");   // 我的位置上，立着一部手机。
            au.Music(G.content.Music("back"));
            au.All(.45f);
            ui.Hint("y3", true);   // 空格 / 1–5：唱着飞回去
            canSing = G.free = true;
            int hum = 0;
            while (u < .985f)
            {
                idle += G.dt;
                if (idle > 5)
                {
                    idle = 2.2f;
                    int n = song[hum++ % song.Length] - 1;
                    au.Note("mum", n, .6f, -.1f);
                    mum.Sing(n, .5f);
                    fx.Pulse(mum.Mouth(), "#ff9f6a", .9f, 12, 9, .5f);
                }

                if (count > 2)
                    ui.Hint(null);
                au.All(.45f + .55f * u);
                yield return null;
            }

            // the place was mine
            ui.Hint(null);
            canSing = G.free = up = false;
            Vector3 p0 = bird.root.localPosition;
            Ease(.28f, k => bird.root.localPosition = Vector3.Lerp(p0, M.V(Here, Ledge + .53f, Z), k));
            bird.fly = 0;
            bird.pitch = 0;
            bird.yawT = -Out;
            yield return .22f;
            bird.Hop(.12f);
            S.shake = .3f;
            au.Play("hop", .9f);
            dark = true;
            Ease(.4f, Tip, k => k * k);
            yield return .38f;
            au.Play("clink", .5f, .8f);
            bird.fadeT = 0;
            fx.Burst(M.V(Here, .4f, Z + .3f), 14, "#ffd98a", 1, 1.3f);
            S.To(.20f, 1.05f, 2.5f, .05f, .74f, Z, 31, 1.3f);
            mum.yawT = -.40f;
            dad.yawT = M.PI + .42f;
            gran.yawT = -.34f;
            Canary[] all = { mum, dad, gran };
            for (int i = 0; i < 3; i++)
            {
                all[i].Hop(.10f + i * .02f);
                yield return .10f;
            }

            bird.yawT = M.PI + .55f;
            yield return .9f;
            yield return Says("mum", "m2");   // 吃了吗？
            yield return ui.Choose(new[] { ui.T("y5") }, i => new Vector2(50, 76));   // 还没。
            bird.Sing(2, .25f);
            yield return ui.Talk(() => Stage.W(bird.root, 0, 1.02f, 0), "y5", "b", null, .6f);   // 还没。
            gran.LookAt(.1f, 0);
            yield return Says("gran", "y6");   // 瘦了。
            bird.yawT = -.5f;
            puffs = 2.4f;
            au.Play("clink", .45f, .62f);
            Ease(.3f, k =>
            {
                lid.localPosition = M.V(PotX, .27f + M.Sin(k * M.PI) * .09f, PotZ);
                lid.localRotation = M.XYZ(0, 0, M.Sin(k * M.PI) * .10f);
            });
            yield return Says("dad", "y7");   // 饭在锅里，一直热着。
            puffs = 1;
            yield return .5f;
            // the question nobody asked on the phone
            au.All(.35f);
            yield return Says("dad", "y8");   // 往后，怎么打算？
            mum.LookAt(-.2f, 0);
            bird.LookAt(0, -.35f);
            yield return .6f;
            var ways = new List<string>();
            for (int i = 0; i < G.content.List("ways").Count; i++)
                ways.Add(G.content.Pick(G.content.Way(i)["t"]));
            yield return ui.Choose(ways, i => new Vector2(50, 63 + i * 9.5f));
            var way = G.content.Way(ui.chosen);
            Rect z = ui.last;
            bird.LookAt(0, .1f);
            bird.Sing(3, .3f);
            float w = Mathf.Min(S.w - 20, z.width + 80 * ui.u);
            float y = Mathf.Min(z.y, S.h * .63f - 24 * ui.u);
            var said = ui.Loosen(ways[ui.chosen], Mathf.Clamp(z.x + z.width / 2 - w / 2, 10, S.w - w - 10), y - 6 * ui.u, w, M.Ui("#fff0cf"));
            yield return Stand(said, z.y - y);
            yield return .5f;
            yield return ui.Say("y9");   // 这一次，一个字也没有掉。
            Go(Rise(said));
            string by = (string)way["by"];
            bird.yawT = by == "dad" ? -.5f : M.PI + .55f;
            mum.LookAt(0, 0);
            yield return .2f;
            yield return Says(by, G.content.Pick(way["r"]), true);
            yield return .4f;
            // lean in
            yield return Press("y10");   // 空格：靠过去
            au.All(1);
            au.Layer("mum", .20f);
            au.Layer("dad", .14f);
            au.Layer("all", .08f);
            foreach (var b in new[] { mum, dad, gran, bird })
            {
                b.yawT = Out;
                b.LookAt(0, 0);
            }

            float[] from = { mum.root.localPosition.x, dad.root.localPosition.x, gran.root.localPosition.x }, to = { Here - .84f, Here + .90f, Here - 1.70f };
            Ease(1.3f, k =>
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 p = all[i].root.localPosition;
                    all[i].root.localPosition = M.V(M.Lerp(from[i], to[i], k), p.y, p.z);
                }
            });
            yield return .55f;
            mum.armL = 1;
            dad.armR = 1;
            gran.armL = .9f;
            Ease(1.6f, k =>
            {
                mum.roll = .17f * k;
                dad.roll = -.17f * k;
                gran.roll = .15f * k;
                bird.roll = -.05f * k;
                warm = k;
            });
            S.To(.42f, 1.30f, 2.7f, .42f, .98f, Z, 31, .9f);
            mum.yawT = Out - .10f;
            dad.yawT = Out + .10f;
            yield return .5f;
            au.Play("yes", .4f);
            fx.Pulse(M.V(Here, .6f, Z + .5f), "#ffc27a", 1.5f, 20, 7, .7f);
            Ease(9, k => day = k);
            Go(Home());
            yield return 4.2f;
            yield return ui.Say("y11");   // 家这边，天已经亮了。
            S.To(.35f, 2.05f, 6.9f, .30f, 2.02f, Z, 34, .30f);
            yield return 1.6f;
            // whatever you choose
            over = true;
            yield return ui.Last(ui.T("y12"), ui.T("y13"), 38, 8.5f);   // 无论你的选择是什么， / 你的家人永远会接受你，拥抱你，爱着你。
            yield return ui.Last(ui.T("title"), null, 130, 4.2f, true);
            // a line for the next bird
            var lines = new List<string>();
            foreach (var q in G.content.List("leave"))
                lines.Add(G.content.Pick(q));
            yield return ui.Ask(ui.T("e13"), lines);   // 给后面的鸟留一句
            G.Finish(this.n);
            au.Play("spark");
            G.save.left = ui.chosen;
            G.save.runs++;
            G.Store();
            yield return ui.Big(lines[G.save.left], ui.T("e14"), 31, 3.0f);   // 留好了。它会在井下等着。
            yield return ui.Finale(song, (G.save.sung > 0 ? G.save.sung : 467) + 3);
            if (ui.chosen == 1)
                G.Goto(1);
            else
                G.Title();
        }
    }
}
