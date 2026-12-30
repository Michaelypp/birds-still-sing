using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>5. The call home. Whatever you say, the letters fall off until only "I'm fine" is left. The same thing happens to her.</summary>
    public class Ch5Call : Chapter
    {
        Phone ph;
        Canary mum;
        float lit, litT, buzz, mint, dim, dimT, talkT, ear;
        bool falling, heavy;
        Transform wheel;
        Material water;
        Fx.Halo tower;
        readonly Fx.Halo[] airplane = new Fx.Halo[2], cars = new Fx.Halo[9];
        /// <summary>True while the player may sing anything he likes, for tests.</summary>
        public bool Recording => recording;

        public override void Build()
        {
            S.Sky("#0a1326", "#172440", "#0a0f1c");
            S.Amb("#3a5078", "#22243a", .95f);
            S.Sun(-.55f, .55f, -.55f, "#8fb0ee", 1.05f, .9f);
            S.Fog("#141f38", 18, 170, .92f);
            S.Clouds("#2c3d62", .55f, 1.1f, .48f, .35f, .0015f);
            S.bloom = .9f;
            S.vig = .62f;
            S.shSize = 7;
            S.drift = .08f;
            S.lamp[0].Set(1, 4.2f, 6.5f, 12, "#c9d8ff", .62f);
            S.Set(R, "dorm");
            // a town by the sea. A wheel turns there, a light looks for ships, cars go home
            S.Set(R, "bay", null, false);
            wheel = S.Node(R, 4.6f, .4f, -46, "wheel");
            S.Set(wheel, "bay_wheel", null, false);
            water = S.Beam(R, "bay_light");
            tower = fx.AddHalo(-21.5f, -.4f, -49.6f, 2.4f, "#fff0c0", 1.2f);
            airplane[0] = fx.AddHalo(0, 0, 0, .34f, "#ff5040", 1.6f);
            airplane[1] = fx.AddHalo(0, 0, 0, .26f, "#ffffff", 1.4f);
            for (int i = 0; i < cars.Length; i++)
                cars[i] = fx.AddHalo(0, 0, 0, .32f, i % 3 != 0 ? "#ff6a50" : "#ffe6b0", 1.1f);
            Transform coat = S.Node(R, 8.75f, 5.05f, -3.05f, "it came along");
            coat.localRotation = M.XYZ(0, 0, .03f);
            S.Set(coat, "jacket");
            CageAndBird(null, -.5f);
            bird.fade = bird.fadeT = .62f;
            ph = new Phone(S, R, 4.35f, -.08f, .55f);
            ph.root.localRotation = M.XYZ(0, -.38f, 0);
            mum = Add(ph.mum);
            S.Cut(1.7f, 2.35f, 13.2f, 1.75f, 1.72f, 0, 31);
            soft = true;
        }

        // over the phone she hears it a second later, and only the end of it. When the screen is dark something else is listening
        protected override void Noticed(int i)
        {
            if (litT > 0 || waiting)
                return;
            fx.Pulse(Stage.W(ph.root, 0, 2.4f, .2f), Parrot.Mint, .5f, 2.6f, 5, .3f);
            ear = .5f;
        }

        protected override float AnswerAfter => 1.05f;

        protected override IEnumerator Answer(int[] a)
        {
            if (litT == 0 || heavy)
                yield break;
            mum.nod = .6f;
            if (talkT > 0)
                yield break;
            int i = a[a.Length - 1];
            mum.Sing(i, .3f);
            au.Note("mum", i, .5f, .4f);
            fx.Pulse(mum.Mouth(), "#ffb27a", .5f, 5, 6, .35f);
        }

        protected override void Each(float dt, float t)
        {
            talkT -= dt;
            ear = Mathf.Max(0, ear - dt * .8f);
            lit = M.Lerp(lit, litT, Mathf.Min(1, dt * 4));
            Outside(t);
            float l = lit;
            ph.glass.gameObject.SetActive(l < .5f);
            ph.room.gameObject.SetActive(l >= .5f);
            dim = M.Lerp(dim, dimT, Mathf.Min(1, dt * 3));
            float d = 1 - .72f * dim;
            ph.walls.SetFloat("_Glow", l * 1.6f * d);
            Vector3 w = Stage.W(ph.root, 0, 2.6f, .2f), i = Stage.W(ph.root, .1f, 3.0f, -.7f);
            S.lamp[1].Set(w.x, w.y, w.z, 9, "#ffbf70", l * 1.7f * d);
            S.lamp[2].Set(i.x, i.y, i.z, 3.4f, "#ffe2b0", l * 1.5f * (.45f + .55f * d));
            S.lamp[3].Set(w.x, w.y - .4f, w.z + .2f, 9, Parrot.Mint, Mathf.Max(mint, ear) * 1.6f);
            if (buzz > 0)
            {
                buzz -= dt;
                ph.root.localRotation = M.XYZ(0, -.38f, M.Sin(t * 90) * .012f);
                ph.root.localPosition = M.V(4.35f + M.Sin(t * 77) * .012f, -.08f, .55f);
            }
            else
                ph.root.localRotation = M.XYZ(0, -.38f, 0);
        }

        void Outside(float t)
        {
            wheel.localRotation = M.XYZ(0, 0, t * .07f);
            water.SetFloat("_K", .8f + .2f * M.Sin(t * .9f));
            tower.k = Mathf.Pow(Mathf.Max(0, M.Sin(t * .8f)), 24) * 1.6f + .06f;
            float fl = t * .9f % 90, b = t % 1.3f;
            for (int i = 0; i < 2; i++)
                airplane[i].p = M.V(38 - fl * .95f + i * .5f, 13.5f + fl * .05f, -90);
            airplane[0].k = b > .65f && b < .75f ? 1 : .25f;
            airplane[1].k = b < .08f ? 1 : 0;
            for (int i = 0; i < cars.Length; i++)
            {
                float x = Mathf.Repeat(i * 17 + (i % 3 != 0 ? 2.6f : -2.2f) * t, 150) - 62;
                cars[i].p = M.V(x, -4.9f, -52.2f);
                cars[i].k = x > -13 && x < 9 ? 0 : 1;
            }
        }

        Vector3 MumPos()
        {
            return Stage.W(mum.root, 0, .88f, 0);
        }

        Vector3 BirdPos()
        {
            return Stage.W(bird.root, .1f, 1.0f, 0);
        }

        IEnumerator Says(string key, float hold = -1, bool raw = false)
        {
            return ui.Talk(MumPos, key, "mum", () =>
            {
                mum.Sing(2, .12f);
                talkT = .5f;
            }, hold, raw);
        }

        IEnumerator Me(string key, float hold = .5f, bool raw = false)
        {
            return ui.Talk(BirdPos, key, "b", null, hold, raw);
        }

        IEnumerator Reply(string key, int note = 2)
        {
            yield return ui.Choose(new[] { ui.T(key) }, i => new Vector2(34, 68));
            bird.Sing(note, .25f);
            yield return Me(key);
        }

        /// <summary>
        /// The letters let go one after the other; those in [ ] stay and move together. The sentence stands on a dark cloud, so that it can be read
        /// in front of anything, and long enough to be read (read: seconds for a letter). head: whose thought it is; then the cloud hangs over that head.
        /// </summary>
        IEnumerator Crumble(string src, float x0, float y0, float W, Color color, float read, Vector2? head = null)
        {
            var o = ui.Loosen(src, x0, y0, W, color, head);
            float u = ui.u, fs = o.fs, stay = ui.Stay(.9f + o.plain.Length * read, true), w0 = 0;
            bool zh = G.content.lang == 0;
            heavy = true;
            G.Heard('t', o.plain);
            Ease(.5f, v =>
            {
                if (o.cloud)
                    o.cloud.alpha = v;
            });
            while (w0 < stay)
            {
                w0 += G.dt;
                if (w0 > .5f && ui.Skip())
                    break;
                yield return null;
            }

            List<Hud.Letter> go = o.all.FindAll(q => !q.keep), K = o.all.FindAll(q => q.keep);
            var order = new List<int>();
            for (int i = 0; i < go.Count; i++)
                order.Add(i);
            order.Sort((a, b) =>
            {
                int d = a * 37 % 101 - b * 37 % 101;
                return d != 0 ? d : a - b;
            });
            falling = true;
            Go(Fall(o, go));
            int n = 0;
            float t = 0;
            while (n < order.Count || t < 2)
            {
                t += G.dt;
                while (n < order.Count && t > n * (1.5f / order.Count))
                {
                    var q = go[order[n++]];
                    q.on = true;
                    q.vx = (M.Rnd() - .5f) * 60 * u;
                    q.vy = -60 * u * M.Rnd();
                    q.va = (M.Rnd() - .5f) * 7;
                    if (n % 2 == 1)
                        au.Play("tick", .5f, .7f + M.Rnd() * .5f);
                }

                yield return null;
            }

            // what is left moves together
            float gap = zh ? 0 : .5f * u, w = zh ? 0 : fs * .22f, y = 0;
            foreach (var q in K)
            {
                w += q.w + gap;
                y += q.y / K.Count;
            }

            float x = x0 + W / 2 - w / 2;
            for (int i = 0; i < K.Count; i++)
            {
                var q = K[i];
                q.x1 = x;
                x += q.w + gap;
                if (!zh && i == 2)
                    x += fs * .22f;
                q.x0 = q.x;
                q.y0 = q.y;
                q.y1 = y;
                if (q.c == 'N')
                    q.t.text = "n";
            }

            float e = 0;
            while (e < 1)
            {
                e = Mathf.Min(1, e + G.dt / .55f);
                float f = e * e * (3 - 2 * e);
                foreach (var q in K)
                {
                    q.x = M.Lerp(q.x0, q.x1, f);
                    q.y = M.Lerp(q.y0, q.y1, f);
                    o.Put(q);
                }

                yield return null;
            }

            yield return .25f;
            heavy = false;
            Go(Fade(o));
        }

        IEnumerator Fall(Hud.Loose o, List<Hud.Letter> go)
        {
            float u = ui.u, fs = o.fs, H = S.h, dt;
            while (falling)
            {
                dt = G.dt;
                foreach (var q in go)
                    if (q.on)
                    {
                        q.vy += 1500 * u * dt;
                        q.x += q.vx * dt;
                        q.y += q.vy * dt;
                        q.a += q.va * dt;
                        if (q.y > H - fs * 1.35f && q.vy > 0)
                        {
                            q.y = H - fs * 1.35f;
                            q.vy *= -.28f;
                            q.vx *= .5f;
                            q.va *= .3f;
                        }

                        o.Put(q);
                    }

                yield return null;
            }
        }

        IEnumerator Fade(Hud.Loose o)
        {
            float a = 1;
            while (a > 0 && o.box)
            {
                a -= G.dt / 1.4f;
                if (o.cloud)
                    o.cloud.alpha = M.Clamp(1 - (1 - a) * 3);
                foreach (var q in o.all)
                    o.See(q, q.keep ? 1 - (1 - a) * 4 : a);
                yield return null;
            }

            falling = false;
            if (o.box)
                UnityEngine.Object.Destroy(o.box.gameObject);
        }

        /// <summary>Two honest sentences to choose from. Neither arrives.</summary>
        IEnumerator Tell(int i)
        {
            string a = G.content.Truth(i, 0), b = G.content.Truth(i, 1);
            Func<string, string> clean = q => q.Replace("[", "").Replace("]", "");
            ui.Hint("m17");   // 选一句，说出来
            yield return ui.Choose(new[] { clean(a), clean(b) }, k => new Vector2(34, 64 + k * 12.5f));
            string src = ui.chosen == 0 ? a : b;
            ui.Hint(null);
            Rect z = ui.last;
            bird.shy = .5f;
            bird.Sing(1, .25f);
            float w = Mathf.Min(S.w - 20, z.width + 120 * ui.u);
            yield return Crumble(src, Mathf.Clamp(z.x + z.width / 2 - w / 2, 10, S.w - w - 10), z.y + 4 * ui.u, w, Hud.Paper, G.content.lang == 0 ? .055f : .024f);
            bird.Sing(2, .3f);
            bird.shy = 0;
            yield return Me(G.content.Fine, .7f, true);
        }

        public override IEnumerator Run()
        {
            yield return .9f;
            var tag = ui.AddTag(ui.T("m_ring"), () => Stage.W(ph.root, 0, 2.4f, .1f), "sign");   // 妈妈 · 视频通话
            tag.text.color = M.Ui("#ffe0b0");
            ui.Hint("m_ans", true);   // 空格：接
            waiting = true;
            float t = 9;
            while (true)
            {
                t += G.dt;
                if (t > 1.7f)
                {
                    t = 0;
                    buzz = .55f;
                    au.Play("buzz", 1, 1, .4f);
                    lit = .40f;
                    bird.yawT = -.15f;
                    bird.LookAt(-.3f, .1f);
                }

                if (inp.Acted() || inp.Took("enter"))
                    break;
                yield return null;
            }

            waiting = false;
            ui.Hint(null);
            tag.Off();
            litT = 1;
            au.Play("ding", .5f);
            au.Music(G.content.Music("call"));
            yield return .8f;
            yield return ui.Say("m1");   // 妈妈从明天打来电话。
            yield return Says("m2");   // 吃了吗？
            yield return Reply("m2a");   // 吃了。
            yield return Says("m3");   // 课上得怎么样？
            yield return Tell(0);
            yield return Says("m6");   // 那就好。
            yield return Says("m4");   // 工作找得怎么样？
            yield return Tell(1);
            yield return Says("m6");   // 那就好。
            yield return Says("m5");   // 一个人在那边，怕不怕？
            yield return Tell(2);
            mum.LookAt(0, -.4f);
            yield return .7f;
            yield return Says("m7");   // ……那就好。
            mum.LookAt(0, 0);
            // now she does it
            yield return Reply("m8", 3);   // 你们呢？
            mum.shy = .6f;
            dimT = 1;
            Vector3 z = S.Project(MumPos());
            float w = Mathf.Min(560 * ui.u * (1 + (ui.cap - 1) * .6f), S.w * .86f), x = M.Clamp(z.x - w / 2, 34 * ui.u, S.w - w - 34 * ui.u);
            yield return .45f;
            yield return Crumble(G.content.MomTruth, x, 0, w, M.Ui("#ffe6bd"), G.content.lang == 0 ? .115f : .046f, new Vector2(z.x, z.y));
            mum.shy = 0;
            dimT = 0;
            mum.Sing(2, .3f);
            yield return Says(G.content.Fine, 1.0f, true);
            yield return .3f;
            yield return ui.Say("m9");   // 我们家的人，说话都这样。
            // your own song
            recent.Clear();
            yield return Says("m10");   // 唱一句给妈听听。
            au.All(.2f);
            Numbers(true);
            ui.Hint("m11");   // 随便唱几个音（1–5），唱完停一下
            canSing = true;
            notes.Clear();
            // what was hummed while she was still asking counts as well
            var song = recent.GetRange(Mathf.Max(0, recent.Count - 5), Mathf.Min(5, recent.Count));
            float q = 0;
            recording = true;
            while (song.Count < 8)
            {
                q += G.dt;
                if (notes.Count > 0)
                {
                    song.Add(notes[0] + 1);
                    notes.RemoveAt(0);
                    q = 0;
                    ui.Hint(null);
                    mum.nod = .6f;
                }

                waited = song.Count >= 3 ? M.Clamp(q / 2.1f) : 0;
                if (song.Count >= 3 && q > 2.1f)
                    break;
                if (q > 16)
                    break;
                yield return null;
            }

            recording = false;
            waited = 0;
            yield return .5f;
            canSing = false;
            ui.Hint(null);
            Numbers(false);
            G.save.song = song.Count >= 3 ? song.ToArray() : G.content.Song("default");
            G.Store();
            yield return .5f;
            int[] own = G.save.song;
            for (int i = Mathf.Max(0, own.Length - 3); i < own.Length; i++)
            {
                mum.Sing(own[i] - 1);
                au.Note("mum", own[i] - 1, .8f, .4f);
                fx.Pulse(mum.Mouth(), "#ffb27a", .8f, 7, 6, .35f);
                yield return .5f;
            }

            yield return .6f;
            yield return Says("m12");   // 声音怎么瘦了。
            yield return Reply("m13");   // 明天怎么样？
            yield return Says("m14");   // 明天啊，出太阳了。
            yield return .3f;
            yield return Says("m15");   // 早点睡。
            yield return .3f;
            litT = 0;
            au.Play("tick", .8f);
            au.Music(null);
            bird.LookAt(0, -.4f);
            yield return 2.4f;
            // and then
            Ease(.3f, k => mint = k);
            au.Play("ding", .8f, 1.2f);
            bird.LookAt(-.3f, .2f);
            bird.Hop(.05f);
            Func<Vector3> top = () => Stage.W(ph.root, 0, 3.3f, .1f);
            // now the machine has it. From here to the bottom of the mine nothing comes out of the beak
            soft = false;
            yield return ui.Talk(top, "m16", "m");   // 检测到一段旋律。已学会。
            foreach (int n in own)
            {
                au.Note("perfect", n - 1, .8f, .4f);
                au.Note("perfect", (n + 1) % 5, .35f, .4f, n > 3 ? 1 : 0);
                fx.Pulse(top(), Parrot.Mint, .9f, 9, 10, .3f);
                mint = 1.6f;
                yield return .15f;
            }

            Ease(1.2f, k => mint = 1 - k);
            bird.shy = 1;
            bird.fadeT = .85f;
            yield return 1.8f;
        }
    }
}
