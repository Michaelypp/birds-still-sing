using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>
    /// What all chapters share: somebody sings, somebody listens, somebody has to sing it back.
    /// A chapter builds its scene in Build, moves it in Each, and tells its story in Run.
    /// </summary>
    public abstract class Chapter
    {
        protected Game G;
        protected Stage S;
        protected Transform R;
        protected Fx fx;
        protected Sound au;
        protected Hud ui;
        protected GameInput inp;
        public int n;
        public bool isTitle, canSing, wantsTab;
        public Cage cage;
        public Canary bird;
        /// <summary>Notes sung and not yet looked at (0-4), and the note that is expected now (-1 none).</summary>
        public readonly List<int> notes = new List<int>();
        public int want = -1;
        protected float ring = 8, age;
        readonly List<IActor> actors = new List<IActor>();
        readonly List<Co> jobs = new List<Co>();
        readonly List<Hud.Tag> nums = new List<Hud.Tag>();

        public void Init(Game g, int number)
        {
            G = g;
            n = number;
            S = g.stage;
            R = S.world;
            fx = g.fx;
            au = g.sound;
            ui = g.hud;
            inp = g.input;
        }

        public virtual void Build()
        {
        }

        public virtual IEnumerator Run()
        {
            yield break;
        }

        /// <summary>Every frame.</summary>
        protected virtual void Each(float dt, float t)
        {
        }

        public virtual void End()
        {
        }

        /// <summary>Whose turn it is, for the small sign in the corner: the name of a text s_... in content.json, or nothing.</summary>
        public virtual string State => busy ?? (ui.choosing > 0 ? "s_pick" : recording ? "s_stop" : hearing ? "s_hear" : canSing ? "s_sing" : wantsTab || waiting || G.free ? "s_act" : "s_play");
        /// <summary>busy says it outright; waited fills the sign (0 to 1); over hides it at the very end.</summary>
        protected string busy;
        protected bool recording, hearing, waiting;
        /// <summary>The game asks for the key right now.</summary>
        public bool Waiting => waiting;
        public float waited;
        public bool over;

        /// <summary>May the pointer pluck the bars? Not while the game waits for one key: then every click is that key.</summary>
        public virtual bool Plucks => canSing && !waiting;
        /// <summary>The keys 1 to 5 stand under the bars.</summary>
        public bool Numbered => nums.Count > 0;

        /// <summary>In the first five chapters (soft) the bird may hum to itself while the story goes on. Nothing changes by it, but somebody may hear it.</summary>
        public bool Murmurs => soft && G.content.Num("hum") > 0 && !ui.carding && (State == "s_play" || State == "s_act" && !wantsTab);
        /// <summary>It has just hummed; the small sign says that this is all right.</summary>
        public bool Humming => humT > 0;
        protected bool soft;
        protected float humT;
        readonly List<int> tune = new List<int>();
        /// <summary>The last notes that were hummed (1-5).</summary>
        protected readonly List<int> recent = new List<int>();
        float rest;

        void Murmur(int i)
        {
            bird.Sing(i, .2f);
            au.Note("bird", i, G.content.Num("hum"));
            cage.wob[i] = Mathf.Max(cage.wob[i], .018f);
            cage.strings[i].hit = Mathf.Max(cage.strings[i].hit, .35f);
            Puff(bird.Mouth(), i, 1);
            if (ui.HintKey == "hum")
                ui.Hint(null);
            humT = 1.6f;
            if (tune.Count > 3)
                tune.RemoveAt(0);
            tune.Add(i);
            if (recent.Count > 7)
                recent.RemoveAt(0);
            recent.Add(i + 1);
            rest = 0;
            Noticed(i);
        }

        /// <summary>Somebody notices every note at once ...</summary>
        protected virtual void Noticed(int i)
        {
        }

        /// <summary>... or answers the last four, when it has been still for a moment.</summary>
        protected virtual IEnumerator Answer(int[] a)
        {
            yield break;
        }

        protected virtual float AnswerAfter => .6f;

        /// <summary>How many notes of a phrase have been hummed already, before anybody asked for it: all of them, or the first ones a moment ago.</summary>
        protected int Begun(int[] a)
        {
            for (int k = Mathf.Min(a.Length, recent.Count); k > 0; k--)
            {
                int i = 0;
                while (i < k && recent[recent.Count - k + i] == a[i])
                    i++;
                if (i == k && (k == a.Length || rest < .8f))
                    return k;
            }

            return 0;
        }

        /// <summary>A note at the wrong moment: the beak opens and nothing comes out.</summary>
        public void Mute(int i)
        {
            if (Murmurs)
            {
                Murmur(i);
                return;
            }

            bird?.Sing(i, .14f);
            au.Play("mute", .8f);
            ui.Nudge();
        }

        /// <summary>A sleeping bird has woken up.</summary>
        public virtual void Woke(Sleeper s)
        {
            fx.Burst(s.b.Mouth(), 22, s.tint, 1.3f, 2);
            au.Play("spark", .7f);
        }

        protected T Add<T>(T a)
            where T : IActor
        {
            actors.Add(a);
            return a;
        }

        /// <summary>Something that goes on by itself beside the story.</summary>
        protected void Go(IEnumerator it)
        {
            jobs.Add(new Co(it));
        }

        protected static Func<bool> Until(Func<bool> f)
        {
            return f;
        }

        /// <summary>Calls f with 0 to 1 over d seconds. e bends the way there; without it, it starts and stops softly.</summary>
        protected void Ease(float d, Action<float> f, Func<float, float> e = null)
        {
            Go(EaseRun(d, f, e ?? (k => k * k * (3 - 2 * k))));
        }

        IEnumerator EaseRun(float d, Action<float> f, Func<float, float> e)
        {
            float t = 0;
            while (t < d)
            {
                t += G.dt;
                f(e(Mathf.Min(1, t / d)));
                yield return null;
            }
        }

        protected void After(float s, Action f)
        {
            Go(AfterRun(s, f));
        }

        static IEnumerator AfterRun(float s, Action f)
        {
            yield return s;
            f();
        }

        public void Tick(float dt, float t)
        {
            age += dt;
            humT = Mathf.Max(0, humT - dt);
            rest += dt;
            if (tune.Count > 0 && rest > AnswerAfter)
            {
                if (Murmurs)
                    Go(Answer(tune.ToArray()));
                tune.Clear();
            }

            Each(dt, t);
            for (int i = 0; i < jobs.Count; i++)
                jobs[i].Step(dt);
            jobs.RemoveAll(j => j.done);
            foreach (var a in actors)
                a.Tick(dt, t);
        }

        protected void CageAndBird(Transform parent = null, float yaw = -.8f, float s = 1)
        {
            cage = Add(new Cage(S, parent));
            bird = Add(new Canary(S, cage.root, s, yaw));
            bird.root.localPosition = M.V(0, Cage.Perch + .53f, 0);
        }

        /// <summary>The keys 1 to 5 under the front bars.</summary>
        protected void Numbers(bool on)
        {
            foreach (var q in nums)
                q.Off();
            nums.Clear();
            if (on)
                for (int i = 0; i < 5; i++)
                {
                    var s = cage.strings[i];
                    nums.Add(ui.AddTag(ui.KeyOf(i), () => Stage.W(cage.root, s.x, -.09f, s.z + .16f), "num"));
                }
        }

        /// <summary>Shows which key comes next (-1 none).</summary>
        protected void Point(int i)
        {
            if (i >= 0)
                want = i;
            pointed = i;
            if (cage != null)
                for (int k = 0; k < 5; k++)
                    cage.strings[k].lit = k == i ? .8f : 0;
            ui.Next(i);
        }

        int pointed = -1;

        protected void Blink(float t)
        {
            for (int k = 0; k < nums.Count; k++)
                if (nums[k].img)
                {
                    bool on = k == pointed;
                    nums[k].img.color = on ? Color.Lerp(M.Ui("#ffd37a"), Color.white, .5f + .5f * M.Sin(t * 8)) : M.Ui("#ffd37a");
                    nums[k].box.localScale = Vector3.one * (on ? 1.1f + .1f * M.Sin(t * 8) : 1);
                }
        }

        /// <summary>Time to look at something with n letters. A key or a click hurries it.</summary>
        protected IEnumerator Read(int n)
        {
            float wait = ui.Stay(G.content.lang == 0 ? .9f + n * .12f : 1f + n * .05f, true), t = 0;
            while (t < wait && !ui.Skip())
            {
                t += G.dt;
                yield return null;
            }
        }

        /// <summary>Waits for the key; the hint says what for.</summary>
        protected IEnumerator Press(string key)
        {
            ui.Hint(key, true);
            waiting = true;
            yield return null;
            while (!ui.Skip())
                yield return null;
            waiting = false;
            ui.Hint(null);
        }

        // ---- singing
        public virtual void OnNote(int i)
        {
            if (!canSing)
                return;
            Sing(i);
            notes.Add(i);
        }

        protected virtual void Sing(int i, float v = 1)
        {
            bird.Sing(i);
            au.Note("bird", i, .8f * v);
            if (cage != null)
            {
                cage.Pluck(i, v);
                au.Note("bar", i, .26f * v);
                cage.Kick((i - 2) * .012f);
            }

            Vector3 p = bird.Mouth();
            fx.Pulse(p, Canary.Note[i], 1.5f * v, ring, 7.5f, .32f);
            Puff(p, i);
        }

        protected void Puff(Vector3 p, int i, int count = 5)
        {
            for (int k = 0; k < count; k++)
                fx.AddSpark(p.x, p.y, p.z, .5f + M.Rnd() * .8f, .4f + M.Rnd() * .7f, (M.Rnd() - .5f) * .8f, .05f + M.Rnd() * .04f, Canary.Note[i], 1.3f, .9f, 0, 1.4f);
        }

        /// <summary>How a phrase is taught.</summary>
        protected class Lesson
        {
            public string voice = "reed";
            public float pan, gap = .44f, v = .8f;
            public int o, stopAt;
            public bool rit, help, demo = true;
            public Action<int> on;
            /// <summary>Called with every right note (0-4).</summary>
            public Action<int> good;
        }

        /// <summary>A teacher sings the phrase (notes 1-5).</summary>
        protected IEnumerator Demo(int[] a, Lesson o)
        {
            hearing = true;
            for (int k = 0; k < a.Length; k++)
            {
                int i = a[k] - 1;
                au.Note(o.voice, i, o.v, o.pan, o.o);
                o.on?.Invoke(i);
                ui.Flash(k);
                if (cage != null)
                    cage.strings[i].hit = .7f;
                yield return o.gap * (o.rit && k == a.Length - 1 ? 1.5f : 1);
            }

            hearing = false;
        }

        /// <summary>The player sings it back. Wrong notes do not move on; after three of them, or when asked for, the phrase is sung again.</summary>
        protected IEnumerator Learn(int[] a, Lesson o)
        {
            ui.Staff(a, false, o.demo);
            yield return .15f;
            if (o.demo)
            {
                canSing = false;
                yield return Demo(a, o);
            }

            canSing = true;
            notes.Clear();
            int k = 0, bad = 0;
            float idle = 0;
            Action show = () => Point(o.help || bad > 0 || idle > 5 ? a[k] - 1 : -1);
            show();
            while (k < a.Length)
            {
                want = a[k] - 1;
                if (inp.Took("hear") && o.demo)
                {
                    canSing = false;
                    yield return Demo(a, o);
                    canSing = true;
                    notes.Clear();
                    idle = 0;
                    show();
                    continue;
                }

                if (notes.Count == 0)
                {
                    float was = idle;
                    idle += G.dt;
                    if (idle > 5 && was <= 5)
                        show();
                    yield return null;
                    continue;
                }

                idle = 0;
                int x = notes[0];
                notes.RemoveAt(0);
                if (x == a[k] - 1)
                {
                    ui.Lit(k);
                    k++;
                    bad = 0;
                    o.good?.Invoke(x);
                    if (o.stopAt > 0 && k >= o.stopAt)
                    {
                        Point(-1);
                        want = -1;
                        yield break;
                    }

                    if (k < a.Length)
                        show();
                }
                else
                {
                    bad++;
                    ui.Miss(k, x + 1);
                    ui.Bad();
                    au.Play("no", .6f);
                    show();
                    if (bad >= 3 && o.demo)
                    {
                        bad = 1;
                        canSing = false;
                        yield return .5f;
                        yield return Demo(a, o);
                        canSing = true;
                        notes.Clear();
                        show();
                    }
                }
            }

            Point(-1);
            want = -1;
            canSing = false;
            yield return .1f;
            ui.Yes();
            yield return .3f;
        }

        /// <summary>The song the player sang to mum, or a standard one.</summary>
        protected int[] Own => G.save.song != null && G.save.song.Length >= 3 ? G.save.song : G.content.Song("default");

        /// <summary>One note of it after the other (0-4).</summary>
        protected int NextOwn()
        {
            int[] s = Own;
            return s[own++ % s.Length] - 1;
        }

        protected int own;
    }
}
